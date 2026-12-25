using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using personapi_dotnet.Auth;
using personapi_dotnet.Contracts;
using personapi_dotnet.Services;

namespace personapi_dotnet.Controllers.Web;

public class TelefonoViewController(TelefonoService service) : WebControllerBase
{
    public async Task<IActionResult> Index(ListQuery query, CancellationToken ct) =>
        View(await service.ListAsync(ModelState.IsValid ? query : new ListQuery(), ct));

    public async Task<IActionResult> Details(string num, CancellationToken ct) =>
        ViewOrNotFound(await service.GetAsync(num, ct));

    [HttpGet]
    [Authorize(Roles = Roles.Editor)]
    public IActionResult Create(long? duenio) => View(duenio is { } cc ? new TelefonoDto { Duenio = cc } : null);

    [HttpPost]
    [Authorize(Roles = Roles.Editor)]
    public async Task<IActionResult> Create(TelefonoDto dto, CancellationToken ct) =>
        ModelState.IsValid
            ? RedirectOrShowErrors(await service.CreateAsync(dto, ct), dto, "Teléfono creado.")
            : View(dto);

    [HttpGet]
    [Authorize(Roles = Roles.Editor)]
    public async Task<IActionResult> Edit(string num, CancellationToken ct) =>
        ViewOrNotFound(await service.GetAsync(num, ct));

    [HttpPost]
    [Authorize(Roles = Roles.Editor)]
    public async Task<IActionResult> Edit(TelefonoDto dto, CancellationToken ct) =>
        ModelState.IsValid
            ? RedirectOrShowErrors(await service.UpdateAsync(dto, ct), dto, "Teléfono actualizado.")
            : View(dto);

    [HttpGet]
    [Authorize(Roles = Roles.Editor)]
    public async Task<IActionResult> Delete(string num, CancellationToken ct) =>
        ViewOrNotFound(await service.GetAsync(num, ct));

    [HttpPost, ActionName(nameof(Delete))]
    [Authorize(Roles = Roles.Editor)]
    public async Task<IActionResult> DeleteConfirmed(string num, CancellationToken ct)
    {
        var dto = await service.GetAsync(num, ct);
        return dto is null
            ? NotFound()
            : RedirectOrShowErrors(await service.DeleteAsync(num, ct), dto, "Teléfono eliminado.");
    }
}
