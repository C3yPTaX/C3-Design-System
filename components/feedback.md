# Status, Hinweise, Laden und Fehler

## Statusfarben

| Status | Text und Symbol | Fläche | Rahmen |
| --- | --- | --- | --- |
| Erfolg | `status.success` | `status.successSubtle` | `status.successBorder` |
| Warnung | `status.warning` | `status.warningSubtle` | `status.warningBorder` |
| Fehler | `status.danger` | `status.dangerSubtle` | `status.dangerBorder` |
| Info | `accent.text`, Punkt im Badge `status.info` | `status.infoSubtle` | `status.infoBorder` |
| Neutral | `text.secondary` | `surface.control` | `border.default` |

Status wird immer mit Text oder Symbol gezeigt, nie nur über Farbe.

## Badge

8 px Punkt in der Statusfarbe, daneben Text in `small` und `text.secondary`. Keine Fläche und kein Rahmen. Für Zustände in Tabellen und Karten: `Verbunden`, `Entwurf`, `Update verfügbar`. Beim Statuswechsel gehen die Farben in `normal` über, dazu ein kurzer Einblendimpuls in `slow`.

## Hinweisbox

Für Informationen, die zu einem Bereich gehören und stehen bleiben. Fläche `glass.field`, Radius `sm`, 12 px oben und unten, 16 px seitlich, Symbol links in der Statusfarbe, Titel in `label`, Text in `small` und `text.secondary`.

Eine Hinweisbox pro Bereich. Wenn mehrere nötig scheinen, stimmt meist die Struktur nicht.

## Toast

Für kurze Rückmeldungen auf eine Aktion, die nicht im Blickfeld liegt.

| Eigenschaft | Wert |
| --- | --- |
| Position | Unten rechts, 20 px Abstand zum Fensterrand. Auf dem Handy über der unteren Leiste |
| Breite | 360 px |
| Fläche | `glass.float` mit Lichtkante, Radius `md`, Schatten `md` |
| Inhalt | Statussymbol, Titel `label`, ein Satz `small`, Schließen-Symbol |
| Dauer | 5 Sekunden, Fehler bleiben bis zum Schließen. Am Desktop schließt Escape den neuesten Fehler |
| Anzahl | Höchstens drei gleichzeitig, der älteste geht zuerst |

Bewegung: erscheint mit 8 px Weg nach oben in `slow` `enter`, geht in `fast` `exit`.

Öffnet sich ein Dialog, machen Toasts mit Ablaufzeit sofort Platz.

Keine Toasts für Fehler, die eine Entscheidung brauchen. Dafür ist ein Dialog oder eine Meldung am Ort des Problems richtig.

## Laden

| Situation | Darstellung |
| --- | --- |
| Unter 300 ms | Nichts anzeigen |
| Aktion auf einem Button | Spinner im Button, Text in Verlaufsform, Button gesperrt |
| Bereich lädt Inhalt | Skeleton in der Form des späteren Inhalts |
| Dauer einer Aktion bekannt | [Button wird Fortschritt](buttons.md) |
| Dauer eines Vorgangs bekannt | Fortschrittsbalken 4 px mit Prozentangabe |
| Dauer unbekannt | Unbestimmter Balken oder Spinner mit kurzem Text (`Geräte werden gesucht`) |

- Spinner 16 px, im Button 14 px, 2 px Linie, eine Umdrehung in `spin`, linear.
- Fortschrittsbalken: Spur `surface.controlHover`, Balken `accent.default`, rund.
- Skeleton: Flächen in `surface.control`, sanftes Schimmern über `loop`. Zeilen, Symbole und Abstände haben die Maße des Inhalts, damit bei der Übergabe nichts springt. Übergeben wird Zeile für Zeile, siehe [motion.md](../guidelines/motion.md).
- Bei reduzierter Bewegung schimmert nichts und der unbestimmte Balken steht still: volle Breite, halbe Deckkraft.

## Sparsamer Betrieb

Läuft neben der Oberfläche etwas, das jedes Bild braucht, etwa ein Spiel, schaltet das Programm auf sparsam. Im Web `C3.quiet(true)`, unter Windows `Motion.Quiet`. Von selbst gilt es, solange das Fenster minimiert oder verdeckt ist.

- Nichts läuft endlos: Ladekreis und Skeleton stehen still, der unbestimmte Balken zeigt volle Breite mit halber Deckkraft.
- Kein Lichtpunkt unter dem Mauszeiger.
- Kurze Übergänge nach einer Bedienung bleiben im Web, sie enden von selbst. Windows-Programme lassen auch kurze Übergänge weg, der Ladekreis rückt dort einmal pro Sekunde weiter.
- Zeitanzeigen und Protokolle zeichnen höchstens einmal je Sekunde oder je Bild.
- Der Zustand bleibt lesbar, weil neben jedem Ladezeichen ein Text steht.

## Formatierter Text

Für Artikel, Hilfe und Änderungsprotokolle gibt es im Web `c3-prose`. Höchstens 72 Zeichen breit, Text in `body` und `text.secondary`, Überschriften in `title`, `heading` und `label` in `text.primary`. 16 px zwischen Absätzen, 40 px vor einer Überschrift zweiter Ebene, 32 px vor einer dritten. Links sind unterstrichen, damit sie nicht nur an der Farbe hängen. Code steht in `code` auf `glass.field`, Bilder bekommen Radius `sm`, Tabellen haben Linien in `glass.line` und scrollen in ihrem Rahmen, wenn sie zu breit sind.

## Bild im Rahmen

Für Vorschau und Live-Bild gibt es im Web `c3-media`: Fläche `glass.field`, Radius `sm`, festes Verhältnis 16 zu 9, das Bild wird ganz gezeigt und nicht beschnitten. Solange kein Bild da ist, steht darin der leere Zustand mit Symbol und einem Satz, damit beim ersten Bild nichts springt. Eine kurze Angabe wie das Alter des Bildes steht unten links auf `surface.popover`.

## Leerer Zustand

Zentriert im Bereich: 24 px Symbol in `text.muted` ohne Fläche dahinter, Titel `heading`, ein Satz in `small` und `text.muted`, optional eine Aktion. Der Text sagt, wann sich der Bereich füllt oder was man tun kann.

## Fehlerzustand

Wie der leere Zustand, Symbol in `status.danger`. Der Text nennt die Ursache, wenn bekannt, und was mit den Daten passiert. Aktion `Erneut versuchen`. Technische Details gehören ins Protokoll oder in einen aufklappbaren Bereich.

## Feldfehler

Direkt unter dem Feld, `caption` in `status.danger` mit Fehlersymbol. Siehe [forms.md](forms.md).
