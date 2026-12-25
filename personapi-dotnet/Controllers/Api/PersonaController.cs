using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using personapi_dotnet.Auth;
using personapi_dotnet.Contracts;
using personapi_dotnet.Services;

namespace personapi_dotnet.Controllers.Api;

public class PersonaController(PersonaService service) : ApiControllerBase
{
    /// <summary>Lista las personas.</summary>
    [HttpGet]
    public async Task<PagedResult<PersonaDto>> List([FromQuery] ListQuery query, CancellationToken ct) =>
        await service.ListAsync(query, ct);

    /// <summary>Busca una persona.</summary>
    [HttpGet("{id:long}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PersonaDto>> Get(long id, CancellationToken ct) =>
        await service.GetAsync(id, ct) is { } dto ? dto : NotFound();

    /// <summary>Una persona con sus teléfonos y estudios.</summary>
    [HttpGet("{id:long}/ficha")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PersonaFicha>> GetFicha(long id, CancellationToken ct) =>
        await service.GetFichaAsync(id, ct) is { } ficha ? ficha : NotFound();

    /// <summary>Crea una persona.</summary>
    /// <response code="400">Datos inválidos.</response>
    /// <response code="409">Ya hay una persona con esa cédula.</response>
    [HttpPost]
    [Authorize(Roles = Roles.Editor)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PersonaDto>> Create(PersonaDto dto, CancellationToken ct)
    {
        var result = await service.CreateAsync(dto, ct);
        return result.Status == OperationStatus.Ok
            ? CreatedAtAction(nameof(Get), new { id = dto.Cc }, dto)
            : ToProblem(result);
    }

    /// <summary>Reemplaza los datos de una persona.</summary>
    /// <response code="400">Datos inválidos, o el identificador no coincide con el de la URL.</response>
    /// <response code="409">Alguien lo cambió después de la versión enviada.</response>
    [HttpPut("{id:long}")]
    [Authorize(Roles = Roles.Editor)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult> Update(long id, PersonaDto dto, CancellationToken ct)
    {
        if (id != dto.Cc)
        {
            return KeyMismatch(nameof(dto.Cc));
        }

        return ToNoContent(await service.UpdateAsync(dto, ct));
    }

    /// <summary>Elimina una persona.</summary>
    /// <response code="409">La persona tiene teléfonos o estudios registrados.</response>
    [HttpDelete("{id:long}")]
    [Authorize(Roles = Roles.Editor)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult> Delete(long id, CancellationToken ct) =>
        ToNoContent(await service.DeleteAsync(id, ct));
}
