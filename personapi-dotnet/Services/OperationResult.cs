namespace personapi_dotnet.Services;

public enum OperationStatus
{
    Ok,
    NotFound,

    /// <summary>La operación choca con datos que ya existen.</summary>
    Conflict,

    /// <summary>Un campo no vale: apunta a algo que no existe o no cumple una regla que depende de los datos.</summary>
    InvalidField,

    /// <summary>Alguien cambió el registro después de leerlo.</summary>
    Stale,
}

/// <summary>
/// Resultado de escribir datos. Los casos previsibles se devuelven en vez de lanzarse como excepción:
/// la API los traduce a códigos HTTP y las vistas, a mensajes en el formulario.
/// </summary>
/// <param name="Status">Qué pasó.</param>
/// <param name="Field">Campo que lo causó, si hay uno.</param>
/// <param name="Message">Explicación para el usuario.</param>
public sealed record OperationResult(OperationStatus Status, string Field = "", string Message = "")
{
    public static readonly OperationResult Ok = new(OperationStatus.Ok);
    public static readonly OperationResult NotFound = new(OperationStatus.NotFound);

    public static readonly OperationResult Stale = new(
        OperationStatus.Stale, "", "Alguien cambió estos datos mientras los editabas. Vuelve a abrirlos para ver los actuales.");

    public static OperationResult Conflict(string field, string message) => new(OperationStatus.Conflict, field, message);

    public static OperationResult InvalidField(string field, string message) =>
        new(OperationStatus.InvalidField, field, message);
}
