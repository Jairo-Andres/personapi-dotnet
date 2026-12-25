namespace personapi_dotnet.Auth;

public static class Roles
{
    /// <summary>Consulta datos. No hace falta indicarlo: basta con haber iniciado sesión.</summary>
    public const string Lector = "Lector";

    /// <summary>Además crea, edita y elimina.</summary>
    public const string Editor = "Editor";

    /// <summary>Además gestiona las cuentas. Quien lo tiene lleva también el de Editor.</summary>
    public const string Administrador = "Administrador";

    public static readonly IReadOnlyList<string> Todos = [Lector, Editor, Administrador];

    /// <summary>Los roles que se guardan para cada uno de los que se pueden elegir.</summary>
    public static IEnumerable<string> Incluidos(string rol) => rol == Administrador ? [Editor, Administrador] : [rol];

    /// <summary>El de más permisos.</summary>
    public static string Principal(ICollection<string> roles) => Todos.LastOrDefault(roles.Contains) ?? Lector;
}
