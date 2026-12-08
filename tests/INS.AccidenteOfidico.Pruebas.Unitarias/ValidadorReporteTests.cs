using INS.AccidenteOfidico.Aplicacion.Reportes;
using INS.AccidenteOfidico.Dominio;

namespace INS.AccidenteOfidico.Pruebas.Unitarias;

public class ValidadorReporteTests
{
    private static readonly DateOnly Hoy = new(2026, 12, 8);

    public static NuevoReporteDto Valido() => new()
    {
        IdCliente = Guid.NewGuid(),
        TipoAnimal = TipoAnimal.Serpiente,
        FechaIncidente = Hoy,
        CodigoDepartamento = "68",
        CodigoMunicipio = "68689",
        Gravedad = Gravedad.Moderado,
        AutorizaDatos = true,
        Serpiente = new SerpienteDto("Café con rombos", TamanoSerpiente.De30a100, null, null),
    };

    private static IReadOnlyDictionary<string, string> Validar(NuevoReporteDto dto, Func<int, bool>? hospitalExiste = null) =>
        ValidadorReporte.Validar(dto, Hoy, (d, m) => m.StartsWith(d, StringComparison.Ordinal), hospitalExiste ?? (_ => false));

    [Fact] // HU-19
    public void Reporte_valido_no_tiene_errores() => Assert.Empty(Validar(Valido()));

    [Fact] // HU-19
    public void Campos_obligatorios_faltantes_se_reportan()
    {
        var e = Validar(new NuevoReporteDto { IdCliente = Guid.NewGuid() });
        Assert.Equal("Elige el tipo de animal.", e["TipoAnimal"]);
        Assert.Equal("Escribe la fecha del incidente.", e["FechaIncidente"]);
        Assert.Equal("Elige el departamento.", e["CodigoDepartamento"]);
        Assert.Equal("Elige el municipio.", e["CodigoMunicipio"]);
        Assert.Equal("Elige la gravedad.", e["Gravedad"]);
        Assert.Equal("Debes autorizar el uso de los datos del reporte.", e["AutorizaDatos"]);
    }

    [Fact] // HU-21
    public void IdCliente_vacio_se_rechaza() =>
        Assert.True(Validar(Valido() with { IdCliente = Guid.Empty }).ContainsKey("IdCliente"));

    [Fact] // HU-19
    public void Fecha_futura_se_rechaza() =>
        Assert.Equal("La fecha no puede ser posterior a hoy.", Validar(Valido() with { FechaIncidente = Hoy.AddDays(1) })["FechaIncidente"]);

    [Fact] // HU-19
    public void Fecha_de_hace_mas_de_un_ano_se_rechaza()
    {
        Assert.Equal("Solo se reciben incidentes del último año.",
            Validar(Valido() with { FechaIncidente = Hoy.AddYears(-1).AddDays(-1) })["FechaIncidente"]);
        Assert.Empty(Validar(Valido() with { FechaIncidente = Hoy.AddYears(-1) }));
    }

    [Fact] // HU-19, Foco de revisión 2
    public void Municipio_de_otro_departamento_se_rechaza() =>
        Assert.Equal("Elige un municipio del departamento seleccionado.",
            Validar(Valido() with { CodigoDepartamento = "68", CodigoMunicipio = "05001" })["CodigoMunicipio"]);

    [Theory] // HU-19
    [InlineData(-1)]
    [InlineData(111)]
    public void Edad_fuera_de_rango_se_rechaza(int edad) =>
        Assert.Equal("La edad debe estar entre 0 y 110 años.", Validar(Valido() with { EdadPaciente = edad })["EdadPaciente"]);

    [Fact] // HU-20
    public void Coordenada_incompleta_se_rechaza() =>
        Assert.Equal("La ubicación está incompleta.", Validar(Valido() with { Latitud = 7.0 })["Latitud"]);

    [Theory] // HU-20
    [InlineData(40.4, -3.7)]
    [InlineData(7.0, -60.0)]
    [InlineData(-5.0, -70.0)]
    public void Coordenada_fuera_de_Colombia_se_rechaza(double lat, double lon) =>
        Assert.Equal("La ubicación está fuera de Colombia.", Validar(Valido() with { Latitud = lat, Longitud = lon })["Latitud"]);

    [Theory] // HU-20: San Vicente de Chucurí y San Andrés
    [InlineData(6.88, -73.41)]
    [InlineData(12.58, -81.70)]
    public void Coordenada_en_Colombia_se_acepta(double lat, double lon) =>
        Assert.Empty(Validar(Valido() with { Latitud = lat, Longitud = lon }));

    [Fact] // HU-19
    public void Hospital_otro_exige_nombre()
    {
        Assert.Equal("Escribe el nombre del hospital.", Validar(Valido() with { IdHospital = -1 })["HospitalOtro"]);
        Assert.Empty(Validar(Valido() with { IdHospital = -1, HospitalOtro = "Puesto de salud La Fuente" }));
    }

    [Fact] // HU-19
    public void Hospital_inexistente_se_rechaza()
    {
        Assert.Equal("Elige un hospital de la lista.", Validar(Valido() with { IdHospital = 99 })["IdHospital"]);
        Assert.Empty(Validar(Valido() with { IdHospital = 3 }, id => id == 3));
    }

    [Fact] // HU-19
    public void Detalle_que_no_corresponde_al_tipo_se_rechaza() =>
        Assert.Equal("Los datos del animal no corresponden al tipo elegido.",
            Validar(Valido() with { Escorpion = new EscorpionDto(null, null, null, TamanoEscorpion.De5a10, null) })["TipoAnimal"]);

    [Fact] // HU-19
    public void Otro_animal_exige_descripcion()
    {
        var otro = Valido() with { TipoAnimal = TipoAnimal.Otro, Serpiente = null };
        Assert.Equal("Describe el animal.", Validar(otro)["Otro.DescripcionAnimal"]);
        Assert.Empty(Validar(otro with { Otro = new OtroDto("Ciempiés grande", "Rojo", null) }));
    }

    [Fact] // HU-19
    public void Textos_largos_se_rechazan()
    {
        var e = Validar(Valido() with { Descripcion = new string('a', 1001), IdHospital = -1, HospitalOtro = new string('b', 201) });
        Assert.Equal("Máximo 1000 caracteres.", e["Descripcion"]);
        Assert.Equal("Máximo 200 caracteres.", e["HospitalOtro"]);
    }
}
