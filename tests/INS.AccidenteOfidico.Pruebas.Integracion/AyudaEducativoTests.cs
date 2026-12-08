using System.Net;
using Microsoft.EntityFrameworkCore;

namespace INS.AccidenteOfidico.Pruebas.Integracion;

[Collection(ColeccionAplicativo.Nombre)]
public class AyudaEducativoTests
{
    private readonly FabricaAplicativo _fabrica;

    public AyudaEducativoTests(FabricaAplicativo fabrica) => _fabrica = fabrica;

    [Fact] // HU-10
    public async Task CentroAyuda_tiene_tres_pestanas_y_trece_preguntas()
    {
        var doc = await Html.LeerAsync(await _fabrica.CreateClient().GetAsync("/CentroAyuda?pestana=preguntas"));
        Assert.Equal(["Glosario", "Preguntas frecuentes", "Guía de reporte"],
            doc.QuerySelectorAll(".pestanas__lista a").Select(a => a.TextContent.Trim()));
        Assert.Equal(13, doc.QuerySelectorAll(".pregunta-frecuente").Length);
        Assert.NotNull(doc.QuerySelector(".pestanas__lista a[aria-current='page'][href='/CentroAyuda?pestana=preguntas']"));
    }

    [Fact] // HU-10
    public async Task Guia_de_reporte_tiene_ocho_pasos()
    {
        var doc = await Html.LeerAsync(await _fabrica.CreateClient().GetAsync("/CentroAyuda?pestana=guia"));
        Assert.Equal(8, doc.QuerySelectorAll(".paso").Length);
    }

    [Fact] // HU-10
    public async Task Glosario_unificado_sin_duplicados()
    {
        var doc = await Html.LeerAsync(await _fabrica.CreateClient().GetAsync("/CentroAyuda"));
        var terminos = doc.QuerySelectorAll(".termino dt").Select(t => t.TextContent.Trim()).ToList();
        Assert.Equal(23, terminos.Count);
        Assert.Equal(terminos.Count, terminos.Distinct(StringComparer.OrdinalIgnoreCase).Count());
    }

    [Theory] // HU-10, Foco de revisión 1
    [InlineData("/CentroAyuda?pestana=glosario&q=hemotoxico", 1)]
    [InlineData("/CentroAyuda?pestana=desconocida&q=QUELICEROS", 1)]
    [InlineData("/CentroAyuda?q=zzzz", 0)]
    public async Task Glosario_busca_sin_tildes(string ruta, int esperados)
    {
        var respuesta = await _fabrica.CreateClient().GetAsync(ruta);
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var doc = await Html.LeerAsync(respuesta);
        Assert.Equal(esperados, doc.QuerySelectorAll(".termino").Length);
    }

    [Fact] // HU-11, HU-12
    public async Task CentroEducativo_lista_articulos_y_cuestionarios()
    {
        var cliente = _fabrica.CreateClient();
        var articulos = await Html.LeerAsync(await cliente.GetAsync("/CentroEducativo"));
        Assert.Equal(5, articulos.QuerySelectorAll(".tarjeta-articulo").Length);
        var cuestionarios = await Html.LeerAsync(await cliente.GetAsync("/CentroEducativo?pestana=cuestionarios"));
        Assert.Equal(3, cuestionarios.QuerySelectorAll(".tarjeta-cuestionario").Length);
    }

    [Fact] // HU-11
    public async Task Articulo_muestra_secciones()
    {
        var doc = await Html.LeerAsync(await _fabrica.CreateClient().GetAsync("/CentroEducativo/Articulo/campo"));
        Assert.Contains("Prevención en zonas rurales y campo", doc.QuerySelector("h1")!.TextContent);
        Assert.Equal(4, doc.QuerySelectorAll(".seccion-articulo").Length);
        Assert.Contains("Contenido en validación por el INS", doc.Body!.TextContent);
    }

    [Theory] // HU-11, HU-12, Foco de revisión 2
    [InlineData("/CentroEducativo/Articulo/no-existe", "No encontramos ese artículo")]
    [InlineData("/CentroEducativo/Cuestionario/999", "No encontramos ese cuestionario")]
    public async Task Contenido_inexistente_responde_404(string ruta, string mensaje)
    {
        var respuesta = await _fabrica.CreateClient().GetAsync(ruta);
        Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
        var doc = await Html.LeerAsync(respuesta);
        Assert.Contains(mensaje, doc.Body!.TextContent);
        Assert.NotNull(doc.QuerySelector("a[href='tel:123']"));
    }

    [Fact] // HU-12, RNF-09
    public async Task Cuestionario_post_muestra_puntaje()
    {
        var (id, preguntas) = await PrimerCuestionarioAsync();
        var cliente = _fabrica.CreateClient();
        var formulario = await Html.LeerAsync(await cliente.GetAsync($"/CentroEducativo/Cuestionario/{id}"));
        Assert.Equal(preguntas.Count, formulario.QuerySelectorAll("fieldset.pregunta-cuestionario").Length);
        var token = formulario.QuerySelector("input[name='__RequestVerificationToken']")!.GetAttribute("value")!;

        var campos = new List<KeyValuePair<string, string>> { new("__RequestVerificationToken", token) };
        campos.AddRange(preguntas.Select(p => new KeyValuePair<string, string>($"respuestas[{p.Id}]", p.Correcta.ToString())));
        var respuesta = await cliente.PostAsync($"/CentroEducativo/Cuestionario/{id}", new FormUrlEncodedContent(campos));

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var doc = await Html.LeerAsync(respuesta);
        Assert.Contains($"Respondiste correctamente {preguntas.Count} de {preguntas.Count}", doc.Body!.TextContent);
    }

    [Fact] // RNF-09
    public async Task Cuestionario_post_sin_token_es_rechazado()
    {
        var (id, _) = await PrimerCuestionarioAsync();
        var respuesta = await _fabrica.CreateClient().PostAsync($"/CentroEducativo/Cuestionario/{id}",
            new FormUrlEncodedContent([new("respuestas[1]", "A")]));
        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
    }

    private async Task<(int Id, List<(int Id, char Correcta)> Preguntas)> PrimerCuestionarioAsync()
    {
        await using var db = _fabrica.CrearDbContext();
        var c = await db.Cuestionarios.Include(x => x.Preguntas).OrderBy(x => x.Id).FirstAsync();
        return (c.Id, c.Preguntas.Select(p => (p.Id, p.Correcta)).ToList());
    }
}
