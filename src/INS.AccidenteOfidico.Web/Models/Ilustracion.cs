using Microsoft.Extensions.FileProviders;

namespace INS.AccidenteOfidico.Web.Models;

/// <summary>
/// Imágenes de especie del libro del INS (CC BY-NC-ND 4.0): se sirven sin alterar, en 400 px y, si existe, en 800 px.
/// </summary>
public static class Ilustracion
{
    public const string Licencia = "CC BY-NC-ND 4.0";
    public const string UrlLicencia = "https://creativecommons.org/licenses/by-nc-nd/4.0/deed.es";

    /// <summary>
    /// srcset con la versión de 800 px cuando está en wwwroot; null si no hay versión amplia
    /// (la fotografía de la coral solo existe en su tamaño original y no se amplía).
    /// </summary>
    public static string? SrcSet(IFileProvider raiz, string? imagen)
    {
        if (imagen is null || !imagen.EndsWith("-400.webp", StringComparison.Ordinal)) return null;
        var amplia = imagen[..^"-400.webp".Length] + "-800.webp";
        return raiz.GetFileInfo(amplia).Exists ? $"{imagen} 400w, {amplia} 800w" : null;
    }

    /// <summary>Texto alternativo según el tipo de imagen que declara el crédito.</summary>
    public static string TextoAlternativo(string nombre, string? credito) => credito switch
    {
        not null when credito.StartsWith("Ilustración", StringComparison.Ordinal) => $"Ilustración de la cabeza de {nombre} en vista lateral",
        not null when credito.StartsWith("Fotografía", StringComparison.Ordinal) => $"Fotografía de {nombre}",
        _ => nombre,
    };
}
