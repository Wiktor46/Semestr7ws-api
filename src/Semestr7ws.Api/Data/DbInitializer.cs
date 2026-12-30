using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Semestr7ws.Api.Entities;

namespace Semestr7ws.Api.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(UsersDbContext usersDb, RepeatersDbContext repeatersDb)
    {
        await usersDb.Database.EnsureCreatedAsync();
        await repeatersDb.Database.EnsureCreatedAsync();

        await repeatersDb.Database.ExecuteSqlRawAsync(@"
            CREATE TABLE IF NOT EXISTS ""FeedbackMessages"" (
                ""Id"" INTEGER NOT NULL CONSTRAINT ""PK_FeedbackMessages"" PRIMARY KEY AUTOINCREMENT,
                ""UserCallsign"" TEXT NOT NULL,
                ""ContactEmail"" TEXT NULL,
                ""Subject"" TEXT NOT NULL,
                ""Message"" TEXT NOT NULL,
                ""CreatedAt"" TEXT NOT NULL
            );");

        try
        {
            await repeatersDb.Database.ExecuteSqlRawAsync(
                @"ALTER TABLE ""FeedbackMessages"" ADD COLUMN ""ContactEmail"" TEXT NULL;");
        }
        catch
        {
            // Kolumna ContactEmail już istnieje
        }

        await repeatersDb.Database.ExecuteSqlRawAsync(@"
            CREATE TABLE IF NOT EXISTS ""RepeaterRatings"" (
                ""Id"" INTEGER NOT NULL CONSTRAINT ""PK_RepeaterRatings"" PRIMARY KEY AUTOINCREMENT,
                ""RepeaterId"" INTEGER NOT NULL,
                ""UserCallsign"" TEXT NOT NULL,
                ""IsPositive"" INTEGER NOT NULL,
                ""UpdatedAt"" TEXT NOT NULL,
                CONSTRAINT ""FK_RepeaterRatings_Repeaters_RepeaterId"" FOREIGN KEY (""RepeaterId"") REFERENCES ""Repeaters"" (""Id"") ON DELETE CASCADE
            );
            CREATE UNIQUE INDEX IF NOT EXISTS ""IX_RepeaterRatings_RepeaterId_UserCallsign""
            ON ""RepeaterRatings"" (""RepeaterId"", ""UserCallsign"");");

        foreach (var sql in new[]
        {
            @"ALTER TABLE ""RepeaterQsos"" ADD COLUMN ""Qth"" TEXT NULL;",
            @"ALTER TABLE ""RepeaterQsos"" ADD COLUMN ""Readability"" INTEGER NULL;",
            @"ALTER TABLE ""RepeaterQsos"" ADD COLUMN ""SignalStrength"" INTEGER NULL;"
        })
        {
            try
            {
                await repeatersDb.Database.ExecuteSqlRawAsync(sql);
            }
            catch
            {
                // Kolumna już istnieje
            }
        }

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

        // 2. Seed przemienników z pliku Data/repeaters_seed.json
        if (!await repeatersDb.Repeaters.AnyAsync())
        {
            var seedRepeaters = await LoadRepeatersFromJsonAsync();
            if (seedRepeaters.Count > 0)
            {
                repeatersDb.Repeaters.AddRange(seedRepeaters);
                await repeatersDb.SaveChangesAsync();

                var sampleRepeater = await repeatersDb.Repeaters.FirstOrDefaultAsync(r => r.Callsign == "SR5WA")
                    ?? await repeatersDb.Repeaters.FirstOrDefaultAsync();
                if (sampleRepeater != null)
                {
                    repeatersDb.RepeaterQsos.Add(new RepeaterQso
                    {
                        RepeaterId = sampleRepeater.Id,
                        UserCallsign = "SP5KAB",
                        ContactCallsign = "SQ5XYZ",
                        Qth = "Warszawa KO02ne",
                        Readability = 5,
                        SignalStrength = 9,
                        ContactDate = DateTime.UtcNow.AddHours(-2),
                        RstSent = "59",
                        Mode = sampleRepeater.Mode,
                        Notes = "Bardzo dobra słyszalność z mobilka w centrum.",
                        CreatedAt = DateTime.UtcNow.AddHours(-2)
                    });
                    await repeatersDb.SaveChangesAsync();
                }
            }
        }
        else if (!await repeatersDb.Repeaters.AnyAsync(r => r.LicenseExpirationDate != null))
        {
            var ukeLookup = await LoadUkeLookupAsync();
            if (ukeLookup.Count > 0)
            {
                var allRepeaters = await repeatersDb.Repeaters.ToListAsync();
                foreach (var rep in allRepeaters)
                {
                    if (ukeLookup.TryGetValue(rep.Callsign, out var ukeInfo))
                    {
                        if (ukeInfo.ValidTo.HasValue) rep.LicenseExpirationDate = ukeInfo.ValidTo;
                        if (ukeInfo.Power.HasValue) rep.Power = Math.Clamp(ukeInfo.Power.Value, 1, 15);
                    }
                }
                await repeatersDb.SaveChangesAsync();
            }
        }
    }

    private static async Task<List<Repeater>> LoadRepeatersFromJsonAsync()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Data", "repeaters_seed.json");
        if (!File.Exists(path))
        {
            return new List<Repeater>();
        }

        await using var stream = File.OpenRead(path);
        using var doc = await JsonDocument.ParseAsync(stream);
        if (doc.RootElement.ValueKind != JsonValueKind.Array)
        {
            return new List<Repeater>();
        }

        var ukeLookup = await LoadUkeLookupAsync();
        var result = new List<Repeater>();
        var now = DateTime.UtcNow;

        foreach (var item in doc.RootElement.EnumerateArray())
        {
            var callsign = item.TryGetProperty("callsign", out var csProp) ? csProp.GetString()?.Trim().ToUpperInvariant() : null;
            if (string.IsNullOrWhiteSpace(callsign)) continue;

            if (!item.TryGetProperty("coordinates", out var coordsProp) || coordsProp.ValueKind != JsonValueKind.Array || coordsProp.GetArrayLength() < 2)
                continue;

            var lat = coordsProp[0].GetDouble();
            var lng = coordsProp[1].GetDouble();
            var rxFreq = item.TryGetProperty("rx_frequency", out var rxProp) && rxProp.ValueKind == JsonValueKind.Number ? rxProp.GetDouble() : 0;
            var txFreq = item.TryGetProperty("tx_frequency", out var txProp) && txProp.ValueKind == JsonValueKind.Number ? txProp.GetDouble() : 0;

            var mode = "FM";
            if (item.TryGetProperty("modes", out var modesProp) && modesProp.ValueKind == JsonValueKind.Array && modesProp.GetArrayLength() > 0)
            {
                mode = modesProp[0].GetString()?.Trim().ToUpperInvariant() ?? "FM";
            }

            string? network = null;
            if (item.TryGetProperty("networks", out var netProp) && netProp.ValueKind == JsonValueKind.Array && netProp.GetArrayLength() > 0)
            {
                network = netProp[0].GetString()?.Trim().ToLowerInvariant();
            }

            var rawStatus = item.TryGetProperty("status", out var stProp) ? stProp.GetString()?.Trim().ToLowerInvariant() : "working";
            var status = rawStatus switch
            {
                "working" => "aktywny",
                "off" => "nieaktywny",
                _ => "testowany"
            };

            var qth = item.TryGetProperty("qth", out var qthProp) ? qthProp.GetString()?.Trim() ?? "" : "";
            var locator = item.TryGetProperty("locator", out var locProp) ? locProp.GetString()?.Trim() : null;
            if (!string.IsNullOrWhiteSpace(locator))
            {
                qth = string.IsNullOrWhiteSpace(qth) ? locator : $"{qth} ({locator})";
            }

            ukeLookup.TryGetValue(callsign, out var ukeInfo);
            var power = ukeInfo.Power.HasValue ? Math.Clamp(ukeInfo.Power.Value, 1, 15) : 5;

            result.Add(new Repeater
            {
                Callsign = callsign,
                Region = ExtractRegion(callsign),
                Mode = mode,
                Network = network,
                Band = InferBand(txFreq > 0 ? txFreq : rxFreq),
                RxFrequency = rxFreq,
                TxFrequency = txFreq,
                CtcssRx = ParseCtcss(item, "rx_ctcss"),
                CtcssTx = ParseCtcss(item, "tx_ctcss"),
                Power = power,
                Status = status,
                Qth = qth,
                Latitude = lat,
                Longitude = lng,
                LicenseExpirationDate = ukeInfo.ValidTo,
                CreatedAt = now
            });
        }

        return result;
    }

    private static int ExtractRegion(string callsign)
    {
        foreach (var ch in callsign)
        {
            if (ch >= '1' && ch <= '9') return ch - '0';
        }
        return 5;
    }

    private static string InferBand(double freqMhz) => freqMhz switch
    {
        >= 28 and <= 30 => "10",
        >= 50 and <= 54 => "6",
        >= 144 and <= 148 => "2",
        >= 430 and <= 440 => "70c",
        >= 1240 and <= 1300 => "23c",
        _ => "70c"
    };

    private static double? ParseCtcss(JsonElement item, string propName)
    {
        if (!item.TryGetProperty(propName, out var prop)) return null;
        return prop.ValueKind == JsonValueKind.Number ? prop.GetDouble() : null;
    }

    private static async Task<Dictionary<string, (DateTime? ValidTo, int? Power)>> LoadUkeLookupAsync()
    {
        var map = new Dictionary<string, (DateTime? ValidTo, int? Power)>(StringComparer.OrdinalIgnoreCase);
        var path = Path.Combine(AppContext.BaseDirectory, "Data", "uke_devices.csv");
        if (!File.Exists(path)) return map;

        var lines = await File.ReadAllLinesAsync(path);
        for (var i = 1; i < lines.Length; i++)
        {
            var line = lines[i];
            if (string.IsNullOrWhiteSpace(line)) continue;
            var cols = line.Split(';');
            if (cols.Length < 5) continue;

            var callsign = cols[2].Trim().ToUpperInvariant();
            if (string.IsNullOrWhiteSpace(callsign)) continue;

            DateTime? validTo = DateTime.TryParse(cols[1].Trim(), out var dt)
                ? DateTime.SpecifyKind(dt, DateTimeKind.Utc)
                : null;
            int? power = int.TryParse(cols[4].Trim(), out var pwr) ? pwr : null;

            if (map.TryGetValue(callsign, out var existing))
            {
                if (validTo.HasValue && (!existing.ValidTo.HasValue || validTo > existing.ValidTo))
                {
                    map[callsign] = (validTo, power ?? existing.Power);
                }
            }
            else
            {
                map[callsign] = (validTo, power);
            }
        }

        return map;
    }
}
