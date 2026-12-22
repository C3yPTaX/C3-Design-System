# Bewegung

Ziel: die visuelle Zurückhaltung professioneller Desktop-Software mit der flüssigen Interaktion moderner Apple-Oberflächen. Die Oberfläche fühlt sich lebendig an, ohne je hektisch oder verspielt zu wirken.

Ausprobieren: [`examples/preview.html`](../examples/preview.html), Seite Bewegung.

## Prinzipien

1. **Funktion vor Wirkung.** Jede Animation beantwortet eine Frage: Woher kommt das? Was hat sich geändert? Hat mein Klick funktioniert?
2. **Kurz.** 80 bis 320 ms. Häufige Aktionen reagieren sofort, nur ihre Rückmeldung ist animiert.
3. **Fließend.** Formen gehen ineinander über, statt ausgetauscht zu werden. Schneller Start, langes weiches Auslaufen. Linear nur für Haltezeit und Drehung.
4. **Klein.** Wege von 2 bis 8 px. Skalierung höchstens von 0,97 auf 1, nur Menüs wachsen von 0,9 aus ihrem Auslöser.
5. **Leise.** Kein Bounce, kein Überschwingen, kein Pulsieren, kein dauerhaftes Leuchten.
6. **Sparsam.** Es bewegt sich immer nur das, womit gerade interagiert wird.
7. **Günstig.** Nur Deckkraft, Farbe und Transformation animieren. Ausnahmen sind absolut positionierte Markierungen, die Suche und aufklappende Bereiche.

## Tokens

| Token | Wert | Zweck |
| --- | --- | --- |
| `motion.duration.instant` | 80 ms | Drücken |
| `motion.duration.fast` | 120 ms | Hover, Fokus, Checkbox, alles Schließende |
| `motion.duration.normal` | 180 ms | Tabs, Schalter, Statuswechsel |
| `motion.duration.slow` | 250 ms | Dialoge, Menüs, Dropdowns, aufklappende Bereiche, Toasts |
| `motion.duration.glide` | 320 ms | Fließende Formwechsel. Längste erlaubte Dauer für Übergänge |
| `motion.duration.stagger` | 40 ms | Versatz zwischen Elementen, höchstens sechs Stufen |
| `motion.duration.hold` | 1200 ms | Haltezeit beim Bestätigen durch Halten |
| `motion.duration.loop` | 1400 ms | Ein Durchlauf von unbestimmtem Fortschritt und Skeleton |
| `motion.duration.spin` | 900 ms | Eine Umdrehung des Ladekreises |
| `motion.easing.standard` | `0.2, 0, 0, 1` | Zustandswechsel auf der Stelle |
| `motion.easing.enter` | `0.16, 1, 0.3, 1` | Erscheinen: schneller Start, langes weiches Auslaufen |
| `motion.easing.exit` | `0.4, 0, 1, 1` | Verschwinden: beschleunigt hinaus |
| `motion.easing.liquid` | `0.32, 0.72, 0, 1` | Fließende Formwechsel, ohne Überschwingen |
| `motion.easing.linear` | `0, 0, 1, 1` | Drehung, Halten |
| `motion.distance.lift` | 2 px | Karte beim Hover |
| `motion.distance.shift` | 4 px | Menü, Panelwechsel |
| `motion.distance.enter` | 8 px | Dialog, Toast. Größter erlaubter Weg |
| `motion.scale.press` | 0,97, Desktop 0,98 | Button beim Drücken |
| `motion.scale.enter` | 0,97 | Startgröße eines Dialogs |
| `motion.scale.menu` | 0,9, Desktop 1 | Startgröße eines Menüs |
| `motion.scale.squash` | 0,8 | Höhe des Schalterknopfs auf halbem Weg |

Erscheinen dauert länger als Verschwinden. Was geht, soll nicht im Weg stehen.

## Die sieben Interaktionen

Umgesetzt für das Web in [`ui/c3-ui.css`](../ui/c3-ui.css) und [`ui/c3-ui.js`](../ui/c3-ui.js), für Windows-Programme in [`ui/c3-winforms.cs`](../ui/c3-winforms.cs).

| Interaktion | Ablauf | Einsatz |
| --- | --- | --- |
| **Schalter** | Beim Drücken wird der Knopf breiter. Unterwegs streckt er sich und wird flacher, am Ziel ist er wieder rund. Vorderkante `normal`, Hinterkante `glide` | Jeder Schalter |
| **Halten zum Bestätigen** | Die rote Füllung läuft in `hold` linear durch. Loslassen holt sie in `normal` zurück und bricht ab. Nur ein kurzer Klick öffnet den Bestätigungsdialog | Endgültiges Löschen, das öfter vorkommt |
| **Gleitende Tabs** | Die Markierung gleitet zum neuen Tab und streckt sich dabei. Vorderkante `normal`, Hinterkante `glide`, beide `liquid` | Tabs, segmentierte Auswahl, Navigation |
| **Skeleton-Übergabe** | Skeleton und Inhalt liegen übereinander. Zeile für Zeile wird das eine unscharf und das andere scharf, `slow` mit `stagger` | Listen und Karten, die nachladen |
| **Button wird Fortschritt** | Die Fläche sinkt in `glide` zum Balken zusammen, darüber steht der Prozentwert. Am Ende wird sie wieder zum Button mit Ergebnis | Aktionen mit bekannter Dauer über 1 Sekunde |
| **Menü aus dem Auslöser** | Das Menü wächst in `slow` mit `liquid` von 0,9 aus der Mitte seines Buttons, auch wenn es nach oben klappt | Alle Menüs und Dropdowns |
| **Aufklappende Suche** | Das runde Symbol wird beim Fokus in `glide` zum Feld und geht leer wieder zu | Werkzeugleisten, wenn die Suche nicht im Mittelpunkt steht |

## Pro Komponente

| Komponente | Animation | Dauer und Kurve |
| --- | --- | --- |
| Button | Hintergrund und Rahmen wechseln die Farbe | `fast`, `standard` |
| Button gedrückt | Skalierung auf `scale.press` | `instant` |
| Karte, interaktiv | Hebt sich 2 px, Schatten `md` | `normal`, `enter` |
| Seitenwechsel | Karten blenden nacheinander ein und rücken 8 px hoch | `glide`, `enter`, Versatz `stagger` |
| Karte | Lichtpunkt unter dem Mauszeiger blendet ein | `slow`, `standard` |
| Eingabefeld | Rahmenfarbe beim Hover und Fokus | `fast` |
| Checkbox | Haken zeichnet sich, Fläche färbt sich | `fast`, `enter` |
| Schalter | Siehe oben | `normal` und `glide`, `liquid` |
| Tabs | Markierung siehe oben, Inhalt blendet ein und rückt 4 px hoch | `normal` und `glide` |
| Navigation | Markierung wie bei Tabs | `normal` und `glide`, `liquid` |
| Dropdown, Menü | Öffnen siehe oben, Schließen schneller | `slow` `liquid`, `fast` `exit` |
| Aufklappbarer Bereich | Höhe öffnet weich, Inhalt blendet ein, Chevron dreht 180 Grad | `slow`, `standard` |
| Dialog | Abdunklung blendet ein. Dialog blendet in `fast` ein, wächst von 0,97 und rückt 8 px hoch | `slow` `enter`, Schließen `fast` `exit` |
| Toast | Blendet ein und rückt 8 px hoch. Geht mit 4 px nach unten | `slow` `enter`, `fast` `exit` |
| Badge bei Statuswechsel | Farben wechseln, kurzer Einblendimpuls | `normal` und `slow` |
| Neue Tabellenzeile | Blendet ein, Hintergrund in `glass.active` klingt aus | `loop`, einmalig |
| Fortschritt bestimmt | Balken wächst gleichmäßig | `slow`, `standard` |
| Fortschritt unbestimmt | Balkenabschnitt läuft durch | `loop` |
| Tooltip | Blendet nach 400 ms Wartezeit ein | `fast` |
| Auswahlkarte | Rahmen und Fläche wechseln die Farbe, die Marke füllt sich | `fast`, `standard` und `enter` |
| Schritte | Farben der Marke wechseln, das Symbol blendet ein | `normal` |
| Scrollender Bereich | Der weiche Rand kommt und geht | `normal`, `standard` |
| Protokoll | Neue Zeilen erscheinen sofort, der Knopf zum Ende blendet ein | `normal` |
| Ablaufende Zeit | Der Balken läuft gleichmäßig leer | linear, im Takt von `slow` |

Nicht animiert werden: Texteingaben, Scrollen im Web, Fenster schließen, Fehler beim Speichern (sofort zeigen), wiederholte Tastaturbedienung.

## Reduzierte Bewegung

Wenn das System reduzierte Bewegung verlangt:

- Wege werden 0 px, Skalierung bleibt 1.
- Gleitende Markierungen und Schalter springen ans Ziel, Suche und Fortschritt wechseln sofort die Form.
- Die Füllung beim Halten bleibt, weil sie die Haltezeit anzeigt.
- Farb- und Deckkraftwechsel bleiben, weil sie Zustände erklären und keine Bewegung erzeugen.
- Skeleton schimmert nicht, unbestimmter Fortschritt läuft nicht, sondern wird als ruhiger Balken gezeigt.
- Der Ladekreis dreht sich halb so schnell.
- Windows-Programme lassen auch Farb- und Deckkraftwechsel weg. So verhält sich Windows selbst.

- Der Balken der ablaufenden Zeit bleibt, weil er Zeit anzeigt.

In CSS erledigt `tokens/c3.css` den größten Teil automatisch über `prefers-reduced-motion`. Für WinForms siehe [platforms.md](platforms.md).

## Sparsamer Betrieb

Reduzierte Bewegung ist ein Wunsch des Nutzers, sparsamer Betrieb ein Zustand des Programms: Etwas anderes braucht jedes Bild, zum Beispiel ein laufendes Spiel, oder das Fenster ist gar nicht zu sehen.

- Endlosanimationen stehen: Ladekreis, Skeleton, unbestimmter Fortschritt.
- Der Lichtpunkt der Karten ist aus, Mausbewegungen lösen nichts aus.
- Übergänge nach einer Bedienung bleiben im Web, weil sie kurz sind und von selbst enden. Windows-Programme lassen auch kurze Übergänge weg, der Ladekreis rückt dort einmal pro Sekunde weiter.
- Anzeigen, die sich von selbst ändern, zeichnen höchstens einmal je Sekunde.
- Verdeckt oder minimiert gilt das von selbst.

Im Web schaltet `C3.quiet(true)` um, die Klasse `c3-quiet` steht dann am `html`-Element. Unter Windows `Motion.Quiet`.

## Umsetzung

**HTML und CSS:** `transition` und `@keyframes` mit den CSS-Variablen. Keine Animationsbibliotheken. Referenz: [`ui/c3-ui.css`](../ui/c3-ui.css).

**WinForms:** Eigengezeichnete Controls mit gemeinsamem Bildtakt, ganze Seiten und Dialoge als Bild. Echte Controls werden nie verschoben oder skaliert. Referenz: [`ui/c3-winforms.cs`](../ui/c3-winforms.cs), Regeln in [platforms.md](platforms.md).

**Andere Frameworks:** Die Tokens auf die eingebauten Mittel abbilden (WPF Storyboards, Qt `QPropertyAnimation`, SwiftUI `.animation`). Die Kurven sind kubische Bézierkurven und lassen sich überall direkt eintragen.
