using INS.AccidenteOfidico.Aplicacion.Catalogo;
using INS.AccidenteOfidico.Dominio;

namespace INS.AccidenteOfidico.Pruebas.Unitarias;

/// <summary>Las seis serpientes de la semilla, con los datos que usa el catálogo.</summary>
public class RepositorioEspeciesFalso : IEspecieRepositorio
{
    private static Especie Serpiente(int id, string cientifico, NivelRiesgo nivel, params string[] comunes) => new()
    {
        Id = id,
        Slug = cientifico.ToLowerInvariant().Replace(' ', '-'),
        Grupo = GrupoAnimal.Serpiente,
        NombresComunes = [.. comunes],
        NombreCientifico = cientifico,
        Nivel = nivel,
        EtiquetaNivel = nivel.ToString(),
        DescripcionRiesgo = "",
        PendienteValidacion = true,
        Departamentos = [new EspecieDepartamento { CodigoDepartamento = "05", Departamento = new Departamento { Codigo = "05", Nombre = "Antioquia" } }],
    };

    private readonly List<Especie> _especies =
    [
        Serpiente(1, "Bothrops asper", NivelRiesgo.G1, "Talla equis", "Mapaná", "Peloegato"),
        Serpiente(2, "Bothrops atrox", NivelRiesgo.G1, "Taya X", "Mapaná rabiseca"),
        Serpiente(3, "Micrurus mipartitus", NivelRiesgo.G1, "Coral verdadera"),
        Serpiente(4, "Lachesis muta", NivelRiesgo.G3, "Verrugosa", "Surucucú"),
        Serpiente(5, "Crotalus durissus", NivelRiesgo.G1, "Cascabel"),
        Serpiente(6, "Porthidium nasutum", NivelRiesgo.G2, "Patoco", "Patoquilla"),
    ];

    public Task<IReadOnlyList<Especie>> ListarPorGrupoAsync(GrupoAnimal grupo, CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<Especie>>(_especies.Where(e => e.Grupo == grupo).ToList());

    public Task<Especie?> ObtenerAsync(GrupoAnimal grupo, int id, CancellationToken ct) =>
        Task.FromResult(_especies.SingleOrDefault(e => e.Grupo == grupo && e.Id == id));

    public Task<IReadOnlyList<DefinicionNivel>> ListarNivelesAsync(GrupoAnimal grupo, CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<DefinicionNivel>>(
        [
            new() { Grupo = GrupoAnimal.Serpiente, Nivel = NivelRiesgo.G1, Descripcion = "Muerden frecuentemente" },
            new() { Grupo = GrupoAnimal.Serpiente, Nivel = NivelRiesgo.G2, Descripcion = "Rara vez graves" },
            new() { Grupo = GrupoAnimal.Serpiente, Nivel = NivelRiesgo.G3, Descripcion = "Muerden rara vez" },
        ]);
}
