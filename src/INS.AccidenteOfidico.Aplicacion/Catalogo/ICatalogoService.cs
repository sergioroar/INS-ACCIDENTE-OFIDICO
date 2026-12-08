using INS.AccidenteOfidico.Dominio;

namespace INS.AccidenteOfidico.Aplicacion.Catalogo;

/// <summary>Consulta pública de los catálogos de serpientes, escorpiones y arañas.</summary>
public interface ICatalogoService
{
    /// <summary>Especies del grupo, filtradas por nivel y por texto (sin tildes ni mayúsculas) en nombres comunes y científico.</summary>
    Task<IReadOnlyList<EspecieResumenDto>> ListarAsync(GrupoAnimal grupo, NivelRiesgo? nivel, string? busqueda, CancellationToken ct);

    Task<EspecieDetalleDto?> ObtenerAsync(GrupoAnimal grupo, int id, CancellationToken ct);

    /// <summary>Escala de niveles de riesgo del grupo, en orden.</summary>
    Task<IReadOnlyList<DefinicionNivelDto>> ListarNivelesAsync(GrupoAnimal grupo, CancellationToken ct);
}
