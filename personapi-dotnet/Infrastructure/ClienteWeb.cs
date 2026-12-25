namespace personapi_dotnet.Infrastructure;

/// <summary>Sirve la interfaz Angular, que se compila en <c>wwwroot/app</c>.</summary>
public static class ClienteWeb
{
    private const string Root = "/app";
    private const string Index = "app/index.html";

    /// <summary>
    /// Los archivos compilados llevan un resumen de su contenido en el nombre: se guardan para siempre.
    /// La página que los enlaza se pide cada vez, para que un despliegue se note enseguida.
    /// </summary>
    public static StaticFileOptions StaticFiles { get; } = new()
    {
        OnPrepareResponse = file =>
        {
            if (file.File.Name == "index.html")
            {
                file.Context.Response.Headers.CacheControl = "no-cache";
            }
            else if (file.Context.Request.Path.StartsWithSegments(Root))
            {
                file.Context.Response.Headers.CacheControl = "public, max-age=31536000, immutable";
            }
        },
    };

    /// <summary>Si no se ha compilado, las páginas Razor no la enlazan.</summary>
    public static bool HasClienteWeb(this IWebHostEnvironment environment) =>
        environment.WebRootFileProvider.GetFileInfo(Index).Exists;

    /// <summary>Las rutas internas de Angular, como <c>/app/personas</c>, devuelven la misma página.</summary>
    public static void MapClienteWeb(this WebApplication app)
    {
        app.MapFallbackToFile(Root + "/{*ruta:nonfile}", Index, StaticFiles).AllowAnonymous();
        // Un archivo de una versión anterior: 404, en vez de redirigir a la página de entrada.
        app.MapFallback(Root + "/{*archivo}", () => Results.NotFound()).AllowAnonymous();
    }
}
