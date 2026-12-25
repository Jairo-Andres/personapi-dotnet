using System.ComponentModel.DataAnnotations;
using personapi_dotnet.Models.Entities;

namespace personapi_dotnet.Contracts;

/// <summary>Persona identificada por su cédula.</summary>
public class PersonaDto
{
    /// <summary>Número de cédula, de hasta 10 dígitos.</summary>
    /// <example>1020304050</example>
    [Display(Name = "Cédula")]
    [Range(1, Limites.CedulaMaxima, ErrorMessage = "La cédula debe ser un número positivo de hasta 10 dígitos.")]
    public long Cc { get; set; }

    /// <example>Ana</example>
    [Display(Name = "Nombre")]
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(45, ErrorMessage = "El nombre admite hasta {1} caracteres.")]
    public string Nombre { get; set; } = "";

    /// <example>Rojas</example>
    [Display(Name = "Apellido")]
    [Required(ErrorMessage = "El apellido es obligatorio.")]
    [StringLength(45, ErrorMessage = "El apellido admite hasta {1} caracteres.")]
    public string Apellido { get; set; } = "";

    /// <summary>M o F, como en el esquema original del laboratorio.</summary>
    /// <example>F</example>
    [Display(Name = "Género")]
    [Required(ErrorMessage = "El género es obligatorio.")]
    [RegularExpression("^[MF]$", ErrorMessage = "El género debe ser M o F.")]
    public string Genero { get; set; } = "";

    /// <example>30</example>
    [Display(Name = "Edad")]
    [Range(0, 130, ErrorMessage = "La edad debe estar entre {1} y {2}.")]
    public int? Edad { get; set; }

    /// <summary>
    /// Al editar, la versión que se leyó: si alguien cambió el registro después, se rechaza con un 409.
    /// Sin ella se guarda sin comprobarlo.
    /// </summary>
    public int? Version { get; set; }

    internal static PersonaDto From(Persona p) =>
        new() { Cc = p.Cc, Nombre = p.Nombre, Apellido = p.Apellido, Genero = p.Genero, Edad = p.Edad, Version = p.Version };

    internal void CopyTo(Persona p) =>
        (p.Nombre, p.Apellido, p.Genero, p.Edad) = (Nombre, Apellido, Genero, Edad);
}
