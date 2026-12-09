using System.Globalization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace INS.AccidenteOfidico.Web.Infraestructura;

/// <summary>
/// Lee los formularios con la cultura invariante, como ya se leen la URL y el JSON.
/// Con es-CO, "6.8812" (latitud del GPS) se leería como 68812, porque el punto es separador de miles.
/// </summary>
public class FormularioInvarianteFactory : IValueProviderFactory
{
    public async Task CreateValueProviderAsync(ValueProviderFactoryContext context)
    {
        var solicitud = context.ActionContext.HttpContext.Request;
        if (!solicitud.HasFormContentType) return;
        var formulario = await solicitud.ReadFormAsync();
        context.ValueProviders.Add(new FormValueProvider(BindingSource.Form, formulario, CultureInfo.InvariantCulture));
    }
}
