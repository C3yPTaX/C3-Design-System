# Referenz: Bausteine für Windows-Programme

Alles, was man zum Benutzen von [`c3-winforms.cs`](c3-winforms.cs) braucht. Die Quelldatei selbst muss dafür niemand lesen. Aussehen und Regeln stehen in [`components/`](../components/), jeder Baustein im Einsatz in [`examples/winforms-demo.ps1`](../examples/winforms-demo.ps1).

## Start

**PowerShell** (Windows PowerShell 5.1). Der Ordner `c3` enthält `c3-winforms.ps1`, `c3-winforms.cs` und `c3-theme.ps1`.

```powershell
. "$PSScriptRoot\c3\c3-winforms.ps1"

$form = New-C3Window 'C3-Beispiel' 520 260 "$PSScriptRoot\programm.ico"
$card = Add-C3Card $form 'Neues Profil' 16 16 488 228 'Top, Left, Right'

[void](Add-C3Text $card 'Name' $T::Label 'secondary' 16 48 456 18)
$name = Add-C3 $card 'C3Field' @{ Placeholder = 'Zum Beispiel Turnier' }
Set-C3Bounds $name 16 70 456 $C3.Size.Control.Md 'Top, Left, Right'
$name.Box.AccessibleName = 'Name'

$save = Add-C3Button $card 'Speichern' 'Primary' '' 16 120
$save.Add_Click({
    if (-not $name.Box.Text.Trim()) { $name.Error = $true; return }
    $name.Error = $false
    [C3Ui.C3Toast]::Show($form, 'ok', 'Gespeichert', 'Das Profil ist aktuell.')
})
[void]$form.ShowDialog()
$form.Dispose()
```

**C#** (ab .NET Framework 4.8, auch .NET 10). `c3-winforms.cs` und `c3-theme.cs` mitkompilieren. Verweise: `System.Windows.Forms`, `System.Drawing`, `System.Core`, `Accessibility`.

```csharp
[STAThread]
static void Main()
{
    Native.EnableDpi();                  // vor dem ersten Fenster
    Theme.Load(C3Theme.Create());
    var form = new C3Window { Text = "C3-Beispiel", ClientSize = new Size(Theme.S(520), Theme.S(260)) };
    var save = new C3Button { Text = "Speichern", Kind = C3Kind.Primary };
    save.Place(Theme.S(16), Theme.S(16), save.FitWidth(Theme.ControlMd), Theme.ControlMd);
    form.Controls.Add(save);
    Application.Run(form);
}
```

## Grundregeln

1. **Maße skalieren.** Alle Zahlen gelten für 96 dpi. Die Helfer in PowerShell rechnen selbst um, in C# steht um jede Zahl `Theme.S(16)`. Nie zusätzlich `AutoScaleMode` setzen.
2. **`Place` statt `SetBounds`** für alles Bedienbare. Außen bleiben 4 px für den Fokusring frei. `Set-C3Bounds` wählt das passende selbst.
3. **Nichts überlappen lassen.** Durchscheinende Controls zeigen nur ihr Elternelement, nicht das, was daneben liegt.
4. **Nur im UI-Thread.** Aus anderen Threads oder Runspaces mit `$form.BeginInvoke([Action]{ })`.
5. **`AccessibleName` setzen**, wenn der Baustein keine eigene Beschriftung hat: Felder (`Box.AccessibleName`), Dropdown, Schalter, Regler, Symbol-Buttons.

## Werte

Farbtöne für `Tone` und `Ink`: `text`, `secondary`, `ok`, `warn`, `error`, `info`, leer für gedämpft.

Schriften: `Theme.Display`, `Heading`, `Label`, `Body`, `Caption`, `Mono`. In PowerShell `$T::Label`.

Symbole für `Icon`, dieselben Namen wie im Web: `grid`, `layers`, `window`, `device`, `list`, `palette`, `blocks`, `motion`, `image`, `settings`, `search`, `minus`, `plus`, `chevron`, `check`, `close`, `info`, `warn`, `error`, `ok`, `more`, `download`, `refresh`, `copy`, `edit`, `trash`, `folder`, `cloud-off`, `play`, `stop`, `pause`, `lock`, `key`, `user`, `eye`, `eye-off`, `bell`, `upload`, `globe`, `external`, `record`, `camera`, `clock`, `power`, `log`, `mouse`, `keyboard`. Ein eigenes Symbol kommt als SVG-Pfad im 16er-Raster dazu: `Icons.Add("stern", "M8 2 9.8 6 14 6.5 11 9.5 11.7 13.5 8 11.5 4.3 13.5 5 9.5 2 6.5 6.2 6Z")`.

## Bausteine

| Klasse | Eigenschaften und Methoden | Ereignisse |
| --- | --- | --- |
| `C3Window` | Fenster mit Lichtfeldern, dunkler Titelleiste und Einblenden. Sonst wie `Form` | |
| `C3Card` | `Title`, `Sub`. Titel im Kopf, Inhalt ab 48 px | |
| `C3Page` | Durchscheinender Bereich ohne eigene Fläche | |
| `C3Text` | `Text`, `Font`, `Tone`, `Wrap`, `Center`, `End` | |
| `C3Rule` | Trennlinie, 1 px hoch | |
| `C3Button` | `Text`, `Kind` (`Primary`, `Secondary`, `Ghost`, `Danger`), `Icon`, `Tone` für das Symbol, `Busy`, `Dropdown`, `FitWidth(höhe)`, `PerformClick()` | `Click` |
| `C3HoldButton` | `Text`, `FitWidth()` | `Held` nach voller Haltezeit, `Click` bei kurzem Klick: dort `C3Dialog.Ask` zeigen |
| `C3ProgressButton` | Für eine Aktion mit bekannter Dauer, statt Button und Balken. `Text`, `DoneText`, `RetryText`, `Primary`, `Start()`, `Progress` (0 bis 1), `Finish()`, `Fail()`, `State` (leer, `running`, `done`, `error`) | `Click` |
| `C3Link` | `Text`, `FitWidth()` | `Click` |
| `C3Switch` | `Checked` | `CheckedChanged` |
| `C3Check`, `C3Radio` | `Text`, `Checked`, `FitWidth()`. Radios im selben Behälter gehören zusammen | `CheckedChanged` |
| `C3Field` | `Box` ist die native `TextBox` (`Box.Text`, `Box.TextChanged`), `Placeholder`, `Icon`, `Error`, `ReadOnly`, `Multiline`, `Pill` für die Suche | über `Box` |
| `C3Number` | wie `C3Field`, dazu `Minimum`, `Maximum`, `Step`, `Value`. Grenzen vor dem Wert setzen | `ValueChanged` |
| `C3Slider` | `Minimum`, `Maximum`, `Step`, `Value` | `ValueChanged` |
| `C3Select` | `Add(text)`, `SelectedIndex`, `Selected` ist der Text | `SelectedChanged` |
| `C3Tabs` | `Add(text)`, `Style` (`Track`, `Segment`, `Line`), `Selected`, `Select(index)`, `FitWidth()` | `SelectedChanged` |
| `C3Nav` | `Add(text, symbol)`, `SetCount(index, text)`, `Selected`, `Select(index)`, `FitHeight` | `SelectedChanged` |
| `C3Hint` | `Show(text, ton)` unter einem Feld | |
| `C3Status` | `Text`, `Tone` für den Punkt, `Info` rechts, `Ink`, `FitWidth()` | |
| `C3Alert` | `Tone`, `Title`, `Text`, `FitHeight(breite)` | |
| `C3Empty` | `Icon`, `Tone`, `Title`, `Text` | |
| `C3Progress` | `Value` (0 bis 1), `Endless` | |
| `C3Spinner` | `Text`. Sichtbar dreht er sich, zum Beenden `Visible = false` | |
| `C3Stats` | `Add(beschriftung, wert, zusatz, ton)`, `Set(index, wert)` | |
| `C3List` | `Title`, `Add(name, status, ton, wert)`, `Prepend`, `Remove(name)`, `Limit`, `Loading` zeigt das Skeleton | |
| `C3Table` | `AddColumn(titel, gewicht, alsBadge, rechtsbündig)`, `AddRow(ton, zellen)`, `Prepend`, `RemoveSelected()`, `UpdateRow(name, ton, zellen)`, `Clear()`, `Filter(text, status)`, `SelectRow(index)`, `SortBy(spalte, absteigend)`, `Sortable`, `ScrollTo(px)`, `Count`, `SelectedName`, `EmptyTitle`, `EmptyText`. Einzelheiten unten | `SelectedChanged`, `ViewChanged`, `MenuRequested` mit der Lage am Bildschirm |
| `C3Accordion` | `Add(titel, text)`, `Toggle(index)` | |

Alles Bedienbare hat außerdem `Enabled`, `PerformClick()` und `Click`.

**Tabelle im Einzelnen**

- Die erste Zelle ist der Name der Zeile. Er sollte eindeutig sein, `SelectedName` und `UpdateRow` arbeiten damit.
- Anfangs ist nichts gewählt. `SelectRow` zählt in der sichtbaren Reihenfolge, `-1` hebt die Auswahl auf. `SelectedChanged` kommt auch, wenn ein Filter die gewählte Zeile ausblendet.
- `Filter` sucht den Text in **allen** Spalten, der Status muss eine Zelle genau treffen. Soll nur der Name zählen, selbst filtern: `Clear()` und die passenden Zeilen neu einfügen.
- Ein Klick auf den Spaltenkopf sortiert, Zahlen nach Wert und Daten nach Zeit. Zahlen mit Einheit gelten als Text. Abschalten mit `Sortable = false`.
- Die drei Punkte am Zeilenende erscheinen nur, wenn `MenuRequested` verbunden ist.
- Es lässt sich immer nur eine Zeile wählen.

Ohne Platz im Fenster:

| Aufruf | Zweck |
| --- | --- |
| `C3Dialog.Ask(fenster, titel, text, aktion, gefährlich)` | Rückfrage, liefert `true` oder `false`. Ersetzt `MessageBox` mit Ja und Nein |
| `C3Dialog.Tell(fenster, titel, text)` | Mitteilung, die man bestätigen muss. Ersetzt `MessageBox` mit OK |
| `C3Toast.Show(fenster, ton, titel, text)` | Kurze Rückmeldung. Erfolgsmeldungen immer hierüber, nie als Dialog |
| `C3Tip.Set(baustein, text)` | Tooltip für Symbol-Buttons, setzt auch `AccessibleName` |
| `C3Menu` | `Add(text, symbol, kürzel, aktion)`, `AddDanger(text, symbol, aktion)`, `AddRule()`, `Clear()`, `Toggle(button)`, `ShowAt(baustein, punkt)`, `Close()`, `IsOpen` |
| `C3Fade.Run(alt, neu)` | Weicher Wechsel zweier Bereiche an derselben Stelle. In PowerShell besser `Connect-C3Pages` |

## Kleines Werkzeug mit Tabs statt Seitenleiste

Bis fünf Bereiche. Die Tabs stehen direkt unter der Titelleiste, einen eigenen Seitentitel gibt es dann nicht.

```powershell
$tabs = Add-C3 $form 'C3Tabs' @{ Style = 'Line'; AccessibleName = 'Bereiche' }
$tabs.Add('Aufgaben'); $tabs.Add('Optionen')
Set-C3Bounds $tabs 16 8 608 $C3.Size.Control.Lg 'Top, Left, Right'
$pages = 1..2 | ForEach-Object { Add-C3Area $form 16 60 624 384 }
Connect-C3Pages $tabs $pages
```

## Eigener Dialog

```powershell
$d = New-Object C3Ui.C3Dialog $form, 'Umbenennen', '', 420, 76     # Breite, Höhe des Inhalts
[void](Add-C3Text $d.Body 'Name' $T::Label 'secondary' 16 $d.ContentTop 388 18)
$field = Add-C3 $d.Body 'C3Field' @{}
Set-C3Bounds $field 16 ($d.ContentTop + 22) 388 $C3.Size.Control.Md
$field.Box.Text = 'Standardprofil'
$ok = New-Object C3Ui.C3Button; $ok.Text = 'Umbenennen'; $ok.Kind = 'Primary'
$no = New-Object C3Ui.C3Button; $no.Text = 'Abbrechen'
$ok.Add_Click({ $script:newName = $field.Box.Text.Trim(); if ($script:newName) { $d.CloseDialog($true) } else { $field.Error = $true } })
$no.Add_Click({ $d.CloseDialog($false) })
$field.Box.Add_TextChanged({ $field.Error = $false; $d.KeepOpen = $true })   # Escape verwirft keine Eingaben
$d.AddAction($ok); $d.AddAction($no)                               # Hauptaktion zuerst
if ($d.Wait()) { $script:newName }                                 # Werte vorher sichern, danach ist der Dialog weg
```

## Helfer in PowerShell

`New-C3Window titel breite höhe symboldatei`, `Add-C3Card eltern titel x y b h anker`, `Add-C3Text eltern text schrift ton x y b h`, `Add-C3Button eltern text art symbol x y`, `Add-C3 eltern klasse eigenschaften`, `Set-C3Bounds baustein x y b h anker`, `Add-C3Area eltern x y b h` für Seiten (oben mindestens 4 px frei lassen, sonst fehlt der Fokusring), `Connect-C3Pages navigation seiten`, `Add-C3Image eltern datei x y größe`, `Get-C3Right button`, `S px`.

## Ansehen und prüfen

```powershell
[C3Ui.Theme]::Load($C3, 1.5, $false)          # direkt nach der Ladedatei: 150 Prozent, ohne Transparenz
[C3Ui.Motion]::Enabled = $false               # reduzierte Bewegung
[C3Ui.Native]::Picture($form, 'bild.png')     # Bild des Fensters samt offenem Dialog, Menüs und Toasts sind eigene Fenster
```

So lassen sich die Punkte der Abnahme prüfen, ohne Windows umzustellen. Für einen Test ohne Bedienung das Fenster mit `$form.Show()` statt `ShowDialog()` öffnen, kurz `[System.Windows.Forms.Application]::DoEvents()` in einer Schleife aufrufen und mit `PerformClick()` bedienen. Ein Dialog wartet auf Antwort, deshalb vorher mit `[C3Ui.Motion]::Later(500, { })` einen Schritt einplanen, der ihn schließt.

## Eigene Controls und Bewegung

Von `C3Interactive` ableiten: `Face` ist die sichtbare Fläche, `Hovered` und `Armed` der Zustand. Zeichnen mit `Draw` (`Fill`, `Stroke`, `Glass`, `Middle`, `Measure`), Farben und Maße aus `Theme`, Symbole mit `Icons.Paint`.

`Motion.Run(schlüssel, dauer, kurve, schritt)` führt einen Übergang von 0 nach 1 aus, `Motion.Repeat` eine Schleife, `Motion.Stop(schlüssel)` beendet sie. `Motion.Later(ms, aktion)` wartet einmalig. In einem Schritt nie einen Dialog öffnen, dafür gibt es `Motion.Post(aktion)`. Bei reduzierter Bewegung springt alles von selbst ans Ziel.
