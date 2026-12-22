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

Bewegung: Abdunklung blendet in `slow` ein. Der Dialog blendet in `fast` ein, damit sein Text nicht mit dem Hintergrund verschwimmt, wächst dabei von 0,97 auf 1 und rückt 8 px nach oben, `slow` mit `enter`. Schließen in `fast` mit `exit`. Am Desktop entfällt das Wachsen.
