using Microsoft.EntityFrameworkCore;
using Semestr7ws.Api.Entities;

namespace Semestr7ws.Api.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(UsersDbContext usersDb, RepeatersDbContext repeatersDb)
    {
        await usersDb.Database.EnsureCreatedAsync();
        await repeatersDb.Database.EnsureCreatedAsync();

        // 1. Seed domyślnego administratora i użytkownika testowego
        if (!await usersDb.Users.AnyAsync())
        {
            var adminUser = new User
            {
                Callsign = "SP0ADMIN",
                FirstName = "Admin",
                LastName = "Systemu",
                Qth = "Warszawa KO02md",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                Role = "Admin",
                CreatedAt = DateTime.UtcNow
            };

            var testUser = new User
            {
                Callsign = "SP5KAB",
                FirstName = "Krzysztof",
                LastName = "Amatorski",
                Qth = "Warszawa KO02ne",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Krotkofalowiec123!"),
                Role = "User",
                CreatedAt = DateTime.UtcNow
            };

            usersDb.Users.AddRange(adminUser, testUser);
            await usersDb.SaveChangesAsync();
        }

        // 2. Seed przykładowych polskich przemienników (różne okręgi 1-9, pasma 2m i 70cm, tryby FM/DMR/C4FM/DSTAR)
        if (!await repeatersDb.Repeaters.AnyAsync())
        {
            var seedRepeaters = new List<Repeater>
            {
                new()
                {
                    Callsign = "SR5WA",
                    Region = 5,
                    Mode = "FM",
                    Network = "fmlink",
                    Band = "2m",
                    RxFrequency = 145.6000,
                    TxFrequency = 145.0000,
                    CtcssRx = 94.8,
                    CtcssTx = 94.8,
                    Power = 15,
                    Status = "aktywny",
                    Qth = "Warszawa PKiN (KO02ne)",
                    Latitude = 52.2319,
                    Longitude = 21.0067,
                    AltitudeMasl = 110,
                    HeightAgl = 230,
                    LicenseExpirationDate = new DateTime(2028, 12, 31),
                    CreatedAt = DateTime.UtcNow
                },
                new()
                {
                    Callsign = "SR5DMR",
                    Region = 5,
                    Mode = "DMR",
                    Network = "fmpoland",
                    Band = "70cm",
                    RxFrequency = 438.4500,
                    TxFrequency = 430.8500,
                    CtcssRx = null,
                    CtcssTx = null,
                    Power = 15,
                    Status = "aktywny",
                    Qth = "Warszawa Centrum (KO02ne)",
                    Latitude = 52.2350,
                    Longitude = 21.0120,
                    LicenseExpirationDate = new DateTime(2029, 6, 30),
                    CreatedAt = DateTime.UtcNow
                },
                new()
                {
                    Callsign = "SR9KR",
                    Region = 9,
                    Mode = "FM",
                    Network = "echolink",
                    Band = "2m",
                    RxFrequency = 145.7250,
                    TxFrequency = 145.1250,
                    CtcssRx = 88.5,
                    CtcssTx = 88.5,
                    Power = 15,
                    Status = "aktywny",
                    Qth = "Kraków Chorągwica (KN09cx)",
                    Latitude = 49.9570,
                    Longitude = 20.0825,
                    LicenseExpirationDate = new DateTime(2027, 9, 30),
                    CreatedAt = DateTime.UtcNow
                },
                new()
                {
                    Callsign = "SR9C4",
                    Region = 9,
                    Mode = "C4FM",
                    Network = null,
                    Band = "70cm",
                    RxFrequency = 439.1250,
                    TxFrequency = 431.5250,
                    CtcssRx = null,
                    CtcssTx = null,
                    Power = 10,
                    Status = "aktywny",
                    Qth = "Katowice Koszutka (JO90ng)",
                    Latitude = 50.2709,
                    Longitude = 19.0238,
                    LicenseExpirationDate = new DateTime(2028, 5, 31),
                    CreatedAt = DateTime.UtcNow
                },
                new()
                {
                    Callsign = "SR6WR",
                    Region = 6,
                    Mode = "FM",
                    Network = "fmlink",
                    Band = "70cm",
                    RxFrequency = 439.2750,
                    TxFrequency = 431.6750,
                    CtcssRx = 67.0,
                    CtcssTx = 67.0,
                    Power = 15,
                    Status = "aktywny",
                    Qth = "Wrocław Ślęża (JO80et)",
                    Latitude = 50.8650,
                    Longitude = 16.7092,
                    AltitudeMasl = 718,
                    HeightAgl = 80,
                    LicenseExpirationDate = new DateTime(2029, 3, 31),
                    CreatedAt = DateTime.UtcNow
                },
                new()
                {
                    Callsign = "SR6J",
                    Region = 6,
                    Mode = "FM",
                    Network = "echolink",
                    Band = "2m",
                    RxFrequency = 145.6750,
                    TxFrequency = 145.0750,
                    CtcssRx = 94.8,
                    CtcssTx = 94.8,
                    Power = 15,
                    Status = "aktywny",
                    Qth = "Szrenica, Karkonosze (JO70ws)",
                    Latitude = 50.7928,
                    Longitude = 15.5117,
                    AltitudeMasl = 1362, // 1.36 km n.p.m.
                    HeightAgl = 6,      // 6 m nad gruntem
                    LicenseExpirationDate = new DateTime(2028, 12, 31),
                    CreatedAt = DateTime.UtcNow
                },
                new()
                {
                    Callsign = "SR3PO",
                    Region = 3,
                    Mode = "FM",
                    Network = "sqlink",
                    Band = "2m",
                    RxFrequency = 145.6875,
                    TxFrequency = 145.0875,
                    CtcssRx = 94.8,
                    CtcssTx = 94.8,
                    Power = 15,
                    Status = "aktywny",
                    Qth = "Poznań Piątkowo (JO82kl)",
                    Latitude = 52.4633,
                    Longitude = 16.9080,
                    LicenseExpirationDate = new DateTime(2027, 11, 30),
                    CreatedAt = DateTime.UtcNow
                },
                new()
                {
                    Callsign = "SR2GD",
                    Region = 2,
                    Mode = "DSTAR",
                    Network = null,
                    Band = "70cm",
                    RxFrequency = 438.3250,
                    TxFrequency = 430.7250,
                    CtcssRx = null,
                    CtcssTx = null,
                    Power = 10,
                    Status = "aktywny",
                    Qth = "Gdańsk Chwaszczyno (JO94ej)",
                    Latitude = 54.4172,
                    Longitude = 18.4239,
                    LicenseExpirationDate = new DateTime(2028, 8, 31),
                    CreatedAt = DateTime.UtcNow
                },
                new()
                {
                    Callsign = "SR1SZ",
                    Region = 1,
                    Mode = "FM",
                    Network = "minilink",
                    Band = "2m",
                    RxFrequency = 145.7750,
                    TxFrequency = 145.1750,
                    CtcssRx = 94.8,
                    CtcssTx = 94.8,
                    Power = 15,
                    Status = "aktywny",
                    Qth = "Szczecin Kołowo (JO73hi)",
                    Latitude = 53.3333,
                    Longitude = 14.6833,
                    LicenseExpirationDate = new DateTime(2027, 4, 30),
                    CreatedAt = DateTime.UtcNow
                },
                new()
                {
                    Callsign = "SR8LU",
                    Region = 8,
                    Mode = "FM",
                    Network = "fmlink",
                    Band = "2m",
                    RxFrequency = 145.6250,
                    TxFrequency = 145.0250,
                    CtcssRx = 103.5,
                    CtcssTx = 103.5,
                    Power = 12,
                    Status = "aktywny",
                    Qth = "Lublin Piaski (KO11le)",
                    Latitude = 51.1350,
                    Longitude = 22.8450,
                    LicenseExpirationDate = new DateTime(2028, 1, 15),
                    CreatedAt = DateTime.UtcNow
                },
                new()
                {
                    Callsign = "SR4BI",
                    Region = 4,
                    Mode = "FM",
                    Network = null,
                    Band = "70cm",
                    RxFrequency = 438.8000,
                    TxFrequency = 431.2000,
                    CtcssRx = 67.0,
                    CtcssTx = 67.0,
                    Power = 10,
                    Status = "testowany",
                    Qth = "Białystok Krynice (KO13be)",
                    Latitude = 53.2280,
                    Longitude = 23.0130,
                    LicenseExpirationDate = new DateTime(2026, 12, 31),
                    CreatedAt = DateTime.UtcNow
                },
                new()
                {
                    Callsign = "SR7LD",
                    Region = 7,
                    Mode = "FM",
                    Network = "fmlink",
                    Band = "2m",
                    RxFrequency = 145.6500,
                    TxFrequency = 145.0500,
                    CtcssRx = 94.8,
                    CtcssTx = 94.8,
                    Power = 15,
                    Status = "aktywny",
                    Qth = "Łódź Komin EC4 (JO91rs)",
                    Latitude = 51.7500,
                    Longitude = 19.5300,
                    LicenseExpirationDate = new DateTime(2028, 10, 31),
                    CreatedAt = DateTime.UtcNow
                }
            };

            repeatersDb.Repeaters.AddRange(seedRepeaters);
            await repeatersDb.SaveChangesAsync();

            // Dodaj przykładowe QSO dla pierwszego przemiennika
            var sampleRepeater = await repeatersDb.Repeaters.FirstAsync(r => r.Callsign == "SR5WA");
            repeatersDb.RepeaterQsos.Add(new RepeaterQso
            {
                RepeaterId = sampleRepeater.Id,
                UserCallsign = "SP5KAB",
                ContactCallsign = "SQ5XYZ",
                ContactDate = DateTime.UtcNow.AddHours(-2),
                RstSent = "59",
                RstReceived = "59",
                Mode = "FM",
                Notes = "Bardzo dobra słyszalność z mobilka w centrum.",
                CreatedAt = DateTime.UtcNow.AddHours(-2)
            });
            await repeatersDb.SaveChangesAsync();
        }
    }
}
