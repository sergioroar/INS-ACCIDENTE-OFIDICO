# Plan 2: cuentas, reporte e instalación en el teléfono

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Objetivo:** que una persona de la comunidad cree su cuenta aceptando la política de datos, reporte un incidente con un animal ponzoñoso desde el teléfono, aunque no tenga señal, y vea el estado de sus reportes; y que el aplicativo se pueda instalar y consultar sin conexión.

**Arquitectura:** ASP.NET Core Identity sobre el mismo `AplicativoDbContext` (pasa a `IdentityDbContext`). El reporte se valida y registra en la capa de aplicación (`ReporteService`), con idempotencia por `IdCliente`. El formulario funciona sin JavaScript; el JavaScript propio agrega municipios filtrados, GPS, borrador sin conexión y sincronización. Un service worker guarda las páginas de consulta.

**Tecnología:** lo del plan 1 más `Microsoft.AspNetCore.Identity.EntityFrameworkCore` 10.0.15. JavaScript plano sin marcos. Pruebas de JavaScript con `node --test` (sin dependencias) y una prueba de extremo a extremo con `@playwright/test` en un flujo de CI aparte.

**Diseño:** `docs/superpowers/specs/2026-12-03-aplicativo-accidente-ofidico-net-design.md` (secciones 5.3, 5.4, 6.2, 7 y 13)
**Historias:** HU-15 a HU-22 de `docs/02-especificacion-requerimientos.md`
**Rama:** `plan-2-cuentas-reporte`, creada desde `plan-1-fundamentos` (PR #1 abierto contra `main`).

## Restricciones globales

- Todas las del plan 1 (net10.0, Nullable, TreatWarningsAsErrors, español de Colombia, sin CDN, botones de emergencia en toda página, commits en español con prefijo convencional).
- Contraseña de al menos 10 caracteres, sin exigir mayúsculas, dígitos ni símbolos, y rechazada si está en la lista de contraseñas genéricas o contiene el celular (RNF-04). Bloqueo de 15 minutos tras 5 intentos fallidos (RNF-05).
- Celular colombiano: 10 dígitos que empiezan por 3. Es el nombre de usuario.
- Aceptación de la política registrada con versión, fecha UTC e IP (RNF-08). Versión vigente de la política: `"1.0"`.
- Todo POST con token antifalsificación, también la API de sincronización (cabecera `RequestVerificationToken`).
- El aplicativo no notifica al Sivigila (RNF-18). Ningún texto dice "notificar" ni "vigilancia" para describir el reporte; se usa "reportar".
- Migraciones solo por CI con el marcador `[migracion:Nombre]` en el mensaje del commit. El commit del bot no dispara el CI: después de él va un commit propio.
- Cifrado de nombre y celular en la base (RNF-07) queda para el plan 5. En este plan se guardan en claro, solo visibles para su dueño.
- Fuera de este plan: avistamientos, fotografías y catálogo del territorio (OE3); selección del punto en un mapa (plan 3, junto con el mapa de inicio, cuando la OTIC defina el servidor de teselas); bandeja y verificación (plan 3).

## Foco de revisión

1. **Reporte enviado dos veces.** El teléfono reintenta la sincronización tras un corte; el mismo `IdCliente` debe quedar registrado una sola vez y la segunda respuesta debe devolver el mismo número de reporte. Prueba en las tareas 3 y 5.
2. **Municipio de otro departamento.** Un formulario manipulado con departamento 68 y municipio 05001 debe rechazarse con un mensaje en el campo municipio, no guardarse. Prueba en la tarea 3.
3. **Fecha futura y zona horaria.** A las 11 p. m. en Bogotá ya es el día siguiente en UTC; un incidente "de hoy" no puede rechazarse por fecha futura. La fecha se compara con el día actual en `America/Bogota`. Prueba en la tarea 3.
4. **Celular ya registrado.** El mensaje no revela si la cuenta existe con otro nombre ni ningún dato de ella, y el tiempo de respuesta no cambia de forma apreciable. Prueba en la tarea 2.
5. **Sin conexión en una página nunca visitada.** Debe abrirse la página "Sin conexión" con los dos botones de emergencia, no la página de error del navegador. Prueba en la tarea 6 (prueba de extremo a extremo).

---

## Estructura de archivos

```
src/INS.AccidenteOfidico.Dominio/
  Reporte.cs                 Reporte, ReporteSerpiente, ReporteEscorpion, ReporteArana, ReporteOtro
  ConsentimientoDatos.cs
  EnumeracionesReporte.cs    TipoAnimal, Gravedad, AreaOcurrencia, Genero, ParteCuerpo, EstadoReporte y tamaños
src/INS.AccidenteOfidico.Aplicacion/
  Cuentas/                   ICuentaService, CuentaService, RegistroDto, ResultadoRegistro, IRepositorioCuentas
  Reportes/                  IReporteService, ReporteService, NuevoReporteDto (+ detalles), ResultadoReporte,
                             ValidadorReporte, IReporteRepositorio, ReporteResumenDto
  Geografia/                 IGeografiaService, GeografiaService, IGeografiaRepositorio
src/INS.AccidenteOfidico.Datos/
  Identidad/Usuario.cs       Usuario : IdentityUser<int> (Nombre)
  Identidad/ValidadorContrasenaGenerica.cs
  Identidad/contrasenas-genericas.txt
  Configuraciones/ReporteConfiguracion.cs, ConsentimientoConfiguracion.cs
  Repositorios/ReporteRepositorio.cs, GeografiaRepositorio.cs, RepositorioCuentas.cs
src/INS.AccidenteOfidico.Web/
  Controllers/CuentaController.cs, PoliticaDatosController.cs, ReportesController.cs,
              Api/ReportesApiController.cs, Api/GeografiaApiController.cs, SinConexionController.cs
  Views/Cuenta/Registro.cshtml, Ingreso.cshtml
  Views/PoliticaDatos/Index.cshtml
  Views/Reportes/Nuevo.cshtml, Recibido.cshtml, Index.cshtml, _CamposSerpiente.cshtml (y uno por tipo)
  Views/SinConexion/Index.cshtml
  wwwroot/manifest.webmanifest, wwwroot/sw.js, wwwroot/js/reporte.js, wwwroot/img/icono-192.png, icono-512.png
tests/
  INS.AccidenteOfidico.Pruebas.Unitarias/ValidadorReporteTests.cs, ReporteServiceTests.cs, CuentaServiceTests.cs
  INS.AccidenteOfidico.Pruebas.Integracion/CuentaTests.cs, ReportesTests.cs, SincronizacionTests.cs, SinConexionTests.cs
  js/reporte.test.mjs        node --test
  e2e/                       package.json, playwright.config.mjs, sin-conexion.spec.mjs
.github/workflows/e2e.yml
docs/09-politica-tratamiento-datos.md
```

---

### Tarea 1: Identity, consentimiento y modelo de reportes

**Archivos:** Dominio (`Reporte.cs`, `ConsentimientoDatos.cs`, `EnumeracionesReporte.cs`), Datos (`Identidad/*`, `AplicativoDbContext.cs`, `Configuraciones/ReporteConfiguracion.cs`, `ConsentimientoConfiguracion.cs`, csproj), `Directory.Packages.props`, `tests/.../Integracion/EsquemaTests.cs`.

**Interfaces:**
- Produce: `Usuario : IdentityUser<int>` con `required string Nombre`; `AplicativoDbContext : IdentityDbContext<Usuario, IdentityRole<int>, int>` con `DbSet<Reporte> Reportes`, `DbSet<ConsentimientoDatos> Consentimientos`.
- Produce: `Reporte { int Id; Guid IdCliente; TipoAnimal TipoAnimal; DateOnly FechaIncidente; TimeOnly? HoraIncidente; string CodigoDepartamento; string CodigoMunicipio; AreaOcurrencia? AreaOcurrencia; Gravedad Gravedad; double? Latitud; double? Longitud; int? EdadPaciente; Genero? Genero; ParteCuerpo? ParteCuerpo; int? IdHospital; string? HospitalOtro; string? Descripcion; EstadoReporte Estado; int IdReportante; DateTimeOffset FechaRecepcion; ReporteSerpiente? Serpiente; ReporteEscorpion? Escorpion; ReporteArana? Arana; ReporteOtro? Otro }`. Los cuatro detalles son entidades propias (`OwnsOne`) en tablas `ReporteSerpiente`, `ReporteEscorpion`, `ReporteArana`, `ReporteOtro` con llave `IdReporte`, con los campos del diseño, sección 7.
- Produce: `ConsentimientoDatos { int Id; int IdUsuario; string VersionPolitica; DateTimeOffset FechaAceptacion; string Ip }`.
- Enumeraciones (texto en la base, como en el plan 1): `TipoAnimal { Serpiente, Escorpion, Arana, Otro }`, `Gravedad { Leve, Moderado, Grave, Fatal }`, `AreaOcurrencia { Cabecera, CentroPoblado, RuralDisperso }`, `Genero { Masculino, Femenino, Otro }`, `ParteCuerpo { Mano, Pie, Pierna, Brazo, Torso, Cabeza, Otro }`, `EstadoReporte { Recibido, EnVerificacion, Verificado, Descartado }`, `TamanoSerpiente { Menor30, De30a100, Mayor100 }`, `TamanoEscorpion { Menor5, De5a10, Mayor10 }`, `TamanoArana { Menor2, De2a5, Mayor5 }`, `TipoTela { Irregular, Circular, Embudo, SinTela, NoSabe }`. `GrupoDeclarado` reutiliza `NivelRiesgo` (G1 a G5) y admite nulo como "desconocido".

- [ ] **Paso 1: prueba que falla.** `EsquemaTests.Indice_unico_en_IdCliente` (HU-21, Foco 1): inserta dos `Reporte` con el mismo `IdCliente` mediante `FabricaAplicativo.CrearDbContext()` y espera `DbUpdateException`. `EsquemaTests.Tablas_de_identidad_existen`: consulta `INFORMATION_SCHEMA.TABLES` y espera `AspNetUsers`, `ConsentimientoDatos`, `Reporte`, `ReporteSerpiente`, `ReporteEscorpion`, `ReporteArana` y `ReporteOtro`.
- [ ] **Paso 2:** ejecutar en CI. Esperado: FALLA (no compila: `Reporte` no existe).
- [ ] **Paso 3:** implementar entidades, configuraciones (tablas `Reporte`, `ReporteSerpiente`, `ReporteEscorpion`, `ReporteArana`, `ReporteOtro` y `ConsentimientoDatos`; cada detalle con `OwnsOne(...).ToTable(...)` y `WithOwner().HasForeignKey("IdReporte")`; índice único en `IdCliente`; FK a `Municipio`, `Departamento`, `Hospital` y `AspNetUsers` con `Restrict`; `Descripcion` hasta 1000, `HospitalOtro` hasta 200, colores y marcas hasta 100) y el paso a `IdentityDbContext`. Registrar los convertidores de las enumeraciones nuevas en `ConfigureConventions`.
- [ ] **Paso 4:** commit con `[migracion:CuentasYReportes]`; esperar el commit del bot; `git pull`; commit propio vacío o con el siguiente cambio para disparar el CI.
- [ ] **Paso 5:** CI esperado: PASA, y la migración `CuentasYReportes` y `docs/sql/esquema-aplicativo.sql` incluyen las tablas nuevas.

### Tarea 2: registro, ingreso y política de datos (HU-16, HU-17, RNF-03 a RNF-05, RNF-08)

**Archivos:** Aplicacion/Cuentas, Datos/Identidad (validador y lista), Datos/Repositorios/RepositorioCuentas.cs, Web (`CuentaController`, `PoliticaDatosController`, vistas, `Program.cs`, `_Layout` con enlace "Ingresar" o "Mis reportes · Salir"), `docs/09-politica-tratamiento-datos.md`.

**Interfaces:**
- Produce: `ICuentaService.RegistrarAsync(RegistroDto dto, string ip, CancellationToken ct) : Task<ResultadoRegistro>`; `RegistroDto(string Nombre, string Celular, string Contrasena, string ConfirmacionContrasena, bool AceptaPolitica)`; `ResultadoRegistro(bool Exito, int? IdUsuario, IReadOnlyDictionary<string, string> Errores)`. Errores indexados por nombre de propiedad del DTO.
- Produce: `PoliticaDatos.VersionVigente = "1.0"` (constante en Aplicacion).
- Produce (pruebas): `Sesiones.IniciarSesionAsync(FabricaAplicativo f) : Task<(HttpClient cliente, string celular)>` en el proyecto de integración. Registra una cuenta con un celular único (`"3" + 9 dígitos de un contador atómico`) porque todas las pruebas comparten la misma base, y devuelve un cliente con la cookie (`HandleCookies = true`, `AllowAutoRedirect = false`). Lee el token antifalsificación del formulario.
- Rutas: `GET/POST /Cuenta/Registro`, `GET/POST /Cuenta/Ingreso?returnUrl=`, `POST /Cuenta/Salir`, `GET /PoliticaDatos`.

Configuración de Identity: `RequiredLength = 10`, sin `RequireDigit/Lowercase/Uppercase/NonAlphanumeric`, `RequireUniqueEmail = false`, `Lockout.MaxFailedAccessAttempts = 5`, `DefaultLockoutTimeSpan = 15 min`, `AllowedForNewUsers = true`. Cookie: `LoginPath = /Cuenta/Ingreso`, `HttpOnly`, `SecurePolicy = Always` (en el ambiente `Development`, `SameAsRequest`, porque el script local `herramientas/local/iniciar-mac.command` sirve por http://localhost), `SameSite = Lax`, 30 días deslizantes (el reportante vuelve a la vereda sin señal y necesita la sesión activa para sincronizar). `ValidadorContrasenaGenerica : IPasswordValidator<Usuario>` rechaza contraseñas de `contrasenas-genericas.txt` (comparación sin mayúsculas) y las que contienen el `UserName`.

Registro y consentimiento en una sola transacción: crear usuario y `ConsentimientoDatos` o ninguno. Para no revelar por tiempo de respuesta que un celular existe, el servicio calcula el hash de la contraseña también cuando el celular está repetido.

`Program.cs`: `AddIdentity<Usuario, IdentityRole<int>>().AddEntityFrameworkStores<AplicativoDbContext>().AddDefaultTokenProviders()`, `UseAuthentication()` y `UseAuthorization()` después de `UseRouting()`. Agregar `/Cuenta/Registro`, `/Cuenta/Ingreso`, `/PoliticaDatos` y `/SinConexion` (tarea 6) a `RutasPublicas.Todas`, que ya prueba los botones de emergencia en cada ruta.

- [ ] **Paso 1: pruebas unitarias que fallan** (`CuentaServiceTests`, con un `IRepositorioCuentas` falso):
  - `Registro_sin_aceptar_politica_falla` → `Errores["AceptaPolitica"]` = "Debes aceptar la política de tratamiento de datos para crear la cuenta."
  - `Celular_invalido_falla` con `"312345678"`, `"2123456789"`, `"31234567890"` → `Errores["Celular"]` = "Escribe un celular de 10 dígitos que empiece por 3."
  - `Confirmacion_distinta_falla` → `Errores["ConfirmacionContrasena"]`.
  - `Registro_valido_guarda_consentimiento_con_version_e_ip` → el repositorio falso recibe versión `"1.0"`, la IP dada y la fecha del `TimeProvider` falso.
- [ ] **Paso 2: pruebas de integración que fallan** (`CuentaTests`):
  - `Registro_crea_cuenta_y_deja_sesion_iniciada` → POST válido redirige a `/Reportes/Nuevo` y fija la cookie.
  - `Contrasena_corta_o_generica_se_rechaza` con `"corta123"` y `"1234567890"` → 200 con mensaje en el campo.
  - `Celular_repetido_no_revela_la_cuenta` (Foco 4) → mensaje exacto "No pudimos crear la cuenta con ese celular. Si ya tienes una, ingresa." y el HTML no contiene el nombre de la cuenta existente. (El tiempo de respuesta no se mide en la prueba; lo garantiza el hash siempre calculado.)
  - `Cinco_fallos_bloquean_quince_minutos` → el sexto intento con la contraseña correcta muestra "Tu cuenta está bloqueada por 15 minutos".
  - `Politica_de_datos_es_publica` → `GET /PoliticaDatos` 200 y contiene "Versión 1.0".
  - `Registro_sin_token_es_rechazado` → 400.
- [ ] **Paso 3:** ejecutar. Esperado: FALLA.
- [ ] **Paso 4:** implementar. La vista de registro tiene casilla `AceptaPolitica` con enlace a `/PoliticaDatos` que se abre en la misma pestaña (la página tiene botón Volver). `docs/09-politica-tratamiento-datos.md` es un borrador basado en la Ley 1581 de 2012 y el Decreto 1377 de 2013 (responsable INS, finalidad de orientación e investigación, datos recogidos, derechos del titular, canal contactenos@ins.gov.co, versión y fecha), marcado "Borrador para revisión de la Oficina Asesora Jurídica"; la vista muestra el mismo texto.
- [ ] **Paso 5:** CI esperado: PASA. Commit `feat: registro e ingreso de reportantes con aceptación de la política de datos`.

### Tarea 3: validación y registro del reporte en la capa de aplicación (HU-18, HU-19, HU-21 idempotencia)

**Archivos:** Aplicacion/Reportes, Aplicacion/Geografia, Datos/Repositorios (`ReporteRepositorio`, `GeografiaRepositorio`), pruebas unitarias e integración de repositorio.

**Interfaces:**
- Consume: entidades de la tarea 1.
- Produce: `NuevoReporteDto` (todos los campos de `Reporte` salvo `Id`, `Estado`, `IdReportante`, `FechaRecepcion`, más `bool AutorizaDatos` y los detalles `SerpienteDto?`, `EscorpionDto?`, `AranaDto?`, `OtroDto?`; `int? IdHospital` con `-1` = "Otro").
- Produce: `IReporteService.RegistrarAsync(NuevoReporteDto dto, int idReportante, CancellationToken ct) : Task<ResultadoReporte>`; `ResultadoReporte(bool Exito, int? NumeroReporte, EstadoReporte? Estado, bool YaExistia, IReadOnlyDictionary<string,string> Errores)`.
- Produce: `IReporteService.MisReportesAsync(int idReportante, CancellationToken ct) : Task<IReadOnlyList<ReporteResumenDto>>`; `ReporteResumenDto(int Numero, DateOnly FechaIncidente, TipoAnimal TipoAnimal, EstadoReporte Estado)`, orden descendente por `FechaRecepcion`.
- Produce: `IGeografiaService.MunicipiosAsync(string codigoDepartamento)`, `DepartamentosAsync()`, `HospitalesAsync(string codigoDepartamento)` con DTO `(string Codigo, string Nombre)` e `(int Id, string Nombre, string Municipio)`.
- `ValidadorReporte.Validar(NuevoReporteDto dto, DateOnly hoyBogota, Func<string,string,bool> municipioEnDepartamento, Func<int,bool> hospitalExiste) : IReadOnlyDictionary<string,string>`.

Reglas (mensajes exactos en las pruebas):
- Obligatorios: `TipoAnimal`, `FechaIncidente`, `CodigoDepartamento`, `CodigoMunicipio`, `Gravedad`, `AutorizaDatos = true`.
- `FechaIncidente` no posterior a `hoyBogota` ni anterior a `hoyBogota.AddYears(-1)` → "La fecha no puede ser posterior a hoy." / "Solo se reciben incidentes del último año."
- Municipio del departamento elegido (Foco 2) → `Errores["CodigoMunicipio"]` = "Elige un municipio del departamento seleccionado."
- `EdadPaciente` entre 0 y 110.
- Coordenadas ambas o ninguna, dentro de Colombia continental e insular: latitud −4,3 a 13,6 y longitud −82 a −66,8.
- `IdHospital = -1` exige `HospitalOtro`; un `IdHospital` positivo debe existir.
- Exactamente el detalle que corresponde a `TipoAnimal`; los otros, nulos. Para `Otro`, `DescripcionAnimal` obligatoria.
- `hoyBogota` se calcula en el servicio con `TimeProvider` y la zona `America/Bogota` (`TimeZoneInfo.FindSystemTimeZoneById`, que en Windows es `SA Pacific Standard Time`; usar `TimeZoneInfo.TryConvertIanaIdToWindowsId` como respaldo).
- Idempotencia: si ya existe un reporte con el mismo `IdCliente` y el mismo reportante, devuelve `Exito = true`, `YaExistia = true` y su número, sin escribir. Si el `IdCliente` existe para otro reportante, error general "No pudimos registrar el reporte." (no revela nada). Una carrera que viola el índice único se captura y se resuelve igual que el caso "ya existía".

- [ ] **Paso 1: pruebas unitarias que fallan** (`ValidadorReporteTests`): una por regla, más `Fecha_de_hoy_en_Bogota_se_acepta_aunque_en_UTC_sea_manana` (Foco 3: `TimeProvider` falso en 2026-12-08T04:30Z, fecha 2026-12-07 aceptada y 2026-12-08 rechazada) y `Municipio_de_otro_departamento_se_rechaza` (Foco 2: `68` con `05001`).
- [ ] **Paso 2: pruebas unitarias** (`ReporteServiceTests`, repositorio falso): `Registro_valido_queda_Recibido_con_numero`, `Mismo_IdCliente_devuelve_el_mismo_numero_sin_duplicar` (Foco 1), `IdCliente_de_otro_reportante_falla_sin_revelar`.
- [ ] **Paso 3: prueba de integración** `ReporteRepositorioTests.Carrera_en_IdCliente_devuelve_el_existente`: dos `RegistrarAsync` en paralelo con el mismo `IdCliente` → un solo registro y los dos resultados con el mismo número.
- [ ] **Paso 4:** ejecutar. FALLA. **Paso 5:** implementar. **Paso 6:** CI PASA y cobertura de Aplicacion ≥ 80 %. Commit `feat: validación y registro idempotente de reportes`.

### Tarea 4: formulario de reporte, confirmación y Mis reportes (HU-18 a HU-20, HU-22)

**Archivos:** `ReportesController`, `Api/GeografiaApiController`, vistas de `Reportes`, `wwwroot/js/reporte.js`, `sitio.css`, `_Navegacion` (enlace "Reportar incidente" destacado), `RutasPublicas.cs` no cambia (las rutas nuevas son privadas), `ReportesTests`.

**Interfaces:**
- Consume: `IReporteService`, `IGeografiaService`.
- Rutas: `GET /Reportes/Nuevo?tipo=&departamento=` y `POST /Reportes/Nuevo` (`[Authorize]`), `GET /Reportes/Recibido/{numero}`, `GET /Reportes` (Mis reportes), `GET /api/geografia/municipios/{departamento}` y `/api/geografia/hospitales/{departamento}` (JSON público).

Navegación: se agrega "Reportar incidente" (`/Reportes/Nuevo`) después de "Centro educativo", como en el menú del prototipo; `PlantillaTests.Menu_tiene_las_secciones_en_orden` se actualiza en el mismo commit. La cabecera muestra "Ingresar" sin sesión y "Mis reportes" y "Salir" con sesión.

`Program.cs`: `AddControllersWithViews(...).AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()))`.

Comportamiento sin JavaScript: el tipo de animal es un grupo de botones de envío (`name="tipo"`, `formmethod="get"`) que recarga el formulario con los campos del tipo; el departamento tiene botón "Cargar municipios" que recarga con `?departamento=`. El formulario lleva un campo oculto `IdCliente` con `Guid.NewGuid()` generado en el servidor. Con JavaScript, `reporte.js` oculta esos botones, filtra municipios y hospitales por la API y agrega el botón "Usar mi ubicación" (`navigator.geolocation`, guarda latitud y longitud en campos ocultos y muestra "Ubicación tomada del GPS" con la precisión en metros). El hospital es una lista del directorio del departamento con la opción final "Otro (escribir)".

Confirmación: `Recibido` muestra "Reporte número {N}", el estado "Recibido", el texto "Tu reporte sirve para orientar e investigar. No reemplaza la atención médica: si hubo mordedura, ve al hospital o llama al 123." y los botones de emergencia.

- [ ] **Paso 1: pruebas que fallan** (`ReportesTests`, cliente autenticado con un ayudante `IniciarSesionAsync(fabrica, celular)` que registra y conserva la cookie):
  - `Nuevo_sin_sesion_redirige_a_ingreso`.
  - `Formulario_tiene_campos_obligatorios_y_autorizacion` → controles con `required` para tipo, fecha, departamento, municipio, gravedad y `AutorizaDatos`.
  - Teoría `Campos_por_tipo_de_animal` (HU-19) con `?tipo=Serpiente|Escorpion|Arana|Otro` y los nombres de campo esperados de cada tipo.
  - `Cargar_municipios_sin_javascript_filtra_por_departamento` → con `?departamento=68` la lista contiene `68689` (San Vicente de Chucurí) y no `05001`.
  - `Envio_valido_muestra_numero_y_estado_Recibido`.
  - `Envio_con_municipio_ajeno_muestra_error_en_el_campo` (Foco 2).
  - `Mis_reportes_lista_solo_los_propios_con_estado` (HU-22): dos usuarios, cada uno ve solo los suyos.
  - `Api_municipios_devuelve_json_ordenado`.
- [ ] **Paso 2:** ejecutar. FALLA. **Paso 3:** implementar. **Paso 4:** CI PASA. Agregar `/Cuenta/Registro`, `/Cuenta/Ingreso` y `/PoliticaDatos` a `herramientas/capturas.txt`. Las vistas con sesión (formulario, confirmación, Mis reportes) se capturan en la prueba de extremo a extremo de la tarea 6. Commit `feat: formulario de reporte, confirmación y Mis reportes [capturas]`.

### Tarea 5: sincronización desde el teléfono (HU-21)

**Archivos:** `Api/ReportesApiController.cs`, `Program.cs` (`AddAntiforgery(o => o.HeaderName = "RequestVerificationToken")`), `SincronizacionTests`.

**Interfaces:**
- Consume: `IReporteService.RegistrarAsync`.
- El filtro global `AutoValidateAntiforgeryTokenAttribute` del plan 1 ya cubre los controladores `[ApiController]`; solo se agrega el nombre de la cabecera.
- Produce: `POST /api/reportes/sincronizar` (`[Authorize]`, `[ApiController]`), cuerpo `NuevoReporteDto` en JSON (enumeraciones como texto), respuestas: `201` con `{ numero, estado }` si es nuevo; `200` con el mismo cuerpo si `YaExistia`; `400` con `ValidationProblemDetails` (claves en camelCase) si hay errores; `401` sin sesión (no redirige: `OnRedirectToLogin` devuelve 401 para rutas `/api`).
- Produce: `GET /api/antifalsificacion` (`[Authorize]`) devuelve `{ token }` para la cabecera.

- [ ] **Paso 1: pruebas que fallan:** `Sincronizar_nuevo_devuelve_201_y_numero`, `Sincronizar_dos_veces_devuelve_200_mismo_numero` (Foco 1), `Sincronizar_sin_sesion_devuelve_401_no_302`, `Sincronizar_sin_token_devuelve_400`, `Sincronizar_invalido_devuelve_problemas_por_campo`.
- [ ] **Paso 2:** FALLA. **Paso 3:** implementar. **Paso 4:** CI PASA. Commit `feat: API de sincronización idempotente de reportes`.

### Tarea 6: instalación, consulta sin conexión y borrador del reporte (HU-15, HU-20, HU-21)

**Archivos:** `wwwroot/manifest.webmanifest`, `wwwroot/sw.js`, íconos, `_Layout` (enlace al manifiesto, `theme-color`, registro del service worker), `SinConexionController` y vista, `reporte.js` (cola en IndexedDB), `tests/js/reporte.test.mjs`, `tests/e2e/*`, `.github/workflows/e2e.yml`, `SinConexionTests`.

**Interfaces:**
- Consume: `/api/reportes/sincronizar`, `/api/antifalsificacion`.
- `reporte.js` exporta para las pruebas (cuando `typeof module`/`globalThis.__pruebas`): `formularioAObjeto(entradas: [nombre, valor][]) → objeto NuevoReporteDto` (convierte `""` en `null`, números y casillas) y `procesarCola(cola, enviar) → Promise<{enviados, pendientes}>` donde `enviar` devuelve el código HTTP; 200 y 201 quitan el elemento, 400 lo marca `rechazado` con los errores, 401 y error de red lo dejan pendiente.

Service worker (`sw.js`, versión en una constante `VERSION`):
- Precarga al instalar: `/`, `/PrimerosAuxilios`, `/Prevencion`, `/Serpientes`, `/SinConexion`, CSS, JS e íconos.
- Navegación: red primero; si falla, caché; si no hay caché, `/SinConexion`.
- Estáticos: caché primero.
- Nunca guarda en caché respuestas de `/api/`, `/Cuenta/` ni `/Reportes` (datos personales).
- `Program.cs`: `UseStaticFiles` con `OnPrepareResponse` que pone `Cache-Control: no-cache` a `/sw.js`, para que una versión nueva se instale sin esperar.
- Al abrir `/Hospitales?departamento=XX` con conexión, la respuesta queda en caché (consulta del departamento del usuario).

Borrador sin conexión: al enviar el formulario, si `navigator.onLine` es falso o el `fetch` falla, `reporte.js` guarda el objeto en IndexedDB (`aplicativo-ofidico`, almacén `reportes-pendientes`, llave `idCliente`), muestra "Guardado en tu teléfono. Se enviará cuando haya señal." y el estado "Pendiente de envío". Se intenta enviar en el evento `online`, al cargar cualquier página con sesión y con el botón "Enviar ahora" de Mis reportes, que además lista los pendientes leídos de IndexedDB. Las coordenadas del GPS se guardan aunque no haya mapa (HU-20, parte de GPS; la confirmación en mapa pasa al plan 3).

- Íconos: PNG de 192 y 512 px generados una vez con Python (Pillow) a partir del ícono SVG del encabezado, con fondo verde institucional; se versionan en el repositorio.

- [ ] **Paso 1: pruebas que fallan.** `SinConexionTests`: `Manifiesto_valido` (JSON con `name`, `start_url = "/"`, `display = "standalone"`, `lang = "es-CO"` e íconos 192 y 512), `Service_worker_se_sirve_como_javascript_sin_cache_http` (`Content-Type` `text/javascript`, `Cache-Control: no-cache`), `Pagina_sin_conexion_tiene_botones_de_emergencia`. `tests/js/reporte.test.mjs`: `formularioAObjeto` convierte vacíos a null y números; `procesarCola` con respuestas 201, 200, 400, 401 y error de red.
- [ ] **Paso 2: prueba de extremo a extremo que falla** (`tests/e2e/sin-conexion.spec.mjs`, Chromium 360 × 780; guarda capturas de Registro, Nuevo reporte, Recibido, Mis reportes con un pendiente y Sin conexión en `tests/e2e/capturas`, publicadas como artefacto del flujo): visita `/` y `/PrimerosAuxilios`, `context.setOffline(true)`, recarga `/PrimerosAuxilios` (se ve), abre `/CentroEducativo` (Foco 5: se ve "Sin conexión" y `a[href="tel:123"]`); registra una cuenta, llena un reporte de serpiente, lo envía sin conexión (ve "Pendiente de envío"), vuelve la conexión y en Mis reportes el reporte aparece "Recibido".
- [ ] **Paso 3:** `e2e.yml`: en cada push, SQL Server como servicio (igual que `capturas.yml`), publica y arranca la app, `npm ci` en `tests/e2e`, `npx playwright install --with-deps chromium`, `npx playwright test`; también `node --test tests/js`. Esperado: FALLA.
- [ ] **Paso 4:** implementar. **Paso 5:** CI y e2e PASAN. Commit `feat: instalación en el teléfono, consulta sin conexión y reportes pendientes`.

### Tarea 7: documentación del plan 2

**Archivos:** `docs/02-especificacion-requerimientos.md` (matriz HU-15 a HU-22 generada desde las etiquetas de las pruebas, como en el plan 1; HU-20 marcada "GPS en plan 2, mapa en plan 3"; en HU-18 cambiar "para contribuir a la vigilancia" por "para orientar la atención y apoyar la investigación"), `docs/03-modelo-aplicativo.md` (vistas de cuenta, reporte, Mis reportes y sin conexión, con capturas), `docs/04-diseno-base-datos.md` (tablas de identidad, consentimiento y reportes; diagrama actualizado), `docs/05-arquitectura-tecnica.md` (autenticación, service worker, sincronización y decisión de arquitectura sobre el mapa), `docs/09-politica-tratamiento-datos.md`.

- [ ] **Paso 1:** crear `herramientas/trazabilidad.py`, que recorre `tests/**/*.cs` y `tests/js`, toma las etiquetas `// HU-xx` y `// RNF-xx` de cada prueba y escribe la tabla de la sección 4 de `02`; ejecutarlo y actualizar los documentos.
- [ ] **Paso 2:** CI PASA. Commit `docs: documentos 02 a 05 y 09 al cierre del plan 2`.

---

## Vista local

Al cierre de cada tarea, Sergio puede ver el avance con doble clic en `herramientas/local/iniciar-mac.command` (SQL Server en Docker y el aplicativo en http://localhost:5080). Cada tarea que cambie pantallas se verifica también así antes de marcarla completa, cuando el Mac esté conectado.

## Decisiones tomadas en este plan

| Decisión | Por qué | Si resulta equivocada |
|---|---|---|
| Selección del punto en mapa pasa al plan 3 | Las teselas de OpenStreetMap son un servicio externo (choca con RNF-14 y con la política de uso de OSM). El plan 3 necesita el mismo servidor de teselas para el mapa de inicio | Se adelanta Leaflet local con teselas propias de la OTIC; el formulario ya guarda coordenadas |
| Sesión de 30 días deslizantes | El reportante sincroniza al volver a tener señal y no puede volver a ingresar sin conexión | Se acorta en el plan 5 si la OTIC lo exige; los pendientes esperan al siguiente ingreso |
| Nombre y celular en claro hasta el plan 5 | El cifrado de columnas se implementa junto con el resto del endurecimiento | Se adelanta el cifrado a este plan (una tarea más) |
| Política de datos como borrador | El texto oficial lo aprueba la Oficina Asesora Jurídica del INS | Se reemplaza el texto y se sube la versión a `"1.1"`; los consentimientos guardan la versión aceptada |
| Solo incidentes del último año | Evita reportes históricos que el referente no puede verificar | Se cambia el límite en `ValidadorReporte` |
