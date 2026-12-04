namespace INS.AccidenteOfidico.Dominio;

public class Articulo
{
    public int Id { get; set; }
    public required string Slug { get; set; }
    public required string Titulo { get; set; }
    public required string Resumen { get; set; }
    public required string Categoria { get; set; }
    public int MinutosLectura { get; set; }
    public bool Destacado { get; set; }
    public required string Introduccion { get; set; }
    public List<SeccionArticulo> Secciones { get; set; } = [];
    public bool PendienteValidacion { get; set; }
}

public class SeccionArticulo
{
    public required string Titulo { get; set; }
    public List<string> Puntos { get; set; } = [];
}
