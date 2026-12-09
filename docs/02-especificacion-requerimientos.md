# 02. Especificación de requerimientos

**Aplicativo:** aplicativo de accidente ofídico y otros animales ponzoñosos (INS)
**Versión del documento:** 1.0, 3 de diciembre de 2026
**Elaboró:** Sergio Daniel Sánchez Pulido, SISP
**Fuentes:** inventario del prototipo (`01-inventario-prototipo-base44.md`), diseño (`superpowers/specs/2026-12-03-aplicativo-accidente-ofidico-net-design.md`), PETIC 2017 a 2023 del INS

Este documento corresponde al primer paso mínimo para nuevos desarrollos del PETIC: la lista de requerimientos expresada en historias de usuario. Cada historia tiene un identificador `HU-xx` que citan las pruebas automáticas.

## 1. Roles

| Rol | Descripción | Acceso |
|---|---|---|
| Visitante | Cualquier persona que entra al aplicativo | Sin cuenta |
| Reportante | Persona de la comunidad que reporta incidentes | Cuenta propia con celular |
| Referente | Profesional de vigilancia de una entidad territorial o del INS | Cuenta institucional |
| Administrador de contenido | Profesional de la Dirección de Producción o de la SISP | Cuenta institucional |
| Administrador del sistema | Profesional de la OTIC | Cuenta institucional |

## 2. Historias de usuario

Las historias marcadas con "Plan" indican en qué entrega se construyen (ver hoja de ruta).

### 2.1 Visitante

**HU-01. Inicio.** Plan 1.
Como visitante quiero ver en la página de inicio los accesos a primeros auxilios, identificación de serpientes, hospitales y prevención, para encontrar rápido lo que necesito.
- Dado que entro a `/`, entonces veo cuatro accesos que llevan a Primeros auxilios, Serpientes, Hospitales y Prevención.
- Dado que entro a `/`, entonces veo los enlaces al Libro digital de serpientes y al Geovisor de ofidismo del INS.
- Dado que no hay reportes verificados, entonces no se muestran cifras ni gráficos de demostración.

**HU-02. Emergencias a un toque.** Plan 1.
Como visitante quiero llamar al 123 o a la línea toxicológica del INS desde cualquier pantalla, para no perder tiempo si alguien fue mordido.
- Dado que estoy en cualquier página, incluidas las de error, entonces veo un botón "Emergencias: 123" que marca `123` y un botón "Línea Toxicológica INS: 018000 916012" que marca `018000916012`.

**HU-03. Catálogo de serpientes.** Plan 1.
Como visitante quiero ver las serpientes de importancia médica y filtrarlas por grupo, para saber cuáles son peligrosas.
- Dado que entro a Serpientes, entonces veo la definición de los grupos G1 a G5 y una tarjeta por especie con nombre común, nombre científico, nivel y departamentos.
- Cuando elijo un grupo, entonces solo veo las especies de ese grupo.
- Cuando busco un nombre sin tildes o con mayúsculas ("mapana", "BOTHROPS"), entonces encuentro la especie.
- Dado que una especie no tiene imagen, entonces veo una ilustración genérica con texto alternativo.

**HU-04. Ficha de especie.** Plan 1.
Como visitante quiero ver la ficha de una serpiente, para reconocerla y saber qué hacer si la encuentro.
- Dado que abro una especie, entonces veo las pestañas General (peligrosidad, veneno, tamaño, actividad, síntomas, identificación), Hábitat (distribución, hábitat, comportamiento, alimentación) y Seguridad (antiveneno recomendado, pasos si la encuentro, qué hacer si me muerde).
- Dado que abro una especie que no existe, entonces veo "No encontramos esa especie" con los botones de emergencia.

**HU-05. Catálogo de escorpiones.** Plan 1.
Como visitante quiero ver los escorpiones de importancia médica por nivel de riesgo, para saber cuáles son peligrosos.
- Dado que entro a Escorpiones, entonces veo la definición de los niveles Bajo, Moderado, Alto y Muy alto y el buscador.
- Dado que no hay especies cargadas, entonces veo "No se encontraron escorpiones".

**HU-06. Catálogo de arañas.** Plan 1.
Igual a HU-05 para arañas, con el mensaje "No se encontraron arañas".

**HU-07. Primeros auxilios.** Plan 1.
Como visitante quiero saber qué hacer y qué no hacer ante una mordedura, para actuar bien en los primeros minutos.
- Dado que entro a Primeros auxilios, entonces veo el llamado al 123, los cuatro pasos de emergencia, ocho acciones que sí se deben hacer, ocho que no y los signos locales y sistémicos de envenenamiento.

**HU-08. Hospitales con antiveneno.** Plan 1.
Como visitante quiero encontrar hospitales con antiveneno en mi departamento, para saber a dónde ir.
- Dado que entro a Hospitales, entonces veo cada hospital con municipio, dirección, horario, nivel de atención y antivenenos disponibles, y el número de resultados.
- Cuando filtro por departamento o por "solo con antiveneno", entonces la lista se ajusta.
- Dado que un hospital tiene teléfono, entonces puedo llamarlo con un toque. Dado que tiene coordenadas, entonces puedo abrir la ruta.
- Dado que mi departamento no tiene hospitales registrados, entonces veo un mensaje y los botones de emergencia.

**HU-09. Prevención.** Plan 1.
Como visitante quiero conocer las medidas de prevención en el campo y en el hogar, para evitar accidentes.
- Dado que entro a Prevención, entonces veo las medidas para el campo y zonas rurales y para el hogar, y el mensaje de que las serpientes se defienden, no atacan.

**HU-10. Centro de ayuda.** Plan 1.
Como visitante quiero consultar un glosario, preguntas frecuentes y la guía de reporte, para resolver mis dudas.
- Dado que entro al Centro de ayuda, entonces veo tres pestañas: Glosario, Preguntas frecuentes (13, en cuatro grupos) y Guía de reporte (8 pasos).
- Cuando busco un término sin tildes, entonces lo encuentro.
- Dado que el glosario reúne los términos del centro de ayuda y del centro educativo, entonces ningún término aparece dos veces.

**HU-11. Artículos educativos.** Plan 1.
Como visitante quiero leer guías de prevención según mi situación, para aprender a protegerme.
- Dado que entro al Centro educativo, entonces veo los artículos con categoría y tiempo de lectura, con uno destacado.
- Dado que abro un artículo que no existe, entonces veo un mensaje de no encontrado con los botones de emergencia.

**HU-12. Cuestionarios.** Plan 1.
Como visitante quiero responder cuestionarios cortos, para comprobar lo que sé.
- Dado que respondo un cuestionario y lo envío, entonces veo cuántas respuestas acerté y la respuesta correcta de cada pregunta.
- Dado que dejo una pregunta sin responder, entonces cuenta como incorrecta.

**HU-13. Avisos.** Plan 1.
Como visitante quiero ver avisos del INS vigentes, con su fecha y fuente, para estar informado.
- Dado que hay avisos vigentes, entonces los veo con título, nivel (Urgente, Media, Info), texto, fecha, departamento y fuente.
- Dado que un aviso venció, entonces no se muestra.

**HU-14. Contenido en validación.** Plan 1.
Como visitante quiero saber si un contenido todavía no ha sido validado por el INS, para usarlo con cautela.
- Dado que una página muestra contenido pendiente de validación, entonces veo el aviso "Contenido en validación por el INS".

**HU-15. Instalación y consulta sin conexión.** Plan 2.
Como visitante quiero instalar el aplicativo en mi teléfono y consultar primeros auxilios, prevención, el catálogo de serpientes y los hospitales de mi departamento aunque no tenga señal, para usarlo en el campo.
- Dado que visité esas páginas con conexión, cuando pierdo la señal, entonces puedo volver a abrirlas.
- Dado que estoy sin conexión y abro una página que no visité, entonces veo un aviso de sin conexión con los botones de emergencia.

**HU-26. Tablero de inicio.** Plan 3.
Como visitante quiero ver cifras de los reportes verificados, para conocer la situación de mi región.
- Dado que hay reportes verificados, entonces veo total de casos, casos graves, departamentos afectados, tendencia mensual y casos por departamento.
- Las cifras no incluyen datos personales ni reportes sin verificar.

**HU-27. Mapa de incidentes.** Plan 3.
Como visitante quiero ver un mapa con los reportes verificados por municipio, filtrable por tipo de animal y departamento.
- Dado que veo el mapa, entonces cada marcador representa un municipio con su número de reportes, nunca un punto exacto.

### 2.2 Reportante

**HU-16. Registro.** Plan 2.
Como persona de la comunidad quiero crear una cuenta con mi nombre y celular, para reportar incidentes.
- Dado que me registro, entonces debo aceptar la política de tratamiento de datos personales. Sin aceptarla, no puedo crear la cuenta.
- La contraseña debe tener al menos 10 caracteres.
- Dado que el celular ya está registrado, entonces se me indica sin revelar datos de esa cuenta.

**HU-17. Inicio de sesión.** Plan 2.
Como reportante quiero iniciar sesión, para enviar reportes.
- Dado que fallo la contraseña 5 veces, entonces la cuenta se bloquea por 15 minutos.

**HU-18. Reporte de incidente.** Plan 2.
Como reportante quiero registrar un incidente con un animal ponzoñoso, para orientar la atención y apoyar la investigación.
- Campos obligatorios: tipo de animal, fecha, departamento, municipio, gravedad y autorización de tratamiento de datos.
- Campos opcionales: hora aproximada, área de ocurrencia (cabecera, centro poblado, rural disperso), ubicación, edad, género, parte del cuerpo, hospital (lista del directorio u "Otro"), descripción.
- El municipio se elige de una lista filtrada por departamento, con código DIVIPOLA.
- Cuando envío el reporte, entonces veo un número de reporte y el estado "Recibido".

**HU-19. Campos por tipo de animal.** Plan 2.
Como reportante quiero que el formulario me pida los datos del animal que me afectó.
- Serpiente: color o patrón, tamaño (< 30 cm, 30 a 100 cm, > 100 cm), especie si la conozco, grupo de importancia médica.
- Escorpión: color general, color de la cola, color del aguijón, tamaño (< 5 cm, 5 a 10 cm, > 10 cm), tenazas grandes.
- Araña: color, tamaño con patas (< 2 cm, 2 a 5 cm, > 5 cm), marcas, tipo de tela, especie si la conozco.
- Otro: descripción del animal, color y tamaño.

**HU-20. Ubicación.** Plan 2 (GPS) y plan 3 (mapa).
Como reportante quiero marcar dónde ocurrió el incidente con el GPS de mi teléfono o en el mapa.
- Dado que uso el GPS, entonces se guardan latitud y longitud con la precisión en metros, aunque no tenga conexión (plan 2).
- Dado que la ubicación está fuera de Colombia o incompleta, entonces el reporte se rechaza con un mensaje en el campo.
- Elegir o confirmar el punto en un mapa llega en el plan 3, con el servidor de teselas de la OTIC.

**HU-21. Reporte sin conexión.** Plan 2.
Como reportante quiero guardar el reporte cuando no tengo señal y que se envíe solo cuando vuelva, para no perderlo.
- Dado que no hay conexión, cuando envío el reporte, entonces queda en mi teléfono con el estado "Pendiente de envío".
- Cuando vuelve la conexión y tengo sesión activa, entonces el reporte se envía y su estado cambia a "Recibido".
- Dado que el mismo reporte se envía dos veces, entonces el servidor lo registra una sola vez.
- El formulario se abre con conexión; si la señal se pierde antes de enviarlo, el reporte queda guardado en el teléfono.

**HU-22. Mis reportes.** Plan 2.
Como reportante quiero ver el estado de mis reportes.
- Dado que entro a Mis reportes, entonces veo cada reporte con su fecha, tipo de animal y estado (Pendiente de envío, Recibido, En verificación, Verificado, Descartado).

### 2.3 Referente

**HU-23. Bandeja de reportes.** Plan 3.
Como referente quiero ver los reportes de mi territorio, para verificarlos.
- Dado que mi cuenta está asignada a un departamento o municipio, entonces solo veo los reportes de ese territorio.
- Puedo filtrar por estado y por rango de fechas.

**HU-24. Verificación.** Plan 3.
Como referente quiero registrar la verificación de un reporte y la orientación que di, para dejar constancia.
- Registro el resultado (verificado o descartado), la orientación (atención, notificación al Sivigila por la IPS, sin acción) y una observación.
- Cada cambio queda en la auditoría con usuario, fecha y valores anteriores y nuevos.

**HU-25. Exportación.** Plan 3.
Como referente quiero exportar los reportes verificados de mi territorio en JSON y CSV, con las variables mapeadas a la ficha del evento 100.
- La exportación no incluye nombre ni celular del reportante.

### 2.4 Administrador de contenido

**HU-28. Especies.** Plan 4. Como administrador de contenido quiero crear y editar especies de serpientes, escorpiones y arañas con su imagen.
**HU-29. Hospitales.** Plan 4. Como administrador de contenido quiero crear y editar hospitales con código REPS, ubicación y antivenenos.
**HU-30. Contenidos educativos y de ayuda.** Plan 4. Como administrador de contenido quiero editar artículos, glosario, preguntas frecuentes, cuestionarios, primeros auxilios y prevención.
**HU-31. Avisos.** Plan 4. Como administrador de contenido quiero publicar avisos con nivel, departamento, fuente y fecha de vencimiento.
**HU-32. Validación de contenido.** Plan 4. Como administrador de contenido quiero marcar un contenido como validado por la Dirección de Producción, para que deje de mostrar el aviso de validación.
- En todas: cada cambio queda en la auditoría.

### 2.5 Administrador del sistema

**HU-33. Usuarios y roles.** Plan 4. Como administrador del sistema quiero crear cuentas institucionales, asignar roles y asignar territorio a los referentes.
**HU-34. Auditoría.** Plan 5. Como administrador del sistema quiero consultar la auditoría por fecha, usuario y entidad.
**HU-35. Parámetros.** Plan 4. Como administrador del sistema quiero publicar una nueva versión de la política de tratamiento de datos, para que los usuarios la acepten de nuevo.

## 3. Requerimientos no funcionales

| Id | Requerimiento | Fuente | Plan |
|---|---|---|---|
| RNF-01 | Desarrollado en .NET 10 LTS y SQL Server, en tres capas, con arquitectura MVC | PETIC, págs. 31 y 62 | 1 |
| RNF-02 | Alojado en Windows Server con IIS en el datacenter del INS | PETIC, págs. 30 a 32 | 5 |
| RNF-03 | Contraseñas cifradas en la base de datos (PBKDF2 de ASP.NET Core Identity) | PETIC, pág. 62 | 2 |
| RNF-04 | Contraseña de al menos 10 caracteres y sin contraseñas genéricas | PETIC, pág. 62 | 2 |
| RNF-05 | Bloqueo de la cuenta por 15 minutos tras 5 intentos fallidos | Diseño, sección 5.4 | 2 |
| RNF-06 | Auditoría de las transacciones críticas: reportes, verificaciones, contenidos, usuarios y roles | PETIC, pág. 62 | 3 |
| RNF-07 | Cifrado de nombre y celular del reportante y enmascaramiento de datos personales para roles sin permiso | PETIC, pág. 62 | 5 |
| RNF-08 | Aceptación registrada de la política de tratamiento de datos, con versión, fecha e IP | PETIC, pág. 62. Ley 1581 de 2012 | 2 |
| RNF-09 | HTTPS obligatorio, HSTS, CSP, protección CSRF y limitación de frecuencia en registro, inicio de sesión y envío de reportes | Diseño, sección 8 | 5 |
| RNF-10 | Verificación con OWASP ASVS nivel 2 antes de producción | Diseño, sección 8 | 5 |
| RNF-11 | Accesibilidad según NTC 5854 y Resolución 1519 de 2020, verificada con axe y revisión manual | Diseño, sección 3 | 5 |
| RNF-12 | Interfaz en español de Colombia, cultura `es-CO` y `lang="es-CO"` | Diseño, sección 6.1 | 1 |
| RNF-13 | Diseño adaptable desde 360 px de ancho | Propuesta, sección 8.2 | 1 |
| RNF-14 | Sin recursos cargados desde CDN externos | Alojamiento en el datacenter del INS | 1 |
| RNF-15 | Cobertura de pruebas de al menos 80 % en la capa de aplicación | Diseño, sección 11 | 1 a 5 |
| RNF-16 | Integración continua: compilación, pruebas y análisis estático en cada cambio | Diseño, sección 11 | 1 |
| RNF-17 | Registro de eventos con Serilog en archivo y en el visor de eventos de Windows | Diseño, sección 8 | 5 |
| RNF-18 | El aplicativo no notifica al Sivigila ni reemplaza la ficha del evento 100 | Diseño, sección 2 | Todos |

## 4. Matriz de trazabilidad

Generada con `herramientas/trazabilidad.py` a partir de las etiquetas `// HU-xx` y `// RNF-xx` de cada prueba al cierre del plan 2b (8 de diciembre de 2026). Todas las pruebas listadas pasan en CI. Cuando las pruebas de una historia vienen de varios planes, la tarea se escribe como plan.tarea.

| Historia | Plan | Tarea | Prueba |
|---|---|---|---|
| HU-01 | 1 | 2, 10 | `HumoTests.Inicio_responde_200_en_espanol`, `InicioTests.Inicio_no_muestra_datos_de_demostracion`, `InicioTests.Inicio_tiene_cuatro_accesos_y_enlaces_ins` |
| HU-02 | 1, 2, 2b | 1.4, 2.5, 2b.1, 2b.4 | `PlantillaTests.Barra_govco_y_logo_ins_en_todas_las_paginas`, `PlantillaTests.Barras_govco_son_regiones_con_nombre`, `PlantillaTests.Cada_pagina_tiene_meta_descripcion`, `PlantillaTests.Menu_tiene_las_secciones_en_orden`, `PlantillaTests.Pagina_de_error_con_codigo_no_valido_responde_404`, `PlantillaTests.Pagina_inexistente_responde_404_con_emergencias`, `PlantillaTests.Post_a_ruta_inexistente_devuelve_404_con_emergencias`, `PlantillaTests.Todas_las_paginas_publicas_muestran_emergencias` |
| HU-03 | 1, 2b | 1.5, 2b.2, 2b.3 | `CatalogoServiceTests.ListarAsync_busca_en_nombre_comun_y_cientifico`, `CatalogoServiceTests.ListarAsync_filtra_por_nivel_y_busqueda_sin_tildes`, `CatalogoServiceTests.ListarAsync_sin_filtros_devuelve_todas_con_descripcion_de_nivel`, `NormalizadorTextoTests.ParaBusqueda_normaliza`, `SerpientesTests.Busqueda_sin_resultados_conserva_filtros`, `SerpientesTests.Catalogo_filtra_por_nivel_y_busqueda`, `SerpientesTests.Catalogo_muestra_ilustraciones_con_credito`, `SerpientesTests.Catalogo_muestra_seis_especies_y_cinco_niveles` |
| HU-04 | 1, 2b | 1.5, 2b.3 | `CatalogoServiceTests.ObtenerAsync_de_otro_grupo_devuelve_null`, `SerpientesTests.Ficha_inexistente_responde_404`, `SerpientesTests.Ficha_muestra_ilustracion_con_credito`, `SerpientesTests.Ficha_muestra_las_tres_pestanas` |
| HU-05 | 1, 2b | 1.6, 2b.2 | `EscorpionesAranasTests.Catalogo_vacio_muestra_mensaje_y_niveles`, `EscorpionesAranasTests.Catalogo_vacio_no_muestra_filtros`, `EscorpionesAranasTests.Ficha_de_escorpion_inexistente_responde_404`, `EscorpionesAranasTests.Filtro_con_nivel_invalido_no_falla` |
| HU-06 | 1, 2b | 1.6, 2b.2 | `EscorpionesAranasTests.Catalogo_vacio_muestra_mensaje_y_niveles`, `EscorpionesAranasTests.Catalogo_vacio_no_muestra_filtros`, `EscorpionesAranasTests.Filtro_con_nivel_invalido_no_falla` |
| HU-07 | 1 | 7 | `PrimerosAuxiliosPrevencionTests.PrimerosAuxilios_muestra_cuatro_pasos_y_listas` |
| HU-08 | 1 | 8 | `HospitalDtoTests.EnlaceComoLlegar_es_null_sin_coordenadas`, `HospitalDtoTests.EnlaceComoLlegar_usa_punto_decimal_aunque_la_cultura_sea_es_CO`, `HospitalDtoTests.EnlaceTelefono_deja_solo_digitos`, `HospitalesTests.Departamento_sin_hospitales_muestra_mensaje`, `HospitalesTests.Filtro_por_departamento_cordoba`, `HospitalesTests.Hospitales_lista_ocho_y_cuenta`, `HospitalesTests.Tarjetas_muestran_antivenenos_y_nivel` |
| HU-09 | 1 | 7 | `PrimerosAuxiliosPrevencionTests.Prevencion_muestra_campo_y_hogar` |
| HU-10 | 1 | 9 | `AyudaEducativoTests.CentroAyuda_tiene_tres_pestanas_y_trece_preguntas`, `AyudaEducativoTests.Glosario_busca_sin_tildes`, `AyudaEducativoTests.Glosario_unificado_sin_duplicados`, `AyudaEducativoTests.Guia_de_reporte_tiene_ocho_pasos`, `AyudaServiceTests.GlosarioAsync_busca_sin_tildes`, `AyudaServiceTests.PreguntasAsync_ordena_y_busca_en_pregunta_y_respuesta` |
| HU-11 | 1 | 9 | `AyudaEducativoTests.Articulo_muestra_secciones`, `AyudaEducativoTests.CentroEducativo_lista_articulos_y_cuestionarios`, `AyudaEducativoTests.Contenido_inexistente_responde_404` |
| HU-12 | 1 | 9 | `AyudaEducativoTests.CentroEducativo_lista_articulos_y_cuestionarios`, `AyudaEducativoTests.Contenido_inexistente_responde_404`, `AyudaEducativoTests.Cuestionario_post_muestra_puntaje`, `AyudaServiceTests.CalificarAsync_cuenta_correctas`, `AyudaServiceTests.CalificarAsync_cuestionario_inexistente_devuelve_null`, `AyudaServiceTests.CalificarAsync_pregunta_sin_responder_cuenta_como_incorrecta` |
| HU-13 | 1 | 10 | `AvisoServiceTests.VigentesAsync_excluye_vencidos_y_futuros_y_ordena_por_nivel_y_fecha`, `InicioTests.Avisos_muestra_solo_vigentes_con_fuente` |
| HU-14 | 1, 2b | 1.3, 1.5, 2b.3 | `SemillaTests.Imagenes_de_la_semilla_existen_en_wwwroot`, `SemillaTests.Semilla_carga_los_conteos_del_prototipo`, `SemillaTests.Semilla_completa_imagenes_en_bases_cargadas_antes`, `SemillaTests.Semilla_es_idempotente`, `SerpientesTests.Contenido_pendiente_muestra_aviso` |
| HU-15 | 2, 2b | 2.6, 2b.3 | `SinConexionTests.Manifiesto_valido`, `SinConexionTests.Pagina_sin_conexion_tiene_botones_de_emergencia`, `SinConexionTests.Plantilla_enlaza_manifiesto_y_registra_el_service_worker`, `SinConexionTests.Precarga_del_service_worker_responde_200`, `SinConexionTests.Service_worker_se_sirve_como_javascript_sin_cache_http` |
| HU-16 | 2 | 1, 2 | `CuentaServiceTests.Celular_invalido_falla`, `CuentaServiceTests.Confirmacion_distinta_falla`, `CuentaServiceTests.Registro_sin_aceptar_politica_falla`, `CuentaServiceTests.Registro_valido_guarda_consentimiento_con_version_e_ip`, `CuentaTests.Celular_repetido_no_revela_la_cuenta`, `CuentaTests.Contrasena_corta_o_generica_se_rechaza`, `CuentaTests.Registro_crea_cuenta_y_deja_sesion_iniciada`, `EsquemaTests.Tablas_de_identidad_existen` |
| HU-17 | 2 | 2 | `CuentaTests.Cinco_fallos_bloquean_quince_minutos`, `CuentaTests.Ingreso_correcto_redirige_al_returnUrl_local` |
| HU-18 | 2, 2b | 2.1, 2.3, 2.4, 2b.2 | `EsquemaTests.Tablas_de_identidad_existen`, `InicioTests.Inicio_tiene_acceso_a_reportar`, `ReporteServiceTests.Registro_valido_queda_Recibido_con_numero`, `ReportesTests.Envio_valido_muestra_numero_y_estado_Recibido`, `ReportesTests.Formulario_tiene_campos_obligatorios_y_autorizacion`, `ReportesTests.Formulario_tiene_indicador_de_pasos`, `ReportesTests.Nuevo_sin_sesion_redirige_a_ingreso`, `ReportesTests.Seccion_persona_es_plegable_y_llega_abierta` |
| HU-19 | 2 | 1, 3, 4, 5, 6 | `EsquemaTests.Detalle_de_serpiente_se_guarda_en_su_tabla`, `GeografiaServiceTests.Departamentos_y_municipios_salen_en_orden_alfabetico`, `GeografiaServiceTests.Hospitales_salen_en_orden_alfabetico`, `ReporteServiceTests.Fecha_de_hoy_en_Bogota_se_acepta_aunque_en_UTC_sea_manana`, `ReporteServiceTests.Registro_valido_queda_Recibido_con_numero`, `ReportesTests.Api_municipios_devuelve_json_ordenado`, `ReportesTests.Campos_por_tipo_de_animal`, `ReportesTests.Cargar_municipios_sin_javascript_filtra_por_departamento`, `ReportesTests.Envio_con_municipio_ajeno_muestra_error_en_el_campo`, `ReportesTests.Formulario_tiene_campos_obligatorios_y_autorizacion`, `SincronizacionTests.Sincronizar_invalido_devuelve_problemas_por_campo`, `ValidadorReporteTests.Campos_obligatorios_faltantes_se_reportan`, `ValidadorReporteTests.Detalle_que_no_corresponde_al_tipo_se_rechaza`, `ValidadorReporteTests.Edad_fuera_de_rango_se_rechaza`, `ValidadorReporteTests.Fecha_de_hace_mas_de_un_ano_se_rechaza`, `ValidadorReporteTests.Fecha_futura_se_rechaza`, `ValidadorReporteTests.Hospital_inexistente_se_rechaza`, `ValidadorReporteTests.Hospital_otro_exige_nombre`, `ValidadorReporteTests.Municipio_de_otro_departamento_se_rechaza`, `ValidadorReporteTests.Otro_animal_exige_descripcion`, `ValidadorReporteTests.Reporte_valido_no_tiene_errores`, `ValidadorReporteTests.Textos_largos_se_rechazan`, `reporte.test.mjs: formularioAObjeto convierte vacíos a null, números, casillas y detalle anidado` |
| HU-20 | 2 (GPS en plan 2, mapa en plan 3) | 3, 4, 6 | `ReportesTests.Coordenadas_con_punto_decimal_se_guardan_exactas`, `ValidadorReporteTests.Coordenada_en_Colombia_se_acepta`, `ValidadorReporteTests.Coordenada_fuera_de_Colombia_se_rechaza`, `ValidadorReporteTests.Coordenada_incompleta_se_rechaza`, `reporte.test.mjs: formularioAObjeto convierte vacíos a null, números, casillas y detalle anidado` |
| HU-21 | 2 | 1, 3, 5, 6 | `EsquemaTests.Indice_unico_en_IdCliente`, `ReporteRepositorioTests.Carrera_en_IdCliente_devuelve_el_existente`, `ReporteServiceTests.Carrera_perdida_devuelve_el_reporte_ganador`, `ReporteServiceTests.IdCliente_de_otro_reportante_falla_sin_revelar`, `ReporteServiceTests.Mismo_IdCliente_devuelve_el_mismo_numero_sin_duplicar`, `SincronizacionTests.Sincronizar_dos_veces_devuelve_200_mismo_numero`, `SincronizacionTests.Sincronizar_nuevo_devuelve_201_y_numero`, `SincronizacionTests.Sincronizar_sin_sesion_devuelve_401_no_302`, `ValidadorReporteTests.IdCliente_vacio_se_rechaza`, `reporte.test.mjs: fechaLarga escribe la fecha del incidente en español sin correrla por zona horaria`, `reporte.test.mjs: formularioAObjeto convierte vacíos a null, números, casillas y detalle anidado`, `reporte.test.mjs: formularioAObjeto sin la casilla de autorización la deja en false`, `reporte.test.mjs: procesarCola: 201 y 200 se quitan; 400 queda rechazado con los errores`, `reporte.test.mjs: procesarCola: 401 deja todo pendiente y no sigue intentando`, `reporte.test.mjs: procesarCola: los rechazados no se reintentan`, `reporte.test.mjs: procesarCola: un error de red deja el reporte pendiente` |
| HU-22 | 2, 2b | 2.3, 2.4, 2b.2 | `ReporteServiceTests.MisReportes_lista_del_mas_reciente_al_mas_antiguo`, `ReportesTests.Mis_reportes_lista_solo_los_propios_con_estado`, `ReportesTests.Mis_reportes_vacio_muestra_mensaje_y_boton` |
| HU-23 a HU-27 | 3 | por definir | por definir |
| HU-28 a HU-33, HU-35 | 4 | por definir | por definir |
| HU-34 | 5 | por definir | por definir |
| RNF-03 | 2 | 2 | `CuentaTests.Contrasena_se_guarda_cifrada_y_el_consentimiento_con_version` |
| RNF-04 | 2 | 2 | `CuentaTests.Contrasena_corta_o_generica_se_rechaza` |
| RNF-05 | 2 | 2 | `CuentaTests.Cinco_fallos_bloquean_quince_minutos` |
| RNF-08 | 2 | 2 | `CuentaServiceTests.Registro_valido_guarda_consentimiento_con_version_e_ip`, `CuentaTests.Contrasena_se_guarda_cifrada_y_el_consentimiento_con_version`, `CuentaTests.Politica_de_datos_es_publica` |
| RNF-09 | 1, 2 | 1.9, 2.2, 2.5 | `AyudaEducativoTests.Cuestionario_post_muestra_puntaje`, `AyudaEducativoTests.Cuestionario_post_sin_token_es_rechazado`, `CuentaTests.Registro_sin_token_es_rechazado`, `SincronizacionTests.Sincronizar_sin_token_devuelve_400` |
| RNF-11 | 1 | 4 | `PlantillaTests.Menu_movil_es_accesible` |
| RNF-12 | 1 | 2 | `HumoTests.Inicio_responde_200_en_espanol` |
| RNF-13 | 1 | 4 | `PlantillaTests.Menu_movil_es_accesible` |
| RNF-14 | 1, 2b | 1.10, 2b.1 | `InicioTests.Paginas_no_cargan_recursos_de_cdn`, `InicioTests.Recursos_estaticos_referenciados_responden_200`, `PlantillaTests.Poppins_se_sirve_localmente` |
| RNF-15 | 1, 2 | 1.11 | `herramientas/cobertura.py` en `.github/workflows/ci.yml`: 97,4 % de líneas de la capa de aplicación al cierre del plan 2b |
| RNF-16 | 1, 2 | 1.2, 2.6 | `.github/workflows/ci.yml` y `.github/workflows/e2e.yml` (JavaScript y Chromium 360 × 780) en cada cambio |

## 5. Lista de comprobación de cobertura

| Elemento | Historias |
|---|---|
| Vista Inicio (inventario 3.1) | HU-01, HU-13, HU-26, HU-27 |
| Notificaciones (3.2) | HU-13, HU-31 |
| Catálogo de serpientes (3.3) | HU-03 |
| Ficha de especie (3.4) | HU-04 |
| Escorpiones y arañas (3.5) | HU-05, HU-06 |
| Primeros auxilios (3.6) | HU-07 |
| Hospitales (3.7) | HU-08 |
| Prevención (3.8) | HU-09 |
| Centro de ayuda (3.9) | HU-10 |
| Centro educativo (3.10) | HU-11, HU-12 |
| Reportar incidente (3.11) | HU-18 a HU-21 |
| Rol visitante | HU-01 a HU-15, HU-26, HU-27 |
| Rol reportante | HU-16 a HU-22 |
| Rol referente | HU-23 a HU-25 |
| Rol administrador de contenido | HU-28 a HU-32 |
| Rol administrador del sistema | HU-33 a HU-35 |
| Diseño 6.2 formulario | HU-18 a HU-21 |
| Diseño 6.3 verificación | HU-23 a HU-25 |
| Diseño 6.4 administración | HU-28 a HU-32 |
| Diseño 9 exportación | HU-25 |
| Fuera de alcance (OE3) | Avistamientos, fotografías, catálogo del territorio de estudio |
