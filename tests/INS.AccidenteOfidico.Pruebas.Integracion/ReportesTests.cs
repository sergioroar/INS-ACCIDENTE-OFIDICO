using System.Globalization;
using System.Net;
using System.Text.Json;
using AngleSharp.Html.Dom;
using Microsoft.EntityFrameworkCore;

namespace INS.AccidenteOfidico.Pruebas.Integracion;

[Collection(ColeccionAplicativo.Nombre)]
public class ReportesTests
{
    private readonly FabricaAplicativo _fabrica;

    public ReportesTests(FabricaAplicativo fabrica) => _fabrica = fabrica;

    private static string Hoy() => DateOnly.FromDateTime(DateTime.UtcNow.AddHours(-5)).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    /// <summary>Campos de un reporte de serpiente válido, con el token y el IdCliente del formulario.</summary>
    private static async Task<Dictionary<string, string>> CamposValidosAsync(HttpClient cliente)
    {
        var doc = await Html.LeerAsync(await cliente.GetAsync("/Reportes/Nuevo?tipo=Serpiente&departamento=68"));
        return new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = Valor(doc, "__RequestVerificationToken"),
            ["IdCliente"] = Valor(doc, "IdCliente"),
            ["TipoAnimal"] = "Serpiente",
            ["FechaIncidente"] = Hoy(),
            ["CodigoDepartamento"] = "68",
            ["CodigoMunicipio"] = "68689",
            ["Gravedad"] = "Moderado",
            ["AutorizaDatos"] = "true",
            ["Serpiente.ColorPatron"] = "Café con manchas en rombo",
            ["Serpiente.Tamano"] = "De30a100",
        };
    }

    private static string Valor(IHtmlDocument doc, string nombre) =>
        doc.QuerySelector($"input[name='{nombre}']")?.GetAttribute("value") ?? throw new InvalidOperationException($"Falta {nombre}");

    private static Task<HttpResponseMessage> EnviarAsync(HttpClient cliente, Dictionary<string, string> campos) =>
        cliente.PostAsync("/Reportes/Nuevo", new FormUrlEncodedContent(campos));

    [Fact] // HU-18
    public async Task Nuevo_sin_sesion_redirige_a_ingreso()
    {
        var respuesta = await Sesiones.Cliente(_fabrica).GetAsync("/Reportes/Nuevo");
        Assert.Equal(HttpStatusCode.Redirect, respuesta.StatusCode);
        Assert.Contains("/Cuenta/Ingreso", respuesta.Headers.Location?.ToString());
    }

    [Fact] // HU-18, HU-19
    public async Task Formulario_tiene_campos_obligatorios_y_autorizacion()
    {
        var (cliente, _) = await Sesiones.IniciarSesionAsync(_fabrica);
        var doc = await Html.LeerAsync(await cliente.GetAsync("/Reportes/Nuevo"));

        foreach (var nombre in new[] { "TipoAnimal", "FechaIncidente", "CodigoDepartamento", "CodigoMunicipio", "Gravedad", "AutorizaDatos" })
            Assert.True(doc.QuerySelector($"[name='{nombre}'][required]") is not null, $"{nombre} no es obligatorio");
        Assert.True(Guid.TryParse(Valor(doc, "IdCliente"), out _));
    }

    [Theory] // HU-19
    [InlineData("Serpiente", "Serpiente.ColorPatron,Serpiente.Tamano,Serpiente.EspecieDeclarada,Serpiente.GrupoDeclarado")]
    [InlineData("Escorpion", "Escorpion.ColorGeneral,Escorpion.ColorCola,Escorpion.ColorAguijon,Escorpion.Tamano,Escorpion.TenazasGrandes")]
    [InlineData("Arana", "Arana.Color,Arana.Tamano,Arana.Marcas,Arana.TipoTela,Arana.EspecieDeclarada")]
    [InlineData("Otro", "Otro.DescripcionAnimal,Otro.Color,Otro.Tamano")]
    public async Task Campos_por_tipo_de_animal(string tipo, string campos)
    {
        var (cliente, _) = await Sesiones.IniciarSesionAsync(_fabrica);
        var doc = await Html.LeerAsync(await cliente.GetAsync($"/Reportes/Nuevo?tipo={tipo}"));

        var activo = doc.QuerySelector($"fieldset[data-tipo='{tipo}']");
        Assert.NotNull(activo);
        Assert.False(activo.HasAttribute("disabled"));
        foreach (var nombre in campos.Split(','))
            Assert.True(activo.QuerySelector($"[name='{nombre}']") is not null, $"Falta {nombre}");
        // Los detalles de los otros animales van deshabilitados: no se envían.
        Assert.All(doc.QuerySelectorAll($"fieldset[data-tipo]:not([data-tipo='{tipo}'])"), f => Assert.True(f.HasAttribute("disabled")));
        Assert.NotNull(doc.QuerySelector($"input[name='TipoAnimal'][value='{tipo}'][checked]"));
    }

    [Fact] // HU-19, sin JavaScript
    public async Task Cargar_municipios_sin_javascript_filtra_por_departamento()
    {
        var (cliente, _) = await Sesiones.IniciarSesionAsync(_fabrica);
        var doc = await Html.LeerAsync(await cliente.GetAsync("/Reportes/Nuevo?departamento=68"));

        var municipios = doc.QuerySelectorAll("select[name='CodigoMunicipio'] option").Select(o => o.GetAttribute("value")).ToList();
        Assert.Contains("68689", municipios);
        Assert.DoesNotContain("05001", municipios);
        Assert.NotNull(doc.QuerySelector("select[name='CodigoDepartamento'] option[value='68'][selected]"));
        Assert.NotNull(doc.QuerySelector("select[name='IdHospital'] option[value='-1']"));
    }

    [Fact] // HU-18
    public async Task Envio_valido_muestra_numero_y_estado_Recibido()
    {
        var (cliente, _) = await Sesiones.IniciarSesionAsync(_fabrica);
        var respuesta = await EnviarAsync(cliente, await CamposValidosAsync(cliente));

        Assert.Equal(HttpStatusCode.Redirect, respuesta.StatusCode);
        var destino = respuesta.Headers.Location!.OriginalString;
        Assert.StartsWith("/Reportes/Recibido/", destino);

        var html = await (await cliente.GetAsync(destino)).Content.ReadAsStringAsync();
        Assert.Contains("Reporte número " + destino.Split('/').Last(), html);
        Assert.Contains("Recibido", html);
        Assert.Contains("No reemplaza la atención médica", html);
        Assert.Contains("href=\"tel:123\"", html);
    }

    [Fact] // HU-20: el punto decimal no depende de la cultura es-CO
    public async Task Coordenadas_con_punto_decimal_se_guardan_exactas()
    {
        var (cliente, _) = await Sesiones.IniciarSesionAsync(_fabrica);
        var campos = await CamposValidosAsync(cliente);
        campos["Latitud"] = "6.8812";
        campos["Longitud"] = "-73.4105";
        var respuesta = await EnviarAsync(cliente, campos);
        Assert.Equal(HttpStatusCode.Redirect, respuesta.StatusCode);

        await using var db = _fabrica.CrearDbContext();
        var reporte = await db.Reportes.SingleAsync(r => r.IdCliente == Guid.Parse(campos["IdCliente"]));
        Assert.Equal(6.8812, reporte.Latitud);
        Assert.Equal(-73.4105, reporte.Longitud);
    }

    [Fact] // HU-19, Foco de revisión 2
    public async Task Envio_con_municipio_ajeno_muestra_error_en_el_campo()
    {
        var (cliente, _) = await Sesiones.IniciarSesionAsync(_fabrica);
        var campos = await CamposValidosAsync(cliente);
        campos["CodigoMunicipio"] = "05001";
        var respuesta = await EnviarAsync(cliente, campos);

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var doc = await Html.LeerAsync(respuesta);
        Assert.Equal("Elige un municipio del departamento seleccionado.", doc.QuerySelector("[data-valmsg-for='CodigoMunicipio']")?.TextContent.Trim());
        Assert.Equal(campos["IdCliente"], Valor(doc, "IdCliente"));
    }

    [Fact] // HU-22
    public async Task Mis_reportes_lista_solo_los_propios_con_estado()
    {
        var (ana, _) = await Sesiones.IniciarSesionAsync(_fabrica);
        var (beto, _) = await Sesiones.IniciarSesionAsync(_fabrica);
        var deAna = (await EnviarAsync(ana, await CamposValidosAsync(ana))).Headers.Location!.OriginalString.Split('/').Last();
        var deBeto = (await EnviarAsync(beto, await CamposValidosAsync(beto))).Headers.Location!.OriginalString.Split('/').Last();

        var doc = await Html.LeerAsync(await ana.GetAsync("/Reportes"));
        var numeros = doc.QuerySelectorAll("[data-numero-reporte]").Select(e => e.GetAttribute("data-numero-reporte")).ToList();
        Assert.Equal([deAna], numeros);
        Assert.Contains("Recibido", doc.QuerySelector("[data-numero-reporte]")!.TextContent);

        Assert.Equal(HttpStatusCode.NotFound, (await ana.GetAsync("/Reportes/Recibido/" + deBeto)).StatusCode);
    }

    [Fact] // HU-19
    public async Task Api_municipios_devuelve_json_ordenado()
    {
        var respuesta = await _fabrica.CreateClient().GetAsync("/api/geografia/municipios/68");
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        using var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
        var nombres = json.RootElement.EnumerateArray().Select(e => e.GetProperty("nombre").GetString()!).ToList();
        Assert.Contains("San Vicente de Chucurí", nombres);
        var es = StringComparer.Create(new CultureInfo("es-CO"), CompareOptions.IgnoreCase);
        Assert.Equal(nombres.OrderBy(n => n, es), nombres);
        Assert.Equal("68689", json.RootElement.EnumerateArray().First(e => e.GetProperty("nombre").GetString() == "San Vicente de Chucurí").GetProperty("codigo").GetString());
    }

    [Fact] // HU-18, plan 2b tarea 2: indicador de pasos con enlaces a secciones que existen
    public async Task Formulario_tiene_indicador_de_pasos()
    {
        var (cliente, _) = await Sesiones.IniciarSesionAsync(_fabrica);
        var doc = await Html.LeerAsync(await cliente.GetAsync("/Reportes/Nuevo"));
        var pasos = doc.QuerySelectorAll("nav.pasos-reporte a").ToArray();
        Assert.Equal(["Animal", "Lugar", "Gravedad", "Persona"], pasos.Select(a => a.TextContent.Trim()).ToArray());
        foreach (var a in pasos)
            Assert.NotNull(doc.GetElementById(a.GetAttribute("href")!.TrimStart('#')));
    }

    [Fact] // HU-18, plan 2b tarea 2: sin JavaScript la sección de la persona llega abierta
    public async Task Seccion_persona_es_plegable_y_llega_abierta()
    {
        var (cliente, _) = await Sesiones.IniciarSesionAsync(_fabrica);
        var doc = await Html.LeerAsync(await cliente.GetAsync("/Reportes/Nuevo"));
        var plegable = doc.QuerySelector("details#paso-persona");
        Assert.NotNull(plegable);
        Assert.True(plegable!.HasAttribute("open"));
        Assert.NotNull(plegable.QuerySelector("summary"));
        Assert.NotNull(plegable.QuerySelector("#EdadPaciente"));
    }

    [Fact] // HU-22, plan 2b tarea 2
    public async Task Mis_reportes_vacio_muestra_mensaje_y_boton()
    {
        var (cliente, _) = await Sesiones.IniciarSesionAsync(_fabrica);
        var doc = await Html.LeerAsync(await cliente.GetAsync("/Reportes"));
        var vacio = doc.QuerySelector(".reportes__vacio");
        Assert.NotNull(vacio);
        Assert.Contains("Todavía no has enviado reportes", vacio!.TextContent);
        Assert.NotNull(vacio.QuerySelector("a.boton[href='/Reportes/Nuevo']"));
    }
}
