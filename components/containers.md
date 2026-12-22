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
- Im Web wird Scrollen nicht animiert, unter Windows gleiten Rad und Tasten in `slow`. Bereiche werden nicht ineinander geschachtelt.
- Unter Windows endet der Bereich mit harter Kante, dort zeigt nur der Balken, dass es weitergeht.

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

- Fokus springt beim Öffnen in das erste Feld oder auf die sichere Aktion. Tab bleibt im Dialog, die Seite dahinter ruht und ist auch für Sprachausgaben nicht da. Beim Schließen kehrt der Fokus zum Auslöser zurück. Gibt es den Auslöser nicht mehr oder ist ein anderer Dialog noch offen, bleibt der Fokus im obersten Dialog, nie auf der Seite dahinter.
- Ist der Inhalt höher als das Fenster, scrollt nur der Inhalt, als scrollender Bereich mit weichem Rand von 24 px und per Tastatur erreichbar. Kopf und Fuß bleiben stehen. Kurze Dialoge schneiden nichts ab.
- Kann unter Windows das Hauptfenster den Dialog nicht zeigen, weil es fehlt, minimiert, unsichtbar oder zu klein ist, erscheint er in einem eigenen Fenster in der Mitte des Bildschirms. Die Ecken rundet dort Windows.
- Escape und Klick auf die Abdunklung schließen, außer bei ungespeicherten Eingaben. Dazu zählen Text, Haken und Wahl. In einer Suche leert Escape zuerst nur die Suche. Wirken die Eingaben eines Dialogs sofort, gibt es nichts Ungespeichertes und Escape schließt immer.
- Während eine Aktion prüft oder speichert, zeigt ihr Button den Ladezustand und nichts schließt den Dialog. So geht kein Ergebnis verloren.
- Solange der Dialog ausblendet, treffen ein zweiter Klick und ein zweites Enter nicht die Seite dahinter.
- Bestätigungsdialoge für destruktive Aktionen: Titel als Frage (`Profil löschen?`), ein Satz zu den Folgen, Buttons `Abbrechen` und die konkrete Aktion (`Löschen`) als destruktiver Button.
- Keine Dialoge für reine Erfolgsmeldungen. Dafür gibt es Toasts.
- Drei Aktionen sind die Ausnahme: Die dritte (`Verwerfen`) steht links als Ghost-Button, getrennt von `Abbrechen` und der Hauptaktion rechts. Mehr als drei gibt es nicht.
- Eigene Formulare im Dialog: Enter in einem Feld löst die Hauptaktion aus. Schlägt die Prüfung fehl, bleibt der Dialog offen und das Feld zeigt den Fehler.
- Den Fokus bekommt nie die destruktive Aktion.

### Rückfrage mit ablaufender Zeit

Für Vorgänge, die ohne Antwort von selbst weiterlaufen: Neustart, Herunterfahren, Abmelden. Im Web `C3.confirm` mit `seconds`, unter Windows `C3Dialog.Countdown`.

- Unter dem Text steht der Rest in `label` (`Noch 42 s`), darunter ein 4 px hoher Balken in `accent.default`, der gleichmäßig leer läuft. Unter Windows steht die Restzeit nur im Text, ohne Balken.
- Zeit in Standby und Ruhezustand zählt nicht mit. Unter Windows liegt die Rückfrage auf Wunsch über allen Fenstern (`Above`) und nimmt dem Programm davor den Fokus nicht.
- Der Text sagt, was nach Ablauf geschieht. Das Ergebnis unterscheidet bestätigt, abgebrochen und abgelaufen.
- Gemessen wird die vergangene Zeit, nicht die Zahl der Takte und nicht die Systemuhr. Wird die Uhr verstellt, ändert das nichts.
- Im Web drosselt der Browser einen verdeckten Tab. Die Frist läuft dort richtig weiter, der Ablauf wird aber erst beim nächsten Takt bemerkt, nach längerer Zeit im Hintergrund bis zu etwa einer Minute zu spät. Wer auf die Sekunde angewiesen ist, prüft die Frist zusätzlich dort, wo die Aktion ausgeführt wird.
- Nach dem Ruhezustand des Geräts läuft die Frist dort weiter, wo sie stand. Sie läuft beim Aufwachen nicht sofort ab.
- Der Balken bleibt bei reduzierter Bewegung, weil er Zeit anzeigt. Im sparsamen Betrieb rückt er einmal je Sekunde.

Bewegung: Abdunklung blendet in `slow` ein. Der Dialog blendet in `fast` ein, damit sein Text nicht mit dem Hintergrund verschwimmt, wächst dabei von 0,97 auf 1 und rückt 8 px nach oben, `slow` mit `enter`. Schließen in `fast` mit `exit`. Am Desktop entfällt das Wachsen.
