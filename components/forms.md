# Formulare

## Aufbau eines Feldes

```
Beschriftung            label, text.secondary
[ Eingabefeld        ]  size.control.md
Hilfetext oder Fehler   caption
```

- Beschriftung immer über dem Feld, linksbündig, 6 px Abstand.
- Felder untereinander im Web mit 16 px, am Desktop mit 12 px Abstand. Zusammengehörige Gruppen mit 24 px und optional einer Überschrift `heading`.
- Platzhaltertext ist ein Beispiel, keine Beschriftung (`Zum Beispiel Turnier`).
- Pflichtfelder werden nicht markiert, optionale Felder bekommen den Zusatz `optional` in der Beschriftung.

## Eingabefeld

| Eigenschaft | Wert |
| --- | --- |
| Höhe | `size.control.md`: Web 40 px, Desktop 32 px |
| Fläche | `glass.field`, ohne Glas `surface.input` |
| Rahmen | 1 px `border.control` |
| Radius | `sm` |
| Text | `body`, `text.primary`. Auf Touch-Geräten 16 px, sonst vergrößert iOS die Seite |
| Platzhalter | `text.muted` |
| Innenabstand | 12 px, mit Symbol links 34 px |

| Zustand | Darstellung |
| --- | --- |
| Hover | Rahmen `text.muted` |
| Fokus | Rahmen wächst von 1 auf 2 px in `accent.default`, der Innenabstand gibt den Pixel zurück. Kein Ring aus Rahmen und Schatten, sonst fransen die Rundungen aus |
| Fehler | Rahmen `status.danger`, Meldung mit Fehlersymbol darunter |
| Deaktiviert | Fläche `surface.disabled`, Rahmen `border.subtle`, Text `text.disabled` |
| Nur lesen | Wie normal, aber ohne Rahmen. Text bleibt kopierbar |

Validierung erst beim Verlassen des Feldes oder beim Absenden, nicht bei jedem Tastendruck. Sobald der Fehler behoben ist, verschwindet die Meldung sofort.

## Suche

- Am Desktop ein rundes Feld, 200 bis 240 px breit, immer offen.
- Im Web in Werkzeugleisten ein runder Symbol-Button (40 px), der beim Fokus auf 240 px aufgeht. Mit Inhalt bleibt sie offen, leer geht sie beim Verlassen zu.
- Es ist immer ein echtes Eingabefeld mit Bezeichnung, auch geschlossen. Tab öffnet es.
- Escape leert zuerst, dann schließt es.
- Ist die Suche der Hauptzweck der Seite, steht sie offen als normales Eingabefeld.

## Dropdown

- Gleiche Maße wie das Eingabefeld, rechts ein Chevron in `text.muted`.
- Die Liste ist ein Popover: Fläche `glass.float` mit Lichtkante, Radius `md`, Schatten `md`, 4 px Innenabstand, 4 px unter dem Feld.
- Einträge in `size.row.compact` (Web 36 px, Desktop 28 px), Radius `sm`, Hover `glass.line`, gewählter Eintrag in `accent.text`.
- Tastatur: Pfeiltasten wechseln, Enter wählt, Escape schließt und gibt den Fokus zurück.
- Bewegung: wächst aus dem Feld, `slow` mit `liquid`. Schließen `fast` mit `exit`. Chevron dreht 180 Grad.
- Ab etwa zehn Einträgen bekommt die Liste ein Suchfeld. Es steht oben in der Liste und bleibt beim Scrollen stehen, die Liste ist höchstens 320 px hoch. Passt nichts zur Suche, steht dort `Nichts gefunden`.

### Mehrere Werte

Nur im Web, als `c3-select--multi`. Windows-Programme haben dafür derzeit keinen Baustein.

- Jeder Eintrag hat links ein Kästchen 16 px wie eine Checkbox. Ein Klick wählt an oder ab, die Liste bleibt offen.
- Der Knopf fasst die Wahl zusammen: nichts gewählt (`Kein Server`), alles gewählt (`Alle Server`), bis zu zwei Namen, sonst die Anzahl (`3 von 12 Servern`).
- Mit Suchfeld gibt es darunter `Alle` und `Keine`. Beide wirken nur auf die Einträge, die die Suche gerade zeigt, gesperrte bleiben, wie sie sind.
- Gruppen haben eine Überschrift in `caption` und `text.muted`. Eine Gruppe ohne Treffer verschwindet mit ihrer Überschrift.
- Tastatur: Der Fokus beginnt im Suchfeld. Tab führt weiter zu `Alle`, `Keine` und in die Liste, Pfeil nach unten direkt in die Liste, Pfeil nach oben vom ersten Eintrag zurück in die Suche. Leertaste oder Enter schaltet den Eintrag um, Escape schließt und gibt den Fokus an den Knopf zurück.
- Für bis zu fünf Möglichkeiten sind sichtbare Checkboxen besser.

## Checkbox und Radio

| Eigenschaft | Wert |
| --- | --- |
| Größe | Web 20 x 20 px, Desktop 18 x 18 px |
| Radius | `xs`, Radio rund |
| Rahmen | `border.control`, beim Hover `text.muted` |
| Aktiv | Fläche `accent.default`, Haken in `text.onAccent` |
| Abstand zur Beschriftung | 8 px |

Die Beschriftung ist klickbar. Der Haken zeichnet sich in `fast` mit `enter`. Checkboxen für unabhängige Optionen, Radios für genau eine Wahl aus wenigen sichtbaren Optionen.

## Schalter

- Web 44 x 26 px, Desktop 36 x 20 px, rund. Spur `surface.controlHover`, aktiv `accent.default`. Knopf 3 px kleiner als die Spur auf jeder Seite, aktiv in `text.onAccent`.
- Für Einstellungen, die sofort wirken. Wenn erst gespeichert werden muss, ist eine Checkbox richtig.
- Die Beschriftung nennt den eingeschalteten Zustand. In Einstellungszeilen steht sie links und der Schalter rechts am Rand, ein einzelner Schalter hat sie rechts neben sich.
- Bewegung: Der Knopf streckt sich unterwegs und wird flacher, siehe [motion.md](../guidelines/motion.md).

## Zahlenfeld

- Eingabefeld, rechts Minus und Plus als Symbole mit 24 px Fläche. Am Ende des Bereichs wird das jeweilige Symbol `text.disabled`.
- Pfeiltasten und Mausrad ändern den Wert, gehaltene Symbole laufen weiter. Eigene Eingaben werden beim Verlassen auf den erlaubten Bereich gebracht.
- Die Einheit steht in der Beschriftung (`Verzögerung in ms`), unter Windows wahlweise mit `Unit` im Feld.
- Die Schrittweite bestimmt die Nachkommastellen: Bei 0,1 steht immer eine Stelle (`1.0`), bei 0,05 zwei. Aus 0,1 und 0,2 wird 0,3, ohne Rundungsfehler.
- Im Web mit Minimum zählen ganze Schritte ab dort: Liegt der Wert zwischen zwei Schritten, führt Plus oder Minus zum nächsten Schritt, und der letzte erlaubte Schritt liegt beim Maximum oder knapp darunter (Minimum 0, Maximum 12, Schritt 5: bei 10 ist Schluss). Ohne Minimum zählt das Feld vom aktuellen Wert aus (120 plus 50 ergibt 170), ohne Schrittweite um 1. Unter Windows zählt das Feld immer vom aktuellen Wert aus: 0,83 plus 0,1 ergibt 0,93.
- Am Ende des Bereichs ändert sich nichts, dann wird auch nichts gemeldet. Setzt das Programm den Wert oder sperrt es das Feld, folgen Plus und Minus von selbst.
- Jeder Schritt meldet die Änderung sofort, eine eigene Eingabe beim Verlassen. Im Web `step="0.1"` am Feld, unter Windows `C3Number` mit `Step` und `Decimals`.

## Verdecktes Feld

Für Passwort und Key. Im Web `c3-secret`, unter Windows `C3Field` mit `Secret`.

- Eingabefeld mit einem Auge rechts, Fläche 32 px, am Desktop 24 px. Das Symbol ist `eye`, bei sichtbarem Wert `eye-off`.
- Der Wert ist beim Öffnen immer verdeckt, in einem Dialog bei jedem Öffnen wieder. Das Auge zeigt ihn, bis man es wieder drückt. Die Bezeichnung nennt, was der Knopf tut: `Anzeigen` oder `Verbergen`.
- Das Auge ist per Tab erreichbar, Enter und Leertaste schalten um. Der Fokus bleibt auf dem Auge.
- Keine Rechtschreibprüfung und keine Großschreibung von selbst. Der Wert erscheint nie in Meldungen, Protokollen oder Tooltips.

## Auswahlkarte

Für eine Wahl aus wenigen Möglichkeiten, die Bild, Erklärung oder Status brauchen: Spiel, Server, Eingabeweg, Tarif. Reicht ein Wort, ist Radio oder segmentierte Auswahl richtig. Im Web `c3-choice`, unter Windows `C3Choice`.

| Eigenschaft | Wert |
| --- | --- |
| Fläche | `glass.field`, Rahmen 1 px `glass.line`, Radius `md` |
| Maße | Mindestens 64 px hoch, am Desktop 52 px. Innenabstand 12 px oben und unten, 16 px seitlich |
| Inhalt | Symbol 20 px oder Bild 40 px links, Titel `label`, Untertitel `caption` in `text.muted`, Status als Badge, rechts die Marke |
| Kachel | Bild oben über die ganze Breite im Verhältnis 16 zu 9, darunter Titel und Untertitel |
| Hover | Rahmen `border.control` |
| Gewählt | Fläche `glass.active`, Rahmen `accent.default` rundum, bei der Kachel auch über dem Bild. Symbol `accent.text`, Untertitel `text.secondary`, Marke gefüllt mit Punkt |
| Gesperrt | Titel `text.disabled`, Symbol blass, statt des Untertitels steht der Grund mit dem Symbol `lock` |
| Fokus | 2 px Ring `border.focus` um die ganze Karte |

- Als Gruppe verhält sie sich wie Radios: Tab führt zur gewählten Karte, Pfeiltasten wechseln und wählen, gesperrte werden übersprungen.
- Als Link oder Button löst die Karte sofort etwas aus. Die Marke entfällt bei Links, gewählt ist dann die Karte der aktuellen Seite.
- Eine gesperrte Karte nennt immer ihren Grund in einem kurzen Satz (`Im Tarif nicht enthalten`). Der Grund gehört für Sprachausgaben zur Beschreibung der Karte.
- Gewählt ist nie nur Farbe: Die Marke oder der Rahmen zeigt es zusätzlich. Mit erzwungenen Farben (Kontrastdesign) hat jede Karte einen Rahmen von 1 px, die gewählte einen von 3 px in der Auswahlfarbe des Systems.
- Lange Wörter in Titel, Status und Grund brechen um, nichts ragt über die Karte.
- Karten einer Gruppe sind gleich aufgebaut. Im Raster und in Listen unter 380 px Breite rückt der Status unter den Text.
- Unter Windows gibt es keine Kachel mit Bild oben. Der Status steht dort als eigene Zeile mit Punkt statt als Badge, `Badge` steht hinter dem Titel.

## Regler

- Für Werte, die man nach Gefühl einstellt. Zählt der genaue Wert, ist ein Zahlenfeld richtig.
- Spur 4 px in `surface.controlHover`, gefüllter Teil `accent.default`, Knopf 14 px in `text.primary`, unter dem Mauszeiger 16 px.
- Der aktuelle Wert steht rechts über dem Regler in `label`.
- Ein Klick auf die Spur lässt den Knopf in `normal` mit `liquid` hingleiten. Beim Ziehen folgt er sofort.

## Segmentierte Auswahl

Für zwei bis vier gleichwertige Ansichten oder Zeiträume. Fläche `glass.field`, Radius `full`, aktives Segment `surface.controlHover`. Die Markierung gleitet wie bei Tabs. Tabs sind in Cyan getönt, weil sie navigieren, Segmente bleiben neutral.
