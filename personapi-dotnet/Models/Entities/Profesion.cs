namespace personapi_dotnet.Models.Entities;

public class Profesion : IVersionado
{
    public int Id { get; set; }
    public string Nom { get; set; } = null!;
    public string? Des { get; set; }
    public int Version { get; set; }

    public ICollection<Estudio> Estudios { get; set; } = [];
}
