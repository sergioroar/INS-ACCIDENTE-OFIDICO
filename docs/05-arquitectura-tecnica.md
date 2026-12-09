# 05. Arquitectura técnica

| Campo | Valor |
|---|---|
| Documento | Arquitectura técnica del aplicativo de prevención y orientación ante el accidente ofídico |
| Alcance | Estado al cierre del plan 2 (consulta pública, cuentas, reporte y modo sin conexión). Se actualiza al cierre de cada plan |
| Normas de referencia | PETIC 2017-2023 del INS, págs. 30 a 32 (infraestructura), 31 y 62 (desarrollo en .NET, SQL Server, tres capas y MVC) |
| Diseño aprobado | `docs/superpowers/specs/2026-12-03-aplicativo-accidente-ofidico-net-design.md` |

## 1. Vista general

El aplicativo es una aplicación web ASP.NET Core MVC en .NET 10 LTS que genera las páginas en el servidor con vistas Razor. Usa SQL Server con Entity Framework Core 10 y sigue el esquema de tres capas que exige el PETIC. Las páginas son livianas y funcionan sin JavaScript; el JavaScript propio se limita a dos mejoras progresivas (`menu.js` y `pestanas.js`) y, en el plan 2, al modo sin conexión del formulario de reporte.

## 2. Capas y proyectos

```mermaid
flowchart TB
    subgraph Presentacion["Capa de presentación"]
        Web["INS.AccidenteOfidico.Web<br/>Controladores MVC, vistas Razor,<br/>wwwroot (CSS, JS, imágenes)"]
    end
    subgraph Negocio["Capa de lógica de negocio"]
        App["INS.AccidenteOfidico.Aplicacion<br/>Servicios, DTO, interfaces de repositorio,<br/>normalización de texto"]
    end
    subgraph AccesoDatos["Capa de acceso a datos"]
        Datos["INS.AccidenteOfidico.Datos<br/>DbContext, configuraciones, migraciones,<br/>repositorios, semilla"]
    end
    Dominio["INS.AccidenteOfidico.Dominio<br/>Entidades y enumeraciones"]
    BD[("SQL Server<br/>esquema dbo")]

    Web --> App
    Web -->|"solo registro de servicios<br/>en Program.cs"| Datos
    Datos --> App
    App --> Dominio
    Datos --> Dominio
    Datos --> BD
```

| Proyecto | Capa | Responsabilidad | Depende de |
|---|---|---|---|
| `INS.AccidenteOfidico.Web` | Presentación | Recibe la petición, llama un servicio y elige la vista. No contiene reglas de negocio ni consultas | Aplicacion; Datos solo para el registro de dependencias |
| `INS.AccidenteOfidico.Aplicacion` | Lógica de negocio | Filtros y búsquedas sin tildes, vigencia de avisos, calificación de cuestionarios, conversión de entidades en DTO. Define las interfaces de repositorio | Dominio |
| `INS.AccidenteOfidico.Datos` | Acceso a datos | Implementa los repositorios con EF Core, mapea las tablas, guarda las migraciones y carga la semilla | Aplicacion, Dominio |
| `INS.AccidenteOfidico.Dominio` | Transversal | Entidades y enumeraciones, sin dependencias externas | Ninguno |

La dependencia va de afuera hacia adentro: la capa de datos implementa interfaces que declara la capa de aplicación (`IEspecieRepositorio`, `IHospitalRepositorio`, `IContenidoRepositorio`, `IAyudaRepositorio`, `IAvisoRepositorio` y, desde el plan 2, `IRepositorioCuentas`, `IReporteRepositorio`, `IGeografiaRepositorio`). Así la lógica de negocio se prueba con repositorios falsos y sin base de datos.

### 2.1 Componentes del plan 1

| Función | Controlador | Servicio | Repositorio |
|---|---|---|---|
| Inicio y avisos | `InicioController` | `IAvisoService` | `AvisoRepositorio` |
| Catálogos de serpientes, escorpiones y arañas | `SerpientesController`, `EscorpionesController`, `AranasController` (base `CatalogoControllerBase`) | `ICatalogoService` | `EspecieRepositorio` |
| Primeros auxilios y prevención | `PrimerosAuxiliosController`, `PrevencionController` | `IContenidoService` | `ContenidoRepositorio` |
| Hospitales | `HospitalesController` | `IHospitalService` | `HospitalRepositorio` |
| Centro de ayuda y centro educativo | `CentroAyudaController`, `CentroEducativoController` | `IAyudaService`, `IContenidoService` | `AyudaRepositorio` |
| Errores 404 y 500 | `ErrorController` | Ninguno | Ninguno |

### 2.2 Componentes del plan 2

| Función | Controlador | Servicio | Repositorio |
|---|---|---|---|
| Registro, ingreso y salida | `CuentaController` (con `UserManager` y `SignInManager` de Identity) | `ICuentaService` | `RepositorioCuentas` (cuenta y consentimiento en una transacción) |
| Política de datos | `PoliticaDatosController` | Ninguno | Ninguno |
| Formulario, confirmación y Mis reportes | `ReportesController` | `IReporteService`, `IGeografiaService` | `ReporteRepositorio`, `GeografiaRepositorio` |
| Listas para el formulario | `Api/GeografiaApiController` | `IGeografiaService` | `GeografiaRepositorio` |
| Sincronización desde el teléfono | `Api/ReportesApiController` | `IReporteService` | `ReporteRepositorio` |
| Página sin conexión | `SinConexionController` | Ninguno | Ninguno |

Reglas en la capa de aplicación: `CuentaService` (celular, confirmación, aceptación de la política), `ValidadorReporte` (obligatorios, fechas en hora de Bogotá con `FechaBogota`, municipio del departamento, edad, coordenadas dentro de Colombia, hospital, detalle por tipo de animal, largos) y `ReporteService` (idempotencia por `IdCliente`).

En el navegador: `wwwroot/sw.js` (service worker), `wwwroot/js/registro-sw.js` y `wwwroot/js/reporte.js` (formulario, cola de pendientes en IndexedDB y sincronización).

```mermaid
sequenceDiagram
    participant T as Teléfono (reporte.js)
    participant I as IndexedDB
    participant S as Servidor
    T->>S: POST /api/reportes/sincronizar (cabecera RequestVerificationToken)
    alt sin señal o falla la red
        T->>I: guarda { idCliente, datos, estado: pendiente }
        Note over T: "Pendiente de envío"
        T-->>T: evento online, nueva página o "Enviar ahora"
        T->>S: GET /api/antifalsificacion
        T->>S: POST /api/reportes/sincronizar
    end
    S->>S: ¿existe IdCliente? → 200 con el mismo número
    S->>S: valida y guarda → 201 { numero, estado: Recibido }
    S-->>T: 400 errores por campo · 401 sesión vencida
    T->>I: quita lo enviado; marca rechazado el 400
```

## 3. Despliegue

```mermaid
flowchart LR
    Usuario["Teléfono o computador<br/>del usuario"] -->|"HTTPS 443"| FW["Firewall Palo Alto<br/>del INS"]
    FW -->|"HTTPS"| IIS["Windows Server<br/>IIS + ASP.NET Core Hosting Bundle 10<br/>INS.AccidenteOfidico.Web"]
    IIS -->|"TDS 1433<br/>red interna"| SQL[("Clúster SQL Server<br/>del INS<br/>base AccidenteOfidico")]
    IIS -.->|"Plan 5: Serilog"| Logs["Archivo de registro y<br/>visor de eventos de Windows"]
```

| Elemento | Especificación |
|---|---|
| Servidor de aplicaciones | Windows Server con IIS y el ASP.NET Core Hosting Bundle 10, modelo de hospedaje en proceso |
| Base de datos | Clúster SQL Server del INS; base `AccidenteOfidico`, esquema `dbo` |
| Publicación | A internet a través del firewall Palo Alto del INS, con certificado TLS institucional |
| Ambientes | Desarrollo, pruebas y producción |
| Recursos externos | Ninguno en tiempo de ejecución: CSS, JavaScript e imágenes se sirven desde el mismo servidor (RNF-14). Los únicos enlaces externos son el libro digital y el geovisor del INS, que se abren en otra pestaña |

### 3.1 Instalación de la base de datos

Hay dos formas equivalentes; la OTIC elige según sus procedimientos:

1. **Script SQL.** Ejecutar `docs/sql/esquema-aplicativo.sql` con `sqlcmd` o SQL Server Management Studio. El script es idempotente: aplica solo las migraciones que falten. Luego cargar la semilla con la opción 2 o con el procedimiento que se entrega en el documento 07.
2. **Desde el aplicativo publicado.** En el servidor, con la cadena de conexión configurada:

   ```
   dotnet INS.AccidenteOfidico.Web.dll --inicializar-bd
   ```

   Aplica las migraciones pendientes, carga la semilla de la carpeta `Semilla` (solo en tablas vacías) y termina sin levantar el sitio. Es el mismo procedimiento que usan las pruebas de integración y el flujo de capturas de pantalla en CI.

## 4. Configuración por ambiente

| Clave | Desarrollo | Pruebas | Producción | Dónde se define |
|---|---|---|---|---|
| `ConnectionStrings:Aplicativo` | SQL Server local | Base de pruebas | Base de producción | Variable de entorno `ConnectionStrings__Aplicativo` o el almacén de secretos que defina la OTIC. Nunca en `appsettings.json` |
| `ASPNETCORE_ENVIRONMENT` | `Development` | `Staging` | `Production` | Variable de entorno del grupo de aplicaciones de IIS |
| `Semilla:Ruta` | Opcional | Opcional | Opcional | Por defecto, la carpeta `Semilla` junto al ejecutable |

En `Development` se muestran los errores detallados. En los demás ambientes se usa `/Error` y HSTS. Las páginas 404 conservan la plantilla con los botones de emergencia.

## 5. Decisiones de arquitectura

### ADR-01. ASP.NET Core MVC con vistas Razor

- **Contexto.** El PETIC fija .NET, SQL Server, tres capas y MVC. Los usuarios están en veredas con conexión lenta y teléfonos de gama baja.
- **Decisión.** ASP.NET Core MVC con páginas generadas en el servidor (enfoque 1 del diseño, elegido el 3 de diciembre de 2026).
- **Alternativas descartadas.** Blazor WebAssembly: primera descarga de varios megas y se aparta del MVC. React: introduce JavaScript como segundo lenguaje principal, que la OTIC no usa.
- **Consecuencias.** La OTIC lo mantiene con lo que ya sabe. El modo sin conexión del plan 2 cubre el formulario de reporte y el contenido de consulta guardado, no toda la aplicación.

### ADR-02. Entity Framework Core con migraciones generadas en CI

- **Contexto.** Hay que entregar a la OTIC un esquema versionado y un script SQL. La red de desarrollo no tiene acceso a NuGet.
- **Decisión.** EF Core 10 con migraciones en `Datos/Migraciones`. El flujo `.github/workflows/migracion.yml` genera cada migración y regenera el script idempotente `docs/sql/esquema-aplicativo.sql` cuando un commit lleva `[migracion:Nombre]`.
- **Consecuencias.** El esquema y el script siempre coinciden con el código. Cualquier máquina de la OTIC con el SDK puede generar migraciones con el comando estándar `dotnet ef migrations add`.

### ADR-03. Semilla en archivos JSON y CSV versionados

- **Contexto.** El contenido inicial viene del prototipo y debe validarlo la Dirección de Producción con el Grupo de Investigación de Animales Venenosos.
- **Decisión.** Archivos en `Datos/Semilla` (DIVIPOLA en CSV; especies, hospitales y contenidos en JSON), cargados por `CargadorSemilla` solo en tablas vacías. Todo el contenido entra con `PendienteValidacion = 1`.
- **Consecuencias.** Los cambios al contenido inicial se revisan en el repositorio. Después del despliegue, el contenido se administra desde la aplicación (plan 4) y la semilla no lo sobrescribe.

### ADR-04. Contenido de páginas fijas en JSON dentro de la base

- **Contexto.** Primeros auxilios, prevención y la guía de reporte tienen estructura fija (pasos, listas, grupos) pero texto que cambia.
- **Decisión.** Tabla `ContenidoPagina` con una clave y un JSON por página; `ContenidoService` lo convierte en DTO tipados.
- **Consecuencias.** Evita seis tablas sin valor de consulta. El editor del plan 4 debe validar el JSON contra la misma estructura antes de guardarlo.

### ADR-05. Sin CDN ni recursos externos

- **Contexto.** El aplicativo se aloja en el datacenter del INS y debe funcionar aunque un tercero falle o lo bloquee el firewall.
- **Decisión.** Ningún CSS, JavaScript, fuente o imagen se carga desde otro dominio. Poppins, los logos y las ilustraciones se sirven desde `wwwroot` (ADR-14). Una prueba de integración recorre todas las rutas públicas y falla si encuentra un recurso externo.
- **Consecuencias.** Las librerías de terceros, como Leaflet para el mapa del plan 3, se copian en `wwwroot/lib`.

### ADR-06. Cultura es-CO y texto sin entidades

- **Contexto.** Todo el texto es en español de Colombia; fechas y números deben seguir la convención local.
- **Decisión.** `RequestLocalization` con `es-CO` como única cultura, `<html lang="es-CO">` y codificador HTML con todos los rangos Unicode, para que las tildes y eñes se escriban tal cual (los caracteres peligrosos `<`, `>`, `&` y comillas se siguen codificando).
- **Consecuencias.** Las URL que llevan números (coordenadas en "Cómo llegar") se arman con cultura invariante; hay una prueba unitaria para eso.

### ADR-07. Búsqueda sin tildes en la capa de aplicación

- **Contexto.** Quien busca "arana" o "mapana" espera encontrar "Araña" y "Mapaná". La intercalación de SQL Server varía entre servidores.
- **Decisión.** Los catálogos son pequeños (decenas de registros): el repositorio trae el grupo y `NormalizadorTexto.ParaBusqueda` compara en memoria.
- **Consecuencias.** El resultado no depende de la intercalación de la base. Si un catálogo creciera a miles de registros, habría que pasar a una columna normalizada e indexada.

### ADR-08. Protección CSRF global

- **Decisión.** `AutoValidateAntiforgeryTokenAttribute` como filtro global: todo POST exige el token antifalsificación (RNF-09). Los formularios lo incluyen con el tag helper `form`; la API de sincronización lo recibe en la cabecera `RequestVerificationToken`.
- **Consecuencia descubierta en el plan 2.** `UseStatusCodePagesWithReExecute` re-ejecuta la petición con su método original, así que un POST que terminaba en 404 llegaba a `/Error/404` como POST sin token y se volvía 400. `ErrorController` lleva `[IgnoreAntiforgeryToken]` (no cambia nada) y la API desactiva las páginas de estado en sus 401 y 403.

### ADR-09. Cuentas con ASP.NET Core Identity y sesión de 30 días

- **Contexto.** Quien reporta vive en veredas sin señal estable y sincroniza cuando vuelve la conexión; no puede volver a ingresar sin internet. El PETIC exige contraseñas cifradas, mínimo 10 caracteres y bloqueo.
- **Decisión.** Identity con llave entera y el celular como usuario. Contraseña de 10 caracteres sin reglas de composición, más una lista de contraseñas genéricas (`ValidadorContrasenaGenerica`). Bloqueo de 15 minutos tras 5 fallos. Cookie `HttpOnly`, `SameSite=Lax`, `Secure` fuera de `Development`, con 30 días deslizantes. Las rutas `/api` responden 401 en vez de redirigir.
- **Consecuencias.** Se acorta la sesión en el plan 5 si la OTIC lo exige; los pendientes esperan al siguiente ingreso. Nombre y celular se cifran en el plan 5 (RNF-07).

### ADR-10. Aplicación instalable con service worker propio

- **Contexto.** En el campo no hay señal, pero primeros auxilios y los números de emergencia tienen que estar a mano.
- **Decisión.** Manifiesto y `sw.js` escrito a mano, sin librerías. Precarga Inicio, Primeros auxilios, Prevención, Serpientes, `/SinConexion` y los estáticos. Navegación: red primero, luego copia guardada, luego `/SinConexion`. Estáticos: caché primero. Nunca guarda `/api`, `/Cuenta` ni `/Reportes`. `/sw.js` se sirve con `Cache-Control: no-cache` y la caché lleva la constante `VERSION`.
- **Consecuencias.** Al publicar cambios de CSS o JavaScript hay que subir `VERSION` para que los teléfonos renueven la copia. El formulario de reporte no se guarda (es privado): se puede enviar sin señal uno ya abierto, pero no abrirlo sin señal.

### ADR-11. Reportes idempotentes con identificador del cliente

- **Contexto.** Un reporte guardado sin señal puede enviarse dos veces (reintento, dos pestañas, evento `online` y botón a la vez).
- **Decisión.** El teléfono genera un GUID (`IdCliente`) por reporte. El servidor busca primero ese GUID y, si es de la misma persona, devuelve el mismo número con 200. Una carrera que viola el índice único se captura (errores 2601 y 2627 de SQL Server) y se resuelve igual. Si el GUID es de otra persona, responde un error general que no revela nada.
- **Consecuencias.** Hay una prueba de integración con dos envíos en paralelo contra SQL Server real.

### ADR-12. Mapa del formulario en el plan 3

- **Contexto.** Marcar el punto en un mapa necesita teselas. Las de OpenStreetMap son un servicio externo (choca con ADR-05) y su política de uso no admite tráfico de una aplicación institucional.
- **Decisión.** En el plan 2 el formulario guarda las coordenadas del GPS con su precisión. El mapa llega en el plan 3, con Leaflet copiado en `wwwroot/lib` y un servidor de teselas de la OTIC, el mismo que usará el mapa de inicio.
- **Consecuencias.** Sin GPS, el reporte queda con departamento y municipio, que es la unidad que usan el tablero y el mapa (nunca un punto exacto).

### ADR-13. Formularios leídos con cultura invariante

- **Contexto.** Con `es-CO`, el punto es separador de miles: la latitud `6.8812` se leería como 68812.
- **Decisión.** `FormularioInvarianteFactory` reemplaza al proveedor de valores de formulario y lee con cultura invariante, como ya se leen la URL y el JSON. Las vistas escriben los decimales con cultura invariante.
- **Consecuencias.** La interfaz sigue en `es-CO`; solo cambia cómo se leen los datos enviados.

### ADR-14. Marca INS servida desde el aplicativo

- **Contexto.** El manual de identidad visual del INS (v07) fija la tipografía Poppins y los colores institucionales; la Resolución 1519 de 2020 exige las barras GOV.CO y WCAG 2.1 AA; la Ley 2345 de 2023 prohíbe logos propios de programas.
- **Decisión.** Poppins 400, 500, 600 y 700 en WOFF2 (`@fontsource/poppins` 5.3.1, SIL OFL) en `wwwroot/fonts`; logos del INS extraídos en vectores del manual; logo GOV.CO descargado una sola vez por `.github/workflows/recursos.yml`. El azul `#223A7B` es el color de fondo de la cabecera y los botones porque el verde `#2FB4A8` y el amarillo `#FEC707` no alcanzan contraste AA con texto blanco (2,56:1 y 1,57:1). El ícono instalable es el isotipo del INS.
- **Consecuencias.** La fuente suma unos 8 kB por peso (31 kB los cuatro) y queda en la caché del service worker. Un cambio del manual se aplica en las variables de `sitio.css`.

### ADR-15. Ilustraciones del libro del INS sin alterar

- **Contexto.** INS (2024), *Mordeduras, venenos y serpientes venenosas de Colombia*, está bajo CC BY-NC-ND 4.0: permite reproducir con atribución y sin fines comerciales, pero no obras derivadas.
- **Decisión.** De cada figura solo se toma la cabeza de la especie (recorte) y se cambia el tamaño a WebP de 400 y 800 px en `wwwroot/img/especies`; no se retoca el trazo. La semilla guarda `Imagen` y `CreditoImagen` por especie, y la tarjeta y la ficha muestran el crédito con el enlace a la licencia. La fotografía de *M. mipartitus* solo existe pequeña en el libro y no se amplía. Las imágenes de 400 px entran a la precarga del service worker.
- **Consecuencias.** Una especie nueva necesita su figura del libro (u otra con licencia compatible), sus dos tamaños y su crédito en `serpientes.json`; `SemillaTests.Imagenes_de_la_semilla_existen_en_wwwroot` falla si falta el archivo o el crédito.

## 6. Calidad e integración continua

| Control | Herramienta | Dónde |
|---|---|---|
| Compilación sin advertencias | `TreatWarningsAsErrors` y analizadores de .NET y xUnit | `Directory.Build.props` |
| Pruebas unitarias | xUnit sobre la capa de aplicación con repositorios falsos | `tests/INS.AccidenteOfidico.Pruebas.Unitarias` |
| Pruebas de integración | xUnit, `WebApplicationFactory` y SQL Server 2022 en contenedor (Testcontainers), con lectura del HTML con AngleSharp | `tests/INS.AccidenteOfidico.Pruebas.Integracion` |
| Cobertura de la capa de aplicación ≥ 80 % (RNF-15) | coverlet y `herramientas/cobertura.py`, que combina unitarias e integración y falla bajo el umbral | `.github/workflows/ci.yml` |
| Migraciones y script SQL | `dotnet ef` | `.github/workflows/migracion.yml` |
| Capturas de pantalla | Aplicativo publicado contra SQL Server real y Playwright | `.github/workflows/capturas.yml` |
| Pruebas de JavaScript (RNF-16) | `node --test` sobre `formularioAObjeto` y `procesarCola` de `reporte.js` | `tests/js`, `.github/workflows/e2e.yml` |
| Accesibilidad (Resolución 1519 de 2020, Anexo 1) | axe (`@axe-core/playwright`) con WCAG 2.1 AA, sin desborde a 360 px, cabecera en una fila y objetivos táctiles de 44 px | `tests/e2e/accesibilidad.spec.mjs` |
| Auditoría de pantallas | Lighthouse y medidas de axe por página, con `[auditoria]` | `.github/workflows/auditoria.yml`, `docs/auditoria` |
| Prueba de extremo a extremo sin conexión | Playwright con Chromium 360 × 780 contra el aplicativo publicado: consulta sin señal, registro, reporte guardado en el teléfono, sincronización. Con `[capturas]` sube las capturas con sesión a `docs/capturas` | `tests/e2e`, `.github/workflows/e2e.yml` |

## 7. Paquetes de terceros

Versiones fijadas en `Directory.Packages.props` (gestión central de paquetes).

| Paquete | Versión | Licencia | Uso |
|---|---|---|---|
| .NET SDK y ASP.NET Core | 10.0 (`global.json`: 10.0.100 o superior en la banda) | MIT | Plataforma |
| Microsoft.EntityFrameworkCore.SqlServer | 10.0.15 | MIT | Acceso a SQL Server |
| Microsoft.EntityFrameworkCore.Design | 10.0.15 | MIT | Generación de migraciones (solo diseño, no se publica) |
| Microsoft.AspNetCore.Identity.EntityFrameworkCore | 10.0.15 | MIT | Cuentas, contraseñas y bloqueo |
| Microsoft.AspNetCore.Mvc.Testing | 10.0.15 | MIT | Pruebas de integración |
| Microsoft.NET.Test.Sdk | 18.12.0 | MIT | Ejecución de pruebas |
| xunit | 2.9.3 | Apache-2.0 | Marco de pruebas |
| xunit.runner.visualstudio | 4.0.1 | Apache-2.0 | Ejecutor de pruebas |
| coverlet.collector | 6.0.4 | MIT | Cobertura |
| Testcontainers.MsSql | 4.17.0 | MIT | SQL Server en contenedor para pruebas |
| AngleSharp | 1.11.0 | MIT | Lectura del HTML en pruebas |
| @playwright/test (npm, `tests/e2e`) | 1.65.2 | Apache-2.0 | Prueba de extremo a extremo |
| @axe-core/playwright (npm, `tests/e2e`) | 4.14.1 | MPL-2.0 | Accesibilidad en las pruebas e2e |
| Poppins (`@fontsource/poppins`, copiada en `wwwroot/fonts`) | 5.3.1 | SIL OFL 1.1 | Tipografía institucional del INS |

Solo la plataforma, Microsoft.EntityFrameworkCore.SqlServer y Microsoft.AspNetCore.Identity.EntityFrameworkCore llegan al servidor de producción; los demás son de diseño o de prueba.
