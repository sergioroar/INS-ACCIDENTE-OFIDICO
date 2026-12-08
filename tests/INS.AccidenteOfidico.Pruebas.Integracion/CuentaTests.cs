using System.Net;
using Microsoft.EntityFrameworkCore;

namespace INS.AccidenteOfidico.Pruebas.Integracion;

[Collection(ColeccionAplicativo.Nombre)]
public class CuentaTests
{
    private readonly FabricaAplicativo _fabrica;

    public CuentaTests(FabricaAplicativo fabrica) => _fabrica = fabrica;

    [Fact] // HU-16
    public async Task Registro_crea_cuenta_y_deja_sesion_iniciada()
    {
        var cliente = Sesiones.Cliente(_fabrica);
        var respuesta = await Sesiones.RegistrarAsync(cliente, Sesiones.CelularUnico());

        Assert.Equal(HttpStatusCode.Redirect, respuesta.StatusCode);
        Assert.Equal("/Reportes/Nuevo", respuesta.Headers.Location?.OriginalString);
        Assert.Contains(respuesta.Headers.GetValues("Set-Cookie"), c => c.StartsWith(".AspNetCore.Identity.Application="));

        var doc = await Html.LeerAsync(await cliente.GetAsync("/"));
        Assert.NotNull(doc.QuerySelector("form[action='/Cuenta/Salir']"));
    }

    [Theory] // HU-16, RNF-04
    [InlineData("corta123")]
    [InlineData("1234567890")]
    public async Task Contrasena_corta_o_generica_se_rechaza(string contrasena)
    {
        var respuesta = await Sesiones.RegistrarAsync(Sesiones.Cliente(_fabrica), Sesiones.CelularUnico(), contrasena: contrasena);

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var doc = await Html.LeerAsync(respuesta);
        var mensaje = doc.QuerySelector("[data-valmsg-for='Contrasena']")?.TextContent.Trim();
        Assert.False(string.IsNullOrEmpty(mensaje));
    }

    [Fact] // HU-16, Foco de revisión 4
    public async Task Celular_repetido_no_revela_la_cuenta()
    {
        var celular = Sesiones.CelularUnico();
        await Sesiones.RegistrarAsync(Sesiones.Cliente(_fabrica), celular, nombre: "Nombre Reservado Ofidico");

        var respuesta = await Sesiones.RegistrarAsync(Sesiones.Cliente(_fabrica), celular, nombre: "Otra Persona");

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var html = await respuesta.Content.ReadAsStringAsync();
        Assert.Contains("No pudimos crear la cuenta con ese celular. Si ya tienes una, ingresa.", html);
        Assert.DoesNotContain("Nombre Reservado Ofidico", html);
    }

    [Fact] // HU-17, RNF-05
    public async Task Cinco_fallos_bloquean_quince_minutos()
    {
        var celular = Sesiones.CelularUnico();
        await Sesiones.RegistrarAsync(Sesiones.Cliente(_fabrica), celular);

        var cliente = Sesiones.Cliente(_fabrica);
        for (var i = 0; i < 5; i++)
            await Sesiones.IngresarAsync(cliente, celular, "contrasena equivocada");
        var respuesta = await Sesiones.IngresarAsync(cliente, celular, Sesiones.Contrasena);

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.Contains("Tu cuenta está bloqueada por 15 minutos", await respuesta.Content.ReadAsStringAsync());
    }

    [Fact] // HU-17
    public async Task Ingreso_correcto_redirige_al_returnUrl_local()
    {
        var celular = Sesiones.CelularUnico();
        await Sesiones.RegistrarAsync(Sesiones.Cliente(_fabrica), celular);

        var cliente = Sesiones.Cliente(_fabrica);
        var token = await Sesiones.TokenAsync(cliente, "/Cuenta/Ingreso");
        var respuesta = await cliente.PostAsync("/Cuenta/Ingreso?returnUrl=https%3A%2F%2Fmalicioso.example", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["Celular"] = celular, ["Contrasena"] = Sesiones.Contrasena, ["__RequestVerificationToken"] = token,
        }));

        Assert.Equal(HttpStatusCode.Redirect, respuesta.StatusCode);
        Assert.Equal("/Reportes/Nuevo", respuesta.Headers.Location?.OriginalString);
    }

    [Fact] // RNF-03, RNF-08
    public async Task Contrasena_se_guarda_cifrada_y_el_consentimiento_con_version()
    {
        var celular = Sesiones.CelularUnico();
        await Sesiones.RegistrarAsync(Sesiones.Cliente(_fabrica), celular);

        await using var db = _fabrica.CrearDbContext();
        var usuario = await db.Users.SingleAsync(u => u.UserName == celular);
        Assert.NotNull(usuario.PasswordHash);
        Assert.DoesNotContain(Sesiones.Contrasena, usuario.PasswordHash);
        Assert.StartsWith("AQAAAA", usuario.PasswordHash); // formato v3 de Identity: PBKDF2
        var consentimiento = await db.Consentimientos.SingleAsync(c => c.IdUsuario == usuario.Id);
        Assert.Equal("1.0", consentimiento.VersionPolitica);
    }

    [Fact] // RNF-08
    public async Task Politica_de_datos_es_publica()
    {
        var respuesta = await _fabrica.CreateClient().GetAsync("/PoliticaDatos");
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.Contains("Versión 1.0", await respuesta.Content.ReadAsStringAsync());
    }

    [Fact] // RNF-09
    public async Task Registro_sin_token_es_rechazado()
    {
        var respuesta = await Sesiones.Cliente(_fabrica).PostAsync("/Cuenta/Registro", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["Nombre"] = "Sin token", ["Celular"] = Sesiones.CelularUnico(), ["Contrasena"] = Sesiones.Contrasena,
            ["ConfirmacionContrasena"] = Sesiones.Contrasena, ["AceptaPolitica"] = "true",
        }));
        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
    }
}
