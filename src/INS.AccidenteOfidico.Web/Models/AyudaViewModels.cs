using INS.AccidenteOfidico.Aplicacion.Ayuda;
using INS.AccidenteOfidico.Aplicacion.Contenido;

namespace INS.AccidenteOfidico.Web.Models;

public record Pestana(string Clave, string Texto);

public record CentroAyudaViewModel(
    string Pestana,
    string? Busqueda,
    IReadOnlyList<TerminoDto> Glosario,
    IReadOnlyList<PreguntaFrecuenteDto> Preguntas,
    IReadOnlyList<PasoDto> Guia)
{
    public static readonly Pestana[] Pestanas = [new("glosario", "Glosario"), new("preguntas", "Preguntas frecuentes"), new("guia", "Guía de reporte")];
}

public record CentroEducativoViewModel(
    string Pestana,
    IReadOnlyList<ArticuloResumenDto> Articulos,
    IReadOnlyList<CuestionarioResumenDto> Cuestionarios)
{
    public static readonly Pestana[] Pestanas = [new("articulos", "Artículos"), new("cuestionarios", "Cuestionarios")];
}
