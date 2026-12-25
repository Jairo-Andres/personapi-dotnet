using System.Globalization;

namespace personapi_dotnet.Infrastructure;

/// <summary>
/// Cómo se escriben los datos en las páginas. No depende del idioma del servidor, que cambia entre
/// el equipo de desarrollo, el contenedor y Azure.
/// </summary>
public static class Formato
{
    private static readonly NumberFormatInfo Miles = new() { NumberGroupSeparator = "." };

    /// <summary>1020304050 → 1.020.304.050</summary>
    public static string Cedula(long cc) => cc.ToString("#,0", Miles);

    public static string Fecha(DateOnly? fecha) =>
        fecha?.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) ?? "Sin fecha";

    /// <summary>Hora de Colombia, que es UTC-5 todo el año.</summary>
    public static string Momento(DateTime utc) =>
        utc.AddHours(-5).ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);

    public static string Genero(string genero) => genero switch
    {
        "M" => "Masculino",
        "F" => "Femenino",
        _ => genero,
    };

    public static string Entidad(string entidad) => entidad switch
    {
        "Profesion" => "Profesión",
        "Telefono" => "Teléfono",
        _ => entidad,
    };

    public static string Campo(string campo) => campo switch
    {
        "Genero" => "género",
        "Nom" => "nombre",
        "Des" => "descripción",
        "Univer" => "universidad",
        "Oper" => "operador",
        "Duenio" => "dueño",
        _ => campo.ToLowerInvariant(),
    };
}
