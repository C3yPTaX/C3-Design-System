# Umsetzung nach Plattform

Dieselbe Designsprache, nicht zwingend dieselben Komponenten. Jede Plattform nutzt ihre eigenen Mittel und liest die Werte aus den Tokens.

| Plattform | Profil | Art für `install.py` | Referenz |
| --- | --- | --- | --- |
| Browser | Web | `web` | [ui/web.md](../ui/web.md) |
| WebView, Electron, Tauri | Desktop | `web`, dazu `<html data-c3-profile="desktop">` | [ui/web.md](../ui/web.md) |
| WinForms in PowerShell | Desktop | `powershell` | [ui/winforms.md](../ui/winforms.md) |
| WinForms in C# | Desktop | `csharp` | [ui/winforms.md](../ui/winforms.md) |
| WPF, Qt und andere Windows-Programme | Desktop | `tokens/tokens-desktop.json` von Hand kopieren | unten, Andere Frameworks |
| Alles andere | Web | `tokens/tokens.json` von Hand kopieren | unten, Andere Frameworks |

Die Dateien werden ins Projekt kopiert, nicht verlinkt. So bleibt jedes Projekt eigenständig. Schritt für Schritt, mit Umstellung bestehender Programme und häufigen Fehlern: [adoption.md](adoption.md). Dieses Dokument beschreibt, wie die Bausteine gebaut sind und was beim Erweitern gilt.

## HTML und CSS

- `c3.css` enthält nur Variablen und die Regeln für reduzierte Bewegung und fehlende Transparenz.
- Als erstes Element in `body` steht `<div class="c3-lights" aria-hidden="true"></div>`. Ohne die Lichtfelder wirkt das Glas grau. `c3-ui.js` zeichnet sie stufenlos in ein Bild, das CSS allein ist nur der Ersatz ohne JavaScript und zeigt leichte Ringe.
- Menüs nutzen das `popover`-Attribut. Ein Element mit `backdrop-filter` bildet eine eigene Ebene, ein normal positioniertes Menü würde unter der nächsten Karte verschwinden.
- Dialoge blenden über die Hintergrundfarbe der Abdunklung ein, nicht über deren Deckkraft. Sonst fehlt dem Glas während der Animation die Unschärfe.
- In Frameworks wie React oder Vue werden die Variablen genauso verwendet. Für Tailwind lassen sich die Variablen in der Theme-Konfiguration referenzieren.
- Keine Webfonts laden. Der Font-Stack in `--c3-font-family-ui` nutzt die Systemschrift.

## PowerShell und WinForms

Die Bausteine stehen fertig in [`ui/c3-winforms.cs`](../ui/c3-winforms.cs). Der folgende Teil erklärt ihre Bauweise. Er gilt für eigene Controls und für alle, die Bausteine nach WPF oder in ein anderes Framework übertragen.

### Schrift

WinForms rechnet in Punkt. `$C3.Font.StylePt` enthält die Größe jedes Stils, `$C3.Font.SizePt` die ganze Skala (Pixel mal 0,75). Für Semibold wird die Schriftfamilie `Segoe UI Semibold` mit normalem Stil verwendet, nicht `FontStyle.Bold`.

| Stil | Punkt | Font |
| --- | --- | --- |
| display | 15 | Segoe UI Semibold |
| title | 15 | Segoe UI Semibold |
| heading | 12 | Segoe UI Semibold |
| label | 9,75 | Segoe UI Semibold |
| body | 9,75 | Segoe UI |
| small | 9 | Segoe UI |
| caption | 9 | Segoe UI |
| code | 9,75 | Consolas |

Kleiner als 9 pt wird nichts.

### Flächen

Der Glas-Look funktioniert auch ohne echte Transparenz des Systems:

- Das Fenster zeichnet die drei Lichtfelder (`Color.Light`) einmal pro Größe in ein Bitmap, gemeinsam berechnet und mit feinem Rauschen vor dem Runden.
- Karten und Controls setzen `BackColor = Transparent`. WinForms zeichnet dann zuerst das Elternelement, darüber kommt die Füllung aus `Color.Glass`.
- Karten bekommen `Glass.Panel` und eine Kante in `Glass.EdgeLow`, oben auslaufend in `Glass.Edge`. Die aktive Auswahl ist `Glass.Active`, Linien sind `Glass.Line`.
- Die native `TextBox` braucht eine deckende Farbe. Dafür `Glass.Field` über `Glass.Panel` über `Bg.Canvas` rechnen.
- Keine Unschärfe nachbauen. Menüs, Toasts und Dialoge nehmen `Surface.Popover`.
- Sind die Transparenzeffekte in Windows abgeschaltet oder ist ein Kontrastdesign aktiv, gelten `Surface.Card`, `Surface.Input`, `Accent.Subtle` und `Border.Subtle`, ohne Lichtfelder. Im Kontrastdesign werden Linien zusätzlich `Border.Control`, Feldrahmen `Text.Muted` und leise Texte eine Stufe heller.

### Aufbau eines Fensters

- Native Titelleiste, darunter die Hauptnavigation als Tabs mit Linie (`Size.Control.Lg`) oder eine schwebende Seitenleiste mit `Space.Page` Abstand zum Rand, ab sechs Bereichen immer die Seitenleiste.
- Inhalt mit `Space.Page` Rand, Karten mit `Space.Card` innen und `Space.Gap` dazwischen.
- Einstellungen als Zeilen: links Name und Hinweis, rechts Schalter oder Feld, dazwischen eine Linie in `Glass.Line`.
- Unten optional eine Statusleiste (`Size.Row.Compact`) mit Verbindung, Zählern und Version.
- Der Inhalt passt bei 100 Prozent Skalierung in 900 x 560 px. Lange Listen scrollen in ihrer Karte, nicht das ganze Fenster.

### Controls

- Standard-Controls von Windows sehen im dunklen Thema uneinheitlich aus. Buttons, Schalter, Checkboxen und Eingaberahmen werden deshalb selbst gezeichnet (`UserControl` oder abgeleitete Klasse mit `OnPaint`).
- Abgerundete Ecken über `GraphicsPath` mit `SmoothingMode.AntiAlias`. Radius aus `$C3.Radius`, höchstens die halbe Höhe. Buttons und Tabs nutzen `Radius.Control`, Schalter `Radius.Full`, beides ergibt die halbe Höhe. Felder und Navigationseinträge nutzen `Radius.Sm`.
- Text mit `TextRenderer.DrawText` zeichnen, nicht mit `Graphics.DrawString`, damit er dem System entspricht. **Kein** `TextFormatFlags.EndEllipsis` für Beschriftungen: Texte werden passend gemacht, nicht abgeschnitten.
- Text senkrecht nach der Höhe der Großbuchstaben ausrichten, nicht mit `VerticalCenter`. Das rechnet die Unterlängen mit, der Text sitzt dann etwa 1 px zu tief.
- `DoubleBuffered = $true` und `ControlStyles.OptimizedDoubleBuffer` gegen Flackern.
- `TextBox` behält ihr natives Verhalten. Sie bekommt `BorderStyle = None`, die berechnete Feldfarbe aus dem Abschnitt Flächen und einen gezeichneten Rahmen im umgebenden Panel.
- `ComboBox`, `NumericUpDown`, `TrackBar`, `ContextMenuStrip`, `ToolTip` und `MessageBox` lassen sich nicht sauber dunkel gestalten. Dafür gibt es `C3Select`, `C3Number`, `C3Slider`, `C3Menu`, `C3Tip` und `C3Dialog.Ask` oder `C3Dialog.Tell`.
- DPI: Vor dem ersten Fenster `SetProcessDPIAware` aufrufen und `AutoScaleMode = None` setzen. Maße aus den Tokens gelten für 96 dpi und werden einmal beim Aufbau mit der Skalierung des Systems verrechnet. `AutoScaleMode = Dpi` würde sie ein zweites Mal vergrößern. Schriften in Pixel anlegen, damit sie dazu passen.
- Jedes eigene Control bekommt `AccessibleRole` und `AccessibleName`, Schalter und Checkboxen melden ihren Zustand.

### Titelleiste unter Windows 10 und 11

Die native Titelleiste wird dunkel geschaltet, statt sie nachzubauen. `DwmSetWindowAttribute` mit Attribut 20 für den dunklen Modus und 35 für die Farbe (nur Windows 11), siehe `Native.Caption`. Mit Lichtfeldern bekommt die Titelleiste stattdessen die mittlere Farbe der obersten Bildzeile, dann schließt sie ohne Kante an. `C3Window` erledigt beides. Ältere Windows-Versionen ignorieren die Aufrufe ohne Fehler.

### Animationen in WinForms

Nur Animationen, die zuverlässig und ohne spürbare Last laufen:

| Erlaubt | Umsetzung |
| --- | --- |
| Farbübergang bei Hover und Fokus | Farbe zwischen zwei Werten interpolieren, `Invalidate()` |
| Button drücken, Checkbox, Schalter, Halten, Fortschritt | Innerhalb eines eigengezeichneten Controls zeichnen, das Control selbst bleibt gleich groß |
| Navigations- und Tab-Markierung | Beide Kanten getrennt interpolieren: vordere `normal`, hintere `glide`, Kurve `liquid` |
| Seitenwechsel | Beide Seiten als Bild. Die alte blendet in `fast` aus, die Karten der neuen kommen mit `stagger` und rücken 8 px hoch. Danach übernimmt das echte Panel |
| Dialog | Im Fenster statt als eigenes Fenster. Abdunklung und Dialog als Bild einblenden, 8 px hoch |
| Menü, Toast, Tooltip | Eigene Fenster mit Deckkraft pro Pixel (`UpdateLayeredWindow`), 2 bis 8 px Weg. Menüs starten in voller Größe |
| Skeleton | Zeile für Zeile überblenden, ohne Unschärfe |
| Fenster einblenden | `Form.Opacity` von 0 auf 1 in `slow` |
| Weiches Scrollen | Nur in eigengezeichneten Listen, `slow` mit `enter` |

| Nicht erlaubt | Warum |
| --- | --- |
| Controls verschieben oder skalieren (`Location`, `Size`) | Layout-Neuberechnung, Flackern |
| Panels über Deckkraft von Child-Controls einblenden | WinForms kennt keine echte Transparenz für Controls |
| Menüs skalieren, Suche aufklappen, Lichtpunkt | Nur im Profil Web |
| Ein Timer pro Animation, `System.Windows.Forms.Timer` als Takt | Ruckelt, weil er nur alle 15 ms und ungleichmäßig auslöst |

Muster: Ein gemeinsamer Takt für alle Animationen. Ein Hintergrundthread wartet mit `DwmFlush` auf das nächste Bild des Monitors und stößt dann genau einen Schritt im Fenster an. Nach jedem Schritt bleibt mindestens halb so viel Zeit frei, wie er gekostet hat, sonst kommen Eingaben nicht mehr durch. Ohne laufende Animation steht der Takt still. Fertig umgesetzt in `C3Ui.Motion`. Ereignisse am Ende einer Animation werden erst nach dem Schritt ausgelöst (`Motion.Post`). Öffnet der Empfänger einen Dialog, stünde der Takt sonst still. Die Bézierkurve aus den Tokens berechnet `Motion.Ease`.

### Reduzierte Bewegung in Windows

Windows hat die Einstellung `Animationseffekte` (Einstellungen, Barrierefreiheit, Visuelle Effekte). `Motion.Enabled` liest sie über `SystemParametersInfo` mit `SPI_GETCLIENTAREAANIMATION`. `SystemInformation.UIEffectsEnabled` ist dafür der falsche Wert, er gehört zu einer anderen Einstellung.

Ist sie aus, werden alle Dauern 0. Farbwechsel passieren dann sofort, Dialoge erscheinen ohne Einblenden.

## Andere Frameworks

`tokens/tokens.json` folgt dem Format der W3C Design Tokens Community Group:

- Farben als Hex, mit Alpha als achtstelliges Hex (`#RRGGBBAA`).
- Maße als Zeichenkette mit `px`, Dauer mit `ms`.
- Referenzen in geschweiften Klammern, z. B. `{color.accent.hover}`.

Werkzeuge wie Style Dictionary können daraus weitere Formate erzeugen (Swift, Kotlin, XAML, SCSS). Für einfache Fälle reicht ein eigenes Skript nach dem Vorbild von [`scripts/build-tokens.py`](../scripts/build-tokens.py).
