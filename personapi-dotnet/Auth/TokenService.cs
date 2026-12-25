using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using personapi_dotnet.Contracts;

namespace personapi_dotnet.Auth;

public class TokenService(AuthOptions options, TimeProvider clock)
{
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
                .. roles.Select(role => new Claim("role", role)),
            ]),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(options.KeyBytes), SecurityAlgorithms.HmacSha256),
        });

        return new TokenDto(token, expires);
    }
}
