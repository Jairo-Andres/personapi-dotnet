namespace personapi_dotnet.Models.Entities;

public class Persona : IVersionado
{
    public long Cc { get; set; }
    public string Nombre { get; set; } = null!;
    public string Apellido { get; set; } = null!;
    public string Genero { get; set; } = null!;
    public int? Edad { get; set; }
    public int Version { get; set; }

    public string NombreCompleto => $"{Nombre} {Apellido}";

    public ICollection<Estudio> Estudios { get; set; } = [];
    public ICollection<Telefono> Telefonos { get; set; } = [];
}
