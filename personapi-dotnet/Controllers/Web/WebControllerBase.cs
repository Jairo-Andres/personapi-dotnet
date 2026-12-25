using Microsoft.AspNetCore.Mvc;
using personapi_dotnet.Services;

namespace personapi_dotnet.Controllers.Web;

/// <summary>
/// Base de las páginas web. Exige el token antifalsificación en todo POST: así un formulario nuevo
/// queda protegido sin que nadie tenga que acordarse.
/// </summary>
[AutoValidateAntiforgeryToken]
public abstract class WebControllerBase : Controller
{
    protected IActionResult ViewOrNotFound(object? model) => model is null ? NotFound() : View(model);

    /// <summary>Vuelve a la lista si salió bien; si no, muestra el motivo en el mismo formulario.</summary>
    protected IActionResult RedirectOrShowErrors(OperationResult result, object model, string success)
    {
        switch (result.Status)
        {
            case OperationStatus.Ok:
                TempData["SuccessMessage"] = success;
                return RedirectToAction("Index");
            case OperationStatus.NotFound:
                return NotFound();
            default:
                ModelState.AddModelError(result.Field, result.Message);
                return View(model);
        }
    }
}
