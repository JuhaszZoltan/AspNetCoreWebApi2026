using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using RoomBookingApi.Dtos;
using RoomBookingApi.Models;

namespace RoomBookingApi.Services;

// D.3–D.4: az aláírt token elkészítése.
public class TokenService(IOptions<JwtOptions> options)
{
    private readonly JwtOptions jwt = options.Value;

    public TokenDto CreateToken(AppUser user)
    {
        DateTime expiresAt = DateTime.UtcNow.AddMinutes(jwt.ExpiryMinutes);
        SymmetricSecurityKey key = new(Encoding.UTF8.GetBytes(jwt.Key));
        SecurityTokenDescriptor descriptor = new()
        {
            Issuer = jwt.Issuer,
            Audience = jwt.Audience,
            Expires = expiresAt,
            // A claimeket bárki el tudja olvasni a tokenből: titok nem való bele.
            Subject = new ClaimsIdentity(
            [
                new Claim("sub", user.Id.ToString()),
                new Claim("name", user.UserName),
                new Claim("role", user.Role)
            ]),
            // Az aláírás miatt a tartalom nem írható át észrevétlenül.
            SigningCredentials = new SigningCredentials(key,
                SecurityAlgorithms.HmacSha256)
        };
        return new TokenDto
        {
            Token = new JsonWebTokenHandler().CreateToken(descriptor),
            ExpiresAt = expiresAt,
            UserName = user.UserName,
            Role = user.Role
        };
    }
}
