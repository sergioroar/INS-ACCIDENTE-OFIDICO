using INS.AccidenteOfidico.Aplicacion.Catalogo;
using INS.AccidenteOfidico.Dominio;
using Microsoft.AspNetCore.Mvc;

namespace INS.AccidenteOfidico.Web.Controllers;

public class AranasController(ICatalogoService catalogo) : CatalogoControllerBase(catalogo)
{
    public Task<IActionResult> Index(string? nivel, string? q, CancellationToken ct) =>
        CatalogoAsync(GrupoAnimal.Arana, "Arañas de importancia médica",
            "Conozca las arañas de Colombia, su nivel de riesgo y qué hacer ante una mordedura.",
            "No se encontraron arañas. El catálogo está en construcción con la Dirección de Producción del INS.", nivel, q, ct);

    public Task<IActionResult> Detalle(int id, CancellationToken ct) => FichaAsync(GrupoAnimal.Arana, id, ct);
}
