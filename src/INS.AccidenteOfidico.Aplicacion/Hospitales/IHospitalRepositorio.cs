using INS.AccidenteOfidico.Dominio;

namespace INS.AccidenteOfidico.Aplicacion.Hospitales;

public interface IHospitalRepositorio
{
    /// <summary>Hospitales con municipio, departamento y antivenenos; todos si el código es null.</summary>
    Task<IReadOnlyList<Hospital>> ListarAsync(string? codigoDepartamento, CancellationToken ct);

    Task<IReadOnlyList<Departamento>> ListarDepartamentosAsync(CancellationToken ct);
}
