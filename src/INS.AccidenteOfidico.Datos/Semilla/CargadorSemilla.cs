using System.Text;
using System.Text.Json;
using INS.AccidenteOfidico.Dominio;
using Microsoft.EntityFrameworkCore;

namespace INS.AccidenteOfidico.Datos.Semilla;

/// <summary>
/// Carga el contenido inicial desde los archivos de la carpeta Semilla.
/// Es idempotente: cada tabla se llena solo si está vacía.
/// </summary>
public static class CargadorSemilla
{
    private static readonly JsonSerializerOptions Json = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    public static async Task CargarAsync(AplicativoDbContext db, string rutaSemilla, CancellationToken ct)
    {
        if (!await db.Departamentos.AnyAsync(ct))
        {
            CargarDivipola(db, Path.Combine(rutaSemilla, "divipola.csv"));
            await db.SaveChangesAsync(ct);
        }

        if (!await db.DefinicionesNivel.AnyAsync(ct))
        {
            var niveles = Leer<Dictionary<string, List<List<string>>>>(rutaSemilla, "niveles-riesgo.json");
            foreach (var (grupo, lista) in niveles)
            {
                var g = grupo switch { "serpiente" => GrupoAnimal.Serpiente, "escorpion" => GrupoAnimal.Escorpion, _ => GrupoAnimal.Arana };
                foreach (var par in lista)
                    db.DefinicionesNivel.Add(new DefinicionNivel { Grupo = g, Nivel = Enum.Parse<NivelRiesgo>(par[0]), Descripcion = par[1] });
            }
            await db.SaveChangesAsync(ct);
        }

        if (!await db.Especies.AnyAsync(ct))
        {
            foreach (var s in Leer<List<EspecieJson>>(rutaSemilla, "serpientes.json"))
            {
                db.Especies.Add(new Especie
                {
                    Slug = s.Slug,
                    Grupo = Enum.Parse<GrupoAnimal>(s.Grupo),
                    NombresComunes = s.NombresComunes,
                    NombreCientifico = s.NombreCientifico,
                    Nivel = Enum.Parse<NivelRiesgo>(s.NivelRiesgo),
                    EtiquetaNivel = s.EtiquetaNivel,
                    DescripcionRiesgo = s.DescripcionRiesgo,
                    TipoVeneno = s.TipoVeneno,
                    DescripcionVeneno = s.DescripcionVeneno,
                    TamanoPromedio = s.TamanoPromedio,
                    Actividad = s.Actividad,
                    DescripcionActividad = s.DescripcionActividad,
                    Sintomas = s.Sintomas,
                    Identificacion = s.Identificacion,
                    Habitat = s.Habitat,
                    Comportamiento = s.Comportamiento,
                    Alimentacion = s.Alimentacion,
                    AntivenenoRecomendado = s.AntivenenoRecomendado,
                    PasosSiLaEncuentra = s.PasosSiLaEncuentra,
                    Imagen = s.Imagen,
                    CreditoImagen = s.CreditoImagen,
                    PendienteValidacion = s.PendienteValidacion,
                    Departamentos = s.Departamentos.Select(c => new EspecieDepartamento { CodigoDepartamento = c }).ToList(),
                });
            }
            await db.SaveChangesAsync(ct);
        }
        else
        {
            // Bases cargadas antes de las ilustraciones (plan 2b): completa imagen y crédito sin tocar lo que ya tenga.
            var porSlug = Leer<List<EspecieJson>>(rutaSemilla, "serpientes.json").ToDictionary(s => s.Slug);
            foreach (var e in await db.Especies.Where(e => e.Imagen == null).ToListAsync(ct))
            {
                if (!porSlug.TryGetValue(e.Slug, out var s) || s.Imagen is null) continue;
                e.Imagen = s.Imagen;
                e.CreditoImagen = s.CreditoImagen;
            }
            await db.SaveChangesAsync(ct);
        }

        if (!await db.Hospitales.AnyAsync(ct))
        {
            foreach (var h in Leer<List<HospitalJson>>(rutaSemilla, "hospitales.json"))
            {
                db.Hospitales.Add(new Hospital
                {
                    Nombre = h.Nombre,
                    CodigoMunicipio = h.CodigoMunicipio,
                    Direccion = h.Direccion,
                    Horario = h.Horario,
                    NivelAtencion = h.NivelAtencion,
                    Telefono = h.Telefono,
                    CodigoREPS = h.CodigoREPS,
                    Latitud = h.Latitud,
                    Longitud = h.Longitud,
                    PendienteValidacion = h.PendienteValidacion,
                    Antivenenos = h.Antivenenos.Select(a => new HospitalAntiveneno { Tipo = Enum.Parse<TipoAntiveneno>(a) }).ToList(),
                });
            }
            await db.SaveChangesAsync(ct);
        }

        if (!await db.Glosario.AnyAsync(ct))
        {
            db.Glosario.AddRange(Leer<List<TerminoGlosario>>(rutaSemilla, "glosario.json"));
            await db.SaveChangesAsync(ct);
        }

        if (!await db.PreguntasFrecuentes.AnyAsync(ct))
        {
            var orden = 0;
            foreach (var f in Leer<List<PreguntaJson>>(rutaSemilla, "preguntas-frecuentes.json"))
            {
                db.PreguntasFrecuentes.Add(new PreguntaFrecuente
                {
                    Categoria = Enum.Parse<CategoriaPregunta>(f.Categoria),
                    Orden = ++orden,
                    Pregunta = f.Pregunta,
                    Respuesta = f.Respuesta,
                    PendienteValidacion = f.PendienteValidacion,
                });
            }
            await db.SaveChangesAsync(ct);
        }

        if (!await db.Articulos.AnyAsync(ct))
        {
            db.Articulos.AddRange(Leer<List<Articulo>>(rutaSemilla, "articulos.json"));
            await db.SaveChangesAsync(ct);
        }

        if (!await db.Cuestionarios.AnyAsync(ct))
        {
            foreach (var c in Leer<List<CuestionarioJson>>(rutaSemilla, "cuestionarios.json"))
            {
                db.Cuestionarios.Add(new Cuestionario
                {
                    Titulo = c.Titulo,
                    Descripcion = c.Descripcion,
                    PendienteValidacion = c.PendienteValidacion,
                    Preguntas = c.Preguntas.Select((p, i) => new PreguntaCuestionario
                    {
                        Orden = i + 1,
                        Enunciado = p.Pregunta,
                        Opciones = p.Opciones,
                        Correcta = p.Correcta[0],
                        Explicacion = p.Explicacion,
                    }).ToList(),
                });
            }
            await db.SaveChangesAsync(ct);
        }

        if (!await db.ContenidosPagina.AnyAsync(ct))
        {
            using var paginas = JsonDocument.Parse(File.ReadAllText(Path.Combine(rutaSemilla, "contenido-paginas.json"), Encoding.UTF8));
            foreach (var pagina in paginas.RootElement.EnumerateObject())
                db.ContenidosPagina.Add(new ContenidoPagina { Clave = pagina.Name, Json = pagina.Value.GetRawText(), PendienteValidacion = true });
            await db.SaveChangesAsync(ct);
        }

        if (!await db.Avisos.AnyAsync(ct))
        {
            foreach (var a in Leer<List<AvisoJson>>(rutaSemilla, "avisos.json"))
            {
                db.Avisos.Add(new Aviso
                {
                    Titulo = a.Titulo,
                    Nivel = Enum.Parse<NivelAviso>(a.Nivel),
                    Texto = a.Texto,
                    CodigoDepartamento = a.Departamento,
                    Publicado = a.Publicado,
                    VigenteHasta = a.VigenteHasta,
                    Fuente = a.Fuente,
                    PendienteValidacion = a.PendienteValidacion,
                });
            }
            await db.SaveChangesAsync(ct);
        }
    }

    private static T Leer<T>(string ruta, string archivo) =>
        JsonSerializer.Deserialize<T>(File.ReadAllText(Path.Combine(ruta, archivo), Encoding.UTF8), Json)
        ?? throw new InvalidOperationException($"El archivo de semilla {archivo} está vacío.");

    private static void CargarDivipola(AplicativoDbContext db, string archivo)
    {
        var departamentos = new Dictionary<string, Departamento>();
        foreach (var campos in LectorCsv.Leer(archivo).Skip(1))
        {
            var (codDep, nomDep, codMun, nomMun) = (campos[0], campos[1], campos[2], campos[3]);
            if (!departamentos.TryGetValue(codDep, out var dep))
            {
                dep = new Departamento { Codigo = codDep, Nombre = nomDep };
                departamentos[codDep] = dep;
                db.Departamentos.Add(dep);
            }
            dep.Municipios.Add(new Municipio { Codigo = codMun, Nombre = nomMun, CodigoDepartamento = codDep });
        }
    }

    private sealed record EspecieJson(
        string Slug, string Grupo, List<string> NombresComunes, string NombreCientifico, string NivelRiesgo,
        string EtiquetaNivel, string DescripcionRiesgo, string? TipoVeneno, string? DescripcionVeneno,
        string? TamanoPromedio, string? Actividad, string? DescripcionActividad, List<string> Sintomas,
        string? Identificacion, List<string> Departamentos, string? Habitat, string? Comportamiento,
        string? Alimentacion, string? AntivenenoRecomendado, List<string> PasosSiLaEncuentra, string? Imagen,
        string? CreditoImagen, bool PendienteValidacion);

    private sealed record HospitalJson(
        string Nombre, string CodigoMunicipio, string Direccion, string Horario, int NivelAtencion,
        List<string> Antivenenos, string? Telefono, string? CodigoREPS, double? Latitud, double? Longitud,
        bool PendienteValidacion);

    private sealed record PreguntaJson(string Categoria, string Pregunta, string Respuesta, bool PendienteValidacion);

    private sealed record CuestionarioJson(string Titulo, string Descripcion, bool PendienteValidacion, List<PreguntaCuestionarioJson> Preguntas);

    private sealed record PreguntaCuestionarioJson(string Pregunta, List<string> Opciones, string Correcta, string Explicacion);

    private sealed record AvisoJson(string Titulo, string Nivel, string Texto, string? Departamento, string? Fuente, DateTimeOffset Publicado, DateTimeOffset? VigenteHasta, bool PendienteValidacion);
}
