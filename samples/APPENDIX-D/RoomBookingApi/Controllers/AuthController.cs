using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoomBookingApi.Data;
using RoomBookingApi.Dtos;
using RoomBookingApi.Exceptions;
using RoomBookingApi.Models;
using RoomBookingApi.Services;

namespace RoomBookingApi.Controllers;

// D.4: regisztráció és bejelentkezés.
[Route("api/[controller]")]
[ApiController]
public class AuthController(ApplicationDbContext context,
    TokenService tokenService) : ControllerBase
{
    private readonly PasswordHasher<AppUser> hasher = new();

    // POST: api/auth/register
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto input)
    {
        if (await context.Users.AnyAsync(u => u.UserName == input.UserName))
        {
            throw new ConflictException("Ez a felhasználónév már foglalt.");
        }
        AppUser user = new() { UserName = input.UserName };
        // A hash-ből a jelszó nem számolható vissza; belépéskor a hash-eket hasonlítjuk össze.
        user.PasswordHash = hasher.HashPassword(user, input.Password);
        context.Users.Add(user);
        await context.SaveChangesAsync();
        return NoContent();
    }

    // POST: api/auth/login
    [HttpPost("login")]
    public async Task<ActionResult<TokenDto>> Login(LoginDto input)
    {
        AppUser? user = await context.Users
            .FirstOrDefaultAsync(u => u.UserName == input.UserName);
        if (user is null || hasher.VerifyHashedPassword(user,
                user.PasswordHash, input.Password)
                == PasswordVerificationResult.Failed)
        {
            // Ugyanaz az üzenet mindkét esetben: ne derüljön ki, létezik-e a felhasználó.
            return Problem(statusCode: StatusCodes.Status401Unauthorized,
                detail: "Hibás felhasználónév vagy jelszó.");
        }
        return tokenService.CreateToken(user);
    }

    // GET: api/auth/me
    [HttpGet("me")]
    [Authorize]
    public ActionResult<object> Me()
    {
        return new
        {
            UserName = User.Identity!.Name,
            Role = User.FindFirst("role")?.Value
        };
    }
}
