using INS.AccidenteOfidico.Aplicacion.Catalogo;
using INS.AccidenteOfidico.Dominio;

namespace INS.AccidenteOfidico.Web.Models;

/// <summary>Datos de la vista compartida de catálogo (serpientes, escorpiones, arañas).</summary>
public record CatalogoViewModel(
    GrupoAnimal Grupo,
    string Titulo,
    string Introduccion,
    string Controlador,
    string MensajeVacio,
    IReadOnlyList<DefinicionNivelDto> Niveles,
    IReadOnlyList<EspecieResumenDto> Especies,
    NivelRiesgo? NivelSeleccionado,
    string? Busqueda)
{
    public bool HayContenidoPendiente => Especies.Any(e => e.PendienteValidacion);

    /// <summary>Con el catálogo vacío y sin filtro aplicado no hay nada que filtrar; una búsqueda sin resultados conserva el filtro.</summary>
    public bool MostrarFiltros => Especies.Count > 0 || NivelSeleccionado is not null || !string.IsNullOrWhiteSpace(Busqueda);
}
