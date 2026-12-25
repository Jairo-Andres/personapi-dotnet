using Microsoft.AspNetCore.Mvc;
using personapi_dotnet.Contracts;
using personapi_dotnet.Services;

namespace personapi_dotnet.Controllers.Api;

public class ResumenController(ResumenService service) : ApiControllerBase
{
    /// <summary>Totales y repartos: edades, profesiones, años y operadores.</summary>
    [HttpGet]
    public async Task<PanelDto> Get(CancellationToken ct) => await service.GetPanelAsync(ct);
}
