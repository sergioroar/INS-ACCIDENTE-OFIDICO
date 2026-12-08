# Plan 1: fundamentos y consulta pública

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Objetivo:** construir la solución .NET de tres capas y todas las vistas públicas de consulta del prototipo, con sus datos en SQL Server, y la documentación de requerimientos, modelo, base de datos y arquitectura que exige la OTIC.

**Arquitectura:** ASP.NET Core MVC 10 (presentación) sobre una capa de aplicación con servicios y DTO, una capa de datos con EF Core 10 y SQL Server, y un proyecto de dominio sin dependencias. Las vistas se generan en el servidor con Razor. El contenido inicial se carga desde archivos JSON y CSV del repositorio.

**Tecnología:** .NET 10 LTS, ASP.NET Core MVC, Entity Framework Core 10 (SqlServer), xUnit 2.9, Microsoft.AspNetCore.Mvc.Testing, Testcontainers.MsSql 4.x, AngleSharp 1.x, Leaflet 1.9 y Chart.js 4 servidos desde `wwwroot/lib` (sin CDN).

**Diseño:** `docs/superpowers/specs/2026-12-03-aplicativo-accidente-ofidico-net-design.md`
**Inventario de referencia:** `docs/01-inventario-prototipo-base44.md`

## Restricciones globales

- `TargetFramework` = `net10.0` en todos los proyectos. `Nullable` = `enable`. `TreatWarningsAsErrors` = `true`.
- Esquema de tres capas con MVC (PETIC, págs. 31 y 62). Nada de Blazor, React ni otros marcos de interfaz.
- Motor de base de datos SQL Server. Esquema `dbo`. Nombres de tablas y columnas en español, en PascalCase, sin tildes ni eñes (`Arana`, `Tamano`).
- Cultura `es-CO` en el servidor y `lang="es-CO"` en el HTML.
- Todo texto visible en español de Colombia, con tildes y eñes correctas.
- Botones "Emergencias: 123" (`tel:123`) y "Línea Toxicológica INS: 018000 916012" (`tel:018000916012`) visibles en todas las páginas, también en las de error.
- Ningún recurso estático se carga desde un CDN externo: el aplicativo se aloja en el datacenter del INS.
- Contenido semilla marcado con `PendienteValidacion = true` hasta que la Dirección de Producción lo valide (diseño, sección 13).
- Alcance excluido de este plan y de la primera versión: reporte de avistamientos, fotografías en reportes, catálogo del territorio de estudio (diseño, sección 13).
- Mensajes de commit en español, con prefijo convencional (`feat:`, `docs:`, `test:`, `chore:`).

## Foco de revisión

1. **Búsqueda sin tildes ni mayúsculas.** Quien escribe "arana", "cascabel" o "BOTHROPS" en un buscador espera encontrar "Araña", "Cascabel" y *Bothrops asper*. Prueba en la tarea 5.
2. **Identificador inexistente o mal formado en la ficha de especie.** `/Serpientes/Detalle/999` o `/Serpientes/Detalle/abc` debe mostrar una página "No encontramos esa especie" con los botones de emergencia, con código 404, nunca un error 500. Prueba en la tarea 5.
3. **Catálogos vacíos.** Escorpiones y arañas no tienen especies cargadas. La vista debe mostrar el mensaje de catálogo vacío y los filtros, sin fallar. Prueba en la tarea 6.
4. **Pantallas de 360 px.** La navegación debe poder abrirse y usarse en un teléfono de 360 px de ancho. Prueba en la tarea 4 (el HTML contiene el botón de menú con `aria-controls` y `aria-expanded`).
5. **Contenido pendiente de validación.** Cada página que muestre contenido con `PendienteValidacion = true` debe mostrar el aviso "Contenido en validación por el INS". Prueba en la tarea 5.

---

## Estructura de archivos

```
INS.AccidenteOfidico.sln
Directory.Build.props
global.json
.github/workflows/ci.yml
src/
  INS.AccidenteOfidico.Dominio/          Entidades y enumeraciones
  INS.AccidenteOfidico.Aplicacion/       Servicios, DTO, interfaces de repositorio, normalización de texto
  INS.AccidenteOfidico.Datos/            AplicativoDbContext, configuraciones, migraciones, repositorios, Semilla/
  INS.AccidenteOfidico.Web/              Program.cs, Controllers/, Views/, wwwroot/
tests/
  INS.AccidenteOfidico.Pruebas.Unitarias/
  INS.AccidenteOfidico.Pruebas.Integracion/   FabricaAplicativo.cs (WebApplicationFactory + Testcontainers)
docs/
  02-especificacion-requerimientos.md
  03-modelo-aplicativo.md
  04-diseno-base-datos.md
  05-arquitectura-tecnica.md
```

---

### Tarea 1: Especificación de requerimientos (documento 02)

Es el primer paso mínimo del PETIC ("elaborar lista de requerimientos") y cubre todo el sistema, no solo este plan.

**Archivos:**
- Crear: `docs/02-especificacion-requerimientos.md`

**Interfaces:**
- Produce: identificadores de historia `HU-xx` que citan las pruebas de todos los planes en su nombre o comentario (`// HU-05`).

- [x] **Paso 1: Escribir las historias de usuario** con el formato "Como [rol] quiero [acción] para [propósito]", cada una con criterios de aceptación Dado, Cuando, Entonces. Una historia por cada vista del inventario (sección 2), por cada rol del diseño (sección 5.4) y por cada función de las secciones 6.2 a 6.4.
- [x] **Paso 2: Escribir los requerimientos no funcionales** (`RNF-xx`) copiando los valores del diseño: seguridad del PETIC, contraseña mínima de 10 caracteres, bloqueo tras 5 intentos, OWASP ASVS nivel 2, cobertura de 80 % en la capa de aplicación, NTC 5854, cultura es-CO, alojamiento en IIS.
- [x] **Paso 3: Escribir la matriz de trazabilidad** con columnas Historia, Plan, Tarea, Prueba. Las filas de los planes 2 a 5 quedan con plan asignado y tarea "por definir".
- [x] **Paso 4: Verificar** que cada vista del inventario y cada rol del diseño tenga al menos una historia (lista de comprobación al final del documento).
- [x] **Paso 5: Commit** `docs: especificación de requerimientos con historias de usuario`.

---

### Tarea 2: Solución, proyectos y prueba de humo

**Archivos:**
- Crear: `global.json` (SDK `10.0.100`, `rollForward: latestFeature`), `Directory.Build.props`, `INS.AccidenteOfidico.sln`, los cuatro proyectos de `src/` y los dos de `tests/`, `.github/workflows/ci.yml`
- Crear: `tests/INS.AccidenteOfidico.Pruebas.Integracion/FabricaAplicativo.cs`
- Prueba: `tests/INS.AccidenteOfidico.Pruebas.Integracion/HumoTests.cs`

**Interfaces:**
- Produce: `public class FabricaAplicativo : WebApplicationFactory<Program>, IAsyncLifetime` que levanta un contenedor `MsSqlContainer` (imagen `mcr.microsoft.com/mssql/server:2022-latest`), sobrescribe la cadena de conexión `ConnectionStrings:Aplicativo` y aplica migraciones y semilla. Todas las pruebas de integración la usan con `IClassFixture<FabricaAplicativo>`. Expone `public AplicativoDbContext CrearDbContext()` (contexto nuevo sobre la base del contenedor) y `public string RutaSemilla { get; }` (ruta absoluta de `src/INS.AccidenteOfidico.Datos/Semilla`). La tarea 2 los deja declarados y la tarea 3 los implementa.
- Produce: `public partial class Program {}` en `Program.cs` para las pruebas.

Referencias entre proyectos: Web → Aplicacion, Datos. Aplicacion → Dominio. Datos → Aplicacion, Dominio.

- [ ] **Paso 1: Escribir la prueba que falla**

```csharp
[Fact] // RNF cultura y HU de inicio
public async Task Inicio_responde_200_en_espanol()
{
    var cliente = _fabrica.CreateClient();
    var respuesta = await cliente.GetAsync("/");
    respuesta.StatusCode.Should().Be(HttpStatusCode.OK);
    var html = await respuesta.Content.ReadAsStringAsync();
    html.Should().Contain("<html lang=\"es-CO\"");
}
```

(Usar aserciones nativas de xUnit si no se agrega FluentAssertions: `Assert.Equal`, `Assert.Contains`.)

- [ ] **Paso 2: Ejecutar y ver que falla.** `dotnet test tests/INS.AccidenteOfidico.Pruebas.Integracion --filter Inicio_responde_200` → falla por proyecto inexistente.
- [ ] **Paso 3: Crear la solución, los proyectos y `Program.cs`** con MVC, `RequestLocalizationOptions` fija en `es-CO`, ruta por defecto `{controller=Inicio}/{action=Index}/{id?}` y `_Layout.cshtml` mínimo con `lang="es-CO"`.
- [ ] **Paso 4: Crear `ci.yml`** con un job en `ubuntu-latest`: `actions/setup-dotnet@v4` con `10.0.x`, `dotnet restore`, `dotnet build --no-restore -c Release`, `dotnet test --no-build -c Release`. Docker está disponible en el runner para Testcontainers.
- [ ] **Paso 5: Ejecutar** `dotnet test` → PASS.
- [ ] **Paso 6: Commit** `chore: solución de tres capas, CI y prueba de humo`.

---

### Tarea 3: Modelo de contenidos, migración y datos semilla

**Archivos:**
- Crear en `src/INS.AccidenteOfidico.Dominio/`: `Especie.cs`, `EspecieDepartamento.cs`, `Departamento.cs`, `Municipio.cs`, `Hospital.cs`, `HospitalAntiveneno.cs`, `Articulo.cs`, `TerminoGlosario.cs`, `PreguntaFrecuente.cs`, `Cuestionario.cs`, `PreguntaCuestionario.cs`, `Aviso.cs`, `Enumeraciones.cs`
- Crear en `src/INS.AccidenteOfidico.Datos/`: `AplicativoDbContext.cs`, `Configuraciones/*.cs` (una por entidad), `Migraciones/` (generada), `Semilla/CargadorSemilla.cs`, `Semilla/*.json`
- Ya existe: `src/INS.AccidenteOfidico.Datos/Semilla/divipola.csv` (1.123 municipios, 33 departamentos, columnas `codigo_departamento, departamento, codigo_municipio, municipio`, fuente DANE)
- Prueba: `tests/INS.AccidenteOfidico.Pruebas.Integracion/SemillaTests.cs`
- Crear: `docs/04-diseno-base-datos.md` (parte de contenidos)

**Interfaces:**
- Produce enumeraciones: `GrupoAnimal { Serpiente, Escorpion, Arana }`, `NivelRiesgo { G1, G2, G3, G4, G5, Bajo, Moderado, Alto, MuyAlto }`, `TipoAntiveneno { Polivalente, Anticrotalico, Anticoral, Antiescorpionico, Antiloxoscelico }`, `CategoriaPregunta { Prevencion, Emergencia, Identificacion, Tratamiento }`, `NivelAviso { Urgente, Media, Info }`.
- Produce `Especie` con los campos del diseño (sección 7) más `int Id`, `string Slug`, `bool PendienteValidacion`. Listas de texto (`Sintomas`, `NombresComunes`) como `List<string>` guardadas en columnas JSON.
- Produce `Hospital` con `string? CodigoREPS`, `string CodigoMunicipio` (FK a `Municipio`), `bool PendienteValidacion`.
- Produce `public static class CargadorSemilla { public static Task CargarAsync(AplicativoDbContext db, string rutaSemilla, CancellationToken ct) }` idempotente: no duplica si ya hay datos.

- [ ] **Paso 1: Capturar el contenido completo del prototipo** en archivos JSON de `Semilla/`: `serpientes.json` (6 especies con las tres pestañas de la ficha), `hospitales.json` (8), `glosario.json` (unión de los 14 términos del centro de ayuda y los 16 del centro educativo, sin duplicados), `preguntas-frecuentes.json` (13), `articulos.json` (5, texto completo), `cuestionarios.json` (3, con todas sus preguntas, opciones y respuesta correcta), `primeros-auxilios.json`, `prevencion.json`, `guia-reporte.json` (8 pasos) y `avisos.json` (3). El texto se toma navegando el prototipo. Todo registro lleva `"pendienteValidacion": true`.
- [ ] **Paso 2: Escribir la prueba que falla**

```csharp
[Fact]
public async Task Semilla_carga_los_conteos_del_prototipo()
{
    using var db = _fabrica.CrearDbContext();
    Assert.Equal(33, await db.Departamentos.CountAsync());
    Assert.Equal(1123, await db.Municipios.CountAsync());
    Assert.Equal(6, await db.Especies.CountAsync(e => e.Grupo == GrupoAnimal.Serpiente));
    Assert.Equal(0, await db.Especies.CountAsync(e => e.Grupo == GrupoAnimal.Escorpion));
    Assert.Equal(8, await db.Hospitales.CountAsync());
    Assert.Equal(13, await db.PreguntasFrecuentes.CountAsync());
    Assert.Equal(5, await db.Articulos.CountAsync());
    Assert.Equal(3, await db.Cuestionarios.CountAsync());
    Assert.True(await db.Especies.AllAsync(e => e.PendienteValidacion));
}

[Fact]
public async Task Semilla_es_idempotente()
{
    using var db = _fabrica.CrearDbContext();
    await CargadorSemilla.CargarAsync(db, _fabrica.RutaSemilla, default);
    Assert.Equal(6, await db.Especies.CountAsync());
}
```

- [ ] **Paso 3: Ejecutar y ver que falla.**
- [ ] **Paso 4: Implementar entidades, `AplicativoDbContext`, configuraciones y `CargadorSemilla`.** Generar la migración `Inicial` con `dotnet ef migrations add Inicial -p src/INS.AccidenteOfidico.Datos -s src/INS.AccidenteOfidico.Web`. `FabricaAplicativo` aplica `MigrateAsync` y `CargarAsync`.
- [ ] **Paso 5: Ejecutar** → PASS.
- [ ] **Paso 6: Escribir `docs/04-diseno-base-datos.md`**: diagrama entidad relación en Mermaid, diccionario de datos (tabla, columna, tipo, nulo, descripción) y el script SQL generado con `dotnet ef migrations script`.
- [ ] **Paso 7: Commit** `feat: modelo de contenidos, migración inicial y datos semilla`.

---

### Tarea 4: Plantilla, navegación y emergencias

**Archivos:**
- Crear: `src/INS.AccidenteOfidico.Web/Views/Shared/_Layout.cshtml`, `_Emergencias.cshtml`, `_Navegacion.cshtml`, `_AvisoValidacion.cshtml`, `Views/Shared/NoEncontrado.cshtml`, `Views/Shared/Error.cshtml`, `wwwroot/css/sitio.css`, `wwwroot/js/menu.js`
- Prueba: `tests/INS.AccidenteOfidico.Pruebas.Integracion/PlantillaTests.cs`

**Interfaces:**
- Produce: vista parcial `_AvisoValidacion` que recibe `bool` y muestra "Contenido en validación por el INS" cuando es `true`.
- Produce: `NoEncontrado.cshtml` usada con `return NotFound(View("NoEncontrado", mensaje))`.

Menú, en este orden: Inicio, Serpientes, Escorpiones, Arañas, Primeros auxilios, Hospitales, Prevención, Centro de ayuda, Centro educativo. Enlaces externos: Libro digital (`https://serpientes.ins.gov.co/`) y Geovisor (`https://ofidismo.ins.gov.co/`). El enlace "Reportar" queda fuera hasta el plan 2.

- [ ] **Paso 1: Escribir las pruebas que fallan** (AngleSharp para leer el HTML):
  - `Todas_las_paginas_publicas_muestran_emergencias`: para cada ruta pública de este plan, el HTML tiene `a[href="tel:123"]` y `a[href="tel:018000916012"]`.
  - `Pagina_inexistente_responde_404_con_emergencias`: `GET /no-existe` → 404 y contiene `a[href="tel:123"]`.
  - `Menu_movil_es_accesible`: existe `button[aria-controls="menu-principal"][aria-expanded="false"]` y `nav#menu-principal`.
- [ ] **Paso 2: Ejecutar y ver que fallan.**
- [ ] **Paso 3: Implementar la plantilla**, el manejo de 404 con `UseStatusCodePagesWithReExecute("/Error/{0}")` y `menu.js` (alterna `aria-expanded` y la clase visible). Diseño adaptable desde 360 px.
- [ ] **Paso 4: Ejecutar** → PASS.
- [ ] **Paso 5: Commit** `feat: plantilla, navegación accesible y emergencias en todas las páginas`.

---

### Tarea 5: Catálogo de serpientes y ficha de especie

**Archivos:**
- Crear: `src/INS.AccidenteOfidico.Aplicacion/Texto/NormalizadorTexto.cs`, `Catalogo/ICatalogoService.cs`, `Catalogo/CatalogoService.cs`, `Catalogo/EspecieResumenDto.cs`, `Catalogo/EspecieDetalleDto.cs`, `Catalogo/IEspecieRepositorio.cs`
- Crear: `src/INS.AccidenteOfidico.Datos/Repositorios/EspecieRepositorio.cs`
- Crear: `src/INS.AccidenteOfidico.Web/Controllers/SerpientesController.cs`, `Views/Serpientes/Index.cshtml`, `Views/Serpientes/Detalle.cshtml`, `Views/Shared/_TarjetaEspecie.cshtml`, `Views/Shared/_FiltroRiesgo.cshtml`
- Pruebas: `tests/INS.AccidenteOfidico.Pruebas.Unitarias/NormalizadorTextoTests.cs`, `CatalogoServiceTests.cs`; `tests/INS.AccidenteOfidico.Pruebas.Integracion/SerpientesTests.cs`

**Interfaces:**
- Produce: `public static string NormalizadorTexto.ParaBusqueda(string? texto)`: minúsculas, sin tildes ni diéresis, ñ → n, espacios recortados. `null` → `""`.
- Produce: `Task<IReadOnlyList<EspecieResumenDto>> ICatalogoService.ListarAsync(GrupoAnimal grupo, NivelRiesgo? nivel, string? busqueda, CancellationToken ct)` y `Task<EspecieDetalleDto?> ICatalogoService.ObtenerAsync(GrupoAnimal grupo, int id, CancellationToken ct)`.
- `EspecieResumenDto(int Id, string NombresComunes, string NombreCientifico, NivelRiesgo Nivel, string DescripcionNivel, string Departamentos, string? Imagen, bool PendienteValidacion)`.
- Rutas: `/Serpientes?nivel=G1&q=texto`, `/Serpientes/Detalle/{id:int}`.

- [ ] **Paso 1: Escribir las pruebas unitarias que fallan**

```csharp
[Theory]
[InlineData("Araña", "arana")]
[InlineData("  BOTHROPS  ", "bothrops")]
[InlineData("Mapaná", "mapana")]
[InlineData(null, "")]
public void ParaBusqueda_normaliza(string? entrada, string esperado)
    => Assert.Equal(esperado, NormalizadorTexto.ParaBusqueda(entrada));

[Fact]
public async Task ListarAsync_filtra_por_nivel_y_busqueda_sin_tildes()
{
    // repositorio falso con las 6 serpientes de la semilla
    var r = await _servicio.ListarAsync(GrupoAnimal.Serpiente, NivelRiesgo.G1, "mapana", default);
    Assert.Equal(new[] { "Bothrops asper" }, r.Select(e => e.NombreCientifico));
}
```

La búsqueda compara contra nombres comunes y nombre científico normalizados.

- [ ] **Paso 2: Escribir las pruebas de integración que fallan**
  - `Catalogo_muestra_seis_especies_y_cinco_niveles`: `GET /Serpientes` → 6 elementos `.tarjeta-especie` y 5 tarjetas de definición de nivel G1 a G5 con los textos del inventario (sección 3.3).
  - `Ficha_muestra_las_tres_pestanas`: `GET /Serpientes/Detalle/{id de Bothrops asper}` → contiene "General", "Hábitat", "Seguridad", "Hemotóxico" y "Antiveneno polivalente INS".
  - `Ficha_inexistente_responde_404`: `/Serpientes/Detalle/999` → 404 con el texto "No encontramos esa especie" y `a[href="tel:123"]`. `/Serpientes/Detalle/abc` → 404.
  - `Contenido_pendiente_muestra_aviso`: `GET /Serpientes` contiene "Contenido en validación por el INS".
- [ ] **Paso 3: Ejecutar y ver que fallan.**
- [ ] **Paso 4: Implementar** normalizador, servicio, repositorio (filtra en memoria tras traer el grupo, el catálogo es pequeño), controlador y vistas. Las pestañas de la ficha funcionan sin JavaScript (enlaces a anclas) y se mejoran con `tabs.js`. Imagen faltante → ilustración genérica local `wwwroot/img/serpiente-generica.svg` con `alt` = nombre común.
- [ ] **Paso 5: Ejecutar** → PASS.
- [ ] **Paso 6: Commit** `feat: catálogo de serpientes y ficha de especie`.

---

### Tarea 6: Catálogos de escorpiones y arañas

**Archivos:**
- Crear: `Controllers/EscorpionesController.cs`, `Controllers/AranasController.cs`, `Views/Escorpiones/Index.cshtml`, `Views/Aranas/Index.cshtml`
- Prueba: `tests/INS.AccidenteOfidico.Pruebas.Integracion/EscorpionesAranasTests.cs`

**Interfaces:**
- Consume: `ICatalogoService.ListarAsync` con `GrupoAnimal.Escorpion` y `GrupoAnimal.Arana`; reutiliza `_TarjetaEspecie` y `_FiltroRiesgo`.
- Rutas: `/Escorpiones?nivel=Alto&q=`, `/Aranas?nivel=&q=`.

- [ ] **Paso 1: Escribir las pruebas que fallan**
  - `Escorpiones_vacio_muestra_mensaje_y_filtros`: `GET /Escorpiones` → 200, contiene "No se encontraron escorpiones" y los cuatro niveles Bajo, Moderado, Alto, Muy alto con sus definiciones del inventario (sección 3.5).
  - `Aranas_vacio_muestra_mensaje_y_filtros`: igual con "No se encontraron arañas".
  - `Filtro_con_nivel_invalido_no_falla`: `GET /Escorpiones?nivel=Z` → 200 y muestra todos.
- [ ] **Paso 2: Ejecutar y ver que fallan.**
- [ ] **Paso 3: Implementar** controladores y vistas.
- [ ] **Paso 4: Ejecutar** → PASS.
- [ ] **Paso 5: Commit** `feat: catálogos de escorpiones y arañas`.

---

### Tarea 7: Primeros auxilios y prevención

**Archivos:**
- Crear: `Aplicacion/Contenido/IContenidoService.cs`, `Aplicacion/Contenido/ContenidoService.cs`, DTO `PrimerosAuxiliosDto`, `PrevencionDto`
- Crear: `Controllers/PrimerosAuxiliosController.cs`, `Controllers/PrevencionController.cs` y sus vistas
- Prueba: `tests/INS.AccidenteOfidico.Pruebas.Integracion/PrimerosAuxiliosPrevencionTests.cs`

**Interfaces:**
- Produce: `Task<PrimerosAuxiliosDto> IContenidoService.PrimerosAuxiliosAsync(CancellationToken ct)` y `Task<PrevencionDto> IContenidoService.PrevencionAsync(CancellationToken ct)`, leídos desde la base (tabla `ContenidoPagina` con clave y JSON, agregada a la migración en esta tarea).

- [ ] **Paso 1: Escribir las pruebas que fallan**
  - `PrimerosAuxilios_muestra_cuatro_pasos_y_listas`: 4 elementos `.paso`, 8 en `.lista-hacer`, 8 en `.lista-no-hacer`, contiene "NO hacer torniquetes ni ligaduras".
  - `Prevencion_muestra_campo_y_hogar`: contiene "En el Campo y Zonas Rurales", "En el Hogar" y "Las serpientes NO atacan, se defienden".
- [ ] **Paso 2: Ejecutar y ver que fallan.**
- [ ] **Paso 3: Implementar** tabla `ContenidoPagina` (migración `ContenidoPaginas`), servicio, controladores y vistas.
- [ ] **Paso 4: Ejecutar** → PASS.
- [ ] **Paso 5: Commit** `feat: primeros auxilios y prevención`.

---

### Tarea 8: Directorio de hospitales

**Archivos:**
- Crear: `Aplicacion/Hospitales/IHospitalService.cs`, `HospitalService.cs`, `HospitalDto.cs`, `IHospitalRepositorio.cs`; `Datos/Repositorios/HospitalRepositorio.cs`
- Crear: `Controllers/HospitalesController.cs`, `Views/Hospitales/Index.cshtml`
- Prueba: `tests/INS.AccidenteOfidico.Pruebas.Integracion/HospitalesTests.cs`

**Interfaces:**
- Produce: `Task<IReadOnlyList<HospitalDto>> IHospitalService.ListarAsync(string? codigoDepartamento, bool soloConAntiveneno, CancellationToken ct)`.
- `HospitalDto(int Id, string Nombre, string Municipio, string Departamento, string Direccion, string? Telefono, string Horario, int NivelAtencion, IReadOnlyList<string> Antivenenos, double? Latitud, double? Longitud)`.
- Ruta: `/Hospitales?departamento=23&antiveneno=true`.

- [ ] **Paso 1: Escribir las pruebas que fallan**
  - `Hospitales_lista_ocho_y_cuenta`: `GET /Hospitales` → 8 `.tarjeta-hospital` y el texto "8 hospitales encontrados".
  - `Filtro_por_departamento_cordoba`: `?departamento=23` → 2 tarjetas (Montería).
  - `Boton_llamar_y_como_llegar`: cada tarjeta con teléfono tiene `a[href^="tel:"]`; con coordenadas tiene enlace "Cómo llegar" a `https://www.openstreetmap.org/directions?to=` + lat, lon.
  - `Departamento_sin_hospitales_muestra_mensaje`: `?departamento=91` → "No hay hospitales registrados en este departamento" y los botones de emergencia.
- [ ] **Paso 2: Ejecutar y ver que fallan.**
- [ ] **Paso 3: Implementar.**
- [ ] **Paso 4: Ejecutar** → PASS.
- [ ] **Paso 5: Commit** `feat: directorio de hospitales con antiveneno`.

---

### Tarea 9: Centro de ayuda y centro educativo

**Archivos:**
- Crear: `Aplicacion/Ayuda/IAyudaService.cs`, `AyudaService.cs`, DTO `TerminoDto`, `PreguntaFrecuenteDto`, `ArticuloResumenDto`, `ArticuloDto`, `CuestionarioDto`, `ResultadoCuestionarioDto`
- Crear: `Controllers/CentroAyudaController.cs`, `Controllers/CentroEducativoController.cs` y sus vistas (`Index`, `Articulo`, `Cuestionario`, `Resultado`)
- Pruebas: `tests/INS.AccidenteOfidico.Pruebas.Unitarias/AyudaServiceTests.cs`, `tests/INS.AccidenteOfidico.Pruebas.Integracion/AyudaEducativoTests.cs`

**Interfaces:**
- Produce: `Task<IReadOnlyList<TerminoDto>> IAyudaService.GlosarioAsync(string? busqueda, string? categoria, CancellationToken ct)`, `Task<IReadOnlyList<PreguntaFrecuenteDto>> PreguntasAsync(string? busqueda, CancellationToken ct)`, `Task<ArticuloDto?> ArticuloAsync(string slug, CancellationToken ct)`, `Task<ResultadoCuestionarioDto> CalificarAsync(int idCuestionario, IReadOnlyDictionary<int, char> respuestas, CancellationToken ct)`.
- `ResultadoCuestionarioDto(int Correctas, int Total, IReadOnlyList<(int IdPregunta, bool Correcta, char RespuestaCorrecta)> Detalle)`.
- Rutas: `/CentroAyuda?pestana=glosario|preguntas|guia&q=`, `/CentroEducativo?pestana=articulos|cuestionarios`, `/CentroEducativo/Articulo/{slug}`, `/CentroEducativo/Cuestionario/{id:int}` (GET muestra el formulario, POST califica).

El cuestionario se responde en un solo formulario con todas sus preguntas y se califica en el servidor, para no depender de JavaScript.

- [ ] **Paso 1: Escribir las pruebas unitarias que fallan**
  - `CalificarAsync_cuenta_correctas`: con 5 preguntas y 3 respuestas correctas → `Correctas = 3`, `Total = 5`.
  - `CalificarAsync_pregunta_sin_responder_cuenta_como_incorrecta`.
  - `GlosarioAsync_busca_sin_tildes`: `"hemotoxico"` encuentra "Hemotóxico".
- [ ] **Paso 2: Escribir las pruebas de integración que fallan**
  - `CentroAyuda_tiene_tres_pestanas_y_trece_preguntas`.
  - `Guia_de_reporte_tiene_ocho_pasos`.
  - `Articulo_inexistente_responde_404`: `/CentroEducativo/Articulo/no-existe` → 404 con emergencias.
  - `Cuestionario_post_muestra_puntaje`: POST con respuestas → contiene "Respondiste correctamente".
  - `Glosario_unificado_sin_duplicados`: ningún término aparece dos veces.
- [ ] **Paso 3: Ejecutar y ver que fallan.**
- [ ] **Paso 4: Implementar.** El POST del cuestionario lleva token antifalsificación.
- [ ] **Paso 5: Ejecutar** → PASS.
- [ ] **Paso 6: Commit** `feat: centro de ayuda y centro educativo`.

---

### Tarea 10: Inicio y avisos

**Archivos:**
- Crear: `Aplicacion/Avisos/IAvisoService.cs`, `AvisoService.cs`, `AvisoDto.cs`
- Crear: `Controllers/InicioController.cs`, `Views/Inicio/Index.cshtml`, `Views/Shared/_Avisos.cshtml`, `wwwroot/lib/leaflet/` (1.9.x, archivos locales)
- Prueba: `tests/INS.AccidenteOfidico.Pruebas.Integracion/InicioTests.cs`

**Interfaces:**
- Produce: `Task<IReadOnlyList<AvisoDto>> IAvisoService.VigentesAsync(DateTimeOffset ahora, CancellationToken ct)`; `AvisoDto(string Titulo, NivelAviso Nivel, string Texto, DateTimeOffset Publicado, string? Departamento, string? Fuente)`.

El tablero de indicadores y el mapa con datos reales llegan en el plan 3. En este plan, la sección del tablero no se muestra (no se publican datos de demostración).

- [ ] **Paso 1: Escribir las pruebas que fallan**
  - `Inicio_tiene_cuatro_accesos_y_enlaces_ins`: enlaces a `/PrimerosAuxilios`, `/Serpientes`, `/Hospitales`, `/Prevencion`, `https://serpientes.ins.gov.co/` y `https://ofidismo.ins.gov.co/`.
  - `Inicio_no_muestra_datos_de_demostracion`: el HTML no contiene "Total Casos Reportados".
  - `Avisos_muestra_solo_vigentes_con_fuente`: con un aviso vencido y uno vigente en la base, solo aparece el vigente, con su fuente.
  - `Inicio_no_carga_recursos_de_cdn`: ningún `script[src]` ni `link[href]` empieza por `http`.
- [ ] **Paso 2: Ejecutar y ver que fallan.**
- [ ] **Paso 3: Implementar.** `Aviso` gana `DateTimeOffset? VigenteHasta` y `string? Fuente` (migración `AvisosVigencia`).
- [ ] **Paso 4: Ejecutar** → PASS.
- [ ] **Paso 5: Commit** `feat: inicio y avisos vigentes`.

---

### Tarea 11: Modelo del aplicativo y arquitectura técnica (documentos 03 y 05)

**Archivos:**
- Crear: `docs/03-modelo-aplicativo.md`, `docs/05-arquitectura-tecnica.md`
- Modificar: `docs/02-especificacion-requerimientos.md` (matriz de trazabilidad con las pruebas reales del plan 1)

- [ ] **Paso 1: Escribir el documento 03**: mapa de navegación de las vistas públicas en Mermaid, tabla de rutas (ruta, controlador, acción, historia) y capturas de cada vista tomadas de la aplicación en ejecución.
- [ ] **Paso 2: Escribir el documento 05**: diagrama de capas y dependencias entre proyectos, diagrama de despliegue (IIS, SQL Server, firewall), decisiones de arquitectura en formato ADR (MVC frente a Blazor y React, EF Core, semilla en JSON, sin CDN, cultura es-CO), configuración por ambiente y lista de paquetes con su versión y licencia.
- [ ] **Paso 3: Actualizar la matriz de trazabilidad** con el nombre de cada prueba del plan 1.
- [ ] **Paso 4: Verificar** que `dotnet test` pasa completo y que la cobertura de la capa de aplicación es de al menos 80 % (`dotnet test --collect:"XPlat Code Coverage"`).
- [ ] **Paso 5: Commit** `docs: modelo del aplicativo y arquitectura técnica`.
