using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using personapi_dotnet.Auth;
using personapi_dotnet.Contracts;

namespace personapi_dotnet.Controllers.Api;

/// <summary>
/// Sesión de la interfaz web. La guarda una cookie que los scripts no pueden leer; otros clientes usan un token.
/// </summary>
[AllowAnonymous]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class SesionController(
    SignInManager<IdentityUser> signIn, IAntiforgery antiforgery, AuthOptions options) : ApiControllerBase
{
    /// <summary>Quién ha iniciado sesión. Responde también si no hay nadie.</summary>
    [HttpGet]
    public SesionDto Get() => Current();

    /// <summary>Inicia sesión.</summary>
    /// <response code="401">Usuario o contraseña incorrectos, o cuenta bloqueada por varios fallos seguidos.</response>
    /// <response code="429">Demasiados intentos desde la misma dirección.</response>
    [HttpPost]
    [EnableRateLimiting(AuthSetup.LoginRateLimit)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<SesionDto>> Login(LoginDto dto)
    {
        var result = await signIn.PasswordSignInAsync(dto.Usuario, dto.Clave, isPersistent: false, lockoutOnFailure: true);
        if (!result.Succeeded)
        {
            return Problem(title: "Usuario o contraseña incorrectos.", statusCode: StatusCodes.Status401Unauthorized);
        }

        // El token CSRF va ligado al usuario: hay que crearlo ya con el que acaba de entrar.
        var user = await signIn.UserManager.FindByNameAsync(dto.Usuario);
        HttpContext.User = await signIn.CreateUserPrincipalAsync(user!);
        return Current();
    }

    /// <summary>Cierra la sesión.</summary>
    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> Logout()
    {
        await signIn.SignOutAsync();
        return NoContent();
    }

    private SesionDto Current()
    {
        antiforgery.IssueToken(HttpContext);
        var usuario = User.Identity?.IsAuthenticated == true ? User.Identity.Name : null;
        return new SesionDto(
            usuario,
            usuario is null ? null : Roles.Principal([.. Roles.Todos.Where(User.IsInRole)]),
            usuario is not null && options.FindSeed(usuario)?.Shared == true,
            options.LoginHint);
    }
}
