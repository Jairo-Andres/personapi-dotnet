using Microsoft.EntityFrameworkCore;
using personapi_dotnet.Contracts;
using personapi_dotnet.Data;

namespace personapi_dotnet.Services;

public record Resumen(int Personas, int Profesiones, int Estudios, int Telefonos, IReadOnlyList<CambioDto> Cambios);

/// <summary>Lo que muestran las páginas de inicio.</summary>
public class ResumenService(PersonaDbContext db, CambioService cambios)
{
    public async Task<Resumen> GetAsync(CancellationToken ct) => new(
        await db.Personas.CountAsync(ct),
        await db.Profesions.CountAsync(ct),
        await db.Estudios.CountAsync(ct),
        await db.Telefonos.CountAsync(ct),
        (await cambios.ListAsync(new ListQuery { Tamano = 6 }, ct)).Items);

    public async Task<PanelDto> GetPanelAsync(CancellationToken ct)
    {
        var edades = await db.Personas
            .Where(p => p.Edad != null)
            .GroupBy(p => new { Decada = p.Edad!.Value / 10, p.Genero })
            .Select(g => new { g.Key.Decada, g.Key.Genero, Total = g.Count() })
            .ToListAsync(ct);
        var profesiones = await db.Profesions
            .Where(p => p.Estudios.Count > 0)
            .OrderByDescending(p => p.Estudios.Count).ThenBy(p => p.Nom)
            .Take(8)
            .Select(p => new ConteoDto(p.Nom, p.Estudios.Count))
            .ToListAsync(ct);
        var anios = await db.Estudios
            .Where(e => e.Fecha != null)
            .GroupBy(e => e.Fecha!.Value.Year)
            .Select(g => new { Anio = g.Key, Total = g.Count() })
            .OrderBy(g => g.Anio)
            .ToListAsync(ct);
        var operadores = await db.Telefonos
            .GroupBy(t => t.Oper)
            .Select(g => new { Nombre = g.Key, Total = g.Count() })
            .OrderByDescending(g => g.Total).ThenBy(g => g.Nombre)
            .ToListAsync(ct);

        return new PanelDto(
            await db.Personas.CountAsync(ct),
            await db.Profesions.CountAsync(ct),
            await db.Estudios.CountAsync(ct),
            await db.Telefonos.CountAsync(ct),
            [.. edades.GroupBy(e => e.Decada).OrderBy(g => g.Key).Select(g => new GrupoEdadDto(
                g.Key * 10,
                g.Where(e => e.Genero == "F").Sum(e => e.Total),
                g.Where(e => e.Genero == "M").Sum(e => e.Total)))],
            profesiones,
            anios.ConvertAll(a => new ConteoDto(a.Anio.ToString(), a.Total)),
            operadores.ConvertAll(o => new ConteoDto(o.Nombre, o.Total)));
    }
}
