using System.ComponentModel.DataAnnotations;
using personapi_dotnet.Models.Entities;

namespace personapi_dotnet.Contracts;

/// <summary>Estudio que relaciona una persona con una profesión.</summary>
public class EstudioDto
{
    /// <summary>Id de una profesión existente.</summary>
    /// <example>1</example>
    [Display(Name = "Profesión")]
    [Range(1, int.MaxValue, ErrorMessage = "El id de la profesión debe ser un número positivo.")]
    public int IdProf { get; set; }

    /// <summary>Cédula de una persona existente.</summary>
    /// <example>123456</example>
    [Display(Name = "Cédula de la persona")]
    [Range(1, Limites.CedulaMaxima, ErrorMessage = "La cédula debe ser un número positivo de hasta 10 dígitos.")]
    public long CcPer { get; set; }

    /// <example>2024-06-30</example>
    [Display(Name = "Fecha")]
    public DateOnly? Fecha { get; set; }

    /// <example>Pontificia Universidad Javeriana</example>
    [Display(Name = "Universidad")]
    [StringLength(50, ErrorMessage = "La universidad admite hasta {1} caracteres.")]
    public string? Univer { get; set; }

    /// <summary>
    /// Al editar, la versión que se leyó: si alguien cambió el registro después, se rechaza con un 409.
    /// Sin ella se guarda sin comprobarlo.
    /// </summary>
    public int? Version { get; set; }

    /// <summary>Nombre de la profesión. Solo aparece al consultar.</summary>
    public string? Profesion { get; internal init; }

    /// <summary>Nombre de la persona. Solo aparece al consultar.</summary>
    public string? Persona { get; internal init; }

    internal static EstudioDto From(Estudio e) => new()
    {
        IdProf = e.IdProf,
        CcPer = e.CcPer,
        Fecha = e.Fecha,
        Univer = e.Univer,
        Version = e.Version,
        Profesion = e.IdProfNavigation?.Nom,
        Persona = e.CcPerNavigation?.NombreCompleto,
    };

    internal void CopyTo(Estudio e) => (e.Fecha, e.Univer) = (Fecha, Univer);
}
