using personapi_dotnet.Models.Entities;

namespace personapi_dotnet.Contracts;

/// <summary>Un cambio registrado.</summary>
/// <param name="Id">Crece con cada cambio.</param>
/// <param name="Fecha">Cuándo ocurrió, en UTC.</param>
/// <param name="Usuario">Quién lo hizo.</param>
/// <param name="Accion">Creación, Edición o Eliminación.</param>
/// <param name="Entidad">Persona, Profesion, Estudio, Telefono o, solo para administradores, Usuario.</param>
/// <param name="Clave">Clave del registro, como en la ruta de la API.</param>
/// <param name="Campos">Campos editados. No incluye sus valores.</param>
public record CambioDto(
    long Id, DateTime Fecha, string Usuario, string Accion, string Entidad, string Clave, IReadOnlyList<string> Campos)
{
    internal static CambioDto From(Cambio c) => new(
        c.Id, DateTime.SpecifyKind(c.Fecha, DateTimeKind.Utc), c.Usuario, c.Accion, c.Entidad, c.Clave,
        c.Campos?.Split(',') ?? []);
}
