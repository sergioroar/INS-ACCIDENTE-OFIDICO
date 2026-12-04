# Hoja de ruta de la construcción

**Diseño:** `docs/superpowers/specs/2026-12-03-aplicativo-accidente-ofidico-net-design.md`

El diseño cubre cinco subsistemas que se pueden construir y probar por separado. Cada uno tiene su propio plan y termina con software que funciona y con la documentación de la OTIC que le corresponde.

| Plan | Subsistema | Resultado verificable | Documentos de la OTIC que produce |
|---|---|---|---|
| 1 | Fundamentos y consulta pública | Solución de tres capas que compila y pasa pruebas. Las vistas de consulta del prototipo (inicio, catálogos, ficha de especie, primeros auxilios, hospitales, prevención, centro de ayuda y centro educativo) funcionan con datos semilla en SQL Server | 02 Especificación de requerimientos (completa, para todo el sistema), 03 Modelo del aplicativo (vistas públicas), 04 Diseño de base de datos (contenidos), 05 Arquitectura técnica |
| 2 | Cuentas, reporte e instalación en el teléfono | Registro de reportantes con aceptación de la política de datos, formulario de reporte por tipo de animal, borrador sin conexión y sincronización, manifiesto y caché de consulta | 04 (reportes y cuentas), 09 Política de tratamiento de datos |
| 3 | Verificación y tablero | Bandeja de referentes por territorio, verificación con auditoría, tablero y mapa de inicio con datos agregados reales, exportación JSON y CSV mapeada a la ficha 100 | 03 (vistas de gestión) |
| 4 | Administración de contenido | Edición de especies, hospitales, contenidos educativos y avisos, con carga de imágenes | 08 Manual de usuario (todos los roles) |
| 5 | Endurecimiento y transferencia | Cifrado y enmascaramiento verificados, cabeceras, limitación de frecuencia, verificación OWASP ASVS nivel 2, accesibilidad, despliegue en IIS | 06 Plan y casos de prueba (consolidado), 07 Manual de despliegue, 10 Plan de transferencia a la OTIC |

Los planes 2 a 5 se escriben cuando termine el anterior, para que partan del código real.
