namespace personapi_dotnet.Contracts;

/// <summary>Quién usa la interfaz web.</summary>
/// <param name="Usuario">Vacío si no ha iniciado sesión.</param>
/// <param name="Rol">Lector, Editor o Administrador; vacío si no ha iniciado sesión.</param>
/// <param name="Compartida">Si es una cuenta de demostración, a la que no se le puede cambiar la contraseña.</param>
/// <param name="Pista">Ayuda para entrar, si está configurada.</param>
public record SesionDto(string? Usuario, string? Rol, bool Compartida, string Pista);
