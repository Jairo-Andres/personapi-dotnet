using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using personapi_dotnet.Contracts;

namespace personapi_dotnet.Tests;

/// <summary>Dos personas editan lo mismo: la segunda debe enterarse, no pisar a la primera.</summary>
public class ConcurrenciaTests(AppFixture app) : AppTest(app)
{
    public override async ValueTask InitializeAsync()
    {
        await base.InitializeAsync();
        await Client.CrearAsync("Persona", Datos.Persona());
        await Client.CrearAsync("Profesion", Datos.Profesion());
        await Client.CrearAsync("Estudio", Datos.Estudio());
        await Client.CrearAsync("Telefono", Datos.Telefono());
    }

    [Fact]
    public Task Persona() => LaSegundaEdicionSeRechazaAsync<PersonaDto>(
        "/api/Persona/100", (d, texto) => d.Nombre = texto, d => d.Nombre, d => d.Version, (d, v) => d.Version = v);

    [Fact]
    public Task Profesion() => LaSegundaEdicionSeRechazaAsync<ProfesionDto>(
        "/api/Profesion/1", (d, texto) => d.Nom = texto, d => d.Nom, d => d.Version, (d, v) => d.Version = v);

    [Fact]
    public Task Estudio() => LaSegundaEdicionSeRechazaAsync<EstudioDto>(
        "/api/Estudio/1/100", (d, texto) => d.Univer = texto, d => d.Univer, d => d.Version, (d, v) => d.Version = v);

    [Fact]
    public Task Telefono() => LaSegundaEdicionSeRechazaAsync<TelefonoDto>(
        "/api/Telefono/3001234567", (d, texto) => d.Oper = texto, d => d.Oper, d => d.Version, (d, v) => d.Version = v);

    private async Task LaSegundaEdicionSeRechazaAsync<T>(
        string url, Action<T, string> editar, Func<T, string?> leer, Func<T, int?> version, Action<T, int?> ponerVersion)
    {
        var primera = (await Client.GetFromJsonAsync<T>(url))!;
        var segunda = (await Client.GetFromJsonAsync<T>(url))!;
        Assert.NotNull(version(primera));

        editar(primera, "Primera");
        Assert.Equal(HttpStatusCode.NoContent, (await Client.PutAsJsonAsync(url, primera)).StatusCode);

        editar(segunda, "Segunda");
        await (await Client.PutAsJsonAsync(url, segunda)).AssertProblemaAsync(HttpStatusCode.Conflict);
        var actual = (await Client.GetFromJsonAsync<T>(url))!;
        Assert.Equal("Primera", leer(actual));

        // Con la versión actual sí se puede, y también sin enviar ninguna.
        foreach (var valor in new[] { version(actual), null })
        {
            ponerVersion(segunda, valor);
            Assert.Equal(HttpStatusCode.NoContent, (await Client.PutAsJsonAsync(url, segunda)).StatusCode);
        }
    }

    /// <summary>Las dos leen antes de que ninguna guarde: aquí decide la base de datos.</summary>
    [Fact]
    public Task Si_coinciden_al_guardar_la_base_rechaza_la_segunda() => App.WithDbAsync(primera => App.WithDbAsync(async segunda =>
    {
        (await primera.Personas.SingleAsync()).Nombre = "Primera";
        (await segunda.Personas.SingleAsync()).Nombre = "Segunda";

        await primera.SaveChangesAsync();

        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => segunda.SaveChangesAsync());
    }));
}
