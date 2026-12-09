import { test, expect } from "@playwright/test";

const capturas = "capturas";
const celular = "3" + String(Date.now()).slice(-9);

async function llenarReporteSerpiente(page) {
  await page.getByLabel("Serpiente", { exact: true }).check();
  await expect(page.locator("fieldset[data-tipo='Serpiente']")).toBeVisible();
  // Solo las preguntas del animal elegido; con JavaScript no se ven los botones que recargan la página.
  for (const otro of ["Escorpion", "Arana", "Otro"]) await expect(page.locator(`fieldset[data-tipo='${otro}']`)).toBeHidden();
  await expect(page.getByRole("button", { name: "Cargar municipios" })).toBeHidden();
  await expect(page.locator("#HospitalOtro")).toBeHidden();
  await page.locator("#CodigoDepartamento").selectOption("68");
  await expect(page.locator("#CodigoMunicipio option[value='68689']")).toHaveCount(1);
  await page.locator("#CodigoMunicipio").selectOption("68689");
  // Ningún control pasa del ancho del teléfono.
  for (const id of ["#CodigoDepartamento", "#CodigoMunicipio", "#AreaOcurrencia", "#Genero", "#IdHospital"]) {
    const caja = await page.locator(id).boundingBox();
    expect(caja.x + caja.width, id).toBeLessThanOrEqual(360);
  }
  await page.locator("input[name='Gravedad'][value='Moderado']").check();
  await page.locator("#Serpiente_ColorPatron").fill("Café con rombos oscuros");
  await page.locator("#AutorizaDatos").check();
}

test("consulta sin conexión y reporte guardado en el teléfono", async ({ page, context }) => {
  // 1. Con conexión: el service worker se instala y guarda las páginas esenciales.
  await page.goto("/");
  await page.evaluate(() => navigator.serviceWorker.ready);
  await page.goto("/PrimerosAuxilios");

  // 2. Sin conexión: lo guardado se ve; lo demás muestra "Sin conexión" con los números de emergencia (Foco 5).
  await context.setOffline(true);
  await page.reload();
  await expect(page.locator("h1")).toContainText("Primeros auxilios");
  await page.goto("/CentroEducativo");
  await expect(page.locator("h1")).toContainText("Sin conexión");
  await expect(page.locator("a[href='tel:123']").first()).toBeVisible();
  await page.evaluate(() => window.scrollTo(0, 0)); // la franja fija de emergencias queda arriba en la captura
  await page.screenshot({ path: `${capturas}/sin-conexion.png`, fullPage: true });
  await context.setOffline(false);

  // 3. Registro.
  await page.goto("/Cuenta/Registro");
  await page.locator("#Nombre").fill("Persona de prueba e2e");
  await page.locator("#Celular").fill(celular);
  await page.locator("#Contrasena").fill("lluvia en la vereda");
  await page.locator("#ConfirmacionContrasena").fill("lluvia en la vereda");
  await page.locator("#AceptaPolitica").check();
  await page.evaluate(() => window.scrollTo(0, 0)); // la franja fija de emergencias queda arriba en la captura
  await page.screenshot({ path: `${capturas}/registro.png`, fullPage: true });
  await page.getByRole("button", { name: "Crear cuenta" }).click();
  await expect(page).toHaveURL(/\/Reportes\/Nuevo/);
  // En 360 px, con sesión, logo, cuenta y menú caben en una sola fila sin cruzarse.
  const cajas = await Promise.all([".marca", ".cuenta", ".boton-menu"].map((s) => page.locator(s).boundingBox()));
  const centros = cajas.map((c) => c.y + c.height / 2);
  expect(Math.max(...centros) - Math.min(...centros)).toBeLessThanOrEqual(8);
  for (let i = 0; i + 1 < cajas.length; i++) expect(cajas[i].x + cajas[i].width).toBeLessThanOrEqual(cajas[i + 1].x);

  // 4. Reporte enviado sin señal: queda guardado en el teléfono.
  await llenarReporteSerpiente(page);
  await page.evaluate(() => window.scrollTo(0, 0)); // la franja fija de emergencias queda arriba en la captura
  await page.screenshot({ path: `${capturas}/nuevo-reporte.png`, fullPage: true });
  await context.setOffline(true);
  await page.getByRole("button", { name: "Enviar reporte" }).click();
  await expect(page.locator("#estado-envio")).toContainText("Pendiente de envío");

  // 5. Vuelve la señal pero el servidor no responde: sigue pendiente y aparece en Mis reportes.
  await page.route("**/api/reportes/sincronizar", (ruta) => ruta.abort());
  await context.setOffline(false);
  await page.goto("/Reportes");
  await expect(page.locator("#pendientes")).toBeVisible();
  // El botón "Enviar ahora" usa la tipografía y el alto mínimo del resto de botones.
  const boton = await page.locator("#enviar-ahora").evaluate((b) => [getComputedStyle(b).fontFamily, b.offsetHeight]);
  expect(boton[0]).toContain("Poppins");
  expect(boton[1]).toBeGreaterThanOrEqual(44);
  await expect(page.locator("#lista-pendientes li")).toHaveCount(1);
  await expect(page.locator("#lista-pendientes li")).toContainText("Pendiente de envío");
  await page.evaluate(() => window.scrollTo(0, 0)); // la franja fija de emergencias queda arriba en la captura
  await page.screenshot({ path: `${capturas}/mis-reportes-pendiente.png`, fullPage: true });

  // 6. "Enviar ahora": el pendiente llega y aparece Recibido.
  await page.unroute("**/api/reportes/sincronizar");
  await page.getByRole("button", { name: "Enviar ahora" }).click();
  await expect(page.locator("[data-numero-reporte]").first()).toContainText("Recibido");
  await expect(page.locator("#pendientes")).toBeHidden();

  // 7. Un reporte con conexión va directo a la confirmación.
  await page.goto("/Reportes/Nuevo");
  await llenarReporteSerpiente(page);
  await page.getByRole("button", { name: "Enviar reporte" }).click();
  await expect(page).toHaveURL(/\/Reportes\/Recibido\/\d+/);
  await expect(page.locator("h1")).toContainText("Reporte número");
  await page.evaluate(() => window.scrollTo(0, 0)); // la franja fija de emergencias queda arriba en la captura
  await page.screenshot({ path: `${capturas}/recibido.png`, fullPage: true });
});
