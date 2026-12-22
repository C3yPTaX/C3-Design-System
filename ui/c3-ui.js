/*
  C3yPTaX UI: Verhalten zu c3-ui.css. Keine Abhängigkeiten.
  Als normales Skript am Ende von body laden. Was im HTML steht, wird sofort verdrahtet,
  später eingefügte Elemente mit C3.init(element). Markup für jeden Baustein: ui/web.md

  Läuft unter strenger CSP (script-src 'self' oder Nonce, style-src ohne 'unsafe-inline'):
  kein style-Attribut, kein Inline-Handler, kein eingefügtes style-Element. Werte gehen als Text ins Dokument,
  nie als HTML. Veränderliche Maße setzt das Skript über element.style.setProperty.

  C3.init(element)
  C3.icon(name)                     SVG als Text. Im HTML: <svg class="c3-icon"><use href="#i-name"/></svg>
  C3.toast(art, titel, text)        art: success, info, warning, danger
  C3.confirm({ title, text, action, cancel, danger })   ersetzt confirm(), liefert ein Promise mit true oder false
  C3.confirm({ ..., seconds: 60 })  mit ablaufender Zeit, liefert 'confirmed', 'cancelled' oder 'expired'
  C3.dialog({ title, text, body, actions, close, wide })   eigener Inhalt und beliebige Knöpfe, liefert den Wert
                                    der gewählten Aktion, null beim Schließen ohne Wahl
                                    actions: [{ label, value, kind: 'primary' | 'danger' | 'ghost', start, check }]
  C3.openDialog(id)                 auch über data-open="id"
  C3.closeDialog(id)                auch über data-close im Dialog
  C3.openMenu(menu, trigger)        Menü am Auslöser öffnen, auch über data-menu="id"
  C3.closeMenu()
  C3.progress(button)               liefert { set(prozent), done(text), fail(text), reset() }
  C3.log(element, { max })          Protokoll, liefert { add(text, art, zeit), clear(), follow() }
  C3.values(select, werte)          gewählte Werte eines c3-select als Liste lesen, mit werte setzen
  C3.sort(tabelle, spalte, richtung)   sortiert eine c3-table mit data-sortable: 'ascending', 'descending', 'none'
  C3.handoff(box, rows)             tauscht das Skeleton in box Zeile für Zeile gegen rows
  C3.enter(seite)                   Karten einer Seite nacheinander einblenden
  C3.glide(container)               Markierung neu ausrichten
  C3.quiet(an)                      sparsamer Betrieb: keine Endlosanimation, kein Lichtpunkt. Ohne Wert: Zustand.
                                    Gilt von selbst, solange das Dokument verdeckt ist
  C3.texts                          feste Texte je Sprache (de, en, el), einzeln überschreibbar
  C3.lang(code)                     Sprache wechseln. Ohne Wert: aktuelle Sprache. Voreinstellung ist <html lang>
  C3.t(schlüssel, werte)            Text in der aktuellen Sprache

  Ereignis c3-hold am Button        Halten abgeschlossen
  Ereignis c3-hold-tap              nur kurz geklickt (unter 350 ms) oder von einer Sprachausgabe ausgelöst
  Ereignis c3-open, c3-close        am Dialog (.c3-overlay)
  Ereignis change                   am c3-select nach jeder Wahl
  Ereignis c3-sort                  an der Tabelle, detail { column, direction }. preventDefault lässt die Zeilen stehen
  Ereignis c3-lang, c3-quiet        am Dokument, detail ist die Sprache oder der Zustand
*/
const C3 = (() => {
  const all = (s, r) => [...(r.matches && r.matches(s) ? [r] : []), ...r.querySelectorAll(s)];
  const once = el => !el.c3Ready && (el.c3Ready = true);
  const ms = name => parseFloat(getComputedStyle(document.documentElement).getPropertyValue(name)) || 0;
  const h = (tag, cls, ...kids) => { const el = document.createElement(tag); if (cls) el.className = cls; el.append(...kids); return el; };
  // Symbol als Element. Anders als C3.icon prüft es den Namen nicht, ein fehlendes Symbol bleibt leer.
  const svg = name => {
    const s = document.createElementNS('http://www.w3.org/2000/svg', 'svg'), u = document.createElementNS('http://www.w3.org/2000/svg', 'use');
    s.setAttribute('class', 'c3-icon'); s.setAttribute('aria-hidden', 'true'); u.setAttribute('href', '#i-' + name);
    s.append(u); return s;
  };
  let uid = 0;

  /* Texte: eine Liste je Sprache, gleiche Schlüssel wie Texts unter Windows. Fehlt ein Schlüssel, gilt Deutsch. -- */
  const TEXTS = {
    de: {
      cancel: 'Abbrechen',
      next: 'Weiter',
      close: 'Schließen',
      show: 'Anzeigen',
      hide: 'Verbergen',
      less: 'Weniger',
      more: 'Mehr',
      emptyTitle: 'Nichts gefunden',
      remaining: 'Noch {n} s',
      toEnd: 'Zum Ende',
      locked: 'Gesperrt',
      log: 'Protokoll',
      stepOpen: 'Offen',
      stepActive: 'Aktiv',
      stepDone: 'Erledigt',
      stepError: 'Fehler',
      error: 'Fehler',
      success: 'Erfolg',
      info: 'Hinweis',
      warning: 'Warnung',
      all: 'Alle',
      none: 'Keine',
      selected: '{n} von {all}',
      search: 'Suchen',
    },
    en: {
      cancel: 'Cancel',
      next: 'Continue',
      close: 'Close',
      show: 'Show',
      hide: 'Hide',
      less: 'Less',
      more: 'More',
      emptyTitle: 'Nothing found',
      remaining: '{n} s left',
      toEnd: 'Jump to end',
      locked: 'Locked',
      log: 'Log',
      stepOpen: 'Not started',
      stepActive: 'In progress',
      stepDone: 'Done',
      stepError: 'Error',
      error: 'Error',
      success: 'Success',
      info: 'Note',
      warning: 'Warning',
      all: 'All',
      none: 'None',
      selected: '{n} of {all}',
      search: 'Search',
    },
    el: {
      cancel: 'Ακύρωση',
      next: 'Συνέχεια',
      close: 'Κλείσιμο',
      show: 'Εμφάνιση',
      hide: 'Απόκρυψη',
      less: 'Λιγότερο',
      more: 'Περισσότερο',
      emptyTitle: 'Δεν βρέθηκε τίποτα',
      remaining: 'Απομένουν {n} δευτ.',
      toEnd: 'Στο τέλος',
      locked: 'Κλειδωμένο',
      log: 'Αρχείο καταγραφής',
      stepOpen: 'Εκκρεμεί',
      stepActive: 'Σε εξέλιξη',
      stepDone: 'Ολοκληρώθηκε',
      stepError: 'Σφάλμα',
      error: 'Σφάλμα',
      success: 'Επιτυχία',
      info: 'Σημείωση',
      warning: 'Προειδοποίηση',
      all: 'Όλα',
      none: 'Κανένα',
      selected: '{n} από {all}',
      search: 'Αναζήτηση',
    },
  };
  let forced = '';
  const langOf = () => { const l = (forced || document.documentElement.lang || 'de').toLowerCase().split('-')[0]; return TEXTS[l] ? l : 'en'; };   // unbekannte Sprache: Englisch, wie unter Windows
  const t = (key, values) => {
    let s = TEXTS[langOf()][key] ?? TEXTS.de[key] ?? key;
    for (const k in values || {}) s = s.replace('{' + k + '}', values[k]);
    return s;
  };
  // data-c3-text setzt den Text eines Elements, data-c3-label seine Bezeichnung für Sprachausgaben
  function translate(root = document) {
    all('[data-c3-text]', root).forEach(el => { el.textContent = t(el.dataset.c3Text); });
    all('[data-c3-label]', root).forEach(el => el.setAttribute('aria-label', t(el.dataset.c3Label)));
  }
  const relabel = () => { translate(); document.dispatchEvent(new CustomEvent('c3-lang', { detail: langOf() })); };
  function lang(code) {
    if (code !== undefined) { forced = String(code || ''); relabel(); }
    return langOf();
  }
  new MutationObserver(() => { forced = ''; relabel(); }).observe(document.documentElement, { attributes: true, attributeFilter: ['lang'] });

  /* Sparsamer Betrieb ---------------------------------------------------------- */
  let quietWanted = false, quietNow = false;
  function quietSync() {
    const on = quietWanted || document.hidden;
    if (on === quietNow) return;
    quietNow = on;
    document.documentElement.classList.toggle('c3-quiet', on);
    document.dispatchEvent(new CustomEvent('c3-quiet', { detail: on }));
  }
  function quiet(on) {
    if (on !== undefined) { quietWanted = !!on; quietSync(); }
    return quietNow;
  }
  document.addEventListener('visibilitychange', quietSync);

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
  // Legt das Menü an seinen Auslöser. Auch nach dem Filtern, weil sich die Höhe ändert.
  function place(m, t) {
    const r = t.getBoundingClientRect(), gap = 4, edge = 8, list = m.getAttribute('role') === 'listbox' || 'list' in m.dataset;
    m.style.minWidth = list ? r.width + 'px' : '';
    const w = m.offsetWidth, h = m.offsetHeight, cx = r.left + r.width / 2;
    const below = r.bottom + gap + h + edge <= innerHeight || r.top - gap - h < edge;
    const left = Math.max(edge, Math.min(list || cx < innerWidth / 2 ? r.left : r.right - w, innerWidth - w - edge));
    const top = Math.max(edge, Math.min(below ? r.bottom + gap : r.top - gap - h, innerHeight - h - edge));
    m.style.left = left + 'px'; m.style.top = top + 'px';
    m.style.transformOrigin = `${Math.max(0, Math.min(w, cx - left))}px ${below ? 0 : h}px`;
  }
  function openMenu(m, t) {
    closeMenu();
    if (!m.hasAttribute('popover')) m.setAttribute('popover', 'manual');
    if (!m.matches(':popover-open')) m.showPopover();
    place(m, t);
    void m.offsetWidth;
    m.classList.add('is-open');
    t.setAttribute('aria-expanded', 'true');
    menu = m; trigger = t;
    const first = m.querySelector('.c3-menu__search input') || m.querySelector('[aria-selected="true"]') || m.querySelector('.c3-menu__item');
    if (first) first.focus({ preventScroll: true });
  }
  const toggleMenu = (m, t) => menu === m && trigger === t ? closeMenu() : openMenu(m, t);
  document.addEventListener('pointerdown', e => { if (menu && !menu.contains(e.target) && !trigger.contains(e.target)) closeMenu(); });
  document.addEventListener('scroll', e => { if (menu && !menu.contains(e.target)) closeMenu(); }, { passive: true, capture: true });
  addEventListener('resize', () => closeMenu());
  document.addEventListener('keydown', e => {
    if (!menu) return;
    const items = [...menu.querySelectorAll('.c3-menu__item:not([hidden])')], i = items.indexOf(document.activeElement);
    // Im Suchfeld gehören Pos1 und Ende dem Text, nur die Pfeile führen in die Liste
    const go = (document.activeElement.matches('input') ? { ArrowDown: 0, ArrowUp: -1 } : { ArrowDown: i + 1, ArrowUp: i - 1, Home: 0, End: -1 })[e.key];
    if (go !== undefined && items.length) { e.preventDefault(); items.at(go % items.length).focus(); }
    if (e.key === 'Escape') { e.stopPropagation(); closeMenu(true); }
    if (e.key === 'Tab') closeMenu(true);
  }, true);

  /* Dialoge ------------------------------------------------------------------- */
  const dialogs = [];
  const node = d => { const el = typeof d === 'string' ? document.getElementById(d) : d; if (!el) throw new Error(`Dialog nicht gefunden: ${d}`); return el; };
  const fields = ov => [...ov.querySelectorAll('input:not([type="checkbox"]):not([type="radio"]), textarea')].filter(f => !f.closest('.c3-menu'));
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
      const first = fields(ov).find(f => !f.disabled && f.offsetParent) || ov.c3Safe || ov.querySelector('.c3-dialog__footer [data-close]') || ov.querySelector('button');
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
    const f = [...ov.querySelectorAll('button, input, select, textarea, a[href], [tabindex="0"]')].filter(x => !x.disabled && x.tabIndex >= 0 && x.offsetParent);
    const to = e.shiftKey && document.activeElement === f[0] ? f.at(-1) : !e.shiftKey && document.activeElement === f.at(-1) ? f[0] : null;
    if (to) { e.preventDefault(); to.focus(); }
  });

  // Baut einen Dialog aus Elementen, ohne HTML-Text. done bekommt den Wert der Aktion, null ohne Wahl oder EXPIRED.
  const EXPIRED = {};
  function build({ title, text = '', body = null, actions, close = false, wide = false, narrow = false, alert = false, seconds = 0 }, done) {
    const id = 'c3-dialog-' + (++uid);
    const heading = h('h2', 'c3-heading', title), head = h('div', 'c3-dialog__header', heading);
    const content = h('div', 'c3-dialog__body'), foot = h('div', 'c3-dialog__footer');
    const form = h('form', '', head, content, foot);
    const box = h('div', 'c3-dialog' + (wide ? ' c3-dialog--wide' : narrow ? ' c3-dialog--narrow' : ''), form), ov = h('div', 'c3-overlay', box);
    heading.id = id + '-title'; form.noValidate = true;
    box.setAttribute('role', alert ? 'alertdialog' : 'dialog'); box.setAttribute('aria-modal', 'true'); box.setAttribute('aria-labelledby', heading.id);
    ov.setAttribute('aria-hidden', 'true');
    if (close) {
      const x = h('button', 'c3-btn c3-btn--ghost c3-btn--icon c3-btn--sm', svg('close'));
      x.type = 'button'; x.dataset.close = ''; x.dataset.c3Label = 'close';
      head.append(x);
    }
    const described = [];
    if (text) { const p = h('p', 'c3-dialog__text', text); p.id = id + '-text'; content.append(p); described.push(p.id); }
    if (body) content.append(body);

    let result = null, busy = false, timer = 0;
    const choose = async a => {
      if (busy) return;
      if (a.check) {
        // check darf prüfen und speichern. false hält den Dialog offen.
        busy = true;
        try { if (await a.check(content) === false) return; } finally { busy = false; }
      }
      result = a.value === undefined ? a.label : a.value;
      closeDialog(ov);
    };
    // Enter in einem Feld löst die Hauptaktion aus
    const main = actions.find(a => a.kind === 'primary' || a.kind === 'danger');
    actions.forEach(a => {
      const b = h('button', 'c3-btn' + (a.kind ? ' c3-btn--' + a.kind : '') + (a.start ? ' c3-dialog__start' : ''), a.label || '');
      b.type = a === main ? 'submit' : 'button';
      if (a.key) b.dataset.c3Text = a.key;
      if (a !== main) b.addEventListener('click', () => choose(a));
      foot.append(b);
    });
    // Den Fokus bekommt die sichere Aktion: die neutrale, sonst die erste, die nicht die Hauptaktion ist
    ov.c3Safe = foot.children[actions.findIndex(a => a !== main && !a.kind)] || foot.children[actions.findIndex(a => a !== main)];
    form.addEventListener('submit', e => { e.preventDefault(); if (main) choose(main); });

    if (seconds > 0) {
      const label = h('div', 'c3-countdown__text'), bar = h('div', 'c3-countdown__bar');
      const count = h('div', 'c3-countdown', label, h('div', 'c3-countdown__track', bar));
      label.id = id + '-time'; label.setAttribute('role', 'timer');
      content.append(count); described.push(label.id);
      // Gemessen wird an der Uhr, nicht an der Zahl der Takte: Ein gedrosselter Tab läuft nicht nach.
      const end = Date.now() + seconds * 1000;
      let shown = -1;
      const tick = () => {
        const left = Math.max(0, end - Date.now()), n = Math.ceil(left / 1000);
        const changed = n !== shown;
        if (changed) { shown = n; label.textContent = t('remaining', { n }); }
        // Sparsam: der Balken rückt einmal je Sekunde statt bei jedem Takt
        if (changed || !quietNow) bar.style.setProperty('--left', (left / (seconds * 1000)).toFixed(4));
        if (left <= 0 && dialogs.includes(ov)) { result = EXPIRED; closeDialog(ov); }
      };
      ov.addEventListener('c3-open', () => { tick(); timer = setInterval(tick, ms('--c3-motion-duration-slow') || 250); });
      const seen = () => { shown = -1; if (dialogs.includes(ov)) tick(); };
      document.addEventListener('visibilitychange', seen); document.addEventListener('c3-lang', seen);
      ov.addEventListener('c3-close', () => { clearInterval(timer); document.removeEventListener('visibilitychange', seen); document.removeEventListener('c3-lang', seen); });
    }
    if (described.length) box.setAttribute('aria-describedby', described.join(' '));
    ov.addEventListener('c3-close', () => { setTimeout(() => ov.remove(), ms('--c3-motion-duration-slow')); done(result); });
    document.body.append(ov);
    translate(ov); init(ov);
    openDialog(ov);
    return ov;
  }
  function confirm({ title, text = '', action, cancel, danger = false, seconds = 0 }) {
    return new Promise(done => build({
      title, text, seconds, narrow: true, alert: true,
      actions: [
        cancel ? { label: cancel, value: false } : { key: 'cancel', value: false },
        action ? { label: action, value: true, kind: danger ? 'danger' : 'primary' } : { key: 'next', value: true, kind: danger ? 'danger' : 'primary' },
      ],
    }, r => done(seconds > 0 ? (r === EXPIRED ? 'expired' : r ? 'confirmed' : 'cancelled') : r === true)));
  }
  function dialog({ title, text, body, actions, close = true, wide = false }) {
    if (!actions || !actions.length) throw new Error('C3.dialog braucht mindestens eine Aktion in actions.');
    return new Promise(done => build({ title, text, body, actions, close, wide }, done));
  }

  /* Toasts -------------------------------------------------------------------- */
  const TONES = { success: 'ok', info: 'info', warning: 'warn', danger: 'error' };
  function toast(tone, title, text) {
    if (!TONES[tone]) throw new Error(`Unbekannte Art: ${tone}. Möglich: ${Object.keys(TONES).join(', ')}`);
    let box = document.querySelector('.c3-toasts');
    if (!box) { box = h('div', 'c3-toasts'); box.setAttribute('aria-live', 'polite'); document.body.append(box); }
    const shut = h('button', 'c3-btn c3-btn--ghost c3-btn--icon c3-btn--sm', svg('close'));
    const el = h('div', 'c3-toast c3-toast--' + tone, svg(TONES[tone]),
      h('div', 'c3-toast__body', h('div', 'c3-toast__title', title ?? ''), h('div', 'c3-toast__text', text ?? '')), shut);
    el.setAttribute('role', tone === 'danger' ? 'alert' : 'status');
    shut.type = 'button'; shut.dataset.c3Label = 'close'; translate(shut);
    let timer = 0;
    el.c3Brief = tone !== 'danger';   // Fehler bleiben bis zum Schließen
    el.c3Remove = () => { clearTimeout(timer); el.classList.add('is-leaving'); el.addEventListener('animationend', () => el.remove(), { once: true }); setTimeout(() => el.remove(), 400); };
    const start = () => { if (el.c3Brief) timer = setTimeout(el.c3Remove, 5000); };
    // Unter dem Mauszeiger läuft die Zeit nicht ab
    el.addEventListener('pointerenter', () => clearTimeout(timer)); el.addEventListener('pointerleave', start);
    shut.addEventListener('click', el.c3Remove);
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
      btn.c3Idle = [...label.childNodes].map(n => n.cloneNode(true));
      btn.c3MinWidth = btn.style.minWidth;
      btn.classList.add('is-preparing', 'c3-btn--progress');
      void btn.offsetWidth;
      btn.classList.remove('is-preparing');
    }
    const swap = (state, ...kids) => {
      const changed = btn.dataset.state !== state;
      btn.dataset.state = state;
      label.replaceChildren(...kids);
      if (changed) { label.classList.remove('is-swapped'); void label.offsetWidth; label.classList.add('is-swapped'); }
    };
    const api = {
      set(v) {
        v = Math.max(0, Math.min(100, v));
        if (btn.dataset.state !== 'running') btn.style.minWidth = btn.offsetWidth + 'px'; // Breite bleibt stehen
        btn.setAttribute('aria-busy', 'true');
        btn.style.setProperty('--progress', v);
        swap('running', Math.round(v) + ' %');
      },
      done(s) { btn.removeAttribute('aria-busy'); swap('done', svg('check'), h('span', '', s)); },
      fail(s) { btn.removeAttribute('aria-busy'); swap('error', h('span', '', s)); },
      reset() { btn.removeAttribute('aria-busy'); btn.style.removeProperty('--progress'); btn.style.minWidth = btn.c3MinWidth; swap('idle', ...btn.c3Idle.map(n => n.cloneNode(true))); },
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

  /* Scrollender Bereich ------------------------------------------------------- */
  function scroller(el) {
    const own = el.hasAttribute('tabindex');
    const update = () => {
      const rest = el.scrollHeight - el.clientHeight - el.scrollTop;
      el.classList.toggle('is-more-up', el.scrollTop > 1);
      el.classList.toggle('is-more-down', rest > 1);
      // Per Tastatur erreichbar, aber nur solange es etwas zu scrollen gibt
      if (!own) el.scrollHeight - el.clientHeight > 1 ? el.setAttribute('tabindex', '0') : document.activeElement !== el && el.removeAttribute('tabindex');
    };
    if (!el.hasAttribute('role') && (el.hasAttribute('aria-label') || el.hasAttribute('aria-labelledby'))) el.setAttribute('role', 'region');
    el.addEventListener('scroll', update, { passive: true });
    new ResizeObserver(update).observe(el);
    new MutationObserver(update).observe(el, { childList: true, subtree: true, characterData: true });
    update();
  }

  /* Protokoll ----------------------------------------------------------------- */
  const two = n => String(n).padStart(2, '0');
  const clock = d => `${two(d.getHours())}:${two(d.getMinutes())}:${two(d.getSeconds())}`;
  function log(el, { max = 500 } = {}) {
    if (el.c3Log) return el.c3Log;
    const list = h('div', 'c3-log__list c3-scroll', ...el.querySelectorAll('.c3-log__row'));
    list.setAttribute('role', 'log'); list.setAttribute('tabindex', '0');
    ['aria-label', 'aria-labelledby'].forEach(a => { if (el.hasAttribute(a)) { list.setAttribute(a, el.getAttribute(a)); el.removeAttribute(a); } });
    if (!list.hasAttribute('aria-label') && !list.hasAttribute('aria-labelledby')) { list.dataset.c3Label = 'log'; translate(list); }
    const jump = h('button', 'c3-btn c3-btn--sm c3-log__jump', svg('chevron'), h('span'));
    jump.type = 'button'; jump.hidden = true; jump.lastChild.dataset.c3Text = 'toEnd';
    el.replaceChildren(list, jump);
    translate(jump); scroller(list);
    let follow = true, queued = false;
    const end = () => { queued = false; if (follow) list.scrollTop = list.scrollHeight; };
    // Ein Sprung pro Bild, egal wie viele Zeilen kommen. Verdeckt wird nichts gezeichnet, also auch nicht gesprungen.
    const queue = () => { if (!queued && follow && !document.hidden) { queued = true; requestAnimationFrame(end); } };
    // Nur wer selbst scrollt, hält das Protokoll an. Neue und gekürzte Zeilen verschieben es auch, das zählt nicht.
    let touched = 0, held = false;
    ['wheel', 'touchmove', 'keydown'].forEach(n => list.addEventListener(n, () => { touched = performance.now(); }, { passive: true }));
    list.addEventListener('pointerdown', () => { held = true; });
    document.addEventListener('pointerup', () => { if (held) { held = false; touched = performance.now(); } });
    list.addEventListener('scroll', () => {
      if (list.scrollHeight - list.clientHeight - list.scrollTop < 8) follow = true;
      else if (held || performance.now() - touched < 800) follow = false;
      jump.hidden = follow;
    }, { passive: true });
    document.addEventListener('visibilitychange', queue);
    const api = {
      add(text, tone = '', time = new Date()) {
        if (tone && !TONES[tone]) throw new Error(`Unbekannte Art: ${tone}. Möglich: ${Object.keys(TONES).join(', ')}`);
        const mark = h('span', 'c3-log__tone');
        if (tone) { const sr = h('span', 'c3-sr'); sr.dataset.c3Text = tone === 'danger' ? 'error' : tone; sr.textContent = t(sr.dataset.c3Text); mark.append(svg(TONES[tone]), sr); }
        const stamp = h('time', 'c3-log__time', time instanceof Date ? clock(time) : time ?? '');
        list.append(h('div', 'c3-log__row' + (tone ? ' c3-log__row--' + tone : ''), stamp, mark, h('span', 'c3-log__text', String(text))));
        while (list.children.length > max) list.firstElementChild.remove();
        queue();
      },
      clear() { list.replaceChildren(); follow = true; jump.hidden = true; },
      follow() { follow = true; jump.hidden = true; list.scrollTop = list.scrollHeight; },
    };
    jump.addEventListener('click', () => { api.follow(); list.focus(); });
    end();
    return el.c3Log = api;
  }

  /* Zahlenfeld: rechnet in ganzen Schritten ab dem Minimum, damit 0,1 + 0,2 nicht 0,30000000000000004 wird ---- */
  const places = v => { const s = String(v), e = s.split('e-'); return e[1] ? +e[1] + places(e[0]) : (s.split('.')[1] || '').length; };
  function numberField(box) {
    const input = box.querySelector('input'), btns = [...box.querySelectorAll('.c3-number__btn')];
    const attr = a => { const v = input.getAttribute(a); return v === null || v === '' || isNaN(+v) ? null : +v; };
    const spec = () => {
      const any = input.getAttribute('step') === 'any', step = attr('step') > 0 ? attr('step') : 1, min = attr('min'), max = attr('max');
      return { any, step, min, max, digits: Math.max(places(step), min === null ? 0 : places(min)) };
    };
    const read = () => { const v = parseFloat(String(input.value).replace(',', '.')); return isNaN(v) ? null : v; };
    const write = (v, s) => {
      if (s.min !== null && v < s.min) v = s.min;
      if (s.max !== null && v > s.max) v = s.max;
      const text = s.any ? String(v) : v.toFixed(s.digits);
      if (input.value !== text) input.value = text;
    };
    const sync = () => {
      const s = spec(), v = read();
      btns.forEach(b => { b.disabled = input.disabled || input.readOnly || v !== null && (+b.dataset.step < 0 ? s.min !== null && v <= s.min : s.max !== null && v >= s.max); });
    };
    const step = dir => {
      if (input.disabled || input.readOnly) return;
      const s = spec(), base = s.min ?? 0, v = read() ?? base;
      // Liegt der Wert zwischen zwei Schritten, geht es zum nächsten Schritt in der Richtung
      const k = (v - base) / s.step, n = dir > 0 ? Math.floor(k + 1e-9) + 1 : Math.ceil(k - 1e-9) - 1;
      write(base + n * s.step, s);
      input.dispatchEvent(new Event('input', { bubbles: true })); input.dispatchEvent(new Event('change', { bubbles: true }));
    };
    btns.forEach(b => {
      if (!b.hasAttribute('aria-label')) { b.dataset.c3Label = +b.dataset.step < 0 ? 'less' : 'more'; translate(b); }
      let timer = 0;
      const halt = () => { clearTimeout(timer); clearInterval(timer); timer = 0; };
      // Gehalten läuft der Wert weiter
      b.addEventListener('pointerdown', e => { if (e.button !== 0) return; step(+b.dataset.step); timer = setTimeout(() => { timer = setInterval(() => b.disabled ? halt() : step(+b.dataset.step), 50); }, 400); });
      ['pointerup', 'pointerleave', 'pointercancel', 'blur'].forEach(n => b.addEventListener(n, halt));
      b.addEventListener('click', e => { if (e.detail === 0) step(+b.dataset.step); });   // Tastatur
    });
    input.addEventListener('keydown', e => {
      const dir = { ArrowUp: 1, ArrowDown: -1 }[e.key];
      if (dir && !e.altKey && !e.ctrlKey && !e.metaKey) { e.preventDefault(); step(dir); }
    });
    input.addEventListener('input', sync);
    // Eigene Eingaben beim Verlassen auf den erlaubten Bereich und die Stellen der Schrittweite bringen
    input.addEventListener('change', () => { const s = spec(); write(read() ?? s.min ?? 0, s); sync(); });
    sync();
  }

  /* Auswahlfeld: eine Wahl oder mehrere (c3-select--multi), ab zehn Einträgen oder mit data-search mit Suche -- */
  const chosen = o => o.getAttribute('aria-selected') === 'true';
  const valueOf = o => o.dataset.value ?? o.textContent.trim();
  function select(sel) {
    const btn = sel.querySelector('.c3-select__button'), m = sel.querySelector('.c3-menu'), label = btn.querySelector('span');
    const multi = sel.classList.contains('c3-select--multi');
    const options = () => [...m.querySelectorAll('[role="option"]')];
    m.setAttribute('popover', 'manual');
    if (multi) {
      m.setAttribute('aria-multiselectable', 'true');
      options().forEach(o => { if (!o.hasAttribute('aria-selected')) o.setAttribute('aria-selected', 'false'); if (!o.querySelector('.c3-menu__check')) o.prepend(h('span', 'c3-menu__check', svg('check'))); });
    }
    // Der Knopf fasst zusammen: nichts, alles, bis zu zwei Namen, sonst die Anzahl
    const summary = sel.c3Summary = () => {
      const all = options(), on = all.filter(chosen);
      if (!multi) { if (on[0]) label.textContent = on[0].textContent.trim(); return; }
      label.textContent = !on.length ? sel.dataset.none || t('none') : on.length === all.length && all.length > 1 ? sel.dataset.all || t('all')
        : on.length <= 2 ? on.map(o => o.textContent.trim()).join(', ') : (sel.dataset.count || t('selected')).replace('{n}', on.length).replace('{all}', all.length);
    };
    const changed = () => { summary(); sel.dispatchEvent(new Event('change', { bubbles: true })); };
    let search = null;
    if (sel.hasAttribute('data-search') || options().length >= 10) {
      // Suchfeld und Knöpfe sind keine Einträge: Die Liste bekommt deshalb ein eigenes Element mit der Rolle
      const list = h('div', 'c3-menu__list', ...m.childNodes), empty = h('div', 'c3-menu__empty');
      list.setAttribute('role', 'listbox'); m.removeAttribute('role'); m.dataset.list = '';
      if (multi) { list.setAttribute('aria-multiselectable', 'true'); m.removeAttribute('aria-multiselectable'); }
      ['aria-label', 'aria-labelledby'].forEach(a => { if (btn.hasAttribute(a)) list.setAttribute(a, btn.getAttribute(a)); });
      search = h('input', 'c3-input'); search.type = 'search'; search.autocomplete = 'off'; search.spellcheck = false;
      const head = h('div', 'c3-menu__search', h('label', 'c3-input-group', svg('search'), search));
      const name = () => { const s = sel.dataset.search || t('search'); search.placeholder = s; search.setAttribute('aria-label', s); };
      name(); document.addEventListener('c3-lang', name);
      empty.dataset.c3Text = 'emptyTitle'; empty.hidden = true; empty.setAttribute('role', 'status');
      const filter = () => {
        const q = search.value.trim().toLowerCase();
        let n = 0;
        options().forEach(o => { o.hidden = !o.textContent.toLowerCase().includes(q); if (!o.hidden) n++; });
        // Eine Gruppe ohne sichtbaren Eintrag verschwindet mit ihrer Überschrift
        list.querySelectorAll('.c3-menu__group').forEach(g => {
          let x = g.nextElementSibling, any = false;
          for (; x && !x.matches('.c3-menu__group'); x = x.nextElementSibling) if (x.matches('[role="option"]') && !x.hidden) any = true;
          g.hidden = !any;
        });
        empty.hidden = n > 0;
        if (menu === m) place(m, btn);
      };
      if (multi) {
        // Alle und Keine wirken auf das, was die Suche gerade zeigt
        const tools = h('div', 'c3-menu__tools');
        [['all', 'true'], ['none', 'false']].forEach(([key, on]) => {
          const b = h('button', 'c3-btn c3-btn--ghost c3-btn--sm'); b.type = 'button'; b.dataset.c3Text = key;
          b.addEventListener('click', () => { options().filter(o => !o.hidden).forEach(o => o.setAttribute('aria-selected', on)); changed(); });
          tools.append(b);
        });
        head.append(tools);
      }
      m.append(head, list, empty); translate(m);
      search.addEventListener('input', filter);
      search.addEventListener('keydown', e => { if (e.key === 'Enter') e.preventDefault(); });
      // Escape leert ein Suchfeld von selbst und meldet das nicht immer, deshalb wird beim Öffnen stets neu gefiltert
      sel.c3Reset = () => { search.value = ''; filter(); };
    }
    btn.addEventListener('click', () => { if (menu !== m && sel.c3Reset) sel.c3Reset(); toggleMenu(m, btn); });
    m.addEventListener('click', e => {
      const item = e.target.closest('[role="option"]');
      if (!item) return;
      if (multi) item.setAttribute('aria-selected', String(!chosen(item)));
      else { options().forEach(x => x.setAttribute('aria-selected', String(x === item))); closeMenu(true); }
      changed();
    });
    if (multi) { summary(); document.addEventListener('c3-lang', summary); }
  }
  function values(sel, list) {
    const opts = [...sel.querySelectorAll('[role="option"]')];
    if (list !== undefined) {
      const want = [].concat(list).map(String);
      opts.forEach(o => o.setAttribute('aria-selected', String(want.includes(valueOf(o)))));
      if (sel.c3Summary) sel.c3Summary();
    }
    return opts.filter(chosen).map(valueOf);
  }

  /* Sortierbare Tabelle: aria-sort am Spaltenkopf ist der Zustand. Zahlen nach Wert, Daten nach Zeit, sonst nach
     Alphabet, bei Gleichstand bleibt die Reihenfolge. Dasselbe Verhalten wie C3Table unter Windows. ------------- */
  const numberOf = s => /^[-+]?\d+([.,]\d+)?$/.test(s) ? +s.replace(',', '.') : NaN;   // ohne Tausenderpunkte, sonst gälte 12.11.2026 als Zahl
  const timeOf = s => {
    const d = s.match(/^(\d{1,2})\.(\d{1,2})\.(\d{4})(?:,?\s+(\d{1,2}):(\d{2}))?$/);
    if (d) return new Date(+d[3], d[2] - 1, +d[1], +(d[4] || 0), +(d[5] || 0)).getTime();
    return /^\d{4}-\d{2}-\d{2}/.test(s) ? Date.parse(s) : NaN;
  };
  // Was sortiert wird: data-sort an der Zelle, sonst datetime eines time-Elements, sonst der sichtbare Text
  const sortKey = td => { if (!td) return ''; const tm = td.querySelector('time[datetime]'); return td.dataset.sort ?? (tm ? tm.getAttribute('datetime') : td.textContent.trim()); };
  function sort(table, column, direction = 'ascending') {
    const heads = [...table.tHead.rows[0].cells], body = table.tBodies[0];
    if (direction === 'none') column = -1;
    heads.forEach((th, i) => { if (th.hasAttribute('aria-sort')) th.setAttribute('aria-sort', i === column ? direction : 'none'); });
    // Die Seite darf selbst sortieren, etwa auf dem Server: data-sortable="manual" oder preventDefault
    const go = table.dispatchEvent(new CustomEvent('c3-sort', { bubbles: true, cancelable: true, detail: { column, direction } }));
    if (!go || table.dataset.sortable === 'manual') return;
    const rows = [...body.rows];
    // Die ursprüngliche Reihenfolge merken. Zeilen, die später dazukamen, stehen danach oben.
    rows.forEach((r, i) => { if (!table.c3Sorted) r.c3Order = i; else if (r.c3Order === undefined) r.c3Order = -1; r.classList.remove('is-new'); });
    table.c3Sorted = column >= 0;
    const text = new Intl.Collator(langOf(), { sensitivity: 'base' });
    const keys = new Map(rows.map(r => [r, sortKey(r.cells[column])]));
    const compare = (x, y) => {
      let a = numberOf(x), b = numberOf(y);
      if (!isNaN(a) && !isNaN(b)) return a - b;
      a = timeOf(x); b = timeOf(y);
      return !isNaN(a) && !isNaN(b) ? a - b : text.compare(x, y);
    };
    rows.sort((p, q) => column < 0 ? p.c3Order - q.c3Order : (direction === 'descending' ? -1 : 1) * compare(keys.get(p), keys.get(q)) || p.c3Order - q.c3Order);
    body.append(...rows);
  }
  function sortable(table) {
    [...table.tHead.rows[0].cells].forEach((th, i) => {
      if (th.dataset.sort === 'off' || !th.textContent.trim() || th.querySelector('.c3-sr')) return;
      const b = h('button', 'c3-table__sort', ...th.childNodes, svg('chevron'));
      b.type = 'button';
      th.append(b);
      if (!th.hasAttribute('aria-sort')) th.setAttribute('aria-sort', 'none');
      // Aufsteigend, absteigend, dann wieder die ursprüngliche Reihenfolge
      b.addEventListener('click', () => sort(table, i, { none: 'ascending', ascending: 'descending', descending: 'none' }[th.getAttribute('aria-sort')] || 'ascending'));
    });
  }

  /* Verdecktes Feld ----------------------------------------------------------- */
  function secret(box) {
    const input = box.querySelector('input');
    let btn = box.querySelector('.c3-secret__btn');
    if (!btn) { btn = h('button', 'c3-secret__btn'); btn.type = 'button'; box.append(btn); }
    input.spellcheck = false; input.setAttribute('autocapitalize', 'off');
    if (!input.hasAttribute('autocomplete')) input.setAttribute('autocomplete', 'off');
    const set = shown => {
      input.type = shown ? 'text' : 'password';
      btn.replaceChildren(svg(shown ? 'eye-off' : 'eye'));
      btn.dataset.c3Label = shown ? 'hide' : 'show'; translate(btn);
    };
    btn.addEventListener('click', () => set(input.type === 'password'));
    set(input.type === 'text');
  }

  /* Auswahlkarte: Der Grund einer Sperre gehört zur Beschreibung, solange sie gilt -- */
  function choice(card) {
    const input = card.querySelector(':scope > input'), reason = card.querySelector('.c3-choice__reason'), target = input || card;
    if (!reason) return;
    if (!reason.id) reason.id = 'c3-reason-' + (++uid);
    if (!reason.querySelector('svg')) reason.prepend(svg('lock'));
    const sync = () => {
      const locked = input ? input.disabled : card.getAttribute('aria-disabled') === 'true';
      if (locked) target.setAttribute('aria-describedby', reason.id);
      else if (target.getAttribute('aria-describedby') === reason.id) target.removeAttribute('aria-describedby');
    };
    new MutationObserver(sync).observe(target, { attributes: true, attributeFilter: ['disabled', 'aria-disabled'] });
    sync();
  }
  // Gesperrte Links und Knöpfe bleiben erreichbar, damit der Grund vorgelesen wird, lösen aber nichts aus
  document.addEventListener('click', e => {
    if (e.target.closest && e.target.closest('.c3-choice[aria-disabled="true"]')) { e.preventDefault(); e.stopPropagation(); }
  }, true);

  /* Schritte: data-state ist die einzige Wahrheit, Nummer und Symbol folgen ihm -- */
  const STEPS = { open: '', active: '', done: 'check', error: 'close' };
  function steps(list) {
    const draw = () => [...list.children].forEach((li, i) => {
      const state = li.dataset.state in STEPS ? li.dataset.state : 'open', key = state + i;
      if (li.c3Step === key) return;
      li.c3Step = key;
      let mark = li.querySelector('.c3-step__mark'), sr = li.querySelector('.c3-step__state');
      if (!mark) { mark = h('span', 'c3-step__mark'); mark.setAttribute('aria-hidden', 'true'); li.prepend(mark); }
      if (!sr) { sr = h('span', 'c3-sr c3-step__state'); li.append(sr); }
      mark.replaceChildren(STEPS[state] ? svg(STEPS[state]) : String(i + 1));
      sr.dataset.c3Text = 'step' + state[0].toUpperCase() + state.slice(1); sr.textContent = t(sr.dataset.c3Text);
      state === 'active' ? li.setAttribute('aria-current', 'step') : li.removeAttribute('aria-current');
    });
    new MutationObserver(draw).observe(list, { childList: true, subtree: true, attributes: true, attributeFilter: ['data-state'] });
    draw();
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
    translate(root);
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
    all('.c3-number', root).filter(once).forEach(numberField);
    all('.c3-secret', root).filter(once).forEach(secret);
    all('.c3-choice', root).filter(once).forEach(choice);
    all('.c3-steps', root).filter(once).forEach(steps);
    all('.c3-scroll', root).filter(once).forEach(scroller);
    all('.c3-range', root).filter(once).forEach(range => {
      const fill = () => {
        const min = +range.min || 0, max = range.max === '' ? 100 : +range.max;
        range.style.setProperty('--fill', (max > min ? (range.value - min) / (max - min) * 100 : 0) + '%');
      };
      range.addEventListener('input', fill); fill();
    });
    // Fortschritt: aria-valuenow ist der Wert, die Breite des Balkens folgt ihm
    all('.c3-progress[role="progressbar"]', root).filter(once).forEach(p => {
      const bar = p.querySelector('.c3-progress__bar');
      const set = () => {
        if (!p.hasAttribute('aria-valuenow')) { bar.style.removeProperty('width'); return; }
        const min = +(p.getAttribute('aria-valuemin') || 0), max = +(p.getAttribute('aria-valuemax') || 100);
        bar.style.width = Math.max(0, Math.min(100, max > min ? (p.getAttribute('aria-valuenow') - min) / (max - min) * 100 : 0)) + '%';
      };
      new MutationObserver(set).observe(p, { attributes: true, attributeFilter: ['aria-valuenow', 'aria-valuemin', 'aria-valuemax'] });
      set();
    });
    all('.c3-select', root).filter(once).forEach(select);
    all('table.c3-table[data-sortable]', root).filter(once).forEach(sortable);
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
    const card = !quietNow && e.pointerType === 'mouse' && e.target.closest && e.target.closest('.c3-card');
    if (!card) return;
    const r = card.getBoundingClientRect();
    card.style.setProperty('--light-x', e.clientX - r.left + 'px'); card.style.setProperty('--light-y', e.clientY - r.top + 'px');
  }, { passive: true });

  quietSync();
  init();
  return { init, icon, toast, confirm, dialog, openDialog, closeDialog, openMenu, closeMenu, progress, log, values, sort, handoff, enter, glide, quiet, lang, t, texts: TEXTS };
})();
