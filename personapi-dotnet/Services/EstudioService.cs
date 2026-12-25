using Microsoft.EntityFrameworkCore;
using personapi_dotnet.Contracts;
using personapi_dotnet.Data;
using personapi_dotnet.Models.Entities;

namespace personapi_dotnet.Services;

public class EstudioService(PersonaDbContext db)
{
    private IQueryable<Estudio> WithNames => db.Estudios.Include(e => e.CcPerNavigation).Include(e => e.IdProfNavigation);

    public Task<PagedResult<EstudioDto>> ListAsync(ListQuery query, CancellationToken ct)
    {
        var rows = WithNames;
        if (query.LikePattern() is { } like)
        {
            rows = rows.Where(e => EF.Functions.Like(e.CcPer.ToString(), like, Paging.Escape)
                || EF.Functions.Like(e.Univer!, like, Paging.Escape)
                || EF.Functions.Like(e.IdProfNavigation!.Nom, like, Paging.Escape)
                || EF.Functions.Like(e.CcPerNavigation!.Nombre + " " + e.CcPerNavigation.Apellido, like, Paging.Escape));
        }

        return rows.OrderBy(e => e.CcPer).ThenBy(e => e.IdProf).ToPageAsync(query, EstudioDto.From, ct);
    }

    public async Task<EstudioDto?> GetAsync(int idProf, long ccPer, CancellationToken ct) =>
        await WithNames.AsNoTracking().FirstOrDefaultAsync(e => e.IdProf == idProf && e.CcPer == ccPer, ct) is { } estudio
            ? EstudioDto.From(estudio)
            : null;

    public async Task<OperationResult> CreateAsync(EstudioDto dto, CancellationToken ct)
    {
        if (!await db.Profesions.AnyAsync(p => p.Id == dto.IdProf, ct))
        {
            return OperationResult.InvalidField(nameof(dto.IdProf), "No existe una profesión con ese id.");
        }

        if (!await db.Personas.AnyAsync(p => p.Cc == dto.CcPer, ct))
        {
            return OperationResult.InvalidField(nameof(dto.CcPer), "No existe una persona con esa cédula.");
        }

        if (await db.Estudios.AnyAsync(e => e.IdProf == dto.IdProf && e.CcPer == dto.CcPer, ct))
        {
            return OperationResult.Conflict(nameof(dto.IdProf), "Esa persona ya tiene registrada esa profesión.");
        }

        var estudio = new Estudio { IdProf = dto.IdProf, CcPer = dto.CcPer };
        dto.CopyTo(estudio);
        db.Estudios.Add(estudio);
        await db.SaveChangesAsync(ct);
        dto.Version = estudio.Version;
        return OperationResult.Ok;
    }

    public async Task<OperationResult> UpdateAsync(EstudioDto dto, CancellationToken ct)
    {
        if (await db.Estudios.FindAsync([dto.IdProf, dto.CcPer], ct) is not { } estudio)
        {
            return OperationResult.NotFound;
        }

        return await db.UpdateAsync(estudio, dto.Version, () => dto.CopyTo(estudio), ct);
    }

    public async Task<OperationResult> DeleteAsync(int idProf, long ccPer, CancellationToken ct)
    {
        if (await db.Estudios.FindAsync([idProf, ccPer], ct) is not { } estudio)
        {
            return OperationResult.NotFound;
        }

        db.Estudios.Remove(estudio);
        await db.SaveChangesAsync(ct);
        return OperationResult.Ok;
    }
}
