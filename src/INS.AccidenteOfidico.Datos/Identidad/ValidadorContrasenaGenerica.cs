using System.Reflection;
using Microsoft.AspNetCore.Identity;

namespace INS.AccidenteOfidico.Datos.Identidad;

/// <summary>Rechaza contraseñas comunes y las que contienen el celular (RNF-03, PETIC).</summary>
public class ValidadorContrasenaGenerica : IPasswordValidator<Usuario>
{
    private static readonly Lazy<HashSet<string>> Genericas = new(Cargar);

    public Task<IdentityResult> ValidateAsync(UserManager<Usuario> manager, Usuario user, string? password)
    {
        if (string.IsNullOrEmpty(password))
            return Task.FromResult(IdentityResult.Success);
        if (Genericas.Value.Contains(password.Trim()))
            return Task.FromResult(IdentityResult.Failed(new IdentityError
            {
                Code = "ContrasenaGenerica",
                Description = "Esa contraseña es muy común. Escribe una frase que solo tú conozcas.",
            }));
        if (!string.IsNullOrEmpty(user.UserName) && password.Contains(user.UserName, StringComparison.OrdinalIgnoreCase))
            return Task.FromResult(IdentityResult.Failed(new IdentityError
            {
                Code = "ContrasenaConCelular",
                Description = "La contraseña no puede contener tu número de celular.",
            }));
        return Task.FromResult(IdentityResult.Success);
    }

    private static HashSet<string> Cargar()
    {
        using var flujo = Assembly.GetExecutingAssembly().GetManifestResourceStream("INS.AccidenteOfidico.Datos.Identidad.contrasenas-genericas.txt")
            ?? throw new InvalidOperationException("Falta la lista de contraseñas genéricas.");
        using var lector = new StreamReader(flujo);
        return lector.ReadToEnd()
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(l => !l.StartsWith('#'))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
    }
}
