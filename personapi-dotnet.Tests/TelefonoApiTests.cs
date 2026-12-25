using System.Net;
using System.Net.Http.Json;
using personapi_dotnet.Contracts;

namespace personapi_dotnet.Tests;

public class TelefonoApiTests(AppFixture app) : AppTest(app)
{
    [Fact]
    public async Task Crear_consultar_editar_y_eliminar()
    {
        await Client.CrearAsync("Persona", Datos.Persona(100));
        await Client.CrearAsync("Persona", Datos.Persona(200));
        await Client.CrearAsync("Telefono", Datos.Telefono());

        var cambio = new TelefonoDto { Num = "3001234567", Oper = "Tigo", Duenio = 200 };
        Assert.Equal(HttpStatusCode.NoContent, (await Client.PutAsJsonAsync("/api/Telefono/3001234567", cambio)).StatusCode);
        cambio.Version = 1;
        Assert.Equivalent(cambio, await Client.GetFromJsonAsync<TelefonoDto>("/api/Telefono/3001234567"));

        Assert.Equal(HttpStatusCode.NoContent, (await Client.DeleteAsync("/api/Telefono/3001234567")).StatusCode);
        Assert.Empty((await Client.GetFromJsonAsync<PagedResult<TelefonoDto>>("/api/Telefono"))!.Items);
    }

    [Fact]
    public async Task Crear_con_prefijo_internacional_devuelve_una_url_que_funciona()
    {
        await Client.CrearAsync("Persona", Datos.Persona());

        var response = await Client.PostAsJsonAsync("/api/Telefono", Datos.Telefono("+573001234567"));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("+573001234567", (await Client.GetFromJsonAsync<TelefonoDto>(response.Headers.Location))!.Num);
    }

    [Theory]
    [InlineData("300")]
    [InlineData("300 123 4567")]
    [InlineData("300123456789012")]
    [InlineData("telefono")]
    public async Task Crear_con_un_numero_invalido_devuelve_400(string num)
    {
        await Client.CrearAsync("Persona", Datos.Persona());

        await (await Client.PostAsJsonAsync("/api/Telefono", Datos.Telefono(num))).AssertInvalidoAsync("Num");
    }

    [Fact]
    public async Task Crear_o_editar_con_un_duenio_inexistente_devuelve_400()
    {
        await (await Client.PostAsJsonAsync("/api/Telefono", Datos.Telefono())).AssertInvalidoAsync("Duenio");

        await Client.CrearAsync("Persona", Datos.Persona());
        await Client.CrearAsync("Telefono", Datos.Telefono());
        var response = await Client.PutAsJsonAsync("/api/Telefono/3001234567", Datos.Telefono(duenio: 999));

        await response.AssertInvalidoAsync("Duenio");
    }

    [Fact]
    public async Task Crear_repetido_devuelve_409()
    {
        await Client.CrearAsync("Persona", Datos.Persona());
        await Client.CrearAsync("Telefono", Datos.Telefono());

        await (await Client.PostAsJsonAsync("/api/Telefono", Datos.Telefono())).AssertProblemaAsync(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Editar_con_otro_numero_en_la_url_devuelve_400() =>
        await (await Client.PutAsJsonAsync("/api/Telefono/3009999999", Datos.Telefono())).AssertInvalidoAsync("Num");

    [Fact]
    public async Task Lo_que_no_existe_devuelve_404()
    {
        await (await Client.GetAsync("/api/Telefono/3009999999")).AssertProblemaAsync(HttpStatusCode.NotFound);
        await (await Client.PutAsJsonAsync("/api/Telefono/3009999999", Datos.Telefono("3009999999"))).AssertProblemaAsync(HttpStatusCode.NotFound);
        await (await Client.DeleteAsync("/api/Telefono/3009999999")).AssertProblemaAsync(HttpStatusCode.NotFound);
    }
}
