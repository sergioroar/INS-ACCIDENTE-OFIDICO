using System.Net;

namespace INS.AccidenteOfidico.Pruebas.Integracion;

[Collection(ColeccionAplicativo.Nombre)]
public class EscorpionesAranasTests
{
    private readonly FabricaAplicativo _fabrica;

    public EscorpionesAranasTests(FabricaAplicativo fabrica) => _fabrica = fabrica;

    [Theory] // HU-05, HU-06, Foco de revisión 3
    [InlineData("/Escorpiones", "No se encontraron escorpiones", "Síntomas leves y localizados", "Causa síntomas locales importantes", "Puede causar síntomas graves")]
    [InlineData("/Aranas", "No se encontraron arañas", "Mordedura poco peligrosa", "Causa dolor y síntomas locales", "Puede causar necrosis y síntomas graves")]
    public async Task Catalogo_vacio_muestra_mensaje_y_filtros(string ruta, string vacio, string bajo, string moderado, string alto)
    {
        var respuesta = await _fabrica.CreateClient().GetAsync(ruta);
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var doc = await Html.LeerAsync(respuesta);
        Assert.Contains(vacio, doc.QuerySelector(".catalogo__vacio")!.TextContent);
        var niveles = doc.QuerySelectorAll(".definicion-nivel").Select(n => n.TextContent).ToArray();
        Assert.Equal(4, niveles.Length);
        Assert.Contains(bajo, niveles[0]);
        Assert.Contains(moderado, niveles[1]);
        Assert.Contains(alto, niveles[2]);
        Assert.Contains("Muy alto", niveles[3]);
        Assert.Contains("Requiere atención médica inmediata", niveles[3]);
    }

    [Theory] // HU-05, HU-06, plan 2b tarea 2: sin especies no hay nada que filtrar
    [InlineData("/Escorpiones")]
    [InlineData("/Aranas")]
    public async Task Catalogo_vacio_no_muestra_filtros(string ruta)
    {
        var doc = await Html.LeerAsync(await _fabrica.CreateClient().GetAsync(ruta));
        Assert.NotNull(doc.QuerySelector(".catalogo__vacio"));
        Assert.Null(doc.QuerySelector("form.filtro"));
    }

    [Theory] // HU-05, HU-06, Foco de revisión 3
    [InlineData("/Escorpiones?nivel=Z")]
    [InlineData("/Escorpiones?nivel=G1")]
    [InlineData("/Escorpiones?nivel=7")]
    [InlineData("/Aranas?nivel=&q=")]
    public async Task Filtro_con_nivel_invalido_no_falla(string ruta)
    {
        var respuesta = await _fabrica.CreateClient().GetAsync(ruta);
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var doc = await Html.LeerAsync(respuesta);
        Assert.Null(doc.QuerySelector("select#nivel option[selected]:not([value=''])"));
    }

    [Fact] // HU-05, Foco de revisión 2
    public async Task Ficha_de_escorpion_inexistente_responde_404()
    {
        var respuesta = await _fabrica.CreateClient().GetAsync("/Escorpiones/Detalle/1");
        Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
        Assert.Contains("No encontramos esa especie", await respuesta.Content.ReadAsStringAsync());
    }
}
