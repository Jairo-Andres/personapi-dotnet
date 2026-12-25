using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using personapi_dotnet.Auth;
using personapi_dotnet.Contracts;
using personapi_dotnet.Services;

namespace personapi_dotnet.Controllers.Api;

public class ProfesionController(ProfesionService service) : ApiControllerBase
{
    /// <summary>Lista las profesiones.</summary>
    [HttpGet]
    public async Task<PagedResult<ProfesionDto>> List([FromQuery] ListQuery query, CancellationToken ct) =>
        await service.ListAsync(query, ct);

    /// <summary>Busca una profesión.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProfesionDto>> Get(int id, CancellationToken ct) =>
        await service.GetAsync(id, ct) is { } dto ? dto : NotFound();

    /// <summary>Crea una profesión.</summary>
    /// <response code="400">Datos inválidos.</response>
    /// <response code="409">Ya hay una profesión con ese id.</response>
    [HttpPost]
    [Authorize(Roles = Roles.Editor)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ProfesionDto>> Create(ProfesionDto dto, CancellationToken ct)
    {
        var result = await service.CreateAsync(dto, ct);
        return result.Status == OperationStatus.Ok
            ? CreatedAtAction(nameof(Get), new { id = dto.Id }, dto)
            : ToProblem(result);
    }

    /// <summary>Reemplaza los datos de una profesión.</summary>
    /// <response code="400">Datos inválidos, o el identificador no coincide con el de la URL.</response>
    /// <response code="409">Alguien lo cambió después de la versión enviada.</response>
    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Editor)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult> Update(int id, ProfesionDto dto, CancellationToken ct)
    {
        if (id != dto.Id)
        {
            return KeyMismatch(nameof(dto.Id));
        }

        return ToNoContent(await service.UpdateAsync(dto, ct));
    }

    /// <summary>Elimina una profesión y los estudios asociados.</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Editor)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Delete(int id, CancellationToken ct) =>
        ToNoContent(await service.DeleteAsync(id, ct));
}
