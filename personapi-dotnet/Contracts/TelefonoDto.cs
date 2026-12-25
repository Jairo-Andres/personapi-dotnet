using System.ComponentModel.DataAnnotations;
using personapi_dotnet.Models.Entities;

namespace personapi_dotnet.Contracts;

/// <summary>Teléfono de una persona.</summary>
public class TelefonoDto
{
    /// <summary>Entre 7 y 14 dígitos, con «+» opcional.</summary>
    /// <example>3001234567</example>
    [Display(Name = "Número")]
    [Required(ErrorMessage = "El número es obligatorio.")]
    [RegularExpression(@"^\+?[0-9]{7,14}$", ErrorMessage = "El número debe tener entre 7 y 14 dígitos, con «+» opcional.")]
    public string Num { get; set; } = "";

    /// <example>Claro</example>
    [Display(Name = "Operador")]
    [Required(ErrorMessage = "El operador es obligatorio.")]
    [StringLength(45, ErrorMessage = "El operador admite hasta {1} caracteres.")]
    public string Oper { get; set; } = "";

    /// <summary>Cédula de una persona existente.</summary>
    /// <example>123456</example>
    [Display(Name = "Cédula del dueño")]
    [Range(1, Limites.CedulaMaxima, ErrorMessage = "La cédula debe ser un número positivo de hasta 10 dígitos.")]
    public long Duenio { get; set; }

    /// <summary>
    /// Al editar, la versión que se leyó: si alguien cambió el registro después, se rechaza con un 409.
    /// Sin ella se guarda sin comprobarlo.
    /// </summary>
    public int? Version { get; set; }

    /// <summary>Nombre del dueño. Solo aparece al consultar.</summary>
    public string? Persona { get; internal init; }

    internal static TelefonoDto From(Telefono t) =>
        new()
        {
            Num = t.Num,
            Oper = t.Oper,
            Duenio = t.Duenio,
            Version = t.Version,
            Persona = t.DuenioNavigation?.NombreCompleto,
        };

    internal void CopyTo(Telefono t) => (t.Oper, t.Duenio) = (Oper, Duenio);
}
