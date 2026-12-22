/*
  C3yPTaX UI: Verhalten zu c3-ui.css. Keine Abhängigkeiten.
  Als normales Skript am Ende von body laden. Was im HTML steht, wird sofort verdrahtet,
  später eingefügte Elemente mit C3.init(element).

  C3.openMenu(menu, trigger)        Menü am Auslöser öffnen
  C3.closeMenu()
  C3.progress(button)               liefert { set(prozent), done(text), fail(text), reset() }
  C3.handoff(box, rows)             tauscht das Skeleton in box Zeile für Zeile gegen rows
  C3.glide(container)               Markierung neu ausrichten

  Ereignis c3-hold am Button        Halten abgeschlossen
  Ereignis c3-hold-tap              nur kurz geklickt (unter 350 ms) oder von einer Sprachausgabe ausgelöst
*/
const C3 = (() => {
  const all = (s, r) => [...(r.matches && r.matches(s) ? [r] : []), ...r.querySelectorAll(s)];
  const once = el => !el.c3Ready && (el.c3Ready = true);
  const ms = name => parseFloat(getComputedStyle(document.documentElement).getPropertyValue(name)) || 0;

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

  /* Verdrahten ---------------------------------------------------------------- */
  function init(root = document) {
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
  return { init, glide, openMenu, closeMenu, progress, handoff };
})();
