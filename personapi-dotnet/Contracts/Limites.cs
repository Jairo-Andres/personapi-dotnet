namespace personapi_dotnet.Contracts;

internal static class Limites
{
    /// <summary>
    /// Diez dígitos. Es <c>double</c> porque <c>RangeAttribute</c> no acepta <c>long</c>;
    /// el valor está muy por debajo de 2^53, así que la comparación es exacta.
    /// </summary>
    public const double CedulaMaxima = 9_999_999_999;
}
