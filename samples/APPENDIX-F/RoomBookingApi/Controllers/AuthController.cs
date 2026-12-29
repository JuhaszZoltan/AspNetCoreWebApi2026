using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using RoomBookingApi.Data;
using RoomBookingApi.Dtos;
using RoomBookingApi.Exceptions;
using RoomBookingApi.Models;
using RoomBookingApi.Services;

namespace RoomBookingApi.Controllers;

// D.4: regisztráció és bejelentkezés.
[Route("api/[controller]")]
[ApiVersionNeutral]
[ApiController]
public class AuthController(ApplicationDbContext context,
    TokenService tokenService, SessionService sessions) : ControllerBase
{
    private const string CookieName = "refresh";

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
    [EnableRateLimiting("login")]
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
        // F.1: a frissítő token sütiben megy, a JavaScript nem éri el.
        SetCookie(await sessions.StartAsync(user.Id));
        return tokenService.CreateToken(user);
    }

    // POST: api/auth/refresh
    [HttpPost("refresh")]
    public async Task<ActionResult<TokenDto>> Refresh()
    {
        RenewedSession? session =
            await sessions.RenewAsync(Request.Cookies[CookieName]);
        if (session is null)
        {
            return Problem(statusCode: StatusCodes.Status401Unauthorized,
                detail: "Jelentkezz be újra.");
        }
        SetCookie(session.RefreshToken);
        return tokenService.CreateToken(session.User);
    }

    // POST: api/auth/logout
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await sessions.EndAsync(Request.Cookies[CookieName]);
        Response.Cookies.Delete(CookieName, CreateCookieOptions());
        return NoContent();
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

    private void SetCookie(string refreshToken)
    {
        CookieOptions options = CreateCookieOptions();
        options.MaxAge = SessionService.Lifetime;
        Response.Cookies.Append(CookieName, refreshToken, options);
    }

    private static CookieOptions CreateCookieOptions() => new()
    {
        HttpOnly = true,                // a JavaScript nem látja
        Secure = true,                  // csak HTTPS-en (és a localhoston)
        SameSite = SameSiteMode.Strict, // más oldal kérése nem viszi magával
        Path = "/api/auth"              // a többi végpont nem kapja meg
    };
}
