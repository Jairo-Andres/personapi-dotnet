using Microsoft.EntityFrameworkCore;
using personapi_dotnet.Contracts;
using personapi_dotnet.Data;
using personapi_dotnet.Models.Entities;

namespace personapi_dotnet.Services;

public class TelefonoService(PersonaDbContext db)
{
    public async Task<IReadOnlyList<TelefonoDto>> ListAsync(CancellationToken ct) =>
        (await db.Telefonos.AsNoTracking().OrderBy(t => t.Num).ToListAsync(ct)).ConvertAll(TelefonoDto.From);

    public async Task<TelefonoDto?> GetAsync(string num, CancellationToken ct) =>
        await db.Telefonos.FindAsync([num], ct) is { } telefono ? TelefonoDto.From(telefono) : null;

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

        dto.CopyTo(telefono);
        await db.SaveChangesAsync(ct);
        return OperationResult.Ok;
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
        OperationResult.InvalidReference(nameof(TelefonoDto.Duenio), "No existe una persona con esa cédula.");

    private Task<bool> OwnerExistsAsync(TelefonoDto dto, CancellationToken ct) =>
        db.Personas.AnyAsync(p => p.Cc == dto.Duenio, ct);
}
