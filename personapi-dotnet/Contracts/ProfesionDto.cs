using System.ComponentModel.DataAnnotations;
using personapi_dotnet.Models.Entities;

namespace personapi_dotnet.Contracts;

/// <summary>Profesión que puede estudiar una persona.</summary>
public class ProfesionDto
{
    /// <example>1</example>
    [Display(Name = "Id")]
    [Range(1, int.MaxValue, ErrorMessage = "El id debe ser un número positivo.")]
    public int Id { get; set; }

    /// <example>Ingeniería de Sistemas</example>
    [Display(Name = "Nombre")]
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(90, ErrorMessage = "El nombre admite hasta {1} caracteres.")]
    public string Nom { get; set; } = "";

    /// <example>Desarrolla soluciones de software</example>
    [Display(Name = "Descripción")]
    public string? Des { get; set; }

    /// <summary>
    /// Al editar, la versión que se leyó: si alguien cambió el registro después, se rechaza con un 409.
    /// Sin ella se guarda sin comprobarlo.
    /// </summary>
    public int? Version { get; set; }

    internal static ProfesionDto From(Profesion p) => new() { Id = p.Id, Nom = p.Nom, Des = p.Des, Version = p.Version };

    internal void CopyTo(Profesion p) => (p.Nom, p.Des) = (Nom, Des);
}
