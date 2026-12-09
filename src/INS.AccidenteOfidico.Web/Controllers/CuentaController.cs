using INS.AccidenteOfidico.Aplicacion.Cuentas;
using INS.AccidenteOfidico.Datos.Identidad;
using INS.AccidenteOfidico.Web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace INS.AccidenteOfidico.Web.Controllers;

public class CuentaController(ICuentaService cuentas, UserManager<Usuario> usuarios, SignInManager<Usuario> ingreso) : Controller
{
    private const string Destino = "/Reportes/Nuevo";

    [HttpGet]
    public IActionResult Registro() => View(new RegistroVista());

    [HttpPost]
    public async Task<IActionResult> Registro(RegistroVista m, CancellationToken ct)
    {
        var dto = new RegistroDto(m.Nombre ?? "", m.Celular ?? "", m.Contrasena ?? "", m.ConfirmacionContrasena ?? "", m.AceptaPolitica);
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "desconocida";
        var resultado = await cuentas.RegistrarAsync(dto, ip, ct);
        if (!resultado.Exito)
        {
            ModelState.Clear();
            foreach (var (campo, mensaje) in resultado.Errores)
                ModelState.AddModelError(campo, mensaje);
            return View(m);
        }

        var usuario = await usuarios.FindByIdAsync(resultado.IdUsuario!.Value.ToString());
        await ingreso.SignInAsync(usuario!, isPersistent: true);
        return Redirect(Destino);
    }

    [HttpGet]
    public IActionResult Ingreso(string? returnUrl) => View(new IngresoVista());

    [HttpPost]
    public async Task<IActionResult> Ingreso(IngresoVista m, string? returnUrl)
    {
        var resultado = await ingreso.PasswordSignInAsync(m.Celular?.Trim() ?? "", m.Contrasena ?? "", isPersistent: true, lockoutOnFailure: true);
        if (resultado.Succeeded)
            return Redirect(Url.IsLocalUrl(returnUrl) ? returnUrl! : Destino);

        ModelState.Clear();
        ModelState.AddModelError("", resultado.IsLockedOut
            ? "Tu cuenta está bloqueada por 15 minutos por varios intentos fallidos. Intenta de nuevo más tarde."
            : "El celular o la contraseña no coinciden.");
        return View(m);
    }

    [HttpPost]
    public async Task<IActionResult> Salir()
    {
        await ingreso.SignOutAsync();
        return Redirect("/");
    }
}
