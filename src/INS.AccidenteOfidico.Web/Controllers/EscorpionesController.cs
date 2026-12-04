using INS.AccidenteOfidico.Aplicacion.Catalogo;
using INS.AccidenteOfidico.Dominio;
using Microsoft.AspNetCore.Mvc;

namespace INS.AccidenteOfidico.Web.Controllers;

public class EscorpionesController(ICatalogoService catalogo) : CatalogoControllerBase(catalogo)
{
    public Task<IActionResult> Index(string? nivel, string? q, CancellationToken ct) =>
        CatalogoAsync(GrupoAnimal.Escorpion, "Escorpiones de importancia médica",
            "Conozca los escorpiones de Colombia, su nivel de riesgo y qué hacer ante una picadura.",
            "No se encontraron escorpiones. El catálogo está en construcción con la Dirección de Producción del INS.", nivel, q, ct);

    public Task<IActionResult> Detalle(int id, CancellationToken ct) => FichaAsync(GrupoAnimal.Escorpion, id, ct);
}
