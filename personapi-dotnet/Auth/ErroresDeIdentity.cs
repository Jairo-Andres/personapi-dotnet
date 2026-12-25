using Microsoft.AspNetCore.Identity;

namespace personapi_dotnet.Auth;

/// <summary>Los mensajes de Identity que puede ver una persona, en español.</summary>
public class ErroresDeIdentity : IdentityErrorDescriber
{
    public override IdentityError PasswordMismatch() => Error(nameof(PasswordMismatch), "La contraseña actual no es correcta.");

    public override IdentityError PasswordTooShort(int length) =>
        Error(nameof(PasswordTooShort), $"La contraseña debe tener al menos {length} caracteres.");

    public override IdentityError PasswordRequiresDigit() => Error(nameof(PasswordRequiresDigit), "Falta un número.");

    public override IdentityError PasswordRequiresLower() => Error(nameof(PasswordRequiresLower), "Falta una letra minúscula.");

    public override IdentityError PasswordRequiresUpper() => Error(nameof(PasswordRequiresUpper), "Falta una letra mayúscula.");

    public override IdentityError PasswordRequiresNonAlphanumeric() =>
        Error(nameof(PasswordRequiresNonAlphanumeric), "Falta un símbolo, por ejemplo un guion.");

    public override IdentityError InvalidUserName(string? userName) =>
        Error(nameof(InvalidUserName), "El usuario solo admite letras sin tilde, números y los signos - . _ @ +");

    public override IdentityError DuplicateUserName(string userName) =>
        Error(nameof(DuplicateUserName), "Ya hay una cuenta con ese usuario.");

    private static IdentityError Error(string code, string description) => new() { Code = code, Description = description };
}
