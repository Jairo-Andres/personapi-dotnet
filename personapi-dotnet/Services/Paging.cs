using Microsoft.EntityFrameworkCore;
using personapi_dotnet.Contracts;

namespace personapi_dotnet.Services;

internal static class Paging
{
    public const string Escape = @"\";

    /// <summary>Patrón LIKE para «contiene», con los comodines del usuario tratados como texto.</summary>
    public static string? LikePattern(this ListQuery query)
    {
        var text = query.Buscar?.Trim();
        return string.IsNullOrEmpty(text)
            ? null
            : "%" + text.Replace(@"\", @"\\").Replace("%", @"\%").Replace("_", @"\_").Replace("[", @"\[") + "%";
    }

    /// <summary>La consulta debe venir ordenada; si no, las páginas podrían repetir o saltar filas.</summary>
    public static async Task<PagedResult<TDto>> ToPageAsync<T, TDto>(
        this IOrderedQueryable<T> source, ListQuery query, Converter<T, TDto> map, CancellationToken ct)
        where T : class
    {
        var total = await source.CountAsync(ct);
        var rows = await source.AsNoTracking()
            .Skip((query.Pagina - 1) * query.Tamano)
            .Take(query.Tamano)
            .ToListAsync(ct);
        return new PagedResult<TDto>(rows.ConvertAll(map), total, query.Pagina, query.Tamano);
    }
}
