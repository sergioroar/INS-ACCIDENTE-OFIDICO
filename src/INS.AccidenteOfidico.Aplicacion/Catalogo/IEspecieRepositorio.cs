using INS.AccidenteOfidico.Dominio;

namespace INS.AccidenteOfidico.Aplicacion.Catalogo;

/// <summary>Acceso de solo lectura a las especies. Lo implementa la capa de datos.</summary>
public interface IEspecieRepositorio
{
    /// <summary>Especies del grupo con sus departamentos (y el nombre de cada uno).</summary>
    Task<IReadOnlyList<Especie>> ListarPorGrupoAsync(GrupoAnimal grupo, CancellationToken ct);

    Task<Especie?> ObtenerAsync(GrupoAnimal grupo, int id, CancellationToken ct);

    Task<IReadOnlyList<DefinicionNivel>> ListarNivelesAsync(GrupoAnimal grupo, CancellationToken ct);
}
