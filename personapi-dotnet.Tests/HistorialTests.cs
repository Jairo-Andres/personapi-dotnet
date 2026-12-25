using System.Net;
using System.Net.Http.Json;
using personapi_dotnet.Contracts;

namespace personapi_dotnet.Tests;

public class HistorialTests(AppFixture app) : AppTest(app)
{
    /// <summary>Del más antiguo al más reciente, que es como se leen las pruebas.</summary>
    private async Task<List<CambioDto>> CambiosAsync(string buscar = "") =>
        [.. (await Client.GetFromJsonAsync<PagedResult<CambioDto>>($"/api/Cambio?buscar={buscar}"))!.Items.Reverse()];

    [Fact]
    public async Task Guarda_quien_hizo_que_y_los_campos_editados_pero_no_sus_valores()
    {
        var antes = DateTime.UtcNow.AddSeconds(-1);
        await Client.CrearAsync("Persona", Datos.Persona());
        var editada = Datos.Persona();
        (editada.Edad, editada.Apellido) = (31, "Secreto");
        (await Client.PutAsJsonAsync("/api/Persona/100", editada)).EnsureSuccessStatusCode();
        (await Client.DeleteAsync("/api/Persona/100")).EnsureSuccessStatusCode();

        var cambios = await CambiosAsync();

        Assert.Equal(["Creación", "Edición", "Eliminación"], cambios.Select(c => c.Accion));
        Assert.All(cambios, c =>
        {
            Assert.Equal((AppFixture.Editor, "Persona", "100"), (c.Usuario, c.Entidad, c.Clave));
            Assert.InRange(c.Fecha.ToUniversalTime(), antes, DateTime.UtcNow.AddSeconds(1));
        });
        Assert.Equal(["Apellido", "Edad"], cambios[1].Campos.Order());
        Assert.DoesNotContain("Secreto", await Client.GetStringAsync("/api/Cambio"));
    }

    [Fact]
    public async Task Lo_que_no_cambia_nada_no_se_anota()
    {
        await Client.CrearAsync("Persona", Datos.Persona());

        (await Client.PutAsJsonAsync("/api/Persona/100", Datos.Persona())).EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.Conflict, (await Client.PostAsJsonAsync("/api/Persona", Datos.Persona())).StatusCode);

        Assert.Single(await CambiosAsync());
    }

    [Fact]
    public async Task Al_borrar_una_profesion_se_anotan_tambien_sus_estudios()
    {
        await Client.CrearAsync("Persona", Datos.Persona());
        await Client.CrearAsync("Profesion", Datos.Profesion());
        await Client.CrearAsync("Estudio", Datos.Estudio());

        (await Client.DeleteAsync("/api/Profesion/1")).EnsureSuccessStatusCode();

        var borrados = (await CambiosAsync()).Where(c => c.Accion == "Eliminación").Select(c => (c.Entidad, c.Clave));
        Assert.Equal([("Estudio", "1/100"), ("Profesion", "1")], borrados.Order());
    }

    [Fact]
    public async Task Se_puede_buscar_y_un_lector_lo_consulta()
    {
        await Client.CrearAsync("Persona", Datos.Persona());
        await Client.CrearAsync("Telefono", Datos.Telefono());

        Assert.Equal("Telefono", Assert.Single(await CambiosAsync("3001234567")).Entidad);

        var lector = await App.CreateApiClientAsync(AppFixture.Lector);
        Assert.Equal(HttpStatusCode.OK, (await lector.GetAsync("/api/Cambio")).StatusCode);
    }
}
