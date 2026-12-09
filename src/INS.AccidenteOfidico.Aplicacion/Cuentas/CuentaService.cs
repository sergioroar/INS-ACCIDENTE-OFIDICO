using System.Text.RegularExpressions;
using INS.AccidenteOfidico.Dominio;

namespace INS.AccidenteOfidico.Aplicacion.Cuentas;

public partial class CuentaService(IRepositorioCuentas repositorio, TimeProvider reloj) : ICuentaService
{
    public const string MensajeCelular = "Escribe un celular de 10 dígitos que empiece por 3.";

    [GeneratedRegex(@"^3\d{9}$")]
    private static partial Regex Celular();

    public async Task<ResultadoRegistro> RegistrarAsync(RegistroDto dto, string ip, CancellationToken ct)
    {
        var errores = new Dictionary<string, string>();
        var nombre = dto.Nombre?.Trim() ?? "";
        var celular = dto.Celular?.Trim() ?? "";

        if (nombre.Length is < 2 or > 100)
            errores[nameof(RegistroDto.Nombre)] = "Escribe tu nombre (entre 2 y 100 caracteres).";
        if (!Celular().IsMatch(celular))
            errores[nameof(RegistroDto.Celular)] = MensajeCelular;
        if (string.IsNullOrEmpty(dto.Contrasena))
            errores[nameof(RegistroDto.Contrasena)] = "Escribe una contraseña de al menos 10 caracteres.";
        if (dto.ConfirmacionContrasena != dto.Contrasena)
            errores[nameof(RegistroDto.ConfirmacionContrasena)] = "Las dos contraseñas no coinciden.";
        if (!dto.AceptaPolitica)
            errores[nameof(RegistroDto.AceptaPolitica)] = "Debes aceptar la política de tratamiento de datos para crear la cuenta.";
        if (errores.Count > 0)
            return new ResultadoRegistro(false, null, errores);

        var consentimiento = new ConsentimientoDatos
        {
            VersionPolitica = PoliticaDatos.VersionVigente,
            FechaAceptacion = reloj.GetUtcNow(),
            Ip = ip,
        };
        var creacion = await repositorio.CrearAsync(new NuevaCuenta(nombre, celular, dto.Contrasena), consentimiento, ct);
        return new ResultadoRegistro(creacion.Exito, creacion.IdUsuario, creacion.Errores);
    }
}
