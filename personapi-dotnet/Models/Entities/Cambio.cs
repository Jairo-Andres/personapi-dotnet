namespace personapi_dotnet.Models.Entities;

/// <summary>Quién creó, editó o eliminó un registro, y cuándo.</summary>
public class Cambio
{
    public const string Creacion = "Creación";
    public const string Edicion = "Edición";
    public const string Eliminacion = "Eliminación";

    /// <summary>Valor de <see cref="Entidad"/> para las cuentas de usuario.</summary>
    public const string Usuarios = "Usuario";

    public long Id { get; set; }

    /// <summary>En UTC.</summary>
    public DateTime Fecha { get; set; }

    public string Usuario { get; set; } = null!;
    public string Accion { get; set; } = null!;
    public string Entidad { get; set; } = null!;
    public string Clave { get; set; } = null!;

    /// <summary>Nombres de los campos editados, separados por comas. No guarda los valores.</summary>
    public string? Campos { get; set; }
}
