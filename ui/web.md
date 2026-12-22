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
9. **Kein `style`-Attribut, kein Inline-Skript.** Alle Muster hier kommen ohne aus und laufen unter strenger CSP. Veränderliche Werte stehen in ARIA-Attributen (`aria-valuenow`) oder werden im Skript mit `element.style.setProperty` gesetzt.
10. **Feste Texte** wie Abbrechen oder Schließen kommen aus `C3.texts`. Im eigenen Markup setzt `data-c3-text="cancel"` den Text und `data-c3-label="close"` die Bezeichnung für Sprachausgaben.

## JavaScript

```js
C3.toast('success', 'Gespeichert', 'Das Profil ist aktuell.');       // success, info, warning, danger
if (await C3.confirm({ title: 'Profil löschen?', text: 'Das lässt sich nicht rückgängig machen.', action: 'Löschen', danger: true })) remove();
// Mit ablaufender Zeit: 'confirmed', 'cancelled' oder 'expired'. Was nach Ablauf geschieht, entscheidet der Aufrufer.
const r = await C3.confirm({ title: 'Jetzt neu starten?', text: 'Ohne Antwort startet das Gerät von selbst neu.', action: 'Neu starten', cancel: 'Später', seconds: 60 });
// Eigener Inhalt und beliebige Knöpfe. Liefert value der gewählten Aktion, null beim Schließen ohne Wahl.
// kind: primary, danger, ghost. start: true stellt eine dritte Aktion nach links. check hält mit false den Dialog offen.
// check darf warten (Promise): Solange es läuft, zeigt der Button den Ladezustand und der Dialog bleibt offen.
// body ist ein Element. Bringt es ein eigenes form mit, legt C3.dialog keines darum. Enter in einem Feld löst die Hauptaktion aus.
// instant: true für Dialoge, deren Eingaben sofort wirken: Escape schließt dann auch nach Änderungen. Im Markup data-instant am c3-overlay.
// Felder gehören vor dem Öffnen in den Dialog. Später eingefügte gelten als ungespeicherte Änderung, Escape schließt dann nicht.
// check braucht eine eigene Zeitgrenze und meldet Fehler selbst (Feldfehler oder Toast): Solange es läuft, bleibt der Dialog offen.
const wahl = await C3.dialog({ title: 'Änderungen speichern?', text: 'Das Profil hat ungespeicherte Änderungen.', body: formular, close: false,
  actions: [{ label: 'Verwerfen', value: 'discard', kind: 'ghost', start: true }, { label: 'Abbrechen', value: 'cancel' }, { label: 'Speichern', value: 'save', kind: 'primary', check: () => pruefen() }] });
C3.openDialog('dlgNew'); C3.closeDialog('dlgNew');                   // oder data-open="dlgNew", data-close
button.innerHTML = C3.icon('refresh') + 'Neu laden';
const p = C3.progress(button); p.set(40); p.done('Installiert'); p.fail('Erneut versuchen'); p.reset();
C3.enter(seite);                                                     // nach dem Einblenden einer Seite
const log = C3.log(element, { max: 500 });                           // Protokoll, älteste Zeilen fallen weg
log.add('Verbunden', 'success'); log.add('Zeile ohne Art'); log.add('Aus einer Datei', 'warning', '12:04:31'); log.clear(); log.follow();
C3.quiet(true);                                                      // sparsam: keine Endlosanimation, kein Lichtpunkt. C3.quiet() liefert den Zustand
C3.lang('en'); C3.lang();                                            // Sprache der festen Texte wechseln oder lesen
C3.texts.en.cancel = 'Dismiss'; C3.texts.fr = { cancel: 'Annuler' }; // einzeln überschreiben, Sprache ergänzen
element.addEventListener('c3-hold', löschen); element.addEventListener('c3-hold-tap', nachfragen);
```

Alles, was an `C3.toast`, `C3.confirm`, `C3.dialog` und `log.add` übergeben wird, landet als Text im Dokument, nie als HTML. Eigenes Markup kommt nur als Element über `body` hinein.

**Sprachen:** Eingebaut sind `de`, `en` und `el`. Es gilt die Sprache aus `<html lang>`, ohne Angabe Deutsch, bei einer unbekannten Sprache Englisch. Ändert sich `lang` am `html`-Element oder ruft man `C3.lang(code)` auf, wechseln alle festen Texte sofort, auch in offenen Dialogen. Fehlt ein Schlüssel in einer Sprache, gilt der deutsche Text. Schlüssel: `cancel`, `next`, `close`, `show`, `hide`, `less`, `more`, `emptyTitle`, `remaining`, `toEnd`, `locked`, `log`, `stepOpen`, `stepActive`, `stepDone`, `stepError`, `success`, `info`, `warning`, `error`, `all`, `none`, `selected`, `search`. Gleiche Schlüssel heißen unter Windows in `Texts` genauso. `C3.t('emptyTitle')` liefert einen Text für das eigene Skript.

**Sparsamer Betrieb:** `C3.quiet(true)` hält alles an, was endlos läuft (Ladekreis, Skeleton, unbestimmter Fortschritt), und schaltet den Lichtpunkt der Karten ab. Dasselbe gilt von selbst, solange das Dokument verdeckt oder minimiert ist. Zustände bleiben lesbar, weil neben jedem Ladezeichen ein Text steht. Das Ereignis `c3-quiet` am Dokument meldet den Wechsel, damit eigene Takte mitgehen können.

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
<!-- Zahlenfeld: step bestimmt Schrittweite und Nachkommastellen (step="0.1", step="0.05"). Die Knöpfe bekommen ihre Bezeichnung aus C3.texts.
     Mit min zählen ganze Schritte ab dort, ohne min geht es vom aktuellen Wert aus. Wert und disabled dürfen vom Skript gesetzt werden, die Knöpfe folgen.
     Ein type="number" nimmt je nach Sprache des Browsers nur Komma oder nur Punkt an. Sollen überall beide gelten: type="text" inputmode="decimal". -->
<span class="c3-number"><input class="c3-input" type="number" min="0" max="500" step="5" value="120" aria-label="Verzögerung in ms"><button type="button" class="c3-number__btn" data-step="-1" tabindex="-1"><svg class="c3-icon"><use href="#i-minus"/></svg></button><button type="button" class="c3-number__btn" data-step="1" tabindex="-1"><svg class="c3-icon"><use href="#i-plus"/></svg></button></span>
<!-- Verdecktes Feld für Passwort und Key: Das Auge ergänzt C3.init -->
<label class="c3-field"><span class="c3-label">Passwort</span><span class="c3-secret"><input class="c3-input" type="password" autocomplete="current-password"></span></label>
<input class="c3-range" type="range" min="0" max="100" value="60" aria-label="Empfindlichkeit">

<!-- Dropdown: löst change am c3-select aus, gewählt ist [aria-selected="true"] -->
<div class="c3-select">
  <button type="button" class="c3-select__button" aria-haspopup="listbox" aria-expanded="false" aria-label="Status"><span>Alle</span><svg class="c3-icon"><use href="#i-chevron"/></svg></button>
  <div class="c3-menu" role="listbox"><button type="button" class="c3-menu__item" role="option" aria-selected="true">Alle</button><button type="button" class="c3-menu__item" role="option">Verbunden</button></div>
</div>

<!-- Mehrere Werte: c3-select--multi. Der Knopf fasst zusammen (nichts, alles, bis zu zwei Namen, sonst die Anzahl).
     data-none, data-all, data-count und data-search ersetzen die festen Texte. Ab zehn Einträgen oder mit data-search gibt es ein Suchfeld,
     c3-menu__group gliedert. Werte: C3.values(element), setzen mit C3.values(element, ['a1', 'b1']). -->
<div class="c3-select c3-select--multi" id="server" data-none="Kein Server" data-all="Alle Server" data-count="{n} von {all} Servern" data-search="Server suchen">
  <button type="button" class="c3-select__button" aria-haspopup="listbox" aria-expanded="false" aria-label="Server"><span></span><svg class="c3-icon"><use href="#i-chevron"/></svg></button>
  <div class="c3-menu" role="listbox"><div class="c3-menu__group">Spiel A</div><button type="button" class="c3-menu__item" role="option" data-value="a1" aria-selected="true">Server 1</button><button type="button" class="c3-menu__item" role="option" data-value="a2">Server 2</button></div>
</div>

<!-- Auswahl -->
<label class="c3-check"><input type="checkbox"><span class="c3-check__box"><svg viewBox="0 0 12 12"><path d="m2.5 6.2 2.3 2.3 4.7-5"/></svg></span>Protokollieren</label>
<label class="c3-check c3-check--radio"><input type="radio" name="modus"><span class="c3-check__box"></span>Manuell</label>
<label class="c3-switch"><input type="checkbox" role="switch"><span class="c3-switch__track"></span>Beim Start laden</label>
<div class="c3-segmented" role="group" aria-label="Zeitraum"><span class="c3-glide" aria-hidden="true"></span><button aria-pressed="true">Tag</button><button aria-pressed="false">Woche</button></div>

<!-- Auswahlkarten als Radio-Gruppe. Gesperrt: input disabled und der Grund in c3-choice__reason. c3-choices--list stellt sie untereinander.
     c3-choices nimmt die ganze Breite seiner Umgebung, in c3-row steht es deshalb allein in einer Zeile. -->
<div class="c3-choices" role="radiogroup" aria-label="Verbindung">
  <label class="c3-choice"><input type="radio" name="link" value="usb" checked><span class="c3-choice__media"><svg class="c3-icon"><use href="#i-device"/></svg></span>
    <span class="c3-choice__body"><span class="c3-choice__title">Am Kabel</span><span class="c3-choice__text">Reagiert am schnellsten</span></span><span class="c3-choice__status c3-badge c3-badge--success">Verbunden</span></label>
  <label class="c3-choice"><input type="radio" name="link" value="cloud" disabled><span class="c3-choice__media"><svg class="c3-icon"><use href="#i-cloud-off"/></svg></span>
    <span class="c3-choice__body"><span class="c3-choice__title">Über die Cloud</span><span class="c3-choice__reason">Im Tarif nicht enthalten</span></span></label>
</div>
<!-- Dieselbe Karte als Link oder Button, hier als Kachel mit Bild. Gewählt: aria-current oder aria-pressed="true". Gesperrt: aria-disabled="true" -->
<a class="c3-choice c3-choice--tile" href="spiel-a" aria-current="true"><span class="c3-choice__media"><img src="spiel-a.png" alt=""></span><span class="c3-choice__body"><span class="c3-choice__title">Spiel A</span><span class="c3-choice__text">2 Server</span></span></a>
<button type="button" class="c3-choice" aria-pressed="false"><span class="c3-choice__body"><span class="c3-choice__title">Standard</span></span></button>

<!-- Schritte: data-state ist open, active, done oder error. c3-steps--row stellt sie nebeneinander -->
<ol class="c3-steps" aria-label="Einrichtung">
  <li class="c3-step" data-state="done"><div class="c3-step__body"><div class="c3-step__title">Gerät anschließen</div><div class="c3-step__text">Controller A erkannt</div></div></li>
  <li class="c3-step" data-state="active"><div class="c3-step__body"><div class="c3-step__title">Firmware prüfen</div></div></li>
  <li class="c3-step" data-state="open"><div class="c3-step__body"><div class="c3-step__title">Fertig</div></div></li>
</ol>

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

<!-- Tabelle: c3-table-wrap lässt sie am Handy in der Karte scrollen.
     data-sortable macht die Spaltenköpfe zu Buttons: aufsteigend, absteigend, ursprünglich. aria-sort am th ist der Zustand.
     Sortiert wird nach data-sort der Zelle, sonst nach datetime eines time-Elements, sonst nach dem Text. data-sort="off" am th nimmt eine Spalte aus.
     Ein Punkt oder Komma gilt als Dezimalzeichen: 1.234 sortiert als 1,234. Zahlen mit Tausenderpunkten bekommen den Wert eindeutig, etwa data-sort="1234".
     In gemischten Spalten stehen Zahlen vor Daten und Daten vor Text.
     data-sortable="manual": Die Seite sortiert selbst und hört auf c3-sort (detail.column, detail.direction). Von außen: C3.sort(tabelle, 0, 'descending'). -->
<div class="c3-card c3-table-card">
  <div class="c3-toolbar"><button class="c3-btn c3-btn--ghost c3-toolbar__end">Aktualisieren</button></div>
  <div class="c3-table-wrap"><table class="c3-table" data-sortable><thead><tr><th>Name</th><th>Status</th></tr></thead>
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
<!-- Fortschritt: aria-valuenow ändern, die Breite folgt -->
<div class="c3-progress" role="progressbar" aria-valuenow="40" aria-valuemin="0" aria-valuemax="100" aria-label="Übertragung"><div class="c3-progress__bar"></div></div>
<div class="c3-progress c3-progress--indeterminate" role="progressbar" aria-label="Suche"><div class="c3-progress__bar"></div></div>
<span class="c3-skeleton c3-skeleton--mid"></span>
<div class="c3-empty"><div class="c3-empty__icon"><svg class="c3-icon"><use href="#i-list"/></svg></div><div class="c3-heading">Noch kein Verlauf</div><p>Sobald ein Profil verwendet wird, erscheint es hier.</p></div>
<div class="c3-disclosure"><button class="c3-disclosure__button" aria-expanded="false">Protokoll<svg class="c3-icon"><use href="#i-chevron"/></svg></button><div class="c3-disclosure__panel"><div><div class="c3-disclosure__content">Sieben Tage aufbewahrt.</div></div></div></div>

<!-- Protokoll: leer ins Markup, gefüllt mit C3.log(element). Die Höhe setzt das eigene CSS, sonst 240 px.
     Die Zeilen (c3-log__row) liegen in Blöcken, nicht direkt in der Liste. Zählen und Auslesen deshalb über die Klasse der Zeile. -->
<div class="c3-log" id="protokoll" aria-label="Protokoll"></div>

<!-- Scrollender Bereich: die Höhe kommt aus dem eigenen CSS oder vom umgebenden Raster -->
<div class="c3-scroll" aria-label="Geräte in der Nähe"><div class="c3-list"><div class="c3-list__item">Controller A</div></div></div>

<!-- Bild in festem Rahmen, zum Beispiel ein Live-Bild. Ohne Bild steht der leere Zustand darin -->
<figure class="c3-media"><img src="bild.png" alt="Vorschau"><figcaption class="c3-media__caption">Vor 2 s</figcaption></figure>
<figure class="c3-media"><div class="c3-media__empty"><svg class="c3-icon"><use href="#i-image"/></svg>Noch kein Bild empfangen</div></figure>

<!-- Formatierter Text: Überschriften, Absätze, Listen, Bilder, Code und Tabellen ohne eigene Klassen -->
<article class="c3-prose"><h2>Einrichten</h2><p>Mit <kbd>F2</kbd> umbenennen, dann den Ordner <code>Profile</code> sichern.</p>
  <div class="c3-table-wrap"><table><thead><tr><th>Taste</th><th>Wirkung</th></tr></thead><tbody><tr><td>F2</td><td>Umbenennen</td></tr></tbody></table></div></article>
```

Texte: `c3-display`, `c3-title`, `c3-heading`, `c3-label`, `c3-small`, `c3-caption`, `c3-code`. Raster: `c3-grid-2`, `c3-grid-3`, `c3-stack` untereinander, `c3-row` nebeneinander. Weiteres: `c3-divider`, `c3-count` als Zähler, `c3-list` mit `c3-list__item`, `c3-card--interactive` für klickbare Karten, `c3-sr` nur für Bildschirmleser, `c3-btn--block` für einen Button in voller Breite, `c3-dialog--narrow` (400 px) und `c3-dialog--wide` (560 px), `c3-dialog__text` für den Satz einer Rückfrage, `c3-dialog__start` für eine dritte Aktion links im Fuß, `c3-skeleton--short`, `c3-skeleton--mid` und `c3-skeleton--long` für 40, 60 und 85 Prozent Breite. Das Attribut `hidden` blendet jedes Element aus, auch Buttons.

## Frameworks

- **React, Vue, Svelte:** Markup und Klassen unverändert übernehmen. `C3.init(ref)` nach dem Einhängen aufrufen. Den Zustand hält das Framework, es setzt nur die ARIA-Attribute. Beim Fortschritt-Button und beim Halten verändert `c3-ui.js` den Inhalt des Buttons, dort keine reaktiven Kinder verwenden.
- **Tailwind:** Die Farben über `var(--c3-color-accent-default)` in die Theme-Konfiguration hängen. Das Zurücksetzen von Tailwind vor `c3-ui.css` laden.
- **Strenge CSP:** `c3-ui.css`, `c3-ui.js` und alle Muster dieser Seite laufen ohne Ausnahme unter `default-src 'none'; script-src 'self'; style-src 'self'; img-src 'self' data:` und genauso mit Nonce statt `'self'`. Es gibt kein `style`-Attribut, keinen Inline-Handler und kein eingefügtes `style`-Element. `data:` bei `img-src` braucht das Rauschen der Lichtfelder in `c3-ui.css`, mehr nicht. Die CSP wird für das Design-System nicht gelockert. Eigenes Skript gehört in eine Datei oder bekommt die Nonce, eigene Maße setzt es mit `element.style.setProperty` statt über HTML-Text mit `style="…"`. Geprüft wird das mit `examples/preview.html` unter genau diesen Kopfzeilen.
