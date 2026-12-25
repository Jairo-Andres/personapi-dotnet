using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;
using personapi_dotnet.Data;
using personapi_dotnet.Infrastructure;
using personapi_dotnet.Models.Entities;

namespace personapi_dotnet.Tests;

public class InfraestructuraTests(AppFixture app) : AppTest(app)
{
    /// <summary>
    /// Si alguien cambia el modelo y olvida la migración, esto falla. No necesita SQL Server:
    /// compara el modelo con la última migración sin abrir conexión.
    /// </summary>
    [Fact]
    public void El_modelo_no_tiene_cambios_sin_migrar()
    {
        using var db = new DesignTimeDbContextFactory().CreateDbContext([]);

        Assert.False(db.Database.HasPendingModelChanges(), "Falta una migración: dotnet ef migrations add <Nombre>");
    }

    /// <summary>Recrea el esquema de 2024 con datos y lo actualiza a la versión actual.</summary>
    [Fact]
    public async Task Una_base_de_2024_se_actualiza_sin_perder_datos()
    {
        var conexion = Environment.GetEnvironmentVariable("PRUEBAS_SQLSERVER");
        Assert.SkipWhen(string.IsNullOrEmpty(conexion), "Las migraciones son de SQL Server.");
        await using var db = new PersonaDbContext(new DbContextOptionsBuilder<PersonaDbContext>()
            .UseSqlServer(new SqlConnectionStringBuilder(conexion) { InitialCatalog = $"personapi_2024_{Guid.NewGuid():N}" }.ConnectionString)
            .Options);
        try
        {
            await db.GetService<IMigrator>().MigrateAsync("20241016011229_InitialCreate");
            // Con SQL y no con el modelo, que ya tiene columnas que entonces no existían.
            await db.Database.ExecuteSqlRawAsync("""
                INSERT INTO persona (cc, nombre, apellido, genero, edad) VALUES (1, N'Ana', N'Rojas', 'F', 30), (2, N'Luis', N'Vega', 'M', NULL);
                INSERT INTO profesion (id, nom, des) VALUES (1, N'Medicina', NULL), (2, N'Derecho', N'Leyes');
                INSERT INTO estudios (id_prof, cc_per, fecha, univer) VALUES (1, 1, '2020-06-30', N'Javeriana'), (2, 2, NULL, NULL);
                INSERT INTO telefono (num, oper, duenio) VALUES ('3001234567', 'Claro', 1);
                """);
            async Task<(int, int, int)> ContarAsync() =>
                (await db.Personas.CountAsync(), await db.Estudios.CountAsync(), await db.Telefonos.CountAsync());
            var (personas, estudios, telefonos) = await ContarAsync();

            await db.Database.MigrateAsync();

            Assert.Equal((personas, estudios, telefonos), await ContarAsync());
            Assert.All(await db.Personas.ToListAsync(), p => Assert.Equal(0, p.Version));
            var borrados = await db.Estudios.CountAsync(e => e.IdProf == 1);
            await db.Profesions.Where(p => p.Id == 1).ExecuteDeleteAsync();
            Assert.Equal(estudios - borrados, await db.Estudios.CountAsync());
        }
        finally
        {
            await db.Database.EnsureDeletedAsync();
        }
    }

    [Fact]
    public async Task Health_responde_200_con_la_base_disponible() =>
        Assert.Equal("Healthy", await App.CreateAnonymousClient().GetStringAsync("/health"));

    [Theory]
    [InlineData("/")]
    [InlineData("/no-existe")]
    [InlineData("/api/Persona")]
    public async Task Las_respuestas_llevan_cabeceras_de_seguridad(string url)
    {
        var response = await App.CreateAnonymousClient().GetAsync(url);

        Assert.Contains("frame-ancestors 'none'", response.Headers.GetValues("Content-Security-Policy").Single());
        Assert.Equal("nosniff", response.Headers.GetValues("X-Content-Type-Options").Single());
    }

    [Fact]
    public async Task Un_json_mal_formado_devuelve_400()
    {
        var response = await Client.PostAsync("/api/Persona", new StringContent("{", null, "application/json"));

        await response.AssertProblemaAsync(HttpStatusCode.BadRequest);
    }

    /// <summary>Simula dos peticiones a la vez: la fila aparece después de la comprobación del servicio.</summary>
    [Fact]
    public async Task Si_la_base_rechaza_un_duplicado_la_api_devuelve_409()
    {
        await Client.CrearAsync("Persona", Datos.Persona());
        DbUpdateException? error = null;
        await App.WithDbAsync(async db =>
        {
            db.Personas.Add(new Persona { Cc = 100, Nombre = "Otra", Apellido = "Persona", Genero = "M" });
            error = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        });

        var (status, _) = await ManejarAsync("/api/Persona", error!);

        Assert.Equal(StatusCodes.Status409Conflict, status);
    }

    [Fact]
    public async Task Un_error_inesperado_devuelve_500_sin_revelar_detalles()
    {
        var (status, body) = await ManejarAsync("/api/Persona", new InvalidOperationException("clave-secreta"));

        Assert.Equal(StatusCodes.Status500InternalServerError, status);
        Assert.DoesNotContain("clave-secreta", body);
    }

    [Fact]
    public async Task Los_errores_de_las_paginas_web_no_se_responden_en_json()
    {
        var (_, body) = await ManejarAsync("/PersonaView", new InvalidOperationException(), manejado: false);

        Assert.Empty(body);
    }

    [Theory]
    [InlineData("ConnectionStrings:DefaultConnection", "", "Falta la cadena de conexión")]
    [InlineData("Auth:JwtKey", "corta", "al menos 32 bytes")]
    [InlineData("Auth:Users:0:Role", "Jefe", "no existe")]
    [InlineData("Database:Provider", "Oracle", "debe ser SqlServer o Sqlite")]
    public void Una_configuracion_invalida_impide_arrancar(string clave, string valor, string mensaje)
    {
        using var factory = App.WithWebHostBuilder(builder => builder.UseSetting(clave, valor));

        var error = Assert.ThrowsAny<InvalidOperationException>(() => factory.CreateClient());

        Assert.Contains(mensaje, error.Message);
    }

    private async Task<(int Status, string Body)> ManejarAsync(string path, Exception error, bool manejado = true)
    {
        await using var scope = App.Services.CreateAsyncScope();
        var context = new DefaultHttpContext { RequestServices = scope.ServiceProvider };
        context.Request.Path = path;
        context.Response.Body = new MemoryStream();
        var handler = new ApiExceptionHandler(scope.ServiceProvider.GetRequiredService<IProblemDetailsService>());

        Assert.Equal(manejado, await handler.TryHandleAsync(context, error, default));

        context.Response.Body.Position = 0;
        return (context.Response.StatusCode, await new StreamReader(context.Response.Body).ReadToEndAsync());
    }
}
