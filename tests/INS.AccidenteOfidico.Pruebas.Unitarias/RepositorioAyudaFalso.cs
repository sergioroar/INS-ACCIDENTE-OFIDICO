using INS.AccidenteOfidico.Aplicacion.Ayuda;
using INS.AccidenteOfidico.Dominio;

namespace INS.AccidenteOfidico.Pruebas.Unitarias;

public class RepositorioAyudaFalso : IAyudaRepositorio
{
    private static PreguntaCuestionario P(int id, int orden, char correcta) => new()
    {
        Id = id, IdCuestionario = 1, Orden = orden, Enunciado = $"Pregunta {orden}",
        Opciones = ["A", "B", "C", "D"], Correcta = correcta, Explicacion = $"Explicación {orden}",
    };

    private readonly Cuestionario _cuestionario = new()
    {
        Id = 1, Titulo = "Conocimientos básicos", Descripcion = "Prueba",
        Preguntas = [P(15, 5, 'B'), P(11, 1, 'B'), P(12, 2, 'C'), P(13, 3, 'C'), P(14, 4, 'C')],
    };

    private readonly List<TerminoGlosario> _glosario =
    [
        new() { Id = 1, Termino = "Hemotóxico", Categoria = "Veneno", Definicion = "Veneno que altera la coagulación." },
        new() { Id = 2, Termino = "Neurotóxico", Categoria = "Veneno", Definicion = "Veneno que afecta el sistema nervioso." },
        new() { Id = 3, Termino = "Edema", Categoria = "Síntomas", Definicion = "Hinchazón por acumulación de líquido." },
    ];

    private readonly List<PreguntaFrecuente> _preguntas =
    [
        new() { Id = 1, Categoria = CategoriaPregunta.Emergencia, Orden = 2, Pregunta = "¿Debo succionar el veneno?", Respuesta = "No." },
        new() { Id = 2, Categoria = CategoriaPregunta.Prevencion, Orden = 1, Pregunta = "¿Cómo evito una mordedura?", Respuesta = "Use botas." },
    ];

    public Task<IReadOnlyList<TerminoGlosario>> GlosarioAsync(CancellationToken ct) => Task.FromResult<IReadOnlyList<TerminoGlosario>>(_glosario);
    public Task<IReadOnlyList<PreguntaFrecuente>> PreguntasAsync(CancellationToken ct) => Task.FromResult<IReadOnlyList<PreguntaFrecuente>>(_preguntas);
    public Task<IReadOnlyList<Articulo>> ArticulosAsync(CancellationToken ct) => Task.FromResult<IReadOnlyList<Articulo>>([]);
    public Task<Articulo?> ArticuloAsync(string slug, CancellationToken ct) => Task.FromResult<Articulo?>(null);
    public Task<IReadOnlyList<Cuestionario>> CuestionariosAsync(CancellationToken ct) => Task.FromResult<IReadOnlyList<Cuestionario>>([_cuestionario]);
    public Task<Cuestionario?> CuestionarioAsync(int id, CancellationToken ct) => Task.FromResult(id == 1 ? _cuestionario : null);
}
