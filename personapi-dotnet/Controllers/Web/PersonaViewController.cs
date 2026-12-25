using Microsoft.AspNetCore.Mvc;
using personapi_dotnet.Contracts;
using personapi_dotnet.Services;

namespace personapi_dotnet.Controllers.Web;

public class PersonaViewController(PersonaService service) : WebControllerBase
{
    public async Task<IActionResult> Index(CancellationToken ct) => View(await service.ListAsync(ct));

    public async Task<IActionResult> Details(long id, CancellationToken ct) =>
        ViewOrNotFound(await service.GetAsync(id, ct));

    [HttpGet]
    public IActionResult Create() => View();

    [HttpPost]
    public async Task<IActionResult> Create(PersonaDto dto, CancellationToken ct) =>
        ModelState.IsValid
            ? RedirectOrShowErrors(await service.CreateAsync(dto, ct), dto, "Persona creada.")
            : View(dto);

    [HttpGet]
    public async Task<IActionResult> Edit(long id, CancellationToken ct) =>
        ViewOrNotFound(await service.GetAsync(id, ct));

    [HttpPost]
    public async Task<IActionResult> Edit(PersonaDto dto, CancellationToken ct) =>
        ModelState.IsValid
            ? RedirectOrShowErrors(await service.UpdateAsync(dto, ct), dto, "Persona actualizada.")
            : View(dto);

    [HttpGet]
    public async Task<IActionResult> Delete(long id, CancellationToken ct) =>
        ViewOrNotFound(await service.GetAsync(id, ct));

    [HttpPost, ActionName(nameof(Delete))]
    public async Task<IActionResult> DeleteConfirmed(long id, CancellationToken ct)
    {
        var dto = await service.GetAsync(id, ct);
        return dto is null
            ? NotFound()
            : RedirectOrShowErrors(await service.DeleteAsync(id, ct), dto, "Persona eliminada.");
    }
}
