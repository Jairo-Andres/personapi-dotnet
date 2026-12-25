using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using personapi_dotnet.Auth;
using personapi_dotnet.Contracts;
using personapi_dotnet.Services;

namespace personapi_dotnet.Controllers.Api;

/// <summary>Cuentas de usuario. Solo para administradores.</summary>
[Authorize(Roles = Roles.Administrador)]
public class UsuarioController(UsuarioService service) : ApiControllerBase
{
    /// <summary>Lista las cuentas.</summary>
    [HttpGet]
    public async Task<PagedResult<UsuarioDto>> List([FromQuery] ListQuery query, CancellationToken ct) =>
        await service.ListAsync(query, ct);

    /// <summary>Busca una cuenta.</summary>
    [HttpGet("{nombre}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UsuarioDto>> Get(string nombre) =>
        await service.GetAsync(nombre) is { } dto ? dto : NotFound();

    /// <summary>Crea una cuenta.</summary>
    /// <response code="400">Datos inválidos, o contraseña demasiado débil.</response>
    /// <response code="409">Ya hay una cuenta con ese usuario.</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UsuarioDto>> Create(UsuarioNuevoDto dto)
    {
        var result = await service.CreateAsync(dto);
        return result.Status == OperationStatus.Ok
            ? CreatedAtAction(nameof(Get), new { nombre = dto.Nombre }, await service.GetAsync(dto.Nombre))
            : ToProblem(result);
    }

    /// <summary>Cambia el rol de una cuenta y, si se envía, su contraseña. Cierra sus sesiones.</summary>
    /// <response code="400">Datos inválidos, o contraseña demasiado débil.</response>
    /// <response code="409">Es la cuenta propia o una compartida.</response>
    [HttpPut("{nombre}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult> Update(string nombre, UsuarioEdicionDto dto) =>
        ToNoContent(await service.UpdateAsync(nombre, dto, User.Identity!.Name!));

    /// <summary>Elimina una cuenta. Lo que hizo sigue en el historial.</summary>
    /// <response code="409">Es la cuenta propia o una de la configuración.</response>
    [HttpDelete("{nombre}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult> Delete(string nombre) =>
        ToNoContent(await service.DeleteAsync(nombre, User.Identity!.Name!));
}
