using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using personapi_dotnet.Auth;
using personapi_dotnet.Contracts;
using personapi_dotnet.Services;

namespace personapi_dotnet.Controllers.Api;

public class EstudioController(EstudioService service) : ApiControllerBase
{
    /// <summary>Lista los estudios.</summary>
    [HttpGet]
    public async Task<PagedResult<EstudioDto>> List([FromQuery] ListQuery query, CancellationToken ct) =>
        await service.ListAsync(query, ct);

    /// <summary>Busca un estudio.</summary>
    [HttpGet("{idProf:int}/{ccPer:long}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EstudioDto>> Get(int idProf, long ccPer, CancellationToken ct) =>
        await service.GetAsync(idProf, ccPer, ct) is { } dto ? dto : NotFound();

    /// <summary>Crea un estudio.</summary>
    /// <response code="400">Datos inválidos, o la persona o la profesión no existen.</response>
    /// <response code="409">Esa persona ya tiene esa profesión.</response>
    [HttpPost]
    [Authorize(Roles = Roles.Editor)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<EstudioDto>> Create(EstudioDto dto, CancellationToken ct)
    {
        var result = await service.CreateAsync(dto, ct);
        return result.Status == OperationStatus.Ok
            ? CreatedAtAction(nameof(Get), new { idProf = dto.IdProf, ccPer = dto.CcPer }, dto)
            : ToProblem(result);
    }

    /// <summary>Reemplaza los datos de un estudio.</summary>
    /// <response code="400">Datos inválidos, o el identificador no coincide con el de la URL.</response>
    /// <response code="409">Alguien lo cambió después de la versión enviada.</response>
    [HttpPut("{idProf:int}/{ccPer:long}")]
    [Authorize(Roles = Roles.Editor)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult> Update(int idProf, long ccPer, EstudioDto dto, CancellationToken ct)
    {
        if (idProf != dto.IdProf)
        {
            return KeyMismatch(nameof(dto.IdProf));
        }

        if (ccPer != dto.CcPer)
        {
            return KeyMismatch(nameof(dto.CcPer));
        }

        return ToNoContent(await service.UpdateAsync(dto, ct));
    }

    /// <summary>Elimina un estudio.</summary>
    [HttpDelete("{idProf:int}/{ccPer:long}")]
    [Authorize(Roles = Roles.Editor)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Delete(int idProf, long ccPer, CancellationToken ct) =>
        ToNoContent(await service.DeleteAsync(idProf, ccPer, ct));
}
