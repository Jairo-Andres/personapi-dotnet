using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using personapi_dotnet.Contracts;

namespace personapi_dotnet.Auth;

public class TokenService(AuthOptions options, TimeProvider clock)
{
    private const string StampClaim = "sello";

    /// <summary>
    /// Identity cambia el sello del usuario con su contraseña y aquí también con su rol: un token
    /// anterior deja de valer enseguida, sin esperar a que caduque.
    /// </summary>
    public static bool IsCurrent(ClaimsPrincipal principal, IdentityUser user) =>
        principal.FindFirstValue(StampClaim) == StampHash(user);

    private static string StampHash(IdentityUser user) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(user.SecurityStamp ?? "")));

    public TokenDto Create(IdentityUser user, IEnumerable<string> roles)
    {
        var now = clock.GetUtcNow();
        var expires = now.AddMinutes(options.TokenMinutes);
        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = AuthOptions.Issuer,
            Audience = AuthOptions.Issuer,
            IssuedAt = now.UtcDateTime,
            NotBefore = now.UtcDateTime,
            Expires = expires.UtcDateTime,
            Subject = new ClaimsIdentity(
            [
                new(JwtRegisteredClaimNames.Sub, user.Id),
                new(JwtRegisteredClaimNames.Name, user.UserName!),
                new(StampClaim, StampHash(user)),
                .. roles.Select(role => new Claim("role", role)),
            ]),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(options.KeyBytes), SecurityAlgorithms.HmacSha256),
        });

        return new TokenDto(token, expires);
    }
}
