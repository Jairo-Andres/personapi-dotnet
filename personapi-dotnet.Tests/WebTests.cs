using System.Net;
using System.Net.Http.Json;
using System.Text.RegularExpressions;
using personapi_dotnet.Contracts;

namespace personapi_dotnet.Tests;

public partial class WebTests(AppFixture app) : AppTest(app)
{
    [GeneratedRegex("""name="__RequestVerificationToken" type="hidden" value="([^"]+)""")]
    private static partial Regex Token();

    /// <summary>Abre el formulario y lo envía como un navegador: con su token y su cookie.</summary>
    private async Task<HttpResponseMessage> EnviarAsync(string url, Dictionary<string, string> campos)
    {
        var html = await Client.GetStringAsync(url);
        var token = Token().Match(html);
        Assert.True(token.Success, "El formulario no incluye el token antifalsificación.");
        campos["__RequestVerificationToken"] = token.Groups[1].Value;
        return await Client.PostAsync(url, new FormUrlEncodedContent(campos));
    }

    private static async Task<string> HtmlAsync(HttpResponseMessage response) =>
        WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());

    private static Dictionary<string, string> FormularioPersona(string edad = "30") =>
        new() { ["Cc"] = "100", ["Nombre"] = "Ana", ["Apellido"] = "Rojas", ["Genero"] = "F", ["Edad"] = edad };

    private async Task CrearDatosAsync()
    {
        await Client.CrearAsync("Persona", Datos.Persona());
        await Client.CrearAsync("Profesion", Datos.Profesion());
        await Client.CrearAsync("Estudio", Datos.Estudio());
        await Client.CrearAsync("Telefono", Datos.Telefono());
    }

    [Theory]
    [InlineData("/")]
    [InlineData("/PersonaView")]
    [InlineData("/PersonaView/Create")]
    [InlineData("/PersonaView/Details/100")]
    [InlineData("/PersonaView/Edit/100")]
    [InlineData("/PersonaView/Delete/100")]
    [InlineData("/ProfesionView")]
    [InlineData("/ProfesionView/Create")]
    [InlineData("/ProfesionView/Details/1")]
    [InlineData("/ProfesionView/Edit/1")]
    [InlineData("/ProfesionView/Delete/1")]
    [InlineData("/EstudioView")]
    [InlineData("/EstudioView/Create")]
    [InlineData("/EstudioView/Details?idProf=1&ccPer=100")]
    [InlineData("/EstudioView/Edit?idProf=1&ccPer=100")]
    [InlineData("/EstudioView/Delete?idProf=1&ccPer=100")]
    [InlineData("/TelefonoView")]
    [InlineData("/TelefonoView/Create")]
    [InlineData("/TelefonoView/Details?num=3001234567")]
    [InlineData("/TelefonoView/Edit?num=3001234567")]
    [InlineData("/TelefonoView/Delete?num=3001234567")]
    public async Task Las_paginas_cargan(string url)
    {
        await CrearDatosAsync();

        Assert.Equal(HttpStatusCode.OK, (await Client.GetAsync(url)).StatusCode);
    }

    [Theory]
    [InlineData("PersonaView")]
    [InlineData("ProfesionView")]
    [InlineData("EstudioView")]
    [InlineData("TelefonoView")]
    public async Task Un_formulario_sin_token_se_rechaza(string controlador)
    {
        foreach (var accion in new[] { "Create", "Edit", "Delete" })
        {
            var response = await Client.PostAsync($"/{controlador}/{accion}", new FormUrlEncodedContent(FormularioPersona()));
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        Assert.Empty((await Client.GetFromJsonAsync<List<PersonaDto>>("/api/Persona"))!);
    }

    [Fact]
    public async Task Crear_editar_y_eliminar_una_persona()
    {
        var creada = await EnviarAsync("/PersonaView/Create", FormularioPersona());
        Assert.Equal("/PersonaView", creada.Headers.Location?.OriginalString);
        Assert.Contains("Persona creada.", await HtmlAsync(await Client.GetAsync("/PersonaView")));

        var editada = await EnviarAsync("/PersonaView/Edit/100", FormularioPersona(edad: "31"));
        Assert.Equal(HttpStatusCode.Redirect, editada.StatusCode);
        Assert.Equal(31, (await Client.GetFromJsonAsync<PersonaDto>("/api/Persona/100"))!.Edad);

        var eliminada = await EnviarAsync("/PersonaView/Delete/100", new() { ["Cc"] = "100" });
        Assert.Equal(HttpStatusCode.Redirect, eliminada.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await Client.GetAsync("/api/Persona/100")).StatusCode);
    }

    [Fact]
    public async Task Un_dato_invalido_se_explica_en_el_formulario()
    {
        var response = await EnviarAsync("/PersonaView/Create", FormularioPersona(edad: "-5"));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("La edad debe estar entre 0 y 130.", await HtmlAsync(response));
    }

    [Fact]
    public async Task Un_duenio_inexistente_se_explica_en_el_formulario()
    {
        var response = await EnviarAsync("/TelefonoView/Create",
            new() { ["Num"] = "3001234567", ["Oper"] = "Claro", ["Duenio"] = "999" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("No existe una persona con esa cédula.", await HtmlAsync(response));
    }

    [Fact]
    public async Task Eliminar_una_persona_con_telefonos_explica_por_que_no_se_puede()
    {
        await CrearDatosAsync();

        var response = await EnviarAsync("/PersonaView/Delete/100", new() { ["Cc"] = "100" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("La persona tiene teléfonos o estudios registrados.", await HtmlAsync(response));
    }

    [Fact]
    public async Task Al_editar_un_estudio_se_conserva_la_fecha()
    {
        await CrearDatosAsync();

        var html = await Client.GetStringAsync("/EstudioView/Edit?idProf=1&ccPer=100");

        // Un <input type="date"> solo muestra el valor si está en formato ISO.
        Assert.Contains("value=\"2024-06-30\"", html);
    }

    [Theory]
    [InlineData("/PersonaView/Details/999")]
    [InlineData("/no-existe")]
    public async Task Lo_que_no_existe_muestra_una_pagina_404(string url)
    {
        var response = await Client.GetAsync(url);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Contains("No encontramos lo que buscas", await HtmlAsync(response));
    }
}
