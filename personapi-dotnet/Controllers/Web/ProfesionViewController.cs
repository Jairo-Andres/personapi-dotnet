using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using personapi_dotnet.Auth;
using personapi_dotnet.Contracts;
using personapi_dotnet.Services;

namespace personapi_dotnet.Controllers.Web;

public class ProfesionViewController(ProfesionService service) : WebControllerBase
{
    public async Task<IActionResult> Index(ListQuery query, CancellationToken ct) =>
        View(await service.ListAsync(ModelState.IsValid ? query : new ListQuery(), ct));

    public async Task<IActionResult> Details(int id, CancellationToken ct) =>
        ViewOrNotFound(await service.GetAsync(id, ct));

    [HttpGet]
    [Authorize(Roles = Roles.Editor)]
    public IActionResult Create() => View();

    [HttpPost]
    [Authorize(Roles = Roles.Editor)]
    public async Task<IActionResult> Create(ProfesionDto dto, CancellationToken ct) =>
        ModelState.IsValid
            ? RedirectOrShowErrors(await service.CreateAsync(dto, ct), dto, "Profesión creada.")
            : View(dto);

    [HttpGet]
    [Authorize(Roles = Roles.Editor)]
    public async Task<IActionResult> Edit(int id, CancellationToken ct) =>
        ViewOrNotFound(await service.GetAsync(id, ct));

    [HttpPost]
    [Authorize(Roles = Roles.Editor)]
    public async Task<IActionResult> Edit(ProfesionDto dto, CancellationToken ct) =>
        ModelState.IsValid
            ? RedirectOrShowErrors(await service.UpdateAsync(dto, ct), dto, "Profesión actualizada.")
            : View(dto);

    [HttpGet]
    [Authorize(Roles = Roles.Editor)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct) =>
        ViewOrNotFound(await service.GetAsync(id, ct));

    [HttpPost, ActionName(nameof(Delete))]
    [Authorize(Roles = Roles.Editor)]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
    {
        var dto = await service.GetAsync(id, ct);
        return dto is null
            ? NotFound()
            : RedirectOrShowErrors(await service.DeleteAsync(id, ct), dto, "Profesión eliminada.");
    }
}
