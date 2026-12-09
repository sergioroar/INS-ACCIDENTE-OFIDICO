import { test, expect } from "@playwright/test";
import AxeBuilder from "@axe-core/playwright";

// WCAG 2.1 AA (Resolución 1519 de 2020, Anexo 1) y diseño desde 360 px (RNF-13), con JavaScript activo.
const rutas = ["/", "/Serpientes", "/Serpientes/Detalle/1", "/Hospitales", "/PrimerosAuxilios", "/CentroEducativo/Cuestionario/1", "/Cuenta/Registro"];

for (const ruta of rutas) {
  test(`sin errores de accesibilidad ni desborde a 360 px: ${ruta}`, async ({ page }) => {
    await page.goto(ruta);
    const resultado = await new AxeBuilder({ page }).withTags(["wcag2a", "wcag2aa", "wcag21a", "wcag21aa"]).analyze();
    expect(resultado.violations.map((v) => `${v.id}: ${v.nodes[0]?.target}`)).toEqual([]);
    const desborde = await page.evaluate(() => document.documentElement.scrollWidth - document.documentElement.clientWidth);
    expect(desborde).toBeLessThanOrEqual(0);
  });
}

test("cabecera en una fila y franja de emergencias en una línea a 360 px", async ({ page }) => {
  await page.goto("/");
  const cajas = await Promise.all([".marca", ".cuenta", ".boton-menu"].map((s) => page.locator(s).boundingBox()));
  const centros = cajas.map((c) => c.y + c.height / 2);
  expect(Math.max(...centros) - Math.min(...centros)).toBeLessThanOrEqual(8);
  const botones = await page.locator(".emergencias__boton").evaluateAll((els) => els.map((e) => e.getBoundingClientRect().top));
  expect(new Set(botones).size).toBe(1);
});

test("opciones del cuestionario de 44 px o más", async ({ page }) => {
  await page.goto("/CentroEducativo/Cuestionario/1");
  const tamanos = await page.locator(".opcion").evaluateAll((els) => els.map((e) => [e.offsetWidth, e.offsetHeight]));
  expect(tamanos.length).toBeGreaterThan(0);
  for (const [ancho, alto] of tamanos) {
    expect(ancho).toBeGreaterThanOrEqual(44);
    expect(alto).toBeGreaterThanOrEqual(44);
  }
});

test("enlaces de la página sin conexión de 44 px", async ({ page }) => {
  await page.goto("/SinConexion");
  const altos = await page.locator("#contenido .lista-enlaces a").evaluateAll((els) => els.map((e) => e.offsetHeight));
  expect(altos.length).toBe(4);
  for (const alto of altos) expect(alto).toBeGreaterThanOrEqual(44);
});

test("menú principal en una fila desde 1280 px", async ({ page }) => {
  await page.setViewportSize({ width: 1280, height: 800 });
  await page.goto("/");
  const filas = await page.locator("#menu-principal .menu__lista > li").evaluateAll((els) => new Set(els.map((e) => e.offsetTop)).size);
  expect(filas).toBe(1);
});

test("nombre del aplicativo visible bajo la cabecera en el teléfono", async ({ page }) => {
  await page.goto("/");
  await expect(page.locator(".encabezado__nombre")).toBeVisible();
  await expect(page.locator(".encabezado__nombre")).toHaveText("Prevención y orientación ante el accidente ofídico");
  await page.setViewportSize({ width: 1280, height: 800 });
  await expect(page.locator(".encabezado__nombre")).toBeHidden();
});
