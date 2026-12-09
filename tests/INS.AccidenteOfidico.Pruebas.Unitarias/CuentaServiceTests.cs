using INS.AccidenteOfidico.Aplicacion.Cuentas;
using INS.AccidenteOfidico.Dominio;

namespace INS.AccidenteOfidico.Pruebas.Unitarias;

public class CuentaServiceTests
{
    private static readonly DateTimeOffset Ahora = new(2026, 12, 8, 9, 30, 0, TimeSpan.Zero);

    private sealed class RelojFalso : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => Ahora;
    }

    private sealed class RepositorioFalso : IRepositorioCuentas
    {
        public NuevaCuenta? Cuenta { get; private set; }
        public ConsentimientoDatos? Consentimiento { get; private set; }

        public Task<CreacionCuenta> CrearAsync(NuevaCuenta cuenta, ConsentimientoDatos consentimiento, CancellationToken ct)
        {
            Cuenta = cuenta;
            Consentimiento = consentimiento;
            return Task.FromResult(new CreacionCuenta(true, 7, new Dictionary<string, string>()));
        }
    }

    private static RegistroDto Valido(string celular = "3123456789", bool acepta = true, string confirmacion = "lluvia en la vereda") =>
        new("Ana Pérez", celular, "lluvia en la vereda", confirmacion, acepta);

    private static (CuentaService Servicio, RepositorioFalso Repositorio) Crear()
    {
        var repo = new RepositorioFalso();
        return (new CuentaService(repo, new RelojFalso()), repo);
    }

    [Fact] // HU-16
    public async Task Registro_sin_aceptar_politica_falla()
    {
        var (servicio, repo) = Crear();
        var r = await servicio.RegistrarAsync(Valido(acepta: false), "10.0.0.1", default);
        Assert.False(r.Exito);
        Assert.Equal("Debes aceptar la política de tratamiento de datos para crear la cuenta.", r.Errores["AceptaPolitica"]);
        Assert.Null(repo.Cuenta);
    }

    [Theory] // HU-16
    [InlineData("312345678")]
    [InlineData("2123456789")]
    [InlineData("31234567890")]
    public async Task Celular_invalido_falla(string celular)
    {
        var (servicio, repo) = Crear();
        var r = await servicio.RegistrarAsync(Valido(celular), "10.0.0.1", default);
        Assert.False(r.Exito);
        Assert.Equal("Escribe un celular de 10 dígitos que empiece por 3.", r.Errores["Celular"]);
        Assert.Null(repo.Cuenta);
    }

    [Fact] // HU-16
    public async Task Confirmacion_distinta_falla()
    {
        var (servicio, _) = Crear();
        var r = await servicio.RegistrarAsync(Valido(confirmacion: "otra cosa distinta"), "10.0.0.1", default);
        Assert.False(r.Exito);
        Assert.True(r.Errores.ContainsKey("ConfirmacionContrasena"));
    }

    [Fact] // HU-16, RNF-08
    public async Task Registro_valido_guarda_consentimiento_con_version_e_ip()
    {
        var (servicio, repo) = Crear();
        var r = await servicio.RegistrarAsync(Valido(), "10.0.0.1", default);
        Assert.True(r.Exito);
        Assert.Equal(7, r.IdUsuario);
        Assert.Equal("3123456789", repo.Cuenta!.Celular);
        Assert.Equal("1.0", repo.Consentimiento!.VersionPolitica);
        Assert.Equal("10.0.0.1", repo.Consentimiento.Ip);
        Assert.Equal(Ahora, repo.Consentimiento.FechaAceptacion);
    }
}
