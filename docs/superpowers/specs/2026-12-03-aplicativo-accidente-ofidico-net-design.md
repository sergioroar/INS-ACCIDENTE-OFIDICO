# Diseño: aplicativo de accidente ofídico en .NET para la OTIC del INS

**Fecha:** 3 de diciembre de 2026
**Autor:** Sergio Daniel Sánchez Pulido (SISP, INS)
**Estado:** borrador para aprobación, con los asuntos abiertos resueltos
**Insumos:** inventario funcional del prototipo en Base44 (`docs/01-inventario-prototipo-base44.md`), PETIC 2017 a 2023 del INS y propuesta a la Convocatoria Interna INS 2026 (versión 4).

## 1. Intención

El INS tiene un prototipo funcional del aplicativo hecho en Base44. Ese prototipo sirvió para probar la idea, pero la OTIC no puede alojarlo ni mantenerlo, porque está en una plataforma externa de bajo código, sin código fuente propio, sin control de acceso y sin cumplir los parámetros mínimos de seguridad de la entidad.

El propósito es reconstruir el aplicativo en la tecnología estándar del INS, .NET con SQL Server en tres capas, con la documentación completa que la OTIC exige para recibir un desarrollo. Así el aplicativo puede alojarse en el datacenter del INS, mantenerse con el equipo de la OTIC y servir de soporte tecnológico a la estrategia de adaptación comunitaria de la propuesta. Su nivel de madurez de partida (TRL 4) se acreditará sobre esta versión.

## 2. Objetivos, no objetivos y antiobjetivos

### Objetivos
1. Reproducir en .NET todas las funciones del prototipo inventariadas en el documento 01: 12 vistas, formulario de reporte por tipo de animal, catálogos, primeros auxilios, hospitales, prevención, centro de ayuda y centro educativo.
2. Cerrar las brechas que impiden la recepción por la OTIC: control de acceso por roles, autorización de tratamiento de datos, auditoría, cifrado y enmascaramiento, códigos oficiales de municipio y prestador.
3. Permitir que una persona registre un reporte sin conexión y que se envíe cuando vuelva la señal.
4. Permitir que un referente verifique cada reporte y lo oriente hacia la atención y la notificación institucional.
5. Entregar la documentación de la fábrica de software de la OTIC: requerimientos en historias de usuario, modelo de la aplicación, diseño de base de datos, arquitectura técnica, casos de prueba, manual de despliegue y manual de usuario.

### No objetivos
- No notifica al Sivigila ni reemplaza la ficha de notificación del evento 100.
- No se integra con ningún sistema de vigilancia. Sus reportes sirven para orientar e investigar y no constituyen notificación (decisión del 7 de diciembre de 2026, sección 13).
- No es una aplicación nativa de tiendas (Android o iOS). Es una aplicación web que se puede instalar en el teléfono desde el navegador.
- No genera alertas epidemiológicas automáticas ni modelos predictivos.

### Antiobjetivos (lo que haría fracasar el proyecto aunque funcione)
- Que la OTIC no pueda recibirlo por apartarse de su estándar (otro lenguaje, otro motor de base de datos, otra arquitectura).
- Que exponga datos personales de pacientes o reportantes a personas sin rol autorizado.
- Que una persona mordida demore su atención por usar el aplicativo. Las llamadas al 123 y a la línea toxicológica deben estar a un toque desde cualquier pantalla.
- Que se presente como un sistema de vigilancia paralelo al Sivigila.

## 3. Restricciones

| Restricción | Fuente |
|---|---|
| .NET y SQL Server, esquema de tres capas, aplicación web | PETIC, pág. 31 |
| Arquitectura técnica MVC | PETIC, pág. 62 |
| Alojamiento en el datacenter del INS, Windows Server e IIS | PETIC, págs. 30 a 32 |
| Metodología ágil Scrum, roles de gerente de proyecto, analista e ingeniero de desarrollo | PETIC, págs. 59 a 61 |
| Entregables mínimos: requerimientos, modelo del aplicativo web, diseño de base de datos, arquitectura técnica, construcción, capacitación y soporte | PETIC, pág. 60 |
| Herramientas: historias de usuario, cronograma de requerimientos, formatos de casos de prueba | PETIC, pág. 62 |
| Seguridad mínima: contraseñas cifradas, longitud mínima, sin contraseñas genéricas, auditoría de transacciones críticas, enmascaramiento de datos críticos, aceptación de la política de datos personales | PETIC, pág. 62 |
| Protección de datos personales | Ley 1581 de 2012 |
| Accesibilidad web en sitios del Estado | NTC 5854 y Resolución 1519 de 2020 de MinTIC |
| Conectividad baja en veredas, teléfonos de gama baja | Propuesta, sección 8.2 |
| Versión de .NET con soporte vigente | .NET 10 LTS, soporte hasta noviembre de 2028 |

## 4. Enfoques considerados

| Enfoque | A favor | En contra | Decisión |
|---|---|---|---|
| 1. ASP.NET Core MVC con vistas Razor generadas en el servidor, más un modo sin conexión para el formulario de reporte (service worker e IndexedDB) | Cumple al pie de la letra el estándar de la OTIC. Páginas livianas para conexiones lentas. El equipo de la OTIC lo mantiene sin aprender otra tecnología | El modo sin conexión cubre el formulario y el contenido de consulta guardado, no toda la aplicación | **Elegido por Sergio el 3 de diciembre de 2026** |
| 2. API ASP.NET Core más interfaz Blazor WebAssembly | Todo en C#. Mejor manejo sin conexión en toda la interfaz | Primera descarga de varios megas en el teléfono. Se aparta del MVC de la OTIC | Descartado |
| 3. API ASP.NET Core más interfaz React | Interfaz flexible | Introduce JavaScript como segundo lenguaje principal, que la OTIC no usa | Descartado |

## 5. Arquitectura

### 5.1 Capas y proyectos

Solución `INS.AccidenteOfidico.sln` con cuatro proyectos, siguiendo las tres capas del PETIC:

| Proyecto | Capa | Contenido |
|---|---|---|
| `INS.AccidenteOfidico.Web` | Presentación | ASP.NET Core MVC: controladores, vistas Razor, áreas `Publico`, `Reportante` y `Gestion`, archivos estáticos, service worker y manifiesto |
| `INS.AccidenteOfidico.Aplicacion` | Lógica de negocio | Servicios, reglas de validación, modelos de vista (DTO), interfaces de repositorio |
| `INS.AccidenteOfidico.Datos` | Acceso a datos | Entity Framework Core 10, `DbContext`, configuraciones, migraciones, repositorios, datos semilla |
| `INS.AccidenteOfidico.Dominio` | Transversal | Entidades y enumeraciones, sin dependencias |

Proyectos de prueba: `INS.AccidenteOfidico.Pruebas.Unitarias` (xUnit) y `INS.AccidenteOfidico.Pruebas.Integracion` (xUnit con `WebApplicationFactory` y SQL Server en contenedor).

### 5.2 Despliegue

Servidor de aplicaciones Windows Server con IIS y el ASP.NET Core Hosting Bundle 10. Base de datos en el clúster SQL Server del INS. Publicación hacia internet a través del firewall Palo Alto del INS con certificado TLS. Ambientes: desarrollo, pruebas y producción, con cadenas de conexión y secretos fuera del código (variables de entorno o el almacén que defina la OTIC).

### 5.3 Modo sin conexión

- Manifiesto web para instalar el aplicativo en la pantalla de inicio del teléfono.
- Service worker que guarda en caché las páginas de consulta (primeros auxilios, prevención, catálogo de serpientes, hospitales del departamento del usuario) y los recursos estáticos.
- El formulario de reporte guarda el borrador en IndexedDB si no hay conexión y muestra el estado "pendiente de envío".
- Al recuperar la conexión, el navegador envía los reportes pendientes a `POST /api/reportes/sincronizar`. Cada reporte lleva un identificador único generado en el teléfono para evitar duplicados.
- Este es el único punto con JavaScript propio. Se escribe en JavaScript plano, sin marcos, en un solo archivo documentado.

### 5.4 Roles y acceso

| Rol | Cómo entra | Qué puede hacer |
|---|---|---|
| Visitante | Sin cuenta | Consultar catálogos, primeros auxilios, hospitales, prevención, centro de ayuda y centro educativo. Llamar al 123 y a la línea toxicológica |
| Reportante | Registro con nombre, celular y contraseña, aceptación de la política de datos | Todo lo anterior, enviar reportes y ver el estado de sus reportes |
| Referente | Cuenta institucional | Ver y verificar los reportes de su departamento o municipio, registrar la orientación dada |
| Administrador de contenido | Cuenta institucional | Editar catálogos, hospitales, contenidos educativos y avisos |
| Administrador del sistema | Cuenta institucional | Gestionar usuarios, roles, parámetros y consultar la auditoría |

Autenticación con ASP.NET Core Identity sobre SQL Server para todos los roles en la primera versión, con contraseñas cifradas (PBKDF2 de Identity), longitud mínima de 10 caracteres y bloqueo tras 5 intentos fallidos. El diseño deja preparada la autenticación con cuentas institucionales de Microsoft (Entra ID, por el licenciamiento Office 365 del INS) para los roles institucionales, a activar si la OTIC lo autoriza.

## 6. Funciones

### 6.1 Paridad con el prototipo
Todas las vistas del inventario (sección 2 del documento 01), con las mismas secciones y contenidos, en español de Colombia, y con estos ajustes:
- Un solo glosario, que une el del centro de ayuda y el del centro educativo.
- El tablero de inicio muestra datos reales agregados de los reportes verificados, sin datos personales.
- El mapa de inicio muestra reportes verificados agregados por municipio, no puntos exactos.
- Los catálogos de escorpiones y arañas se publican vacíos hasta que la Dirección de Producción entregue el contenido.
- Las notificaciones se convierten en avisos que publica el administrador de contenido, con fecha y fuente.

### 6.2 Formulario de reporte
Conserva todos los campos del prototipo (documento 01, sección 3.11) y agrega:
- Hora aproximada del incidente.
- Municipio por lista con código DIVIPOLA, filtrada por departamento.
- Área de ocurrencia: cabecera, centro poblado o rural disperso, igual que en la ficha del evento 100.
- Hospital por lista del directorio con código REPS, con la opción "Otro" en texto libre.
- Casilla obligatoria de autorización de tratamiento de datos con enlace a la política.
- Estado del reporte: Pendiente de envío (solo en el teléfono), Recibido, En verificación, Verificado, Descartado.

### 6.3 Verificación por referentes
Bandeja de reportes por departamento y municipio, con filtros por estado y fecha. El referente abre un reporte, registra si se verificó, la orientación dada (atención, notificación al Sivigila por la IPS, sin acción) y una observación. Cada cambio queda en la auditoría.

### 6.4 Administración de contenido
Pantallas para crear y editar serpientes, escorpiones, arañas, hospitales, artículos, glosario, preguntas frecuentes, cuestionarios y avisos, con carga de imágenes guardadas en el servidor del INS.

## 7. Modelo de datos (resumen)

| Entidad | Campos principales |
|---|---|
| `Reporte` | Id, IdCliente (GUID del teléfono), TipoAnimal, FechaIncidente, HoraIncidente, CodigoDepartamento, CodigoMunicipio, AreaOcurrencia, Gravedad, Latitud, Longitud, EdadPaciente, Genero, ParteCuerpo, IdHospital, HospitalOtro, Descripcion, Estado, IdReportante, FechaRecepcion |
| `ReporteSerpiente` | IdReporte, ColorPatron, Tamano, EspecieDeclarada, GrupoDeclarado |
| `ReporteEscorpion` | IdReporte, ColorGeneral, ColorCola, ColorAguijon, Tamano, TenazasGrandes |
| `ReporteArana` | IdReporte, Color, Tamano, Marcas, TipoTela, EspecieDeclarada |
| `ReporteOtro` | IdReporte, DescripcionAnimal, Color, Tamano |
| `Verificacion` | Id, IdReporte, IdReferente, Fecha, Resultado, Orientacion, Observacion |
| `Especie` | Id, Grupo (Serpiente, Escorpión, Araña), NombresComunes, NombreCientifico, NivelRiesgo, DescripcionRiesgo, TipoVeneno, DescripcionVeneno, TamanoPromedio, Actividad, Sintomas, Identificacion, Habitat, Comportamiento, Alimentacion, AntivenenoRecomendado, Imagen |
| `EspecieDepartamento` | IdEspecie, CodigoDepartamento |
| `Hospital` | Id, CodigoREPS, Nombre, CodigoMunicipio, Direccion, Telefono, Horario, NivelAtencion, Latitud, Longitud |
| `HospitalAntiveneno` | IdHospital, TipoAntiveneno |
| `Departamento`, `Municipio` | Código DIVIPOLA y nombre |
| `Articulo`, `TerminoGlosario`, `PreguntaFrecuente`, `Cuestionario`, `PreguntaCuestionario`, `Aviso` | Contenidos educativos y de ayuda |
| `Usuario`, `Rol` y tablas de Identity | Cuentas, con celular y nombre enmascarados para roles sin permiso |
| `ConsentimientoDatos` | IdUsuario, VersionPolitica, FechaAceptacion, IP |
| `Auditoria` | Id, Fecha, IdUsuario, Accion, Entidad, IdRegistro, ValoresAnteriores, ValoresNuevos |

Los datos personales (nombre y celular del reportante, edad y género del paciente) se enmascaran en las vistas para quien no tenga rol de referente o administrador del sistema. Las columnas de nombre y celular se cifran en la base de datos.

## 8. Seguridad

- Parámetros mínimos del PETIC (sección 3), implementados con Identity, auditoría por interceptor de EF Core y cifrado de columnas.
- HTTPS obligatorio, cabeceras de seguridad (HSTS, CSP, X-Content-Type-Options), protección CSRF en todos los formularios.
- Limitación de frecuencia en registro, inicio de sesión y envío de reportes.
- Verificación con OWASP ASVS nivel 2 antes del paso a producción.
- Registro de eventos con Serilog hacia archivo y hacia el visor de eventos de Windows.

## 9. Exportación de reportes

- El reporte verificado se puede exportar en JSON y CSV con las variables mapeadas a la ficha del evento 100, para análisis de la investigación. La exportación no incluye datos de contacto del reportante.
- No hay integración con el Sivigila ni con otros sistemas de vigilancia.

## 10. Documentación que se entrega

Organizada según los pasos mínimos del PETIC, en la carpeta `docs/` del repositorio:

| # | Documento | Contenido |
|---|---|---|
| 01 | Inventario del prototipo | Ya elaborado |
| 02 | Especificación de requerimientos | Historias de usuario con criterios de aceptación, requerimientos no funcionales y matriz de trazabilidad |
| 03 | Modelo del aplicativo web | Mapa de navegación, prototipos de pantallas y flujos |
| 04 | Diseño de base de datos | Diagrama entidad relación, diccionario de datos y scripts |
| 05 | Arquitectura técnica | Capas, componentes, despliegue y decisiones de arquitectura |
| 06 | Plan y casos de prueba | Formato ISO/IEC/IEEE 29119-3, unitarias, de integración, funcionales, de seguridad y de accesibilidad |
| 07 | Manual de despliegue y operación | Requisitos del servidor, instalación en IIS, migraciones, respaldo y monitoreo |
| 08 | Manual de usuario | Uno por rol |
| 09 | Política de tratamiento de datos | Borrador para revisión de la Oficina Jurídica |
| 10 | Plan de capacitación y transferencia a la OTIC | Sesiones, materiales y acta de entrega |

## 11. Calidad

- Desarrollo guiado por pruebas en la capa de aplicación.
- Integración continua en GitHub Actions: compilación, pruebas y análisis estático en cada cambio.
- Cobertura mínima de 80 % en la capa de aplicación.
- Accesibilidad verificada con axe y revisión manual de contraste y navegación con teclado.
- Revisión de código antes de integrar cada cambio a la rama principal.

## 12. Lo que se deja al constructor

- Nombres internos de clases y métodos, organización de carpetas dentro de cada proyecto.
- Diseño visual detallado, siguiendo la línea gráfica del INS y la del prototipo.
- Elección de librerías menores (validación, mapas con Leaflet, gráficos con Chart.js).

- Decisiones tomadas por el autor del diseño, a confirmar en la revisión:
    - El registro del reportante no verifica el celular por SMS en la primera versión.
    - Sin conexión, el borrador se guarda en el teléfono aunque la sesión haya expirado. Se envía cuando haya conexión y sesión activa.
    - Sin conexión no se muestra el mapa (las teselas de OpenStreetMap requieren internet). Se guardan las coordenadas del GPS y se pide confirmar el punto al recuperar la señal.
    - El contenido inicial (especies, hospitales, textos) se carga como datos semilla a partir del inventario del prototipo, marcado como pendiente de validación por la Dirección de Producción.

## 13. Decisiones de Sergio sobre los asuntos abiertos (3 de diciembre de 2026)

1. **Alcance de la primera versión.** El reporte de avistamientos, la carga de fotografías y el catálogo de especies del territorio de estudio no entran en la primera versión. Quedan para el OE3 de la propuesta, donde se definen con la comunidad y se implementan sobre esta versión. El modelo de datos no los incluye todavía.
2. **Origen y validación del contenido.** La Dirección de Producción, con el Grupo de Investigación en Animales Ponzoñosos y sus Venenos, entrega y valida las especies, los hospitales con antiveneno y los textos de primeros auxilios, prevención y centro educativo. Mientras tanto, los datos semilla se toman del prototipo y se marcan como pendientes de validación.
3. **Repositorio.** Por ahora el código vive en el repositorio personal `sergioroar/INS-ACCIDENTE-OFIDICO`. El traslado a un repositorio de la OTIC se hace en la transferencia (documento 10).
4. **Sin integración con vigilancia (7 de diciembre de 2026).** Se retira la integración con la Red de Vigilancia Epidemiológica Basada en Comunidad (REVCom) del Sivigila 4.0. El aplicativo mantiene su propio formulario de reporte y no notifica a ningún sistema.
5. **Territorio de estudio (7 de diciembre de 2026).** El municipio es San Vicente de Chucurí (Santander), código DIVIPOLA 68689.
