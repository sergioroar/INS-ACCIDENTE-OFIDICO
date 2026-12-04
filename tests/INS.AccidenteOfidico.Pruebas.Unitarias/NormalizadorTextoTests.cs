using INS.AccidenteOfidico.Aplicacion.Texto;

namespace INS.AccidenteOfidico.Pruebas.Unitarias;

public class NormalizadorTextoTests
{
    [Theory] // HU-03, Foco de revisión 1
    [InlineData("Araña", "arana")]
    [InlineData("  BOTHROPS  ", "bothrops")]
    [InlineData("Mapaná", "mapana")]
    [InlineData("Pingüino", "pinguino")]
    [InlineData(null, "")]
    public void ParaBusqueda_normaliza(string? entrada, string esperado)
        => Assert.Equal(esperado, NormalizadorTexto.ParaBusqueda(entrada));
}
