# Plan 2b: marca INS, organización e ilustraciones

**Objetivo:** que el aplicativo cumpla el manual de identidad visual del INS (v07, 2024), los lineamientos GOV.CO de la Resolución 1519 de 2020 y las recomendaciones del informe "Evaluación del front del aplicativo de accidente ofídico" (8 de diciembre de 2026).

**Fuentes:** manual de identidad visual INS v07; Resolución 1519 de 2020, anexos 1 y 2; INS (2024), *Mordeduras, venenos y serpientes venenosas de Colombia*, CC BY-NC-ND 4.0; resultados en `docs/auditoria`.

## Restricciones globales

- Ningún recurso desde CDN externos (RNF-14, ADR-05): logos, Poppins e ilustraciones se sirven desde `wwwroot`.
- Contraste AA: texto blanco solo sobre `#223A7B` (10,72:1) o `#D60F26` (5,31:1). `#2FB4A8` y `#FEC707` nunca como fondo de texto blanco.
- Las ilustraciones del libro no se alteran (licencia ND): solo recorte de la figura de cada especie y cambio de tamaño, con crédito y licencia visibles.
- El menú conserva sus 12 entradas y su orden (`PlantillaTests.Menu_tiene_las_secciones_en_orden`).
- Sin JavaScript todo sigue funcionando.

## Tarea 1: marca y cumplimiento

- Recursos: `img/marca/logo-ins.png`, `logo-ins-negativo.png` (extraídos en vectores del manual, 120 px de alto), `isotipo-negativo.png`; íconos 192 y 512 con el isotipo sobre `#223A7B` (Ley 2345 de 2023: sin logo propio del aplicativo); Poppins 400, 500, 600 y 700 en WOFF2 (`@fontsource/poppins` 5.3.1, SIL OFL) en `fonts/`; logo GOV.CO descargado una vez por `.github/workflows/recursos.yml` desde `cdn.www.gov.co`.
- Plantilla: barra superior GOV.CO (enlace a https://www.gov.co, en todas las páginas), cabecera azul `#223A7B` con el logo INS en negativo, barra inferior GOV.CO y pie con los datos del INS.
- Paleta en `sitio.css`: `--azul #223A7B`, `--verde-ins #2FB4A8`, `--amarillo #FEC707`, `--rojo #D60F26`.
- `meta description` por página (`ViewData["Descripcion"]`, con un valor por defecto).
- Ficha: pestañas con roles ARIA válidos (`tablist` con `tab` directos, `li role=presentation`).
- Hospitales: filtro sin desborde a 360 px.
- Pruebas: `PlantillaTests.Barra_govco_y_logo_ins_en_todas_las_paginas` (teoría sobre `RutasPublicas`), `PlantillaTests.Cada_pagina_tiene_meta_descripcion`, `SinConexionTests.Manifiesto_valido` (íconos nuevos), axe en e2e sin errores en la ficha.

## Tarea 2: organización

- Cabecera compacta en el teléfono: una fila con logo, cuenta y menú; franja de emergencias en una línea.
- Inicio: botón "Reportar un incidente" junto a los accesos.
- Aviso "Contenido en validación": nota discreta de una línea.
- Escorpiones y Arañas sin especies: sin filtros, con el mensaje de catálogo en construcción.
- Cuestionario: opciones de 44 px o más.
- Formulario de reporte: indicador de pasos (Animal, Lugar, Gravedad, Persona) y sección de persona plegable; sin JavaScript todo visible.
- Mis reportes vacío: mensaje y botón.
- Pruebas: `InicioTests.Inicio_tiene_acceso_a_reportar`, `EscorpionesAranasTests.Catalogo_vacio_no_muestra_filtros`, auditoría e2e de objetivos táctiles en el cuestionario.

## Tarea 3: ilustraciones

- Recortes del libro: *B. asper* y *B. atrox* (fig. 1, p. 135), *P. nasutum* (fig. 3, p. 140), *C. durissus* y *L. muta* (fig. 5, p. 143), *M. mipartitus* (fig. 1, p. 96). WebP de 400 y 800 px en `img/especies/`.
- Semilla: campo `imagen` y nuevo `creditoImagen` por especie; migración `CreditoImagen`.
- Tarjeta y ficha muestran la ilustración con `srcset` y el crédito con la licencia CC BY-NC-ND 4.0.
- Pruebas: `SerpientesTests.Catalogo_muestra_ilustraciones_con_credito`, `SemillaTests` con imágenes existentes en `wwwroot`.

## Cierre

Auditoría completa (`[auditoria]`), revisión visual de las 38 capturas, revisión de la rama y actualización de los documentos 03 y 05.
