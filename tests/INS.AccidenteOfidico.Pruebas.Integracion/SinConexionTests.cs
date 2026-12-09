using System.Net;
using System.Text.Json;

namespace INS.AccidenteOfidico.Pruebas.Integracion;

[Collection(ColeccionAplicativo.Nombre)]
public class SinConexionTests
{
    private readonly FabricaAplicativo _fabrica;

    public SinConexionTests(FabricaAplicativo fabrica) => _fabrica = fabrica;

    [Fact] // HU-15
    public async Task Manifiesto_valido()
    {
        var respuesta = await _fabrica.CreateClient().GetAsync("/manifest.webmanifest");
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        using var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
        var raiz = json.RootElement;
        Assert.False(string.IsNullOrWhiteSpace(raiz.GetProperty("name").GetString()));
        Assert.Equal("/", raiz.GetProperty("start_url").GetString());
        Assert.Equal("standalone", raiz.GetProperty("display").GetString());
        Assert.Equal("es-CO", raiz.GetProperty("lang").GetString());
        var tamanos = raiz.GetProperty("icons").EnumerateArray().Select(i => i.GetProperty("sizes").GetString()).ToList();
        Assert.Contains("192x192", tamanos);
        Assert.Contains("512x512", tamanos);
        foreach (var icono in raiz.GetProperty("icons").EnumerateArray())
            Assert.Equal(HttpStatusCode.OK, (await _fabrica.CreateClient().GetAsync(icono.GetProperty("src").GetString())).StatusCode);
    }

    [Fact] // HU-15: una versión nueva del service worker se instala sin esperar la caché HTTP
    public async Task Service_worker_se_sirve_como_javascript_sin_cache_http()
    {
        var respuesta = await _fabrica.CreateClient().GetAsync("/sw.js");
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.Equal("text/javascript", respuesta.Content.Headers.ContentType?.MediaType);
        Assert.Contains("no-cache", respuesta.Headers.CacheControl?.ToString());
    }

    [Fact] // HU-15, Foco de revisión 5
    public async Task Pagina_sin_conexion_tiene_botones_de_emergencia()
    {
        var respuesta = await _fabrica.CreateClient().GetAsync("/SinConexion");
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var doc = await Html.LeerAsync(respuesta);
        Assert.Contains("Sin conexión", doc.QuerySelector("h1")?.TextContent);
        Assert.NotNull(doc.QuerySelector("a[href='tel:123']"));
    }

    [Fact] // HU-15
    public async Task Plantilla_enlaza_manifiesto_y_registra_el_service_worker()
    {
        var doc = await Html.LeerAsync(await _fabrica.CreateClient().GetAsync("/"));
        Assert.NotNull(doc.QuerySelector("link[rel='manifest'][href='/manifest.webmanifest']"));
        Assert.NotNull(doc.QuerySelector("meta[name='theme-color']"));
        Assert.NotNull(doc.QuerySelector("script[src^='/js/registro-sw.js']"));
    }

    [Fact] // HU-15, plan 2b: si una ruta de la precarga no existe, cache.addAll falla y el aplicativo no funciona sin señal
    public async Task Precarga_del_service_worker_responde_200()
    {
        var cliente = _fabrica.CreateClient();
        var sw = await cliente.GetStringAsync("/sw.js");
        var bloque = System.Text.RegularExpressions.Regex.Match(sw, @"const PRECARGA = \[(.*?)\];", System.Text.RegularExpressions.RegexOptions.Singleline).Groups[1].Value;
        var rutas = System.Text.RegularExpressions.Regex.Matches(bloque, "\"([^\"]+)\"").Select(m => m.Groups[1].Value).ToArray();
        Assert.Contains("/img/especies/bothrops-asper-400.webp", rutas);
        foreach (var ruta in rutas)
            Assert.True((await cliente.GetAsync(ruta)).IsSuccessStatusCode, ruta);
    }
}
