using System.Text;

namespace INS.AccidenteOfidico.Datos.Semilla;

/// <summary>Lector de CSV con comillas dobles (RFC 4180), suficiente para los archivos de semilla.</summary>
internal static class LectorCsv
{
    public static IEnumerable<string[]> Leer(string archivo)
    {
        foreach (var linea in File.ReadLines(archivo, Encoding.UTF8))
        {
            if (string.IsNullOrWhiteSpace(linea)) continue;
            yield return Separar(linea);
        }
    }

    private static string[] Separar(string linea)
    {
        var campos = new List<string>();
        var actual = new StringBuilder();
        var entreComillas = false;
        for (var i = 0; i < linea.Length; i++)
        {
            var c = linea[i];
            if (entreComillas)
            {
                if (c == '"' && i + 1 < linea.Length && linea[i + 1] == '"') { actual.Append('"'); i++; }
                else if (c == '"') entreComillas = false;
                else actual.Append(c);
            }
            else if (c == '"') entreComillas = true;
            else if (c == ',') { campos.Add(actual.ToString()); actual.Clear(); }
            else actual.Append(c);
        }
        campos.Add(actual.ToString());
        return [.. campos];
    }
}
