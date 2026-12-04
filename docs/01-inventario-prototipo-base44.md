# Inventario funcional del prototipo en Base44

**Aplicativo:** Vigilancia Ofídica Colombia (nombre de trabajo en pantalla: TOXINS Colombia)
**URL revisada:** https://serpiente-vigila-col.base44.app/
**Fecha de revisión:** 3 de diciembre de 2026
**Método:** navegación de todas las vistas en Chrome de escritorio (1440 × 778 px). No se envió ningún formulario. No se tuvo acceso al código fuente: el repositorio `sergioroar/INS-ACCIDENTE-OFIDICO` está vacío y no fue posible leer los esquemas de datos directamente.
**Uso de este documento:** línea base funcional para la reconstrucción en .NET y para la actividad A3.1 de la propuesta.

## 1. Datos técnicos observados

| Elemento | Observación |
|---|---|
| Plataforma | Base44 (aplicación web de bajo código). Identificador de la app: `698d436b659ecfb35754a94f` |
| Tipo de aplicación | Aplicación web adaptable con manifiesto (`manifest.json`). No se verificó instalación como PWA ni funcionamiento sin conexión |
| Entidades de datos que consulta | `Incidente` (ordenada por fecha de creación, límite 100), `Serpiente`, `Hospital` |
| Mapas | Leaflet con teselas de OpenStreetMap |
| Idioma declarado en el HTML | `en` (debe ser `es-CO`) |
| Autenticación | No hay inicio de sesión. Todas las vistas y el formulario de reporte son públicos |
| Analítica | Envía eventos a `/analytics/track/batch` de Base44 |
| Pie de página | © 2024 TOXINS Colombia, Sistema de Vigilancia de Animales Ponzoñosos |

## 2. Mapa de vistas

| Ruta | Vista | En el menú |
|---|---|---|
| `/Home` | Inicio y tablero | Sí |
| `/Serpientes` | Catálogo de serpientes | Sí |
| `/DetalleSerpiente?id=…` | Ficha de especie (3 pestañas) | No, desde el catálogo |
| `/Escorpiones` | Catálogo de escorpiones | Sí |
| `/Aranas` | Catálogo de arañas | Sí |
| `/PrimerosAuxilios` | Primeros auxilios | Sí |
| `/Hospitales` | Directorio de hospitales | Sí |
| `/Prevencion` | Prevención | Sí |
| `/CentroAyuda` | Glosario, preguntas frecuentes y guía de reporte | Sí |
| `/ReportarIncidente` | Formulario de reporte | Sí |
| `/Educacion` | Centro educativo: artículos, glosario y cuestionarios | No, solo un botón de la portada |
| `/Articulo?id=…` | Artículo (ids: campo, hogar, excursion, ninos, trabajo) | No, desde el centro educativo |

Elementos globales: barra superior con las 9 secciones, campana de notificaciones con contador, cambio a modo oscuro, enlaces a Libro digital (https://serpientes.ins.gov.co/) y Geovisor (https://ofidismo.ins.gov.co/), botón Volver en vistas internas, pie con enlaces rápidos, recursos externos y línea 123.

## 3. Detalle por vista

### 3.1 Inicio (`/Home`)
- Portada con botones Reportar incidente, Emergencias 123 (`tel:123`) y Línea toxicológica del INS 018000 916012 (`tel:018000916012`).
- Cuatro accesos: Primeros auxilios, Identificar serpientes, Hospitales y Prevención.
- Indicadores: total de casos reportados (5), casos graves (2, con variación frente al mes anterior), casos activos (1) y departamentos afectados (5).
- Gráfico de tendencia anual por mes (total y graves) y gráfico de barras de casos por departamento (Antioquia, Meta, Córdoba, Santander, Cesar). Los valores de los gráficos (hasta 220) no coinciden con el total de 5: son datos de demostración.
- Mapa de incidentes con filtros por tipo de animal (Todos, Serpientes, Escorpiones, Arañas) y por departamento. No muestra marcadores.
- Bloques "Conoce las especies venenosas de Colombia" (dice que el país tiene más de 270 especies de serpientes y cerca de 50 venenosas) y "Más allá de las serpientes" con botones Ver Geovisor INS y Centro Educativo.

### 3.2 Notificaciones (campana)
- Panel con botón "Activar notificaciones" y "Limpiar todo".
- Tres avisos de ejemplo, cada uno con título, nivel (Urgente, Media, Info), texto, hora relativa y departamento: alerta epidemiológica en zona rural de Antioquia, temporada de lluvias y nuevo centro de atención con antiveneno.

### 3.3 Catálogo de serpientes (`/Serpientes`)
- Buscador por nombre y filtro por grupo: Todas, G1 a G5.
- Definición de grupos: G1 muerden frecuentemente con envenenamiento grave y potencialmente mortal. G2 muerden frecuentemente pero rara vez causan casos graves. G3 muerden rara vez pero pueden causar casos mortales. G4 muerden rara vez, sin envenenamientos significativos. G5 sin mordeduras ni envenenamientos documentados.
- Seis especies: *Porthidium nasutum* (G2), *Bothrops atrox* (G1), *Micrurus mipartitus* (G1), *Lachesis muta* (G3), *Crotalus durissus* (G1) y *Bothrops asper* (G1).
- Cada tarjeta muestra imagen, nombres comunes, nombre científico, peligrosidad y departamentos. Cuatro de las seis imágenes no cargan.

### 3.4 Ficha de especie (`/DetalleSerpiente`)
Ejemplo revisado: *Bothrops asper*.
- **General:** grupo, nivel de peligrosidad, tipo de veneno con explicación, tamaño promedio, actividad (crepuscular) con explicación, síntomas de envenenamiento y características de identificación.
- **Hábitat:** departamentos de distribución, hábitat natural, comportamiento y alimentación.
- **Seguridad:** antiveneno recomendado, cinco pasos si se encuentra la especie, qué hacer en caso de mordedura y botones Llamar 123 y Ver primeros auxilios.

### 3.5 Catálogos de escorpiones y arañas (`/Escorpiones`, `/Aranas`)
- Buscador y filtro por nivel de riesgo: Bajo, Moderado, Alto y Muy alto, cada uno con su definición.
- Ninguno tiene especies cargadas: muestran "No se encontraron escorpiones" y "No se encontraron arañas".

### 3.6 Primeros auxilios (`/PrimerosAuxilios`)
- Llamado a emergencias 123 y mensaje de que las primeras 2 horas son críticas.
- Cuatro pasos de emergencia, 8 acciones que sí se deben hacer, 8 que no y signos locales y sistémicos de envenenamiento.

### 3.7 Hospitales (`/Hospitales`)
- Filtro Todos o Solo con antiveneno, contador de resultados.
- Cada tarjeta: nombre, municipio y departamento, distintivo de antiveneno, dirección, horario, nivel de atención, antivenenos disponibles (polivalente, anticrotálico, anticoral del INS), botones Llamar y Cómo llegar.
- Ocho hospitales de demostración, ninguno de Tierralta.

### 3.8 Prevención (`/Prevencion`)
- Mensaje "El 90 % de los accidentes ofídicos son prevenibles" (sin fuente).
- En el campo: caminar con precaución, linterna de noche, vestimenta y observar antes de actuar. En el hogar: limpieza, control del entorno y precauciones adicionales. Cierre: las serpientes no atacan, se defienden.

### 3.9 Centro de ayuda (`/CentroAyuda`)
- Buscador y tres pestañas.
- **Glosario:** 14 términos con categoría (Antiveneno, Citotóxico, Hemotóxico, Neurotóxico, Edema, Necrosis, Parestesia, Foseta loreal, Quelíceros, Telson, Ofidismo, Escorpionismo, Loxoscelismo, Inmunoterapia).
- **Preguntas frecuentes:** 13 preguntas con respuesta, en cuatro grupos: Prevención (3), Emergencia (4), Identificación (3) y Tratamiento (3).
- **Guía de reporte:** 8 pasos, desde asegurar el área hasta enviar el reporte.

### 3.10 Centro educativo (`/Educacion` y `/Articulo`)
- Buscador y tres pestañas.
- **Artículos:** 5 guías con categoría y tiempo de lectura: zonas rurales y campo (destacado, 8 min), hogar (6 min), excursionistas (7 min), niños (5 min) y seguridad laboral (10 min).
- **Glosario:** 16 términos en 6 categorías (General, Tratamiento, Síntomas, Veneno, Anatomía, Taxonomía). Es distinto del glosario del centro de ayuda.
- **Quiz:** 3 cuestionarios (conocimientos básicos 5 preguntas, identificación 4, prevención avanzada 4). Preguntas de opción múltiple A a D con barra de progreso y botón Confirmar respuesta.

### 3.11 Reportar incidente (`/ReportarIncidente`)
Campos comunes:

| Campo | Tipo | Obligatorio | Valores |
|---|---|---|---|
| Tipo de animal | Selección por botones | Sí | Serpiente (por defecto), Escorpión, Araña, Otro |
| Fecha del incidente | Fecha | Sí | Hoy por defecto |
| Departamento | Lista | Sí | 33 departamentos y Bogotá D.C. |
| Municipio | Texto libre | No | — |
| Gravedad | Lista | Sí | Leve, Moderado (por defecto), Grave, Fatal |
| Ubicación | Mapa con clic, o casilla "Usar mi ubicación actual" | No | Coordenadas |
| Edad del paciente | Número | No | Años |
| Género | Lista | No | Masculino, Femenino, Otro |
| Parte del cuerpo | Lista | No | Mano, Pie, Pierna, Brazo, Torso, Cabeza, Otro |
| Hospital de atención | Texto libre | No | — |
| Descripción adicional | Texto largo | No | — |

Campos según el tipo de animal:

| Tipo | Campos |
|---|---|
| Serpiente | Color o patrón, tamaño (< 30 cm, 30 a 100 cm, > 100 cm), especie si la conoce, grupo de importancia médica (G1 a G5 o desconocido) |
| Escorpión | Color general, color de la cola, color del aguijón, tamaño (< 5 cm, 5 a 10 cm, > 10 cm), casilla de tenazas grandes |
| Araña | Color, tamaño con patas (< 2 cm, 2 a 5 cm, > 5 cm), marcas o patrones, tipo de tela (irregular, circular, embudo, sin tela, no sabe), especie si la conoce |
| Otro | Descripción del animal, color, tamaño |

El botón Enviar reporte permanece desactivado hasta completar los obligatorios. No hay campo de fotografía, ni hora del accidente, ni datos de contacto de quien reporta, ni consentimiento de tratamiento de datos.

## 4. Brechas y defectos observados

| # | Hallazgo | Tipo |
|---|---|---|
| 1 | No hay autenticación ni roles: no existe un perfil de referente que verifique reportes | Requisito faltante |
| 2 | El formulario no tiene fotografía, hora del accidente, área de ocurrencia, actividad ni contacto del reportante | Requisito faltante |
| 3 | No hay aviso de privacidad ni autorización de tratamiento de datos (Ley 1581 de 2012) | Requisito legal faltante |
| 4 | No se verificó operación sin conexión | Por verificar |
| 5 | No existe reporte de avistamientos sin accidente | Requisito faltante |
| 6 | Tablero y gráficos con datos de demostración que no coinciden entre sí | Defecto |
| 7 | El mapa de incidentes no muestra marcadores | Defecto |
| 8 | Cuatro de seis imágenes del catálogo de serpientes no cargan | Defecto |
| 9 | Catálogos de escorpiones y arañas vacíos | Contenido faltante |
| 10 | El botón "Centro Educativo" de la portada aparece sin texto | Defecto |
| 11 | Dos glosarios distintos (centro de ayuda y centro educativo) | Inconsistencia |
| 12 | Idioma del documento declarado como inglés | Defecto de accesibilidad |
| 13 | Notificaciones, hospitales y cifras de prevención sin fuente ni fecha | Contenido sin respaldo |
| 14 | Municipio y hospital en texto libre, sin códigos DIVIPOLA ni REPS | Calidad de datos |
| 15 | No se pudo revisar la vista en teléfono (la ventana no cambió de tamaño) | Por verificar |
