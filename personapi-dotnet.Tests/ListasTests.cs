using System.Net.Http.Json;
using personapi_dotnet.Contracts;

namespace personapi_dotnet.Tests;

public class ListasTests(AppFixture app) : AppTest(app)
{
    private async Task CrearPersonasAsync(params (long Cc, string Nombre, string Apellido)[] personas)
    {
        foreach (var (cc, nombre, apellido) in personas)
        {
            await Client.CrearAsync("Persona", new PersonaDto { Cc = cc, Nombre = nombre, Apellido = apellido, Genero = "F" });
        }
    }

    private async Task<PagedResult<T>> ListarAsync<T>(string url) => (await Client.GetFromJsonAsync<PagedResult<T>>(url))!;

    [Fact]
    public async Task Las_paginas_no_repiten_ni_saltan_filas()
    {
        await CrearPersonasAsync((3, "C", "C"), (1, "A", "A"), (5, "E", "E"), (2, "B", "B"), (4, "D", "D"));

        var vistas = new List<long>();
        for (var pagina = 1; pagina <= 3; pagina++)
        {
            var resultado = await ListarAsync<PersonaDto>($"/api/Persona?tamano=2&pagina={pagina}");
            Assert.Equal((5, 3), (resultado.Total, resultado.Paginas));
            vistas.AddRange(resultado.Items.Select(p => p.Cc));
        }

        Assert.Equal([1, 2, 3, 4, 5], vistas);
    }

    [Theory]
    [InlineData("ana", new long[] { 1020 })]
    [InlineData("ROJAS", new long[] { 1020, 3040 })]
    [InlineData("304", new long[] { 3040 })]
    [InlineData("  ana  ", new long[] { 1020 })]
    [InlineData("nadie", new long[0])]
    public async Task Buscar_personas_por_nombre_apellido_o_cedula(string texto, long[] esperadas)
    {
        await CrearPersonasAsync((1020, "Ana", "Rojas"), (3040, "Luis", "Rojas"), (5060, "Eva", "Gil"));

        var resultado = await ListarAsync<PersonaDto>($"/api/Persona?buscar={Uri.EscapeDataString(texto)}");

        Assert.Equal(esperadas, resultado.Items.Select(p => p.Cc));
        Assert.Equal(esperadas.Length, resultado.Total);
    }

    [Theory]
    [InlineData("%")]
    [InlineData("_")]
    [InlineData("[")]
    [InlineData(@"\")]
    public async Task Los_comodines_de_sql_se_buscan_como_texto(string comodin)
    {
        await CrearPersonasAsync((1, "Ana", "Rojas"), (2, $"x{comodin}y", "Gil"));

        var resultado = await ListarAsync<PersonaDto>($"/api/Persona?buscar={Uri.EscapeDataString(comodin)}");

        Assert.Equal([2], resultado.Items.Select(p => p.Cc));
    }

    [Fact]
    public async Task Las_demas_listas_tambien_se_pueden_buscar()
    {
        await Client.CrearAsync("Persona", Datos.Persona());
        await Client.CrearAsync("Profesion", Datos.Profesion());
        await Client.CrearAsync("Profesion", new ProfesionDto { Id = 2, Nom = "Derecho" });
        await Client.CrearAsync("Estudio", Datos.Estudio());
        await Client.CrearAsync("Estudio", new EstudioDto { IdProf = 2, CcPer = 100 });
        await Client.CrearAsync("Telefono", Datos.Telefono());
        await Client.CrearAsync("Telefono", new TelefonoDto { Num = "3119999999", Oper = "Tigo", Duenio = 100 });

        Assert.Equal(1, Assert.Single((await ListarAsync<ProfesionDto>("/api/Profesion?buscar=medi")).Items).Id);
        Assert.Equal(1, Assert.Single((await ListarAsync<EstudioDto>("/api/Estudio?buscar=javeriana")).Items).IdProf);
        Assert.Equal("Tigo", Assert.Single((await ListarAsync<TelefonoDto>("/api/Telefono?buscar=311")).Items).Oper);

        // También por los nombres que se muestran, aunque estén en otra tabla.
        Assert.Equal("Ana Rojas", Assert.Single((await ListarAsync<EstudioDto>("/api/Estudio?buscar=medicina")).Items).Persona);
        Assert.NotEmpty((await ListarAsync<TelefonoDto>("/api/Telefono?buscar=ana%20ro")).Items);
    }

    [Theory]
    [InlineData("pagina=0", "Pagina")]
    [InlineData("tamano=101", "Tamano")]
    [InlineData("pagina=abc", "Pagina")]
    public async Task Los_parametros_invalidos_devuelven_400(string consulta, string campo) =>
        await (await Client.GetAsync($"/api/Persona?{consulta}")).AssertInvalidoAsync(campo);
}
