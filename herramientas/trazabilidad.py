"""Matriz de trazabilidad de docs/02-especificacion-requerimientos.md, sección 4.

Recorre las pruebas de tests/**/*.cs y tests/js/*.mjs, toma las etiquetas // HU-xx y // RNF-xx
de cada prueba y reescribe la tabla entre "## 4. Matriz de trazabilidad" y "## 5.".
Uso: python3 herramientas/trazabilidad.py "<fecha de cierre>" "<texto de cobertura>"
"""
import pathlib
import re
import sys
from collections import defaultdict

RAIZ = pathlib.Path(__file__).resolve().parent.parent
DOC = RAIZ / "docs" / "02-especificacion-requerimientos.md"

# Plan y tarea de cada clase de prueba. Una prueba nueva en una clase vieja se registra en EXCEPCIONES.
CLASES = {
    "HumoTests": (1, 2), "SemillaTests": (1, 3), "PlantillaTests": (1, 4),
    "CatalogoServiceTests": (1, 5), "NormalizadorTextoTests": (1, 5), "SerpientesTests": (1, 5),
    "EscorpionesAranasTests": (1, 6), "PrimerosAuxiliosPrevencionTests": (1, 7),
    "HospitalDtoTests": (1, 8), "HospitalesTests": (1, 8),
    "AyudaEducativoTests": (1, 9), "AyudaServiceTests": (1, 9),
    "InicioTests": (1, 10), "AvisoServiceTests": (1, 10),
    "EsquemaTests": (2, 1), "CuentaServiceTests": (2, 2), "CuentaTests": (2, 2),
    "ValidadorReporteTests": (2, 3), "ReporteServiceTests": (2, 3), "GeografiaServiceTests": (2, 3),
    "ReporteRepositorioTests": (2, 3), "ReportesTests": (2, 4), "SincronizacionTests": (2, 5),
    "SinConexionTests": (2, 6), "reporte.test.mjs": (2, 6),
}
EXCEPCIONES = {
    "PlantillaTests.Post_a_ruta_inexistente_devuelve_404_con_emergencias": (2, 5),
    # Plan 2b (marca INS, organización e ilustraciones).
    "PlantillaTests.Barra_govco_y_logo_ins_en_todas_las_paginas": ("2b", 1),
    "PlantillaTests.Cada_pagina_tiene_meta_descripcion": ("2b", 1),
    "PlantillaTests.Poppins_se_sirve_localmente": ("2b", 1),
    "InicioTests.Inicio_tiene_acceso_a_reportar": ("2b", 2),
    "EscorpionesAranasTests.Catalogo_vacio_no_muestra_filtros": ("2b", 2),
    "SerpientesTests.Busqueda_sin_resultados_conserva_filtros": ("2b", 2),
    "ReportesTests.Formulario_tiene_indicador_de_pasos": ("2b", 2),
    "ReportesTests.Seccion_persona_es_plegable_y_llega_abierta": ("2b", 2),
    "ReportesTests.Mis_reportes_vacio_muestra_mensaje_y_boton": ("2b", 2),
    "SerpientesTests.Catalogo_muestra_ilustraciones_con_credito": ("2b", 3),
    "SerpientesTests.Ficha_muestra_ilustracion_con_credito": ("2b", 3),
    "SemillaTests.Imagenes_de_la_semilla_existen_en_wwwroot": ("2b", 3),
    "SemillaTests.Semilla_completa_imagenes_en_bases_cargadas_antes": ("2b", 3),
    "SinConexionTests.Precarga_del_service_worker_responde_200": ("2b", 3),
    "PlantillaTests.Barras_govco_son_regiones_con_nombre": ("2b", 4),
}

# Historias sin pruebas todavía y filas que no salen de una prueba.
PENDIENTES = [
    ("HU-23 a HU-27", "3", "por definir", "por definir"),
    ("HU-28 a HU-33, HU-35", "4", "por definir", "por definir"),
    ("HU-34", "5", "por definir", "por definir"),
]
NOTAS = {"HU-20": "GPS en plan 2, mapa en plan 3"}

ETIQUETA = re.compile(r"\b(HU|RNF)-(\d+)")


def pruebas_cs():
    for archivo in sorted((RAIZ / "tests").rglob("*.cs")):
        if "/obj/" in archivo.as_posix() or "/bin/" in archivo.as_posix():
            continue
        clase, pendiente = None, None
        for linea in archivo.read_text(encoding="utf-8").splitlines():
            m = re.match(r"(?:public |internal )?(?:sealed |static )?class (\w+)", linea)  # solo clases de primer nivel
            if m:
                clase = m.group(1)
            m = re.match(r"\s*\[(Fact|Theory)[^\]]*\]\s*//(.*)", linea)
            if m:
                pendiente = sorted(set(f"{a}-{int(b):02d}" for a, b in ETIQUETA.findall(m.group(2))))
                continue
            m = re.match(r"\s*public (?:async )?(?:Task|void) (\w+)\(", linea)
            if m and pendiente is not None:
                yield clase, f"{clase}.{m.group(1)}", pendiente
                pendiente = None


def pruebas_js():
    for archivo in sorted((RAIZ / "tests" / "js").glob("*.mjs")):
        etiquetas = None
        for linea in archivo.read_text(encoding="utf-8").splitlines():
            m = re.match(r"\s*//\s*((?:HU|RNF)-\d+.*)", linea)
            if m:
                etiquetas = sorted(set(f"{a}-{int(b):02d}" for a, b in ETIQUETA.findall(m.group(1))))
                continue
            m = re.match(r'\s*test\("([^"]+)"', linea)
            if m and etiquetas:
                yield archivo.name, f"{archivo.name}: {m.group(1)}", etiquetas
                etiquetas = None


def tabla(fecha, cobertura):
    por_etiqueta = defaultdict(set)
    tareas = defaultdict(set)
    for clase, nombre, etiquetas in list(pruebas_cs()) + list(pruebas_js()):
        plan_tarea = EXCEPCIONES.get(nombre) or CLASES.get(clase)
        if plan_tarea is None:
            sys.exit(f"Falta el plan y la tarea de la clase {clase} en herramientas/trazabilidad.py")
        for e in etiquetas:
            por_etiqueta[e].add(nombre)
            tareas[e].add(plan_tarea)

    def orden(e):
        tipo, n = e.split("-")
        return (0 if tipo == "HU" else 1, int(n))

    filas = []
    for e in sorted(por_etiqueta, key=orden):
        planes = sorted({p for p, _ in tareas[e]}, key=str)
        if len(planes) == 1:
            tarea = ", ".join(str(t) for t in sorted({t for _, t in tareas[e]}))
        else:
            tarea = ", ".join(f"{p}.{t}" for p, t in sorted(tareas[e], key=lambda pt: (str(pt[0]), pt[1])))
        plan = ", ".join(str(p) for p in planes)
        if e in NOTAS:
            plan += f" ({NOTAS[e]})"
        pruebas = ", ".join(f"`{n}`" for n in sorted(por_etiqueta[e]))
        if e.startswith("RNF") and not any(f.startswith("| HU-23") for f in filas):
            filas += [f"| {h} | {p} | {t} | {x} |" for h, p, t, x in PENDIENTES]
        filas.append(f"| {e} | {plan} | {tarea} | {pruebas} |")
    filas.append(f"| RNF-15 | 1, 2 | 1.11 | `herramientas/cobertura.py` en `.github/workflows/ci.yml`: {cobertura} |")
    filas.append("| RNF-16 | 1, 2 | 1.2, 2.6 | `.github/workflows/ci.yml` y `.github/workflows/e2e.yml` (JavaScript y Chromium 360 × 780) en cada cambio |")
    return (
        f"Generada con `herramientas/trazabilidad.py` a partir de las etiquetas `// HU-xx` y `// RNF-xx` de cada prueba "
        f"al cierre del plan 2b ({fecha}). Todas las pruebas listadas pasan en CI. Cuando las pruebas de una historia "
        f"vienen de varios planes, la tarea se escribe como plan.tarea.\n\n"
        "| Historia | Plan | Tarea | Prueba |\n|---|---|---|---|\n" + "\n".join(filas) + "\n"
    )


def main():
    fecha, cobertura = sys.argv[1], sys.argv[2]
    texto = DOC.read_text(encoding="utf-8")
    inicio = texto.index("## 4. Matriz de trazabilidad")
    fin = texto.index("## 5.")
    nuevo = texto[:inicio] + "## 4. Matriz de trazabilidad\n\n" + tabla(fecha, cobertura) + "\n" + texto[fin:]
    DOC.write_text(nuevo, encoding="utf-8")
    print(f"Matriz actualizada en {DOC.relative_to(RAIZ)}")


if __name__ == "__main__":
    main()
