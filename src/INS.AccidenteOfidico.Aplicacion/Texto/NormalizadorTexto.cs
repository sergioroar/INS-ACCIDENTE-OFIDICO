using System.Globalization;
using System.Text;

namespace INS.AccidenteOfidico.Aplicacion.Texto;

/// <summary>Normaliza texto para búsquedas que ignoran tildes, diéresis, eñes y mayúsculas.</summary>
public static class NormalizadorTexto
{
    public static string ParaBusqueda(string? texto)
    {
        if (string.IsNullOrWhiteSpace(texto)) return string.Empty;
        var descompuesto = texto.Trim().Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(descompuesto.Length);
        foreach (var c in descompuesto)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                sb.Append(char.ToLowerInvariant(c));
        }
        return sb.ToString().Normalize(NormalizationForm.FormC);
    }
}
