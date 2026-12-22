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
- Keine Unschärfe nachbauen. Menüs nehmen `Glass.Float`, das ist fast deckend.
- Sind die Transparenzeffekte in Windows abgeschaltet, gelten `Surface.Card`, `Surface.Input`, `Accent.Subtle` und `Border.Subtle`, ohne Lichtfelder.

### Aufbau eines Fensters

- Native Titelleiste, darunter die Hauptnavigation als Tabs mit Linie (`Size.Control.Lg`) oder eine schwebende Seitenleiste mit `Space.Page` Abstand zum Rand, ab sechs Bereichen immer die Seitenleiste.
- Inhalt mit `Space.Page` Rand, Karten mit `Space.Card` innen und `Space.Gap` dazwischen.
- Einstellungen als Zeilen: links Name und Hinweis, rechts Schalter oder Feld, dazwischen eine Linie in `Border.Subtle`.
- Unten optional eine Statusleiste (`Size.Row.Compact`) mit Verbindung, Zählern und Version.
- Der Inhalt passt bei 100 Prozent Skalierung in 900 x 560 px. Lange Listen scrollen in ihrer Karte, nicht das ganze Fenster.

### Controls

- Standard-Controls von Windows sehen im dunklen Thema uneinheitlich aus. Buttons, Schalter, Checkboxen und Eingaberahmen werden deshalb selbst gezeichnet (`UserControl` oder abgeleitete Klasse mit `OnPaint`).
- Abgerundete Ecken über `GraphicsPath` mit `SmoothingMode.AntiAlias`. Radius aus `$C3.Radius`, höchstens die halbe Höhe. Buttons und Tabs nutzen `Radius.Control`, Schalter `Radius.Full`, beides ergibt die halbe Höhe. Felder und Navigationseinträge nutzen `Radius.Sm`.
- Text mit `TextRenderer.DrawText` zeichnen, nicht mit `Graphics.DrawString`, damit er dem System entspricht. **Kein** `TextFormatFlags.EndEllipsis` für Beschriftungen: Texte werden passend gemacht, nicht abgeschnitten.
- Text senkrecht nach der Höhe der Großbuchstaben ausrichten, nicht mit `VerticalCenter`. Das rechnet die Unterlängen mit, der Text sitzt dann etwa 1 px zu tief.
- `DoubleBuffered = $true` und `ControlStyles.OptimizedDoubleBuffer` gegen Flackern.
- `TextBox` und `ComboBox` behalten ihr natives Verhalten. Sie bekommen `BackColor = $C3.Color.Surface.Input`, `BorderStyle = None` und einen gezeichneten Rahmen im umgebenden Panel.
- DPI: Anwendung als DPI-bewusst starten (`SetProcessDpiAwareness` oder Manifest) und `AutoScaleMode = Dpi` setzen. Maße aus den Tokens gelten für 96 dpi und werden mit `DeviceDpi / 96` skaliert.

### Titelleiste unter Windows 10 und 11

Die native Titelleiste wird dunkel geschaltet, statt sie nachzubauen:

```powershell
Add-Type -Namespace C3 -Name Dwm -MemberDefinition @'
[DllImport("dwmapi.dll")] public static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);
'@
$on = 1
[C3.Dwm]::DwmSetWindowAttribute($form.Handle, 20, [ref]$on, 4) | Out-Null   # dunkler Modus
$caption = 0x0015120E  # Bg.Subtle #0E1215 als COLORREF (0x00BBGGRR), nur Windows 11
[C3.Dwm]::DwmSetWindowAttribute($form.Handle, 35, [ref]$caption, 4) | Out-Null
```

Ältere Windows-Versionen ignorieren die Aufrufe ohne Fehler.

### Animationen in WinForms

Nur Animationen, die zuverlässig und ohne spürbare Last laufen:

| Erlaubt | Umsetzung |
| --- | --- |
| Farbübergang bei Hover und Fokus | Farbe zwischen zwei Werten interpolieren, `Invalidate()` |
| Schalterknopf, Navigations- und Tab-Markierung | Beide Kanten in einem eigengezeichneten Control getrennt interpolieren: vordere `normal`, hintere `glide`, Kurve `liquid` |
| Halten zum Bestätigen | Breite der Füllung über `hold` linear zeichnen |
| Button wird Fortschritt | Rechteck der Fläche im Button interpolieren |
| Fortschrittsbalken | Breite des gezeichneten Balkens interpolieren |
| Seitenwechsel | Beide Seiten als Bitmap überblenden, `normal`, danach das echte Panel zeigen |
| Dialog ein- und ausblenden | `Form.Opacity` von 0 auf 1, `slow` beim Öffnen, `fast` beim Schließen |
| Ladekreis | Winkel pro Tick erhöhen |

| Nicht erlaubt | Warum |
| --- | --- |
| Controls verschieben oder skalieren (`Location`, `Size`) | Layout-Neuberechnung, Flackern |
| Panels einblenden über Deckkraft von Child-Controls | WinForms kennt keine echte Transparenz für Controls |
| Menüs skalieren, Suche aufklappen, Skeleton unscharf überblenden | Nur im Profil Web. Am Desktop erscheint der Endzustand direkt |
| Mehrere Timer pro Fenster | Unnötige Last. Ein gemeinsamer Timer reicht |

Muster: ein einziger `System.Windows.Forms.Timer` mit 15 ms Intervall pro Fenster, der alle laufenden Animationen fortschreibt und sich selbst stoppt, wenn nichts mehr läuft. Fortschritt `t` von 0 bis 1 aus der verstrichenen Zeit, dann Kurve anwenden:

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
$animate = [System.Windows.Forms.SystemInformation]::UIEffectsEnabled
```

Ist der Wert `$false`, werden alle Dauern auf 0 gesetzt. Farbwechsel passieren dann sofort, Dialoge erscheinen ohne Einblenden.

## Andere Frameworks

`tokens/tokens.json` folgt dem Format der W3C Design Tokens Community Group:

- Farben als Hex, mit Alpha als achtstelliges Hex (`#RRGGBBAA`).
- Maße als Zeichenkette mit `px`, Dauer mit `ms`.
- Referenzen in geschweiften Klammern, z. B. `{color.accent.hover}`.

Werkzeuge wie Style Dictionary können daraus weitere Formate erzeugen (Swift, Kotlin, XAML, SCSS). Für einfache Fälle reicht ein eigenes Skript nach dem Vorbild von [`scripts/build-tokens.py`](../scripts/build-tokens.py).
