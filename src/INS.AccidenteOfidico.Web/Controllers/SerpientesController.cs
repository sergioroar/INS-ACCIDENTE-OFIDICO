using INS.AccidenteOfidico.Aplicacion.Catalogo;
using INS.AccidenteOfidico.Dominio;
using Microsoft.AspNetCore.Mvc;

namespace INS.AccidenteOfidico.Web.Controllers;

public class SerpientesController(ICatalogoService catalogo) : CatalogoControllerBase(catalogo)
{
    public Task<IActionResult> Index(string? nivel, string? q, CancellationToken ct) =>
        CatalogoAsync(GrupoAnimal.Serpiente, "Serpientes venenosas de Colombia",
            "Conozca las especies de importancia médica, cómo reconocerlas y qué hacer si se encuentra con una.",
            "No se encontraron serpientes con esos filtros.", nivel, q, ct);

    public async Task<IActionResult> Detalle(int id, CancellationToken ct)
    {
        var especie = await Catalogo.ObtenerAsync(GrupoAnimal.Serpiente, id, ct);
        return especie is null ? NotFound(View("NoEncontrado", "No encontramos esa especie")) : View(especie);
    }
}
