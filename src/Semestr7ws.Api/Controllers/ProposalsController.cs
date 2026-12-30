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
public class ProposalsController : ControllerBase
{
    private readonly RepeatersDbContext _context;
    private readonly IHubContext<NotificationsHub>? _hubContext;

    public ProposalsController(RepeatersDbContext context, IHubContext<NotificationsHub>? hubContext = null)
    {
        _context = context;
        _hubContext = hubContext;
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<RepeaterProposalDto>> ProposeRepeater([FromBody] ProposeRepeaterDto dto)
    {
        var userCallsign = User.FindFirstValue(ClaimTypes.Name) ?? User.FindFirstValue("callsign") ?? "UNKNOWN";

        var proposal = new RepeaterProposal
        {
            SubmittedByCallsign = userCallsign,
            SubmittedAt = DateTime.UtcNow,
            Status = "oczekujące",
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
            RepeaterStatus = string.IsNullOrWhiteSpace(dto.RepeaterStatus) ? "testowany" : dto.RepeaterStatus.Trim().ToLowerInvariant(),
            Qth = dto.Qth.Trim(),
            Latitude = dto.Latitude,
            Longitude = dto.Longitude,
            AltitudeMasl = dto.AltitudeMasl,
            HeightAgl = dto.HeightAgl,
            LicenseExpirationDate = dto.LicenseExpirationDate,
            Comment = dto.Comment?.Trim()
        };

        _context.RepeaterProposals.Add(proposal);
        await _context.SaveChangesAsync();

        if (_hubContext != null)
        {
            await _hubContext.Clients.All.SendAsync("NewProposal", new
            {
                id = proposal.Id,
                callsign = proposal.Callsign,
                qth = proposal.Qth,
                submittedByCallsign = proposal.SubmittedByCallsign,
                submittedAt = proposal.SubmittedAt
            });
        }

        return CreatedAtAction(nameof(GetProposalById), new { id = proposal.Id }, MapToDto(proposal));
    }

    [Authorize]
    [HttpGet("my")]
    public async Task<ActionResult<IEnumerable<RepeaterProposalDto>>> GetMyProposals()
    {
        var userCallsign = User.FindFirstValue(ClaimTypes.Name) ?? User.FindFirstValue("callsign") ?? "UNKNOWN";
        var list = await _context.RepeaterProposals
            .Where(p => p.SubmittedByCallsign == userCallsign)
            .OrderByDescending(p => p.SubmittedAt)
            .ToListAsync();

        return Ok(list.Select(MapToDto));
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<RepeaterProposalDto>>> GetAllProposals([FromQuery] string? status)
    {
        var query = _context.RepeaterProposals.AsQueryable();

        if (!string.IsNullOrWhiteSpace(status))
        {
            var st = status.Trim().ToLowerInvariant();
            query = query.Where(p => p.Status.ToLower() == st);
        }

        var list = await query
            .OrderByDescending(p => p.SubmittedAt)
            .ToListAsync();

        return Ok(list.Select(MapToDto));
    }

    [Authorize]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<RepeaterProposalDto>> GetProposalById(int id)
    {
        var proposal = await _context.RepeaterProposals.FindAsync(id);
        if (proposal == null)
        {
            return NotFound(new { message = $"Nie znaleziono zgłoszenia o ID {id}." });
        }

        var userCallsign = User.FindFirstValue(ClaimTypes.Name) ?? User.FindFirstValue("callsign");
        var isAdmin = User.IsInRole("Admin");

        if (!isAdmin && proposal.SubmittedByCallsign != userCallsign)
        {
            return Forbid();
        }

        return Ok(MapToDto(proposal));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("{id:int}/review")]
    public async Task<ActionResult<RepeaterProposalDto>> ReviewProposal(int id, [FromBody] ReviewProposalDto dto)
    {
        var proposal = await _context.RepeaterProposals.FindAsync(id);
        if (proposal == null)
        {
            return NotFound(new { message = $"Nie znaleziono zgłoszenia o ID {id}." });
        }

        if (proposal.Status != "oczekujące")
        {
            return BadRequest(new { message = $"To zgłoszenie zostało już rozpatrzone (status: {proposal.Status})." });
        }

        var adminCallsign = User.FindFirstValue(ClaimTypes.Name) ?? User.FindFirstValue("callsign") ?? "ADMIN";
        var action = dto.Action.Trim().ToLowerInvariant();

        if (action == "approve" || action == "akceptuj" || action == "zatwierdzone")
        {
            proposal.Status = "zatwierdzone";
            proposal.ReviewNote = dto.Note;
            proposal.ReviewedByCallsign = adminCallsign;
            proposal.ReviewedAt = DateTime.UtcNow;

            // Tworzymy właściwy przemiennik
            var repeater = new Repeater
            {
                Callsign = proposal.Callsign,
                Region = proposal.Region,
                Mode = proposal.Mode,
                Network = proposal.Network,
                Band = proposal.Band,
                RxFrequency = proposal.RxFrequency,
                TxFrequency = proposal.TxFrequency,
                CtcssRx = proposal.CtcssRx,
                CtcssTx = proposal.CtcssTx,
                Power = proposal.Power,
                Status = proposal.RepeaterStatus,
                Qth = proposal.Qth,
                Latitude = proposal.Latitude,
                Longitude = proposal.Longitude,
                AltitudeMasl = proposal.AltitudeMasl,
                HeightAgl = proposal.HeightAgl,
                LicenseExpirationDate = proposal.LicenseExpirationDate,
                CreatedAt = DateTime.UtcNow
            };

            _context.Repeaters.Add(repeater);
        }
        else if (action == "reject" || action == "odrzuć" || action == "odrzucone")
        {
            proposal.Status = "odrzucone";
            proposal.ReviewNote = dto.Note;
            proposal.ReviewedByCallsign = adminCallsign;
            proposal.ReviewedAt = DateTime.UtcNow;
        }
        else
        {
            return BadRequest(new { message = "Nieprawidłowa akcja. Dozwolone: 'approve' lub 'reject'." });
        }

        await _context.SaveChangesAsync();
        if (_hubContext != null)
        {
            await _hubContext.Clients.All.SendAsync("ProposalsUpdated", new { id = proposal.Id, status = proposal.Status });
            if (proposal.Status == "zaakceptowane")
            {
                await _hubContext.Clients.All.SendAsync("RepeatersUpdated");
            }
        }
        return Ok(MapToDto(proposal));
    }

    private static RepeaterProposalDto MapToDto(RepeaterProposal p) => new()
    {
        Id = p.Id,
        SubmittedByCallsign = p.SubmittedByCallsign,
        SubmittedAt = p.SubmittedAt,
        Status = p.Status,
        ReviewNote = p.ReviewNote,
        ReviewedByCallsign = p.ReviewedByCallsign,
        ReviewedAt = p.ReviewedAt,
        Callsign = p.Callsign,
        Region = p.Region,
        Mode = p.Mode,
        Network = p.Network,
        Band = p.Band,
        RxFrequency = p.RxFrequency,
        TxFrequency = p.TxFrequency,
        CtcssRx = p.CtcssRx,
        CtcssTx = p.CtcssTx,
        Power = p.Power,
        RepeaterStatus = p.RepeaterStatus,
        Qth = p.Qth,
        Latitude = p.Latitude,
        Longitude = p.Longitude,
        AltitudeMasl = p.AltitudeMasl,
        HeightAgl = p.HeightAgl,
        LicenseExpirationDate = p.LicenseExpirationDate,
        Comment = p.Comment
    };
}
