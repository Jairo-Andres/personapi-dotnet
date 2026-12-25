using Microsoft.AspNetCore.Mvc;
using personapi_dotnet.Contracts;
using personapi_dotnet.Services;

namespace personapi_dotnet.Controllers.Web;

public class HistorialController(CambioService service) : WebControllerBase
{
    public async Task<IActionResult> Index(ListQuery query, CancellationToken ct) =>
        View(await service.ListAsync(ModelState.IsValid ? query : new ListQuery(), ct));
}
