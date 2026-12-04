namespace INS.AccidenteOfidico.Aplicacion.Avisos;

public class AvisoService(IAvisoRepositorio repositorio) : IAvisoService
{
    public async Task<IReadOnlyList<AvisoDto>> VigentesAsync(DateTimeOffset ahora, CancellationToken ct) =>
        (await repositorio.ListarAsync(ct))
            .Where(x => x.Aviso.Publicado <= ahora && (x.Aviso.VigenteHasta is null || x.Aviso.VigenteHasta > ahora))
            .OrderBy(x => x.Aviso.Nivel)
            .ThenByDescending(x => x.Aviso.Publicado)
            .Select(x => new AvisoDto(x.Aviso.Titulo, x.Aviso.Nivel, x.Aviso.Texto, x.Aviso.Publicado, x.Departamento, x.Aviso.Fuente))
            .ToList();
}
