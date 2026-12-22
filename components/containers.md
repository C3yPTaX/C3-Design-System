# Karten, Panels und Dialoge

## Karte

| Eigenschaft | Wert |
| --- | --- |
| Fläche | `glass.panel` ohne Unschärfe, ohne Glas `surface.card` |
| Rahmen | 1 px `glass.edgeLow`, oben `glass.edge`, ohne Glas `border.subtle` |
| Radius | `lg` |
| Innenabstand | `space.card`: Web 24 px, am Handy 20 px, Desktop 16 px |
| Abstand zwischen Karten | `space.gap`: Web 16 px, Desktop 12 px |
| Schatten | keiner |

Kopfzeile: Titel `heading` links, optionale Aktion (Ghost-Button klein) rechts, 16 px Abstand zum Inhalt. Untertitel in `small` und `text.muted` direkt unter dem Titel.

**Interaktive Karte** (die ganze Karte ist klickbar): Beim Hover hebt sie sich um 2 px, Schatten `md`. Dauer `normal` mit `enter`. Nicht klickbare Karten zeigen beim Hover nur den Lichtpunkt.

Karten werden nicht verschachtelt. Innerhalb einer Karte gliedern Trennlinien (`glass.line`), Abstände oder vertiefte Flächen in `glass.field` mit Radius `sm`.

## Panel

Ein Panel ist ein fester Bereich des Fensters wie Seitenleiste, Eigenschaftenleiste oder Statusleiste. Mit Glas schwebt es mit `space.page` Abstand zum Rand und sieht aus wie eine Karte. Ohne Glas bleibt die Form gleich, die Fläche ist dann `surface.card` mit Rahmen in `border.subtle`.

## Scrollender Bereich

Für Inhalt, der in einem festen Teil des Fensters länger werden kann als der Platz. Im Web `c3-scroll`, unter Windows `C3Scroll`.

- Die Bildlaufleiste ist dünn, in `border.strong` ohne eigene Spur. Am Desktop 4 px, unter dem Mauszeiger breiter.
- Wo weiterer Inhalt liegt, läuft der Rand über 24 px weich aus. Ganz oben ist der obere Rand hart, ganz unten der untere. Der Wechsel dauert `normal`.
- Gibt es etwas zu scrollen, ist der Bereich per Tab erreichbar und mit Pfeiltasten, Bild auf und ab, Pos1 und Ende bedienbar. Passt alles hinein, hält Tab dort nicht an.
- Der Bereich hat eine Bezeichnung, die sagt, was darin steht.
- Scrollen wird nicht animiert. Bereiche werden nicht ineinander geschachtelt.

## Dialog

| Eigenschaft | Wert |
| --- | --- |
| Breite | 400 bis 560 px, Standard 460 px |
| Fläche | `surface.popover` mit Lichtkante. Kein Glas, dahinter liegt nur die Abdunklung |
| Rahmen | Lichtkante, ohne Glas 1 px `border.default` |
| Radius | `xl` |
| Schatten | `lg` |
| Abdunklung | `bg.overlay` |
| Kopf | Titel `heading`, optional Untertitel `small`. Schließen-Symbol rechts oben, nicht bei Rückfragen |
| Inhalt | 20 px oben und unten, `space.card` seitlich, Felder mit Abstand wie im Formular |
| Fuß | Buttons rechtsbündig mit 8 px Abstand, Hauptaktion ganz rechts |

Verhalten:

- Fokus springt beim Öffnen in das erste Feld oder auf die sichere Aktion. Tab bleibt im Dialog. Beim Schließen kehrt der Fokus zum Auslöser zurück.
- Escape und Klick auf die Abdunklung schließen, außer bei ungespeicherten Eingaben.
- Bestätigungsdialoge für destruktive Aktionen: Titel als Frage (`Profil löschen?`), ein Satz zu den Folgen, Buttons `Abbrechen` und die konkrete Aktion (`Löschen`) als destruktiver Button.
- Keine Dialoge für reine Erfolgsmeldungen. Dafür gibt es Toasts.
- Drei Aktionen sind die Ausnahme: Die dritte (`Verwerfen`) steht links als Ghost-Button, getrennt von `Abbrechen` und der Hauptaktion rechts. Mehr als drei gibt es nicht.
- Eigene Formulare im Dialog: Enter in einem Feld löst die Hauptaktion aus. Schlägt die Prüfung fehl, bleibt der Dialog offen und das Feld zeigt den Fehler.
- Den Fokus bekommt nie die destruktive Aktion.

### Rückfrage mit ablaufender Zeit

Für Vorgänge, die ohne Antwort von selbst weiterlaufen: Neustart, Herunterfahren, Abmelden. Im Web `C3.confirm` mit `seconds`, unter Windows `C3Dialog.Countdown`.

- Unter dem Text steht der Rest in `label` (`Noch 42 s`), darunter ein 4 px hoher Balken in `accent.default`, der gleichmäßig leer läuft. Unter Windows steht die Restzeit nur im Text, ohne Balken.
- Der Text sagt, was nach Ablauf geschieht. Das Ergebnis unterscheidet bestätigt, abgebrochen und abgelaufen.
- Gemessen wird an der Uhr. Ein verdecktes oder gedrosseltes Fenster läuft nicht nach.
- Der Balken bleibt bei reduzierter Bewegung, weil er Zeit anzeigt. Im sparsamen Betrieb rückt er einmal je Sekunde.

Bewegung: Abdunklung blendet in `slow` ein. Der Dialog blendet in `fast` ein, damit sein Text nicht mit dem Hintergrund verschwimmt, wächst dabei von 0,97 auf 1 und rückt 8 px nach oben, `slow` mit `enter`. Schließen in `fast` mit `exit`. Am Desktop entfällt das Wachsen.
