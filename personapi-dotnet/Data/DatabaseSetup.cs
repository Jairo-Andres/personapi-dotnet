using Microsoft.EntityFrameworkCore;

namespace personapi_dotnet.Data;

/// <summary>Sección <c>Database</c> de la configuración.</summary>
public class DatabaseOptions
{
    public const string Section = "Database";

    /// <summary><c>SqlServer</c> o <c>Sqlite</c>.</summary>
    public string Provider { get; set; } = "";

    /// <summary>Crea o actualiza el esquema al arrancar.</summary>
    public bool MigrateOnStartup { get; set; }

    /// <summary>Carga datos de ejemplo si la base está vacía.</summary>
    public bool SeedDemoData { get; set; }
}

public static class DatabaseSetup
{
    public static void AddDatabase(this WebApplicationBuilder builder)
    {
        var options = GetOptions(builder.Configuration);
        var connection = builder.Configuration.GetConnectionString("DefaultConnection");

        // Falla al arrancar, y no en la primera petición, si falta configuración.
        if (string.IsNullOrWhiteSpace(connection))
        {
            throw new InvalidOperationException(
                "Falta la cadena de conexión. Define ConnectionStrings__DefaultConnection (ver README).");
        }

        builder.Services.AddHttpContextAccessor();
        builder.Services.AddSingleton<AuditInterceptor>();
        builder.Services.AddDbContext<PersonaDbContext>((services, db) =>
        {
            db.AddInterceptors(services.GetRequiredService<AuditInterceptor>());
            switch (options.Provider)
            {
                case "SqlServer":
                    db.UseSqlServer(connection, sql => sql.EnableRetryOnFailure());
                    break;
                case "Sqlite":
                    db.UseSqlite(connection);
                    break;
                default:
                    throw new InvalidOperationException(
                        $"Database:Provider es «{options.Provider}»; debe ser SqlServer o Sqlite.");
            }
        });
    }

    public static async Task InitializeDatabaseAsync(this WebApplication app)
    {
        var options = GetOptions(app.Configuration);
        await using var scope = app.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<PersonaDbContext>();

        if (options.MigrateOnStartup)
        {
            // Las migraciones son de SQL Server. SQLite solo se usa en desarrollo y pruebas:
            // ahí el esquema se crea directamente desde el modelo.
            if (db.Database.IsSqlServer())
            {
                await db.Database.MigrateAsync();
            }
            else
            {
                await db.Database.EnsureCreatedAsync();
            }
        }

        if (options.SeedDemoData)
        {
            await DemoData.SeedAsync(db);
        }
    }

    private static DatabaseOptions GetOptions(IConfiguration configuration) =>
        configuration.GetSection(DatabaseOptions.Section).Get<DatabaseOptions>() ?? new DatabaseOptions();
}
