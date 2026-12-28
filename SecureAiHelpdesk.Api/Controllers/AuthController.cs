using BCrypt.Net;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecureAiHelpdesk.Api.Data;
using SecureAiHelpdesk.Api.DTOs;
using SecureAiHelpdesk.Api.Models;
using SecureAiHelpdesk.Api.Services;
using AppUser = SecureAiHelpdesk.Api.Models.User;

namespace SecureAiHelpdesk.Api.Controllers;

/*

    ToLowerInvariant() stores Alice@x.com and alice@x.com as the same email.
    BCrypt hashing: HashPassword is a one-way scrambler. It adds a random salt automatically
    and is deliberately slow, which makes guessing passwords expensive. You can't reverse a hash,
    and Verify hashes the typed password and compares.
    Same message for both login failures: "Invalid email or password" covers both an 
    unknown email and a wrong password, so an attacker can't tell which emails exist.
    401 vs 409: 401 means "not authenticated" and 409 means "conflict, that email already exists".
    using AppUser = ... is an alias. Inside a controller, the word User already means "the 
    current logged-in user" (a property of ControllerBase), which clashes with your User class. 
    The alias avoids the confusion.

*/

[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly TokenService _tokens;

    public AuthController(AppDbContext db, TokenService tokens)
    {
        _db = db;
        _tokens = tokens;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto, CancellationToken ct)
    {
        var email = dto.Email.Trim().ToLowerInvariant();

        if (await _db.Users.AnyAsync(u => u.Email == email, ct))
            return Conflict(new ProblemDetails {Title = "Email is already registered.", Status = 409});
        
        var user = new AppUser
        {
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = UserRole.User
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync(ct);

        return StatusCode(StatusCodes.Status201Created, new{user.Id, user.Email, Role = user.Role.ToString()});

    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto, CancellationToken ct)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email, ct);

        if (user is null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            return Unauthorized(new ProblemDetails { Title = "Invalid email or password.", Status = 401 });

        var (token, expires) = _tokens.CreateToken(user);

        return Ok(new AuthResponseDto
        {
            Token = token,
            ExpiresAt = expires,
            Email = user.Email,
            Role = user.Role.ToString()
        });
    }
}