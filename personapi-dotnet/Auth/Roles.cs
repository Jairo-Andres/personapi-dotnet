namespace personapi_dotnet.Auth;

public static class Roles
{
    /// <summary>Consulta datos. No hace falta indicarlo: basta con haber iniciado sesión.</summary>
    public const string Lector = "Lector";

    /// <summary>Además crea, edita y elimina.</summary>
    public const string Editor = "Editor";
}
