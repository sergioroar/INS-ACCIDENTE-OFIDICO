namespace INS.AccidenteOfidico.Aplicacion.Hospitales;

/// <summary>Directorio de hospitales que reportan disponibilidad de antiveneno.</summary>
public interface IHospitalService
{
    Task<IReadOnlyList<HospitalDto>> ListarAsync(string? codigoDepartamento, bool soloConAntiveneno, CancellationToken ct);

    Task<IReadOnlyList<DepartamentoDto>> ListarDepartamentosAsync(CancellationToken ct);

    /// <summary>true si el texto es un código DIVIPOLA de departamento bien formado (dos dígitos).</summary>
    static bool EsCodigoDepartamento(string? codigo) => codigo is { Length: 2 } && codigo.All(char.IsAsciiDigit);
}
