using Microsoft.EntityFrameworkCore;
using personapi_dotnet.Contracts;
using personapi_dotnet.Data;
using personapi_dotnet.Models.Entities;

namespace personapi_dotnet.Services;

public class TelefonoService(PersonaDbContext db)
{
    private IQueryable<Telefono> WithNames => db.Telefonos.Include(t => t.DuenioNavigation);

    public Task<PagedResult<TelefonoDto>> ListAsync(ListQuery query, CancellationToken ct)
    {
        var rows = WithNames;
        if (query.LikePattern() is { } like)
        {
            rows = rows.Where(t => EF.Functions.Like(t.Num, like, Paging.Escape)
                || EF.Functions.Like(t.Oper, like, Paging.Escape)
                || EF.Functions.Like(t.Duenio.ToString(), like, Paging.Escape)
                || EF.Functions.Like(t.DuenioNavigation!.Nombre + " " + t.DuenioNavigation.Apellido, like, Paging.Escape));
        }

        return rows.OrderBy(t => t.Num).ToPageAsync(query, TelefonoDto.From, ct);
    }

    public async Task<TelefonoDto?> GetAsync(string num, CancellationToken ct) =>
        await WithNames.AsNoTracking().FirstOrDefaultAsync(t => t.Num == num, ct) is { } telefono
            ? TelefonoDto.From(telefono)
            : null;

    public async Task<OperationResult> CreateAsync(TelefonoDto dto, CancellationToken ct)
    {
        if (await db.Telefonos.AnyAsync(t => t.Num == dto.Num, ct))
        {
            return OperationResult.Conflict(nameof(dto.Num), "Ese número ya está registrado.");
        }

        if (!await OwnerExistsAsync(dto, ct))
        {
            return OwnerNotFound;
        }

        var telefono = new Telefono { Num = dto.Num };
        dto.CopyTo(telefono);
        db.Telefonos.Add(telefono);
        await db.SaveChangesAsync(ct);
        dto.Version = telefono.Version;
        return OperationResult.Ok;
    }

    public async Task<OperationResult> UpdateAsync(TelefonoDto dto, CancellationToken ct)
    {
        if (await db.Telefonos.FindAsync([dto.Num], ct) is not { } telefono)
        {
            return OperationResult.NotFound;
        }

        if (!await OwnerExistsAsync(dto, ct))
        {
            return OwnerNotFound;
        }

        return await db.UpdateAsync(telefono, dto.Version, () => dto.CopyTo(telefono), ct);
    }

    public async Task<OperationResult> DeleteAsync(string num, CancellationToken ct)
    {
        if (await db.Telefonos.FindAsync([num], ct) is not { } telefono)
        {
            return OperationResult.NotFound;
        }

        db.Telefonos.Remove(telefono);
        await db.SaveChangesAsync(ct);
        return OperationResult.Ok;
    }

    private static OperationResult OwnerNotFound =>
        OperationResult.InvalidField(nameof(TelefonoDto.Duenio), "No existe una persona con esa cédula.");

    private Task<bool> OwnerExistsAsync(TelefonoDto dto, CancellationToken ct) =>
        db.Personas.AnyAsync(p => p.Cc == dto.Duenio, ct);
}
