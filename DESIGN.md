# C3yPTaX Designsprache

Dunkel, ruhig, präzise. Glas über weichem Licht, mit Cyan als einzigem Akzent.

Dieses Dokument beschreibt die verbindlichen Regeln. Die konkreten Werte stehen ausschließlich in [`tokens/tokens.json`](tokens/tokens.json). Wenn hier ein Wert genannt wird, dient er der Orientierung und gilt für das Web, sofern nichts anderes dabeisteht. Bei Abweichungen gilt die Token-Datei.

## 1. Haltung

**Das Logo darf auffallen. Die Oberfläche hält sich zurück.**

Die Markengrafiken von C3yPTaX sind bewusst futuristisch: Chip-Rahmen, Leuchtkonturen, Schaltkreislinien. Die Benutzeroberflächen übernehmen davon nur die Farbwelt und die Präzision, nicht die Effekte. Vorbild sind die aktuellen Oberflächen von Apple: durchscheinende Flächen, runde Formen, fließende Bewegung.

| Wir wollen | Wir vermeiden |
| --- | --- |
| Nahezu schwarzer Hintergrund mit ruhenden Lichtfeldern, darüber Glas | Neonflächen, Verläufe auf Karten und Buttons |
| Cyan gezielt für Hauptaktion, Fokus und Auswahl | Dauerhaftes Leuchten, Glow um Karten |
| Klare Raster und großzügige Abstände | HUD-Elemente, Fadenkreuze, Scanlinien in Formularen |
| Leise Kanten, maßvolle Radien, runde Buttons | Harte Kontraste zwischen allen Flächen |
| Fließende Formwechsel, die weich auslaufen | Bounce, große Zooms, Endlosanimationen ohne Grund |
| Kurze, vollständige Texte | Abgeschnittene Beschriftungen, Floskeln |

Ein guter Test: Ein Screenshot der Anwendung sollte auch ohne Logo seriös wirken und mit Logo sofort als C3yPTaX erkennbar sein.

### Web und Desktop

Ein Design-System, zwei Profile. Farben, Status, Schriftfamilie, Symbole, Sprache und Dauern sind gleich. Auch Form und Material sind gleich: Glas über Lichtfeldern, runde Buttons, dieselben Radien. Größe und Dichte richten sich danach, wo die Oberfläche läuft.

| | Web | Desktop |
| --- | --- | --- |
| Gilt für | Alles im Browser, auch am Handy | Programme in einem Windows-Fenster, egal ob WinForms, WPF oder WebView |
| Bedienung | Maus und Finger | Maus und Tastatur, viele Werte auf einen Blick |
| Maße | Großzügig | Kompakt: 32 px statt 40 px hohe Buttons, engere Abstände |
| Navigation | Schwebende Seitenleiste, am Handy unten | Native Titelleiste, darunter Tabs mit Linie oder eine schwebende Seitenleiste |
| Suche | Klappt aus einem Symbol auf | Immer offen |
| Menüs | Wachsen aus dem Auslöser | Erscheinen in voller Größe |

Die Abweichungen stehen in `tokens.json` unter `desktop`. Fehlt dort ein Wert, gilt der Grundwert. Profile werden nicht gemischt: Ein Fenster nutzt genau eines.

## 2. Marke

`C3yPTaX` ist die übergeordnete Entwicklermarke. Produkte sind einzelne Anwendungen unter dieser Marke. Das Design-System gilt für alle Produkte gleichermaßen und enthält nichts Produktspezifisches.

Logos, Icons und Wallpaper sowie ihre Verwendung: [guidelines/branding.md](guidelines/branding.md).

## 3. Farbe

Alle Farben wurden aus den Originalgrafiken gemessen und für Bildschirmoberflächen abgestimmt.

### Herleitung

| In den Grafiken gemessen | Wert | Verwendung im UI |
| --- | --- | --- |
| Hintergrund der Grafiken | `#01070C` | Basis für `bg.canvas`, leicht aufgehellt auf `#0A0D10` |
| Leuchtendes Cyan der Konturen | `#07FCFD` | Zu kräftig für Flächen. Abgeleitet: `accent.default` `#19D4DC` |
| Türkis der Schaltkreise | `#06D0C4` | Abgeleitet: `secondary.default` `#1FC7B6` |
| Grüner Kern | `#48F762` | Abgeleitet: `status.success` `#3FD97A` |
| Helle Lichtkante | `#D5FDFE` | Inspiration für den leicht kühlen Ton von `text.primary` |

Die neutralen Grautöne sind leicht in Richtung des kühlen Blauschwarz der Marke verschoben.

### Rollen

| Rolle | Token | Wert | Wofür |
| --- | --- | --- | --- |
| Haupthintergrund | `color.bg.canvas` | `#0A0D10` | Fensterhintergrund |
| Nebenhintergrund | `color.bg.subtle` | `#0E1215` | Selbst gezeichnete Titel- und Statusleisten |
| Karte, deckend | `color.surface.card` | `#14181D` | Ersatz für `glass.panel` |
| Eingabe, deckend | `color.surface.input` | `#1A1F25` | Ersatz für `glass.field` |
| Popover, deckend | `color.surface.popover` | `#1C2127` | Dialoge, Tooltips, Ersatz für `glass.float` |
| Glasfläche | `color.glass.panel` | `#14181DA3` | Karten, Seitenleiste |
| Glas schwebend | `color.glass.float` | `#1C2127EB` | Menüs, Toasts, untere Leiste |
| Glas vertieft | `color.glass.field` | `#0A0D108C` | Eingabefelder, Spur von Tabs |
| Bedienelement | `color.surface.control` | `#20262D` | Sekundäre Buttons |
| Trennlinie | `color.border.subtle` | `#232A31` | Tabellenzeilen, Trenner |
| Rahmen | `color.border.default` | `#2E363F` | Karten, Dialoge |
| Rahmen Eingabe | `color.border.control` | `#4B5661` | Eingabefelder, Checkboxen |
| Text | `color.text.primary` | `#E6EBEF` | Überschriften, Fließtext |
| Text zweiter Ordnung | `color.text.secondary` | `#A8B2BC` | Beschriftungen, Tabellenwerte |
| Gedämpft | `color.text.muted` | `#8A949E` | Hilfetexte, Platzhalter |
| Deaktiviert | `color.text.disabled` | `#5E6670` | Deaktivierte Elemente |
| Akzent | `color.accent.default` | `#19D4DC` | Hauptaktion, Fokus, aktive Auswahl |
| Akzent Hover | `color.accent.hover` | `#4DE2E8` | Hover, Fokusring, Links |
| Akzent auf Glas | `color.glass.active` | `#19D4DC29` | Aktive Navigation, aktiver Tab, ausgewählte Zeile |
| Akzent Hintergrund | `color.accent.subtle` | `#0E2A2E` | Info-Hinweise. Ohne Glas auch die aktive Auswahl |
| Erfolg | `color.status.success` | `#3FD97A` | Verbunden, gespeichert |
| Warnung | `color.status.warning` | `#F5A524` | Achtung, Update nötig |
| Fehler | `color.status.danger` | `#FF6B70` | Fehlertext und Symbole |
| Destruktiv | `color.status.dangerSolid` | `#C8373E` | Fläche von Lösch-Buttons |

Die Farben unter `color.brand` sind **nur für Logo, Splash und Marketing**. Sie kommen in normalen Bedienelementen nicht vor.

### Regeln

1. **Sparsam.** Pro Ansicht gibt es höchstens eine gefüllte Cyan-Fläche: die Hauptaktion. Alles andere nutzt Cyan nur als Linie, Text oder Symbol.
2. **Grün ist Status.** Grün bedeutet Erfolg oder Verbindung und wird nie als Dekoration oder zweiter Akzent verwendet.
3. **Flächen staffeln sich nach Höhe.** Je weiter vorne eine Fläche liegt, desto heller und dichter ist sie: Hintergrund, Karte, Menü. Eingabefelder sind vertieft und dunkler als ihre Karte.
4. **Status nie nur über Farbe.** Immer Text oder Symbol dazu.
5. **Kontraste:** Text mindestens 4,5:1, Bedienelemente und Fokusring mindestens 3:1. `scripts/check.py` prüft das für alle festgelegten Kombinationen, auch für Text auf Glas über der hellsten Stelle der Lichtfelder.
6. **Keine Farbwerte im Code.** Projekte lesen Farben aus den Token-Dateien.

### Glas

Eine Glasfläche besteht aus vier Teilen, alle aus den Tokens:

1. **Fläche** in `glass.panel` oder `glass.float`.
2. **Unschärfe** mit `glass.blur` und `glass.saturate`, nur bei schwebendem Glas. Karten brauchen keine, die Lichtfelder dahinter sind schon weich.
3. **Kante** von 1 px, umlaufend in `glass.edgeLow`, oben in `glass.edge`. Sie ersetzt den Rahmen.
4. **Lichtpunkt** in `glass.sheen`, der dem Mauszeiger folgt. Nur auf Karten, Radius 120 px, kaum wahrnehmbar.

Regeln:

- Hinter dem Glas liegen genau einmal pro Fenster drei ruhende Lichtfelder (`color.light`). Sie bewegen sich nicht und liegen nie auf Karten. Man soll sie erst beim zweiten Hinsehen bemerken.
- Der Hintergrund hat keine sichtbaren Kanten, Ringe oder Streifen. Dafür werden alle drei Felder zusammen berechnet, mit einer Kurve ohne Knick und feinem Rauschen vor dem Runden. Einfache CSS-Verläufe reichen nicht, der Browser rundet jeden einzeln. Fertig umgesetzt in `c3-ui.js` und `C3Window`, nie selbst nachbauen.
- Zusammengehörige Werte stehen in einer Karte mit Trennlinien, nicht in einer Reihe gleicher Karten.
- Glas liegt nicht auf Glas. In einer Karte gliedern Linien in `glass.line` und vertiefte Flächen in `glass.field`. Nur Schwebendes wie Menüs und Dialoge darf darüber.
- Ohne Transparenz (Systemeinstellung, alte Browser) treten die deckenden Farben aus `surface` an die Stelle. Kanten und Linien werden dann `border.subtle`, der Dialog bekommt einen Rahmen in `border.default`. `c3.css` erledigt das selbst, WinForms liest die Einstellung beim Start und lässt zusätzlich die Lichtfelder weg.

## 4. Typografie

Systemschriften statt Webfonts: Segoe UI unter Windows, SF Pro unter macOS. Für Werte, Pfade und Logs Cascadia Mono oder Consolas. Die Schrift aus dem Logo wird in der Oberfläche nie nachgebaut, der Schriftzug erscheint nur als Bild.

| Stil | Web | Desktop | Gewicht | Verwendung |
| --- | --- | --- | --- | --- |
| `display` | 28 px | 20 px | Semibold | Seitentitel, einmal pro Ansicht |
| `title` | 20 px | 20 px | Semibold | Anmeldung, Titel in kleinen Fenstern, Kennzahlen im Web |
| `heading` | 16 px | 16 px | Semibold | Karten- und Dialogtitel, Kennzahlen am Desktop |
| `label` | 13 px | 13 px | Semibold | Feldbeschriftungen, Buttons, Tabs |
| `body` | 14 px | 13 px | Regular | Fließtext, Tabellen, Eingaben |
| `small` | 13 px | 12 px | Regular | Hilfetexte, Metadaten, Badges |
| `caption` | 12 px | 12 px | Regular | Zeitstempel, Spaltenköpfe |
| `code` | 13 px | 13 px | Regular, Monospace | Pfade, Werte |

Regeln:

- Kennzahlen sind immer kleiner als der Seitentitel. Sie ordnen sich unter, auch wenn sie wichtig sind.
- Nur zwei Gewichte: Regular und Semibold. Kein Bold, kein Light.
- Keine Großbuchstaben-Überschriften und kein gesperrter Text.
- Satzanfang groß, sonst normale Rechtschreibung. Keine Title Case Überschriften.
- Zahlen in Tabellen mit gleich breiten Ziffern (`tabular-nums`) und rechtsbündig.
- Fließtext höchstens etwa 70 Zeichen breit.

## 5. Raster, Abstände und Größen

Alle Abstände folgen einem 4-Pixel-Raster (`space.1` = 4 px bis `space.12` = 48 px).

| Situation | Web | Desktop |
| --- | --- | --- |
| Symbol zu Text, Elemente in einem Button | 8 px | 8 px |
| Beschriftung zu Feld | 6 px | 6 px |
| Felder untereinander | 16 px | 12 px |
| Innenabstand von Karten und Dialogen, `space.card` | 24 px, Karten auf dem Handy 20 px | 16 px |
| Karten untereinander, `space.gap` | 16 px | 12 px |
| Seitenrand, `space.page` | 24 px, auf dem Handy 16 px | 16 px |
| Abschnitte | 32 px | 24 px |

| Element | Web | Desktop |
| --- | --- | --- |
| Button und Eingabefeld, Standard | 40 px | 32 px |
| Kompakt | 32 px | 28 px |
| Groß, für einzelne Hauptaktionen und Touch | 44 px | 40 px |
| Tabellenzeile | 44 px, kompakt 36 px | 32 px, kompakt 28 px |
| Navigationseintrag | 40 px, untere Leiste 52 px | 32 px, Tabs mit Linie 40 px |
| Titelleiste | 44 px | nativ, sonst 32 px |
| Seitenleiste | 232 px breit | 200 px breit |

Ausrichtung: Beschriftungen stehen über den Feldern und sind linksbündig. Aktionen eines Dialogs stehen rechts unten, die Hauptaktion ganz rechts. Zahlen sind rechtsbündig.

## 6. Form

| Radius | Wert | Für |
| --- | --- | --- |
| `xs` | 4 px | Checkbox, Tooltip |
| `sm` | 8 px | Eingabefelder, Hinweisboxen, Navigations- und Menüeinträge, ausgewählte Zeilen |
| `md` | 12 px | Menüs, Toasts |
| `lg` | 16 px | Karten, Seitenleiste |
| `xl` | 20 px | Dialoge |
| `control` | rund | Buttons, Tabs, Suche |
| `full` | rund | Schalter, Radio, Fortschritt, Statuspunkte |

Radien sind konzentrisch: Der innere Radius ist der äußere minus Abstand. Ein Menü mit 12 px und 4 px Innenabstand hat Einträge mit 8 px, ebenso die Seitenleiste am Desktop mit 16 px und 8 px Innenabstand.

Text steht optisch mittig: Die Mitte der Großbuchstaben liegt auf der Mitte von Button, Zeile und Symbol, nicht die Mitte der Zeilenhöhe.

Rahmen sind 1 px breit. Schatten gibt es nur für schwebende Elemente (Menüs, Toasts, Dialoge) und als Hover-Rückmeldung bei Karten. Ruhende Flächen haben keinen Schatten.

## 7. Bewegung

Bewegung erklärt, was passiert: Etwas erscheint, wechselt oder reagiert. Sie soll sich flüssig und hochwertig anfühlen, nie verspielt.

| Token | Dauer | Für |
| --- | --- | --- |
| `instant` | 80 ms | Drücken |
| `fast` | 120 ms | Hover, Fokus, Checkbox, Schließen |
| `normal` | 180 ms | Tabs, Schalter, Statuswechsel |
| `slow` | 250 ms | Dialoge, Menüs, Dropdowns, aufklappende Bereiche, Toasts |
| `glide` | 320 ms | Fließende Formwechsel: gleitende Markierungen, Suche, Button zu Fortschritt |

Bewegungswege sind klein: 2 px Anheben, 4 px Verschieben, höchstens 8 px. Was seine Form ändert, fließt mit `liquid`: Die vordere Kante geht vor, die hintere zieht nach. Nichts schwingt über. Elemente erscheinen mit `enter` (schneller Start, weiches Abbremsen) und verschwinden schneller mit `exit`. Reduzierte Bewegung entfernt Wege und Skalierung, Farbwechsel bleiben.

Alle Details, erlaubte Animationen pro Komponente und die Umsetzung in WinForms: [guidelines/motion.md](guidelines/motion.md).

## 8. Zustände

Jedes interaktive Element hat diese Zustände, in dieser Reihenfolge der Wichtigkeit:

| Zustand | Darstellung |
| --- | --- |
| Normal | Ruhig, ohne Akzent |
| Hover | Fläche eine Stufe heller oder Rahmen kräftiger, 120 ms |
| Gedrückt | Fläche dunkler, Button minimal kleiner (`scale.press`), 80 ms |
| Fokus (Tastatur) | 2 px Ring in `border.focus` mit 2 px Abstand. Nie entfernen. Eingabefelder zeigen den Fokus über ihren Rahmen, siehe [forms.md](components/forms.md) |
| Ausgewählt | Hintergrund `glass.active`, Text oder Symbol in `accent.text` |
| Deaktiviert | Fläche `surface.disabled`, Text `text.disabled`, keine Hover-Reaktion |
| Fehler | Rahmen und Meldung in `status.danger`, Meldung direkt unter dem Feld |
| Laden | Spinner im Element, Text bleibt erhalten oder wird ersetzt, Element gesperrt |

## 9. Sprache

Texte sind Teil des Designs. Kurz, natürlich, vollständig lesbar. Keine Gedankenstriche, keine dekorativen Pfeile, keine Floskeln, keine abgeschnittenen Beschriftungen. Details: [guidelines/writing.md](guidelines/writing.md).

## 10. Barrierefreiheit

- Kontraste wie unter Farbe beschrieben, automatisch geprüft.
- Alles ist per Tastatur bedienbar, die Reihenfolge folgt dem Layout.
- Fokus ist immer sichtbar.
- Buttons, Felder und Zeilen sind mindestens 32 px hoch, im Profil Desktop 28 px, in Touch-Oberflächen 44 px. Schalter, Checkboxen und Segmente sind kleiner, dafür ist ihre Beschriftung mit klickbar.
- Symbole ohne Text haben einen Tooltip und eine zugängliche Bezeichnung.
- Systemeinstellungen für reduzierte Bewegung und reduzierte Transparenz werden respektiert.
- Was Halten verlangt, geht auch mit einem Klick und einer Rückfrage.
- Skalierung bis 150 Prozent ohne abgeschnittene Texte.

## 11. Komponenten

Technologieunabhängige Spezifikationen stehen in [`components/`](components/):

- [Buttons](components/buttons.md)
- [Formulare](components/forms.md): Eingabefelder, Suche, Dropdowns, Checkboxen, Schalter
- [Container](components/containers.md): Karten, Panels, Dialoge
- [Navigation](components/navigation.md): Seitenleiste, Tabs, Menüs
- [Rückmeldung](components/feedback.md): Status, Hinweise, Toasts, Laden, Fehler
- [Daten](components/data.md): Tabellen und Listen
