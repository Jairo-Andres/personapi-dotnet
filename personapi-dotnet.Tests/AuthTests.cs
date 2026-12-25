using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using personapi_dotnet.Auth;
using personapi_dotnet.Contracts;

namespace personapi_dotnet.Tests;

public class AuthTests(AppFixture app) : AppTest(app)
{
    private static Task<HttpResponseMessage> LoginAsync(HttpClient client, string usuario, string clave) =>
        client.PostAsJsonAsync("/api/Auth/login", new LoginDto { Usuario = usuario, Clave = clave });

    [Theory]
    [InlineData("/api/Persona")]
    [InlineData("/api/Profesion")]
    [InlineData("/api/Estudio")]
    [InlineData("/api/Telefono")]
    [InlineData("/api/Usuario")]
    public async Task Sin_token_la_api_devuelve_401(string url) =>
        await (await App.CreateAnonymousClient().GetAsync(url)).AssertProblemaAsync(HttpStatusCode.Unauthorized);

    [Fact]
    public async Task Un_lector_puede_consultar_pero_no_cambiar()
    {
        await Client.CrearAsync("Persona", Datos.Persona());
        using var lector = await App.CreateApiClientAsync(AppFixture.Lector);

        Assert.Equal(HttpStatusCode.OK, (await lector.GetAsync("/api/Persona/100")).StatusCode);
        await (await lector.DeleteAsync("/api/Persona/100")).AssertProblemaAsync(HttpStatusCode.Forbidden);
        Assert.Equal(HttpStatusCode.OK, (await Client.GetAsync("/api/Persona/100")).StatusCode);
    }

    /// <summary>Revisa todas las rutas, también las que se añadan después.</summary>
    [Fact]
    public void Toda_ruta_que_escribe_exige_un_rol_que_lo_permita()
    {
        string[] publicas =
        [
            "AuthController.Login", "CuentaController.Login", "CuentaController.Logout",
            "SesionController.Login", "SesionController.Logout",
            "ClaveController.Update", // Cada cual cambia la suya.
        ];
        var sinProteger = App.Services.GetServices<EndpointDataSource>()
            .SelectMany(source => source.Endpoints)
            .Where(e => e.Metadata.GetMetadata<HttpMethodMetadata>()?.HttpMethods is { } methods
                && methods.Any(m => m is "POST" or "PUT" or "PATCH" or "DELETE"))
            .Where(e => !e.Metadata.GetOrderedMetadata<IAuthorizeData>().Any(a => a.Roles is Roles.Editor or Roles.Administrador))
            .Select(e => e.DisplayName!)
            .Where(name => !publicas.Any(name.Contains))
            .ToList();

        Assert.Empty(sinProteger);
    }

    [Fact]
    public async Task Un_token_alterado_se_rechaza()
    {
        var token = Client.DefaultRequestHeaders.Authorization!.Parameter!;
        using var client = App.CreateAnonymousClient();
        // Cambia un carácter del contenido: la firma deja de corresponder.
        var i = token.IndexOf('.') + 5;
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer", token[..i] + (token[i] == 'A' ? 'B' : 'A') + token[(i + 1)..]);

        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/Persona")).StatusCode);
    }

    [Theory]
    [InlineData(-120, "kkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkk", HttpStatusCode.Unauthorized)] // caducado
    [InlineData(0, "otra-clave-otra-clave-otra-clave", HttpStatusCode.Unauthorized)] // firmado por otro
    [InlineData(0, "kkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkk", HttpStatusCode.OK)]
    public async Task Solo_vale_un_token_propio_y_vigente(int minutos, string clave, HttpStatusCode esperado)
    {
        var tokens = new TokenService(new AuthOptions { JwtKey = clave }, new RelojDesplazado(minutos));
        using var client = App.CreateAnonymousClient();
        await App.WithDbAsync(async db => client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer", tokens.Create(await db.Users.SingleAsync(u => u.UserName == AppFixture.Lector), []).Token));

        Assert.Equal(esperado, (await client.GetAsync("/api/Persona")).StatusCode);
    }

    [Theory]
    [InlineData(AppFixture.Editor)]
    [InlineData("no-existe")]
    public async Task Credenciales_incorrectas_devuelven_401(string usuario) =>
        await (await LoginAsync(App.CreateAnonymousClient(), usuario, "incorrecta"))
            .AssertProblemaAsync(HttpStatusCode.Unauthorized);

    [Fact]
    public async Task Cinco_fallos_seguidos_bloquean_la_cuenta_aunque_despues_se_acierte()
    {
        await using (var scope = App.Services.CreateAsyncScope())
        {
            var users = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
            var nombre = "bloqueable";
            Assert.True((await users.CreateAsync(new IdentityUser(nombre), AppFixture.Clave)).Succeeded);
        }

        using var client = App.CreateAnonymousClient();
        Assert.Equal(HttpStatusCode.OK, (await LoginAsync(client, "bloqueable", AppFixture.Clave)).StatusCode);
        for (var i = 0; i < 5; i++)
        {
            await LoginAsync(client, "bloqueable", "incorrecta");
        }

        Assert.Equal(HttpStatusCode.Unauthorized, (await LoginAsync(client, "bloqueable", AppFixture.Clave)).StatusCode);
    }

    /// <summary>Su contraseña es pública: si se bloqueara, cualquiera dejaría la demo cerrada para todos.</summary>
    [Fact]
    public async Task Una_cuenta_compartida_no_se_bloquea()
    {
        using var client = App.CreateAnonymousClient();
        for (var i = 0; i < 7; i++)
        {
            Assert.Equal(HttpStatusCode.Unauthorized, (await LoginAsync(client, AppFixture.Compartida, "incorrecta")).StatusCode);
        }

        Assert.Equal(HttpStatusCode.OK, (await LoginAsync(client, AppFixture.Compartida, AppFixture.Clave)).StatusCode);
    }

    /// <summary>La cuenta de la demo ya existía cuando se añadió la opción.</summary>
    [Fact]
    public async Task Al_arrancar_se_desbloquea_una_cuenta_que_pasa_a_ser_compartida()
    {
        await App.WithDbAsync(db => db.Users.Where(u => u.UserName == AppFixture.Compartida).ExecuteUpdateAsync(s => s
            .SetProperty(u => u.LockoutEnabled, true)
            .SetProperty(u => u.LockoutEnd, DateTimeOffset.UtcNow.AddHours(1))));

        await using var factory = App.WithWebHostBuilder(_ => { });

        Assert.Equal(HttpStatusCode.OK,
            (await LoginAsync(factory.CreateClient(), AppFixture.Compartida, AppFixture.Clave)).StatusCode);
    }

    [Fact]
    public async Task Demasiados_intentos_por_minuto_devuelven_429()
    {
        await using var factory = App.WithWebHostBuilder(b => b.UseSetting("Auth:LoginsPerMinute", "2"));
        using var client = factory.CreateClient();

        await LoginAsync(client, "no-existe", "x");
        await LoginAsync(client, "no-existe", "x");

        await (await LoginAsync(client, "no-existe", "x")).AssertProblemaAsync(HttpStatusCode.TooManyRequests);
    }

    private sealed class RelojDesplazado(int minutos) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => base.GetUtcNow().AddMinutes(minutos);
    }
}
