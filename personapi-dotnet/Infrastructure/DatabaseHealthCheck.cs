using Microsoft.Extensions.Diagnostics.HealthChecks;
using personapi_dotnet.Data;

namespace personapi_dotnet.Infrastructure;

public class DatabaseHealthCheck(PersonaDbContext db) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken ct = default) =>
        await db.Database.CanConnectAsync(ct)
            ? HealthCheckResult.Healthy()
            : HealthCheckResult.Unhealthy("No hay conexión con la base de datos.");
}
