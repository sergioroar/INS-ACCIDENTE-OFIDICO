# 04. Diseño de la base de datos

| Campo | Valor |
|---|---|
| Documento | Diseño de base de datos del aplicativo de prevención y orientación ante el accidente ofídico |
| Motor | SQL Server 2022 (esquema `dbo`), acceso con Entity Framework Core 10 |
| Fuente de verdad | Las migraciones en `src/INS.AccidenteOfidico.Datos/Migraciones` |
| Script entregable a OTIC | `docs/sql/esquema-aplicativo.sql` (idempotente, generado en CI) |
| Estado | Plan 1, tareas 3, 7 y 10: modelo de contenidos públicos. Se amplía en los planes 2 y 3 |

## 1. Criterios de diseño

1. **Tercera forma normal** para la información consultable por filtros: geografía, especies por departamento, antivenenos por hospital.
2. **Listas sin consulta propia en JSON** (`nvarchar(max)`): nombres comunes, síntomas, pasos, opciones de cuestionario y secciones de artículo. Se leen siempre completas con su registro padre y nunca se filtran por su contenido. Esto evita seis tablas hijas sin valor de consulta.
3. **Enumeraciones guardadas como texto** (`Grupo`, `Nivel`, `Tipo`, `Categoria`). El dato se entiende sin el código fuente y resiste el reordenamiento de los `enum`.
4. **Códigos DIVIPOLA como llave natural** de departamentos (`nchar(2)`) y municipios (`nchar(5)`). Son los códigos de DANE que usan el Sivigila y el REPS, lo que facilita cruzar los datos con ellos en el análisis.
5. **`PendienteValidacion` en todo contenido sanitario.** Ningún texto de la semilla está validado todavía por la Dirección de Producción y el Grupo de Investigación de Animales Venenosos. La interfaz muestra la marca hasta que se valide (HU-33, plan 4).
6. **Semilla idempotente.** `CargadorSemilla.CargarAsync` llena cada tabla solo si está vacía, así que puede ejecutarse en cada despliegue.

## 2. Diagrama entidad-relación

```mermaid
erDiagram
    Departamento ||--o{ Municipio : contiene
    Departamento ||--o{ EspecieDepartamento : "presencia de"
    Especie ||--o{ EspecieDepartamento : "se distribuye en"
    Municipio ||--o{ Hospital : ubica
    Hospital ||--o{ HospitalAntiveneno : dispone
    Cuestionario ||--o{ PreguntaCuestionario : contiene
    Departamento |o--o{ Aviso : "dirigido a"
    ContenidoPagina { nvarchar Clave PK
                      json Json
                      bit PendienteValidacion }

    Departamento { nchar2 Codigo PK
                   nvarchar Nombre }
    Municipio { nchar5 Codigo PK
                nvarchar Nombre
                nchar2 CodigoDepartamento FK }
    Especie { int Id PK
              nvarchar Slug UK
              nvarchar Grupo
              nvarchar Nivel
              json NombresComunes
              json Sintomas
              json PasosSiLaEncuentra
              bit PendienteValidacion }
    EspecieDepartamento { int IdEspecie PK
                          nchar2 CodigoDepartamento PK }
    DefinicionNivel { nvarchar Grupo PK
                      nvarchar Nivel PK
                      nvarchar Descripcion }
    Hospital { int Id PK
               nvarchar CodigoREPS
               nchar5 CodigoMunicipio FK
               int NivelAtencion
               float Latitud
               float Longitud }
    HospitalAntiveneno { int IdHospital PK
                         nvarchar Tipo PK }
    Articulo { int Id PK
               nvarchar Slug UK
               json Secciones }
    TerminoGlosario { int Id PK
                      nvarchar Termino UK }
    PreguntaFrecuente { int Id PK
                        nvarchar Categoria
                        int Orden }
    Cuestionario { int Id PK
                   nvarchar Titulo }
    PreguntaCuestionario { int Id PK
                           int IdCuestionario FK
                           json Opciones
                           nchar1 Correcta }
    Aviso { int Id PK
            nvarchar Nivel
            nchar2 CodigoDepartamento
            datetimeoffset Publicado
            datetimeoffset VigenteHasta
            nvarchar Fuente }
```

`Aviso.CodigoDepartamento` es nulo cuando el aviso es nacional. No lleva llave foránea para que un aviso nacional no dependa de la tabla de geografía.

## 3. Diccionario de datos

### 3.1 Geografía (DIVIPOLA)

| Tabla | Columna | Tipo | Nulo | Descripción |
|---|---|---|---|---|
| Departamento | Codigo | nchar(2) | No | Código DANE del departamento. Llave primaria |
| | Nombre | nvarchar(80) | No | Nombre oficial |
| Municipio | Codigo | nchar(5) | No | Código DANE del municipio. Llave primaria |
| | Nombre | nvarchar(80) | No | Nombre oficial |
| | CodigoDepartamento | nchar(2) | No | Llave foránea a Departamento |

Fuente de la semilla: DANE, DIVIPOLA según proyecciones de población municipales; 33 departamentos y 1.123 municipios (`Semilla/divipola.csv`).

### 3.2 Especies de importancia médica

| Tabla | Columna | Tipo | Nulo | Descripción |
|---|---|---|---|---|
| Especie | Id | int identidad | No | Llave primaria |
| | Slug | nvarchar(80) | No | Identificador de la URL (`/Serpientes/Detalle/{slug}`). Único |
| | Grupo | nvarchar(20) | No | Serpiente, Escorpion o Arana |
| | NombresComunes | nvarchar(max) JSON | No | Lista de nombres regionales |
| | NombreCientifico | nvarchar(120) | No | Binomio científico |
| | Nivel | nvarchar(20) | No | G1 a G5 para serpientes; Bajo a MuyAlto para escorpiones y arañas |
| | EtiquetaNivel | nvarchar(80) | No | Texto que se muestra en la ficha |
| | DescripcionRiesgo | nvarchar(400) | No | Explicación del nivel |
| | TipoVeneno, DescripcionVeneno | nvarchar(40), nvarchar(400) | Sí | Acción del veneno |
| | TamanoPromedio, Actividad, DescripcionActividad | nvarchar | Sí | Datos de la ficha |
| | Sintomas | nvarchar(max) JSON | No | Lista de síntomas |
| | Identificacion, Habitat, Comportamiento, Alimentacion | nvarchar(max) | Sí | Textos de la ficha |
| | AntivenenoRecomendado | nvarchar(120) | Sí | Antiveneno de referencia |
| | PasosSiLaEncuentra | nvarchar(max) JSON | No | Pasos de prevención ante el encuentro |
| | Imagen | nvarchar(260) | Sí | Ruta relativa de la imagen |
| | PendienteValidacion | bit | No | 1 mientras no lo valide la Dirección de Producción |
| EspecieDepartamento | IdEspecie, CodigoDepartamento | int, nchar(2) | No | Presencia de la especie por departamento. Llave compuesta |
| DefinicionNivel | Grupo, Nivel | nvarchar(20) | No | Llave compuesta |
| | Descripcion | nvarchar(200) | No | Significado de cada nivel de riesgo |

### 3.3 Red de atención

| Tabla | Columna | Tipo | Nulo | Descripción |
|---|---|---|---|---|
| Hospital | Id | int identidad | No | Llave primaria |
| | CodigoREPS | nvarchar(20) | Sí | Código de habilitación en REPS. Pendiente de captura |
| | Nombre, Direccion, Horario | nvarchar | No | Datos de contacto |
| | CodigoMunicipio | nchar(5) | No | Llave foránea a Municipio |
| | Telefono | nvarchar(30) | Sí | Pendiente de captura |
| | NivelAtencion | int | No | Nivel de complejidad de la IPS (1 a 4) |
| | Latitud, Longitud | float | Sí | Pendientes de captura |
| | PendienteValidacion | bit | No | 1 mientras no se verifique la disponibilidad |
| HospitalAntiveneno | IdHospital, Tipo | int, nvarchar(30) | No | Antivenenos reportados: Polivalente, Anticrotalico, Anticoral, Antiescorpionico, Antiloxoscelico |

### 3.4 Contenido educativo

| Tabla | Columna | Tipo | Nulo | Descripción |
|---|---|---|---|---|
| Articulo | Slug | nvarchar(80) | No | Identificador de la URL. Único |
| | Titulo, Resumen, Categoria, Introduccion | nvarchar | No | Texto del artículo |
| | MinutosLectura, Destacado | int, bit | No | Presentación |
| | Secciones | nvarchar(max) JSON | Sí | Lista de secciones `{Titulo, Puntos[]}` |
| TerminoGlosario | Termino | nvarchar(80) | No | Único |
| | Categoria, Definicion | nvarchar | No | Clasificación y definición |
| PreguntaFrecuente | Categoria | nvarchar(20) | No | Grupo de la pregunta en el centro de ayuda |
| | Orden | int | No | Orden de presentación |
| | Pregunta, Respuesta | nvarchar(300), nvarchar(1000) | No | Contenido |
| Cuestionario | Titulo, Descripcion | nvarchar | No | Cuestionario de autoevaluación |
| PreguntaCuestionario | IdCuestionario | int | No | Llave foránea, borrado en cascada |
| | Orden, Enunciado | int, nvarchar(300) | No | Pregunta |
| | Opciones | nvarchar(max) JSON | No | Opciones A a D en orden |
| | Correcta | nvarchar(1) | No | Letra de la opción correcta |
| | Explicacion | nvarchar(600) | No | Retroalimentación |
| Aviso | Titulo, Texto | nvarchar | No | Contenido del aviso |
| | Nivel | nvarchar(20) | No | Urgente, Media o Info |
| | CodigoDepartamento | nchar(2) | Sí | Nulo para avisos nacionales |
| | Publicado | datetimeoffset | No | Fecha de publicación; un aviso con fecha futura no se muestra todavía |
| | VigenteHasta | datetimeoffset | Sí | Fin de la vigencia; null si no vence |
| | Fuente | nvarchar(200) | Sí | Fuente oficial del aviso (boletín, circular, alerta) |

Índice `IX_Aviso_Publicado_VigenteHasta` para la consulta de avisos vigentes.

| ContenidoPagina | Clave | nvarchar(40) | No | Llave primaria: `primeros-auxilios`, `prevencion`, `guia-reporte` |
| | Json | nvarchar(max) JSON | No | Contenido estructurado de la página (pasos, listas, grupos de medidas) |

Todas las tablas de contenido tienen `PendienteValidacion bit NOT NULL`.

`ContenidoPagina` guarda en JSON las páginas cuya estructura es fija pero cuyo texto edita la Dirección de Producción. El servicio `ContenidoService` las convierte en objetos tipados; el editor del plan 4 validará el JSON contra la misma estructura antes de guardar.

## 4. Ampliaciones previstas

| Momento | Cambio |
|---|---|
| Plan 2 | Tablas de ASP.NET Core Identity, `Reporte`, `Auditoria`, `AceptacionPolitica` |
| Plan 3 | Estados de verificación de reportes |

Cada cambio se entrega como una migración nueva y el script `docs/sql/esquema-aplicativo.sql` se regenera en CI.

## 5. Cómo se generan las migraciones

La red de desarrollo no alcanza NuGet, así que `dotnet ef` corre en GitHub Actions (`.github/workflows/migracion.yml`). Un commit cuyo mensaje contenga `[migracion:Nombre]` crea la migración `Nombre`, regenera el script idempotente y los sube a la misma rama. En el entorno de OTIC se aplica el script con `sqlcmd` o se ejecuta `dotnet ef database update` desde una máquina con acceso al servidor.
