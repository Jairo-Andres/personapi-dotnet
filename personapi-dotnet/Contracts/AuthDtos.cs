using System.ComponentModel.DataAnnotations;

namespace personapi_dotnet.Contracts;

/// <summary>Credenciales de inicio de sesión.</summary>
public class LoginDto
{
    /// <example>editor</example>
    [Display(Name = "Usuario")]
    [Required(ErrorMessage = "El usuario es obligatorio.")]
    public string Usuario { get; set; } = "";

    [Display(Name = "Contraseña")]
    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [DataType(DataType.Password)]
    public string Clave { get; set; } = "";
}

/// <param name="Token">Se envía en la cabecera <c>Authorization: Bearer</c>.</param>
/// <param name="Expira">Cuándo deja de servir.</param>
public record TokenDto(string Token, DateTimeOffset Expira);
