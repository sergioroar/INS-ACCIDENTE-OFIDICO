using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace INS.AccidenteOfidico.Pruebas.Integracion;

/// <summary>Cuentas de prueba. Todas las pruebas comparten la base, así que cada cuenta usa un celular único.</summary>
public static class Sesiones
{
    public const string Contrasena = "lluvia en la vereda";
    private static int _contador = 500_000_000;

    public static string CelularUnico() => "3" + Interlocked.Increment(ref _contador).ToString("D9");

    /// <summary>Cliente que guarda cookies, no sigue redirecciones y usa https (la cookie de sesión es Secure).</summary>
    public static HttpClient Cliente(FabricaAplicativo f) => f.CreateClient(new WebApplicationFactoryClientOptions
    {
        AllowAutoRedirect = false,
        HandleCookies = true,
        BaseAddress = new Uri("https://localhost"),
    });

    /// <summary>Token antifalsificación del primer formulario de la página.</summary>
    public static async Task<string> TokenAsync(HttpClient cliente, string ruta)
    {
        var doc = await Html.LeerAsync(await cliente.GetAsync(ruta));
        return doc.QuerySelector("input[name='__RequestVerificationToken']")?.GetAttribute("value")
            ?? throw new InvalidOperationException($"{ruta} no tiene token antifalsificación.");
    }

    public static async Task<HttpResponseMessage> RegistrarAsync(HttpClient cliente, string celular, string nombre = "Persona de prueba",
        string contrasena = Contrasena, bool aceptaPolitica = true)
    {
        var campos = new Dictionary<string, string>
        {
            ["Nombre"] = nombre,
            ["Celular"] = celular,
            ["Contrasena"] = contrasena,
            ["ConfirmacionContrasena"] = contrasena,
            ["AceptaPolitica"] = aceptaPolitica ? "true" : "false",
            ["__RequestVerificationToken"] = await TokenAsync(cliente, "/Cuenta/Registro"),
        };
        return await cliente.PostAsync("/Cuenta/Registro", new FormUrlEncodedContent(campos));
    }

    public static async Task<HttpResponseMessage> IngresarAsync(HttpClient cliente, string celular, string contrasena)
    {
        var campos = new Dictionary<string, string>
        {
            ["Celular"] = celular,
            ["Contrasena"] = contrasena,
            ["__RequestVerificationToken"] = await TokenAsync(cliente, "/Cuenta/Ingreso"),
        };
        return await cliente.PostAsync("/Cuenta/Ingreso", new FormUrlEncodedContent(campos));
    }

    /// <summary>Registra una cuenta nueva y devuelve un cliente con la sesión iniciada.</summary>
    public static async Task<(HttpClient Cliente, string Celular)> IniciarSesionAsync(FabricaAplicativo f)
    {
        var cliente = Cliente(f);
        var celular = CelularUnico();
        var respuesta = await RegistrarAsync(cliente, celular);
        if (respuesta.StatusCode != HttpStatusCode.Redirect)
            throw new InvalidOperationException($"El registro de prueba devolvió {(int)respuesta.StatusCode}.");
        return (cliente, celular);
    }
}
