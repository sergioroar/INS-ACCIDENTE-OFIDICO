using INS.AccidenteOfidico.Aplicacion.Ayuda;
using INS.AccidenteOfidico.Dominio;
using Microsoft.EntityFrameworkCore;

namespace INS.AccidenteOfidico.Datos.Repositorios;

public class AyudaRepositorio(AplicativoDbContext db) : IAyudaRepositorio
{
    public async Task<IReadOnlyList<TerminoGlosario>> GlosarioAsync(CancellationToken ct) =>
        await db.Glosario.AsNoTracking().ToListAsync(ct);

    public async Task<IReadOnlyList<PreguntaFrecuente>> PreguntasAsync(CancellationToken ct) =>
        await db.PreguntasFrecuentes.AsNoTracking().ToListAsync(ct);

    public async Task<IReadOnlyList<Articulo>> ArticulosAsync(CancellationToken ct) =>
        await db.Articulos.AsNoTracking().ToListAsync(ct);

    public Task<Articulo?> ArticuloAsync(string slug, CancellationToken ct) =>
        db.Articulos.AsNoTracking().SingleOrDefaultAsync(a => a.Slug == slug, ct);

    public async Task<IReadOnlyList<Cuestionario>> CuestionariosAsync(CancellationToken ct) =>
        await db.Cuestionarios.AsNoTracking().Include(c => c.Preguntas).ToListAsync(ct);

    public Task<Cuestionario?> CuestionarioAsync(int id, CancellationToken ct) =>
        db.Cuestionarios.AsNoTracking().Include(c => c.Preguntas).SingleOrDefaultAsync(c => c.Id == id, ct);
}
