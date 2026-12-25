using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using personapi_dotnet.Contracts;

namespace personapi_dotnet.Tests;

/// <summary>Datos válidos y atajos HTTP. Cada prueba cambia solo lo que le importa.</summary>
internal static class Datos
{
    public static PersonaDto Persona(long cc = 100) =>
        new() { Cc = cc, Nombre = "Ana", Apellido = "Rojas", Genero = "F", Edad = 30 };

    public static ProfesionDto Profesion(int id = 1) =>
        new() { Id = id, Nom = "Medicina", Des = "Trata enfermedades" };

    public static EstudioDto Estudio(int idProf = 1, long ccPer = 100) =>
        new() { IdProf = idProf, CcPer = ccPer, Fecha = new DateOnly(2024, 6, 30), Univer = "Javeriana" };

    public static TelefonoDto Telefono(string num = "3001234567", long duenio = 100) =>
        new() { Num = num, Oper = "Claro", Duenio = duenio };

    /// <summary>Crea un recurso y falla con el cuerpo de la respuesta si no se pudo.</summary>
    public static async Task CrearAsync<T>(this HttpClient client, string recurso, T dto)
    {
        var response = await client.PostAsJsonAsync($"/api/{recurso}", dto);
        Assert.True(response.StatusCode == HttpStatusCode.Created, await response.Content.ReadAsStringAsync());
    }

    public static async Task AssertInvalidoAsync(this HttpResponseMessage response, string campo)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.Contains(campo, problem!.Errors.Keys, StringComparer.OrdinalIgnoreCase);
    }

    public static async Task AssertProblemaAsync(this HttpResponseMessage response, HttpStatusCode status)
    {
        Assert.Equal(status, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal((int)status, problem!.Status);
    }
}
