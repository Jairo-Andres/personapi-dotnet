using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using personapi_dotnet.Models;
using personapi_dotnet.Services;

namespace personapi_dotnet.Controllers.Web;

[AllowAnonymous]
public class HomeController(ResumenService resumen) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct) =>
        User.Identity?.IsAuthenticated == true ? View("Panel", await resumen.GetAsync(ct)) : View();

    // Sin [HttpGet]: también atiende los errores de un POST.
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error(int? codigo) => View(new ErrorViewModel(
        codigo ?? StatusCodes.Status500InternalServerError,
        Activity.Current?.Id ?? HttpContext.TraceIdentifier));
}
