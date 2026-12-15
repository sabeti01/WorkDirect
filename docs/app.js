'use strict';
const el=id=>document.getElementById(id);
let fa=navigator.language.startsWith('fa'), mode='idle', pending;
try {const saved=localStorage.getItem('wd-language');if(saved)fa=saved==='fa'}catch{}
const tr=(en,ir)=>fa?ir:en;
function render(){
  document.documentElement.lang=tr('en','fa');
  document.documentElement.dir=tr('ltr','rtl');
  const text={
    lang:tr('فارسی','English'),
    open:tr('Open ChatGPT ↗','باز کردن ChatGPT ↗'),
    test:mode==='busy'?tr('Checking…','در حال بررسی…'):tr('Check connection','بررسی اتصال'),
    scope:tr('This web app uses your existing network. It cannot change the ChatGPT app’s proxy or VPN.','این وب‌اپ از اینترنت فعلی گوشی استفاده می‌کند و تنظیمات پروکسی یا VPN اپ اصلی را تغییر نمی‌دهد.'),
    how:tr('Add to Home Screen','افزودن به صفحهٔ اصلی'),
    prompt:tr('Install WorkDirect','نصب ورک دایرکت'),
    ios:tr('iPhone and iPad · Open this page in Safari. Tap Share, then Add to Home Screen and Add.','آیفون و آیپد — صفحه را در Safari باز کنید. از Share گزینهٔ Add to Home Screen و سپس Add را بزنید.'),
    android:tr('Android · In Chrome, open the ⋮ menu and choose Add to Home screen or Install app.','اندروید — از منوی سه‌نقطهٔ Chrome گزینهٔ Add to Home screen یا Install app را انتخاب کنید.'),
    tips:tr('What does the check mean?','این بررسی چه چیزی را نشان می‌دهد؟'),
    help:tr('On request, this browser contacts chatgpt.com without cookies. Any response counts, including errors. A network block or timeout can prevent a result. Open ChatGPT and send a message to test Work. Only this guide is available offline.','با انتخاب بررسی اتصال، مرورگر بدون کوکی به chatgpt.com درخواست می‌فرستد. هر پاسخ، حتی خطای سرور، ثبت می‌شود. برای اطمینان در Work پیام بفرستید. در حالت آفلاین فقط راهنما در دسترس است.'),
    status:tr('Service status ↗','وضعیت سرویس ↗')
  };
  const states={
    idle:[tr('Check access to ChatGPT','بررسی دسترسی به ChatGPT'),tr('Test whether this browser gets a response from chatgpt.com, or open ChatGPT now.','می‌توانید پاسخ سایت را در مرورگر بررسی کنید یا همین حالا وارد چت‌جی‌پی‌تی شوید.')],
    busy:[tr('Waiting for a response','منتظر پاسخ سایت'),tr('This takes up to 10 seconds.','این بررسی تا ۱۰ ثانیه طول می‌کشد.')],
    ok:[tr('A response arrived','سایت پاسخ داد'),tr('An error page can also respond. Send a message in Work to confirm your session.','ممکن است پاسخ، صفحهٔ خطا باشد. برای تأیید اتصال در Work پیام بفرستید.')],
    fail:[tr('No response confirmed','پاسخی تأیید نشد'),tr('Check your connection or try opening ChatGPT in your browser.','اتصال اینترنت را بررسی کنید یا سایت را در مرورگر باز کنید.')]
  };
  [text.headline,text.message]=states[mode];
  for(const [id,value] of Object.entries(text))el(id).textContent=value;
  el('test').disabled=mode==='busy';el('led').dataset.mode=mode;
}
el('lang').onclick=()=>{fa=!fa;render();try{localStorage.setItem('wd-language',tr('en','fa'))}catch{}};
el('test').onclick=async()=>{
  mode='busy';render();
  const controller=new AbortController(),timeout=setTimeout(()=>controller.abort(),10000);
  try{
    await fetch('https://chatgpt.com/',{method:'HEAD',mode:'no-cors',credentials:'omit',cache:'no-store',referrerPolicy:'no-referrer',signal:controller.signal});
    mode='ok';
  }catch{mode='fail'}finally{clearTimeout(timeout);render()}
};
window.addEventListener('beforeinstallprompt',event=>{event.preventDefault();pending=event;el('prompt').hidden=false});
el('prompt').onclick=async()=>{if(pending){await pending.prompt();pending=null;el('prompt').hidden=true}};
if('serviceWorker' in navigator)navigator.serviceWorker.register('./sw.js').catch(()=>{});
render();
