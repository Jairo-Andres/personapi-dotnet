using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using personapi_dotnet.Auth;
using personapi_dotnet.Contracts;
using personapi_dotnet.Services;

namespace personapi_dotnet.Controllers.Api;

public class ClaveController(UsuarioService service, SignInManager<IdentityUser> signIn) : ApiControllerBase
{
    /// <summary>Cambia la contraseña propia. Cierra las demás sesiones y anula los tokens anteriores.</summary>
    /// <response code="400">La actual no es correcta o la nueva es demasiado débil.</response>
    /// <response code="409">Es una cuenta compartida.</response>
    /// <response code="429">Demasiados intentos desde la misma dirección.</response>
    [HttpPut]
    [EnableRateLimiting(AuthSetup.LoginRateLimit)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult> Update(CambioClaveDto dto)
    {
        if (await signIn.UserManager.FindByNameAsync(User.Identity!.Name!) is not { } user)
        {
            return Unauthorized();
        }

        var result = await service.ChangeOwnPasswordAsync(user, dto);
        if (result.Status == OperationStatus.Ok
            && User.Identities.Any(i => i.AuthenticationType == IdentityConstants.ApplicationScheme))
        {
            // La sesión desde la que se cambia sigue abierta.
            await signIn.RefreshSignInAsync(user);
        }

        return ToNoContent(result);
    }
}
