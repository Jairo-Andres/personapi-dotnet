using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using personapi_dotnet.Auth;
using personapi_dotnet.Contracts;

namespace personapi_dotnet.Controllers.Api;

public class AuthController(
    UserManager<IdentityUser> users, SignInManager<IdentityUser> signIn, TokenService tokens) : ApiControllerBase
{
    /// <summary>Cambia usuario y contraseña por un token.</summary>
    /// <response code="401">Usuario o contraseña incorrectos, o cuenta bloqueada por varios fallos seguidos.</response>
    /// <response code="429">Demasiados intentos desde la misma dirección.</response>
    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting(AuthSetup.LoginRateLimit)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<TokenDto>> Login(LoginDto dto)
    {
        // La respuesta es la misma en todos los casos para no revelar qué usuarios existen.
        if (await users.FindByNameAsync(dto.Usuario) is not { } user
            || !(await signIn.CheckPasswordSignInAsync(user, dto.Clave, lockoutOnFailure: true)).Succeeded)
        {
            return Problem(title: "Usuario o contraseña incorrectos.", statusCode: StatusCodes.Status401Unauthorized);
        }

        return tokens.Create(user, await users.GetRolesAsync(user));
    }
}
