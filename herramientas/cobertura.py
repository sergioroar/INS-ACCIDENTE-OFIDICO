"""Cobertura de líneas de la capa de aplicación, combinando las pruebas unitarias y de integración.

Uso: python3 herramientas/cobertura.py <carpeta de resultados> <umbral en %>
Falla (código 1) si la cobertura queda por debajo del umbral (RNF-15).
"""
import glob
import sys
import xml.etree.ElementTree as ET
from collections import defaultdict

carpeta, umbral = sys.argv[1], float(sys.argv[2])
lineas = {}
for archivo in glob.glob(f"{carpeta}/**/coverage.cobertura.xml", recursive=True):
    for paquete in ET.parse(archivo).getroot().iter("package"):
        if not paquete.get("name", "").endswith(".Aplicacion"):
            continue
        for clase in paquete.iter("class"):
            for linea in clase.iter("line"):
                clave = (clase.get("filename"), linea.get("number"))
                lineas[clave] = max(lineas.get(clave, 0), int(linea.get("hits")))

if not lineas:
    sys.exit("No se encontró cobertura de INS.AccidenteOfidico.Aplicacion")

por_archivo = defaultdict(lambda: [0, 0])
for (archivo, _), visitas in lineas.items():
    por_archivo[archivo][1] += 1
    por_archivo[archivo][0] += visitas > 0
for archivo, (cubiertas, total) in sorted(por_archivo.items()):
    print(f"{archivo.split('Aplicacion', 1)[-1]:55} {cubiertas:4}/{total:<4} {100 * cubiertas / total:5.1f} %")

cubiertas = sum(1 for v in lineas.values() if v > 0)
porcentaje = 100 * cubiertas / len(lineas)
print(f"Cobertura de la capa de aplicación: {cubiertas}/{len(lineas)} = {porcentaje:.1f} % (umbral {umbral:.0f} %)")
sys.exit(0 if porcentaje >= umbral else 1)
