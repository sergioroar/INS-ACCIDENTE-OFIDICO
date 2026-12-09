using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace INS.AccidenteOfidico.Pruebas.Integracion;

[Collection(ColeccionAplicativo.Nombre)]
public class SincronizacionTests
{
    private readonly FabricaAplicativo _fabrica;

    public SincronizacionTests(FabricaAplicativo fabrica) => _fabrica = fabrica;

    /// <summary>Lo que envía reporte.js desde IndexedDB: camelCase y enumeraciones como texto.</summary>
    private static object Reporte(Guid idCliente, string municipio = "68689") => new
    {
        idCliente,
        tipoAnimal = "Escorpion",
        fechaIncidente = DateOnly.FromDateTime(DateTime.UtcNow.AddHours(-5)).ToString("yyyy-MM-dd"),
        horaIncidente = "21:15:00",
        codigoDepartamento = "68",
        codigoMunicipio = municipio,
        gravedad = "Leve",
        latitud = 6.8812,
        longitud = -73.4105,
        autorizaDatos = true,
        escorpion = new { colorGeneral = "Amarillo", tamano = "De5a10", tenazasGrandes = false },
    };

    private static async Task<HttpRequestMessage> PeticionAsync(HttpClient cliente, object cuerpo, bool conToken = true)
    {
        var peticion = new HttpRequestMessage(HttpMethod.Post, "/api/reportes/sincronizar") { Content = JsonContent.Create(cuerpo) };
        if (conToken)
        {
            using var json = JsonDocument.Parse(await cliente.GetStringAsync("/api/antifalsificacion"));
            peticion.Headers.Add("RequestVerificationToken", json.RootElement.GetProperty("token").GetString());
        }
        return peticion;
    }

    [Fact] // HU-21
    public async Task Sincronizar_nuevo_devuelve_201_y_numero()
    {
        var (cliente, _) = await Sesiones.IniciarSesionAsync(_fabrica);
        var respuesta = await cliente.SendAsync(await PeticionAsync(cliente, Reporte(Guid.NewGuid())));

        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
        using var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
        Assert.True(json.RootElement.GetProperty("numero").GetInt32() > 0);
        Assert.Equal("Recibido", json.RootElement.GetProperty("estado").GetString());
    }

    [Fact] // HU-21, Foco de revisión 1
    public async Task Sincronizar_dos_veces_devuelve_200_mismo_numero()
    {
        var (cliente, _) = await Sesiones.IniciarSesionAsync(_fabrica);
        var idCliente = Guid.NewGuid();
        var primera = await cliente.SendAsync(await PeticionAsync(cliente, Reporte(idCliente)));
        var segunda = await cliente.SendAsync(await PeticionAsync(cliente, Reporte(idCliente)));

        Assert.Equal(HttpStatusCode.Created, primera.StatusCode);
        Assert.Equal(HttpStatusCode.OK, segunda.StatusCode);
        using var a = JsonDocument.Parse(await primera.Content.ReadAsStringAsync());
        using var b = JsonDocument.Parse(await segunda.Content.ReadAsStringAsync());
        Assert.Equal(a.RootElement.GetProperty("numero").GetInt32(), b.RootElement.GetProperty("numero").GetInt32());
    }

    [Fact] // HU-21: el teléfono debe saber que perdió la sesión, no recibir la página de ingreso
    public async Task Sincronizar_sin_sesion_devuelve_401_no_302()
    {
        var cliente = Sesiones.Cliente(_fabrica);
        var respuesta = await cliente.PostAsync("/api/reportes/sincronizar", JsonContent.Create(Reporte(Guid.NewGuid())));
        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
    }

    [Fact] // RNF-09
    public async Task Sincronizar_sin_token_devuelve_400()
    {
        var (cliente, _) = await Sesiones.IniciarSesionAsync(_fabrica);
        var respuesta = await cliente.SendAsync(await PeticionAsync(cliente, Reporte(Guid.NewGuid()), conToken: false));
        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
    }

    [Fact] // HU-19, Foco de revisión 2
    public async Task Sincronizar_invalido_devuelve_problemas_por_campo()
    {
        var (cliente, _) = await Sesiones.IniciarSesionAsync(_fabrica);
        var respuesta = await cliente.SendAsync(await PeticionAsync(cliente, Reporte(Guid.NewGuid(), municipio: "05001")));

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        using var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
        var errores = json.RootElement.GetProperty("errors");
        Assert.Equal("Elige un municipio del departamento seleccionado.", errores.GetProperty("codigoMunicipio")[0].GetString());
    }
}
