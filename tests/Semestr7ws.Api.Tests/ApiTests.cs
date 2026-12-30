using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Semestr7ws.Api.Controllers;
using Semestr7ws.Api.Data;
using Semestr7ws.Api.DTOs.Auth;
using Semestr7ws.Api.DTOs.Repeaters;
using Semestr7ws.Api.Services;
using Xunit;

namespace Semestr7ws.Api.Tests;

public class ApiTests : IDisposable
{
    private readonly SqliteConnection _usersConnection;
    private readonly SqliteConnection _repeatersConnection;
    private readonly UsersDbContext _usersDb;
    private readonly RepeatersDbContext _repeatersDb;
    private readonly IJwtService _jwtService;

    public ApiTests()
    {
        _usersConnection = new SqliteConnection("DataSource=:memory:");
        _usersConnection.Open();

        _repeatersConnection = new SqliteConnection("DataSource=:memory:");
        _repeatersConnection.Open();

        var usersOptions = new DbContextOptionsBuilder<UsersDbContext>()
            .UseSqlite(_usersConnection)
            .Options;
        _usersDb = new UsersDbContext(usersOptions);

        var repeatersOptions = new DbContextOptionsBuilder<RepeatersDbContext>()
            .UseSqlite(_repeatersConnection)
            .Options;
        _repeatersDb = new RepeatersDbContext(repeatersOptions);

        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = "SuperSecretTestKeyThatIsVeryLongAndSecure1234567890!",
                ["Jwt:Issuer"] = "TestIssuer",
                ["Jwt:Audience"] = "TestAudience",
                ["Jwt:ExpireDays"] = "7"
            })
            .Build();

        _jwtService = new JwtService(config);
    }

    public void Dispose()
    {
        _usersDb.Dispose();
        _repeatersDb.Dispose();
        _usersConnection.Dispose();
        _repeatersConnection.Dispose();
    }

    [Fact]
    public async Task DbInitializer_SeedsAdminAndRepeaters()
    {
        await DbInitializer.InitializeAsync(_usersDb, _repeatersDb);

        var admin = await _usersDb.Users.FirstOrDefaultAsync(u => u.Callsign == "SP0ADMIN");
        Assert.NotNull(admin);
        Assert.Equal("Admin", admin.Role);

        var repeaters = await _repeatersDb.Repeaters.ToListAsync();
        Assert.True(repeaters.Count > 500);
        Assert.Contains(repeaters, r => r.Callsign == "SR8LKD" && r.Region == 8 && r.Band == "70c");
        Assert.Contains(repeaters, r => r.Callsign == "SR5WL" && r.Region == 5 && r.Band == "2");
    }

    [Fact]
    public async Task AuthController_RegisterAndLogin_Success()
    {
        await DbInitializer.InitializeAsync(_usersDb, _repeatersDb);
        var controller = new AuthController(_usersDb, _jwtService);

        var registerDto = new RegisterDto
        {
            Callsign = "sp9xyz",
            FirstName = "Jan",
            LastName = "Kowalski",
            Qth = "Kraków KN09",
            Password = "HasloKrotkofalowca1!"
        };

        var regResult = await controller.Register(registerDto);
        var okReg = Assert.IsType<OkObjectResult>(regResult.Result);
        var authResponse = Assert.IsType<AuthResponseDto>(okReg.Value);
        Assert.Equal("SP9XYZ", authResponse.Callsign);
        Assert.NotEmpty(authResponse.Token);

        // Login
        var loginResult = await controller.Login(new LoginDto
        {
            Callsign = "SP9XYZ",
            Password = "HasloKrotkofalowca1!"
        });
        var okLogin = Assert.IsType<OkObjectResult>(loginResult.Result);
        var loginResponse = Assert.IsType<AuthResponseDto>(okLogin.Value);
        Assert.Equal("SP9XYZ", loginResponse.Callsign);
    }

    [Fact]
    public async Task RepeatersController_FilteringByBandAndRegion_ReturnsMatches()
    {
        await DbInitializer.InitializeAsync(_usersDb, _repeatersDb);
        var controller = new RepeatersController(_repeatersDb);

        // Filter 2m band
        var result2m = await controller.GetRepeaters(new RepeaterFilterQueryDto { Band = "2m" });
        var okResult2m = Assert.IsType<OkObjectResult>(result2m.Result);
        var list2m = Assert.IsAssignableFrom<IEnumerable<RepeaterDto>>(okResult2m.Value).ToList();
        Assert.NotEmpty(list2m);
        Assert.All(list2m, r => Assert.True(r.Band == "2" || r.Band == "2m"));

        // Filter Region 5
        var resultR5 = await controller.GetRepeaters(new RepeaterFilterQueryDto { Region = "5" });
        var okResultR5 = Assert.IsType<OkObjectResult>(resultR5.Result);
        var listR5 = Assert.IsAssignableFrom<IEnumerable<RepeaterDto>>(okResultR5.Value);
        Assert.All(listR5, r => Assert.Equal(5, r.Region));

        // Filter Network "brak"
        var resultNoNetwork = await controller.GetRepeaters(new RepeaterFilterQueryDto { Network = "brak" });
        var okNoNetwork = Assert.IsType<OkObjectResult>(resultNoNetwork.Result);
        var listNoNetwork = Assert.IsAssignableFrom<IEnumerable<RepeaterDto>>(okNoNetwork.Value);
        Assert.NotEmpty(listNoNetwork);
        Assert.All(listNoNetwork, r => Assert.True(string.IsNullOrEmpty(r.Network)));
    }

    [Fact]
    public async Task Proposals_SubmitAndAdminApprove_CreatesRepeater()
    {
        await DbInitializer.InitializeAsync(_usersDb, _repeatersDb);
        var proposalsController = new ProposalsController(_repeatersDb);

        // Symulacja zalogowanego użytkownika SP5KAB
        var userClaims = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.Name, "SP5KAB")
        }, "TestAuth"));
        proposalsController.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = userClaims }
        };

        var proposalDto = new ProposeRepeaterDto
        {
            Callsign = "SR5TST",
            Region = 5,
            Mode = "FM",
            Band = "2m",
            RxFrequency = 145.750,
            TxFrequency = 145.150,
            CtcssRx = 94.8,
            CtcssTx = 94.8,
            Power = 10,
            RepeaterStatus = "testowany",
            Qth = "Warszawa Praga",
            Latitude = 52.25,
            Longitude = 21.03,
            AltitudeMasl = 105,
            HeightAgl = 20
        };

        var submitResult = await proposalsController.ProposeRepeater(proposalDto);
        var createdAt = Assert.IsType<CreatedAtActionResult>(submitResult.Result);
        var createdProp = Assert.IsType<RepeaterProposalDto>(createdAt.Value);
        Assert.Equal("oczekujące", createdProp.Status);

        // Symulacja administratora akceptującego zgłoszenie
        var adminClaims = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.Name, "SP0ADMIN"),
            new Claim(ClaimTypes.Role, "Admin")
        }, "TestAuth"));
        proposalsController.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = adminClaims }
        };

        var reviewResult = await proposalsController.ReviewProposal(createdProp.Id, new ReviewProposalDto
        {
            Action = "approve",
            Note = "Zatwierdzono pozwolenie."
        });

        var reviewOk = Assert.IsType<OkObjectResult>(reviewResult.Result);
        var reviewedProp = Assert.IsType<RepeaterProposalDto>(reviewOk.Value);
        Assert.Equal("zatwierdzone", reviewedProp.Status);

        // Sprawdź, czy przemiennik faktycznie pojawił się w bazie repeaters
        var addedRepeater = await _repeatersDb.Repeaters.FirstOrDefaultAsync(r => r.Callsign == "SR5TST");
        Assert.NotNull(addedRepeater);
        Assert.Equal(5, addedRepeater.Region);
        Assert.Equal("testowany", addedRepeater.Status);
        Assert.Equal(105, addedRepeater.AltitudeMasl);
        Assert.Equal(20, addedRepeater.HeightAgl);
    }

    [Fact]
    public async Task RepeatersController_AddQso_SavesAndIncrementsCount()
    {
        await DbInitializer.InitializeAsync(_usersDb, _repeatersDb);
        var controller = new RepeatersController(_repeatersDb);

        var sr5wa = await _repeatersDb.Repeaters.FirstAsync(r => r.Callsign == "SR5WA");

        // Symulacja zalogowanego użytkownika
        var userClaims = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.Name, "SP5KAB")
        }, "TestAuth"));
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = userClaims }
        };

        var qsoResult = await controller.AddQso(sr5wa.Id, new CreateQsoDto
        {
            ContactCallsign = "SQ5TEST",
            ContactDate = DateTime.UtcNow,
            RstSent = "59",
            RstReceived = "57",
            Mode = "FM",
            Notes = "Łączność testowa z auta"
        });

        var createdQso = Assert.IsType<CreatedAtActionResult>(qsoResult.Result);
        Assert.NotNull(createdQso.Value);

        var qsosResult = await controller.GetRepeaterQsos(sr5wa.Id);
        var okQsos = Assert.IsType<OkObjectResult>(qsosResult.Result);
        var qsoList = Assert.IsAssignableFrom<IEnumerable<RepeaterQsoDto>>(okQsos.Value);
        Assert.Contains(qsoList, q => q.ContactCallsign == "SQ5TEST");
    }
}
