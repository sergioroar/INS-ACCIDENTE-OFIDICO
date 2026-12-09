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

    [Theory] // HU-02: identidad INS (manual v07) y barra GOV.CO (Res. 1519 de 2020, Anexo 2) en todas las páginas
    [MemberData(nameof(RutasPublicas.Datos), MemberType = typeof(RutasPublicas))]
    public async Task Barra_govco_y_logo_ins_en_todas_las_paginas(string ruta)
    {
        var doc = await Html.LeerAsync(await _fabrica.CreateClient().GetAsync(ruta));
        var govco = doc.QuerySelector(".barra-govco a[href='https://www.gov.co/']");
        Assert.NotNull(govco);
        Assert.NotNull(govco.QuerySelector("img[alt='GOV.CO']"));
        Assert.NotNull(doc.QuerySelector(".encabezado img[src^='/img/marca/logo-ins'][alt='Instituto Nacional de Salud']"));
        Assert.NotNull(doc.QuerySelector(".pie-govco a[href='https://www.gov.co/']"));
    }

    [Theory] // HU-02: cada página se describe en buscadores (Lighthouse SEO)
    [MemberData(nameof(RutasPublicas.Datos), MemberType = typeof(RutasPublicas))]
    public async Task Cada_pagina_tiene_meta_descripcion(string ruta)
    {
        var doc = await Html.LeerAsync(await _fabrica.CreateClient().GetAsync(ruta));
        var descripcion = doc.QuerySelector("meta[name='description']")?.GetAttribute("content");
        Assert.False(string.IsNullOrWhiteSpace(descripcion), $"{ruta} no tiene meta descripción");
        Assert.InRange(descripcion!.Length, 50, 170);
    }

    [Fact] // RNF-14: la tipografía del manual INS se sirve desde el aplicativo
    public async Task Poppins_se_sirve_localmente()
    {
        var cliente = _fabrica.CreateClient();
        var css = await cliente.GetStringAsync("/css/sitio.css");
        Assert.Contains("font-family: \"Poppins\"", css);
        foreach (var peso in new[] { 400, 500, 600, 700 })
            Assert.Equal(HttpStatusCode.OK, (await cliente.GetAsync($"/fonts/poppins-latin-{peso}-normal.woff2")).StatusCode);
    }

    [Theory] // HU-02, plan 2b: las barras GOV.CO quedan dentro de una región con nombre (axe "region")
    [MemberData(nameof(RutasPublicas.Datos), MemberType = typeof(RutasPublicas))]
    public async Task Barras_govco_son_regiones_con_nombre(string ruta)
    {
        var doc = await Html.LeerAsync(await _fabrica.CreateClient().GetAsync(ruta));
        foreach (var barra in doc.QuerySelectorAll(".barra-govco, .pie-govco"))
        {
            Assert.Equal("NAV", barra.TagName);
            Assert.False(string.IsNullOrWhiteSpace(barra.GetAttribute("aria-label")));
        }
        Assert.Equal(2, doc.QuerySelectorAll("nav.barra-govco, nav.pie-govco").Length);
    }
}
