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
