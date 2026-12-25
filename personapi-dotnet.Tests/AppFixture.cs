using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using personapi_dotnet.Data;

namespace personapi_dotnet.Tests;

/// <summary>
/// Levanta la aplicación real contra una base de datos desechable. Por defecto es SQLite; si existe
/// <c>PRUEBAS_SQLSERVER</c> (la define la CI), es SQL Server con las migraciones aplicadas.
/// </summary>
public sealed class AppFixture : WebApplicationFactory<Program>, IAsyncLifetime
{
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
        builder.UseSetting("ConnectionStrings:DefaultConnection", useSqlServer
            ? new SqlConnectionStringBuilder(_sqlServer) { InitialCatalog = _name }.ConnectionString
            : new SqliteConnectionStringBuilder { DataSource = SqlitePath, Pooling = false }.ConnectionString);
    }

    public async Task WithDbAsync(Func<PersonaDbContext, Task> action)
    {
        await using var scope = Services.CreateAsyncScope();
        await action(scope.ServiceProvider.GetRequiredService<PersonaDbContext>());
    }

    public Task ClearAsync() => WithDbAsync(async db =>
    {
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

    /// <summary>No sigue redirecciones, para poder comprobarlas.</summary>
    protected HttpClient Client { get; } =
        app.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

    public async ValueTask InitializeAsync() => await App.ClearAsync();

    public ValueTask DisposeAsync()
    {
        Client.Dispose();
        GC.SuppressFinalize(this);
        return ValueTask.CompletedTask;
    }
}
