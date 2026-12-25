using System.Net;
using System.Net.Http.Json;
using personapi_dotnet.Contracts;

namespace personapi_dotnet.Tests;

public class PersonaApiTests(AppFixture app) : AppTest(app)
{
    [Fact]
    public async Task Crear_devuelve_201_y_la_url_del_recurso()
    {
        var response = await Client.PostAsJsonAsync("/api/Persona", Datos.Persona());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var persona = await Client.GetFromJsonAsync<PersonaDto>(response.Headers.Location);
        var esperada = Datos.Persona();
        esperada.Version = 0;
        Assert.Equivalent(esperada, persona);
    }

    [Fact]
    public async Task Listar_devuelve_todas_ordenadas_por_cedula()
    {
        await Client.CrearAsync("Persona", Datos.Persona(200));
        await Client.CrearAsync("Persona", Datos.Persona(100));

        var personas = await Client.GetFromJsonAsync<PagedResult<PersonaDto>>("/api/Persona");

        Assert.Equal([100, 200], personas!.Items.Select(p => p.Cc));
    }

    [Fact]
    public async Task Crear_con_cedula_repetida_devuelve_409()
    {
        await Client.CrearAsync("Persona", Datos.Persona());

        var response = await Client.PostAsJsonAsync("/api/Persona", Datos.Persona());

        await response.AssertProblemaAsync(HttpStatusCode.Conflict);
    }

    public static TheoryData<string, object?> Invalidos => new()
    {
        { "Cc", 0 },
        { "Cc", 10_000_000_000 },
        { "Nombre", "" },
        { "Nombre", new string('a', 46) },
        { "Apellido", "   " },
        { "Genero", "Z" },
        { "Genero", "" },
        { "Edad", -5 },
        { "Edad", 131 },
    };

    [Theory]
    [MemberData(nameof(Invalidos))]
    public async Task Crear_con_un_dato_invalido_devuelve_400_y_senala_el_campo(string campo, object? valor)
    {
        var datos = new Dictionary<string, object?>
        {
            ["Cc"] = 100,
            ["Nombre"] = "Ana",
            ["Apellido"] = "Rojas",
            ["Genero"] = "F",
            ["Edad"] = 30,
        };
        datos[campo] = valor;

        var response = await Client.PostAsJsonAsync("/api/Persona", datos);

        await response.AssertInvalidoAsync(campo);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(130)]
    [InlineData(null)]
    public async Task Crear_acepta_los_limites_de_edad(int? edad)
    {
        var persona = Datos.Persona();
        persona.Edad = edad;

        await Client.CrearAsync("Persona", persona);
    }

    [Fact]
    public async Task Editar_reemplaza_los_datos()
    {
        await Client.CrearAsync("Persona", Datos.Persona());
        var cambio = Datos.Persona();
        cambio.Nombre = "Begoña";
        cambio.Edad = null;

        var response = await Client.PutAsJsonAsync("/api/Persona/100", cambio);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        cambio.Version = 1;
        Assert.Equivalent(cambio, await Client.GetFromJsonAsync<PersonaDto>("/api/Persona/100"));
    }

    [Fact]
    public async Task Editar_con_otra_cedula_en_la_url_devuelve_400()
    {
        await Client.CrearAsync("Persona", Datos.Persona());

        var response = await Client.PutAsJsonAsync("/api/Persona/999", Datos.Persona());

        await response.AssertInvalidoAsync("Cc");
    }

    [Fact]
    public async Task Lo_que_no_existe_devuelve_404()
    {
        await (await Client.GetAsync("/api/Persona/999")).AssertProblemaAsync(HttpStatusCode.NotFound);
        await (await Client.PutAsJsonAsync("/api/Persona/999", Datos.Persona(999))).AssertProblemaAsync(HttpStatusCode.NotFound);
        await (await Client.DeleteAsync("/api/Persona/999")).AssertProblemaAsync(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Eliminar_devuelve_204_y_desaparece()
    {
        await Client.CrearAsync("Persona", Datos.Persona());

        Assert.Equal(HttpStatusCode.NoContent, (await Client.DeleteAsync("/api/Persona/100")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await Client.GetAsync("/api/Persona/100")).StatusCode);
    }

    [Fact]
    public async Task Eliminar_con_telefonos_devuelve_409_y_no_borra_nada()
    {
        await Client.CrearAsync("Persona", Datos.Persona());
        await Client.CrearAsync("Telefono", Datos.Telefono());

        var response = await Client.DeleteAsync("/api/Persona/100");

        await response.AssertProblemaAsync(HttpStatusCode.Conflict);
        Assert.Equal(HttpStatusCode.OK, (await Client.GetAsync("/api/Persona/100")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await Client.GetAsync("/api/Telefono/3001234567")).StatusCode);
    }

    [Fact]
    public async Task Eliminar_con_estudios_devuelve_409()
    {
        await Client.CrearAsync("Persona", Datos.Persona());
        await Client.CrearAsync("Profesion", Datos.Profesion());
        await Client.CrearAsync("Estudio", Datos.Estudio());

        var response = await Client.DeleteAsync("/api/Persona/100");

        await response.AssertProblemaAsync(HttpStatusCode.Conflict);
    }
}
