const scope = self.registration.scope;
const cacheName = 'ruta-csharp-movil-v1:' + scope;
const shell = new URL('index.html', scope).href;
const files = ['', 'index.html', 'style.css', 'game.js', 'bank.js', 'offline.js', 'manifest.webmanifest', 'icon-192.png', 'icon-512.png'];
const assets = new Set(files.map(file => new URL(file, scope).href));

self.addEventListener('install', event => {
  event.waitUntil((async () => {
    const cache = await caches.open(cacheName);
    await cache.addAll([...assets].map(url => new Request(url, {cache:'reload'})));
    await self.skipWaiting();
  })());
});

self.addEventListener('activate', event => {
  event.waitUntil((async () => {
    const keys = await caches.keys();
    await Promise.all(keys.filter(key => key.startsWith('ruta-csharp-movil-') && key.endsWith(':' + scope) && key !== cacheName)
      .map(key => caches.delete(key)));
    await self.clients.claim();
  })());
});

self.addEventListener('fetch', event => {
  const {request} = event;
  if (request.method !== 'GET' || !request.url.startsWith(scope)) return;
  if (request.mode === 'navigate') {
    const url = new URL(request.url);
    if (url.pathname !== new URL(scope).pathname && url.pathname !== new URL(shell).pathname) return;
    event.respondWith(caches.open(cacheName).then(async cache => (await cache.match(shell)) || fetch(request)));
  } else if (assets.has(request.url)) {
    event.respondWith(caches.open(cacheName).then(async cache => (await cache.match(request)) || fetch(request)));
  }
});
