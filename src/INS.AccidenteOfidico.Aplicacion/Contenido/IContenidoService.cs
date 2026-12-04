namespace INS.AccidenteOfidico.Aplicacion.Contenido;

/// <summary>Páginas informativas cuyo contenido administra la Dirección de Producción.</summary>
public interface IContenidoService
{
    Task<PrimerosAuxiliosDto> PrimerosAuxiliosAsync(CancellationToken ct);

    Task<PrevencionDto> PrevencionAsync(CancellationToken ct);

    /// <summary>Pasos de la guía de reporte del centro de ayuda.</summary>
    Task<IReadOnlyList<PasoDto>> GuiaReporteAsync(CancellationToken ct);
}
