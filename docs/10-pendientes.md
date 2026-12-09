# 10. Pendientes y decisiones abiertas

| Campo | Valor |
|---|---|
| Documento | Lo que queda por hacer después del plan 2b y quién lo decide |
| Fecha | 8 de diciembre de 2026 |
| Rama | `plan-2-cuentas-reporte` (PR #2, sin unir a `main`) |

## 1. Decisiones de Sergio

| Decisión | Contexto |
|---|---|
| Unir el PR #2 a `main` | Planes 2 y 2b revisados en Codespaces el 8 de diciembre de 2026. Nada se une a `main` sin su aprobación. |
| Guardar el formulario de reporte vacío para abrirlo sin señal | Abierta desde el plan 2. Hoy, abrir `/Reportes/Nuevo` sin señal muestra la página sin conexión, porque las rutas con sesión no se guardan en el teléfono. Quien ya tiene el formulario abierto sí puede enviarlo sin señal: queda pendiente y se envía al volver la conexión. |

## 2. Dirección de Producción del INS

- Fotografía de *Micrurus mipartitus* en mayor resolución: la del libro (figura 1 del capítulo de serpientes coral) mide 346 px de ancho y se muestra sin ampliar.
- Validación del contenido marcado "Contenido en validación por el INS" (especies, hospitales, primeros auxilios, prevención).
- Catálogo de escorpiones y arañas (hoy vacío, con el mensaje de catálogo en construcción).

## 3. Pruebas con usuarios

- Prueba SUS con usuarios reales. Meta: 80 puntos (promedio de referencia: 68). La auditoría automática del 8 de diciembre de 2026 (Lighthouse 100 en las cuatro categorías y axe sin hallazgos en 38 vistas) no la reemplaza.

## 4. Antes de ir a la OTIC

- Instalar el SDK de .NET 10 y Docker Desktop en el Mac de Sergio y probar con `iniciar-mac.command`.
- Pasar a un secreto del repositorio la contraseña de SQL Server de los flujos de GitHub Actions (`capturas.yml`, `e2e.yml`, `auditoria.yml`) si el repositorio pasa a la OTIC.
- Cabeceras de seguridad (CSP, X-Content-Type-Options) y limitación de frecuencia: plan 5.

## 5. Para planes siguientes

- Plan 4 (administración): si se permite quitar imágenes de especies, retirar el relleno de `Imagen` y `CreditoImagen` que hace `CargadorSemilla` en cada arranque; si no, la imagen borrada vuelve.
- Entre 960 y 1280 px el menú de escritorio ocupa dos filas; desde 1280 px ocupa una.
