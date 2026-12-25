using Microsoft.EntityFrameworkCore;
using personapi_dotnet.Contracts;
using personapi_dotnet.Data;

namespace personapi_dotnet.Services;

public record Resumen(int Personas, int Profesiones, int Estudios, int Telefonos, IReadOnlyList<CambioDto> Cambios);

/// <summary>Lo que muestra la página de inicio.</summary>
public class ResumenService(PersonaDbContext db, CambioService cambios)
{
    public async Task<Resumen> GetAsync(CancellationToken ct) => new(
        await db.Personas.CountAsync(ct),
        await db.Profesions.CountAsync(ct),
        await db.Estudios.CountAsync(ct),
        await db.Telefonos.CountAsync(ct),
        (await cambios.ListAsync(new ListQuery { Tamano = 6 }, ct)).Items);
}
