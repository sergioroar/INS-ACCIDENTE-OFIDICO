using Microsoft.AspNetCore.Identity;

namespace INS.AccidenteOfidico.Datos.Identidad;

/// <summary>Cuenta de quien reporta. El nombre de usuario es el número de celular.</summary>
public class Usuario : IdentityUser<int>
{
    public required string Nombre { get; set; }
}
