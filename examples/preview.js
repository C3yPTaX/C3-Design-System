(() => {
  const $ = (s, r = document) => r.querySelector(s);
  const $$ = (s, r = document) => [...r.querySelectorAll(s)];

  /* Seiten */
  const nav = $('#nav');
  $$('.c3-nav__item', nav).forEach(btn => btn.addEventListener('click', () => {
    $$('.c3-nav__item', nav).forEach(b => b === btn ? b.setAttribute('aria-current', 'page') : b.removeAttribute('aria-current'));
    $$('[data-page-panel]').forEach(p => { p.hidden = p.dataset.pagePanel !== btn.dataset.page; });
    C3.enter($(`[data-page-panel="${btn.dataset.page}"]`));
    scrollTo(0, 0);
  }));

  /* Neues Profil beginnt immer leer */
  $('#dlgNew').addEventListener('c3-open', () => { $('#newName').value = ''; $('#newName').removeAttribute('aria-invalid'); $('#newNameError').hidden = true; });
  document.addEventListener('click', e => {
    const t = e.target.closest('[data-toast]');
    if (t) C3.toast(t.dataset.toast, t.dataset.title, t.dataset.text);
  });

  /* Tabelle: Auswahl, Filter, Status */
  const tbody = $('#profiles tbody');
  tbody.addEventListener('click', e => {
    if (e.target.closest('button')) return;
    const tr = e.target.closest('tr'); if (!tr) return;
    $$('tr', tbody).forEach(r => r.removeAttribute('aria-selected'));
    tr.setAttribute('aria-selected', 'true');
  });
  function filterTable() {
    const q = $('#search').value.trim().toLowerCase();
    const st = $('.c3-toolbar [aria-selected="true"]').textContent;
    let n = 0;
    $$('tr', tbody).forEach(r => {
      const badge = $('.c3-badge', r).textContent;
      const ok = r.textContent.toLowerCase().includes(q) && (st === 'Alle Status' || badge === st);
      r.hidden = !ok; if (ok) n++;
    });
    $('#tableCount').textContent = n === 1 ? '1 Profil' : `${n} Profile`;
  }
  $('#search').addEventListener('input', filterTable);
  $('.c3-toolbar .c3-select').addEventListener('change', filterTable);

  function setBadge(b, cls, text) {
    b.className = 'c3-badge ' + cls; b.textContent = text;
    void b.offsetWidth; b.classList.add('is-changed');
  }
  $$('[data-check]').forEach(btn => btn.addEventListener('click', () => {
    const b = $('[data-status]', btn.closest('tr'));
    if (btn.getAttribute('aria-busy')) return;
    btn.setAttribute('aria-busy', 'true');   // gesperrt, die Farbe bleibt
    btn.innerHTML = '<span class="c3-spinner"></span>Wird verbunden';
    setBadge(b, 'c3-badge--info', 'Wird verbunden');
    setTimeout(() => {
      setBadge(b, 'c3-badge--success', 'Verbunden');
      btn.remove();
      $('#statDevices').textContent = '2';
      C3.closeMenu();
      C3.toast('success', 'Controller B verbunden', 'Das Profil Präzision ist einsatzbereit.');
    }, 1400);
  }));

  /* Neues Profil */
  $('#formNew').addEventListener('submit', e => {
    e.preventDefault();
    const inp = $('#newName'), err = $('#newNameError'), name = inp.value.trim();
    if (!name) { inp.setAttribute('aria-invalid', 'true'); err.hidden = false; inp.focus(); return; }
    inp.removeAttribute('aria-invalid'); err.hidden = true;
    const dev = $('#newDevice [aria-selected="true"]').textContent;
    const tr = document.createElement('tr');
    tr.className = 'is-new';
    tr.innerHTML = `<td class="is-primary"></td><td></td><td><span class="c3-badge c3-badge--info">Neu</span></td><td>Gerade eben</td><td><div class="c3-cell-actions"><button class="c3-btn c3-btn--ghost c3-btn--icon c3-btn--sm" data-menu="ctxMenu" aria-label="Weitere Aktionen">${C3.icon('more')}</button></div></td>`;
    $('td', tr).textContent = name; tr.cells[1].textContent = dev;
    tbody.prepend(tr); C3.init(tr);
    const count = tbody.rows.length;
    $('#statProfiles').textContent = count; $('#navCount').textContent = count; filterTable();
    C3.closeDialog('dlgNew');
    C3.toast('success', 'Profil angelegt', `${name} wurde hinzugefügt.`);
  });
  $('#newName').addEventListener('input', e => { if (e.target.value.trim()) { e.target.removeAttribute('aria-invalid'); $('#newNameError').hidden = true; } });

  /* Aktivität mit Ladezustand */
  const activity = [
    ['activity__icon--ok', 'ok', '<strong>Synchronisierung</strong> erfolgreich abgeschlossen', '09:42'],
    ['', 'edit', '<strong>Standardprofil</strong> wurde geändert', '09:15'],
    ['activity__icon--warn', 'warn', '<strong>Controller C</strong> braucht ein Update', 'Gestern'],
    ['', 'plus', '<strong>Testlauf</strong> als Entwurf angelegt', '8. Nov.'],
  ];
  const el = (tag, cls, ...kids) => { const e = document.createElement(tag); e.className = cls; e.append(...kids); return e; };
  function loadList(box, list) {
    // Maße über element.style, nicht über ein style-Attribut: so läuft die Seite auch unter strenger CSP
    const line = (w, h) => { const l = el('span', 'c3-skeleton'); l.style.width = w; l.style.height = h + 'px'; return l; };
    const skeleton = el('div', 'c3-handoff__skeleton c3-list', ...list.map((_, i) =>
      el('div', 'c3-list__item', el('span', 'c3-skeleton skeleton-circle'), el('div', 'skeleton-lines', line(84 - i * 9 + '%', 12)), line('34px', 10))));
    skeleton.setAttribute('aria-hidden', 'true');
    const wrap = el('div', 'c3-handoff', skeleton); wrap.setAttribute('aria-busy', 'true');
    box.replaceChildren(wrap);
    const rows = list.map(([c, i, t, time]) => {
      const row = document.createElement('div'); row.className = 'c3-list__item';
      row.innerHTML = `<span class="activity__icon ${c}">${C3.icon(i)}</span><span class="activity__text">${t}</span><span class="activity__time">${time}</span>`;
      return row;
    });
    setTimeout(() => C3.handoff(box.firstElementChild, rows), 1100);
  }
  const loadActivity = () => loadList($('#activity'), activity);
  $('#reloadActivity').addEventListener('click', loadActivity);
  loadActivity();
  const loadDemo = () => loadList($('#handoffDemo'), activity.slice(0, 3));
  $('#playHandoff').addEventListener('click', loadDemo);
  $('[data-page="motion"]').addEventListener('click', loadDemo);

  /* Halten zum Bestätigen */
  $$('[data-hold-demo]').forEach(b => {
    b.addEventListener('c3-hold', () => C3.toast('success', 'Gelöscht', b.dataset.text || 'Das Profil Testlauf wurde entfernt.'));
    b.addEventListener('c3-hold-tap', () => C3.openDialog('dlgDelete'));
  });

  /* Button wird Fortschritt */
  $$('[data-progress]').forEach(b => b.addEventListener('click', () => {
    if (b.getAttribute('aria-busy') || b.dataset.state === 'done') return;
    const p = C3.progress(b);
    let v = 0; p.set(0);
    const t = setInterval(() => {
      v += 6 + Math.random() * 12; p.set(v);
      if (b.dataset.fail && v > 55) { clearInterval(t); p.fail(b.dataset.fail); delete b.dataset.fail; }
      else if (v >= 100) { clearInterval(t); setTimeout(() => { p.done(b.dataset.done || 'Übertragen'); setTimeout(p.reset, 2200); }, 260); }
    }, 220);
  }));

  /* Button mit Ladezustand */
  $('#busyBtn').addEventListener('click', e => {
    const b = e.currentTarget, label = b.textContent;
    if (b.getAttribute('aria-busy')) return;
    b.setAttribute('aria-busy', 'true');   // gesperrt, die Farbe bleibt
    b.innerHTML = '<span class="c3-spinner"></span>Wird synchronisiert';
    setTimeout(() => { b.removeAttribute('aria-busy'); b.textContent = label; C3.toast('success', 'Synchronisiert', 'Alle Geräte sind auf dem neuesten Stand.'); }, 1600);
  });

  /* Fortschritt */
  let timer = null;
  $('#progressBtn').addEventListener('click', e => {
    clearInterval(timer);
    let v = 0; const bar = $('#progressBar'), txt = $('#progressText'), btn = e.currentTarget;
    btn.disabled = true;
    timer = setInterval(() => {
      v = Math.min(100, v + 4 + Math.random() * 10);
      bar.setAttribute('aria-valuenow', Math.round(v)); txt.textContent = Math.round(v) + ' %';
      if (v >= 100) { clearInterval(timer); btn.disabled = false; btn.textContent = 'Erneut starten'; C3.toast('success', 'Übertragung abgeschlossen', 'Die Firmware wurde installiert.'); }
    }, 350);
  });

  /* Grundlagen: Farbwerte direkt aus den CSS-Tokens lesen */
  /* Beispielfenster: Auswahl und Filter */
  const desk = $('#deskTable tbody'), deskFilter = () => {
    const q = $('#deskSearch').value.trim().toLowerCase(), st = $('.win__bar [aria-selected="true"]').textContent;
    let n = 0;
    $$('tr', desk).forEach(r => { r.hidden = !(r.textContent.toLowerCase().includes(q) && (st === 'Alle Status' || $('.c3-badge', r).textContent === st)); if (!r.hidden) n++; });
    $('#deskCount').textContent = n === 1 ? '1 Profil' : `${n} Profile`;
  };
  $('#deskSearch').addEventListener('input', deskFilter);
  $('.win__bar .c3-select').addEventListener('change', deskFilter);
  desk.addEventListener('click', e => {
    const tr = e.target.closest('tr'); if (!tr) return;
    $$('tr', desk).forEach(r => r.toggleAttribute('aria-selected', false));
    tr.setAttribute('aria-selected', 'true');
  });
  /* Vergleichstabelle liest beide Profile direkt aus c3.css */
  $('#profileTable').innerHTML = [['Button und Eingabefeld', 'size-control-md'], ['Kleiner Button', 'size-control-sm'], ['Tabellenzeile', 'size-row-default'], ['Innenabstand von Karten', 'space-card'], ['Abstand zwischen Karten', 'space-gap'], ['Fließtext', 'typography-body'], ['Seitentitel', 'typography-display']].map(([name, token]) => {
    const read = el => { const v = getComputedStyle(el).getPropertyValue('--c3-' + token).trim(); return v === '9999px' ? 'rund' : v.match(/(\d+)px/)[1] + ' px'; };
    return `<tr><td class="is-primary">${name}</td><td>${read(document.documentElement)}</td><td>${read($('.win'))}</td></tr>`;
  }).join('');

  const root = getComputedStyle(document.documentElement);
  const resolveVar = name => {
    let v = root.getPropertyValue(name).trim(), guard = 0;
    while (v.startsWith('var(') && guard++ < 5) v = root.getPropertyValue(v.slice(4, -1).trim()).trim();
    return v.toUpperCase();
  };
  $$('[data-swatches]').forEach(box => box.replaceChildren(...box.dataset.swatches.split(' ').map(n => {
    const color = el('div', 'swatch__color'); color.style.background = `var(--c3-color-${n})`;
    const sw = el('div', 'swatch', color, el('div', 'swatch__meta',
      el('div', 'swatch__name', n.replace(/^(border|glass|light|text|accent|status|brand|surface)-/, '')), el('div', 'swatch__hex', resolveVar('--c3-color-' + n))));
    sw.title = n;
    return sw;
  })));
  $('#spaces').replaceChildren(...['1', '2', '3', '4', '6', '8', '12'].map(k => {
    const v = root.getPropertyValue('--c3-space-' + k).trim(), bar = el('span', 'space-bar');
    bar.style.width = v;
    return el('div', 'space-row', el('span', '', 'space ' + k), bar, el('span', '', parseFloat(v) + ' px'));
  }));

  $$('#radii .radii').forEach(box => box.replaceChildren(...['xs', 'sm', 'md', 'lg', 'xl'].map(k => {
    const shape = el('div', 'radius-box'); shape.style.borderRadius = `var(--c3-radius-${k})`;
    return el('div', '', shape, el('div', 'c3-caption p-mt-6', `${k} ${parseFloat(getComputedStyle(box).getPropertyValue('--c3-radius-' + k))}`));
  })));

  /* Marke: Icongrößen */
  $('#iconRow').innerHTML = [16, 24, 32, 48, 64, 128].map(s => `<figure><img src="../assets/icon/c3yptax-icon-${s}.png" width="${s}" height="${s}" alt="Icon ${s} px"><figcaption>${s}</figcaption></figure>`).join('');

  $('#sens').addEventListener('input', e => { $('#sensValue').textContent = e.target.value + ' %'; });

  /* Auswahlkarten als Links: die gewählte trägt aria-current */
  $$('[data-tile]').forEach(a => a.addEventListener('click', e => {
    e.preventDefault();
    $$('[data-tile]').forEach(x => x === a ? x.setAttribute('aria-current', 'true') : x.removeAttribute('aria-current'));
  }));

  /* Schritte: data-state ist der Zustand */
  const stepItems = $$('#steps .c3-step');
  const stepSet = (...states) => stepItems.forEach((li, i) => { li.dataset.state = states[i]; });
  $('#stepNext').addEventListener('click', () => {
    const i = stepItems.findIndex(li => ['active', 'error'].includes(li.dataset.state));
    if (i < 0) return stepSet('active', 'open', 'open', 'open');
    stepItems[i].dataset.state = 'done';
    if (stepItems[i + 1]) stepItems[i + 1].dataset.state = 'active';
  });
  $('#stepFail').addEventListener('click', () => { const li = stepItems.find(x => x.dataset.state === 'active'); if (li) li.dataset.state = 'error'; });
  $('#stepReset').addEventListener('click', () => stepSet('done', 'active', 'open', 'open'));

  /* Protokoll */
  const logDemo = C3.log($('#logDemo'), { max: 300 });
  const logTexts = ['Profil Standardprofil geladen', 'Controller A antwortet in 4 ms', 'Synchronisierung abgeschlossen', 'Einstellungen gespeichert'];
  let logCount = 0;
  const logLine = () => logDemo.add(logTexts[logCount++ % logTexts.length]);
  logDemo.add('Sitzung gestartet', 'info');
  logDemo.add('Controller A verbunden', 'success');
  logLine(); logLine();
  logDemo.add('Controller C nutzt Firmware 2.2.0', 'warning');
  logDemo.add('Controller B antwortet nicht', 'danger');
  $('#logLine').addEventListener('click', logLine);
  $('#logWarn').addEventListener('click', () => logDemo.add('Akku von Controller A bei 15 Prozent', 'warning'));
  $('#logMany').addEventListener('click', () => { for (let i = 0; i < 200; i++) logLine(); });
  $('#logClear').addEventListener('click', () => logDemo.clear());

  /* Scrollender Bereich */
  $('#scrollList').replaceChildren(...Array.from({ length: 14 }, (_, i) =>
    el('div', 'c3-list__item', el('span', 'activity__text', 'Controller ' + String.fromCharCode(65 + i)), el('span', 'activity__time', i % 3 ? 'Bereit' : 'Getrennt'))));

  /* Dialoge aus dem Skript */
  const said = text => { $('#dlgResult').textContent = text; };
  $('#dlgCount').addEventListener('click', async () => {
    const r = await C3.confirm({ title: 'Jetzt neu starten?', text: 'Ohne Antwort startet das Gerät von selbst neu.', action: 'Neu starten', cancel: 'Später', seconds: 10 });
    said({ confirmed: 'Bestätigt: Neustart sofort.', cancelled: 'Abgebrochen: kein Neustart.', expired: 'Zeit abgelaufen: Neustart von selbst.' }[r]);
  });
  $('#dlgForm').addEventListener('click', async () => {
    const name = el('input', 'c3-input'), error = el('span', 'c3-field__error', 'Bitte einen Namen eingeben.');
    name.placeholder = 'Zum Beispiel Turnier'; error.hidden = true;
    const pass = el('input', 'c3-input'); pass.type = 'password';
    const body = el('div', 'c3-stack', el('label', 'c3-field', el('span', 'c3-label', 'Name'), name, error), el('label', 'c3-field', el('span', 'c3-label', 'Passwort, optional'), el('span', 'c3-secret', pass)));
    name.addEventListener('input', () => { name.removeAttribute('aria-invalid'); error.hidden = true; });
    const r = await C3.dialog({
      title: 'Profil freigeben', text: 'Andere sehen das Profil unter diesem Namen.', body,
      actions: [{ label: 'Abbrechen', value: null }, {
        label: 'Freigeben', value: 'ok', kind: 'primary',
        check: () => { if (name.value.trim()) return true; name.setAttribute('aria-invalid', 'true'); error.hidden = false; name.focus(); return false; },
      }],
    });
    said(r === 'ok' ? `Freigegeben als ${name.value.trim()}.` : 'Nicht freigegeben.');
  });
  $('#dlgThree').addEventListener('click', async () => {
    const r = await C3.dialog({
      title: 'Änderungen speichern?', text: 'Das Profil Präzision hat ungespeicherte Änderungen.', close: false,
      actions: [{ label: 'Verwerfen', value: 'discard', kind: 'ghost', start: true }, { label: 'Abbrechen', value: 'cancel' }, { label: 'Speichern', value: 'save', kind: 'primary' }],
    });
    said({ discard: 'Verworfen.', cancel: 'Abgebrochen.', save: 'Gespeichert.' }[r] || 'Geschlossen ohne Wahl.');
  });

  /* Mehrere Werte */
  const multiShow = () => { $('#multiValues').textContent = 'Werte: ' + (C3.values($('#multiDemo')).join(', ') || 'keine'); };
  $('#multiDemo').addEventListener('change', multiShow); multiShow();

  /* Sprache der festen Texte und sparsamer Betrieb */
  $('#langPick').addEventListener('click', e => { const b = e.target.closest('[data-lang]'); if (b) C3.lang(b.dataset.lang); });
  $('#quietMode').addEventListener('change', e => C3.quiet(e.target.checked));

  /* Bewegung */
  $('#reduceMotion').addEventListener('change', e => document.documentElement.classList.toggle('c3-reduce-motion', e.target.checked));
  $$('.track').forEach(t => { t.querySelector('.track__dot').style.transitionTimingFunction = `var(--c3-motion-easing-${t.dataset.ease})`; });
  $('#playEase').addEventListener('click', () => $$('.track').forEach(t => { t.style.setProperty('--track-w', t.offsetWidth + 'px'); t.classList.toggle('is-on'); }));
})();
