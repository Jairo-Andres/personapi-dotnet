using System.Collections.Concurrent;
using System.Diagnostics;
using Azure.Monitor.OpenTelemetry.AspNetCore;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using OpenTelemetry;
using OpenTelemetry.Trace;
using personapi_dotnet.Infrastructure;

namespace personapi_dotnet.Tests;

public class TelemetriaTests(AppFixture app) : AppTest(app)
{
    /// <summary>Guarda lo que se enviaría a Application Insights.</summary>
    private sealed class Captura : BaseProcessor<Activity>
    {
        public ConcurrentQueue<Activity> Trazas { get; } = [];

        public override void OnEnd(Activity data) => Trazas.Enqueue(data);
    }

    [Theory]
    [InlineData("/api/Persona/1020304050", "/api/Persona/{id:long}")]
    [InlineData("/api/Persona?buscar=1020304050", "/api/Persona")]
    [InlineData("/PersonaView/Details/1020304050", "/PersonaView/Details")]
    [InlineData("/no-existe/1020304050", "/(sin ruta)")]
    public async Task La_cedula_no_sale_hacia_la_telemetria(string url, string ruta)
    {
        await Client.CrearAsync("Persona", Datos.Persona(1020304050));
        var captura = new Captura();
        await using var app = App.WithWebHostBuilder(builder =>
        {
            // El destino no existe: solo importa qué se enviaría.
            builder.UseSetting(Telemetry.ConnectionStringKey,
                "InstrumentationKey=00000000-0000-0000-0000-000000000000;IngestionEndpoint=http://localhost:1/");
            builder.ConfigureTestServices(services =>
            {
                services.Configure<AzureMonitorOptions>(options =>
                {
                    options.TracesPerSecond = null;
                    options.SamplingRatio = 1;
                    options.DisableOfflineStorage = true;
                });
                services.ConfigureOpenTelemetryTracerProvider(tracing => tracing.AddProcessor(captura));
            });
        });
        using var client = app.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        client.DefaultRequestHeaders.Authorization = Client.DefaultRequestHeaders.Authorization;

        await client.GetAsync(url);

        // La traza termina un instante después de que el cliente reciba la respuesta.
        Assert.True(SpinWait.SpinUntil(() => captura.Trazas.Any(t => t.Kind == ActivityKind.Server), TimeSpan.FromSeconds(10)));
        Assert.Equal(ruta, captura.Trazas.Single(t => t.Kind == ActivityKind.Server).GetTagItem("url.path"));
        Assert.All(captura.Trazas, t => Assert.DoesNotContain("1020304050",
            string.Join('\n', t.TagObjects.Select(tag => $"{tag.Key}={tag.Value}").Append(t.DisplayName))));
    }
}
