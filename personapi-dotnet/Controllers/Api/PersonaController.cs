using Microsoft.AspNetCore.Mvc;
using personapi_dotnet.Contracts;
using personapi_dotnet.Services;

namespace personapi_dotnet.Controllers.Api;

public class PersonaController(PersonaService service) : ApiControllerBase
{
    /// <summary>Lista las personas.</summary>
    [HttpGet]
    public async Task<IReadOnlyList<PersonaDto>> List(CancellationToken ct) => await service.ListAsync(ct);

    /// <summary>Busca una persona.</summary>
    [HttpGet("{id:long}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PersonaDto>> Get(long id, CancellationToken ct) =>
        await service.GetAsync(id, ct) is { } dto ? dto : NotFound();

    /// <summary>Crea una persona.</summary>
    /// <response code="400">Datos inválidos.</response>
    /// <response code="409">Ya hay una persona con esa cédula.</response>
    [HttpPost]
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
    [HttpPut("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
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
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult> Delete(long id, CancellationToken ct) =>
        ToNoContent(await service.DeleteAsync(id, ct));
}
