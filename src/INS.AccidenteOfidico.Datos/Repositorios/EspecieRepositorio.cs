using INS.AccidenteOfidico.Aplicacion.Catalogo;
using INS.AccidenteOfidico.Dominio;
using Microsoft.EntityFrameworkCore;

namespace INS.AccidenteOfidico.Datos.Repositorios;

public class EspecieRepositorio(AplicativoDbContext db) : IEspecieRepositorio
{
    public async Task<IReadOnlyList<Especie>> ListarPorGrupoAsync(GrupoAnimal grupo, CancellationToken ct) =>
        await db.Especies.AsNoTracking()
            .Include(e => e.Departamentos).ThenInclude(d => d.Departamento)
            .Where(e => e.Grupo == grupo)
            .AsSplitQuery()
            .ToListAsync(ct);

    public Task<Especie?> ObtenerAsync(GrupoAnimal grupo, int id, CancellationToken ct) =>
        db.Especies.AsNoTracking()
            .Include(e => e.Departamentos).ThenInclude(d => d.Departamento)
            .SingleOrDefaultAsync(e => e.Grupo == grupo && e.Id == id, ct);

    public async Task<IReadOnlyList<DefinicionNivel>> ListarNivelesAsync(GrupoAnimal grupo, CancellationToken ct) =>
        await db.DefinicionesNivel.AsNoTracking().Where(n => n.Grupo == grupo).ToListAsync(ct);
}
