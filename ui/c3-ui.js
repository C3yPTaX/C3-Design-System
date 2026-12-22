/*
  C3yPTaX UI: Verhalten zu c3-ui.css. Keine Abhängigkeiten.
  Als normales Skript am Ende von body laden. Was im HTML steht, wird sofort verdrahtet,
  später eingefügte Elemente mit C3.init(element). Markup für jeden Baustein: ui/web.md

  C3.init(element)
  C3.icon(name)                     SVG als Text. Im HTML: <svg class="c3-icon"><use href="#i-name"/></svg>
  C3.toast(art, titel, text)        art: success, info, warning, danger
  C3.confirm({ title, text, action, danger })   ersetzt confirm(), liefert ein Promise mit true oder false
  C3.openDialog(id)                 auch über data-open="id"
  C3.closeDialog(id)                auch über data-close im Dialog
  C3.openMenu(menu, trigger)        Menü am Auslöser öffnen, auch über data-menu="id"
  C3.closeMenu()
  C3.progress(button)               liefert { set(prozent), done(text), fail(text), reset() }
  C3.handoff(box, rows)             tauscht das Skeleton in box Zeile für Zeile gegen rows
  C3.enter(seite)                   Karten einer Seite nacheinander einblenden
  C3.glide(container)               Markierung neu ausrichten

  Ereignis c3-hold am Button        Halten abgeschlossen
  Ereignis c3-hold-tap              nur kurz geklickt (unter 350 ms) oder von einer Sprachausgabe ausgelöst
  Ereignis c3-open, c3-close        am Dialog (.c3-overlay)
*/
const C3 = (() => {
  const all = (s, r) => [...(r.matches && r.matches(s) ? [r] : []), ...r.querySelectorAll(s)];
  const once = el => !el.c3Ready && (el.c3Ready = true);
  const ms = name => parseFloat(getComputedStyle(document.documentElement).getPropertyValue(name)) || 0;

  /* Symbole: 16er-Raster, 1,5 px Linie. Dieselben Namen wie C3Ui.Icons unter Windows -- */
  const ICONS = {
    'grid': '<g fill="none" stroke="currentColor" stroke-width="1.5"><rect x="2" y="2" width="5" height="5" rx="1"/><rect x="9" y="2" width="5" height="5" rx="1"/><rect x="2" y="9" width="5" height="5" rx="1"/><rect x="9" y="9" width="5" height="5" rx="1"/></g>',
    'layers': '<g fill="none" stroke="currentColor" stroke-width="1.5" stroke-linejoin="round"><path d="M8 2 14 5 8 8 2 5Z"/><path d="m2 8 6 3 6-3"/><path d="m2 11 6 3 6-3"/></g>',
    'window': '<g fill="none" stroke="currentColor" stroke-width="1.5"><rect x="1.75" y="2.75" width="12.5" height="10.5" rx="1.5"/><path d="M2 6h12"/></g>',
    'device': '<g fill="none" stroke="currentColor" stroke-width="1.5"><rect x="4" y="4" width="8" height="8" rx="1.5"/><path d="M6 1.5V4M10 1.5V4M6 12v2.5M10 12v2.5M1.5 6H4M1.5 10H4M12 6h2.5M12 10h2.5"/></g>',
    'list': '<g fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round"><path d="M5.5 4h8M5.5 8h8M5.5 12h8"/><circle cx="2.5" cy="4" r=".5"/><circle cx="2.5" cy="8" r=".5"/><circle cx="2.5" cy="12" r=".5"/></g>',
    'palette': '<g fill="none" stroke="currentColor" stroke-width="1.5"><circle cx="8" cy="8" r="6"/><circle cx="8" cy="5" r=".75" fill="currentColor"/><circle cx="5" cy="8" r=".75" fill="currentColor"/><circle cx="11" cy="8" r=".75" fill="currentColor"/></g>',
    'blocks': '<g fill="none" stroke="currentColor" stroke-width="1.5"><rect x="2" y="2" width="12" height="4" rx="1"/><rect x="2" y="9" width="5" height="5" rx="1"/><rect x="9" y="9" width="5" height="5" rx="1"/></g>',
    'motion': '<g fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round"><path d="M2 12c3 0 4-8 7-8s3 4 5 4"/></g>',
    'image': '<g fill="none" stroke="currentColor" stroke-width="1.5" stroke-linejoin="round"><rect x="2" y="3" width="12" height="10" rx="1.5"/><path d="m2.5 11 3.5-3.5 3 3 2-2 2.5 2.5"/></g>',
    'settings': '<g fill="none" stroke="currentColor" stroke-width="1.5"><circle cx="8" cy="8" r="2.25"/><path d="M8 1.5v2M8 12.5v2M1.5 8h2M12.5 8h2M3.4 3.4l1.4 1.4M11.2 11.2l1.4 1.4M3.4 12.6l1.4-1.4M11.2 4.8l1.4-1.4"/></g>',
    'search': '<g fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round"><circle cx="7" cy="7" r="4.5"/><path d="m10.5 10.5 3 3"/></g>',
    'minus': '<path d="M3 8h10" fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round"/>',
    'plus': '<path d="M8 3v10M3 8h10" fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round"/>',
    'chevron': '<path d="m4 6 4 4 4-4" fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"/>',
    'check': '<path d="m3.5 8.5 3 3 6-7" fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"/>',
    'close': '<path d="m4 4 8 8M12 4l-8 8" fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round"/>',
    'info': '<g fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round"><circle cx="8" cy="8" r="6"/><path d="M8 7.5V11"/><circle cx="8" cy="5" r=".5" fill="currentColor"/></g>',
    'warn': '<g fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"><path d="M8 2 14.5 13.5h-13Z"/><path d="M8 6.5v3"/><circle cx="8" cy="11.5" r=".4" fill="currentColor"/></g>',
    'error': '<g fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round"><circle cx="8" cy="8" r="6"/><path d="m6 6 4 4M10 6l-4 4"/></g>',
    'ok': '<g fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"><circle cx="8" cy="8" r="6"/><path d="m5.5 8.2 1.8 1.8 3.2-3.6"/></g>',
    'more': '<g fill="currentColor"><circle cx="3.5" cy="8" r="1.1"/><circle cx="8" cy="8" r="1.1"/><circle cx="12.5" cy="8" r="1.1"/></g>',
    'download': '<g fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"><path d="M8 2.5v8M4.5 7 8 10.5 11.5 7M3 13.5h10"/></g>',
    'refresh': '<g fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"><path d="M13 8a5 5 0 1 1-1.5-3.5"/><path d="M13 2.5V5h-2.5"/></g>',
    'copy': '<g fill="none" stroke="currentColor" stroke-width="1.5"><rect x="5" y="5" width="8.5" height="8.5" rx="1.5"/><path d="M11 5V3.5A1.5 1.5 0 0 0 9.5 2h-6A1.5 1.5 0 0 0 2 3.5v6A1.5 1.5 0 0 0 3.5 11H5"/></g>',
    'edit': '<path d="M10.5 2.5 13.5 5.5 6 13H3v-3Z" fill="none" stroke="currentColor" stroke-width="1.5" stroke-linejoin="round"/>',
    'trash': '<g fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round"><path d="M2.5 4.5h11M6 4.5V3h4v1.5M4 4.5l.7 9h6.6l.7-9"/></g>',
    'folder': '<path d="M2 4.5A1.5 1.5 0 0 1 3.5 3h3l1.5 1.5h4.5A1.5 1.5 0 0 1 14 6v5.5a1.5 1.5 0 0 1-1.5 1.5h-9A1.5 1.5 0 0 1 2 11.5Z" fill="none" stroke="currentColor" stroke-width="1.5" stroke-linejoin="round"/>',
    'cloud-off': '<g fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round"><path d="M4.5 12.5h7a3 3 0 0 0 .7-5.9A4.5 4.5 0 0 0 4 6.2a3.2 3.2 0 0 0 .5 6.3Z"/><path d="m2 2 12 12"/></g>',
    'play': '<g fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"><path d="M5 3 12.5 8 5 13Z"/></g>',
    'stop': '<g fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"><rect x="3.5" y="3.5" width="9" height="9" rx="1.5"/></g>',
    'pause': '<g fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"><path d="M5.5 3.5v9M10.5 3.5v9"/></g>',
    'lock': '<g fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"><rect x="3" y="7" width="10" height="6.5" rx="1.5"/><path d="M5.5 7V5a2.5 2.5 0 0 1 5 0v2"/></g>',
    'key': '<g fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"><circle cx="5" cy="11" r="2.75"/><path d="m7 9 6-6M10.5 5.5l2 2"/></g>',
    'user': '<g fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"><circle cx="8" cy="5.25" r="2.75"/><path d="M2.75 13.5a5.25 5.25 0 0 1 10.5 0"/></g>',
    'eye': '<g fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"><path d="M1.5 8C3 5 5.3 3.5 8 3.5s5 1.5 6.5 4.5c-1.5 3-3.8 4.5-6.5 4.5S3 11 1.5 8Z"/><circle cx="8" cy="8" r="2"/></g>',
    'eye-off': '<g fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"><path d="M1.5 8C3 5 5.3 3.5 8 3.5s5 1.5 6.5 4.5c-1.5 3-3.8 4.5-6.5 4.5S3 11 1.5 8Z"/><path d="m2.5 2.5 11 11"/></g>',
    'bell': '<g fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"><path d="M4 7a4 4 0 0 1 8 0c0 3 1 4 1.5 4.5h-11C3 11 4 10 4 7Z"/><path d="M6.5 14h3"/></g>',
    'upload': '<g fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"><path d="M8 10.5v-8M4.5 6 8 2.5 11.5 6M3 13.5h10"/></g>',
    'globe': '<g fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"><circle cx="8" cy="8" r="6"/><path d="M2 8h12M8 2c2 1.7 3 3.7 3 6s-1 4.3-3 6M8 2c-2 1.7-3 3.7-3 6s1 4.3 3 6"/></g>',
    'external': '<g fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"><path d="M9.5 2.5h4v4M13.5 2.5 7.5 8.5M6.5 3.5h-2A1.5 1.5 0 0 0 3 5v6.5A1.5 1.5 0 0 0 4.5 13H11a1.5 1.5 0 0 0 1.5-1.5v-2"/></g>',
    'record': '<g fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"><circle cx="8" cy="8" r="6"/><circle cx="8" cy="8" r="2.5" fill="currentColor" stroke="none"/></g>',
    'camera': '<g fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"><path d="M2 5.5A1.5 1.5 0 0 1 3.5 4h1.75L6.5 2.5h3L10.75 4h1.75A1.5 1.5 0 0 1 14 5.5V11a1.5 1.5 0 0 1-1.5 1.5h-9A1.5 1.5 0 0 1 2 11Z"/><circle cx="8" cy="8" r="2.25"/></g>',
    'clock': '<g fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"><circle cx="8" cy="8" r="6"/><path d="M8 4.5V8l2.5 1.5"/></g>',
    'power': '<g fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"><path d="M8 2v5.5M4.5 4.2a5.25 5.25 0 1 0 7 0"/></g>',
    'log': '<g fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"><rect x="3" y="2" width="10" height="12" rx="1.5"/><path d="M5.5 5.5h5M5.5 8h5M5.5 10.5h3"/></g>',
    'mouse': '<g fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"><rect x="4" y="2" width="8" height="12" rx="4"/><path d="M8 4.75v2"/></g>',
    'keyboard': '<g fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"><rect x="1.5" y="4" width="13" height="8.5" rx="1.5"/><path d="M4.25 6.75h.01M6.75 6.75h.01M9.25 6.75h.01M11.75 6.75h.01M5.5 9.75h5"/></g>',
  };
  const sprite = document.createElementNS('http://www.w3.org/2000/svg', 'svg');
  sprite.setAttribute('aria-hidden', 'true'); sprite.setAttribute('width', 0); sprite.setAttribute('height', 0);
  sprite.style.position = 'absolute';
  sprite.innerHTML = Object.entries(ICONS).map(([n, s]) => `<symbol id="i-${n}" viewBox="0 0 16 16">${s}</symbol>`).join('');
  document.body.prepend(sprite);
  const icon = name => {
    if (!ICONS[name]) throw new Error(`Unbekanntes Symbol: ${name}. Vorhanden: ${Object.keys(ICONS).join(', ')}`);
    return `<svg class="c3-icon" aria-hidden="true"><use href="#i-${name}"/></svg>`;
  };

  /* Gleitende Markierung ------------------------------------------------------ */
  const ACTIVE = '[aria-selected="true"], [aria-pressed="true"], [aria-current]:not([aria-current="false"])';
  function glide(box, instant) {
    const mark = box.querySelector('.c3-glide'), on = box.querySelector(ACTIVE);
    if (!mark || !on || !on.offsetWidth) return;
    const l = on.offsetLeft, t = on.offsetTop;
    mark.classList.toggle('is-back', l < (mark.c3L ?? l) || t < (mark.c3T ?? t));
    // Aus dem Verborgenen kommend gibt es keinen Weg, den man zeigen könnte
    mark.classList.toggle('is-instant', !!instant || mark.c3L === undefined);
    mark.c3L = l; mark.c3T = t;
    const set = (k, v) => mark.style.setProperty('--glide-' + k, v + 'px');
    set('l', l); set('t', t);
    set('r', box.clientWidth - l - on.offsetWidth); set('b', box.clientHeight - t - on.offsetHeight);
  }
  const resized = new ResizeObserver(list => list.forEach(e => {
    // Nur bei echter Größenänderung springen, sonst würde die erste Meldung die Bewegung abbrechen
    const size = e.target.clientWidth + 'x' + e.target.clientHeight;
    if (e.target.c3Size !== size) { e.target.c3Size = size; glide(e.target, true); }
  }));

  /* Menü, das aus seinem Auslöser wächst -------------------------------------- */
  let menu = null, trigger = null;
  function closeMenu(refocus) {
    if (!menu) return;
    const m = menu, t = trigger;
    menu = trigger = null;
    m.classList.remove('is-open');
    t.setAttribute('aria-expanded', 'false');
    if (refocus) t.focus();
    setTimeout(() => { if (m !== menu && m.matches(':popover-open')) m.hidePopover(); }, ms('--c3-motion-duration-fast'));
  }
  function openMenu(m, t) {
    closeMenu();
    if (!m.hasAttribute('popover')) m.setAttribute('popover', 'manual');
    if (!m.matches(':popover-open')) m.showPopover();
    const r = t.getBoundingClientRect(), gap = 4, edge = 8, list = m.getAttribute('role') === 'listbox';
    m.style.minWidth = list ? r.width + 'px' : '';
    const w = m.offsetWidth, h = m.offsetHeight, cx = r.left + r.width / 2;
    const below = r.bottom + gap + h + edge <= innerHeight || r.top - gap - h < edge;
    const left = Math.max(edge, Math.min(list || cx < innerWidth / 2 ? r.left : r.right - w, innerWidth - w - edge));
    const top = Math.max(edge, Math.min(below ? r.bottom + gap : r.top - gap - h, innerHeight - h - edge));
    m.style.left = left + 'px'; m.style.top = top + 'px';
    m.style.transformOrigin = `${Math.max(0, Math.min(w, cx - left))}px ${below ? 0 : h}px`;
    void m.offsetWidth;
    m.classList.add('is-open');
    t.setAttribute('aria-expanded', 'true');
    menu = m; trigger = t;
    const first = m.querySelector('[aria-selected="true"]') || m.querySelector('.c3-menu__item');
    if (first) first.focus({ preventScroll: true });
  }
  const toggleMenu = (m, t) => menu === m && trigger === t ? closeMenu() : openMenu(m, t);
  document.addEventListener('pointerdown', e => { if (menu && !menu.contains(e.target) && !trigger.contains(e.target)) closeMenu(); });
  document.addEventListener('scroll', e => { if (menu && !menu.contains(e.target)) closeMenu(); }, { passive: true, capture: true });
  addEventListener('resize', () => closeMenu());
  document.addEventListener('keydown', e => {
    if (!menu) return;
    const items = [...menu.querySelectorAll('.c3-menu__item')], i = items.indexOf(document.activeElement);
    const go = { ArrowDown: i + 1, ArrowUp: i - 1, Home: 0, End: -1 }[e.key];
    if (go !== undefined) { e.preventDefault(); items.at(go % items.length).focus(); }
    if (e.key === 'Escape') { e.stopPropagation(); closeMenu(true); }
    if (e.key === 'Tab') closeMenu(true);
  }, true);

  /* Dialoge ------------------------------------------------------------------- */
  const dialogs = [];
  const node = d => { const el = typeof d === 'string' ? document.getElementById(d) : d; if (!el) throw new Error(`Dialog nicht gefunden: ${d}`); return el; };
  const fields = ov => [...ov.querySelectorAll('input:not([type="checkbox"]):not([type="radio"]), textarea')];
  // Mit ungespeicherten Eingaben schließen Escape und ein Klick daneben nicht
  const dirty = ov => fields(ov).some((f, i) => f.value !== (ov.c3Start || [])[i]);
  function openDialog(d) {
    const ov = node(d);
    if (dialogs.includes(ov)) return;
    closeMenu();
    document.querySelectorAll('.c3-toast').forEach(t => t.c3Brief && t.c3Remove());   // der Dialog braucht die Fläche
    ov.c3From = document.activeElement;
    ov.dispatchEvent(new CustomEvent('c3-open'));
    ov.c3Start = fields(ov).map(f => f.value);
    dialogs.push(ov);
    ov.style.zIndex = 50 + dialogs.length;
    void ov.offsetWidth;
    ov.classList.add('is-open'); ov.setAttribute('aria-hidden', 'false');
    // Erst nach dem Umschalten der Sichtbarkeit lässt sich der Fokus setzen
    setTimeout(() => {
      const first = fields(ov).find(f => !f.disabled && f.offsetParent) || ov.querySelector('.c3-dialog__footer [data-close]') || ov.querySelector('button');
      if (first && dialogs.at(-1) === ov) first.focus();
    }, 40);
  }
  function closeDialog(d) {
    const ov = node(d), i = dialogs.indexOf(ov);
    if (i < 0) return;
    dialogs.splice(i, 1);
    if (ov.c3From && document.contains(ov.c3From)) ov.c3From.focus();
    ov.classList.remove('is-open'); ov.setAttribute('aria-hidden', 'true');
    ov.dispatchEvent(new CustomEvent('c3-close'));
  }
  document.addEventListener('click', e => {
    const c = e.target.closest('[data-close]'), o = e.target.closest('[data-open]');
    if (c) closeDialog(c.closest('.c3-overlay'));
    if (o) openDialog(o.dataset.open);
  });
  document.addEventListener('mousedown', e => { const ov = dialogs.at(-1); if (ov && e.target === ov && !dirty(ov)) closeDialog(ov); });
  document.addEventListener('keydown', e => {
    const ov = dialogs.at(-1);
    if (!ov) return;
    if (e.key === 'Escape' && !dirty(ov)) closeDialog(ov);
    if (e.key !== 'Tab') return;
    const f = [...ov.querySelectorAll('button, input, textarea, a[href], [tabindex="0"]')].filter(x => !x.disabled && x.tabIndex >= 0 && x.offsetParent);
    const to = e.shiftKey && document.activeElement === f[0] ? f.at(-1) : !e.shiftKey && document.activeElement === f.at(-1) ? f[0] : null;
    if (to) { e.preventDefault(); to.focus(); }
  });
  function confirm({ title, text = '', action = 'Weiter', danger = false }) {
    return new Promise(done => {
      const ov = document.createElement('div');
      ov.className = 'c3-overlay';
      ov.innerHTML = `<div class="c3-dialog" role="alertdialog" aria-modal="true" style="width:min(400px,100%)">
        <div class="c3-dialog__header"><h2 class="c3-heading"></h2></div>
        <div class="c3-dialog__body"><p class="c3-small" style="color:var(--c3-color-text-secondary)"></p></div>
        <div class="c3-dialog__footer"><button type="button" class="c3-btn" data-close>Abbrechen</button><button type="button" class="c3-btn ${danger ? 'c3-btn--danger' : 'c3-btn--primary'}" data-close></button></div></div>`;
      const box = ov.firstElementChild, ok = ov.querySelectorAll('button')[1];
      box.setAttribute('aria-label', title);
      ov.querySelector('h2').textContent = title; ov.querySelector('p').textContent = text; ok.textContent = action;
      let yes = false;
      ok.addEventListener('click', () => { yes = true; });
      ov.addEventListener('c3-close', () => { setTimeout(() => ov.remove(), ms('--c3-motion-duration-slow')); done(yes); });
      document.body.append(ov);
      openDialog(ov);
    });
  }

  /* Toasts -------------------------------------------------------------------- */
  const TONES = { success: ['ok', 'status-success'], info: ['info', 'accent-text'], warning: ['warn', 'status-warning'], danger: ['error', 'status-danger'] };
  function toast(tone, title, text) {
    if (!TONES[tone]) throw new Error(`Unbekannte Art: ${tone}. Möglich: ${Object.keys(TONES).join(', ')}`);
    let box = document.querySelector('.c3-toasts');
    if (!box) { box = document.createElement('div'); box.className = 'c3-toasts'; box.setAttribute('aria-live', 'polite'); document.body.append(box); }
    const el = document.createElement('div'), [symbol, color] = TONES[tone];
    el.className = 'c3-toast'; el.setAttribute('role', tone === 'danger' ? 'alert' : 'status');
    el.innerHTML = `${icon(symbol)}<div class="c3-toast__body"><div class="c3-toast__title"></div><div class="c3-toast__text"></div></div><button type="button" class="c3-btn c3-btn--ghost c3-btn--icon c3-btn--sm" aria-label="Schließen">${icon('close')}</button>`;
    el.firstElementChild.style.color = `var(--c3-color-${color})`;
    el.querySelector('.c3-toast__title').textContent = title; el.querySelector('.c3-toast__text').textContent = text;
    let timer = 0;
    el.c3Brief = tone !== 'danger';   // Fehler bleiben bis zum Schließen
    el.c3Remove = () => { clearTimeout(timer); el.classList.add('is-leaving'); el.addEventListener('animationend', () => el.remove(), { once: true }); setTimeout(() => el.remove(), 400); };
    const start = () => { if (el.c3Brief) timer = setTimeout(el.c3Remove, 5000); };
    // Unter dem Mauszeiger läuft die Zeit nicht ab
    el.addEventListener('pointerenter', () => clearTimeout(timer)); el.addEventListener('pointerleave', start);
    el.querySelector('button').addEventListener('click', el.c3Remove);
    box.append(el);
    while (box.children.length > 3) box.firstElementChild.remove();
    start();
  }

  /* Seite einblenden ---------------------------------------------------------- */
  function enter(page) {
    page.querySelectorAll('.c3-page__header, .c3-card, [data-enter]').forEach((el, i) => {
      el.classList.remove('c3-enter'); void el.offsetWidth;
      el.style.setProperty('--i', Math.min(i, 6)); el.classList.add('c3-enter');
    });
  }

  /* Halten zum Bestätigen ----------------------------------------------------- */
  function hold(btn) {
    const fill = document.createElement('span');
    fill.className = 'c3-btn__fill'; fill.setAttribute('aria-hidden', 'true');
    fill.append(...[...btn.childNodes].map(n => n.cloneNode(true)));
    btn.append(fill);
    let since = 0, done = false, key = false;
    const start = () => { if (btn.disabled || since) return; since = performance.now(); done = false; btn.classList.add('is-holding'); };
    // Wer länger hält und dann loslässt, bricht ab. Das ist kein Klick mehr.
    const stop = () => { if (since && performance.now() - since > 350) done = true; since = 0; btn.classList.remove('is-holding'); };
    fill.addEventListener('transitionend', e => {
      if (e.propertyName !== 'clip-path' || !btn.classList.contains('is-holding')) return;
      done = true; stop();
      btn.dispatchEvent(new CustomEvent('c3-hold', { bubbles: true }));
    });
    btn.addEventListener('pointerdown', e => { if (e.button === 0) start(); });
    ['pointerup', 'pointerleave', 'pointercancel', 'blur'].forEach(n => btn.addEventListener(n, stop));
    btn.addEventListener('contextmenu', e => e.preventDefault());
    btn.addEventListener('keydown', e => { if (e.key === ' ' || e.key === 'Enter') { e.preventDefault(); if (!e.repeat) { key = true; start(); } } });
    btn.addEventListener('keyup', e => {
      if (!key || (e.key !== ' ' && e.key !== 'Enter')) return;
      e.preventDefault(); key = false; stop(); if (!done) tap();
    });
    const tap = () => btn.dispatchEvent(new CustomEvent('c3-hold-tap', { bubbles: true }));
    // Klicks ohne Zeiger (detail 0) kommen von einer Sprachausgabe und zählen immer
    btn.addEventListener('click', e => { if (!done || e.detail === 0) tap(); done = false; });
  }

  /* Button wird Fortschritt --------------------------------------------------- */
  function progress(btn) {
    let label = btn.querySelector('.c3-btn__label');
    if (!label) {
      label = document.createElement('span'); label.className = 'c3-btn__label';
      label.append(...btn.childNodes);
      const bar = document.createElement('span'); bar.className = 'c3-btn__bar';
      btn.append(bar, label);
      btn.c3Idle = label.innerHTML;
      btn.c3MinWidth = btn.style.minWidth;
      btn.classList.add('is-preparing', 'c3-btn--progress');
      void btn.offsetWidth;
      btn.classList.remove('is-preparing');
    }
    const swap = (state, html) => {
      const changed = btn.dataset.state !== state;
      btn.dataset.state = state;
      label.innerHTML = html;
      if (changed) { label.classList.remove('is-swapped'); void label.offsetWidth; label.classList.add('is-swapped'); }
    };
    const text = s => { const d = document.createElement('span'); d.textContent = s; return d.outerHTML; };
    const CHECK = '<svg class="c3-icon" viewBox="0 0 16 16" aria-hidden="true"><path d="m3.5 8.5 3 3 6-7" fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"/></svg>';
    const api = {
      set(v) {
        v = Math.max(0, Math.min(100, v));
        if (btn.dataset.state !== 'running') btn.style.minWidth = btn.offsetWidth + 'px'; // Breite bleibt stehen
        btn.setAttribute('aria-busy', 'true');
        btn.style.setProperty('--progress', v);
        swap('running', Math.round(v) + ' %');
      },
      done(s) { btn.removeAttribute('aria-busy'); swap('done', CHECK + text(s)); },
      fail(s) { btn.removeAttribute('aria-busy'); swap('error', text(s)); },
      reset() { btn.removeAttribute('aria-busy'); btn.style.removeProperty('--progress'); btn.style.minWidth = btn.c3MinWidth; swap('idle', btn.c3Idle); },
    };
    return api;
  }

  /* Übergabe vom Skeleton an den Inhalt --------------------------------------- */
  const number = rows => rows.forEach((r, i) => { r.classList.add('c3-handoff__row'); r.style.setProperty('--i', Math.min(i, 5)); });
  function handoff(box, rows) {
    const content = document.createElement('div'); content.className = 'c3-handoff__content c3-list';
    content.append(...rows); number(rows);
    const skeleton = box.querySelector('.c3-handoff__skeleton');
    number([...skeleton.children]);
    box.append(content);
    void box.offsetWidth;
    box.setAttribute('aria-busy', 'false');
    const last = ms('--c3-motion-duration-slow') + 5 * ms('--c3-motion-duration-stagger');
    setTimeout(() => skeleton.remove(), last);
  }

  /* Lichtfelder ---------------------------------------------------------------
     Alle drei Felder werden zusammen berechnet, erst danach kommt feines Rauschen dazu und dann wird gerundet.
     So gibt es weder Ringe noch Kanten. Die Kurve (1 - r²) hoch 3,5 läuft innen und außen ohne Knick aus. */
  const LIGHTS = [['base', 1, .6, .6, 1.24], ['secondary', .8, .7, 1.08, .18], ['accent', .9, .7, .08, -.16]];   // Größe x, y, Lage x, y
  const GRAIN = 2.5;   // Farbstufen. Unter Glas bleibt davon nur ein Drittel übrig, das muss zum Glätten noch reichen
  function lights(box) {
    const cv = document.createElement('canvas'), ctx = cv.getContext('2d', { willReadFrequently: true });
    if (!ctx) return;
    const color = name => {
      ctx.clearRect(0, 0, 1, 1); ctx.fillStyle = '#000';
      ctx.fillStyle = getComputedStyle(box).getPropertyValue(name).trim();
      const s = ctx.fillStyle;   // der Browser liefert #rrggbb oder rgba(r, g, b, a)
      if (s[0] === '#') return [1, 3, 5].map(i => parseInt(s.slice(i, i + 2), 16)).concat(1);
      return s.match(/[\d.]+/g).map(Number);
    };
    const grain = new Float32Array(65536).map(() => (Math.random() - Math.random()) * GRAIN);
    let lastW = 0, lastH = 0, lastScale = 0;
    function draw() {
      const w = box.clientWidth, h = box.clientHeight;
      if (!w || !h) return;
      let scale = devicePixelRatio || 1;
      while (w * h * scale * scale > 4e6) scale /= 2;   // 4K und Handys mit feinem Bildschirm: halbe Auflösung reicht
      // Wird das Fenster nur etwas niedriger, etwa durch die Leisten am Handy, bleibt das Bild stehen
      if (w === lastW && scale === lastScale && h <= lastH && h > lastH * .8) return;
      lastW = w; lastH = h; lastScale = scale;
      const W = Math.round(w * scale), H = Math.round(h * scale);
      const max = Math.max(W, H), [cr, cg, cb] = color('--c3-color-bg-canvas'), img = new ImageData(W, H), px = img.data;
      const L = LIGHTS.map(([n, rx, ry, x, y]) => { const c = color('--c3-color-light-' + n); return { r: c[0], g: c[1], b: c[2], a: c[3], sx: 1 / (rx * max), sy: 1 / (ry * max), x: x * W, y: y * H }; });
      for (let y = 0, k = 0; y < H; y++) {
        let n = Math.random() * 65536 | 0;
        const dy = L.map(l => ((y + .5 - l.y) * l.sy) ** 2);
        for (let x = 0; x < W; x++, k += 4) {
          let r = cr, g = cg, b = cb;
          for (let i = 0; i < 3; i++) {
            const l = L[i], dx = (x + .5 - l.x) * l.sx, u = 1 - dx * dx - dy[i];
            if (u <= 0) continue;
            const a = l.a * u * u * u * Math.sqrt(u);
            r += (l.r - r) * a; g += (l.g - g) * a; b += (l.b - b) * a;
          }
          px[k] = r + grain[n++ & 65535]; px[k + 1] = g + grain[n++ & 65535]; px[k + 2] = b + grain[n++ & 65535]; px[k + 3] = 255;
        }
      }
      cv.width = W; cv.height = H;
      cv.style.width = W / scale + 'px'; cv.style.height = H / scale + 'px';
      ctx.putImageData(img, 0, 0);
    }
    draw();
    box.append(cv);
    let timer = 0;
    // Beim ersten Erscheinen sofort, danach erst, wenn die Größe steht
    new ResizeObserver(() => { if (!lastW) return draw(); clearTimeout(timer); timer = setTimeout(draw, 120); }).observe(box);
  }

  /* Verdrahten ---------------------------------------------------------------- */
  function init(root = document) {
    all('.c3-lights', root).filter(once).forEach(lights);
    all('.c3-nav, .c3-tabs, .c3-segmented', root).filter(once).forEach(box => {
      glide(box, true);
      resized.observe(box);
      // aria-Zustand ist die einzige Wahrheit, die Markierung folgt ihm
      new MutationObserver(() => glide(box)).observe(box, { subtree: true, attributes: true, attributeFilter: ['aria-selected', 'aria-pressed', 'aria-current'] });
    });
    all('.c3-segmented button', root).filter(once).forEach(b => b.addEventListener('click', () => {
      b.parentElement.querySelectorAll('button').forEach(x => x.setAttribute('aria-pressed', String(x === b)));
    }));
    all('.c3-tabs', root).filter(t => !t.c3Tabs && (t.c3Tabs = true)).forEach(tabs => {
      const list = [...tabs.querySelectorAll('[role="tab"]')], panel = t => document.getElementById(t.getAttribute('aria-controls'));
      list.forEach((tab, i) => {
        tab.tabIndex = tab.getAttribute('aria-selected') === 'true' ? 0 : -1;
        tab.addEventListener('click', () => {
          if (tab.getAttribute('aria-selected') === 'true') return;
          list.forEach(t => {
            const on = t === tab, p = panel(t);
            t.setAttribute('aria-selected', String(on)); t.tabIndex = on ? 0 : -1;
            if (p) { p.hidden = !on; p.classList.toggle('is-entering', on); }
          });
        });
        tab.addEventListener('keydown', e => {
          const d = { ArrowRight: 1, ArrowLeft: -1 }[e.key];
          if (d) { const n = list[(i + d + list.length) % list.length]; n.focus(); n.click(); }
        });
      });
    });
    all('.c3-switch input', root).filter(once).forEach(i => i.addEventListener('change', () => i.closest('.c3-switch').classList.add('is-live')));
    all('.c3-search input', root).filter(once).forEach(i => i.addEventListener('keydown', e => {
      if (e.key !== 'Escape') return;
      e.preventDefault();
      if (i.value) { i.value = ''; i.dispatchEvent(new Event('input', { bubbles: true })); } else i.blur();
    }));
    all('.c3-btn--hold', root).filter(once).forEach(hold);
    all('.c3-number', root).filter(once).forEach(box => {
      const input = box.querySelector('input'), btns = [...box.querySelectorAll('.c3-number__btn')];
      const sync = () => btns.forEach(b => { b.disabled = input.disabled || (+b.dataset.step < 0 ? input.min !== '' && +input.value <= +input.min : input.max !== '' && +input.value >= +input.max); });
      const step = dir => { dir < 0 ? input.stepDown() : input.stepUp(); input.dispatchEvent(new Event('input', { bubbles: true })); input.dispatchEvent(new Event('change', { bubbles: true })); };
      btns.forEach(b => {
        let timer = 0;
        const halt = () => { clearTimeout(timer); clearInterval(timer); timer = 0; };
        // Gehalten läuft der Wert weiter
        b.addEventListener('pointerdown', e => { if (e.button !== 0) return; step(+b.dataset.step); timer = setTimeout(() => { timer = setInterval(() => b.disabled ? halt() : step(+b.dataset.step), 50); }, 400); });
        ['pointerup', 'pointerleave', 'pointercancel', 'blur'].forEach(n => b.addEventListener(n, halt));
        b.addEventListener('click', e => { if (e.detail === 0) step(+b.dataset.step); });   // Tastatur
      });
      input.addEventListener('input', sync);
      // Eigene Eingaben beim Verlassen auf den erlaubten Bereich bringen
      input.addEventListener('change', () => {
        if (input.value === '') input.value = input.min || 0;
        if (input.min !== '' && +input.value < +input.min) input.value = input.min;
        if (input.max !== '' && +input.value > +input.max) input.value = input.max;
        sync();
      });
      sync();
    });
    all('.c3-range', root).filter(once).forEach(range => {
      const fill = () => {
        const min = +range.min || 0, max = range.max === '' ? 100 : +range.max;
        range.style.setProperty('--fill', (max > min ? (range.value - min) / (max - min) * 100 : 0) + '%');
      };
      range.addEventListener('input', fill); fill();
    });
    all('.c3-select', root).filter(once).forEach(sel => {
      const btn = sel.querySelector('.c3-select__button'), m = sel.querySelector('.c3-menu');
      m.setAttribute('popover', 'manual');
      btn.addEventListener('click', () => toggleMenu(m, btn));
      m.querySelectorAll('.c3-menu__item').forEach(item => item.addEventListener('click', () => {
        m.querySelectorAll('.c3-menu__item').forEach(x => x.setAttribute('aria-selected', String(x === item)));
        btn.querySelector('span').textContent = item.textContent;
        closeMenu(true);
        sel.dispatchEvent(new Event('change', { bubbles: true }));
      }));
    });
    // data-menu="id": Aktionsmenü, das sich mehrere Auslöser teilen dürfen
    all('[data-menu]', root).filter(once).forEach(btn => {
      const m = document.getElementById(btn.dataset.menu);
      m.setAttribute('popover', 'manual');
      btn.setAttribute('aria-haspopup', 'menu'); btn.setAttribute('aria-expanded', 'false');
      btn.addEventListener('click', () => toggleMenu(m, btn));
      if (once(m)) m.addEventListener('click', e => { if (e.target.closest('.c3-menu__item')) closeMenu(true); });
    });
    all('.c3-disclosure__button', root).filter(once).forEach(b => b.addEventListener('click', () =>
      b.setAttribute('aria-expanded', String(b.getAttribute('aria-expanded') !== 'true'))));
  }

  document.addEventListener('pointermove', e => {
    const card = e.pointerType === 'mouse' && e.target.closest && e.target.closest('.c3-card');
    if (!card) return;
    const r = card.getBoundingClientRect();
    card.style.setProperty('--light-x', e.clientX - r.left + 'px'); card.style.setProperty('--light-y', e.clientY - r.top + 'px');
  }, { passive: true });

  init();
  return { init, icon, toast, confirm, openDialog, closeDialog, openMenu, closeMenu, progress, handoff, enter, glide };
})();
