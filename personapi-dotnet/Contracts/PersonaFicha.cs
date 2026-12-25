namespace personapi_dotnet.Contracts;

/// <summary>Una persona con todo lo que tiene registrado.</summary>
public record PersonaFicha(PersonaDto Persona, IReadOnlyList<TelefonoDto> Telefonos, IReadOnlyList<EstudioDto> Estudios);
