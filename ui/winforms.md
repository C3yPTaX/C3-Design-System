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
5. **`AccessibleName` setzen**, wenn der Baustein keine eigene Beschriftung hat: scrollender Bereich, Felder (`Box.AccessibleName`), Dropdown, Schalter, Regler, Symbol-Buttons.

## Werte

Farbtöne für `Tone` und `Ink`: `text`, `secondary`, `ok`, `warn`, `error`, `info`, leer für gedämpft.

Schriften: `Theme.Display`, `Heading`, `Label`, `Body`, `Caption`, `Mono`. In PowerShell `$T::Label`, in größeren Programmen `[C3Ui.Theme]::Label`: PowerShell unterscheidet `$T` und `$t` nicht, eine eigene Variable `$t` überschreibt den Kurznamen. Die Helfer hängen nicht davon ab.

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
| `C3Field` | `Box` ist die native `TextBox` (`Box.Text`, `Box.TextChanged`), `Placeholder`, `Icon`, `Error`, `ReadOnly`, `Multiline`, `Pill` für die Suche, `Secret` für Key und Passwort mit Auge zum Zeigen, `Reveal` | über `Box` |
| `C3Number` | wie `C3Field`, dazu `Minimum`, `Maximum`, `Step`, `Value` als `decimal`, `Decimals`, `Unit` rechts im Feld. Grenzen vor dem Wert setzen. Einzelheiten unten | `ValueChanged` |
| `C3Choice` | Auswahlkarte: `Text` ist der Titel, `Sub`, `Status`, `Tone`, `Badge`, `Icon` oder `Image` mit `ImageSize`, `Checked`, `Locked` mit dem Grund der Sperre, `Loading`, `FitHeight(breite)`. Karten im selben Behälter gehören zusammen | `CheckedChanged`, `Click` auch bei der schon gewählten Karte |
| `C3Slider` | `Minimum`, `Maximum`, `Step`, `Value` | `ValueChanged` |
| `C3Select` | `Add(text)`, `SelectedIndex`, `Selected` ist der Text. Eine lange Liste scrollt wie `C3Menu` und öffnet beim gewählten Eintrag | `SelectedChanged` |
| `C3Tabs` | `Add(text)`, `Style` (`Track`, `Segment`, `Line`), `Selected`, `Select(index)`, `FitWidth()`, `SetEnabled(index, bool)` und `IsEnabled(index)` für einzelne Tabs | `SelectedChanged` |
| `C3Nav` | `Add(text, symbol)`, `SetCount(index, text)`, `Selected`, `Select(index)`, `FitHeight`, `SetEnabled(index, bool)`, `IsEnabled(index)`, `OffIcon` für ein kleines Symbol rechts an gesperrten Einträgen, `SetTip(index, text)` für den Tooltip eines Eintrags, etwa den Grund der Sperre | `SelectedChanged` |
| `C3Steps` | `Add(text)`, `Active` (davor erledigt, danach offen, `Count` heißt alles erledigt, `-1` keiner aktiv), `SetState(index, zustand)` mit `active`, `done`, `error` oder leer, `GetState(index)`, `SetText(index, text)`, `Vertical`, `FitHeight(breite)`, `Clear()` | |
| `C3Hint` | `Show(text, ton)` unter einem Feld | |
| `C3Status` | `Text`, `Tone` für den Punkt, `Info` rechts, `Ink`, `FitWidth()` | |
| `C3Alert` | `Tone`, `Title`, `Text`, `FitHeight(breite)` | |
| `C3Empty` | `Icon`, `Tone`, `Title`, `Text` | |
| `C3Progress` | `Value` (0 bis 1), `Endless` | |
| `C3Spinner` | `Text`. Sichtbar dreht er sich, zum Beenden `Visible = false` | |
| `C3Stats` | `Add(beschriftung, wert, zusatz, ton)`, `Set(index, wert)` | |
| `C3List` | `Title`, `Add(name, status, ton, wert)`, `Prepend`, `Remove(name)`, `Limit`, `Loading` zeigt das Skeleton | |
| `C3Table` | `AddColumn(titel, gewicht, alsBadge, rechtsbündig)`, `AddRow(ton, zellen)`, `Prepend`, `RemoveSelected()`, `UpdateRow(name, ton, zellen)`, `Clear()`, `Filter(text, status)`, `SelectRow(index)`, `SortBy(spalte, absteigend)`, `Sortable`, `ScrollTo(px)`, `Count`, `SelectedName`, `EmptyTitle`, `EmptyText`. Einzelheiten unten | `SelectedChanged`, `ViewChanged`, `MenuRequested` mit der Lage am Bildschirm |
| `C3Log` | Protokoll: `Add(ton, text)`, `Add(zeit, ton, text)`, `AddText(text)`, `Clear()`, `Limit` (5000), `Count`, `Mono`, `ShowTime`, `Following`, `EmptyText`, `SelectAll()`, `SelectedText`, `Copy()` | |
| `C3Scroll` | Scrollender Bereich. Inhalt nach `Body`, `InnerWidth`, `ScrollTo(px)`, `Reveal(baustein)`, `Position`, `Furthest`. In PowerShell `Add-C3Scroll` | `Scrolled` |
| `C3Accordion` | `Add(titel, text)`, `Toggle(index)` | |

Alles Bedienbare hat außerdem `Enabled`, `PerformClick()` und `Click`.

Gesperrte Einträge in `C3Tabs` und `C3Nav` überspringen Maus und Pfeiltasten. `Select` im Programm erreicht sie weiterhin, und ein schon gewählter Eintrag bleibt beim Sperren gewählt. Gesperrte Schalter, Checkboxen und Radios zeigen eingeschaltet eine gedämpfte Akzentfläche.

**Tabelle im Einzelnen**

- Die erste Zelle ist der Name der Zeile. Er sollte eindeutig sein, `SelectedName` und `UpdateRow` arbeiten damit.
- Anfangs ist nichts gewählt. `SelectRow` zählt in der sichtbaren Reihenfolge, `-1` hebt die Auswahl auf. `SelectedChanged` kommt auch, wenn ein Filter die gewählte Zeile ausblendet.
- `Filter` sucht den Text in **allen** Spalten, der Status muss eine Zelle genau treffen. Soll nur der Name zählen, selbst filtern: `Clear()` und die passenden Zeilen neu einfügen.
- Ein Klick auf den Spaltenkopf sortiert, Zahlen nach Wert und Daten nach Zeit. Zahlen mit Einheit gelten als Text. Abschalten mit `Sortable = false`.
- Die drei Punkte am Zeilenende erscheinen nur, wenn `MenuRequested` verbunden ist.
- Es lässt sich immer nur eine Zeile wählen.

**Zahlenfeld im Einzelnen**

- `Decimals` folgt der Schrittweite, solange es nicht gesetzt ist: `Step = 0.1` zeigt eine Stelle.
- Komma und Punkt gelten beide, angezeigt wird das Zeichen der eingestellten Region. Eingaben werden auf `Decimals` gerundet und an die Grenze gesetzt.
- `Value` liefert schon beim Tippen den gültigen Wert. In PowerShell `[int]$feld.Value` oder `[double]$feld.Value`. `[int]` rundet 2,5 auf 2 und 3,5 auf 4. Zuweisen nur als Zahl, die Zeichenkette `'4,5'` liest PowerShell als 45.
- Denselben Wert erneut zu setzen lässt eine laufende Eingabe stehen.
- Pfeiltasten, Plus und Minus zählen vom getippten Wert weiter. Das Mausrad wirkt nur im gewählten Feld.
- Mindestens 84 px breit für vier Ziffern, mit Einheit 104 px.

**Geheimes Feld**: Der Wert steht nur in `Box.Text`. Bildschirmleser und andere Programme bekommen ihn auch dann nicht, wenn er gerade sichtbar ist. Nie in `AccessibleName` oder einen Tooltip schreiben. Beim Sperren mit `Enabled` ist er wieder verdeckt.

**Auswahlkarten**: Pfeiltasten wechseln und lösen nur `CheckedChanged` aus, `Click` kommt erst mit Klick, Enter oder Leertaste. Weiter geht es also in `Click`. Das Bild in `Image` gibt das Programm selbst frei.

**Protokoll**: Es folgt dem Ende, bis jemand hochscrollt, dann erscheint `Zum Ende`. Strg+C und Strg+A arbeiten auf der Markierung, ein Doppelklick markiert den Eintrag. Es wird nur gezeichnet, was zu sehen ist.

**Scrollender Bereich**: Die Höhe ergibt sich aus dem Inhalt. Gibt es etwas zu scrollen, ist er per Tab erreichbar und braucht einen `AccessibleName`. Der Fokus scrollt mit, Bild auf und ab gehen aus jedem Feld heraus. Rechts bleiben 12 px für den Balken frei. Keine Tabelle und kein Protokoll hineinlegen, die scrollen selbst.

Ohne Platz im Fenster:

| Aufruf | Zweck |
| --- | --- |
| `C3Dialog.Ask(fenster, titel, text, aktion, gefährlich)` | Rückfrage, liefert `true` oder `false`. Ersetzt `MessageBox` mit Ja und Nein |
| `C3Dialog.Tell(fenster, titel, text)` | Mitteilung, die man bestätigen muss. Ersetzt `MessageBox` mit OK |
| `C3Dialog.Choose(fenster, titel, text, knöpfe)` | Bis zu drei Buttons: Hauptaktion, sichere Antwort, dritte Möglichkeit. Die dritte steht als Ghost-Button links. Liefert den Index, bei Escape `-1`. Ein fünfter Wert `true` macht die Hauptaktion rot. Langer Text scrollt, auch bei `Ask` und `Tell` |
| `C3Dialog.Countdown(fenster, titel, text, aktion, sekunden, gefährlich, darüber)` | Rückfrage mit Ablaufzeit, `{0}` im Text ist die Restzeit. Standby zählt nicht mit. Liefert `C3Answer`: `Confirmed`, `Canceled` oder `Elapsed`. `darüber` ist optional: `true` legt sie über alle Fenster |
| `C3Toast.Show(fenster, ton, titel, text)` | Kurze Rückmeldung. Erfolgsmeldungen immer hierüber, nie als Dialog |
| `C3Tip.Set(baustein, text)` | Tooltip unter der Maus oder beim Durchgehen mit der Tastatur, erneut aufrufen ändert den Text, leer schaltet ihn ab. Bei Symbol-Buttons ist er auch der Name für Bildschirmleser, sonst eine Ergänzung |
| `C3Menu` | `Add(text, symbol, kürzel, aktion)`, `AddDanger(text, symbol, aktion)`, `AddRule()`, `Clear()`, `Toggle(button)`, `ShowAt(baustein, punkt)`, `Close()`, `IsOpen`. Ab 480 px Höhe oder wenn der Platz am Bildschirm nicht reicht, scrollt es mit Rad, Balken, Pfeiltasten, Bild auf und ab, Pos1 und Ende |
| `C3Fade.Run(alt, neu)` | Weicher Wechsel zweier Bereiche an derselben Stelle. In PowerShell besser `Connect-C3Pages` |

**Dialoge erscheinen immer.** Normalerweise liegen sie im Fenster. Fehlt es (`$null`), ist es noch nicht gezeigt, versteckt, minimiert, gesperrt oder kleiner als der Dialog, bekommt der Dialog ein eigenes Fenster in der Mitte des Bildschirms. Das Hauptfenster ist so lange gesperrt. Aufrufe vor dem ersten `Show`, in `FormClosing` und mit `ShowDialog` gehen damit wie bei `MessageBox`.

- `Countdown` mit `$true` am Ende, bei eigenen Dialogen `Above = $true`: eigenes Fenster über allen anderen, ohne dem Programm davor den Fokus zu nehmen. Für Rückfragen, die erscheinen, während ein anderes Programm vorne ist. Vor einem Programm im exklusiven Vollbild zeigt Windows kein anderes Fenster. Auch dann setzen, wenn das Hauptfenster während der Frist minimiert oder verdeckt werden kann, sonst läuft sie ungesehen ab.
- Liegt ein anderes Programm vorne, nimmt ein Dialog im Hauptfenster ihm den Fokus nicht. Er bekommt ihn, sobald das Fenster nach vorne kommt.
- Schließt das Hauptfenster, während ein Dialog wartet, gilt das als abgebrochen: `false`, `-1` oder `Canceled`.
- Liegt über einem Countdown ein weiterer Dialog, kommt `Elapsed` erst zurück, wenn dieser beantwortet ist. Er wird nicht von selbst geschlossen. Während einer Ablaufzeit also keine Mitteilungen öffnen, die niemand bestätigt.

Ablaufzeit in PowerShell:

```powershell
$antwort = [C3Ui.C3Dialog]::Countdown($form, 'PC herunterfahren?', 'Er fährt in {0} Sekunden herunter.', 'Jetzt herunterfahren', 60, $true, $true)   # rot, über allen Fenstern
if ("$antwort" -ne 'Canceled') { Start-Shutdown }                  # bestätigt oder abgelaufen
```

## Sprache

Alle festen Texte der Bausteine stehen in `Texts`, auf Deutsch, Englisch und Griechisch. Voreingestellt ist Deutsch.

```powershell
[C3Ui.Texts]::Use('en')                       # auch im laufenden Programm
[C3Ui.Texts]::Set('cancel', 'Back')           # einzelner Text der aktuellen Sprache
[C3Ui.Texts]::Set('fr', 'cancel', 'Annuler')  # weitere Sprache, was fehlt, ist Englisch
```

Namen: `cancel`, `close`, `ok`, `done`, `retry`, `loading`, `locked`, `show`, `hide`, `copy`, `selectAll`, `ctrl`, `emptyTitle`, `emptyText`, `logEmpty`, `log`, `toEnd`, `nav`, `press`, `percent`, `stepOpen`, `stepActive`, `stepDone`, `stepError`. `Texts.Changed` meldet den Wechsel.

## Sparsamer Betrieb

`Motion.Quiet = true`, solange ein anderes Programm die Leistung braucht: Übergänge springen ans Ziel, der Lichtpunkt ist aus, der Ladekreis rückt einmal pro Sekunde weiter. Ist das Fenster minimiert, unsichtbar oder ganz verdeckt, ruht von selbst alles, ohne Umschalten.

Gleiche Werte erneut zu setzen zeichnet nichts neu. Ein Timer darf `Text`, `Tone`, `Enabled` und `Visible` also ohne eigenen Vergleich setzen.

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

Enter in einem Feld löst die Hauptaktion aus, also den ersten Button aus `AddAction`. Mehr als drei Buttons lehnt `AddAction` ab.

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

- `KeepOpen`: Escape, Schließen-Knopf und ein Klick daneben schließen nicht, solange Eingaben ungespeichert sind.
- `Outside = $false`: ein Klick neben den Dialog schließt ihn nicht. Bei Rückfragen gilt das immer.
- `Start`: dieses Control bekommt beim Öffnen den Fokus, sonst das erste Feld oder die sichere Antwort.
- Liegt ein Dialog im Fenster, schließen X, Alt+F4 und die Taskleiste nur ihn. `Close()` aus dem Programm schließt weiter das Fenster, ein wartender Dialog endet dann ohne Antwort (`Lost`, bei `Choose` -1).

## Helfer in PowerShell

`New-C3Window titel breite höhe symboldatei`, `Add-C3Card eltern titel x y b h anker`, `Add-C3Text eltern text schrift ton x y b h`, `Add-C3Button eltern text art symbol x y`, `Add-C3 eltern klasse eigenschaften`, `Set-C3Bounds baustein x y b h anker`, `Add-C3Area eltern x y b h` für Seiten (oben mindestens 4 px frei lassen, sonst fehlt der Fokusring), `Add-C3Scroll eltern x y b h anker` (Inhalt in `.Body`, `0 0` liegt dort bei `x y`), `Connect-C3Pages navigation seiten`, `Add-C3Image eltern datei x y größe`, `Get-C3Right button`, `S px`. Hat das Programm schon eine Funktion `S`, bleibt sie bestehen.

Eigene Skalierung oder Schriftgröße: `$C3` aus `c3-theme.ps1` laden, bei Bedarf `$C3.Font.StylePt` ändern, `c3-winforms.cs` übersetzen, `[C3Ui.Theme]::Load($C3, 1.5, $true)` aufrufen und erst danach `c3-winforms.ps1` laden. Die Ladedatei setzt dann nichts zurück. `Theme.Load` gehört vor das erste Fenster.

## Ansehen und prüfen

```powershell
[C3Ui.Theme]::Load($C3, 1.5, $false)          # direkt nach der Ladedatei: 150 Prozent, ohne Transparenz
[C3Ui.Motion]::Enabled = $false               # reduzierte Bewegung
[C3Ui.Native]::Picture($form, 'bild.png')     # Bild des Fensters samt offenem Dialog, Menüs und Toasts sind eigene Fenster
```

Fenster außerhalb des Bildschirms gelten als verdeckt und zeigen keine Übergänge. Mit `[C3Ui.Motion]::Unseen = $true` laufen sie zum Prüfen trotzdem, und eigene Fenster von Dialogen bleiben außerhalb des Bildschirms. Dialoge nehmen dabei den Fokus, auch wenn ein anderes Programm vorne ist: nur in Tests setzen.

So lassen sich die Punkte der Abnahme prüfen, ohne Windows umzustellen. Für einen Test ohne Bedienung das Fenster mit `$form.Show()` statt `ShowDialog()` öffnen, kurz `[System.Windows.Forms.Application]::DoEvents()` in einer Schleife aufrufen und mit `PerformClick()` bedienen. Ein Dialog wartet auf Antwort, deshalb vorher mit `[C3Ui.Motion]::Later(500, { })` einen Schritt einplanen, der ihn schließt.

## Eigene Controls und Bewegung

Von `C3Interactive` ableiten: `Face` ist die sichtbare Fläche, `Hovered` und `Armed` der Zustand. Zeichnen mit `Draw` (`Fill`, `Stroke`, `Glass`, `Middle`, `Measure`), Farben und Maße aus `Theme`, Symbole mit `Icons.Paint`.

`Motion.Run(schlüssel, dauer, kurve, schritt)` führt einen Übergang von 0 nach 1 aus, `Motion.Repeat` eine Schleife, beide am besten mit dem Baustein davor: `Motion.Run(baustein, schlüssel, dauer, kurve, schritt)`. Dann ruhen sie, wenn ihn niemand sieht. Ob sich gerade etwas bewegen darf, sagt `Motion.Moves`. `Motion.Stop(schlüssel)` beendet beides. `Motion.Later(ms, aktion)` wartet einmalig. In einem Schritt nie einen Dialog öffnen, dafür gibt es `Motion.Post(aktion)`. Bei reduzierter Bewegung springt alles von selbst ans Ziel.
