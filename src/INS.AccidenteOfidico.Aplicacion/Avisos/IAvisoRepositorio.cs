using INS.AccidenteOfidico.Dominio;

namespace INS.AccidenteOfidico.Aplicacion.Avisos;

public interface IAvisoRepositorio
{
    /// <summary>Todos los avisos con el nombre de su departamento (null si es nacional).</summary>
    Task<IReadOnlyList<(Aviso Aviso, string? Departamento)>> ListarAsync(CancellationToken ct);
}
