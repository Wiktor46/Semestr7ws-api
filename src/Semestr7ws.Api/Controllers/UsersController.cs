using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Semestr7ws.Api.Data;
using Semestr7ws.Api.DTOs.Auth;

namespace Semestr7ws.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly UsersDbContext _context;

    public UsersController(UsersDbContext context)
    {
        _context = context;
    }

    [HttpGet("{callsign}")]
    public async Task<ActionResult<UserDto>> GetUserByCallsign(string callsign)
    {
        var cleanCallsign = callsign.Trim().ToUpperInvariant();
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Callsign == cleanCallsign);

        if (user == null)
        {
            return NotFound(new { message = $"Nie znaleziono użytkownika ze znakiem {cleanCallsign}." });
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

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserDto>>> GetAllUsers()
    {
        var users = await _context.Users
            .OrderBy(u => u.Callsign)
            .Select(u => new UserDto
            {
                Id = u.Id,
                Callsign = u.Callsign,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Qth = u.Qth,
                Role = u.Role,
                CreatedAt = u.CreatedAt
            })
            .ToListAsync();

        return Ok(users);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateUser(int id, [FromBody] UpdateUserAdminDto dto)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null)
        {
            return NotFound(new { message = $"Nie znaleziono użytkownika o ID {id}." });
        }

        user.FirstName = dto.FirstName.Trim();
        user.LastName = dto.LastName.Trim();
        user.Qth = dto.Qth.Trim();
        user.Role = dto.Role.Trim();

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null)
        {
            return NotFound(new { message = $"Nie znaleziono użytkownika o ID {id}." });
        }

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
