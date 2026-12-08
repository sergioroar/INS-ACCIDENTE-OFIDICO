using INS.AccidenteOfidico.Aplicacion.Contenido;
using INS.AccidenteOfidico.Dominio;
using Microsoft.EntityFrameworkCore;

namespace INS.AccidenteOfidico.Datos.Repositorios;

public class ContenidoRepositorio(AplicativoDbContext db) : IContenidoRepositorio
{
    public Task<ContenidoPagina?> ObtenerPaginaAsync(string clave, CancellationToken ct) =>
        db.ContenidosPagina.AsNoTracking().SingleOrDefaultAsync(c => c.Clave == clave, ct);
}
