using System.ComponentModel.DataAnnotations;

namespace personapi_dotnet.Contracts;

/// <summary>Una cuenta de usuario.</summary>
/// <param name="Nombre">Con el que se inicia sesión.</param>
/// <param name="Rol">Lector, Editor o Administrador.</param>
/// <param name="Compartida">Su contraseña es pública: no se puede cambiar nada de ella.</param>
/// <param name="Fija">Está en la configuración del servidor, que la volvería a crear: no se puede eliminar.</param>
public record UsuarioDto(string Nombre, string Rol, bool Compartida, bool Fija);

/// <summary>Una cuenta nueva.</summary>
public class UsuarioNuevoDto
{
    /// <example>maria</example>
    [Required(ErrorMessage = "El usuario es obligatorio.")]
    [StringLength(50, ErrorMessage = "El usuario admite hasta {1} caracteres.")]
    public string Nombre { get; set; } = "";

    /// <summary>Al menos 10 caracteres, con mayúscula, minúscula, número y símbolo.</summary>
    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [StringLength(100, ErrorMessage = "La contraseña admite hasta {1} caracteres.")]
    public string Clave { get; set; } = "";

    /// <example>Lector</example>
    [Required(ErrorMessage = "El rol es obligatorio.")]
    [RegularExpression("^(Lector|Editor|Administrador)$", ErrorMessage = "El rol debe ser Lector, Editor o Administrador.")]
    public string Rol { get; set; } = "";
}

/// <summary>Lo que se puede cambiar de la cuenta de otra persona.</summary>
public class UsuarioEdicionDto
{
    /// <example>Editor</example>
    [Required(ErrorMessage = "El rol es obligatorio.")]
    [RegularExpression("^(Lector|Editor|Administrador)$", ErrorMessage = "El rol debe ser Lector, Editor o Administrador.")]
    public string Rol { get; set; } = "";

    /// <summary>Contraseña nueva. Sin ella se conserva la que tiene.</summary>
    [StringLength(100, ErrorMessage = "La contraseña admite hasta {1} caracteres.")]
    public string? Clave { get; set; }
}

/// <summary>Cambio de la contraseña propia.</summary>
public class CambioClaveDto
{
    [Required(ErrorMessage = "Escribe tu contraseña actual.")]
    public string Actual { get; set; } = "";

    /// <summary>Al menos 10 caracteres, con mayúscula, minúscula, número y símbolo.</summary>
    [Required(ErrorMessage = "Escribe la contraseña nueva.")]
    [StringLength(100, ErrorMessage = "La contraseña admite hasta {1} caracteres.")]
    public string Nueva { get; set; } = "";
}
