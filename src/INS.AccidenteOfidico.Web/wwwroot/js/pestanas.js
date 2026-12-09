// Mejora progresiva: sin JavaScript las pestañas son enlaces a secciones visibles.
(function () {
  document.querySelectorAll('[data-pestanas]').forEach(function (contenedor) {
    // Los roles ARIA se ponen aquí: sin JavaScript son enlaces a secciones visibles, no pestañas.
    var lista = contenedor.querySelector('.pestanas__lista');
    var enlaces = Array.prototype.slice.call(lista.querySelectorAll('a'));
    var paneles = enlaces.map(function (a) { return document.getElementById(a.getAttribute('href').slice(1)); });
    lista.setAttribute('role', 'tablist');
    enlaces.forEach(function (a, i) {
      a.parentElement.setAttribute('role', 'presentation');
      a.setAttribute('role', 'tab');
      if (!a.id) a.id = 'pestana-' + paneles[i].id;
      paneles[i].setAttribute('role', 'tabpanel');
      paneles[i].setAttribute('aria-labelledby', a.id);
    });
    function activar(i, foco) {
      enlaces.forEach(function (a, j) {
        var activo = i === j;
        a.setAttribute('aria-selected', String(activo));
        a.setAttribute('tabindex', activo ? '0' : '-1');
        paneles[j].hidden = !activo;
      });
      if (foco) enlaces[i].focus();
    }
    enlaces.forEach(function (a, i) {
      a.setAttribute('aria-controls', paneles[i].id);
      a.addEventListener('click', function (e) { e.preventDefault(); activar(i, false); });
      a.addEventListener('keydown', function (e) {
        if (e.key === 'ArrowRight') activar((i + 1) % enlaces.length, true);
        if (e.key === 'ArrowLeft') activar((i - 1 + enlaces.length) % enlaces.length, true);
      });
    });
    var inicial = Math.max(0, enlaces.findIndex(function (a) { return a.getAttribute('href') === location.hash; }));
    contenedor.classList.add('pestanas--activas');
    activar(inicial, false);
  });
})();
