using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using personapi_dotnet.Auth;
using personapi_dotnet.Contracts;
using personapi_dotnet.Data;

namespace personapi_dotnet.Tests;

/// <summary>
/// Levanta la aplicación real contra una base de datos desechable. Por defecto es SQLite; si existe
/// <c>PRUEBAS_SQLSERVER</c> (la define la CI), es SQL Server con las migraciones aplicadas.
/// </summary>
public sealed class AppFixture : WebApplicationFactory<Program>, IAsyncLifetime
{
    public const string Editor = "editora";
    public const string Lector = "lectora";
    public const string Administrador = "administradora";
    public const string Compartida = "compartida";
    public const string Clave = "Clave-De-Prueba-1";

    private readonly Dictionary<string, string> _tokens = [];
    private readonly string _name = $"personapi_pruebas_{Guid.NewGuid():N}";
    private readonly string? _sqlServer = Environment.GetEnvironmentVariable("PRUEBAS_SQLSERVER");

    private string SqlitePath => Path.Combine(Path.GetTempPath(), $"{_name}.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        var useSqlServer = !string.IsNullOrEmpty(_sqlServer);
        builder.UseEnvironment("Pruebas");
        builder.UseSetting("Database:Provider", useSqlServer ? "SqlServer" : "Sqlite");
        builder.UseSetting("Database:MigrateOnStartup", "true");
        builder.UseSetting("Database:SeedDemoData", "false");
        builder.UseSetting("Auth:JwtKey", new string('k', 32));
        builder.UseSetting("Auth:LoginsPerMinute", "10000");
        SeedUser(builder, 0, Editor, Roles.Editor);
        SeedUser(builder, 1, Lector, Roles.Lector);
        SeedUser(builder, 2, Administrador, Roles.Administrador);
        SeedUser(builder, 3, Compartida, Roles.Lector);
        builder.UseSetting("Auth:Users:3:Shared", "true");
        builder.UseSetting("ConnectionStrings:DefaultConnection", useSqlServer
            ? new SqlConnectionStringBuilder(_sqlServer) { InitialCatalog = _name }.ConnectionString
            : new SqliteConnectionStringBuilder { DataSource = SqlitePath, Pooling = false }.ConnectionString);
    }

    private static void SeedUser(IWebHostBuilder builder, int index, string name, string role)
    {
        builder.UseSetting($"Auth:Users:{index}:Name", name);
        builder.UseSetting($"Auth:Users:{index}:Password", Clave);
        builder.UseSetting($"Auth:Users:{index}:Role", role);
    }

    /// <summary>Cliente sin sesión. No sigue redirecciones, para poder comprobarlas.</summary>
    public HttpClient CreateAnonymousClient() =>
        CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

    /// <summary>Cliente que llama a la API como ese usuario. El token se pide una vez y se reutiliza.</summary>
    public async Task<HttpClient> CreateApiClientAsync(string user)
    {
        var client = CreateAnonymousClient();
        if (!_tokens.TryGetValue(user, out var token))
        {
            token = _tokens[user] = await client.PedirTokenAsync(user);
        }

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    public async Task WithDbAsync(Func<PersonaDbContext, Task> action)
    {
        await using var scope = Services.CreateAsyncScope();
        await action(scope.ServiceProvider.GetRequiredService<PersonaDbContext>());
    }

    public Task ClearAsync() => WithDbAsync(async db =>
    {
        await db.Cambios.ExecuteDeleteAsync();
        await db.Telefonos.ExecuteDeleteAsync();
        await db.Estudios.ExecuteDeleteAsync();
        await db.Personas.ExecuteDeleteAsync();
        await db.Profesions.ExecuteDeleteAsync();
    });

    public ValueTask InitializeAsync() => ValueTask.CompletedTask;

    public override async ValueTask DisposeAsync()
    {
        await WithDbAsync(db => db.Database.EnsureDeletedAsync());
        await base.DisposeAsync();
    }
}

[CollectionDefinition(Name)]
public class AppCollection : ICollectionFixture<AppFixture>
{
    public const string Name = "Aplicación";
}

/// <summary>Una sola aplicación para todas las pruebas; cada una empieza con la base vacía.</summary>
[Collection(AppCollection.Name)]
public abstract class AppTest(AppFixture app) : IAsyncLifetime
{
    protected AppFixture App { get; } = app;

    /// <summary>Tiene permiso de editor en la API.</summary>
    protected HttpClient Client { get; private set; } = null!;

    public virtual async ValueTask InitializeAsync()
    {
        await App.ClearAsync();
        Client = await App.CreateApiClientAsync(AppFixture.Editor);
    }

    public ValueTask DisposeAsync()
    {
        Client.Dispose();
        GC.SuppressFinalize(this);
        return ValueTask.CompletedTask;
    }
}
