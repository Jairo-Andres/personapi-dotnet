namespace personapi_dotnet.Models.Entities;

public class Estudio : IVersionado
{
    public int IdProf { get; set; }
    public long CcPer { get; set; }
    public DateOnly? Fecha { get; set; }
    public string? Univer { get; set; }
    public int Version { get; set; }

    public Persona? CcPerNavigation { get; set; }
    public Profesion? IdProfNavigation { get; set; }
}
