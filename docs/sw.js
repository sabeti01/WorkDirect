const cacheName='workdirect-mobile-1.2.0';
const files=['./','./index.html','./style.css','./app.js','./icon-192.png','./icon-512.png','./app.webmanifest'];
self.addEventListener('install',e=>e.waitUntil(caches.open(cacheName).then(c=>c.addAll(files)).then(()=>self.skipWaiting())));
self.addEventListener('activate',e=>e.waitUntil((async()=>{
  for(const name of await caches.keys())if(name.startsWith('workdirect-mobile-')&&name!==cacheName)await caches.delete(name);
  await self.clients.claim();
})()));
self.addEventListener('fetch',e=>{
  if(e.request.method!=='GET'||!e.request.url.startsWith(self.registration.scope))return;
  e.respondWith(caches.open(cacheName).then(async c=>(await c.match(e.request))||fetch(e.request)));
});
