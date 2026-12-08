using System.Net;

namespace INS.AccidenteOfidico.Pruebas.Integracion;

[Collection(ColeccionAplicativo.Nombre)]
public class PlantillaTests
{
    private readonly FabricaAplicativo _fabrica;

    public PlantillaTests(FabricaAplicativo fabrica) => _fabrica = fabrica;

    [Theory] // HU-02
    [MemberData(nameof(RutasPublicas.Datos), MemberType = typeof(RutasPublicas))]
    public async Task Todas_las_paginas_publicas_muestran_emergencias(string ruta)
    {
        var respuesta = await _fabrica.CreateClient().GetAsync(ruta);
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var doc = await Html.LeerAsync(respuesta);
        Assert.NotNull(doc.QuerySelector("a[href='tel:123']"));
        Assert.NotNull(doc.QuerySelector("a[href='tel:018000916012']"));
    }

    [Fact] // HU-02, Foco de revisión 2
    public async Task Pagina_inexistente_responde_404_con_emergencias()
    {
        var respuesta = await _fabrica.CreateClient().GetAsync("/no-existe");
        Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
        var doc = await Html.LeerAsync(respuesta);
        Assert.NotNull(doc.QuerySelector("a[href='tel:123']"));
        Assert.NotNull(doc.QuerySelector("a[href='tel:018000916012']"));
    }

    [Fact] // Foco de revisión 4, RNF-11, RNF-13
    public async Task Menu_movil_es_accesible()
    {
        var doc = await Html.LeerAsync(await _fabrica.CreateClient().GetAsync("/"));
        Assert.NotNull(doc.QuerySelector("button[aria-controls='menu-principal'][aria-expanded='false']"));
        Assert.NotNull(doc.QuerySelector("nav#menu-principal"));
    }

    [Fact] // HU-02
    public async Task Menu_tiene_las_secciones_en_orden()
    {
        var doc = await Html.LeerAsync(await _fabrica.CreateClient().GetAsync("/"));
        var textos = doc.QuerySelectorAll("nav#menu-principal a").Select(a => a.TextContent.Trim()).ToArray();
        string[] esperados =
        [
            "Inicio", "Serpientes", "Escorpiones", "Arañas", "Primeros auxilios", "Hospitales",
            "Prevención", "Centro de ayuda", "Centro educativo", "Reportar incidente", "Libro digital", "Geovisor",
        ];
        Assert.Equal(esperados, textos);
    }

    [Theory] // HU-02, Foco de revisión 2
    [InlineData("/Error/200")]
    [InlineData("/Error/999")]
    public async Task Pagina_de_error_con_codigo_no_valido_responde_404(string ruta)
    {
        var respuesta = await _fabrica.CreateClient().GetAsync(ruta);
        Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
    }

    [Fact] // HU-02: la página de error se re-ejecuta con el mismo método; un POST no debe volverse 400
    public async Task Post_a_ruta_inexistente_devuelve_404_con_emergencias()
    {
        var respuesta = await _fabrica.CreateClient().PostAsync("/no-existe", new StringContent(""));
        Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
        var doc = await Html.LeerAsync(respuesta);
        Assert.NotNull(doc.QuerySelector("a[href='tel:123']"));
    }
}
