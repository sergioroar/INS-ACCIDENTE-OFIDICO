namespace INS.AccidenteOfidico.Aplicacion.Reportes;

/// <summary>Fecha civil en Colombia (UTC−5, sin horario de verano), sin importar la zona del servidor.</summary>
public static class FechaBogota
{
    private static readonly TimeZoneInfo Zona = Buscar();

    public static DateOnly Hoy(TimeProvider reloj) =>
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(reloj.GetUtcNow(), Zona).DateTime);

    private static TimeZoneInfo Buscar()
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById("America/Bogota");
        }
        catch (TimeZoneNotFoundException) when (TimeZoneInfo.TryConvertIanaIdToWindowsId("America/Bogota", out var windows))
        {
            return TimeZoneInfo.FindSystemTimeZoneById(windows);
        }
    }
}
