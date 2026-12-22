# Referenz: Bausteine für das Web

Alles, was man zum Benutzen von [`c3-ui.css`](c3-ui.css) und [`c3-ui.js`](c3-ui.js) braucht. Aussehen und Regeln stehen in [`components/`](../components/), alles im Einsatz in [`examples/preview.html`](../examples/preview.html).

## Seitengerüst

```html
<!doctype html>
<html lang="de">
<head>
  <meta charset="utf-8">
  <meta name="viewport" content="width=device-width, initial-scale=1, viewport-fit=cover">
  <title>C3-Beispiel</title>
  <link rel="stylesheet" href="c3/c3.css">
  <link rel="stylesheet" href="c3/c3-ui.css">
</head>
<body>
  <div class="c3-lights" aria-hidden="true"></div>
  <div class="c3-shell">
    <aside class="c3-sidebar c3-glass">
      <div class="c3-sidebar__brand"><img src="icon-128.png" alt="">C3-Beispiel</div>
      <nav class="c3-nav" aria-label="Hauptnavigation">
        <span class="c3-glide" aria-hidden="true"></span>
        <button class="c3-nav__item" aria-current="page"><svg class="c3-icon"><use href="#i-grid"/></svg>Übersicht</button>
        <button class="c3-nav__item"><svg class="c3-icon"><use href="#i-settings"/></svg>Einstellungen</button>
      </nav>
      <div class="c3-sidebar__footer">Version 1.0</div>
    </aside>
    <main>
      <div class="c3-page__header">
        <div><h1 class="c3-display">Übersicht</h1><p>Profile und Geräte</p></div>
        <div class="c3-page__actions"><button class="c3-btn c3-btn--primary">Neues Profil</button></div>
      </div>
      <div class="c3-card">Inhalt</div>
    </main>
  </div>
  <script src="c3/c3-ui.js"></script>
  <script src="app.js"></script>
</body>
</html>
```

In einem Programmfenster (WebView, Electron, Tauri) steht am `html`-Element zusätzlich `data-c3-profile="desktop"`.

## Grundregeln

1. **Reihenfolge:** erst `c3.css`, dann `c3-ui.css`, dann eigenes CSS. `c3-ui.js` am Ende von `body`, vor dem eigenen Skript.
2. **`c3-lights` ist das erste Element** in `body`, genau einmal. Ohne wirkt das Glas grau.
3. **Zustand über ARIA.** Aktiv ist, was `aria-current="page"`, `aria-selected="true"` oder `aria-pressed="true"` trägt. Klassen dafür gibt es nicht. Die Markierung folgt von selbst.
4. **`c3-glide` ist das erste Kind** in Navigation, Tabs und segmentierter Auswahl.
5. **Nachträglich eingefügtes HTML** mit `C3.init(element)` verdrahten.
6. **`type="button"`** an jedem Button in einem Formular, der nicht absendet.
7. **Keine Browserdialoge.** `C3.confirm` statt `confirm`, `C3.toast` statt `alert`.
8. **Nur Variablen** im eigenen CSS: `var(--c3-space-4)`, `var(--c3-color-text-muted)`. Vorher nachsehen, ob es für den Zweck schon eine Klasse gibt.

## JavaScript

```js
C3.toast('success', 'Gespeichert', 'Das Profil ist aktuell.');       // success, info, warning, danger
if (await C3.confirm({ title: 'Profil löschen?', text: 'Das lässt sich nicht rückgängig machen.', action: 'Löschen', danger: true })) remove();
C3.openDialog('dlgNew'); C3.closeDialog('dlgNew');                   // oder data-open="dlgNew", data-close
button.innerHTML = C3.icon('refresh') + 'Neu laden';
const p = C3.progress(button); p.set(40); p.done('Installiert'); p.fail('Erneut versuchen'); p.reset();
C3.enter(seite);                                                     // nach dem Einblenden einer Seite
element.addEventListener('c3-hold', löschen); element.addEventListener('c3-hold-tap', nachfragen);
```

Symbole: `<svg class="c3-icon"><use href="#i-search"/></svg>`. Den Satz bringt `c3-ui.js` mit: `grid`, `layers`, `window`, `device`, `list`, `palette`, `blocks`, `motion`, `image`, `settings`, `search`, `minus`, `plus`, `chevron`, `check`, `close`, `info`, `warn`, `error`, `ok`, `more`, `download`, `refresh`, `copy`, `edit`, `trash`, `folder`, `cloud-off`, `play`, `stop`, `pause`, `lock`, `key`, `user`, `eye`, `eye-off`, `bell`, `upload`, `globe`, `external`, `record`, `camera`, `clock`, `power`, `log`, `mouse`, `keyboard`.

## Bausteine

```html
<!-- Buttons: c3-btn--primary, --ghost, --danger, --sm, --lg, --icon (nur Symbol) -->
<button class="c3-btn">Abbrechen</button>
<span class="c3-tooltip"><button class="c3-btn c3-btn--icon c3-btn--ghost" aria-label="Kopieren"><svg class="c3-icon"><use href="#i-copy"/></svg></button><span class="c3-tooltip__bubble">Kopieren</span></span>
<button class="c3-btn" aria-busy="true"><span class="c3-spinner"></span>Wird gespeichert</button>
<button class="c3-btn c3-btn--hold"><svg class="c3-icon"><use href="#i-trash"/></svg>Zum Löschen halten</button>

<!-- Felder -->
<label class="c3-field"><span class="c3-label">Name</span><input class="c3-input" placeholder="Zum Beispiel Turnier"><span class="c3-field__hint">Später änderbar.</span></label>
<label class="c3-field"><span class="c3-label">Port</span><input class="c3-input" aria-invalid="true"><span class="c3-field__error"><svg class="c3-icon"><use href="#i-error"/></svg>Dieser Port ist nicht verfügbar.</span></label>
<label class="c3-search"><svg class="c3-icon"><use href="#i-search"/></svg><input type="search" placeholder="Profile durchsuchen" aria-label="Profile durchsuchen"></label>
<span class="c3-number"><input class="c3-input" type="number" min="0" max="500" step="5" value="120" aria-label="Verzögerung in ms"><button type="button" class="c3-number__btn" data-step="-1" aria-label="Weniger" tabindex="-1"><svg class="c3-icon"><use href="#i-minus"/></svg></button><button type="button" class="c3-number__btn" data-step="1" aria-label="Mehr" tabindex="-1"><svg class="c3-icon"><use href="#i-plus"/></svg></button></span>
<input class="c3-range" type="range" min="0" max="100" value="60" aria-label="Empfindlichkeit">

<!-- Dropdown: löst change am c3-select aus, gewählt ist [aria-selected="true"] -->
<div class="c3-select">
  <button type="button" class="c3-select__button" aria-haspopup="listbox" aria-expanded="false" aria-label="Status"><span>Alle</span><svg class="c3-icon"><use href="#i-chevron"/></svg></button>
  <div class="c3-menu" role="listbox"><button type="button" class="c3-menu__item" role="option" aria-selected="true">Alle</button><button type="button" class="c3-menu__item" role="option">Verbunden</button></div>
</div>

<!-- Auswahl -->
<label class="c3-check"><input type="checkbox"><span class="c3-check__box"><svg viewBox="0 0 12 12"><path d="m2.5 6.2 2.3 2.3 4.7-5"/></svg></span>Protokollieren</label>
<label class="c3-check c3-check--radio"><input type="radio" name="modus"><span class="c3-check__box"></span>Manuell</label>
<label class="c3-switch"><input type="checkbox" role="switch"><span class="c3-switch__track"></span>Beim Start laden</label>
<div class="c3-segmented" role="group" aria-label="Zeitraum"><span class="c3-glide" aria-hidden="true"></span><button aria-pressed="true">Tag</button><button aria-pressed="false">Woche</button></div>

<!-- Tabs: c3-tabs--line für die Hauptnavigation eines Programms -->
<div class="c3-tabs" role="tablist" aria-label="Ansicht"><span class="c3-glide" aria-hidden="true"></span><button class="c3-tab" role="tab" aria-selected="true" aria-controls="p1">Profile</button><button class="c3-tab" role="tab" aria-selected="false" aria-controls="p2">Verlauf</button></div>
<div id="p1" class="c3-tabpanel" role="tabpanel">Profile</div><div id="p2" class="c3-tabpanel" role="tabpanel" hidden>Verlauf</div>

<!-- Menü, mehrere Auslöser dürfen sich eins teilen -->
<button class="c3-btn" data-menu="aktionen">Aktionen<svg class="c3-icon"><use href="#i-chevron"/></svg></button>
<div class="c3-menu" id="aktionen" role="menu"><button class="c3-menu__item" role="menuitem"><svg class="c3-icon"><use href="#i-edit"/></svg>Bearbeiten<kbd>F2</kbd></button><div class="c3-menu__sep"></div><button class="c3-menu__item c3-menu__item--danger" role="menuitem"><svg class="c3-icon"><use href="#i-trash"/></svg>Löschen</button></div>

<!-- Karte mit Kopf und Einstellungszeile -->
<div class="c3-card"><div class="c3-card__header"><h2 class="c3-heading">Standardprofil</h2><button class="c3-btn c3-btn--ghost c3-btn--sm">Umbenennen</button></div>
  <div class="c3-setting"><div><div>Automatisch sichern</div><div class="c3-caption">Nach jeder Änderung</div></div><label class="c3-switch"><input type="checkbox" role="switch" aria-label="Automatisch sichern"><span class="c3-switch__track"></span></label></div></div>

<!-- Kennzahlen: eine Karte, durch Linien getrennt -->
<div class="c3-card c3-stats"><div class="c3-stat"><div class="c3-stat__label">Profile</div><div class="c3-stat__value">4</div><div class="c3-stat__meta">1 Entwurf</div></div></div>

<!-- Tabelle: c3-table-wrap lässt sie am Handy in der Karte scrollen -->
<div class="c3-card c3-table-card">
  <div class="c3-toolbar"><button class="c3-btn c3-btn--ghost c3-toolbar__end">Aktualisieren</button></div>
  <div class="c3-table-wrap"><table class="c3-table"><thead><tr><th>Name</th><th>Status</th></tr></thead>
    <tbody><tr aria-selected="true"><td class="is-primary">Standardprofil</td><td><span class="c3-badge c3-badge--success">Verbunden</span></td></tr></tbody></table></div>
  <div class="c3-table-foot"><span>1 Profil</span></div>
</div>

<!-- Dialog: am Ende von body -->
<div class="c3-overlay" id="dlgNew" aria-hidden="true"><div class="c3-dialog" role="dialog" aria-modal="true" aria-labelledby="dlgNewTitle"><form>
  <div class="c3-dialog__header"><h2 class="c3-heading" id="dlgNewTitle">Neues Profil</h2><button type="button" class="c3-btn c3-btn--ghost c3-btn--icon c3-btn--sm" data-close aria-label="Schließen"><svg class="c3-icon"><use href="#i-close"/></svg></button></div>
  <div class="c3-dialog__body"><label class="c3-field"><span class="c3-label">Name</span><input class="c3-input"></label></div>
  <div class="c3-dialog__footer"><button type="button" class="c3-btn" data-close>Abbrechen</button><button class="c3-btn c3-btn--primary">Anlegen</button></div></form></div></div>

<!-- Rückmeldung: Badge und Hinweis mit --success, --warning, --danger, Badge auch --info -->
<div class="c3-alert c3-alert--warning"><svg class="c3-icon"><use href="#i-warn"/></svg><div><div class="c3-alert__title">Firmware veraltet</div><div class="c3-alert__text">Empfohlen ist 2.4.1.</div></div></div>
<div class="c3-progress" role="progressbar" aria-valuenow="40" aria-valuemin="0" aria-valuemax="100" aria-label="Übertragung"><div class="c3-progress__bar" style="width:40%"></div></div>
<div class="c3-progress c3-progress--indeterminate" role="progressbar" aria-label="Suche"><div class="c3-progress__bar"></div></div>
<span class="c3-skeleton" style="width:60%"></span>
<div class="c3-empty"><div class="c3-empty__icon"><svg class="c3-icon"><use href="#i-list"/></svg></div><div class="c3-heading">Noch kein Verlauf</div><p>Sobald ein Profil verwendet wird, erscheint es hier.</p></div>
<div class="c3-disclosure"><button class="c3-disclosure__button" aria-expanded="false">Protokoll<svg class="c3-icon"><use href="#i-chevron"/></svg></button><div class="c3-disclosure__panel"><div><div class="c3-disclosure__content">Sieben Tage aufbewahrt.</div></div></div></div>
```

Texte: `c3-display`, `c3-title`, `c3-heading`, `c3-label`, `c3-small`, `c3-caption`, `c3-code`. Raster: `c3-grid-2`, `c3-grid-3`, `c3-stack` untereinander, `c3-row` nebeneinander. Weiteres: `c3-divider`, `c3-count` als Zähler, `c3-list` mit `c3-list__item`, `c3-card--interactive` für klickbare Karten, `c3-sr` nur für Bildschirmleser.

## Frameworks

- **React, Vue, Svelte:** Markup und Klassen unverändert übernehmen. `C3.init(ref)` nach dem Einhängen aufrufen. Den Zustand hält das Framework, es setzt nur die ARIA-Attribute. Beim Fortschritt-Button und beim Halten verändert `c3-ui.js` den Inhalt des Buttons, dort keine reaktiven Kinder verwenden.
- **Tailwind:** Die Farben über `var(--c3-color-accent-default)` in die Theme-Konfiguration hängen. Das Zurücksetzen von Tailwind vor `c3-ui.css` laden.
- **Strenge CSP:** `c3-ui.js` setzt Stile über JavaScript und braucht keine Ausnahme für Skripte. Wer `style`-Attribute verbietet, muss `style-src-attr 'unsafe-inline'` erlauben.
