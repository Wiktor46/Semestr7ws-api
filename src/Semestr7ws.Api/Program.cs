using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Semestr7ws.Api.Hubs;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Semestr7ws.Api.Data;
using Semestr7ws.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Konfiguracja baz danych SQLite (UsersDb i RepeatersDb)
builder.Services.AddDbContext<UsersDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("UsersDb")));

builder.Services.AddDbContext<RepeatersDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("RepeatersDb")));

// 2. Rejestracja serwisów
builder.Services.AddScoped<IJwtService, JwtService>();

// 3. Konfiguracja JWT Authentication
var jwtKey = builder.Configuration["Jwt:Key"] ?? "DefaultFallbackSecretKeyPrzemienniki123456789!";
var keyBytes = Encoding.UTF8.GetBytes(jwtKey);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(keyBytes),
        ValidateIssuer = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "Semestr7wsApi",
        ValidateAudience = true,
        ValidAudience = builder.Configuration["Jwt:Audience"] ?? "Semestr7wsClients",
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var accessToken = context.Request.Query["access_token"];
            var path = context.HttpContext.Request.Path;
            if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs"))
            {
                context.Token = accessToken;
            }
            return Task.CompletedTask;
        }
    };
});

builder.Services.AddAuthorization();
builder.Services.AddSignalR();

// 4. Konfiguracja CORS (dla Vue.js i React Native)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// 5. Swagger z autoryzacją JWT Bearer
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Przemienniki API (Semestr 7)",
        Version = "v1",
        Description = "REST API dla aplikacji krótkofalarskiej z mapą przemienników w Polsce (repeaters.db oraz users.db)."
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Wpisz token JWT w formacie: Bearer {twoj_token}",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// 6. Inicjalizacja i seedowanie baz danych
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();
    try
    {
        var usersDb = services.GetRequiredService<UsersDbContext>();
        var repeatersDb = services.GetRequiredService<RepeatersDbContext>();
        await DbInitializer.InitializeAsync(usersDb, repeatersDb);
        logger.LogInformation("Bazy danych users.db i repeaters.db zostały pomyślnie zainicjalizowane.");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Błąd podczas inicjalizacji baz danych.");
    }
}

// 7. Pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Przemienniki API v1");
        c.RoutePrefix = string.Empty; // Swagger bezpośrednio pod rootem URL
    });
}

app.UseCors("AllowAll");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<NotificationsHub>("/hubs/notifications");

app.Run();
