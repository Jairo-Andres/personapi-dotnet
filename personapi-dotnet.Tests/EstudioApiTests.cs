using System.Net;
using System.Net.Http.Json;
using personapi_dotnet.Contracts;

namespace personapi_dotnet.Tests;

public class EstudioApiTests(AppFixture app) : AppTest(app)
{
    private async Task CrearPersonaYProfesionAsync()
    {
        await Client.CrearAsync("Persona", Datos.Persona());
        await Client.CrearAsync("Profesion", Datos.Profesion());
    }

    [Fact]
    public async Task Crear_consultar_editar_y_eliminar()
    {
        await CrearPersonaYProfesionAsync();
        await Client.CrearAsync("Estudio", Datos.Estudio());
        var creado = Datos.Estudio();
        creado.Version = 0;
        Assert.Equivalent(creado, await Client.GetFromJsonAsync<EstudioDto>("/api/Estudio/1/100"));

        var cambio = new EstudioDto { IdProf = 1, CcPer = 100, Univer = "Nacional" };
        Assert.Equal(HttpStatusCode.NoContent, (await Client.PutAsJsonAsync("/api/Estudio/1/100", cambio)).StatusCode);
        cambio.Version = 1;
        Assert.Equivalent(cambio, await Client.GetFromJsonAsync<EstudioDto>("/api/Estudio/1/100"));

        Assert.Equal(HttpStatusCode.NoContent, (await Client.DeleteAsync("/api/Estudio/1/100")).StatusCode);
        Assert.Empty((await Client.GetFromJsonAsync<PagedResult<EstudioDto>>("/api/Estudio"))!.Items);
    }

    [Theory]
    [InlineData(9, 100, "IdProf")]
    [InlineData(1, 999, "CcPer")]
    public async Task Crear_con_una_referencia_inexistente_devuelve_400(int idProf, long ccPer, string campo)
    {
        await CrearPersonaYProfesionAsync();

        var response = await Client.PostAsJsonAsync("/api/Estudio", Datos.Estudio(idProf, ccPer));

        await response.AssertInvalidoAsync(campo);
    }

    [Fact]
    public async Task Crear_repetido_devuelve_409()
    {
        await CrearPersonaYProfesionAsync();
        await Client.CrearAsync("Estudio", Datos.Estudio());

        var response = await Client.PostAsJsonAsync("/api/Estudio", Datos.Estudio());

        await response.AssertProblemaAsync(HttpStatusCode.Conflict);
    }

    [Theory]
    [InlineData("/api/Estudio/2/100", "IdProf")]
    [InlineData("/api/Estudio/1/200", "CcPer")]
    public async Task Editar_con_otra_clave_en_la_url_devuelve_400(string url, string campo) =>
        await (await Client.PutAsJsonAsync(url, Datos.Estudio())).AssertInvalidoAsync(campo);

    [Fact]
    public async Task Lo_que_no_existe_devuelve_404()
    {
        await (await Client.GetAsync("/api/Estudio/9/9")).AssertProblemaAsync(HttpStatusCode.NotFound);
        await (await Client.PutAsJsonAsync("/api/Estudio/9/9", Datos.Estudio(9, 9))).AssertProblemaAsync(HttpStatusCode.NotFound);
        await (await Client.DeleteAsync("/api/Estudio/9/9")).AssertProblemaAsync(HttpStatusCode.NotFound);
    }
}
