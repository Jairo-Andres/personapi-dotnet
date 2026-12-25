using Microsoft.EntityFrameworkCore;
using personapi_dotnet.Contracts;
using personapi_dotnet.Data;
using personapi_dotnet.Models.Entities;

namespace personapi_dotnet.Services;

/// <summary>Consulta el historial. Lo escribe <see cref="AuditInterceptor"/>.</summary>
public class CambioService(PersonaDbContext db)
{
    /// <summary>Del más reciente al más antiguo.</summary>
    public Task<PagedResult<CambioDto>> ListAsync(ListQuery query, CancellationToken ct)
    {
        IQueryable<Cambio> rows = db.Cambios;
        if (query.LikePattern() is { } like)
        {
            rows = rows.Where(c => EF.Functions.Like(c.Usuario, like, Paging.Escape)
                || EF.Functions.Like(c.Accion, like, Paging.Escape)
                || EF.Functions.Like(c.Entidad, like, Paging.Escape)
                || EF.Functions.Like(c.Clave, like, Paging.Escape));
        }

        return rows.OrderByDescending(c => c.Id).ToPageAsync(query, CambioDto.From, ct);
    }

    /// <summary>Los últimos cambios de un registro.</summary>
    public async Task<IReadOnlyList<CambioDto>> LatestAsync(string entidad, string clave, int count, CancellationToken ct)
    {
        var rows = await db.Cambios.AsNoTracking()
            .Where(c => c.Entidad == entidad && c.Clave == clave)
            .OrderByDescending(c => c.Id)
            .Take(count)
            .ToListAsync(ct);
        return rows.ConvertAll(CambioDto.From);
    }
}
