using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace personapi_dotnet.Infrastructure;

/// <summary>
/// Convierte en <c>application/problem+json</c> las excepciones de la API que no se previeron.
/// Las páginas web no pasan por aquí: muestran la vista de error.
/// </summary>
public class ApiExceptionHandler(IProblemDetailsService problems) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        if (!context.Request.Path.StartsWithSegments("/api"))
        {
            return false;
        }

        // Los servicios comprueban antes de guardar, pero dos peticiones a la vez pueden pasar la
        // comprobación. Entonces responde la restricción de la base de datos, y sigue siendo un conflicto.
        var (status, title) = IsConflict(exception)
            ? (StatusCodes.Status409Conflict, "Los datos cambiaron mientras se guardaban. Consulta el estado actual y reintenta.")
            : (StatusCodes.Status500InternalServerError, "Error interno. Si se repite, avisa con el traceId.");

        context.Response.StatusCode = status;
        return await problems.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            ProblemDetails = new ProblemDetails { Status = status, Title = title },
        });
    }

    private static bool IsConflict(Exception exception) => exception switch
    {
        DbUpdateConcurrencyException => true,
        // 2601 y 2627: clave duplicada. 547: clave foránea.
        DbUpdateException { InnerException: SqlException { Number: 2601 or 2627 or 547 } } => true,
        // 19: SQLITE_CONSTRAINT.
        DbUpdateException { InnerException: SqliteException { SqliteErrorCode: 19 } } => true,
        _ => false,
    };
}
