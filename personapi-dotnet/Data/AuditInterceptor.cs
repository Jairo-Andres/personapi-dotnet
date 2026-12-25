using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using personapi_dotnet.Models.Entities;

namespace personapi_dotnet.Data;

/// <summary>
/// Anota cada cambio en la misma transacción que lo guarda: o quedan los dos o ninguno.
/// Está aquí y no en los servicios para que una operación nueva no pueda olvidarlo.
/// </summary>
public class AuditInterceptor(IHttpContextAccessor http, TimeProvider time) : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        Record(eventData.Context);
        return result;
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        Record(eventData.Context);
        return ValueTask.FromResult(result);
    }

    private void Record(DbContext? db)
    {
        var changes = db?.ChangeTracker.Entries().Select(ToCambio).OfType<Cambio>().ToList();
        if (changes is { Count: > 0 })
        {
            db!.AddRange(changes);
        }
    }

    private Cambio? ToCambio(EntityEntry entry)
    {
        var action = entry.State switch
        {
            EntityState.Added => Cambio.Creacion,
            EntityState.Modified => Cambio.Edicion,
            EntityState.Deleted => Cambio.Eliminacion,
            _ => null,
        };

        // La clave se escribe como en la ruta de la API: «1/123456» para un estudio.
        var key = entry.Entity switch
        {
            Persona p => p.Cc.ToString(),
            Profesion p => p.Id.ToString(),
            Estudio e => $"{e.IdProf}/{e.CcPer}",
            Telefono t => t.Num,
            _ => null,
        };

        return action is null || key is null
            ? null
            : new Cambio
            {
                Fecha = time.GetUtcNow().UtcDateTime,
                Usuario = http.HttpContext?.User.Identity?.Name ?? "sistema",
                Accion = action,
                Entidad = entry.Metadata.ClrType.Name,
                Clave = key,
                Campos = entry.State == EntityState.Modified
                    ? string.Join(",", entry.Properties.Where(p => p.IsModified).Select(p => p.Metadata.Name))
                    : null,
            };
    }
}
