using INS.AccidenteOfidico.Aplicacion.Cuentas;
using INS.AccidenteOfidico.Datos.Identidad;
using INS.AccidenteOfidico.Dominio;
using Microsoft.AspNetCore.Identity;

namespace INS.AccidenteOfidico.Datos.Repositorios;

public class RepositorioCuentas(UserManager<Usuario> usuarios, AplicativoDbContext db) : IRepositorioCuentas
{
    public async Task<CreacionCuenta> CrearAsync(NuevaCuenta cuenta, ConsentimientoDatos consentimiento, CancellationToken ct)
    {
        // UserManager usa el mismo contexto, así que la transacción cubre la cuenta y el consentimiento.
        // CreateAsync calcula el hash antes de buscar duplicados: el tiempo no revela si el celular existe.
        await using var transaccion = await db.Database.BeginTransactionAsync(ct);
        var usuario = new Usuario { UserName = cuenta.Celular, PhoneNumber = cuenta.Celular, Nombre = cuenta.Nombre };
        var resultado = await usuarios.CreateAsync(usuario, cuenta.Contrasena);
        if (!resultado.Succeeded)
            return new CreacionCuenta(false, null, Errores(resultado));

        consentimiento.IdUsuario = usuario.Id;
        db.Consentimientos.Add(consentimiento);
        await db.SaveChangesAsync(ct);
        await transaccion.CommitAsync(ct);
        return new CreacionCuenta(true, usuario.Id, new Dictionary<string, string>());
    }

    private static Dictionary<string, string> Errores(IdentityResult resultado)
    {
        var errores = new Dictionary<string, string>();
        foreach (var e in resultado.Errors)
        {
            var campo = e.Code is nameof(IdentityErrorDescriber.DuplicateUserName) or nameof(IdentityErrorDescriber.InvalidUserName)
                ? nameof(RegistroDto.Celular)
                : nameof(RegistroDto.Contrasena);
            errores.TryAdd(campo, e.Description);
        }
        return errores;
    }
}
