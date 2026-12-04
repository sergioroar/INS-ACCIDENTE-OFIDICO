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
}
