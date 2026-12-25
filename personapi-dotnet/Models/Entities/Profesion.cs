namespace personapi_dotnet.Models.Entities;

public class Profesion
{
    public int Id { get; set; }
    public string Nom { get; set; } = null!;
    public string? Des { get; set; }

    public ICollection<Estudio> Estudios { get; set; } = [];
}
