using Microsoft.AspNetCore.Mvc;
using personapi_dotnet.Services;

namespace personapi_dotnet.Infrastructure;

/// <summary>Últimos cambios de un registro, para su página de detalles.</summary>
public class HistorialViewComponent(CambioService cambios) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync(string entidad, string clave) =>
        View(await cambios.LatestAsync(entidad, clave, count: 5, HttpContext.RequestAborted));
}
