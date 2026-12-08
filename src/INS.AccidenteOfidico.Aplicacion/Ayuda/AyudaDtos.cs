using INS.AccidenteOfidico.Dominio;

namespace INS.AccidenteOfidico.Aplicacion.Ayuda;

public record TerminoDto(string Termino, string Categoria, string Definicion, bool PendienteValidacion);

public record PreguntaFrecuenteDto(CategoriaPregunta Categoria, string Pregunta, string Respuesta, bool PendienteValidacion);

public record ArticuloResumenDto(string Slug, string Titulo, string Resumen, string Categoria, int MinutosLectura, bool Destacado);

public record SeccionArticuloDto(string Titulo, IReadOnlyList<string> Puntos);

public record ArticuloDto(
    string Slug, string Titulo, string Resumen, string Categoria, int MinutosLectura,
    string Introduccion, IReadOnlyList<SeccionArticuloDto> Secciones, bool PendienteValidacion);

public record CuestionarioResumenDto(int Id, string Titulo, string Descripcion, int NumeroPreguntas);

public record PreguntaCuestionarioDto(int Id, int Orden, string Enunciado, IReadOnlyList<string> Opciones);

public record CuestionarioDto(int Id, string Titulo, string Descripcion, IReadOnlyList<PreguntaCuestionarioDto> Preguntas, bool PendienteValidacion);

public record DetalleRespuestaDto(int IdPregunta, string Enunciado, char? Respuesta, char RespuestaCorrecta, bool Correcta, string Explicacion);

public record ResultadoCuestionarioDto(int IdCuestionario, string Titulo, int Correctas, int Total, IReadOnlyList<DetalleRespuestaDto> Detalle);
