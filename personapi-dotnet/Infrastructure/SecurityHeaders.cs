namespace personapi_dotnet.Infrastructure;

public static class SecurityHeaders
{
    // Las páginas solo cargan recursos propios. Bootstrap incrusta sus iconos como data:.
    private const string Csp =
        "default-src 'self'; img-src 'self' data:; object-src 'none'; base-uri 'self'; form-action 'self'; frame-ancestors 'none'";

    public static IApplicationBuilder UseSecurityHeaders(this IApplicationBuilder app) => app.Use((context, next) =>
    {
        // Al empezar la respuesta, para que también las lleven los errores, que borran las cabeceras.
        context.Response.OnStarting(() =>
        {
            var headers = context.Response.Headers;
            headers.XContentTypeOptions = "nosniff";
            headers["Referrer-Policy"] = "same-origin";
            headers.XFrameOptions = "DENY";

            // Swagger UI usa scripts y estilos incrustados.
            if (!context.Request.Path.StartsWithSegments("/swagger"))
            {
                headers.ContentSecurityPolicy = Csp;
            }

            return Task.CompletedTask;
        });
        return next(context);
    });
}
