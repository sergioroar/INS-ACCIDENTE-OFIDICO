using INS.AccidenteOfidico.Dominio;

namespace INS.AccidenteOfidico.Aplicacion.Ayuda;

public interface IAyudaRepositorio
{
    Task<IReadOnlyList<TerminoGlosario>> GlosarioAsync(CancellationToken ct);
    Task<IReadOnlyList<PreguntaFrecuente>> PreguntasAsync(CancellationToken ct);
    Task<IReadOnlyList<Articulo>> ArticulosAsync(CancellationToken ct);
    Task<Articulo?> ArticuloAsync(string slug, CancellationToken ct);
    /// <summary>Cuestionarios con sus preguntas.</summary>
    Task<IReadOnlyList<Cuestionario>> CuestionariosAsync(CancellationToken ct);
    Task<Cuestionario?> CuestionarioAsync(int id, CancellationToken ct);
}
