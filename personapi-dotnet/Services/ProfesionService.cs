using Microsoft.EntityFrameworkCore;
using personapi_dotnet.Contracts;
using personapi_dotnet.Data;
using personapi_dotnet.Models.Entities;

namespace personapi_dotnet.Services;

public class ProfesionService(PersonaDbContext db)
{
    public async Task<IReadOnlyList<ProfesionDto>> ListAsync(CancellationToken ct) =>
        (await db.Profesions.AsNoTracking().OrderBy(p => p.Id).ToListAsync(ct)).ConvertAll(ProfesionDto.From);

    public async Task<ProfesionDto?> GetAsync(int id, CancellationToken ct) =>
        await db.Profesions.FindAsync([id], ct) is { } profesion ? ProfesionDto.From(profesion) : null;

    public async Task<OperationResult> CreateAsync(ProfesionDto dto, CancellationToken ct)
    {
        if (await db.Profesions.AnyAsync(p => p.Id == dto.Id, ct))
        {
            return OperationResult.Conflict(nameof(dto.Id), "Ya hay una profesión registrada con ese id.");
        }

        var profesion = new Profesion { Id = dto.Id };
        dto.CopyTo(profesion);
        db.Profesions.Add(profesion);
        await db.SaveChangesAsync(ct);
        return OperationResult.Ok;
    }

    public async Task<OperationResult> UpdateAsync(ProfesionDto dto, CancellationToken ct)
    {
        if (await db.Profesions.FindAsync([dto.Id], ct) is not { } profesion)
        {
            return OperationResult.NotFound;
        }

        dto.CopyTo(profesion);
        await db.SaveChangesAsync(ct);
        return OperationResult.Ok;
    }

    /// <summary>Los estudios asociados se borran con ella: lo hace la base de datos (ON DELETE CASCADE).</summary>
    public async Task<OperationResult> DeleteAsync(int id, CancellationToken ct)
    {
        if (await db.Profesions.FindAsync([id], ct) is not { } profesion)
        {
            return OperationResult.NotFound;
        }

        db.Profesions.Remove(profesion);
        await db.SaveChangesAsync(ct);
        return OperationResult.Ok;
    }
}
