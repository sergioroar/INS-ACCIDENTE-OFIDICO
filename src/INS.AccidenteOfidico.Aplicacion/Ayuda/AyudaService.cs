using System.Globalization;
using INS.AccidenteOfidico.Aplicacion.Texto;

namespace INS.AccidenteOfidico.Aplicacion.Ayuda;

public class AyudaService(IAyudaRepositorio repositorio) : IAyudaService
{
    private static readonly StringComparer OrdenAlfabetico = StringComparer.Create(new CultureInfo("es-CO"), ignoreCase: true);

    public async Task<IReadOnlyList<TerminoDto>> GlosarioAsync(string? busqueda, string? categoria, CancellationToken ct)
    {
        var texto = NormalizadorTexto.ParaBusqueda(busqueda);
        var cat = NormalizadorTexto.ParaBusqueda(categoria);
        return (await repositorio.GlosarioAsync(ct))
            .Where(t => cat.Length == 0 || NormalizadorTexto.ParaBusqueda(t.Categoria) == cat)
            .Where(t => texto.Length == 0 || Contiene(t.Termino, texto) || Contiene(t.Definicion, texto) || Contiene(t.Categoria, texto))
            .OrderBy(t => t.Termino, OrdenAlfabetico)
            .Select(t => new TerminoDto(t.Termino, t.Categoria, t.Definicion, t.PendienteValidacion))
            .ToList();
    }

    public async Task<IReadOnlyList<PreguntaFrecuenteDto>> PreguntasAsync(string? busqueda, CancellationToken ct)
    {
        var texto = NormalizadorTexto.ParaBusqueda(busqueda);
        return (await repositorio.PreguntasAsync(ct))
            .Where(p => texto.Length == 0 || Contiene(p.Pregunta, texto) || Contiene(p.Respuesta, texto))
            .OrderBy(p => p.Orden)
            .Select(p => new PreguntaFrecuenteDto(p.Categoria, p.Pregunta, p.Respuesta, p.PendienteValidacion))
            .ToList();
    }

    public async Task<IReadOnlyList<ArticuloResumenDto>> ArticulosAsync(CancellationToken ct) =>
        (await repositorio.ArticulosAsync(ct))
            .OrderByDescending(a => a.Destacado).ThenBy(a => a.Id)
            .Select(a => new ArticuloResumenDto(a.Slug, a.Titulo, a.Resumen, a.Categoria, a.MinutosLectura, a.Destacado))
            .ToList();

    public async Task<ArticuloDto?> ArticuloAsync(string slug, CancellationToken ct)
    {
        var a = await repositorio.ArticuloAsync(slug, ct);
        return a is null ? null : new ArticuloDto(a.Slug, a.Titulo, a.Resumen, a.Categoria, a.MinutosLectura, a.Introduccion,
            a.Secciones.Select(s => new SeccionArticuloDto(s.Titulo, s.Puntos)).ToList(), a.PendienteValidacion);
    }

    public async Task<IReadOnlyList<CuestionarioResumenDto>> CuestionariosAsync(CancellationToken ct) =>
        (await repositorio.CuestionariosAsync(ct))
            .OrderBy(c => c.Id)
            .Select(c => new CuestionarioResumenDto(c.Id, c.Titulo, c.Descripcion, c.Preguntas.Count))
            .ToList();

    public async Task<CuestionarioDto?> CuestionarioAsync(int id, CancellationToken ct)
    {
        var c = await repositorio.CuestionarioAsync(id, ct);
        return c is null ? null : new CuestionarioDto(c.Id, c.Titulo, c.Descripcion,
            c.Preguntas.OrderBy(p => p.Orden).Select(p => new PreguntaCuestionarioDto(p.Id, p.Orden, p.Enunciado, p.Opciones)).ToList(),
            c.PendienteValidacion);
    }

    public async Task<ResultadoCuestionarioDto?> CalificarAsync(int idCuestionario, IReadOnlyDictionary<int, char> respuestas, CancellationToken ct)
    {
        var c = await repositorio.CuestionarioAsync(idCuestionario, ct);
        if (c is null) return null;
        var detalle = c.Preguntas.OrderBy(p => p.Orden).Select(p =>
        {
            char? respuesta = respuestas.TryGetValue(p.Id, out var r) ? char.ToUpperInvariant(r) : null;
            var correcta = char.ToUpperInvariant(p.Correcta);
            return new DetalleRespuestaDto(p.Id, p.Enunciado, respuesta, correcta, respuesta == correcta, p.Explicacion);
        }).ToList();
        return new ResultadoCuestionarioDto(c.Id, c.Titulo, detalle.Count(d => d.Correcta), detalle.Count, detalle);
    }

    private static bool Contiene(string fuente, string textoNormalizado) =>
        NormalizadorTexto.ParaBusqueda(fuente).Contains(textoNormalizado, StringComparison.Ordinal);
}
