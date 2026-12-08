import { defineConfig, devices } from "@playwright/test";

// El flujo de GitHub Actions arranca el aplicativo publicado en http://localhost:5080 antes de estas pruebas.
export default defineConfig({
  testDir: ".",
  timeout: 120_000,
  retries: 0,
  reporter: [["list"], ["html", { open: "never", outputFolder: "informe" }]],
  use: {
    baseURL: process.env.URL_APLICATIVO ?? "http://localhost:5080",
    ...devices["Desktop Chrome"],
    viewport: { width: 360, height: 780 },
    locale: "es-CO",
    trace: "retain-on-failure",
  },
  projects: [{ name: "chromium" }],
});
