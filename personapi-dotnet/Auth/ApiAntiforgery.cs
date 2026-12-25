using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Identity;

namespace personapi_dotnet.Auth;

/// <summary>
/// Protege la API cuando se usa con la cookie de sesión. El navegador la envía sola, así que otra web podría
/// aprovecharla; lo que no puede hacer es leer el token y repetirlo en la cabecera.
/// </summary>
public static class ApiAntiforgery
{
    // Son los nombres que HttpClient de Angular usa por defecto.
    public const string CookieName = "XSRF-TOKEN";
    public const string HeaderName = "X-XSRF-TOKEN";

    /// <summary>Entrega al navegador un token ligado al usuario actual.</summary>
    public static void IssueToken(this IAntiforgery antiforgery, HttpContext context) =>
        context.Response.Cookies.Append(
            CookieName,
            antiforgery.GetAndStoreTokens(context).RequestToken!,
            new CookieOptions { HttpOnly = false, Secure = context.Request.IsHttps, SameSite = SameSiteMode.Strict });

    public static IApplicationBuilder UseApiAntiforgery(this IApplicationBuilder app) => app.Use(async (context, next) =>
    {
        var request = context.Request;
        var writes = !(HttpMethods.IsGet(request.Method) || HttpMethods.IsHead(request.Method)
            || HttpMethods.IsOptions(request.Method) || HttpMethods.IsTrace(request.Method));

        if (writes
            && request.Path.StartsWithSegments("/api")
            && context.User.Identities.Any(i => i.AuthenticationType == IdentityConstants.ApplicationScheme)
            && !await context.RequestServices.GetRequiredService<IAntiforgery>().IsRequestValidAsync(context))
        {
            await Results.Problem(
                title: "La sesión cambió. Recarga la página e inténtalo de nuevo.",
                statusCode: StatusCodes.Status400BadRequest).ExecuteAsync(context);
            return;
        }

        await next(context);
    });
}
