using Microsoft.AspNetCore.Mvc;
using personapi_dotnet.Contracts;
using personapi_dotnet.Services;

namespace personapi_dotnet.Controllers.Api;

public class CambioController(CambioService service) : ApiControllerBase
{
    /// <summary>Historial de cambios, del más reciente al más antiguo.</summary>
    [HttpGet]
    public async Task<PagedResult<CambioDto>> List([FromQuery] ListQuery query, CancellationToken ct) =>
        await service.ListAsync(query, ct);
}
