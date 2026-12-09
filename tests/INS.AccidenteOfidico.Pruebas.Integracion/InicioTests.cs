using INS.AccidenteOfidico.Dominio;

namespace INS.AccidenteOfidico.Pruebas.Integracion;

[Collection(ColeccionAplicativo.Nombre)]
public class InicioTests
{
    private readonly FabricaAplicativo _fabrica;

    public InicioTests(FabricaAplicativo fabrica) => _fabrica = fabrica;

    [Fact] // HU-01
    public async Task Inicio_tiene_cuatro_accesos_y_enlaces_ins()
    {
        var doc = await Html.LeerAsync(await _fabrica.CreateClient().GetAsync("/"));
        var accesos = doc.QuerySelectorAll("#contenido .acceso").Select(a => a.GetAttribute("href") ?? "").ToArray();
        Assert.Equal(["/PrimerosAuxilios", "/Serpientes", "/Hospitales", "/Prevencion"], accesos);
        Assert.NotNull(doc.QuerySelector("#contenido a[href='https://serpientes.ins.gov.co/']"));
        Assert.NotNull(doc.QuerySelector("#contenido a[href='https://ofidismo.ins.gov.co/']"));
    }

    [Fact] // HU-18, plan 2b tarea 2
    public async Task Inicio_tiene_acceso_a_reportar()
    {
        var doc = await Html.LeerAsync(await _fabrica.CreateClient().GetAsync("/"));
        var boton = doc.QuerySelector("#contenido a.boton--reportar[href='/Reportes/Nuevo']");
        Assert.NotNull(boton);
        Assert.Contains("Reportar un incidente", boton!.TextContent);
    }

    [Fact] // HU-01
    public async Task Inicio_no_muestra_datos_de_demostracion()
    {
        var html = await (await _fabrica.CreateClient().GetAsync("/")).Content.ReadAsStringAsync();
        Assert.DoesNotContain("Total Casos Reportados", html, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("casos graves", html, StringComparison.OrdinalIgnoreCase);
        // Desde el plan 2 el enlace existe, y lleva al formulario real, no a datos de demostración.
        Assert.Contains("<a class=\"menu__enlace menu__enlace--destacado\" href=\"/Reportes/Nuevo\">Reportar incidente</a>", html);
    }

    [Fact] // HU-13
    public async Task Avisos_muestra_solo_vigentes_con_fuente()
    {
        var ahora = DateTimeOffset.UtcNow;
        await using (var db = _fabrica.CrearDbContext())
        {
            db.Avisos.Add(new Aviso { Titulo = "Aviso vencido de prueba", Nivel = NivelAviso.Urgente, Texto = "x", Publicado = ahora.AddDays(-10), VigenteHasta = ahora.AddDays(-1) });
            db.Avisos.Add(new Aviso { Titulo = "Aviso vigente de prueba", Nivel = NivelAviso.Urgente, Texto = "y", Publicado = ahora.AddDays(-1), VigenteHasta = ahora.AddDays(3), Fuente = "Boletín epidemiológico INS", CodigoDepartamento = "23" });
            await db.SaveChangesAsync();
        }

        var doc = await Html.LeerAsync(await _fabrica.CreateClient().GetAsync("/"));
        var avisos = doc.QuerySelectorAll(".aviso").Select(a => a.TextContent).ToArray();
        Assert.DoesNotContain(avisos, a => a.Contains("Aviso vencido de prueba"));
        var vigente = Assert.Single(avisos, a => a.Contains("Aviso vigente de prueba"));
        Assert.Contains("Fuente: Boletín epidemiológico INS", vigente);
        Assert.Contains("Córdoba", vigente);
    }

    [Theory] // RNF-14
    [MemberData(nameof(RutasPublicas.Datos), MemberType = typeof(RutasPublicas))]
    public async Task Paginas_no_cargan_recursos_de_cdn(string ruta)
    {
        var doc = await Html.LeerAsync(await _fabrica.CreateClient().GetAsync(ruta));
        var recursos = doc.QuerySelectorAll("script[src]").Select(s => s.GetAttribute("src") ?? "")
            .Concat(doc.QuerySelectorAll("link[href]").Select(l => l.GetAttribute("href") ?? ""))
            .ToList();
        Assert.NotEmpty(recursos);
        Assert.DoesNotContain(recursos, r => r.StartsWith("http", StringComparison.OrdinalIgnoreCase) || r.StartsWith("//"));
    }

    [Theory] // RNF-14
    [MemberData(nameof(RutasPublicas.Datos), MemberType = typeof(RutasPublicas))]
    public async Task Recursos_estaticos_referenciados_responden_200(string ruta)
    {
        var cliente = _fabrica.CreateClient();
        var doc = await Html.LeerAsync(await cliente.GetAsync(ruta));
        var recursos = doc.QuerySelectorAll("script[src]").Select(s => s.GetAttribute("src")!)
            .Concat(doc.QuerySelectorAll("link[rel='stylesheet']").Select(l => l.GetAttribute("href")!))
            .Concat(doc.QuerySelectorAll("img[src]").Select(i => i.GetAttribute("src")!))
            .Distinct()
            .ToList();
        Assert.Contains(recursos, r => r.StartsWith("/css/sitio.css"));
        foreach (var r in recursos)
            Assert.True((await cliente.GetAsync(r)).IsSuccessStatusCode, $"{ruta} referencia {r}, que no responde");
    }
}
