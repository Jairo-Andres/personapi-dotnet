using System.Net;
using Microsoft.AspNetCore.Hosting;

namespace personapi_dotnet.Tests;

/// <summary>Cómo se sirve la interfaz Angular. Usa archivos inventados para no depender de Node.</summary>
public sealed class ClienteWebTests(AppFixture app) : AppTest(app)
{
    [Fact]
    public async Task Las_rutas_internas_devuelven_la_pagina_y_los_archivos_se_guardan_en_cache()
    {
        var raiz = Directory.CreateTempSubdirectory("personapi_web_");
        try
        {
            var carpeta = raiz.CreateSubdirectory("app").FullName;
            await File.WriteAllTextAsync(Path.Combine(carpeta, "index.html"), "<app-raiz>");
            await File.WriteAllTextAsync(Path.Combine(carpeta, "main-ABC123.js"), "1");
            await using var factory = App.WithWebHostBuilder(b => b.UseWebRoot(raiz.FullName));
            using var client = factory.CreateClient();

            foreach (var ruta in new[] { "/app", "/app/", "/app/personas/123456" })
            {
                var pagina = await client.GetAsync(ruta);
                Assert.Equal("<app-raiz>", await pagina.Content.ReadAsStringAsync());
                Assert.True(pagina.Headers.CacheControl!.NoCache);
            }

            Assert.Contains("immutable", (await client.GetAsync("/app/main-ABC123.js")).Headers.CacheControl!.ToString());
            Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync("/app/main-ANTERIOR.js")).StatusCode);
            Assert.Contains("href=\"/app/\"", await client.GetStringAsync("/"));

            // Los archivos viajan comprimidos; las páginas no, porque llevan el token CSRF.
            client.DefaultRequestHeaders.Add("Accept-Encoding", "br");
            Assert.Equal(["br"], (await client.GetAsync("/app/main-ABC123.js")).Content.Headers.ContentEncoding);
            Assert.Empty((await client.GetAsync("/Cuenta/Login")).Content.Headers.ContentEncoding);
        }
        finally
        {
            raiz.Delete(recursive: true);
        }
    }
}
