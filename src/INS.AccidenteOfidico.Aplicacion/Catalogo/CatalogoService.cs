using System.Globalization;
using INS.AccidenteOfidico.Aplicacion.Texto;
using INS.AccidenteOfidico.Dominio;

namespace INS.AccidenteOfidico.Aplicacion.Catalogo;

public class CatalogoService(IEspecieRepositorio repositorio) : ICatalogoService
{
    public async Task<IReadOnlyList<EspecieResumenDto>> ListarAsync(GrupoAnimal grupo, NivelRiesgo? nivel, string? busqueda, CancellationToken ct)
    {
        // El catálogo es pequeño: se trae el grupo completo y se filtra en memoria,
        // para que la búsqueda sin tildes no dependa de la intercalación de SQL Server.
        var especies = await repositorio.ListarPorGrupoAsync(grupo, ct);
        var niveles = (await repositorio.ListarNivelesAsync(grupo, ct)).ToDictionary(n => n.Nivel, n => n.Descripcion);
        var texto = NormalizadorTexto.ParaBusqueda(busqueda);

        return especies
            .Where(e => nivel is null || e.Nivel == nivel)
            .Where(e => texto.Length == 0 || Coincide(e, texto))
            .OrderBy(e => e.Nivel)
            .ThenBy(e => e.Id)
            .Select(e => new EspecieResumenDto(
                e.Id,
                string.Join(", ", e.NombresComunes),
                e.NombreCientifico,
                e.Nivel,
                niveles.GetValueOrDefault(e.Nivel, e.EtiquetaNivel),
                string.Join(", ", NombresDepartamentos(e)),
                e.Imagen,
                e.CreditoImagen,
                e.PendienteValidacion))
            .ToList();
    }

    public async Task<EspecieDetalleDto?> ObtenerAsync(GrupoAnimal grupo, int id, CancellationToken ct)
    {
        var e = await repositorio.ObtenerAsync(grupo, id, ct);
        return e is null ? null : new EspecieDetalleDto(
            e.Id, e.Grupo, e.NombresComunes, e.NombreCientifico, e.Nivel, e.EtiquetaNivel, e.DescripcionRiesgo,
            e.TipoVeneno, e.DescripcionVeneno, e.TamanoPromedio, e.Actividad, e.DescripcionActividad,
            e.Sintomas, e.Identificacion, NombresDepartamentos(e).ToList(), e.Habitat, e.Comportamiento,
            e.Alimentacion, e.AntivenenoRecomendado, e.PasosSiLaEncuentra, e.Imagen, e.CreditoImagen, e.PendienteValidacion);
    }

    public async Task<IReadOnlyList<DefinicionNivelDto>> ListarNivelesAsync(GrupoAnimal grupo, CancellationToken ct) =>
        (await repositorio.ListarNivelesAsync(grupo, ct))
            .OrderBy(n => n.Nivel)
            .Select(n => new DefinicionNivelDto(n.Nivel, n.Descripcion))
            .ToList();

    private static bool Coincide(Especie e, string texto) =>
        NormalizadorTexto.ParaBusqueda(e.NombreCientifico).Contains(texto, StringComparison.Ordinal)
        || e.NombresComunes.Any(n => NormalizadorTexto.ParaBusqueda(n).Contains(texto, StringComparison.Ordinal));

    private static readonly StringComparer OrdenAlfabetico = StringComparer.Create(new CultureInfo("es-CO"), ignoreCase: true);

    private static IEnumerable<string> NombresDepartamentos(Especie e) =>
        e.Departamentos.Select(d => d.Departamento?.Nombre ?? d.CodigoDepartamento).Order(OrdenAlfabetico);
}
