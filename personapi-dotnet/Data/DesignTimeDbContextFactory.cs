using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace personapi_dotnet.Data;

/// <summary>
/// La usa <c>dotnet ef</c>. Fija SQL Server para que las migraciones se generen siempre para él,
/// aunque en desarrollo la aplicación use SQLite. Generarlas no abre ninguna conexión.
/// </summary>
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<PersonaDbContext>
{
    public PersonaDbContext CreateDbContext(string[] args)
    {
        var connection = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
            ?? "Server=localhost;Database=persona_db";

        return new PersonaDbContext(
            new DbContextOptionsBuilder<PersonaDbContext>().UseSqlServer(connection).Options);
    }
}
