using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Semestr7ws.Api.Data;
using Semestr7ws.Api.DTOs.Auth;
using Semestr7ws.Api.Entities;
using Semestr7ws.Api.Services;

namespace Semestr7ws.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UsersDbContext _context;
    private readonly IJwtService _jwtService;

    public AuthController(UsersDbContext context, IJwtService jwtService)
    {
        _context = context;
        _jwtService = jwtService;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register([FromBody] RegisterDto dto)
    {
        var cleanCallsign = dto.Callsign.Trim().ToUpperInvariant();
        var exists = await _context.Users.AnyAsync(u => u.Callsign == cleanCallsign);
        if (exists)
        {
            return BadRequest(new { message = $"Użytkownik ze znakiem {cleanCallsign} już istnieje w systemie." });
        }

        var user = new User
        {
            Callsign = cleanCallsign,
            FirstName = dto.FirstName.Trim(),
            LastName = dto.LastName.Trim(),
            Qth = dto.Qth.Trim(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = "User",
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        var token = _jwtService.GenerateToken(user);
        return Ok(new AuthResponseDto
        {
            Token = token,
            Callsign = user.Callsign,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Qth = user.Qth,
            Role = user.Role
        });
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginDto dto)
    {
        var cleanCallsign = dto.Callsign.Trim().ToUpperInvariant();
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Callsign == cleanCallsign);
        if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
        {
            return Unauthorized(new { message = "Nieprawidłowy znak wywoławczy lub hasło." });
        }

        var token = _jwtService.GenerateToken(user);
        return Ok(new AuthResponseDto
        {
            Token = token,
            Callsign = user.Callsign,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Qth = user.Qth,
            Role = user.Role
        });
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<UserDto>> GetCurrentUser()
    {
        var callsign = User.FindFirstValue(ClaimTypes.Name) ?? User.FindFirstValue("callsign");
        if (string.IsNullOrEmpty(callsign))
        {
            return Unauthorized();
        }

        var user = await _context.Users.FirstOrDefaultAsync(u => u.Callsign == callsign);
        if (user == null)
        {
            return NotFound(new { message = "Nie znaleziono profilu użytkownika." });
        }

        return Ok(new UserDto
        {
            Id = user.Id,
            Callsign = user.Callsign,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Qth = user.Qth,
            Role = user.Role,
            CreatedAt = user.CreatedAt
        });
    }
}
