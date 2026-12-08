using INS.AccidenteOfidico.Dominio;

namespace INS.AccidenteOfidico.Aplicacion.Avisos;

public record AvisoDto(string Titulo, NivelAviso Nivel, string Texto, DateTimeOffset Publicado, string? Departamento, string? Fuente);
