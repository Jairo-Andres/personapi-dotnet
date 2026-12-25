using Microsoft.EntityFrameworkCore;
using personapi_dotnet.Data;
using personapi_dotnet.Models.Entities;

namespace personapi_dotnet.Services;

internal static class Updates
{
    /// <summary>Aplica una edición, salvo que el registro ya no esté en la versión que se leyó.</summary>
    public static async Task<OperationResult> UpdateAsync(
        this PersonaDbContext db, IVersionado entity, int? expectedVersion, Action change, CancellationToken ct)
    {
        if (expectedVersion is { } version && version != entity.Version)
        {
            return OperationResult.Stale;
        }

        change();
        try
        {
            await db.SaveChangesAsync(ct);
            return OperationResult.Ok;
        }
        catch (DbUpdateConcurrencyException)
        {
            // Otra petición guardó entre la lectura y la escritura.
            return OperationResult.Stale;
        }
    }
}
