using System.Net;
using System.Net.Http.Json;
using personapi_dotnet.Contracts;

namespace personapi_dotnet.Tests;

public class ProfesionApiTests(AppFixture app) : AppTest(app)
{
    [Fact]
    public async Task Crear_consultar_y_editar()
    {
        await Client.CrearAsync("Profesion", Datos.Profesion());
        var cambio = new ProfesionDto { Id = 1, Nom = "Enfermería" };

        Assert.Equal(HttpStatusCode.NoContent, (await Client.PutAsJsonAsync("/api/Profesion/1", cambio)).StatusCode);

        cambio.Version = 1;
        Assert.Equivalent(cambio, await Client.GetFromJsonAsync<ProfesionDto>("/api/Profesion/1"));
        Assert.Single((await Client.GetFromJsonAsync<PagedResult<ProfesionDto>>("/api/Profesion"))!.Items);
    }

    [Fact]
    public async Task Crear_con_id_repetido_devuelve_409()
    {
        await Client.CrearAsync("Profesion", Datos.Profesion());

        var response = await Client.PostAsJsonAsync("/api/Profesion", Datos.Profesion());

        await response.AssertProblemaAsync(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Crear_sin_nombre_devuelve_400() =>
        await (await Client.PostAsJsonAsync("/api/Profesion", new { Id = 1, Nom = "" })).AssertInvalidoAsync("Nom");

    [Fact]
    public async Task Editar_con_otro_id_en_la_url_devuelve_400() =>
        await (await Client.PutAsJsonAsync("/api/Profesion/2", Datos.Profesion())).AssertInvalidoAsync("Id");

    [Fact]
    public async Task Lo_que_no_existe_devuelve_404()
    {
        await (await Client.GetAsync("/api/Profesion/9")).AssertProblemaAsync(HttpStatusCode.NotFound);
        await (await Client.PutAsJsonAsync("/api/Profesion/9", Datos.Profesion(9))).AssertProblemaAsync(HttpStatusCode.NotFound);
        await (await Client.DeleteAsync("/api/Profesion/9")).AssertProblemaAsync(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Eliminar_borra_tambien_sus_estudios_pero_no_a_la_persona()
    {
        await Client.CrearAsync("Persona", Datos.Persona());
        await Client.CrearAsync("Profesion", Datos.Profesion());
        await Client.CrearAsync("Estudio", Datos.Estudio());

        Assert.Equal(HttpStatusCode.NoContent, (await Client.DeleteAsync("/api/Profesion/1")).StatusCode);

        Assert.Empty((await Client.GetFromJsonAsync<PagedResult<EstudioDto>>("/api/Estudio"))!.Items);
        Assert.Equal(HttpStatusCode.OK, (await Client.GetAsync("/api/Persona/100")).StatusCode);
    }
}
