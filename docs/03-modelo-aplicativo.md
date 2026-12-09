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
3. **Pensado para el teléfono.** Diseño desde 360 px de ancho, botones y enlaces de al menos 44 px de alto y ningún recurso externo (RNF-13, RNF-14). En el teléfono, logo, cuenta y menú van en una fila, con el nombre del aplicativo como subtítulo debajo, y la franja de emergencias en una línea. Desde 1280 px el ancho útil pasa de 72 a 80rem para que las 12 entradas del menú quepan en una fila.
4. **Contenido en validación visible.** Toda página con contenido aún no validado por la Dirección de Producción muestra la nota "Contenido en validación por el INS." (HU-14).
6. **Marca INS y GOV.CO.** Barra superior e inferior GOV.CO en todas las páginas (Resolución 1519 de 2020, Anexo 2), cabecera azul `#223A7B` con el logo del INS en negativo, tipografía Poppins servida desde el aplicativo y pie con los datos de contacto del INS. Colores del manual de identidad visual v07: azul `#223A7B`, verde `#2FB4A8` (solo acento), amarillo `#FEC707` (solo foco sobre fondos oscuros) y rojo `#D60F26` (emergencias). Por la Ley 2345 de 2023 el aplicativo no tiene logo propio: el ícono instalable es el isotipo del INS.
7. **Accesibilidad verificada.** Cada cambio pasa axe (WCAG 2.1 AA, Resolución 1519 de 2020, Anexo 1) sin errores y sin desborde a 360 px en las pruebas e2e.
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
    Menu --> Rep["Reportar incidente<br/>/Reportes/Nuevo"]
    Rep -.->|"sin sesión"| Ing["Ingresar<br/>/Cuenta/Ingreso"]
    Ing <--> Reg["Crear cuenta<br/>/Cuenta/Registro"]
    Reg --> Pol["Política de datos<br/>/PoliticaDatos"]
    Reg --> Rep
    Rep -->|"con señal"| Rec["Reporte recibido<br/>/Reportes/Recibido/{n}"]
    Rep -->|"sin señal"| Tel["Guardado en el teléfono<br/>Pendiente de envío"]
    Tel -->|"vuelve la señal"| API["POST /api/reportes/sincronizar"]
    Rec --> Mis["Mis reportes<br/>/Reportes"]
    API --> Mis
    SW["Service worker"] -.->|"página no guardada y sin señal"| Sin["Sin conexión<br/>/SinConexion"]
```

La cabecera muestra "Ingresar" sin sesión, y "Mis reportes" y "Salir" con sesión.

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
| `/Cuenta/Registro` | GET, POST | `CuentaController` | `Registro` | `Cuenta/Registro` | HU-16 |
| `/Cuenta/Ingreso?returnUrl=` | GET, POST | `CuentaController` | `Ingreso` | `Cuenta/Ingreso` | HU-17 |
| `/Cuenta/Salir` | POST | `CuentaController` | `Salir` | Redirige a `/` | HU-17 |
| `/PoliticaDatos` | GET | `PoliticaDatosController` | `Index` | `PoliticaDatos/Index` | HU-16, RNF-08 |
| `/Reportes/Nuevo?tipo=&departamento=` | GET | `ReportesController` (con sesión) | `Nuevo` | `Reportes/Nuevo` | HU-18 a HU-20 |
| `/Reportes/Nuevo` | POST | `ReportesController` (con sesión) | `Nuevo` | Redirige a `/Reportes/Recibido/{n}` | HU-18, HU-19 |
| `/Reportes/Recibido/{numero}` | GET | `ReportesController` (con sesión) | `Recibido` | `Reportes/Recibido` | HU-18 |
| `/Reportes` | GET | `ReportesController` (con sesión) | `Index` | `Reportes/Index` | HU-21, HU-22 |
| `/SinConexion` | GET | `SinConexionController` | `Index` | `SinConexion/Index` | HU-15 |
| `/api/geografia/municipios/{departamento}` | GET | `GeografiaApiController` | `Municipios` | JSON `[{ codigo, nombre }]` | HU-19 |
| `/api/geografia/hospitales/{departamento}` | GET | `GeografiaApiController` | `Hospitales` | JSON `[{ id, nombre, municipio }]` | HU-19 |
| `/api/antifalsificacion` | GET | `ReportesApiController` (con sesión) | `Token` | JSON `{ token }` | HU-21 |
| `/api/reportes/sincronizar` | POST | `ReportesApiController` (con sesión, cabecera `RequestVerificationToken`) | `Sincronizar` | JSON `{ numero, estado }` | HU-21 |
| `/manifest.webmanifest`, `/sw.js` | GET | Archivos estáticos | | | HU-15 |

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
| POST a una ruta inexistente | 404 con la plantilla completa (la página de error no exige token) |
| Registro con celular ya registrado | "No pudimos crear la cuenta con ese celular. Si ya tienes una, ingresa." sin datos de la otra cuenta |
| Cinco contraseñas fallidas | La cuenta se bloquea 15 minutos: "Tu cuenta está bloqueada por 15 minutos…" |
| `returnUrl` hacia otro sitio | Se ignora y se va a `/Reportes/Nuevo` |
| Reporte de otra persona (`/Reportes/Recibido/{n}`) | 404 |
| Reporte inválido (municipio de otro departamento, fecha futura o de hace más de un año, ubicación fuera de Colombia) | Se vuelve a mostrar el formulario con el mensaje en el campo |
| Sincronización: reporte nuevo, repetido, inválido, sin sesión, sin token | 201, 200 con el mismo número, 400 con errores por campo, 401 (no redirige), 400 |

## 4. Pantallas

### 4.1 Inicio (HU-01, HU-13)

Mensaje de atención inmediata, cuatro accesos rápidos (Primeros auxilios, Identificar serpientes, Hospitales, Prevención), el botón "Reportar un incidente", avisos vigentes con nivel, fecha, departamento y fuente, y enlaces al libro digital y al geovisor del INS.

| Escritorio | Teléfono |
|---|---|
| ![Inicio en escritorio](capturas/escritorio-inicio.png) | ![Inicio en teléfono](capturas/movil-inicio.png) |

### 4.2 Catálogo de serpientes (HU-03)

Escala de niveles de riesgo G1 a G5, buscador sin tildes ni mayúsculas, filtro por nivel y tarjetas con la ilustración de la especie, nombres comunes, nombre científico, nivel y departamentos. Las ilustraciones de cabeza son de Óscar A. Ramírez Ruiz y la fotografía de *M. mipartitus* es del mismo libro: INS (2024), *Mordeduras, venenos y serpientes venenosas de Colombia*, CC BY-NC-ND 4.0. Se muestran sin alterar (solo recorte y tamaño), con el crédito debajo.

| Escritorio | Teléfono |
|---|---|
| ![Serpientes en escritorio](capturas/escritorio-serpientes.png) | ![Serpientes en teléfono](capturas/movil-serpientes.png) |

### 4.3 Ficha de especie (HU-04)

Ilustración de la especie con su crédito y enlace a la licencia, y pestañas General (veneno, tamaño, actividad, identificación, síntomas), Hábitat (departamentos, hábitat, comportamiento, alimentación) y Seguridad (qué hacer si la encuentra y antiveneno), con enlaces a primeros auxilios y hospitales.

![Ficha de especie](capturas/escritorio-ficha-especie.png)

### 4.4 Escorpiones y arañas (HU-05, HU-06)

Misma estructura del catálogo de serpientes con la escala Bajo, Moderado, Alto y Muy alto. Mientras la Dirección de Producción construye el catálogo, muestran el mensaje de catálogo en construcción, sin filtros. Una búsqueda sin resultados en cualquier catálogo sí conserva el filtro para corregirla.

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

### 4.11 Crear cuenta e ingresar (HU-16, HU-17)

El celular es el usuario. La contraseña pide al menos 10 caracteres y sugiere una frase corta. La casilla de la política de datos es obligatoria y enlaza a la política en la misma pestaña.

| Escritorio | Teléfono |
|---|---|
| ![Crear cuenta en escritorio](capturas/escritorio-registro.png) | ![Crear cuenta en teléfono](capturas/movil-registro.png) |

![Ingresar](capturas/escritorio-ingreso.png)

### 4.12 Política de tratamiento de datos (RNF-08)

Borrador para revisión de la Oficina Asesora Jurídica, versión 1.0. El texto es el mismo de `docs/09-politica-tratamiento-datos.md`.

![Política de datos](capturas/escritorio-politica-datos.png)

### 4.13 Reportar incidente (HU-18 a HU-21)

Un indicador con cuatro partes (Animal, Lugar, Gravedad, Persona) lleva a cada sección. Primero el tipo de animal; según la respuesta aparecen solo las preguntas de ese animal. Departamento, municipio y hospital se filtran entre sí. Sin JavaScript, los botones "Mostrar preguntas de este animal" y "Cargar municipios" recargan la página con lo ya escrito. Con JavaScript esos botones se ocultan, las listas se llenan desde la API y aparece "Usar mi ubicación". La sección de la persona afectada es opcional y se pliega cuando está vacía; sin JavaScript llega abierta. Si al enviar no hay señal, el reporte queda guardado en el teléfono con el estado "Pendiente de envío".

![Reportar incidente en teléfono](capturas/movil-nuevo-reporte.png)

### 4.14 Reporte recibido (HU-18)

Número del reporte, estado "Recibido", el recordatorio de que el reporte no reemplaza la atención médica y los botones de emergencia.

![Reporte recibido en teléfono](capturas/movil-recibido.png)

### 4.15 Mis reportes (HU-21, HU-22)

Los reportes enviados, del más reciente al más antiguo, con su estado. Sin reportes, un mensaje y el botón "Reportar un incidente". Arriba, los guardados en el teléfono que todavía no se envían, con el botón "Enviar ahora".

![Mis reportes con un reporte pendiente](capturas/movil-mis-reportes-pendiente.png)

### 4.16 Sin conexión (HU-15)

El aplicativo se puede instalar en el teléfono. Sin señal se ven Inicio, Primeros auxilios, Prevención, Serpientes y las páginas ya visitadas. Las demás muestran esta página, con los botones de emergencia, que llaman aunque no haya internet.

![Sin conexión en teléfono](capturas/movil-sin-conexion.png)

## 5. Diferencias con el prototipo

| Prototipo (Base44) | Aplicativo .NET | Motivo |
|---|---|---|
| Indicadores, gráficos y mapa con datos de demostración en la portada | No se muestran | No se publican datos ficticios; llegan con datos reales en el plan 3 |
| Botón "Reportar incidente" | Formulario con cuenta, campos por tipo de animal y envío sin conexión (plan 2) | El reporte necesita un responsable y un consentimiento registrado |
| Mapa para marcar el lugar del incidente | GPS en el plan 2; mapa en el plan 3 | Las teselas de OpenStreetMap son un servicio externo; el plan 3 usa un servidor de teselas de la OTIC |
| Notificaciones con tres avisos de ejemplo | Avisos vigentes con fecha de vigencia y fuente | Los ejemplos eran ficticios; la administración de avisos llega en el plan 4 |
| Glosario repetido en varias vistas | Glosario único de 23 términos | Evitar duplicados y contradicciones |
| Cifras sin fuente ("90 %", "más de 270 especies") | Retiradas | Todo dato debe tener fuente verificable |
| Avistamientos, fotos y catálogo del territorio de estudio | Fuera de la primera versión | Decisión del 3 de diciembre de 2026: pasan al OE3 |
