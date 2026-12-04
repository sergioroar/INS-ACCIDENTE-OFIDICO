using System.Globalization;
using INS.AccidenteOfidico.Aplicacion.Hospitales;

namespace INS.AccidenteOfidico.Pruebas.Unitarias;

public class HospitalDtoTests
{
    private static HospitalDto Hospital(string? telefono, double? lat, double? lon) =>
        new(1, "Hospital", "Montería", "Córdoba", "Calle 1", telefono, "24 horas", 2, ["Polivalente"], lat, lon);

    [Fact] // HU-09
    public void EnlaceComoLlegar_usa_punto_decimal_aunque_la_cultura_sea_es_CO()
    {
        var anterior = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo("es-CO");
        try
        {
            Assert.Equal("https://www.openstreetmap.org/directions?to=8.7479%2C-75.8814",
                Hospital(null, 8.7479, -75.8814).EnlaceComoLlegar);
        }
        finally { CultureInfo.CurrentCulture = anterior; }
    }

    [Fact] // HU-09
    public void EnlaceComoLlegar_es_null_sin_coordenadas()
    {
        Assert.Null(Hospital(null, null, -75.8).EnlaceComoLlegar);
        Assert.Null(Hospital(null, 8.7, null).EnlaceComoLlegar);
    }

    [Theory] // HU-09
    [InlineData("(604) 789 1234", "tel:6047891234")]
    [InlineData("+57 300-123-4567", "tel:+573001234567")]
    [InlineData("   ", null)]
    [InlineData(null, null)]
    public void EnlaceTelefono_deja_solo_digitos(string? telefono, string? esperado) =>
        Assert.Equal(esperado, Hospital(telefono, null, null).EnlaceTelefono);
}
