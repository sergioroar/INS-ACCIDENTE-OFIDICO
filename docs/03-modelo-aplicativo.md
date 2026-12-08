# 03. Modelo del aplicativo web

| Campo | Valor |
|---|---|
| Documento | Modelo del aplicativo web: navegación, rutas y pantallas |
| Alcance | Vistas públicas del plan 1 (rol visitante). Las vistas del reportante, del referente y de administración se agregan en los planes 2 a 4 |
| Requerimientos | `docs/02-especificacion-requerimientos.md`, HU-01 a HU-14 |
| Capturas | Tomadas del aplicativo publicado contra SQL Server 2022 con la semilla cargada (`.github/workflows/capturas.yml`), en escritorio (1280 px) y en teléfono (360 px) |

## 1. Principios de la interfaz

1. **Emergencias siempre a la vista.** Los botones "Emergencias: 123" y "Línea Toxicológica INS: 018000 916012" están en todas las páginas, también en las de error, y quedan fijos al desplazarse (HU-02).
2. **Funciona sin JavaScript.** Las páginas se generan en el servidor. El JavaScript solo pliega el menú en el teléfono (`menu.js`) y convierte en pestañas las secciones de la ficha de especie (`pestanas.js`); sin él, todo el contenido sigue visible.
3. **Pensado para el teléfono.** Diseño desde 360 px de ancho, botones y enlaces de al menos 44 px de alto, tipografía del sistema y ningún recurso externo (RNF-13, RNF-14).
4. **Contenido en validación visible.** Toda página con contenido aún no validado por la Dirección de Producción muestra "Contenido en validación por el INS" (HU-14).
5. **Sin datos de demostración.** El tablero y el mapa de incidentes del prototipo no se muestran hasta que haya datos reales (plan 3).

## 2. Mapa de navegación

```mermaid
flowchart LR
    Inicio["Inicio<br/>/"]
    subgraph Plantilla["En todas las páginas"]
        Menu["Menú principal"]
        Emergencias["Emergencias 123<br/>Línea Toxicológica"]
    end
    Inicio --> PA["Primeros auxilios<br/>/PrimerosAuxilios"]
    Inicio --> Serp["Serpientes<br/>/Serpientes"]
    Inicio --> Hosp["Hospitales<br/>/Hospitales"]
    Inicio --> Prev["Prevención<br/>/Prevencion"]
    Inicio --> CE
    Menu --> Serp & Esc["Escorpiones<br/>/Escorpiones"] & Ara["Arañas<br/>/Aranas"] & PA & Hosp & Prev & CA["Centro de ayuda<br/>/CentroAyuda"] & CE["Centro educativo<br/>/CentroEducativo"]
    Menu -.-> Libro["Libro digital INS<br/>(externo)"] & Geo["Geovisor INS<br/>(externo)"]
    Serp --> Ficha["Ficha de especie<br/>/Serpientes/Detalle/{id}"]
    Esc --> FichaE["/Escorpiones/Detalle/{id}"]
    Ara --> FichaA["/Aranas/Detalle/{id}"]
    Ficha --> PA
    Ficha --> Hosp
    PA --> Hosp
    CA --> Glos["Glosario"] & FAQ["Preguntas frecuentes"] & Guia["Guía de reporte"]
    CE --> Art["Artículo<br/>/CentroEducativo/Articulo/{slug}"]
    CE --> Cues["Cuestionario<br/>/CentroEducativo/Cuestionario/{id}"]
    Cues -->|"POST con token"| Res["Resultado"]
```

## 3. Rutas

| Ruta | Método | Controlador | Acción | Vista | Historia |
|---|---|---|---|---|---|
| `/` | GET | `InicioController` | `Index` | `Inicio/Index`, `Shared/_Avisos` | HU-01, HU-13 |
| `/Serpientes?nivel=&q=` | GET | `SerpientesController` | `Index` | `Shared/_Catalogo` | HU-03 |
| `/Serpientes/Detalle/{id}` | GET | `SerpientesController` | `Detalle` | `Shared/_Ficha` | HU-04 |
| `/Escorpiones?nivel=&q=` | GET | `EscorpionesController` | `Index` | `Shared/_Catalogo` | HU-05 |
| `/Escorpiones/Detalle/{id}` | GET | `EscorpionesController` | `Detalle` | `Shared/_Ficha` | HU-05 |
| `/Aranas?nivel=&q=` | GET | `AranasController` | `Index` | `Shared/_Catalogo` | HU-06 |
| `/Aranas/Detalle/{id}` | GET | `AranasController` | `Detalle` | `Shared/_Ficha` | HU-06 |
| `/PrimerosAuxilios` | GET | `PrimerosAuxiliosController` | `Index` | `PrimerosAuxilios/Index` | HU-07 |
| `/Hospitales?departamento=&antiveneno=` | GET | `HospitalesController` | `Index` | `Hospitales/Index` | HU-08 |
| `/Prevencion` | GET | `PrevencionController` | `Index` | `Prevencion/Index` | HU-09 |
| `/CentroAyuda?pestana=glosario\|preguntas\|guia&q=` | GET | `CentroAyudaController` | `Index` | `CentroAyuda/Index` | HU-10 |
| `/CentroEducativo?pestana=articulos\|cuestionarios` | GET | `CentroEducativoController` | `Index` | `CentroEducativo/Index` | HU-11, HU-12 |
| `/CentroEducativo/Articulo/{slug}` | GET | `CentroEducativoController` | `Articulo` | `CentroEducativo/Articulo` | HU-11 |
| `/CentroEducativo/Cuestionario/{id}` | GET | `CentroEducativoController` | `Cuestionario` | `CentroEducativo/Cuestionario` | HU-12 |
| `/CentroEducativo/Cuestionario/{id}` | POST | `CentroEducativoController` | `Cuestionario` | `CentroEducativo/Resultado` | HU-12 |
| `/Error/{codigo}` | GET | `ErrorController` | `Codigo` | `Shared/NoEncontrado`, `Shared/Error` | HU-02 |

Comportamiento ante datos inválidos:

| Caso | Respuesta |
|---|---|
| Especie, artículo o cuestionario inexistente (`/Serpientes/Detalle/999`, `/Serpientes/Detalle/abc`) | 404 con la plantilla completa, el mensaje "No encontramos esa especie" (o ese artículo, o ese cuestionario) y los botones de emergencia |
| Ruta inexistente | 404 con "No encontramos esa página" y los botones de emergencia |
| Nivel de riesgo inválido o de otro grupo (`/Escorpiones?nivel=Z`, `?nivel=G1`) | Se ignora el filtro y se muestran todas las especies |
| Código de departamento mal formado (`/Hospitales?departamento=xx`) | Se ignora el filtro |
| Pestaña desconocida | Se muestra la primera pestaña |
| Cuestionario enviado sin token antifalsificación | 400 |
| Pregunta del cuestionario sin responder | Cuenta como incorrecta y se indica "Sin responder" |

## 4. Pantallas

### 4.1 Inicio (HU-01, HU-13)

Mensaje de atención inmediata, cuatro accesos rápidos (Primeros auxilios, Identificar serpientes, Hospitales, Prevención), avisos vigentes con nivel, fecha, departamento y fuente, y enlaces al libro digital y al geovisor del INS.

| Escritorio | Teléfono |
|---|---|
| ![Inicio en escritorio](capturas/escritorio-inicio.png) | ![Inicio en teléfono](capturas/movil-inicio.png) |

### 4.2 Catálogo de serpientes (HU-03)

Escala de niveles de riesgo G1 a G5, buscador sin tildes ni mayúsculas, filtro por nivel y tarjetas con nombres comunes, nombre científico, nivel y departamentos.

| Escritorio | Teléfono |
|---|---|
| ![Serpientes en escritorio](capturas/escritorio-serpientes.png) | ![Serpientes en teléfono](capturas/movil-serpientes.png) |

### 4.3 Ficha de especie (HU-04)

Pestañas General (veneno, tamaño, actividad, identificación, síntomas), Hábitat (departamentos, hábitat, comportamiento, alimentación) y Seguridad (qué hacer si la encuentra y antiveneno), con enlaces a primeros auxilios y hospitales.

![Ficha de especie](capturas/escritorio-ficha-especie.png)

### 4.4 Escorpiones y arañas (HU-05, HU-06)

Misma estructura del catálogo de serpientes con la escala Bajo, Moderado, Alto y Muy alto. Mientras la Dirección de Producción construye el catálogo, muestran el mensaje de catálogo vacío y conservan los filtros.

| Escorpiones | Arañas |
|---|---|
| ![Escorpiones](capturas/escritorio-escorpiones.png) | ![Arañas](capturas/escritorio-aranas.png) |

### 4.5 Primeros auxilios (HU-07)

Cuatro pasos, listas de lo que sí y lo que no se debe hacer, y síntomas de alarma locales y en todo el cuerpo.

| Escritorio | Teléfono |
|---|---|
| ![Primeros auxilios en escritorio](capturas/escritorio-primeros-auxilios.png) | ![Primeros auxilios en teléfono](capturas/movil-primeros-auxilios.png) |

### 4.6 Hospitales (HU-08)

Filtro por departamento y por disponibilidad de antiveneno, conteo de resultados y tarjetas con dirección, horario, nivel de atención y antivenenos. Los botones "Llamar" y "Cómo llegar" aparecen cuando el hospital tiene teléfono o coordenadas registrados.

| Escritorio | Teléfono |
|---|---|
| ![Hospitales en escritorio](capturas/escritorio-hospitales.png) | ![Hospitales en teléfono](capturas/movil-hospitales.png) |

### 4.7 Prevención (HU-09)

Medidas en el campo y zonas rurales y en el hogar, agrupadas, y el recordatorio de que las serpientes se defienden, no atacan.

![Prevención](capturas/escritorio-prevencion.png)

### 4.8 Centro de ayuda (HU-10)

| Glosario | Preguntas frecuentes | Guía de reporte |
|---|---|---|
| ![Glosario](capturas/escritorio-centro-ayuda.png) | ![Preguntas frecuentes](capturas/escritorio-preguntas-frecuentes.png) | ![Guía de reporte](capturas/escritorio-guia-reporte.png) |

### 4.9 Centro educativo, artículo y cuestionario (HU-11, HU-12)

| Centro educativo | Artículo | Cuestionario |
|---|---|---|
| ![Centro educativo](capturas/escritorio-centro-educativo.png) | ![Artículo](capturas/escritorio-articulo.png) | ![Cuestionario](capturas/escritorio-cuestionario.png) |

El cuestionario se responde en un solo formulario y se califica en el servidor. El resultado muestra el puntaje, la respuesta correcta y la explicación de cada pregunta.

### 4.10 Página no encontrada (HU-02)

![Página no encontrada](capturas/escritorio-no-encontrado.png)

## 5. Diferencias con el prototipo

| Prototipo (Base44) | Aplicativo .NET | Motivo |
|---|---|---|
| Indicadores, gráficos y mapa con datos de demostración en la portada | No se muestran | No se publican datos ficticios; llegan con datos reales en el plan 3 |
| Botón "Reportar incidente" | Fuera del plan 1 | El reporte con cuenta llega en el plan 2 |
| Notificaciones con tres avisos de ejemplo | Avisos vigentes con fecha de vigencia y fuente | Los ejemplos eran ficticios; la administración de avisos llega en el plan 4 |
| Glosario repetido en varias vistas | Glosario único de 23 términos | Evitar duplicados y contradicciones |
| Cifras sin fuente ("90 %", "más de 270 especies") | Retiradas | Todo dato debe tener fuente verificable |
| Avistamientos, fotos y catálogo del territorio de estudio | Fuera de la primera versión | Decisión del 3 de diciembre de 2026: pasan al OE3 |
