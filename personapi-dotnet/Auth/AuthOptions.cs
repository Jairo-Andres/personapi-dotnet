using System.Text;

namespace personapi_dotnet.Auth;

/// <summary>Sección <c>Auth</c> de la configuración.</summary>
public class AuthOptions
{
    public const string Section = "Auth";
    public const string Issuer = "personapi-dotnet";

    /// <summary>Clave con la que se firman los tokens: al menos 32 bytes.</summary>
    public string JwtKey { get; set; } = "";

    public int TokenMinutes { get; set; } = 60;

    /// <summary>Intentos de inicio de sesión por minuto y dirección IP.</summary>
    public int LoginsPerMinute { get; set; } = 10;

    /// <summary>Ayuda que se muestra al entrar, por ejemplo el usuario de una demo pública. Vacía, no aparece.</summary>
    public string LoginHint { get; set; } = "";

    /// <summary>Usuarios que se crean al arrancar si no existen.</summary>
    public List<SeedUser> Users { get; set; } = [];

    public byte[] KeyBytes => Encoding.UTF8.GetBytes(JwtKey);

    public class SeedUser
    {
        public string Name { get; set; } = "";
        public string Password { get; set; } = "";
        public string Role { get; set; } = Roles.Lector;
    }
}
