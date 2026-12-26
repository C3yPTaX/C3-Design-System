# Anweisungen für KI-Werkzeuge

Das C3yPTaX Design System ist für die Oberfläche **aller** C3yPTaX-Projekte verbindlich. Diese Datei ist der Einstieg für Claude und andere KI-Werkzeuge. Die Bausteine sind fertig: **übernehmen, nicht nachbauen.**

## Was willst du tun?

| Aufgabe | Vorgehen |
| --- | --- |
| Neues Programm oder neue Seite | [guidelines/adoption.md](guidelines/adoption.md), Abschnitt Neues Projekt. `python scripts/install.py <projekt>/c3 --fuer powershell --start` legt alles an. Statt `powershell` auch `csharp` oder `web` |
| Bestehendes Tool umstellen | [guidelines/adoption.md](guidelines/adoption.md), Abschnitt Bestehendes Projekt, mit Tabelle alt zu neu |
| Einen Baustein verwenden | Windows: [ui/winforms.md](ui/winforms.md). Web: [ui/web.md](ui/web.md). Die Quelldateien in `ui/` musst du nicht lesen |
| Entscheiden, wie etwas aussieht oder heißt | [DESIGN.md](DESIGN.md), dann die passende Datei in [components/](components/), Texte in [guidelines/writing.md](guidelines/writing.md) |
| Fehler suchen | [guidelines/adoption.md](guidelines/adoption.md), Abschnitt Häufige Fehler |
| Stand im Projekt prüfen oder erneuern | `python scripts/install.py <projekt>/c3 --pruefen`, ohne `--pruefen` wird erneuert |
| Dieses Repository ändern | Abschnitt am Ende dieser Datei |

Vor der ersten Zeile Code liest du: diese Datei, [DESIGN.md](DESIGN.md) und die Referenz deiner Plattform. Den Rest bei Bedarf. Konkrete Werte stehen in [tokens/tokens.json](tokens/tokens.json), Bewegung in [guidelines/motion.md](guidelines/motion.md), Logos und Icons in [guidelines/branding.md](guidelines/branding.md), die Bauweise in [guidelines/platforms.md](guidelines/platforms.md).

Widersprechen sich Quellen, gilt diese Reihenfolge: Tokens, DESIGN.md, `components/`, Bausteine in `ui/`. Den Widerspruch bitte melden.

## Wenn du eine Oberfläche gestaltest

### Pflicht

- Zuerst das Profil wählen: **Web** für alles im Browser, **Desktop** für jedes Programm in einem Windows-Fenster. Unterschiede in [DESIGN.md](DESIGN.md), Abschnitt Web und Desktop. Nie mischen.
- Werte ausschließlich aus den Tokens übernehmen. Keine eigenen Farben, Abstände, Radien oder Dauern erfinden. Maße einzelner Bausteine ohne eigenes Token stehen in `components/` und gelten genauso. Fehlt ein Wert, den nächstliegenden Token nehmen und das im Ergebnis erwähnen.
- Dateien mit `scripts/install.py` ins Projekt kopieren und dort nie ändern. Keine Hex-Werte, eigenen Schriften oder festen Dauern im Code des Projekts.
- Glas nach [DESIGN.md](DESIGN.md): `bg.canvas` mit einmal `color.light` als Fenster, `glass.panel` für Karten, `glass.float` für Schwebendes (am Desktop `surface.popover`), `glass.field` für Eingaben. Gilt für beide Profile. Nur bei abgeschalteter Transparenz die deckenden `surface`-Farben.
- Radien konzentrisch, Buttons, Tabs und Suche mit `radius.control`.
- Bausteine aus `ui/` verwenden, auch für Kleinigkeiten wie Tooltip, Rückfrage oder Zahlenfeld. Fehlt einer, aus vorhandenen zusammensetzen und das im Ergebnis erwähnen.
- Keine Systemdialoge: `C3Dialog.Ask` und `C3Toast` statt `MessageBox`, `C3.confirm` und `C3.toast` statt `confirm` und `alert`.
- Beim Umstellen bleibt das Verhalten gleich. Nur die Oberfläche ändert sich, keine Funktion verschwindet.
- Cyan (`accent.default`) nur für die eine Hauptaktion pro Bereich, für Fokus, Auswahl und aktive Navigation.
- Grün nur als Status (Erfolg, verbunden), nie als Dekoration.
- Jeder interaktive Zustand ist definiert: Hover, gedrückt, Fokus, deaktiviert, Laden, Fehler.
- Sichtbarer Tastaturfokus mit 2 px Ring in `border.focus`. Eingabefelder zeigen ihn über ihren Rahmen.
- Status immer mit Text oder Symbol, nie nur mit Farbe.
- Animationen nur mit den Motion-Tokens, 80 bis 320 ms, kleine Wege. Reduzierte Bewegung respektieren.
- Programmicon für EXE, Fenster und Taskleiste: das eigene Produkt-Icon nach [guidelines/branding.md](guidelines/branding.md), erzeugt mit `scripts/build-product-icon.py`. Hat das Produkt noch keins, `assets/icon/c3yptax.ico`.
- Systemschriften: Segoe UI unter Windows, Font-Stack aus `font.family.ui` im Web.

### Verboten

- Neon-Flächen, Glow um Karten oder Text, dauerhaft pulsierende oder leuchtende Elemente.
- HUD-Elemente, Fadenkreuze, Schaltkreislinien, Scanlinien oder Chip-Rahmen. Auch Logo und Icons kommen ohne aus.
- Wallpaper oder Logos als Hintergrund hinter Formularen, Tabellen oder Text.
- Farbverläufe auf Flächen und Buttons. Ausnahmen sind die ruhenden Lichtfelder, und der Lichtpunkt aus den Tokens.
- Reihen gleich aussehender Karten für einzelne Werte, farbige Symbolkreise, getönte Flächen nur zur Dekoration.
- Glas auf Glas, außer bei Menüs und Toasts.
- Bounce, Überschwingen, große Zooms, Animationen über 320 ms (Ausnahmen: Ladeschleifen, Haltezeit, Ausklingen neuer Tabellenzeilen).
- Animationsbibliotheken für einfache Übergänge.
- Eigenes Ordnersymbol für den Ordner `App` oder andere Ordner, keine `desktop.ini`.
- Die Schrift des Logos in der Oberfläche nachbauen.
- Webfonts nachladen.
- Großbuchstaben-Überschriften, gesperrter Text, Bold statt Semibold.
- Abgeschnittene Beschriftungen mit Auslassungspunkten (auch `TextFormatFlags.EndEllipsis` in WinForms).

## Texte

Texte in Oberflächen, Dokumentation, Commits und Pull Requests folgen [guidelines/writing.md](guidelines/writing.md). Die wichtigsten Punkte:

- Kurz, konkret, natürlich. Beschriftungen ein bis drei Wörter, Hinweise ein Satz.
- Keine Gedankenstriche als Satzzeichen (weder Halbgeviert- noch Geviertstrich). Punkt oder Komma verwenden.
- Keine dekorativen Doppel-Chevrons, doppelten Größer-als-Zeichen oder Pfeile.
- Keine drei Punkte, weder als Ladeanzeige noch zum Abkürzen.
- Keine Floskeln wie `nahtlos`, `mühelos`, `Tauche ein`, `Willkommen bei`.
- Keine wiederholten Hinweise und keine künstlichen Überschriften mit Doppelpunkt und Untertitel.
- Sonderzeichen nur mit Funktion: Bindestrich in Wörtern, Doppelpunkt, Schrägstrich in Pfaden, `+` in Tastenkürzeln.

## Datenschutz

Keine privaten Namen, Anschriften, Telefonnummern, privaten E-Mail-Adressen, Gerätekennungen, Seriennummern oder andere personenbezogenen Daten in Code, Beispiele, Screenshots oder Dokumentation aufnehmen. Beispieldaten sind erfunden und neutral (`Controller A`, `Standardprofil`).

## Marke und Produkte

- `C3yPTaX` ist die Marke, `C3-Name` ist ein Produkt. Fenstertitel zeigen den Produktnamen.
- Das Design-System bleibt produktneutral. Produktspezifische Farben, Texte oder Komponenten gehören ins jeweilige Produkt.

## Wenn du dieses Repository bearbeitest

- `assets/originals/` niemals verändern. Neue Originale hinzufügen und `SHA256SUMS` ergänzen.
- Designwerte nur in `tokens/tokens.json` ändern, Abweichungen für Windows-Programme unter `desktop`, danach `python scripts/build-tokens.py`. Die generierten Dateien nicht von Hand bearbeiten.
- Grafiken nur über die Skripte erzeugen: `build-assets.py`, `build-wallpapers.py`, `build-product-icon.py`. Die Formen stehen in `scripts/marke.py`.
- Vor jedem Commit `python scripts/check.py` ausführen. Es muss ohne Fehler durchlaufen.
- Keine doppelte Dokumentation: Werte stehen in den Tokens, Regeln in DESIGN.md und `components/`, Aufrufe in `ui/winforms.md` und `ui/web.md`, Übernahme in `guidelines/adoption.md`.
- Neue Bausteine entstehen für Web und Windows, mit denselben Namen für Symbole und Zustände. Dazu gehören die Regel in `components/`, der Eintrag in der Referenz und ein Beispiel in Vorschau und Demo. `check.py` meldet fehlende Einträge.
- `VERSION` erhöhen, sobald sich etwas ändert, das Projekte übernehmen. Umbenennungen und entfernte Schlüssel sind eine neue Hauptversion.
- Änderungen an Farben oder Kontrasten in `scripts/check.py` mit abdecken, wenn neue Farbkombinationen entstehen.

## Abnahme einer Oberfläche

Bevor du eine Oberfläche als fertig meldest, startest du sie und siehst sie dir an. Wie das auch ohne Bildschirm und Systemeinstellungen geht, steht in [ui/winforms.md](ui/winforms.md), Abschnitt Ansehen und prüfen. Dann prüfst du:

- [ ] Das richtige Profil ist verwendet, Web oder Desktop.
- [ ] `python scripts/install.py <projekt>/c3 --pruefen` meldet nichts.
- [ ] Alle Farben, Abstände, Radien und Dauern stammen aus den Tokens. Die Suche nach `#` mit sechs Stellen und `FromArgb` im eigenen Code findet nichts.
- [ ] Pro Bereich höchstens eine primäre Aktion.
- [ ] Hover, Fokus, deaktiviert, Laden und Fehler sind umgesetzt.
- [ ] Bedienung per Tastatur funktioniert.
- [ ] Keine abgeschnittenen Texte, auch bei 150 Prozent Skalierung.
- [ ] Texte erfüllen die Sprachregeln.
- [ ] Animationen sind kurz, weich und bei reduzierter Bewegung abgeschaltet.
- [ ] Lesbar auch bei reduzierter Transparenz.
- [ ] Im Web am Handy bedienbar, nichts läuft seitlich über.
- [ ] Programmicon gesetzt, kein Ordnersymbol.
- [ ] Keine personenbezogenen Daten.
