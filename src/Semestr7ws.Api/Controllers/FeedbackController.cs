using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Semestr7ws.Api.Data;
using Semestr7ws.Api.DTOs.Feedback;
using Semestr7ws.Api.Entities;
using Semestr7ws.Api.Hubs;

namespace Semestr7ws.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FeedbackController : ControllerBase
{
    private readonly RepeatersDbContext _context;
    private readonly IHubContext<NotificationsHub>? _hubContext;

    public FeedbackController(RepeatersDbContext context, IHubContext<NotificationsHub>? hubContext = null)
    {
        _context = context;
        _hubContext = hubContext;
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<FeedbackDto>> CreateFeedback([FromBody] CreateFeedbackDto dto)
    {
        var userCallsign = User.FindFirstValue(ClaimTypes.Name) ?? User.FindFirstValue("callsign") ?? "UNKNOWN";
        var cleanEmail = string.IsNullOrWhiteSpace(dto.ContactEmail) ? null : dto.ContactEmail.Trim();

        var feedback = new FeedbackMessage
        {
            UserCallsign = userCallsign,
            ContactEmail = cleanEmail,
            Subject = dto.Subject.Trim(),
            Message = dto.Message.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        _context.FeedbackMessages.Add(feedback);
        await _context.SaveChangesAsync();

        if (_hubContext != null)
        {
            await _hubContext.Clients.All.SendAsync("NewFeedback", new
            {
                id = feedback.Id,
                subject = feedback.Subject,
                userCallsign = feedback.UserCallsign,
                createdAt = feedback.CreatedAt
            });
        }

        return Ok(MapToDto(feedback));
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<FeedbackDto>>> GetAllFeedback()
    {
        var list = await _context.FeedbackMessages
            .OrderByDescending(f => f.CreatedAt)
            .ToListAsync();

        return Ok(list.Select(MapToDto));
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteFeedback(int id)
    {
        var feedback = await _context.FeedbackMessages.FindAsync(id);
        if (feedback == null)
        {
            return NotFound(new { message = $"Nie znaleziono wiadomości o ID {id}." });
        }

        _context.FeedbackMessages.Remove(feedback);
        await _context.SaveChangesAsync();

        if (_hubContext != null)
        {
            await _hubContext.Clients.All.SendAsync("FeedbackUpdated", new { id, deleted = true });
        }

        return NoContent();
    }

    private static FeedbackDto MapToDto(FeedbackMessage f) => new()
    {
        Id = f.Id,
        UserCallsign = f.UserCallsign,
        ContactEmail = f.ContactEmail,
        Subject = f.Subject,
        Message = f.Message,
        CreatedAt = f.CreatedAt
    };
}
