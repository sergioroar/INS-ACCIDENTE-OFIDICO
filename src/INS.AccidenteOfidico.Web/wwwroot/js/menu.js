// Menú principal plegable en pantallas angostas.
(function () {
  var boton = document.querySelector('.boton-menu');
  var menu = document.getElementById('menu-principal');
  if (!boton || !menu) return;
  boton.addEventListener('click', function () {
    var abierto = boton.getAttribute('aria-expanded') === 'true';
    boton.setAttribute('aria-expanded', String(!abierto));
    menu.classList.toggle('menu--abierto', !abierto);
  });
  document.addEventListener('keydown', function (e) {
    if (e.key === 'Escape' && boton.getAttribute('aria-expanded') === 'true') {
      boton.setAttribute('aria-expanded', 'false');
      menu.classList.remove('menu--abierto');
      boton.focus();
    }
  });
})();
