namespace personapi_dotnet.Contracts;

/// <summary>Quién usa la interfaz web.</summary>
/// <param name="Usuario">Vacío si no ha iniciado sesión.</param>
/// <param name="PuedeEditar">Si tiene el rol Editor.</param>
/// <param name="Pista">Ayuda para entrar, si está configurada.</param>
public record SesionDto(string? Usuario, bool PuedeEditar, string Pista);
