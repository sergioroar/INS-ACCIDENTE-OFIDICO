using INS.AccidenteOfidico.Dominio;

namespace INS.AccidenteOfidico.Aplicacion.Cuentas;

public record RegistroDto(string Nombre, string Celular, string Contrasena, string ConfirmacionContrasena, bool AceptaPolitica);

/// <summary>Errores indexados por el nombre de la propiedad de <see cref="RegistroDto"/>.</summary>
public record ResultadoRegistro(bool Exito, int? IdUsuario, IReadOnlyDictionary<string, string> Errores);

public record NuevaCuenta(string Nombre, string Celular, string Contrasena);

/// <summary>Resultado de crear la cuenta; los errores usan los mismos nombres de propiedad que el registro.</summary>
public record CreacionCuenta(bool Exito, int? IdUsuario, IReadOnlyDictionary<string, string> Errores);

public interface IRepositorioCuentas
{
    /// <summary>Crea la cuenta y su consentimiento en una sola transacción: los dos o ninguno.</summary>
    Task<CreacionCuenta> CrearAsync(NuevaCuenta cuenta, ConsentimientoDatos consentimiento, CancellationToken ct);
}

public interface ICuentaService
{
    Task<ResultadoRegistro> RegistrarAsync(RegistroDto dto, string ip, CancellationToken ct);
}
