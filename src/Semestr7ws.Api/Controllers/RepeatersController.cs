using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Semestr7ws.Api.Data;
using Semestr7ws.Api.DTOs.Repeaters;
using Semestr7ws.Api.Entities;
using Semestr7ws.Api.Hubs;

namespace Semestr7ws.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RepeatersController : ControllerBase
{
    private readonly RepeatersDbContext _context;
    private readonly IHubContext<NotificationsHub>? _hubContext;

    public RepeatersController(RepeatersDbContext context, IHubContext<NotificationsHub>? hubContext = null)
    {
        _context = context;
        _hubContext = hubContext;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<RepeaterDto>>> GetRepeaters([FromQuery] RepeaterFilterQueryDto filter)
    {
        var query = _context.Repeaters
            .AsNoTracking()
            .Include(r => r.Qsos)
            .Include(r => r.Ratings)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Band))
        {
            var bands = filter.Band.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .SelectMany(b => b.ToLowerInvariant() switch
                {
                    "2" or "2m" => new[] { "2", "2m" },
                    "70c" or "70cm" => new[] { "70c", "70cm" },
                    "23c" or "23cm" => new[] { "23c", "23cm" },
                    "10" or "10m" => new[] { "10", "10m" },
                    "6" or "6m" => new[] { "6", "6m" },
                    var other => new[] { other }
                })
                .Distinct()
                .ToList();
            if (bands.Count > 0)
            {
                query = query.Where(r => bands.Contains(r.Band.ToLower()));
            }
        }

        if (!string.IsNullOrWhiteSpace(filter.Region))
        {
            var regions = filter.Region.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(s => int.TryParse(s, out var n) ? n : (int?)null)
                .Where(n => n.HasValue)
                .Select(n => n!.Value)
                .ToList();
            if (regions.Count > 0)
            {
                query = query.Where(r => regions.Contains(r.Region));
            }
        }

        if (!string.IsNullOrWhiteSpace(filter.Mode))
        {
            var modes = filter.Mode.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(m => m.ToLowerInvariant())
                .ToList();
            if (modes.Count > 0)
            {
                query = query.Where(r => modes.Contains(r.Mode.ToLower()));
            }
        }

        if (!string.IsNullOrWhiteSpace(filter.Network))
        {
            var network = filter.Network.Trim().ToLowerInvariant();
            if (network is "brak" or "none" or "null")
            {
                query = query.Where(r => r.Network == null || r.Network == "");
            }
            else
            {
                query = query.Where(r => r.Network != null && r.Network.ToLower() == network);
            }
        }

        if (!string.IsNullOrWhiteSpace(filter.Status))
        {
            var statuses = filter.Status.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(s => s.ToLowerInvariant())
                .ToList();
            if (statuses.Count > 0)
            {
                query = query.Where(r => statuses.Contains(r.Status.ToLower()));
            }
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim().ToLowerInvariant();
            query = query.Where(r => r.Callsign.ToLower().Contains(search) || r.Qth.ToLower().Contains(search));
        }

        var list = await query
            .OrderBy(r => r.Region)
            .ThenBy(r => r.Callsign)
            .Select(r => new RepeaterDto
            {
                Id = r.Id,
                Callsign = r.Callsign,
                Region = r.Region,
                Mode = r.Mode,
                Network = r.Network,
                Band = r.Band,
                RxFrequency = r.RxFrequency,
                TxFrequency = r.TxFrequency,
                CtcssRx = r.CtcssRx,
                CtcssTx = r.CtcssTx,
                Power = r.Power,
                Status = r.Status,
                Qth = r.Qth,
                Latitude = r.Latitude,
                Longitude = r.Longitude,
                AltitudeMasl = r.AltitudeMasl,
                HeightAgl = r.HeightAgl,
                LicenseExpirationDate = r.LicenseExpirationDate,
                CreatedAt = r.CreatedAt,
                UpdatedAt = r.UpdatedAt,
                QsoCount = r.Qsos.Count,
                PositiveRatings = r.Ratings.Count(rt => rt.IsPositive),
                NegativeRatings = r.Ratings.Count(rt => !rt.IsPositive)
            })
            .ToListAsync();

        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RepeaterDto>> GetRepeaterById(int id)
    {
        var r = await _context.Repeaters
            .Include(x => x.Qsos)
            .Include(x => x.Ratings)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (r == null)
        {
            return NotFound(new { message = $"Nie znaleziono przemiennika o ID {id}." });
        }

        return Ok(new RepeaterDto
        {
            Id = r.Id,
            Callsign = r.Callsign,
            Region = r.Region,
            Mode = r.Mode,
            Network = r.Network,
            Band = r.Band,
            RxFrequency = r.RxFrequency,
            TxFrequency = r.TxFrequency,
            CtcssRx = r.CtcssRx,
            CtcssTx = r.CtcssTx,
            Power = r.Power,
            Status = r.Status,
            Qth = r.Qth,
            Latitude = r.Latitude,
            Longitude = r.Longitude,
            AltitudeMasl = r.AltitudeMasl,
            HeightAgl = r.HeightAgl,
            LicenseExpirationDate = r.LicenseExpirationDate,
            CreatedAt = r.CreatedAt,
            UpdatedAt = r.UpdatedAt,
            QsoCount = r.Qsos.Count,
            PositiveRatings = r.Ratings.Count(rt => rt.IsPositive),
            NegativeRatings = r.Ratings.Count(rt => !rt.IsPositive)
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<RepeaterDto>> CreateRepeater([FromBody] CreateRepeaterDto dto)
    {
        var repeater = new Repeater
        {
            Callsign = dto.Callsign.Trim().ToUpperInvariant(),
            Region = dto.Region,
            Mode = dto.Mode.Trim().ToUpperInvariant(),
            Network = string.IsNullOrWhiteSpace(dto.Network) ? null : dto.Network.Trim().ToLowerInvariant(),
            Band = dto.Band.Trim().ToLowerInvariant(),
            RxFrequency = dto.RxFrequency,
            TxFrequency = dto.TxFrequency,
            CtcssRx = dto.CtcssRx,
            CtcssTx = dto.CtcssTx,
            Power = dto.Power,
            Status = string.IsNullOrWhiteSpace(dto.Status) ? "aktywny" : dto.Status.Trim().ToLowerInvariant(),
            Qth = dto.Qth.Trim(),
            Latitude = dto.Latitude,
            Longitude = dto.Longitude,
            AltitudeMasl = dto.AltitudeMasl,
            HeightAgl = dto.HeightAgl,
            LicenseExpirationDate = dto.LicenseExpirationDate,
            CreatedAt = DateTime.UtcNow
        };

        _context.Repeaters.Add(repeater);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetRepeaterById), new { id = repeater.Id }, new RepeaterDto
        {
            Id = repeater.Id,
            Callsign = repeater.Callsign,
            Region = repeater.Region,
            Mode = repeater.Mode,
            Network = repeater.Network,
            Band = repeater.Band,
            RxFrequency = repeater.RxFrequency,
            TxFrequency = repeater.TxFrequency,
            CtcssRx = repeater.CtcssRx,
            CtcssTx = repeater.CtcssTx,
            Power = repeater.Power,
            Status = repeater.Status,
            Qth = repeater.Qth,
            Latitude = repeater.Latitude,
            Longitude = repeater.Longitude,
            AltitudeMasl = repeater.AltitudeMasl,
            HeightAgl = repeater.HeightAgl,
            LicenseExpirationDate = repeater.LicenseExpirationDate,
            CreatedAt = repeater.CreatedAt,
            UpdatedAt = repeater.UpdatedAt,
            QsoCount = 0
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateRepeater(int id, [FromBody] UpdateRepeaterDto dto)
    {
        var repeater = await _context.Repeaters.FindAsync(id);
        if (repeater == null)
        {
            return NotFound(new { message = $"Nie znaleziono przemiennika o ID {id}." });
        }

        repeater.Callsign = dto.Callsign.Trim().ToUpperInvariant();
        repeater.Region = dto.Region;
        repeater.Mode = dto.Mode.Trim().ToUpperInvariant();
        repeater.Network = string.IsNullOrWhiteSpace(dto.Network) ? null : dto.Network.Trim().ToLowerInvariant();
        repeater.Band = dto.Band.Trim().ToLowerInvariant();
        repeater.RxFrequency = dto.RxFrequency;
        repeater.TxFrequency = dto.TxFrequency;
        repeater.CtcssRx = dto.CtcssRx;
        repeater.CtcssTx = dto.CtcssTx;
        repeater.Power = dto.Power;
        repeater.Status = dto.Status.Trim().ToLowerInvariant();
        repeater.Qth = dto.Qth.Trim();
        repeater.Latitude = dto.Latitude;
        repeater.Longitude = dto.Longitude;
        repeater.AltitudeMasl = dto.AltitudeMasl;
        repeater.HeightAgl = dto.HeightAgl;
        repeater.LicenseExpirationDate = dto.LicenseExpirationDate;
        repeater.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteRepeater(int id)
    {
        var repeater = await _context.Repeaters.FindAsync(id);
        if (repeater == null)
        {
            return NotFound(new { message = $"Nie znaleziono przemiennika o ID {id}." });
        }

        _context.Repeaters.Remove(repeater);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet("{id:int}/qsos")]
    public async Task<ActionResult<IEnumerable<RepeaterQsoDto>>> GetRepeaterQsos(int id)
    {
        var repeater = await _context.Repeaters.FindAsync(id);
        if (repeater == null)
        {
            return NotFound(new { message = $"Nie znaleziono przemiennika o ID {id}." });
        }

        var qsos = await _context.RepeaterQsos
            .Where(q => q.RepeaterId == id)
            .OrderByDescending(q => q.ContactDate)
            .Select(q => new RepeaterQsoDto
            {
                Id = q.Id,
                RepeaterId = q.RepeaterId,
                RepeaterCallsign = repeater.Callsign,
                UserCallsign = q.UserCallsign,
                ContactCallsign = q.ContactCallsign,
                Qth = q.Qth,
                Readability = q.Readability,
                SignalStrength = q.SignalStrength,
                ContactDate = q.ContactDate,
                RstSent = q.RstSent,
                RstReceived = q.RstReceived,
                Mode = q.Mode,
                Notes = q.Notes,
                CreatedAt = q.CreatedAt
            })
            .ToListAsync();

        return Ok(qsos);
    }

    [Authorize]
    [HttpPost("{id:int}/qsos")]
    public async Task<ActionResult<RepeaterQsoDto>> AddQso(int id, [FromBody] CreateQsoDto dto)
    {
        var repeater = await _context.Repeaters.FindAsync(id);
        if (repeater == null)
        {
            return NotFound(new { message = $"Nie znaleziono przemiennika o ID {id}." });
        }

        var userCallsign = User.FindFirstValue(ClaimTypes.Name) ?? User.FindFirstValue("callsign") ?? "UNKNOWN";

        var rstSent = dto.RstSent?.Trim();
        if (string.IsNullOrEmpty(rstSent) && dto.Readability.HasValue && dto.SignalStrength.HasValue)
        {
            rstSent = $"{dto.Readability.Value}{dto.SignalStrength.Value}";
        }

        var qso = new RepeaterQso
        {
            RepeaterId = id,
            UserCallsign = userCallsign,
            ContactCallsign = dto.ContactCallsign?.Trim().ToUpperInvariant(),
            Qth = string.IsNullOrWhiteSpace(dto.Qth) ? null : dto.Qth.Trim(),
            Readability = dto.Readability,
            SignalStrength = dto.SignalStrength,
            ContactDate = dto.ContactDate == default ? DateTime.UtcNow : dto.ContactDate,
            RstSent = rstSent,
            RstReceived = dto.RstReceived?.Trim(),
            Mode = string.IsNullOrWhiteSpace(dto.Mode) ? repeater.Mode : dto.Mode.Trim().ToUpperInvariant(),
            Notes = dto.Notes?.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        _context.RepeaterQsos.Add(qso);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetRepeaterQsos), new { id = repeater.Id }, new RepeaterQsoDto
        {
            Id = qso.Id,
            RepeaterId = qso.RepeaterId,
            RepeaterCallsign = repeater.Callsign,
            UserCallsign = qso.UserCallsign,
            ContactCallsign = qso.ContactCallsign,
            Qth = qso.Qth,
            Readability = qso.Readability,
            SignalStrength = qso.SignalStrength,
            ContactDate = qso.ContactDate,
            RstSent = qso.RstSent,
            RstReceived = qso.RstReceived,
            Mode = qso.Mode,
            Notes = qso.Notes,
            CreatedAt = qso.CreatedAt
        });
    }

    [HttpGet("{id:int}/rating")]
    public async Task<ActionResult<RepeaterRatingSummaryDto>> GetRepeaterRating(int id)
    {
        var exists = await _context.Repeaters.AnyAsync(r => r.Id == id);
        if (!exists)
        {
            return NotFound(new { message = $"Nie znaleziono przemiennika o ID {id}." });
        }

        return Ok(await BuildRatingSummaryAsync(id));
    }

    [Authorize]
    [HttpPost("{id:int}/rating")]
    public async Task<ActionResult<RepeaterRatingSummaryDto>> RateRepeater(int id, [FromBody] RateRepeaterDto dto)
    {
        var exists = await _context.Repeaters.AnyAsync(r => r.Id == id);
        if (!exists)
        {
            return NotFound(new { message = $"Nie znaleziono przemiennika o ID {id}." });
        }

        var userCallsign = User.FindFirstValue(ClaimTypes.Name) ?? User.FindFirstValue("callsign") ?? "UNKNOWN";
        var existing = await _context.RepeaterRatings
            .FirstOrDefaultAsync(r => r.RepeaterId == id && r.UserCallsign == userCallsign);

        if (existing != null)
        {
            if (existing.IsPositive == dto.IsPositive)
            {
                _context.RepeaterRatings.Remove(existing);
            }
            else
            {
                existing.IsPositive = dto.IsPositive;
                existing.UpdatedAt = DateTime.UtcNow;
            }
        }
        else
        {
            _context.RepeaterRatings.Add(new RepeaterRating
            {
                RepeaterId = id,
                UserCallsign = userCallsign,
                IsPositive = dto.IsPositive,
                UpdatedAt = DateTime.UtcNow
            });
        }

        await _context.SaveChangesAsync();

        if (_hubContext != null)
        {
            await _hubContext.Clients.All.SendAsync("RepeatersUpdated");
        }

        return Ok(await BuildRatingSummaryAsync(id));
    }

    private async Task<RepeaterRatingSummaryDto> BuildRatingSummaryAsync(int repeaterId)
    {
        var ratings = await _context.RepeaterRatings
            .AsNoTracking()
            .Where(r => r.RepeaterId == repeaterId)
            .ToListAsync();

        var userCallsign = User.FindFirstValue(ClaimTypes.Name) ?? User.FindFirstValue("callsign");
        bool? userVote = null;
        if (!string.IsNullOrEmpty(userCallsign))
        {
            var mine = ratings.FirstOrDefault(r => r.UserCallsign == userCallsign);
            if (mine != null) userVote = mine.IsPositive;
        }

        return new RepeaterRatingSummaryDto
        {
            RepeaterId = repeaterId,
            PositiveCount = ratings.Count(r => r.IsPositive),
            NegativeCount = ratings.Count(r => !r.IsPositive),
            UserVote = userVote
        };
    }
}
