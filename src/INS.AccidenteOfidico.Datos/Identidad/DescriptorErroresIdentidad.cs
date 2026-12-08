using Microsoft.AspNetCore.Identity;

namespace INS.AccidenteOfidico.Datos.Identidad;

/// <summary>Mensajes de Identity en español claro.</summary>
public class DescriptorErroresIdentidad : IdentityErrorDescriber
{
    public const string MensajeCelularNoDisponible = "No pudimos crear la cuenta con ese celular. Si ya tienes una, ingresa.";

    public override IdentityError PasswordTooShort(int length) =>
        new() { Code = nameof(PasswordTooShort), Description = $"La contraseña debe tener al menos {length} caracteres. Una frase corta es fácil de recordar." };

    public override IdentityError DuplicateUserName(string userName) =>
        new() { Code = nameof(DuplicateUserName), Description = MensajeCelularNoDisponible };

    public override IdentityError InvalidUserName(string? userName) =>
        new() { Code = nameof(InvalidUserName), Description = "Escribe un celular de 10 dígitos que empiece por 3." };
}
