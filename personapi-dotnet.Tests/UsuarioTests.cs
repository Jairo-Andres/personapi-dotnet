using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using personapi_dotnet.Auth;
using personapi_dotnet.Contracts;

namespace personapi_dotnet.Tests;

public class UsuarioTests(AppFixture app) : AppTest(app)
{
    private const string Nueva = "Otra-Clave-2026";
    private HttpClient _admin = null!;

    public override async ValueTask InitializeAsync()
    {
        await base.InitializeAsync();
        string[] fijas = [AppFixture.Editor, AppFixture.Lector, AppFixture.Administrador, AppFixture.Compartida];
        await App.WithDbAsync(db => db.Users.Where(u => !fijas.Contains(u.UserName!)).ExecuteDeleteAsync());
        _admin = await App.CreateApiClientAsync(AppFixture.Administrador);
    }

    private Task CrearAsync(string nombre = "maria", string rol = Roles.Lector) => _admin.CrearAsync(
        "Usuario", new UsuarioNuevoDto { Nombre = nombre, Clave = AppFixture.Clave, Rol = rol });

    private Task<HttpResponseMessage> EditarAsync(string nombre, string rol, string? clave = null) =>
        _admin.PutAsJsonAsync($"/api/Usuario/{nombre}", new UsuarioEdicionDto { Rol = rol, Clave = clave });

    private async Task<HttpClient> EntrarConTokenAsync(string nombre)
    {
        var client = App.CreateAnonymousClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", await client.PedirTokenAsync(nombre));
        return client;
    }

    private static async Task<HttpClient> EntrarConCookieAsync(HttpClient client, string nombre)
    {
        client.UsarTokenCsrf((await client.PostAsJsonAsync(
            "/api/Sesion", new LoginDto { Usuario = nombre, Clave = AppFixture.Clave })).EnsureSuccessStatusCode());
        return client;
    }

    [Theory]
    [InlineData(AppFixture.Lector)]
    [InlineData(AppFixture.Editor)]
    public async Task Solo_un_administrador_ve_las_cuentas(string usuario)
    {
        using var client = await App.CreateApiClientAsync(usuario);

        await (await client.GetAsync("/api/Usuario")).AssertProblemaAsync(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task La_lista_dice_el_rol_y_que_cuentas_no_se_pueden_tocar()
    {
        await CrearAsync(rol: Roles.Editor);

        var lista = (await _admin.GetFromJsonAsync<PagedResult<UsuarioDto>>("/api/Usuario"))!.Items;

        Assert.Equal(
            [
                new(AppFixture.Administrador, Roles.Administrador, false, true),
                new(AppFixture.Compartida, Roles.Lector, true, true),
                new(AppFixture.Editor, Roles.Editor, false, true),
                new(AppFixture.Lector, Roles.Lector, false, true),
                new("maria", Roles.Editor, false, false),
            ],
            lista);
        Assert.Equal("maria", Assert.Single((await _admin.GetFromJsonAsync<PagedResult<UsuarioDto>>("/api/Usuario?buscar=ari"))!.Items).Nombre);
    }

    [Fact]
    public async Task Un_administrador_tambien_edita_datos() => await _admin.CrearAsync("Persona", Datos.Persona());

    [Fact]
    public async Task Al_cambiar_el_rol_los_tokens_anteriores_dejan_de_valer()
    {
        await CrearAsync(rol: Roles.Editor);
        using var antes = await EntrarConTokenAsync("maria");
        await antes.CrearAsync("Persona", Datos.Persona());

        Assert.Equal(HttpStatusCode.NoContent, (await EditarAsync("maria", Roles.Lector)).StatusCode);

        Assert.Equal(HttpStatusCode.Unauthorized, (await antes.DeleteAsync("/api/Persona/100")).StatusCode);
        using var despues = await EntrarConTokenAsync("maria");
        Assert.Equal(HttpStatusCode.Forbidden, (await despues.DeleteAsync("/api/Persona/100")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await despues.GetAsync("/api/Persona/100")).StatusCode);
    }

    [Fact]
    public async Task Una_cuenta_eliminada_no_puede_seguir_ni_volver_a_entrar()
    {
        await CrearAsync();
        using var client = await EntrarConTokenAsync("maria");

        Assert.Equal(HttpStatusCode.NoContent, (await _admin.DeleteAsync("/api/Usuario/maria")).StatusCode);

        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/Persona")).StatusCode);
        await Assert.ThrowsAsync<HttpRequestException>(() => client.PedirTokenAsync("maria"));
        Assert.Equal(HttpStatusCode.NotFound, (await _admin.GetAsync("/api/Usuario/maria")).StatusCode);
    }

    [Theory]
    [InlineData("", AppFixture.Clave, Roles.Lector, "Nombre")]
    [InlineData("maría pérez", AppFixture.Clave, Roles.Lector, "Nombre")]
    [InlineData("maria", "corta", Roles.Lector, "Clave")]
    [InlineData("maria", "todominusculas", Roles.Lector, "Clave")]
    [InlineData("maria", AppFixture.Clave, "Jefa", "Rol")]
    public async Task Los_datos_invalidos_senalan_el_campo(string nombre, string clave, string rol, string campo) =>
        await (await _admin.PostAsJsonAsync("/api/Usuario", new UsuarioNuevoDto { Nombre = nombre, Clave = clave, Rol = rol }))
            .AssertInvalidoAsync(campo);

    [Fact]
    public async Task No_se_repite_un_usuario_aunque_cambien_las_mayusculas()
    {
        await CrearAsync();

        await (await _admin.PostAsJsonAsync(
            "/api/Usuario", new UsuarioNuevoDto { Nombre = "MARIA", Clave = AppFixture.Clave, Rol = Roles.Lector }))
            .AssertProblemaAsync(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Una_clave_debil_no_cambia_tampoco_el_rol()
    {
        await CrearAsync();

        await (await EditarAsync("maria", Roles.Editor, "debil")).AssertInvalidoAsync("Clave");

        Assert.Equal(Roles.Lector, (await _admin.GetFromJsonAsync<UsuarioDto>("/api/Usuario/maria"))!.Rol);
    }

    [Theory]
    [InlineData(AppFixture.Administrador)] // La propia: siempre debe quedar alguien que administre.
    [InlineData(AppFixture.Compartida)]
    public async Task Hay_cuentas_que_no_se_pueden_editar_ni_eliminar(string nombre)
    {
        await (await EditarAsync(nombre, Roles.Editor)).AssertProblemaAsync(HttpStatusCode.Conflict);
        await (await _admin.DeleteAsync($"/api/Usuario/{nombre}")).AssertProblemaAsync(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Lo_que_no_existe_devuelve_404()
    {
        await (await EditarAsync("nadie", Roles.Editor)).AssertProblemaAsync(HttpStatusCode.NotFound);
        await (await _admin.DeleteAsync("/api/Usuario/nadie")).AssertProblemaAsync(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Cambiar_la_clave_propia_conserva_esta_sesion_y_cierra_las_demas()
    {
        await CrearAsync();
        await using var factory = App.WithWebHostBuilder(b => b.ConfigureTestServices(s =>
            s.Configure<SecurityStampValidatorOptions>(o => o.ValidationInterval = TimeSpan.Zero)));
        using var esta = await EntrarConCookieAsync(factory.CreateClient(), "maria");
        using var otra = await EntrarConCookieAsync(factory.CreateClient(), "maria");
        using var token = await EntrarConTokenAsync("maria");

        await (await esta.PutAsJsonAsync("/api/Clave", new CambioClaveDto { Actual = "no-es", Nueva = Nueva }))
            .AssertInvalidoAsync("Actual");
        await (await esta.PutAsJsonAsync("/api/Clave", new CambioClaveDto { Actual = AppFixture.Clave, Nueva = "debil" }))
            .AssertInvalidoAsync("Nueva");
        Assert.Equal(HttpStatusCode.OK, (await otra.GetAsync("/api/Persona")).StatusCode);

        var cambio = await esta.PutAsJsonAsync("/api/Clave", new CambioClaveDto { Actual = AppFixture.Clave, Nueva = Nueva });

        Assert.Equal(HttpStatusCode.NoContent, cambio.StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await esta.GetAsync("/api/Persona")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await otra.GetAsync("/api/Persona")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await token.GetAsync("/api/Persona")).StatusCode);
        Assert.NotEmpty(await token.PedirTokenAsync("maria", Nueva));
    }

    [Fact]
    public async Task La_clave_de_una_cuenta_compartida_no_se_cambia()
    {
        using var client = await App.CreateApiClientAsync(AppFixture.Compartida);

        await (await client.PutAsJsonAsync("/api/Clave", new CambioClaveDto { Actual = AppFixture.Clave, Nueva = Nueva }))
            .AssertProblemaAsync(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task El_historial_anota_las_cuentas_pero_solo_lo_ve_un_administrador()
    {
        await CrearAsync();
        await Assert.ThrowsAsync<HttpRequestException>(() => _admin.PedirTokenAsync("maria", "incorrecta"));
        (await EditarAsync("maria", Roles.Editor, Nueva)).EnsureSuccessStatusCode();
        (await _admin.DeleteAsync("/api/Usuario/maria")).EnsureSuccessStatusCode();

        var cambios = (await _admin.GetFromJsonAsync<PagedResult<CambioDto>>("/api/Cambio"))!.Items.Reverse();

        // Ni la entrada fallida ni los valores aparecen.
        Assert.Equal(
            ["Creación ", "Edición Contraseña", "Edición Rol", "Eliminación "],
            cambios.Select(c => $"{c.Accion} {string.Join(",", c.Campos)}"));
        Assert.All(cambios, c => Assert.Equal((AppFixture.Administrador, "Usuario", "maria"), (c.Usuario, c.Entidad, c.Clave)));
        Assert.Empty((await Client.GetFromJsonAsync<PagedResult<CambioDto>>("/api/Cambio"))!.Items);
    }
}
