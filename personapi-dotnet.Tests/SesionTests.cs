using System.Net;
using System.Net.Http.Json;
using personapi_dotnet.Auth;
using personapi_dotnet.Contracts;

namespace personapi_dotnet.Tests;

/// <summary>La sesión que usa la interfaz Angular: cookie, más un token CSRF para escribir.</summary>
public class SesionTests(AppFixture app) : AppTest(app)
{
    private static Task<HttpResponseMessage> EntrarAsync(HttpClient client, string usuario, string clave = AppFixture.Clave) =>
        client.PostAsJsonAsync("/api/Sesion", new LoginDto { Usuario = usuario, Clave = clave });

    /// <summary>Hace lo mismo que HttpClient de Angular: copia la cookie en la cabecera.</summary>
    private static void UsarToken(HttpClient client, HttpResponseMessage response)
    {
        var cookie = response.Headers.GetValues("Set-Cookie").Single(c => c.StartsWith(ApiAntiforgery.CookieName + "="));
        client.DefaultRequestHeaders.Remove(ApiAntiforgery.HeaderName);
        client.DefaultRequestHeaders.Add(
            ApiAntiforgery.HeaderName, Uri.UnescapeDataString(cookie.Split(';')[0][(ApiAntiforgery.CookieName.Length + 1)..]));
    }

    [Fact]
    public async Task Sin_entrar_responde_que_no_hay_nadie()
    {
        var sesion = await App.CreateAnonymousClient().GetFromJsonAsync<SesionDto>("/api/Sesion");

        Assert.Null(sesion!.Usuario);
        Assert.False(sesion.PuedeEditar);
    }

    [Theory]
    [InlineData(AppFixture.Editor, true)]
    [InlineData(AppFixture.Lector, false)]
    public async Task Al_entrar_la_api_acepta_la_cookie(string usuario, bool puedeEditar)
    {
        using var client = App.CreateAnonymousClient();

        var sesion = await (await EntrarAsync(client, usuario)).Content.ReadFromJsonAsync<SesionDto>();

        Assert.Equal((usuario, puedeEditar), (sesion!.Usuario, sesion.PuedeEditar));
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/Persona")).StatusCode);
    }

    [Fact]
    public async Task La_cookie_de_sesion_no_se_puede_leer_desde_un_script()
    {
        var response = await EntrarAsync(App.CreateAnonymousClient(), AppFixture.Lector);

        var cookie = response.Headers.GetValues("Set-Cookie").Single(c => c.StartsWith(AuthSetup.SessionCookie + "="));
        Assert.Contains("httponly", cookie, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Lo que intentaría otra web: el navegador manda la cookie, pero no la cabecera.</summary>
    [Fact]
    public async Task Con_cookie_no_se_escribe_sin_el_token_csrf()
    {
        using var client = App.CreateAnonymousClient();
        var entrada = await EntrarAsync(client, AppFixture.Editor);

        await (await client.PostAsJsonAsync("/api/Persona", Datos.Persona())).AssertProblemaAsync(HttpStatusCode.BadRequest);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync("/api/Persona/100")).StatusCode);

        UsarToken(client, entrada);
        await client.CrearAsync("Persona", Datos.Persona());
    }

    [Fact]
    public async Task No_vale_el_token_csrf_de_otra_persona()
    {
        using var lector = App.CreateAnonymousClient();
        using var editor = App.CreateAnonymousClient();
        await EntrarAsync(editor, AppFixture.Editor);
        UsarToken(editor, await EntrarAsync(lector, AppFixture.Lector));

        await (await editor.PostAsJsonAsync("/api/Persona", Datos.Persona())).AssertProblemaAsync(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Un_lector_tampoco_escribe_con_la_cookie()
    {
        using var client = App.CreateAnonymousClient();
        UsarToken(client, await EntrarAsync(client, AppFixture.Lector));

        await (await client.PostAsJsonAsync("/api/Persona", Datos.Persona())).AssertProblemaAsync(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Al_salir_la_cookie_deja_de_servir()
    {
        using var client = App.CreateAnonymousClient();
        UsarToken(client, await EntrarAsync(client, AppFixture.Editor));

        Assert.Equal(HttpStatusCode.NoContent, (await client.DeleteAsync("/api/Sesion")).StatusCode);

        await (await client.GetAsync("/api/Persona")).AssertProblemaAsync(HttpStatusCode.Unauthorized);
    }

    /// <summary>Con la cookie, el comportamiento habitual sería redirigir a la página de entrada.</summary>
    [Fact]
    public async Task Una_cookie_que_ya_no_vale_devuelve_401()
    {
        using var client = App.CreateAnonymousClient();
        client.DefaultRequestHeaders.Add("Cookie", $"{AuthSetup.SessionCookie}=inventada");

        await (await client.GetAsync("/api/Persona")).AssertProblemaAsync(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Una_clave_incorrecta_devuelve_401() =>
        await (await EntrarAsync(App.CreateAnonymousClient(), AppFixture.Editor, "incorrecta"))
            .AssertProblemaAsync(HttpStatusCode.Unauthorized);
}
