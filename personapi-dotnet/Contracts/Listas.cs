using System.ComponentModel.DataAnnotations;

namespace personapi_dotnet.Contracts;

/// <summary>Qué parte de una lista se quiere.</summary>
public class ListQuery
{
    /// <summary>Texto que debe aparecer en alguno de los campos principales.</summary>
    [StringLength(100, ErrorMessage = "La búsqueda admite hasta {1} caracteres.")]
    public string? Buscar { get; set; }

    [Range(1, 1_000_000, ErrorMessage = "La página debe estar entre {1} y {2}.")]
    public int Pagina { get; set; } = 1;

    /// <summary>Elementos por página.</summary>
    [Range(1, 100, ErrorMessage = "El tamaño debe estar entre {1} y {2}.")]
    public int Tamano { get; set; } = 20;
}

/// <summary>Una página de resultados.</summary>
/// <param name="Items">Elementos de esta página.</param>
/// <param name="Total">Elementos que cumplen la búsqueda, en todas las páginas.</param>
/// <param name="Pagina">Página actual, desde 1.</param>
/// <param name="Tamano">Elementos por página.</param>
public record PagedResult<T>(IReadOnlyList<T> Items, int Total, int Pagina, int Tamano)
{
    public int Paginas => (int)Math.Ceiling(Total / (double)Tamano);
}
