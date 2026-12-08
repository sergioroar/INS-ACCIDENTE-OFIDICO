using INS.AccidenteOfidico.Aplicacion.Catalogo;
using INS.AccidenteOfidico.Dominio;

namespace INS.AccidenteOfidico.Pruebas.Unitarias;

public class CatalogoServiceTests
{
    private readonly CatalogoService _servicio = new(new RepositorioEspeciesFalso());

    [Fact] // HU-03, Foco de revisión 1
    public async Task ListarAsync_filtra_por_nivel_y_busqueda_sin_tildes()
    {
        var r = await _servicio.ListarAsync(GrupoAnimal.Serpiente, NivelRiesgo.G1, "mapana", default);
        Assert.Equal(["Bothrops asper", "Bothrops atrox"], r.Select(e => e.NombreCientifico));
    }

    [Theory] // HU-03, Foco de revisión 1
    [InlineData("CASCABEL", "Crotalus durissus")]
    [InlineData("bothrops a", "Bothrops asper")]
    [InlineData("surucucu", "Lachesis muta")]
    public async Task ListarAsync_busca_en_nombre_comun_y_cientifico(string busqueda, string primero)
    {
        var r = await _servicio.ListarAsync(GrupoAnimal.Serpiente, null, busqueda, default);
        Assert.Equal(primero, r[0].NombreCientifico);
    }

    [Fact] // HU-03
    public async Task ListarAsync_sin_filtros_devuelve_todas_con_descripcion_de_nivel()
    {
        var r = await _servicio.ListarAsync(GrupoAnimal.Serpiente, null, "  ", default);
        Assert.Equal(6, r.Count);
        Assert.Equal("Muerden rara vez", r.Single(e => e.NombreCientifico == "Lachesis muta").DescripcionNivel);
        Assert.Equal("Talla equis, Mapaná, Peloegato", r[0].NombresComunes);
        Assert.Equal("Antioquia", r[0].Departamentos);
    }

    [Fact] // HU-04
    public async Task ObtenerAsync_de_otro_grupo_devuelve_null()
    {
        Assert.Null(await _servicio.ObtenerAsync(GrupoAnimal.Escorpion, 1, default));
        Assert.NotNull(await _servicio.ObtenerAsync(GrupoAnimal.Serpiente, 1, default));
    }
}
