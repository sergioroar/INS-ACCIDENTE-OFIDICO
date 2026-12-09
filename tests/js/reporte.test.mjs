// Pruebas de la lógica de reportes pendientes: node --test tests/js/*.test.mjs
import { test } from "node:test";
import assert from "node:assert/strict";
import { createRequire } from "node:module";

const require = createRequire(import.meta.url);
const { formularioAObjeto, procesarCola, fechaLarga } = require("../../src/INS.AccidenteOfidico.Web/wwwroot/js/reporte.js");

// HU-19, HU-20, HU-21
test("formularioAObjeto convierte vacíos a null, números, casillas y detalle anidado", () => {
  const objeto = formularioAObjeto([
    ["__RequestVerificationToken", "token"],
    ["IdCliente", "6f1c0b8e-2f4d-4a51-9a39-0d6a3c2b8e11"],
    ["TipoAnimal", "Serpiente"],
    ["FechaIncidente", "2026-12-07"],
    ["HoraIncidente", "21:15"],
    ["CodigoDepartamento", "68"],
    ["CodigoMunicipio", "68689"],
    ["Gravedad", "Moderado"],
    ["Latitud", "6.881200"],
    ["Longitud", "-73.410500"],
    ["EdadPaciente", "34"],
    ["IdHospital", "-1"],
    ["HospitalOtro", "Puesto de salud"],
    ["Descripcion", ""],
    ["Genero", ""],
    ["AutorizaDatos", "true"],
    ["Serpiente.ColorPatron", "Café"],
    ["Serpiente.Tamano", "De30a100"],
    ["Serpiente.GrupoDeclarado", ""],
  ]);
  assert.deepEqual(objeto, {
    idCliente: "6f1c0b8e-2f4d-4a51-9a39-0d6a3c2b8e11",
    tipoAnimal: "Serpiente",
    fechaIncidente: "2026-12-07",
    horaIncidente: "21:15:00",
    codigoDepartamento: "68",
    codigoMunicipio: "68689",
    gravedad: "Moderado",
    latitud: 6.8812,
    longitud: -73.4105,
    edadPaciente: 34,
    idHospital: -1,
    hospitalOtro: "Puesto de salud",
    descripcion: null,
    genero: null,
    autorizaDatos: true,
    serpiente: { colorPatron: "Café", tamano: "De30a100", grupoDeclarado: null },
  });
});

// HU-21
test("formularioAObjeto sin la casilla de autorización la deja en false", () => {
  assert.equal(formularioAObjeto([["TipoAnimal", "Arana"]]).autorizaDatos, false);
  assert.equal(formularioAObjeto([["Escorpion.TenazasGrandes", "false"]]).escorpion.tenazasGrandes, false);
});

const item = (id) => ({ idCliente: id, datos: { idCliente: id }, estado: "pendiente" });

// HU-21
test("procesarCola: 201 y 200 se quitan; 400 queda rechazado con los errores", async () => {
  const respuestas = { a: 201, b: 200, c: { codigo: 400, errores: { codigoMunicipio: ["Elige un municipio del departamento seleccionado."] } } };
  const r = await procesarCola([item("a"), item("b"), item("c")], async (datos) => respuestas[datos.idCliente]);
  assert.deepEqual(r.enviados, ["a", "b"]);
  assert.equal(r.pendientes.length, 1);
  assert.equal(r.pendientes[0].estado, "rechazado");
  assert.deepEqual(r.pendientes[0].errores, respuestas.c.errores);
});

// HU-21
test("procesarCola: 401 deja todo pendiente y no sigue intentando", async () => {
  let llamadas = 0;
  const r = await procesarCola([item("a"), item("b")], async () => { llamadas++; return 401; });
  assert.equal(llamadas, 1);
  assert.deepEqual(r.enviados, []);
  assert.deepEqual(r.pendientes.map((p) => [p.idCliente, p.estado]), [["a", "pendiente"], ["b", "pendiente"]]);
  assert.equal(r.sesionVencida, true);
});

// HU-21
test("procesarCola: un error de red deja el reporte pendiente", async () => {
  const r = await procesarCola([item("a"), item("b")], async (datos) => {
    if (datos.idCliente === "a") throw new TypeError("Failed to fetch");
    return 201;
  });
  assert.deepEqual(r.enviados, []);
  assert.deepEqual(r.pendientes.map((p) => p.estado), ["pendiente", "pendiente"]);
});

// HU-21
test("procesarCola: los rechazados no se reintentan", async () => {
  let llamadas = 0;
  const rechazado = { ...item("x"), estado: "rechazado", errores: {} };
  const r = await procesarCola([rechazado], async () => { llamadas++; return 201; });
  assert.equal(llamadas, 0);
  assert.equal(r.pendientes[0].estado, "rechazado");
});

// HU-21, plan 2b: los pendientes muestran la fecha como el resto del aplicativo, no en formato ISO
test("fechaLarga escribe la fecha del incidente en español sin correrla por zona horaria", () => {
  assert.equal(fechaLarga("2026-12-08"), "8 de diciembre de 2026");
  assert.equal(fechaLarga("2026-01-01"), "1 de enero de 2026");
  assert.equal(fechaLarga(""), "");
  assert.equal(fechaLarga(null), "");
});
