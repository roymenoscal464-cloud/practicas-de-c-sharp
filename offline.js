if ('serviceWorker' in navigator && window.isSecureContext && location.protocol !== 'file:') {
  const status = document.getElementById('offlineStatus');
  status.textContent = 'Preparando el juego sin conexión…';
  navigator.serviceWorker.register('./sw.js', {updateViaCache: 'none'}).then(() => {
    const timeout = setTimeout(() => {
      status.textContent = 'La descarga para jugar sin conexión aún está pendiente.';
    }, 30000);
    return navigator.serviceWorker.ready.then(() => {
      clearTimeout(timeout);
      status.textContent = 'Listo para jugar sin internet.';
    });
  }).catch(() => {
    status.textContent = 'La descarga sin conexión no se completó. Vuelve a abrir el juego con internet.';
  });
}
