using System.Globalization;

namespace INS.AccidenteOfidico.Aplicacion.Hospitales;

/// <summary>Hospital del directorio público.</summary>
public record HospitalDto(
    int Id,
    string Nombre,
    string Municipio,
    string Departamento,
    string Direccion,
    string? Telefono,
    string Horario,
    int NivelAtencion,
    IReadOnlyList<string> Antivenenos,
    double? Latitud,
    double? Longitud)
{
    /// <summary>Indicaciones en OpenStreetMap. Las coordenadas van siempre con punto decimal.</summary>
    public string? EnlaceComoLlegar => Latitud is { } lat && Longitud is { } lon
        ? "https://www.openstreetmap.org/directions?to="
          + Uri.EscapeDataString(string.Create(CultureInfo.InvariantCulture, $"{lat},{lon}"))
        : null;

    /// <summary>Enlace tel: con solo dígitos (y el + inicial si lo hay).</summary>
    public string? EnlaceTelefono
    {
        get
        {
            if (string.IsNullOrWhiteSpace(Telefono)) return null;
            var t = Telefono.Trim();
            var digitos = new string(t.Where(char.IsAsciiDigit).ToArray());
            return digitos.Length == 0 ? null : "tel:" + (t.StartsWith('+') ? "+" : "") + digitos;
        }
    }
}

public record DepartamentoDto(string Codigo, string Nombre);
