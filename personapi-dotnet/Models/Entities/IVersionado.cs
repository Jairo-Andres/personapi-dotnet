namespace personapi_dotnet.Models.Entities;

/// <summary>Registro con un número que sube en cada edición, para detectar que alguien más lo cambió.</summary>
public interface IVersionado
{
    int Version { get; set; }
}
