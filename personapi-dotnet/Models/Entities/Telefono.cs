namespace personapi_dotnet.Models.Entities;

public class Telefono : IVersionado
{
    public string Num { get; set; } = null!;
    public string Oper { get; set; } = null!;
    public long Duenio { get; set; }
    public int Version { get; set; }

    public Persona? DuenioNavigation { get; set; }
}
