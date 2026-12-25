namespace personapi_dotnet.Contracts;

/// <summary>
/// Totales y repartos para los gráficos. Las edades van por década y género, y no incluyen a quien no la tiene
/// registrada; las profesiones son las ocho con más estudios; los años, solo los que tienen alguno.
/// </summary>
public record PanelDto(
    int Personas,
    int Profesiones,
    int Estudios,
    int Telefonos,
    IReadOnlyList<GrupoEdadDto> Edades,
    IReadOnlyList<ConteoDto> ProfesionesMasEstudiadas,
    IReadOnlyList<ConteoDto> EstudiosPorAnio,
    IReadOnlyList<ConteoDto> Operadores);

/// <summary>Personas de una década de edad: <c>Desde</c> 20 son las de 20 a 29 años.</summary>
public record GrupoEdadDto(int Desde, int Mujeres, int Hombres);

public record ConteoDto(string Nombre, int Total);
