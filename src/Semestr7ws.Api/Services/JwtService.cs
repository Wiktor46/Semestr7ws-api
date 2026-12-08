using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Semestr7ws.Api.Entities;

namespace Semestr7ws.Api.Services;

public interface IJwtService
{
    string GenerateToken(User user);
}

public class JwtService : IJwtService
{
    private readonly IConfiguration _config;

    public JwtService(IConfiguration config)
    {
        _config = config;
    }

    public string GenerateToken(User user)
    {
        var jwtSection = _config.GetSection("Jwt");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSection["Key"] ?? "DefaultFallbackSecretKeyPrzemienniki123456789!"));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expireHours = int.TryParse(jwtSection["ExpireHours"], out var hours) ? hours : 1;
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Callsign),
            new(ClaimTypes.Role, user.Role),
            new("callsign", user.Callsign),
            new("firstName", user.FirstName),
            new("lastName", user.LastName),
            new("qth", user.Qth)
        };

        var token = new JwtSecurityToken(
            issuer: jwtSection["Issuer"] ?? "Semestr7wsApi",
            audience: jwtSection["Audience"] ?? "Semestr7wsClients",
            claims: claims,
            expires: DateTime.UtcNow.AddHours(expireHours),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
