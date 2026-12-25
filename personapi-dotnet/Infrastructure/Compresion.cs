using System.IO.Compression;
using Microsoft.AspNetCore.ResponseCompression;

namespace personapi_dotnet.Infrastructure;

public static class Compresion
{
    public static void AddStaticFileCompression(this IServiceCollection services)
    {
        services.AddResponseCompression(options =>
        {
            options.EnableForHttps = true;
            options.MimeTypes = [.. ResponseCompressionDefaults.MimeTypes, "image/svg+xml"];
        });
        services.Configure<BrotliCompressionProviderOptions>(options => options.Level = CompressionLevel.Optimal);
        services.Configure<GzipCompressionProviderOptions>(options => options.Level = CompressionLevel.Optimal);
    }

    /// <summary>
    /// Solo comprime archivos. Comprimir una respuesta HTTPS que mezcla un secreto con texto del visitante
    /// permite adivinar el secreto por su tamaño (ataque BREACH), y las páginas llevan el token CSRF.
    /// </summary>
    public static void UseStaticFileCompression(this IApplicationBuilder app) => app.UseWhen(
        context => Path.HasExtension(context.Request.Path) && !context.Request.Path.StartsWithSegments("/api"),
        files => files.UseResponseCompression());
}
