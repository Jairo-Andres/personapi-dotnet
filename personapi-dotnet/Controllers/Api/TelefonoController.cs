using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using personapi_dotnet.Auth;
using personapi_dotnet.Contracts;
using personapi_dotnet.Services;

namespace personapi_dotnet.Controllers.Api;

public class TelefonoController(TelefonoService service) : ApiControllerBase
{
    /// <summary>Lista los teléfonos.</summary>
    [HttpGet]
    public async Task<PagedResult<TelefonoDto>> List([FromQuery] ListQuery query, CancellationToken ct) =>
        await service.ListAsync(query, ct);

    /// <summary>Busca un teléfono.</summary>
    [HttpGet("{num}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TelefonoDto>> Get(string num, CancellationToken ct) =>
        await service.GetAsync(num, ct) is { } dto ? dto : NotFound();

    /// <summary>Crea un teléfono.</summary>
    /// <response code="400">Datos inválidos, o el dueño no existe.</response>
    /// <response code="409">Ese número ya está registrado.</response>
    [HttpPost]
    [Authorize(Roles = Roles.Editor)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TelefonoDto>> Create(TelefonoDto dto, CancellationToken ct)
    {
        var result = await service.CreateAsync(dto, ct);
        return result.Status == OperationStatus.Ok
            ? CreatedAtAction(nameof(Get), new { num = dto.Num }, dto)
            : ToProblem(result);
    }

    /// <summary>Reemplaza los datos de un teléfono.</summary>
    /// <response code="400">Datos inválidos, el dueño no existe, o el identificador no coincide con el de la URL.</response>
    /// <response code="409">Alguien lo cambió después de la versión enviada.</response>
    [HttpPut("{num}")]
    [Authorize(Roles = Roles.Editor)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult> Update(string num, TelefonoDto dto, CancellationToken ct)
    {
        if (num != dto.Num)
        {
            return KeyMismatch(nameof(dto.Num));
        }

        return ToNoContent(await service.UpdateAsync(dto, ct));
    }

    /// <summary>Elimina un teléfono.</summary>
    [HttpDelete("{num}")]
    [Authorize(Roles = Roles.Editor)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Delete(string num, CancellationToken ct) =>
        ToNoContent(await service.DeleteAsync(num, ct));
}
