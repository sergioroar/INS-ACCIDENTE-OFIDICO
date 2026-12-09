// Reporte de incidentes: mejora progresiva del formulario y reportes guardados en el teléfono (HU-19 a HU-21).
// Sin este archivo el formulario funciona recargando la página. Se carga en todas las páginas con sesión
// para enviar los pendientes en cuanto vuelve la señal.
(function (global) {
  "use strict";

  // ---------- Lógica pura (probada con node --test) ----------

  var ENTEROS = { edadPaciente: true, idHospital: true };
  var DECIMALES = { latitud: true, longitud: true };
  var BOOLEANOS = { autorizaDatos: true, tenazasGrandes: true };

  function camello(nombre) {
    return nombre.charAt(0).toLowerCase() + nombre.slice(1);
  }

  /** Convierte las entradas de un FormData en el JSON que espera /api/reportes/sincronizar. */
  function formularioAObjeto(entradas) {
    var objeto = { autorizaDatos: false };
    entradas.forEach(function (par) {
      var nombre = par[0];
      var valor = typeof par[1] === "string" ? par[1].trim() : par[1];
      if (nombre === "__RequestVerificationToken") return;
      var partes = nombre.split(".").map(camello);
      var hoja = partes[partes.length - 1];
      var destino = objeto;
      for (var i = 0; i < partes.length - 1; i++) {
        destino[partes[i]] = destino[partes[i]] || {};
        destino = destino[partes[i]];
      }
      if (valor === "" || valor === undefined) destino[hoja] = null;
      else if (ENTEROS[hoja]) destino[hoja] = parseInt(valor, 10);
      else if (DECIMALES[hoja]) destino[hoja] = parseFloat(valor);
      else if (BOOLEANOS[hoja]) destino[hoja] = valor === "true";
      else if (hoja === "horaIncidente" && /^\d{2}:\d{2}$/.test(valor)) destino[hoja] = valor + ":00";
      else destino[hoja] = valor;
    });
    return objeto;
  }

  var MESES = ["enero", "febrero", "marzo", "abril", "mayo", "junio", "julio", "agosto", "septiembre", "octubre", "noviembre", "diciembre"];

  /** "2026-12-08" → "8 de diciembre de 2026", como la confirmación del servidor. Sin Date: no se corre por la zona horaria. */
  function fechaLarga(iso) {
    var m = /^(\d{4})-(\d{2})-(\d{2})$/.exec(iso || "");
    return m ? Number(m[3]) + " de " + MESES[Number(m[2]) - 1] + " de " + m[1] : "";
  }

  /**
   * Intenta enviar cada reporte pendiente. `enviar(datos)` devuelve el código HTTP, o { codigo, errores }.
   * 200 y 201 lo quitan; 400 lo marca rechazado; 401 o un error de red lo dejan pendiente y detienen el envío.
   */
  async function procesarCola(cola, enviar) {
    var enviados = [];
    var pendientes = [];
    var detenido = false;
    var sesionVencida = false;
    for (var i = 0; i < cola.length; i++) {
      var item = cola[i];
      if (detenido || item.estado === "rechazado") {
        pendientes.push(item);
        continue;
      }
      var resultado;
      try {
        resultado = await enviar(item.datos);
      } catch (e) {
        detenido = true;
        pendientes.push(item);
        continue;
      }
      var codigo = typeof resultado === "number" ? resultado : resultado.codigo;
      if (codigo === 200 || codigo === 201) {
        enviados.push(item.idCliente);
      } else if (codigo === 400) {
        pendientes.push(Object.assign({}, item, { estado: "rechazado", errores: resultado.errores || {} }));
      } else {
        if (codigo === 401) sesionVencida = true;
        detenido = true;
        pendientes.push(item);
      }
    }
    return { enviados: enviados, pendientes: pendientes, sesionVencida: sesionVencida };
  }

  if (typeof module === "object" && module.exports) {
    module.exports = { formularioAObjeto: formularioAObjeto, procesarCola: procesarCola, fechaLarga: fechaLarga };
  }
  if (typeof document === "undefined") return;

  // ---------- Cola en IndexedDB ----------

  var BASE = "aplicativo-ofidico";
  var ALMACEN = "reportes-pendientes";

  function abrir() {
    return new Promise(function (resolver, rechazar) {
      var solicitud = indexedDB.open(BASE, 1);
      solicitud.onupgradeneeded = function () {
        solicitud.result.createObjectStore(ALMACEN, { keyPath: "idCliente" });
      };
      solicitud.onsuccess = function () { resolver(solicitud.result); };
      solicitud.onerror = function () { rechazar(solicitud.error); };
    });
  }

  function operar(modo, accion) {
    return abrir().then(function (bd) {
      return new Promise(function (resolver, rechazar) {
        var tx = bd.transaction(ALMACEN, modo);
        var resultado = accion(tx.objectStore(ALMACEN));
        tx.oncomplete = function () { bd.close(); resolver(resultado && resultado.result); };
        tx.onerror = function () { bd.close(); rechazar(tx.error); };
      });
    });
  }

  function guardar(item) { return operar("readwrite", function (a) { a.put(item); }); }
  function quitar(id) { return operar("readwrite", function (a) { a.delete(id); }); }
  function listar() { return operar("readonly", function (a) { return a.getAll(); }); }

  // ---------- Envío ----------

  function token() {
    return fetch("/api/antifalsificacion", { credentials: "same-origin", headers: { Accept: "application/json" } })
      .then(function (r) {
        if (!r.ok) return Promise.reject({ codigo: r.status });
        return r.json();
      })
      .then(function (j) { return j.token; });
  }

  async function enviarAlServidor(datos, tokenConocido) {
    var t;
    try {
      t = tokenConocido || await token();
    } catch (e) {
      if (e && e.codigo) return e.codigo;
      throw e;
    }
    var r = await fetch("/api/reportes/sincronizar", {
      method: "POST",
      credentials: "same-origin",
      headers: { "Content-Type": "application/json", Accept: "application/json", RequestVerificationToken: t },
      body: JSON.stringify(datos),
    });
    if (r.status === 400) {
      var cuerpo = await r.json().catch(function () { return {}; });
      return { codigo: 400, errores: cuerpo.errors || {} };
    }
    if (r.status === 200 || r.status === 201) {
      var json = await r.json();
      return { codigo: r.status, numero: json.numero, estado: json.estado };
    }
    return r.status;
  }

  var sincronizando = null;

  /** Envía los pendientes guardados en el teléfono. Devuelve el resultado de procesarCola. */
  function sincronizar() {
    if (sincronizando) return sincronizando;
    sincronizando = listar()
      .then(function (cola) {
        if (!cola || cola.length === 0) return { enviados: [], pendientes: [], sesionVencida: false };
        return procesarCola(cola, function (d) { return enviarAlServidor(d); }).then(function (r) {
          return Promise.all(
            r.enviados.map(quitar).concat(r.pendientes.map(guardar))
          ).then(function () { return r; });
        });
      })
      .finally(function () { sincronizando = null; });
    return sincronizando;
  }

  // ---------- Formulario ----------

  var formulario = document.getElementById("formulario-reporte");
  if (formulario) mejorarFormulario(formulario);

  function nuevoId() {
    if (global.crypto && crypto.randomUUID) return crypto.randomUUID();
    return "10000000-1000-4000-8000-100000000000".replace(/[018]/g, function (c) {
      return (c ^ (crypto.getRandomValues(new Uint8Array(1))[0] & (15 >> (c / 4)))).toString(16);
    });
  }

  function mejorarFormulario(formulario) {
    // Con JavaScript no hacen falta los botones que recargan la página.
    formulario.querySelectorAll(".solo-sin-js").forEach(function (b) { b.hidden = true; });

    // Tipo de animal: solo las preguntas del animal elegido. Los grupos ocultos van deshabilitados y no se envían.
    function mostrarTipo(tipo) {
      formulario.querySelectorAll("fieldset[data-tipo]").forEach(function (f) {
        var activo = f.getAttribute("data-tipo") === tipo;
        f.hidden = !activo;
        f.disabled = !activo;
      });
    }
    formulario.querySelectorAll("input[name='TipoAnimal']").forEach(function (r) {
      r.addEventListener("change", function () { mostrarTipo(r.value); });
    });

    // Departamento: municipios y hospitales desde la API.
    var departamento = document.getElementById("CodigoDepartamento");
    var municipio = document.getElementById("CodigoMunicipio");
    var hospital = document.getElementById("IdHospital");

    function opcion(valor, texto) {
      var o = document.createElement("option");
      o.value = valor;
      o.textContent = texto;
      return o;
    }

    function cargar(url) {
      return fetch(url, { headers: { Accept: "application/json" } }).then(function (r) {
        if (!r.ok) throw new Error("HTTP " + r.status);
        return r.json();
      });
    }

    departamento.addEventListener("change", function () {
      var codigo = departamento.value;
      municipio.replaceChildren(opcion("", codigo ? "Cargando municipios…" : "Primero elige el departamento"));
      hospital.replaceChildren(opcion("", "Todavía no la atienden o no sé"), opcion("-1", "Otro (escribir)"));
      mostrarOtro();
      if (!codigo) return;
      cargar("/api/geografia/municipios/" + encodeURIComponent(codigo)).then(function (lista) {
        municipio.replaceChildren(opcion("", "Elige el municipio"));
        lista.forEach(function (m) { municipio.appendChild(opcion(m.codigo, m.nombre)); });
      }).catch(function () {
        municipio.replaceChildren(opcion("", "Sin conexión: no se pudieron cargar los municipios"));
      });
      cargar("/api/geografia/hospitales/" + encodeURIComponent(codigo)).then(function (lista) {
        var otro = hospital.querySelector("option[value='-1']");
        lista.forEach(function (h) { hospital.insertBefore(opcion(h.id, h.nombre + " · " + h.municipio), otro); });
      }).catch(function () { /* queda la opción "Otro (escribir)" */ });
    });

    // Hospital "Otro": el campo de texto solo aparece cuando hace falta.
    var campoOtro = document.getElementById("campo-hospital-otro");
    function mostrarOtro() { campoOtro.hidden = hospital.value !== "-1"; }
    hospital.addEventListener("change", mostrarOtro);

    // La sección de la persona llega abierta (sin JavaScript todo se ve). Se pliega si está vacía y sin
    // errores, y se abre al seguir su enlace del indicador de pasos o si el navegador la necesita para validar.
    var persona = document.getElementById("paso-persona");
    if (persona) {
      var conDatos = Array.prototype.some.call(persona.querySelectorAll("input, select, textarea"), function (c) {
        return c.value !== "";
      });
      var conErrores = Array.prototype.some.call(persona.querySelectorAll(".formulario__error"), function (e) {
        return e.textContent.trim() !== "";
      });
      if (!conDatos && !conErrores) persona.open = false;
      document.querySelectorAll("a[href='#paso-persona']").forEach(function (a) {
        a.addEventListener("click", function () { persona.open = true; });
      });
      persona.addEventListener("invalid", function () { persona.open = true; }, true);
    }
    mostrarOtro();

    // Ubicación del GPS, con la precisión en metros. Se guarda aunque todavía no haya mapa.
    var botonUbicacion = document.getElementById("usar-ubicacion");
    var estadoUbicacion = document.getElementById("estado-ubicacion");
    if ("geolocation" in navigator) {
      botonUbicacion.hidden = false;
      botonUbicacion.addEventListener("click", function () {
        estadoUbicacion.textContent = "Buscando tu ubicación…";
        navigator.geolocation.getCurrentPosition(function (p) {
          document.getElementById("Latitud").value = p.coords.latitude.toFixed(6);
          document.getElementById("Longitud").value = p.coords.longitude.toFixed(6);
          estadoUbicacion.textContent = "Ubicación tomada del GPS (precisión de " + Math.round(p.coords.accuracy) + " m).";
        }, function () {
          estadoUbicacion.textContent = "No pudimos tomar la ubicación. Puedes enviar el reporte sin ella.";
        }, { enableHighAccuracy: true, timeout: 20000, maximumAge: 60000 });
      });
    }

    // Envío: con señal va directo; sin señal (o si falla la red) queda guardado en el teléfono.
    var estadoEnvio = document.getElementById("estado-envio");
    var enviando = false;

    function guardarEnTelefono(datos) {
      return guardar({ idCliente: datos.idCliente, datos: datos, estado: "pendiente", guardado: new Date().toISOString() })
        .then(function () {
          estadoEnvio.textContent = "Guardado en tu teléfono. Se enviará cuando haya señal. Estado: Pendiente de envío.";
          // Un reporte nuevo necesita su propio identificador.
          formulario.reset();
          formulario.querySelector("input[name='IdCliente']").value = nuevoId();
          mostrarTipo("");
        });
    }

    formulario.addEventListener("submit", function (evento) {
      if (evento.submitter && evento.submitter.formMethod === "get") return;
      evento.preventDefault();
      if (enviando || !formulario.reportValidity()) return;
      enviando = true;
      var datos = formularioAObjeto(Array.from(new FormData(formulario).entries()));
      var tokenFormulario = formulario.querySelector("input[name='__RequestVerificationToken']").value;

      var intento = navigator.onLine
        ? enviarAlServidor(datos, tokenFormulario).catch(function () { return "sin-red"; })
        : Promise.resolve("sin-red");

      intento.then(function (r) {
        var codigo = typeof r === "number" ? r : r.codigo;
        if (codigo === 200 || codigo === 201) {
          global.location.assign("/Reportes/Recibido/" + r.numero);
        } else if (codigo === 400) {
          // El servidor muestra los errores en cada campo.
          enviando = false;
          HTMLFormElement.prototype.submit.call(formulario);
        } else if (codigo === 401) {
          return guardarEnTelefono(datos).then(function () {
            estadoEnvio.textContent += " Tu sesión terminó: ingresa de nuevo para enviarlo.";
          });
        } else {
          return guardarEnTelefono(datos);
        }
      }).finally(function () { enviando = false; });
    });

    global.addEventListener("online", function () {
      sincronizar().then(function (r) {
        if (r.enviados.length > 0) {
          estadoEnvio.textContent = r.enviados.length === 1
            ? "Enviado: tu reporte guardado llegó al INS. Estado: Recibido."
            : "Enviados: " + r.enviados.length + " reportes guardados llegaron al INS.";
        }
      }).catch(function () { /* se intentará de nuevo */ });
    });
  }

  // ---------- Mis reportes: los guardados en el teléfono ----------

  var seccionPendientes = document.getElementById("pendientes");
  if (seccionPendientes) {
    var lista = document.getElementById("lista-pendientes");
    var boton = document.getElementById("enviar-ahora");

    var pintar = function () {
      return listar().then(function (cola) {
        lista.replaceChildren();
        (cola || []).forEach(function (item) {
          var li = document.createElement("li");
          li.className = "tarjeta-reporte";
          var rechazado = item.estado === "rechazado";
          li.innerHTML = "<span class='tarjeta-reporte__numero'></span><span></span><span class='estado'></span>";
          var guardado = new Date(item.guardado);
          li.children[0].textContent = "Guardado el " + guardado.toLocaleDateString("es-CO", { day: "numeric", month: "long" }) +
            ", " + guardado.toLocaleTimeString("es-CO", { hour: "numeric", minute: "2-digit" });
          var animales = { Serpiente: "Serpiente", Escorpion: "Escorpión", Arana: "Araña", Otro: "Otro animal" };
          li.children[1].textContent = (animales[item.datos.tipoAnimal] || "Animal") + " · " + fechaLarga(item.datos.fechaIncidente);
          li.children[2].textContent = rechazado ? "Rechazado: revisa los datos" : "Pendiente de envío";
          li.children[2].classList.add(rechazado ? "estado--descartado" : "estado--pendiente");
          lista.appendChild(li);
        });
        seccionPendientes.hidden = !cola || cola.length === 0;
      });
    };

    boton.addEventListener("click", function () {
      boton.disabled = true;
      sincronizar().then(function (r) {
        if (r.enviados.length > 0) global.location.reload();
        else return pintar();
      }).catch(pintar).finally(function () { boton.disabled = false; });
    });

    pintar();
  }

  // Al abrir cualquier página con sesión y al volver la señal, se intenta enviar lo pendiente.
  if (!formulario) {
    var alVolver = function () {
      sincronizar().then(function (r) {
        if (r.enviados.length > 0 && seccionPendientes) global.location.reload();
      }).catch(function () { /* se intentará de nuevo */ });
    };
    if (navigator.onLine) alVolver();
    global.addEventListener("online", alVolver);
  }
})(typeof window !== "undefined" ? window : globalThis);
