using INS.AccidenteOfidico.Dominio;

namespace INS.AccidenteOfidico.Aplicacion.Reportes;

public static class ValidadorReporte
{
    // Colombia continental e insular (San Andrés y Providencia al noroeste, Leticia al sur).
    private const double LatitudMinima = -4.3, LatitudMaxima = 13.6, LongitudMinima = -82.0, LongitudMaxima = -66.8;

    public static IReadOnlyDictionary<string, string> Validar(NuevoReporteDto dto, DateOnly hoyBogota,
        Func<string, string, bool> municipioEnDepartamento, Func<int, bool> hospitalExiste)
    {
        var e = new Dictionary<string, string>();

        if (dto.IdCliente == Guid.Empty) e["IdCliente"] = "Falta el identificador del reporte.";
        if (dto.TipoAnimal is null) e["TipoAnimal"] = "Elige el tipo de animal.";
        if (dto.Gravedad is null) e["Gravedad"] = "Elige la gravedad.";
        if (!dto.AutorizaDatos) e["AutorizaDatos"] = "Debes autorizar el uso de los datos del reporte.";

        if (dto.FechaIncidente is not { } fecha) e["FechaIncidente"] = "Escribe la fecha del incidente.";
        else if (fecha > hoyBogota) e["FechaIncidente"] = "La fecha no puede ser posterior a hoy.";
        else if (fecha < hoyBogota.AddYears(-1)) e["FechaIncidente"] = "Solo se reciben incidentes del último año.";

        if (string.IsNullOrWhiteSpace(dto.CodigoDepartamento)) e["CodigoDepartamento"] = "Elige el departamento.";
        if (string.IsNullOrWhiteSpace(dto.CodigoMunicipio)) e["CodigoMunicipio"] = "Elige el municipio.";
        else if (!string.IsNullOrWhiteSpace(dto.CodigoDepartamento) && !municipioEnDepartamento(dto.CodigoDepartamento, dto.CodigoMunicipio))
            e["CodigoMunicipio"] = "Elige un municipio del departamento seleccionado.";

        if (dto.EdadPaciente is < 0 or > 110) e["EdadPaciente"] = "La edad debe estar entre 0 y 110 años.";

        if (dto.Latitud.HasValue != dto.Longitud.HasValue) e["Latitud"] = "La ubicación está incompleta.";
        else if (dto.Latitud is { } lat && dto.Longitud is { } lon
                 && (lat is < LatitudMinima or > LatitudMaxima || lon is < LongitudMinima or > LongitudMaxima))
            e["Latitud"] = "La ubicación está fuera de Colombia.";

        if (dto.IdHospital == -1 && string.IsNullOrWhiteSpace(dto.HospitalOtro)) e["HospitalOtro"] = "Escribe el nombre del hospital.";
        else if (dto.IdHospital is { } id && id != -1 && (id <= 0 || !hospitalExiste(id))) e["IdHospital"] = "Elige un hospital de la lista.";

        ValidarDetalle(dto, e);

        Largo(e, "HospitalOtro", dto.HospitalOtro, 200);
        Largo(e, "Descripcion", dto.Descripcion, 1000);
        Largo(e, "Serpiente.ColorPatron", dto.Serpiente?.ColorPatron, 100);
        Largo(e, "Serpiente.EspecieDeclarada", dto.Serpiente?.EspecieDeclarada, 100);
        Largo(e, "Escorpion.ColorGeneral", dto.Escorpion?.ColorGeneral, 100);
        Largo(e, "Escorpion.ColorCola", dto.Escorpion?.ColorCola, 100);
        Largo(e, "Escorpion.ColorAguijon", dto.Escorpion?.ColorAguijon, 100);
        Largo(e, "Arana.Color", dto.Arana?.Color, 100);
        Largo(e, "Arana.Marcas", dto.Arana?.Marcas, 100);
        Largo(e, "Arana.EspecieDeclarada", dto.Arana?.EspecieDeclarada, 100);
        Largo(e, "Otro.DescripcionAnimal", dto.Otro?.DescripcionAnimal, 200);
        Largo(e, "Otro.Color", dto.Otro?.Color, 100);
        Largo(e, "Otro.Tamano", dto.Otro?.Tamano, 100);
        return e;
    }

    private static void ValidarDetalle(NuevoReporteDto dto, Dictionary<string, string> e)
    {
        if (dto.TipoAnimal is not { } tipo) return;
        var sobrantes = (tipo != TipoAnimal.Serpiente && dto.Serpiente is not null)
                        || (tipo != TipoAnimal.Escorpion && dto.Escorpion is not null)
                        || (tipo != TipoAnimal.Arana && dto.Arana is not null)
                        || (tipo != TipoAnimal.Otro && dto.Otro is not null);
        if (sobrantes) e.TryAdd("TipoAnimal", "Los datos del animal no corresponden al tipo elegido.");
        if (tipo == TipoAnimal.Otro && string.IsNullOrWhiteSpace(dto.Otro?.DescripcionAnimal))
            e["Otro.DescripcionAnimal"] = "Describe el animal.";
    }

    private static void Largo(Dictionary<string, string> e, string campo, string? valor, int maximo)
    {
        if (valor is not null && valor.Length > maximo) e.TryAdd(campo, $"Máximo {maximo} caracteres.");
    }
}
