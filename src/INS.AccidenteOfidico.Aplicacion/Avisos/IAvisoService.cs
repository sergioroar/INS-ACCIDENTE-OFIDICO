namespace INS.AccidenteOfidico.Aplicacion.Avisos;

public interface IAvisoService
{
    /// <summary>Avisos publicados y no vencidos en el instante dado, primero los más urgentes y recientes.</summary>
    Task<IReadOnlyList<AvisoDto>> VigentesAsync(DateTimeOffset ahora, CancellationToken ct);
}
