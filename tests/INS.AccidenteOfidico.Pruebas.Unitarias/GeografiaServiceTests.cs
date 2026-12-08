using INS.AccidenteOfidico.Aplicacion.Geografia;

namespace INS.AccidenteOfidico.Pruebas.Unitarias;

public class GeografiaServiceTests
{
    private sealed class RepositorioFalso : IGeografiaRepositorio
    {
        public Task<IReadOnlyList<OpcionDto>> DepartamentosAsync(CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<OpcionDto>>([new("68", "Santander"), new("05", "Antioquia"), new("27", "Chocó")]);

        public Task<IReadOnlyList<OpcionDto>> MunicipiosAsync(string codigoDepartamento, CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<OpcionDto>>(codigoDepartamento == "68"
                ? [new("68689", "San Vicente de Chucurí"), new("68001", "Bucaramanga"), new("68081", "Barrancabermeja")]
                : []);

        public Task<IReadOnlyList<HospitalOpcionDto>> HospitalesAsync(string codigoDepartamento, CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<HospitalOpcionDto>>([new(2, "Hospital San Juan", "San Vicente de Chucurí"), new(1, "Clínica Ávila", "Bucaramanga")]);
    }

    private readonly GeografiaService _servicio = new(new RepositorioFalso());

    [Fact] // HU-19
    public async Task Departamentos_y_municipios_salen_en_orden_alfabetico()
    {
        Assert.Equal(["Antioquia", "Chocó", "Santander"], (await _servicio.DepartamentosAsync(default)).Select(d => d.Nombre));
        Assert.Equal(["Barrancabermeja", "Bucaramanga", "San Vicente de Chucurí"], (await _servicio.MunicipiosAsync("68", default)).Select(m => m.Nombre));
    }

    [Fact] // HU-19
    public async Task Hospitales_salen_en_orden_alfabetico() =>
        Assert.Equal(["Clínica Ávila", "Hospital San Juan"], (await _servicio.HospitalesAsync("68", default)).Select(h => h.Nombre));
}
