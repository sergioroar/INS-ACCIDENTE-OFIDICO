using INS.AccidenteOfidico.Dominio;

namespace INS.AccidenteOfidico.Aplicacion.Catalogo;

/// <summary>Ficha completa de una especie (pestañas General, Hábitat y Seguridad).</summary>
public record EspecieDetalleDto(
    int Id,
    GrupoAnimal Grupo,
    IReadOnlyList<string> NombresComunes,
    string NombreCientifico,
    NivelRiesgo Nivel,
    string EtiquetaNivel,
    string DescripcionRiesgo,
    string? TipoVeneno,
    string? DescripcionVeneno,
    string? TamanoPromedio,
    string? Actividad,
    string? DescripcionActividad,
    IReadOnlyList<string> Sintomas,
    string? Identificacion,
    IReadOnlyList<string> Departamentos,
    string? Habitat,
    string? Comportamiento,
    string? Alimentacion,
    string? AntivenenoRecomendado,
    IReadOnlyList<string> PasosSiLaEncuentra,
    string? Imagen,
    string? CreditoImagen,
    bool PendienteValidacion);
