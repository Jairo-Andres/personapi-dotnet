using System.Net;
using System.Net.Http.Json;
using System.Text.RegularExpressions;
using personapi_dotnet.Contracts;

namespace personapi_dotnet.Tests;

public partial class WebTests(AppFixture app) : AppTest(app)
{
    [GeneratedRegex("""name="__RequestVerificationToken" type="hidden" value="([^"]+)""")]
    private static partial Regex Token();

    public override async ValueTask InitializeAsync()
    {
        await base.InitializeAsync();
        await EntrarAsync(AppFixture.Editor);
    }

    private async Task<HttpResponseMessage> EntrarAsync(string usuario, string clave = AppFixture.Clave, string url = "/Cuenta/Login") =>
        await EnviarAsync(url, new() { ["Usuario"] = usuario, ["Clave"] = clave });

    /// <summary>Abre el formulario y lo envía como un navegador: con su token y su cookie.</summary>
    private async Task<HttpResponseMessage> EnviarAsync(
        string url, Dictionary<string, string> campos, string? accion = null)
    {
        var html = await Client.GetStringAsync(url);
        var token = Token().Match(html);
        Assert.True(token.Success, "El formulario no incluye el token antifalsificación.");
        campos["__RequestVerificationToken"] = token.Groups[1].Value;
        return await Client.PostAsync(accion ?? url, new FormUrlEncodedContent(campos));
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
    [InlineData("/Historial")]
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
    [InlineData("/EstudioView/Create?ccPer=100")]
    [InlineData("/EstudioView/Details?idProf=1&ccPer=100")]
    [InlineData("/EstudioView/Edit?idProf=1&ccPer=100")]
    [InlineData("/EstudioView/Delete?idProf=1&ccPer=100")]
    [InlineData("/TelefonoView")]
    [InlineData("/TelefonoView/Create")]
    [InlineData("/TelefonoView/Create?duenio=100")]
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

        Assert.Empty((await Client.GetFromJsonAsync<PagedResult<PersonaDto>>("/api/Persona"))!.Items);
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

    [Fact]
    public async Task Sin_sesion_se_pide_entrar_y_despues_se_vuelve_a_la_pagina()
    {
        await EnviarAsync("/", [], accion: "/Cuenta/Logout");

        var response = await Client.GetAsync("/PersonaView");
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/Cuenta/Login?ReturnUrl=%2FPersonaView", response.Headers.Location!.PathAndQuery);

        var entrada = await EntrarAsync(AppFixture.Editor, url: response.Headers.Location.PathAndQuery);
        Assert.Equal("/PersonaView", entrada.Headers.Location!.OriginalString);
    }

    [Fact]
    public async Task La_sesion_de_la_web_no_permite_escribir_en_la_api_sin_token_csrf()
    {
        Client.DefaultRequestHeaders.Authorization = null;

        Assert.Equal(HttpStatusCode.OK, (await Client.GetAsync("/PersonaView")).StatusCode);
        await (await Client.PostAsJsonAsync("/api/Persona", Datos.Persona())).AssertProblemaAsync(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Entrar_no_redirige_a_otro_sitio()
    {
        var response = await EntrarAsync(AppFixture.Editor, url: "/Cuenta/Login?ReturnUrl=https%3A%2F%2Fmalo.example");

        Assert.Equal("/", response.Headers.Location!.OriginalString);
    }

    [Theory]
    [InlineData(AppFixture.Editor)]
    [InlineData("no-existe")]
    public async Task Una_clave_incorrecta_da_el_mismo_mensaje_exista_o_no_el_usuario(string usuario)
    {
        var response = await EntrarAsync(usuario, "incorrecta");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Usuario o contraseña incorrectos.", await HtmlAsync(response));
    }

    [Fact]
    public async Task Un_lector_consulta_pero_no_ve_ni_puede_usar_la_edicion()
    {
        await CrearDatosAsync();
        await EntrarAsync(AppFixture.Lector);

        var lista = await HtmlAsync(await Client.GetAsync("/PersonaView"));
        Assert.Contains("Detalles", lista);
        Assert.DoesNotContain("Editar", lista);
        Assert.DoesNotContain("Agregar", lista);

        foreach (var detalles in new[]
        {
            "/PersonaView/Details/100", "/ProfesionView/Details/1",
            "/EstudioView/Details?idProf=1&ccPer=100", "/TelefonoView/Details?num=3001234567",
        })
        {
            var pagina = await HtmlAsync(await Client.GetAsync(detalles));
            Assert.Contains("Volver a la lista", pagina);
            Assert.DoesNotContain("Editar", pagina);
            Assert.DoesNotContain("Eliminar", pagina);
            Assert.DoesNotContain("Agregar", pagina);
        }

        var edicion = await Client.GetAsync("/PersonaView/Edit/100");
        Assert.StartsWith("/Cuenta/Denegado", edicion.Headers.Location!.PathAndQuery);
    }

    [Theory]
    [InlineData("/EstudioView")]
    [InlineData("/EstudioView/Details?idProf=1&ccPer=100")]
    [InlineData("/TelefonoView")]
    [InlineData("/TelefonoView/Details?num=3001234567")]
    public async Task Las_paginas_muestran_nombres_y_enlazan_a_la_persona(string url)
    {
        await CrearDatosAsync();

        Assert.Contains("<a href=\"/PersonaView/Details/100\">Ana Rojas</a>", await HtmlAsync(await Client.GetAsync(url)));
    }

    [Fact]
    public async Task La_ficha_de_una_persona_reune_sus_datos_y_sus_cambios()
    {
        await CrearDatosAsync();
        await Client.CrearAsync("Persona", Datos.Persona(1020304050));

        var ficha = await HtmlAsync(await Client.GetAsync("/PersonaView/Details/100"));
        Assert.Contains("3001234567", ficha);
        Assert.Contains("Medicina", ficha);
        Assert.Contains("30/06/2024", ficha);
        Assert.Contains($"por {AppFixture.Editor}", ficha);
        Assert.Contains("C.C. 1.020.304.050", await HtmlAsync(await Client.GetAsync("/PersonaView/Details/1020304050")));
    }

    [Fact]
    public async Task El_inicio_resume_los_registros_solo_con_sesion()
    {
        await CrearDatosAsync();

        Assert.Contains("Actividad reciente", await HtmlAsync(await Client.GetAsync("/")));
        Assert.DoesNotContain("Actividad reciente", await HtmlAsync(await App.CreateAnonymousClient().GetAsync("/")));
    }

    [Fact]
    public async Task La_lista_se_puede_buscar_y_recorrer_por_paginas()
    {
        for (var cc = 1; cc <= 21; cc++)
        {
            await Client.CrearAsync("Persona", Datos.Persona(cc));
        }

        var primera = await HtmlAsync(await Client.GetAsync("/PersonaView?buscar=roja"));
        Assert.Contains("Página 1 de 2 · 21 en total", primera);
        Assert.Contains("/PersonaView?buscar=roja&pagina=2", primera);
        Assert.Contains("Página 2 de 2", await HtmlAsync(await Client.GetAsync("/PersonaView?buscar=roja&pagina=2")));
        Assert.Contains("Sin resultados", await HtmlAsync(await Client.GetAsync("/PersonaView?buscar=zzz")));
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
