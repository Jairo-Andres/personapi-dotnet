using Azure.Monitor.OpenTelemetry.AspNetCore;
using OpenTelemetry.Instrumentation.AspNetCore;

namespace personapi_dotnet.Infrastructure;

public static class Telemetry
{
    public const string ConnectionStringKey = "APPLICATIONINSIGHTS_CONNECTION_STRING";

    /// <summary>Envía trazas, métricas y registros a Application Insights si está configurado.</summary>
    public static void AddTelemetry(this WebApplicationBuilder builder)
    {
        if (string.IsNullOrWhiteSpace(builder.Configuration[ConnectionStringKey]))
        {
            return;
        }

        builder.Services.Configure<AspNetCoreTraceInstrumentationOptions>(options =>
            options.EnrichWithHttpResponse = (activity, response) =>
            {
                activity.SetTag("url.path", SafePath(response.HttpContext));
                activity.SetTag("url.query", null);
            });

        builder.Services.AddOpenTelemetry().UseAzureMonitor(options =>
        {
            options.EnableLiveMetrics = false;
            options.TracesPerSecond = 1;
        });
    }

    /// <summary>
    /// La ruta sin sus valores, porque la de una persona lleva su cédula: «/api/Persona/{id}», no «/api/Persona/123456».
    /// </summary>
    private static string SafePath(HttpContext context)
    {
        // Las páginas de error sustituyen la ruta original; de ella no se envía nada.
        var values = context.Request.RouteValues;
        return context.GetEndpoint() switch
        {
            RouteEndpoint { RoutePattern.RawText: { } template } when template.StartsWith("api/") => "/" + template,
            not null when values.ContainsKey("controller") => $"/{values["controller"]}/{values["action"]}",
            RouteEndpoint { RoutePattern.RawText: { } template } => "/" + template.TrimStart('/'),
            _ => "/(sin ruta)",
        };
    }
}
