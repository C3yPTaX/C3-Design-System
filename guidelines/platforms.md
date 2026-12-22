# Umsetzung nach Plattform

Dieselbe Designsprache, nicht zwingend dieselben Komponenten. Jede Plattform nutzt ihre eigenen Mittel und liest die Werte aus den Tokens.

| Plattform | Profil | Datei | Einbindung |
| --- | --- | --- | --- |
| HTML, CSS | Web | `tokens/c3.css` | `<link rel="stylesheet" href="c3.css">`, Werte über `var(--c3-...)` |
| PowerShell, WinForms | Desktop | `tokens/c3-theme.ps1` | `. .\c3-theme.ps1`, Werte über `$C3.Color.Accent.Default` |
| HTML in einem Programmfenster (WebView, Electron) | Desktop | `tokens/c3.css` | zusätzlich `<html data-c3-profile="desktop">` |
| Andere Windows-Programme | Desktop | `tokens/tokens-desktop.json` | Gleiche Pfade wie `tokens.json`, mit jedem JSON-Parser lesbar |
| Alles andere | Web | `tokens/tokens.json` | W3C Design Tokens, mit jedem JSON-Parser lesbar |

Die Dateien werden in das jeweilige Projekt kopiert, nicht verlinkt. So bleibt jedes Projekt eigenständig. Wann welches Profil gilt, steht in [DESIGN.md](../DESIGN.md). Bei einem Update des Design-Systems werden sie erneut kopiert.

## HTML und CSS

```html
<link rel="stylesheet" href="tokens/c3.css">
<link rel="stylesheet" href="c3-ui.css"> <!-- optional: Referenzkomponenten -->
```

- `c3.css` enthält nur Variablen und die Regeln für reduzierte Bewegung und fehlende Transparenz.
- [`examples/c3-ui.css`](../examples/c3-ui.css) ist eine fertige Umsetzung aller Komponenten mit dem Präfix `c3-`, [`examples/c3-ui.js`](../examples/c3-ui.js) das Verhalten dazu ohne Abhängigkeiten. Beides darf übernommen, gekürzt oder an ein Framework angepasst werden.
- Als erstes Element in `body` steht `<div class="c3-lights" aria-hidden="true"></div>`. Ohne die Lichtfelder wirkt das Glas grau.
- Menüs nutzen das `popover`-Attribut. Ein Element mit `backdrop-filter` bildet eine eigene Ebene, ein normal positioniertes Menü würde unter der nächsten Karte verschwinden.
- Dialoge blenden über die Hintergrundfarbe der Abdunklung ein, nicht über deren Deckkraft. Sonst fehlt dem Glas während der Animation die Unschärfe.
- In Frameworks wie React oder Vue werden die Variablen genauso verwendet. Für Tailwind lassen sich die Variablen in der Theme-Konfiguration referenzieren.
- Keine Webfonts laden. Der Font-Stack in `--c3-font-family-ui` nutzt die Systemschrift.

## PowerShell und WinForms

```powershell
. "$PSScriptRoot\c3-theme.ps1"

$form.BackColor = $C3.Color.Bg.Canvas
$form.ForeColor = $C3.Color.Text.Primary
$form.Font      = New-Object System.Drawing.Font($C3.Font.Family.Ui, $C3.Font.StylePt.Body)
$form.Icon      = New-Object System.Drawing.Icon("$PSScriptRoot\Resources\c3yptax.ico")
```

Vollständiges Beispiel: [`examples/winforms-demo.ps1`](../examples/winforms-demo.ps1).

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

- Das Fenster zeichnet die drei Lichtfelder (`Color.Light`) einmal pro Größe in ein Bitmap, mit feinem Rauschen gegen Streifen.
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

Die native Titelleiste wird dunkel geschaltet, statt sie nachzubauen:

```powershell
Add-Type -Namespace C3 -Name Dwm -MemberDefinition @'
[DllImport("dwmapi.dll")] public static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);
'@
$on = 1
[C3.Dwm]::DwmSetWindowAttribute($form.Handle, 20, [ref]$on, 4) | Out-Null   # dunkler Modus
$caption = 0x00100D0A  # Bg.Canvas #0A0D10 als COLORREF (0x00BBGGRR), nur Windows 11
[C3.Dwm]::DwmSetWindowAttribute($form.Handle, 35, [ref]$caption, 4) | Out-Null
```

Mit Lichtfeldern bekommt die Titelleiste stattdessen die mittlere Farbe der obersten Bildzeile, dann schließt sie ohne Kante an. `C3Window` erledigt beides. Ältere Windows-Versionen ignorieren die Aufrufe ohne Fehler.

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

Muster: Ein gemeinsamer Takt für alle Animationen. Ein Hintergrundthread wartet mit `DwmFlush` auf das nächste Bild des Monitors und stößt dann genau einen Schritt im Fenster an. Nach jedem Schritt bleibt mindestens halb so viel Zeit frei, wie er gekostet hat, sonst kommen Eingaben nicht mehr durch. Ohne laufende Animation steht der Takt still. Fertig umgesetzt in `C3Ui.Motion`. Ereignisse am Ende einer Animation werden erst nach dem Schritt ausgelöst (`Motion.Post`). Öffnet der Empfänger einen Dialog, stünde der Takt sonst still. Fortschritt `t` von 0 bis 1 aus der verstrichenen Zeit, dann Kurve anwenden:

```csharp
// Kubische Bézierkurve wie in CSS. p = Tokenwerte, z. B. motion.easing.standard
static double Ease(double t, double x1, double y1, double x2, double y2) {
    double lo = 0, hi = 1, s = t;
    for (int i = 0; i < 12; i++) {           // x(s) = t per Bisektion lösen
        s = (lo + hi) / 2;
        double x = 3*(1-s)*(1-s)*s*x1 + 3*(1-s)*s*s*x2 + s*s*s;
        if (x < t) lo = s; else hi = s;
    }
    return 3*(1-s)*(1-s)*s*y1 + 3*(1-s)*s*s*y2 + s*s*s;
}
static Color Lerp(Color a, Color b, double t) =>
    Color.FromArgb((int)(a.A + (b.A - a.A) * t), (int)(a.R + (b.R - a.R) * t),
                   (int)(a.G + (b.G - a.G) * t), (int)(a.B + (b.B - a.B) * t));
```

### Reduzierte Bewegung in Windows

Windows hat die Einstellung `Animationseffekte` (Einstellungen, Barrierefreiheit, Visuelle Effekte). Abfrage:

```powershell
Add-Type -Namespace C3 -Name Spi -MemberDefinition @'
[DllImport("user32.dll")] public static extern bool SystemParametersInfo(int action, int p, out bool value, int flags);
'@
$animate = $true
[C3.Spi]::SystemParametersInfo(0x1042, 0, [ref]$animate, 0) | Out-Null   # SPI_GETCLIENTAREAANIMATION
```

`SystemInformation.UIEffectsEnabled` ist dafür der falsche Wert, er gehört zu einer anderen Einstellung.

Ist der Wert `$false`, werden alle Dauern auf 0 gesetzt. Farbwechsel passieren dann sofort, Dialoge erscheinen ohne Einblenden.

## Andere Frameworks

`tokens/tokens.json` folgt dem Format der W3C Design Tokens Community Group:

- Farben als Hex, mit Alpha als achtstelliges Hex (`#RRGGBBAA`).
- Maße als Zeichenkette mit `px`, Dauer mit `ms`.
- Referenzen in geschweiften Klammern, z. B. `{color.accent.hover}`.

Werkzeuge wie Style Dictionary können daraus weitere Formate erzeugen (Swift, Kotlin, XAML, SCSS). Für einfache Fälle reicht ein eigenes Skript nach dem Vorbild von [`scripts/build-tokens.py`](../scripts/build-tokens.py).
