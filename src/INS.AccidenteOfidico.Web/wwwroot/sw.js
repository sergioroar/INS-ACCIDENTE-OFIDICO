// Service worker del aplicativo (HU-15). Cambiar VERSION al publicar para renovar la caché.
"use strict";
const VERSION = "2026-12-08.9";
const CACHE = "ofidismo-" + VERSION;

// Lo esencial para orientar sin señal.
const PRECARGA = [
  "/",
  "/PrimerosAuxilios",
  "/Prevencion",
  "/Serpientes",
  "/SinConexion",
  "/css/sitio.css",
  "/js/menu.js",
  "/js/pestanas.js",
  "/js/registro-sw.js",
  "/js/reporte.js",
  "/manifest.webmanifest",
  "/img/icono-192.png",
  "/img/icono-512.png",
  "/img/marca/logo-ins-negativo.png",
  "/img/marca/govco.png",
  "/fonts/poppins-latin-400-normal.woff2",
  "/fonts/poppins-latin-500-normal.woff2",
  "/fonts/poppins-latin-600-normal.woff2",
  "/fonts/poppins-latin-700-normal.woff2",
  "/img/serpiente-generica.svg",
  "/img/escorpion-generico.svg",
  "/img/arana-generica.svg",
  "/img/especies/bothrops-asper-400.webp",
  "/img/especies/bothrops-atrox-400.webp",
  "/img/especies/crotalus-durissus-400.webp",
  "/img/especies/lachesis-muta-400.webp",
  "/img/especies/micrurus-mipartitus-400.webp",
  "/img/especies/porthidium-nasutum-400.webp",
];

// Datos personales o con sesión: nunca se guardan.
const PRIVADAS = ["/api/", "/Cuenta/", "/Reportes"];

function esPrivada(url) {
  return PRIVADAS.some((p) => url.pathname.toLowerCase().startsWith(p.toLowerCase()));
}

self.addEventListener("install", (evento) => {
  evento.waitUntil(
    caches.open(CACHE)
      // credentials "omit": las páginas precargadas son las de una persona sin sesión.
      .then((cache) => cache.addAll(PRECARGA.map((u) => new Request(u, { credentials: "omit" }))))
      .then(() => self.skipWaiting())
  );
});

self.addEventListener("activate", (evento) => {
  evento.waitUntil(
    caches.keys()
      .then((claves) => Promise.all(claves.filter((c) => c.startsWith("ofidismo-") && c !== CACHE).map((c) => caches.delete(c))))
      .then(() => self.clients.claim())
  );
});

self.addEventListener("fetch", (evento) => {
  const peticion = evento.request;
  if (peticion.method !== "GET") return;
  const url = new URL(peticion.url);
  if (url.origin !== self.location.origin || esPrivada(url)) return;

  if (peticion.mode === "navigate") {
    evento.respondWith(navegar(peticion));
  } else {
    evento.respondWith(estatico(peticion));
  }
});

// Páginas: red primero; sin red, la copia guardada; sin copia, /SinConexion.
async function navegar(peticion) {
  const cache = await caches.open(CACHE);
  try {
    const respuesta = await fetch(peticion);
    if (respuesta.ok) cache.put(peticion, respuesta.clone());
    return respuesta;
  } catch {
    return (await cache.match(peticion)) ?? (await cache.match("/SinConexion")) ?? Response.error();
  }
}

// CSS, JS e imágenes: caché primero (la versión en ?v= no cambia el archivo guardado).
async function estatico(peticion) {
  const cache = await caches.open(CACHE);
  const guardada = await cache.match(peticion, { ignoreSearch: true });
  if (guardada) return guardada;
  const respuesta = await fetch(peticion);
  if (respuesta.ok) cache.put(peticion, respuesta.clone());
  return respuesta;
}
