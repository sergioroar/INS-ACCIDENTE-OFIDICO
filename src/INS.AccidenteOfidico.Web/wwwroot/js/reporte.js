// Formulario de reporte: mejora progresiva. Sin este archivo el formulario funciona recargando la página.
(function () {
  "use strict";
  var formulario = document.getElementById("formulario-reporte");
  if (!formulario) return;

  // Con JavaScript no hacen falta los botones que recargan la página.
  formulario.querySelectorAll(".solo-sin-js").forEach(function (b) { b.hidden = true; });

  // Tipo de animal: muestra solo las preguntas del animal elegido. Los grupos ocultos van deshabilitados y no se envían.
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

  // Departamento: carga municipios y hospitales desde la API.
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
  mostrarOtro();

  // Ubicación del GPS, con la precisión en metros.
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
})();
