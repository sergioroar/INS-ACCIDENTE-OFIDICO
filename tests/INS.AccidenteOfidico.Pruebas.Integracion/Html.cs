using AngleSharp.Html.Dom;
using AngleSharp.Html.Parser;

namespace INS.AccidenteOfidico.Pruebas.Integracion;

public static class Html
{
    public static async Task<IHtmlDocument> LeerAsync(HttpResponseMessage respuesta) =>
        new HtmlParser().ParseDocument(await respuesta.Content.ReadAsStringAsync());
}
