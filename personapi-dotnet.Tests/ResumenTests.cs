using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using personapi_dotnet.Contracts;

namespace personapi_dotnet.Tests;

public class ResumenTests(AppFixture app) : AppTest(app)
{
    [Fact]
    public async Task Sin_datos_devuelve_ceros_y_listas_vacias()
    {
        var panel = (await Client.GetFromJsonAsync<PanelDto>("/api/Resumen"))!;

        Assert.Equal((0, 0, 0, 0), (panel.Personas, panel.Profesiones, panel.Estudios, panel.Telefonos));
        Assert.Empty(panel.Edades);
        Assert.Empty(panel.EstudiosPorAnio);
    }

    [Fact]
    public async Task Agrupa_edades_profesiones_anios_y_operadores()
    {
        (long Cc, string Genero, int? Edad)[] personas = [(1, "F", 20), (2, "F", 29), (3, "M", 25), (4, "M", 30), (5, "F", null)];
        foreach (var (cc, genero, edad) in personas)
        {
            var persona = Datos.Persona(cc);
            (persona.Genero, persona.Edad) = (genero, edad);
            await Client.CrearAsync("Persona", persona);
        }

        await Client.CrearAsync("Profesion", new ProfesionDto { Id = 1, Nom = "Medicina" });
        await Client.CrearAsync("Profesion", new ProfesionDto { Id = 2, Nom = "Derecho" });
        await Client.CrearAsync("Profesion", new ProfesionDto { Id = 3, Nom = "Sin estudios" });
        await Client.CrearAsync("Estudio", new EstudioDto { IdProf = 1, CcPer = 1, Fecha = new(2021, 5, 1) });
        await Client.CrearAsync("Estudio", new EstudioDto { IdProf = 2, CcPer = 1, Fecha = new(2020, 5, 1) });
        await Client.CrearAsync("Estudio", new EstudioDto { IdProf = 2, CcPer = 2, Fecha = new(2021, 1, 1) });
        await Client.CrearAsync("Estudio", new EstudioDto { IdProf = 2, CcPer = 3 });
        await Client.CrearAsync("Telefono", new TelefonoDto { Num = "3000000001", Oper = "Tigo", Duenio = 1 });
        await Client.CrearAsync("Telefono", new TelefonoDto { Num = "3000000002", Oper = "Claro", Duenio = 1 });
        await Client.CrearAsync("Telefono", new TelefonoDto { Num = "3000000003", Oper = "Claro", Duenio = 2 });

        var panel = (await Client.GetFromJsonAsync<PanelDto>("/api/Resumen"))!;

        Assert.Equal((5, 3, 4, 3), (panel.Personas, panel.Profesiones, panel.Estudios, panel.Telefonos));
        Assert.Equal([new GrupoEdadDto(20, 2, 1), new GrupoEdadDto(30, 0, 1)], panel.Edades);
        Assert.Equal([new ConteoDto("Derecho", 3), new ConteoDto("Medicina", 1)], panel.ProfesionesMasEstudiadas);
        Assert.Equal([new ConteoDto("2020", 1), new ConteoDto("2021", 2)], panel.EstudiosPorAnio);
        Assert.Equal([new ConteoDto("Claro", 2), new ConteoDto("Tigo", 1)], panel.Operadores);
    }

    [Fact]
    public async Task La_ficha_reune_telefonos_y_estudios()
    {
        await Client.CrearAsync("Persona", Datos.Persona());
        await Client.CrearAsync("Profesion", Datos.Profesion());
        await Client.CrearAsync("Estudio", Datos.Estudio());
        await Client.CrearAsync("Telefono", Datos.Telefono());

        var ficha = await Client.GetFromJsonAsync<JsonElement>("/api/Persona/100/ficha");

        Assert.Equal("Ana", ficha.GetProperty("persona").GetProperty("nombre").GetString());
        Assert.Equal("Medicina", ficha.GetProperty("estudios")[0].GetProperty("profesion").GetString());
        Assert.Equal("3001234567", ficha.GetProperty("telefonos")[0].GetProperty("num").GetString());
        await (await Client.GetAsync("/api/Persona/999/ficha")).AssertProblemaAsync(HttpStatusCode.NotFound);
    }
}
