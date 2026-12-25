using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using personapi_dotnet.Models;

namespace personapi_dotnet.Controllers.Web;

[AllowAnonymous]
public class HomeController : Controller
{
    [HttpGet]
    public IActionResult Index() => View();

    // Sin [HttpGet]: también atiende los errores de un POST.
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error(int? codigo) => View(new ErrorViewModel(
        codigo ?? StatusCodes.Status500InternalServerError,
        Activity.Current?.Id ?? HttpContext.TraceIdentifier));
}
