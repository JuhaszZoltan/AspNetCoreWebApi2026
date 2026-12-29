using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using RoomBookingApi.Data;
using RoomBookingApi.Models;

namespace RoomBookingApi.Services;

// F.1: a bejelentkezések nyilvántartása; ettől lehet valóban kijelentkezni.
public record RenewedSession(AppUser User, string RefreshToken);

public class SessionService(ApplicationDbContext context)
{
    public static readonly TimeSpan Lifetime = TimeSpan.FromDays(14);

    public async Task<string> StartAsync(int userId)
    {
        string secret = CreateSecret();
        LoginSession session = new()
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            // Az adatbázisban csak a hash van: ha kikerül, belépni nem lehet vele.
            SecretHash = Hash(secret),
            ExpiresAt = DateTime.UtcNow + Lifetime
        };
        context.Sessions.Add(session);
        await context.SaveChangesAsync();
        return $"{session.Id}.{secret}";
    }

    // null, ha újra be kell jelentkezni.
    public async Task<RenewedSession?> RenewAsync(string? refreshToken)
    {
        string[] parts = refreshToken?.Split('.') ?? [];
        if (parts.Length != 2 || !Guid.TryParse(parts[0], out Guid id))
        {
            return null;
        }
        string oldHash = Hash(parts[1]);
        string secret = CreateSecret();
        string newHash = Hash(secret);
        DateTime now = DateTime.UtcNow;
        // Egyetlen utasítás: két egyszerre érkező kérésből csak egy nyerhet.
        int updated = await context.Sessions
            .Where(s => s.Id == id && s.SecretHash == oldHash
                && s.ExpiresAt > now)
            .ExecuteUpdateAsync(set => set
                .SetProperty(s => s.SecretHash, newHash)
                .SetProperty(s => s.ExpiresAt, now + Lifetime));
        if (updated == 0)
        {
            // Lejárt, vagy valaki már felhasználta: a bejelentkezés megszűnik.
            await EndAsync(refreshToken);
            return null;
        }
        AppUser user = await context.Sessions
            .Where(s => s.Id == id).Select(s => s.User).SingleAsync();
        return new RenewedSession(user, $"{id}.{secret}");
    }

    public async Task EndAsync(string? refreshToken)
    {
        if (Guid.TryParse(refreshToken?.Split('.')[0], out Guid id))
        {
            await context.Sessions.Where(s => s.Id == id).ExecuteDeleteAsync();
        }
    }

    private static string CreateSecret()
    {
        return Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
    }

    private static string Hash(string secret)
    {
        return Convert.ToHexString(
            SHA256.HashData(Encoding.UTF8.GetBytes(secret)));
    }
}
