using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using personapi_dotnet.Auth;
using personapi_dotnet.Contracts;
using personapi_dotnet.Services;

namespace personapi_dotnet.Controllers.Web;

public class EstudioViewController(EstudioService service) : WebControllerBase
{
    public async Task<IActionResult> Index(ListQuery query, CancellationToken ct) =>
        View(await service.ListAsync(ModelState.IsValid ? query : new ListQuery(), ct));

    public async Task<IActionResult> Details(int idProf, long ccPer, CancellationToken ct) =>
        ViewOrNotFound(await service.GetAsync(idProf, ccPer, ct));

    [HttpGet]
    [Authorize(Roles = Roles.Editor)]
    public IActionResult Create(long? ccPer) => View(ccPer is { } cc ? new EstudioDto { CcPer = cc } : null);

    [HttpPost]
    [Authorize(Roles = Roles.Editor)]
    public async Task<IActionResult> Create(EstudioDto dto, CancellationToken ct) =>
        ModelState.IsValid
            ? RedirectOrShowErrors(await service.CreateAsync(dto, ct), dto, "Estudio creado.")
            : View(dto);

    [HttpGet]
    [Authorize(Roles = Roles.Editor)]
    public async Task<IActionResult> Edit(int idProf, long ccPer, CancellationToken ct) =>
        ViewOrNotFound(await service.GetAsync(idProf, ccPer, ct));

    [HttpPost]
    [Authorize(Roles = Roles.Editor)]
    public async Task<IActionResult> Edit(EstudioDto dto, CancellationToken ct) =>
        ModelState.IsValid
            ? RedirectOrShowErrors(await service.UpdateAsync(dto, ct), dto, "Estudio actualizado.")
            : View(dto);

    [HttpGet]
    [Authorize(Roles = Roles.Editor)]
    public async Task<IActionResult> Delete(int idProf, long ccPer, CancellationToken ct) =>
        ViewOrNotFound(await service.GetAsync(idProf, ccPer, ct));

    [HttpPost, ActionName(nameof(Delete))]
    [Authorize(Roles = Roles.Editor)]
    public async Task<IActionResult> DeleteConfirmed(int idProf, long ccPer, CancellationToken ct)
    {
        var dto = await service.GetAsync(idProf, ccPer, ct);
        return dto is null
            ? NotFound()
            : RedirectOrShowErrors(await service.DeleteAsync(idProf, ccPer, ct), dto, "Estudio eliminado.");
    }
}
