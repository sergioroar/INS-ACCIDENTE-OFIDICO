namespace INS.AccidenteOfidico.Aplicacion.Contenido;

public record PasoDto(string Titulo, string Texto);

public record PrimerosAuxiliosDto(
    string Mensaje,
    IReadOnlyList<PasoDto> Pasos,
    IReadOnlyList<string> Hacer,
    IReadOnlyList<string> NoHacer,
    IReadOnlyList<string> SintomasLocales,
    IReadOnlyList<string> SintomasSistemicos,
    bool PendienteValidacion);

public record GrupoMedidasDto(string Titulo, IReadOnlyList<string> Medidas);

public record AmbitoPrevencionDto(string Titulo, string Descripcion, IReadOnlyList<GrupoMedidasDto> Grupos);

public record PrevencionDto(
    IReadOnlyList<string> Destacado,
    AmbitoPrevencionDto Campo,
    AmbitoPrevencionDto Hogar,
    string Recuerde,
    bool PendienteValidacion);
