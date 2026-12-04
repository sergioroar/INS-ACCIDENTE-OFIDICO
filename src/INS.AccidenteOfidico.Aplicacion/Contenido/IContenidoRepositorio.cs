using INS.AccidenteOfidico.Dominio;

namespace INS.AccidenteOfidico.Aplicacion.Contenido;

public interface IContenidoRepositorio
{
    Task<ContenidoPagina?> ObtenerPaginaAsync(string clave, CancellationToken ct);
}
