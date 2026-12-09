// Auditoría de todas las pantallas: axe (WCAG 2.1 AA), desborde, objetivos táctiles, tipografía y peso.
// Uso: node auditoria.mjs <carpeta de salida>. El aplicativo debe estar en URL_APLICATIVO (por defecto http://localhost:5080).
import { chromium } from "@playwright/test";
import AxeBuilder from "@axe-core/playwright";
import fs from "node:fs";

const base = process.env.URL_APLICATIVO ?? "http://localhost:5080";
const salida = process.argv[2] ?? "auditoria";
fs.mkdirSync(`${salida}/capturas`, { recursive: true });

const publicas = [
  ["inicio", "/"], ["serpientes", "/Serpientes"], ["ficha", "/Serpientes/Detalle/1"], ["escorpiones", "/Escorpiones"],
  ["aranas", "/Aranas"], ["primeros-auxilios", "/PrimerosAuxilios"], ["prevencion", "/Prevencion"], ["hospitales", "/Hospitales"],
  ["centro-ayuda", "/CentroAyuda"], ["centro-educativo", "/CentroEducativo"], ["articulo", "/CentroEducativo/Articulo/campo"],
  ["cuestionario", "/CentroEducativo/Cuestionario/1"], ["registro", "/Cuenta/Registro"], ["ingreso", "/Cuenta/Ingreso"],
  ["politica", "/PoliticaDatos"], ["sin-conexion", "/SinConexion"], ["no-encontrado", "/no-existe"],
];
const privadas = [["reporte-nuevo", "/Reportes/Nuevo?tipo=Serpiente&departamento=68"], ["mis-reportes", "/Reportes"]];
const vistas = { movil: { width: 360, height: 780 }, escritorio: { width: 1280, height: 800 } };

async function medir(pagina) {
  return pagina.evaluate(() => {
    const ancho = document.documentElement.clientWidth;
    const desborde = document.documentElement.scrollWidth > ancho + 1;
    const interactivos = [...document.querySelectorAll("a, button, input, select, textarea, [role=button]")]
      .filter((e) => e.offsetParent !== null && e.type !== "hidden");
    const pequenos = interactivos.filter((e) => { const r = e.getBoundingClientRect(); return r.width > 0 && (r.height < 44 && r.width < 44); })
      .map((e) => (e.textContent || e.getAttribute("aria-label") || e.name || e.tagName).trim().slice(0, 40));
    const cuerpo = parseFloat(getComputedStyle(document.body).fontSize);
    const fuentes = getComputedStyle(document.body).fontFamily;
    const recursos = performance.getEntriesByType("resource");
    const bytes = recursos.reduce((s, r) => s + (r.transferSize || 0), 0) + (performance.getEntriesByType("navigation")[0]?.transferSize || 0);
    const h1 = document.querySelectorAll("h1").length;
    const imagenes = document.images.length;
    const alto = document.documentElement.scrollHeight;
    return { desborde, objetivosPequenos: pequenos.length, ejemplosPequenos: pequenos.slice(0, 5), cuerpo, fuentes, bytes, solicitudes: recursos.length + 1, h1, imagenes, alto };
  });
}

async function auditar(pagina, nombre, ruta, vista, resultados) {
  const r = await pagina.goto(base + ruta, { waitUntil: "networkidle" });
  const axe = await new AxeBuilder({ page: pagina }).withTags(["wcag2a", "wcag2aa", "wcag21a", "wcag21aa", "best-practice"]).analyze();
  const m = await medir(pagina);
  await pagina.screenshot({ path: `${salida}/capturas/${vista}-${nombre}.png`, fullPage: true });
  resultados.push({
    pagina: nombre, ruta, vista, estado: r?.status(), ...m,
    axe: axe.violations.map((v) => ({ regla: v.id, impacto: v.impact, nodos: v.nodes.length, ayuda: v.help, ejemplo: v.nodes[0]?.target?.join(" ") })),
  });
}

const navegador = await chromium.launch();
const resultados = [];
for (const [vista, tamano] of Object.entries(vistas)) {
  const contexto = await navegador.newContext({ viewport: tamano, locale: "es-CO", serviceWorkers: "block" });
  const pagina = await contexto.newPage();
  for (const [n, ruta] of publicas) await auditar(pagina, n, ruta, vista, resultados);

  // Cuenta de prueba para las pantallas con sesión.
  await pagina.goto(base + "/Cuenta/Registro");
  await pagina.fill("#Nombre", "Auditoria");
  await pagina.fill("#Celular", "3" + String(Date.now()).slice(-9));
  await pagina.fill("#Contrasena", "lluvia en la vereda");
  await pagina.fill("#ConfirmacionContrasena", "lluvia en la vereda");
  await pagina.check("#AceptaPolitica");
  await Promise.all([pagina.waitForURL(/Reportes\/Nuevo/), pagina.click("button[type=submit]")]);
  for (const [n, ruta] of privadas) await auditar(pagina, n, ruta, vista, resultados);
  await contexto.close();
}
await navegador.close();
fs.writeFileSync(`${salida}/axe-y-medidas.json`, JSON.stringify(resultados, null, 2));
const total = resultados.reduce((s, r) => s + r.axe.length, 0);
console.log(`Auditadas ${resultados.length} vistas; ${total} reglas de axe incumplidas en total.`);
