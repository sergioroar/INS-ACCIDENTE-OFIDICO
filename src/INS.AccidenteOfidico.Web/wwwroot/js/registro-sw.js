// Registra el service worker para consultar el aplicativo sin señal (HU-15).
if ("serviceWorker" in navigator) {
  window.addEventListener("load", function () {
    navigator.serviceWorker.register("/sw.js").catch(function () { /* sin service worker la página funciona igual */ });
  });
}
