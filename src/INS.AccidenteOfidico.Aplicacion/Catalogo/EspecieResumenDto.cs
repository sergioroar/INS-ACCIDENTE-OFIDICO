using INS.AccidenteOfidico.Dominio;

namespace INS.AccidenteOfidico.Aplicacion.Catalogo;

/// <summary>Tarjeta de especie en un catálogo.</summary>
public record EspecieResumenDto(
    int Id,
    string NombresComunes,
    string NombreCientifico,
    NivelRiesgo Nivel,
    string DescripcionNivel,
    string Departamentos,
    string? Imagen,
    string? CreditoImagen,
    bool PendienteValidacion);

/// <summary>Definición de un nivel de riesgo, para las tarjetas que explican la escala.</summary>
public record DefinicionNivelDto(NivelRiesgo Nivel, string Descripcion);
