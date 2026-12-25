using Microsoft.EntityFrameworkCore;
using personapi_dotnet.Contracts;
using personapi_dotnet.Data;
using personapi_dotnet.Models.Entities;

namespace personapi_dotnet.Services;

public class ProfesionService(PersonaDbContext db)
{
    public Task<PagedResult<ProfesionDto>> ListAsync(ListQuery query, CancellationToken ct)
    {
        IQueryable<Profesion> rows = db.Profesions;
        if (query.LikePattern() is { } like)
        {
            rows = rows.Where(p => EF.Functions.Like(p.Nom, like, Paging.Escape)
                || EF.Functions.Like(p.Des!, like, Paging.Escape));
        }

        return rows.OrderBy(p => p.Id).ToPageAsync(query, ProfesionDto.From, ct);
    }

    public async Task<ProfesionDto?> GetAsync(int id, CancellationToken ct) =>
        await db.Profesions.FindAsync([id], ct) is { } profesion ? ProfesionDto.From(profesion) : null;

    /// <summary>Todas, para elegir una en un formulario.</summary>
    public async Task<IReadOnlyList<ProfesionDto>> AllAsync(CancellationToken ct) =>
        (await db.Profesions.AsNoTracking().OrderBy(p => p.Nom).ToListAsync(ct)).ConvertAll(ProfesionDto.From);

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
        dto.Version = profesion.Version;
        return OperationResult.Ok;
    }

    public async Task<OperationResult> UpdateAsync(ProfesionDto dto, CancellationToken ct)
    {
        if (await db.Profesions.FindAsync([dto.Id], ct) is not { } profesion)
        {
            return OperationResult.NotFound;
        }

        return await db.UpdateAsync(profesion, dto.Version, () => dto.CopyTo(profesion), ct);
    }

    /// <summary>Los estudios asociados se borran con ella (ON DELETE CASCADE).</summary>
    public async Task<OperationResult> DeleteAsync(int id, CancellationToken ct)
    {
        if (await db.Profesions.FindAsync([id], ct) is not { } profesion)
        {
            return OperationResult.NotFound;
        }

        // La base los borraría igual; se cargan para que cada uno quede en el historial.
        await db.Estudios.Where(e => e.IdProf == id).LoadAsync(ct);
        db.Profesions.Remove(profesion);
        await db.SaveChangesAsync(ct);
        return OperationResult.Ok;
    }
}
