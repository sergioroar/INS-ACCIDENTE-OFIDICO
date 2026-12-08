namespace INS.AccidenteOfidico.Aplicacion.Ayuda;

/// <summary>Centro de ayuda (glosario y preguntas frecuentes) y centro educativo (artículos y cuestionarios).</summary>
public interface IAyudaService
{
    Task<IReadOnlyList<TerminoDto>> GlosarioAsync(string? busqueda, string? categoria, CancellationToken ct);
    Task<IReadOnlyList<PreguntaFrecuenteDto>> PreguntasAsync(string? busqueda, CancellationToken ct);
    Task<IReadOnlyList<ArticuloResumenDto>> ArticulosAsync(CancellationToken ct);
    Task<ArticuloDto?> ArticuloAsync(string slug, CancellationToken ct);
    Task<IReadOnlyList<CuestionarioResumenDto>> CuestionariosAsync(CancellationToken ct);
    Task<CuestionarioDto?> CuestionarioAsync(int id, CancellationToken ct);
    /// <summary>Califica en el servidor. Las claves son los Id de pregunta; una pregunta sin respuesta cuenta como incorrecta. null si el cuestionario no existe.</summary>
    Task<ResultadoCuestionarioDto?> CalificarAsync(int idCuestionario, IReadOnlyDictionary<int, char> respuestas, CancellationToken ct);
}
