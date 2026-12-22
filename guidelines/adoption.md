# Übernahme in ein Projekt

Das Design-System ist für alle C3yPTaX-Projekte verbindlich. Diese Anleitung gilt für Menschen und KI-Werkzeuge gleichermaßen.

## Neues Projekt

1. **Art wählen.** Programm in einem Windows-Fenster: `powershell` oder `csharp`. Alles im Browser oder in einer WebView: `web`.
2. **Dateien holen.** Im geklonten Design-System ausführen:

   ```
   python scripts/install.py <projekt>/c3 --fuer powershell --start
   ```

   Das Skript kopiert genau die nötigen Dateien, schreibt Version und Prüfsummen in `HERKUNFT.txt` und legt mit `--start` ein lauffähiges Grundgerüst neben den Ordner.
3. **Grundgerüst starten** und erst danach ausbauen. Läuft es nicht, liegt der Fehler nicht im eigenen Code.
4. **Referenz öffnen:** [ui/winforms.md](../ui/winforms.md) oder [ui/web.md](../ui/web.md). Dort steht jeder Baustein mit Aufruf.
5. **Regel im Projekt festhalten.** Diesen Absatz in die `AGENTS.md` oder `README.md` des Projekts übernehmen:

   ```
   Oberfläche: C3yPTaX Design System (github.com/C3yPTaX/C3-Design-System), Dateien in c3/, Stand in c3/HERKUNFT.txt.
   Vor jeder Änderung an der Oberfläche dort AGENTS.md lesen. Dateien in c3/ nie ändern, nur mit scripts/install.py erneuern.
   Farben, Maße, Schriften und Dauern nur aus $C3 oder den CSS-Variablen, Bausteine nur aus c3/.
   ```

Ohne Python: `c3-theme.ps1` aus `tokens/` und die beiden Dateien `c3-winforms` aus `ui/` in denselben Ordner legen. Für das Web `c3.css` aus `tokens/`, dazu `c3-ui.css` und `c3-ui.js` aus `ui/`.

## Bestehendes Projekt umstellen

Schrittweise, nach jedem Schritt muss das Programm starten:

1. Dateien holen wie oben, ohne `--start`. Hat das Programm noch kein Icon, `assets/icon/c3yptax.ico` dazulegen. Verhalten vorher notieren oder mit Tests absichern.
2. Eigene Farben, Schriften und Abstände durch Tokens ersetzen. Danach im Code nach Hex-Werten, `FromArgb` und `new Font` suchen, es darf nichts übrig bleiben.
3. Bausteine austauschen, eine Seite nach der anderen. Logik und Ereignisse bleiben unverändert.
4. Eigene Animationen und Timer für die Oberfläche entfernen.
5. Texte nach [writing.md](writing.md) durchsehen.
6. Abnahme nach der Liste in [AGENTS.md](../AGENTS.md).

| Bisher | Künftig | Beachten |
| --- | --- | --- |
| `Form` | `C3Window` | Eigene Titelleiste, `BackColor` und `AutoScaleMode` entfernen |
| `Panel`, `GroupBox` | `C3Card`, durchscheinend `C3Page` | Inhalt beginnt unter dem Titel bei 48 px |
| `Label` | `C3Text` | Feste Größe statt `AutoSize`, lange Texte mit `Wrap` |
| `Button` | `C3Button` | Eine Hauptaktion pro Bereich mit `Primary` |
| `TextBox` | `C3Field` | Text und Ereignisse über `.Box` |
| `ComboBox` | `C3Select` | `Items.Add` wird `Add`, `SelectedItem` wird `Selected` |
| `NumericUpDown` | `C3Number` | `DecimalPlaces` wird `Decimals`, `Increment` wird `Step`. Erst Grenzen, dann `Value` |
| `TrackBar` | `C3Slider` | `Scroll` wird `ValueChanged` |
| `CheckBox` | `C3Switch`, wenn es sofort wirkt, sonst `C3Check` | |
| `RadioButton` | `C3Radio`, bei zwei bis vier Ansichten `C3Tabs` mit `Segment` | |
| `TabControl` | `C3Tabs` und ein Bereich je Tab | `Connect-C3Pages` |
| `ListView`, `DataGridView` | `C3Table` | Zellen sind Text. `Rows.Clear()` wird `Clear()`, Sortieren per Spaltenkopf ist eingebaut. Anfangs ist nichts gewählt, keine Mehrfachauswahl |
| `ContextMenuStrip` | `C3Menu` | |
| `ToolTip` | `C3Tip.Set` | Nur an Bausteinen, nicht an `C3Text` |
| `ProgressBar` | Startet ein Button den Vorgang: `C3ProgressButton`. Sonst `C3Progress` | 0 bis 1 statt 0 bis 100 |
| `MessageBox` | `C3Dialog.Ask`, `C3Dialog.Tell`, bei Erfolg `C3Toast` | Vor dem ersten Fenster bleibt `MessageBox` erlaubt |
| `alert`, `confirm` | `C3.toast`, `C3.confirm` | `confirm` liefert ein Promise |

Fehlt ein Baustein, im Projekt von `C3Interactive` ableiten oder aus vorhandenen Klassen zusammensetzen. Brauchen ihn mehrere Projekte, gehört er ins Design-System.

## Häufige Fehler

**PowerShell**

- **Helfer oder Maße plötzlich falsch:** PowerShell unterscheidet `$T` und `$t` nicht. Wer `$t` selbst verwendet, schreibt `[C3Ui.Theme]::Label` statt `$T::Label`.
- **Umlaute kaputt:** Skripte mit Umlauten als UTF-8 mit BOM speichern. Windows PowerShell 5.1 liest sie sonst falsch.
- **Startet nur mit `powershell.exe`:** PowerShell 7 wird nicht unterstützt.
- **Variable im Ereignis leer:** Ein `Add_Click` in einer Funktion sieht deren Variablen nur, solange sie läuft. Was länger lebt, gehört nach `$script:`. Schreiben geht immer nur über `$script:`.
- **Werte nach dem Dialog leer:** `Wait()` räumt den Dialog auf. Eingaben im Klick auf die Hauptaktion in `$script:` sichern.
- **Falscher Startwert:** Eine normale Hashtable hat keine Reihenfolge. Bei `C3Number` und `C3Slider` `[ordered]@{ Maximum = 500; Value = 120 }` verwenden.
- **Zahlenfeld mit falschem Wert:** `Value` ist `decimal`. `[int]` rundet zur geraden Zahl, aus 2,5 wird 2. Zuweisen nur als Zahl: `'4,5'` als Zeichenkette ergibt 45.
- **Zeile fehlt in der Tabelle:** Zellen als Liste übergeben: `$table.AddRow('ok', [string[]]@('Name', 'Verbunden'))`.
- **Gespeicherte Liste wird falsch gelesen:** `@(Get-Content $datei -Raw | ConvertFrom-Json)` ergibt in 5.1 eine Liste in der Liste. Erst zuweisen, dann umwandeln: `$daten = Get-Content $datei -Raw | ConvertFrom-Json; $liste = @($daten)`.
- **Seltsame Ausgaben im Terminal:** Rückgaben der Helfer einer Variablen zuweisen oder mit `[void]` verwerfen.

**C#**

- **`CS0266` nach dem Wechsel auf 2.1.0:** `C3Number` rechnet mit `decimal` statt `int`. `int v = feld.Value;` wird `int v = (int)feld.Value;`. `Minimum`, `Maximum` und `Step` sind jetzt Eigenschaften und lassen sich nicht mehr mit `ref` übergeben.

**Windows allgemein**

- **Alles zu groß:** Maße zweimal skaliert. Entweder die Helfer oder `Theme.S`, nie beides, kein `AutoScaleMode`.
- **Fokusring abgeschnitten:** `SetBounds` statt `Place` verwendet, oder das Element klebt am Rand seines Behälters. Seiten mit `Add-C3Area` anlegen.
- **Fläche verdeckt eine andere:** Durchscheinende Controls dürfen sich nicht überlappen.
- **Oberfläche hängt:** Lange Arbeit in einen Runspace oder `Task` verlagern, Ergebnisse mit `BeginInvoke` zurückgeben. Während der Arbeit `Busy` oder `C3Progress` zeigen.
- **Start dauert:** Das Übersetzen kostet etwa eine halbe Sekunde. Wer ohnehin eine eigene DLL baut, übersetzt `c3-winforms.cs` mit und lädt die DLL vor `c3-winforms.ps1`. Die Ladedatei erkennt das und überspringt den Schritt.

**Web**

- **Glas wirkt grau:** `c3-lights` fehlt als erstes Element in `body`.
- **Ringe oder Kanten im Hintergrund:** `c3-ui.js` ist nicht geladen, oder die Fassung ist älter als 2.0.2. Keinen eigenen Verlauf über den Hintergrund legen.
- **Baustein reagiert nicht:** Nachträglich eingefügt, ohne `C3.init(element)`.
- **Symbol fehlt:** `c3-ui.js` ist nicht geladen oder der Name stimmt nicht. `C3.icon` meldet unbekannte Namen.
- **Markierung bleibt stehen:** Zustand als Klasse gesetzt statt über `aria-selected`, `aria-pressed` oder `aria-current`.
- **Formular lädt die Seite neu:** `type="button"` fehlt.
- **Seite läuft am Handy über:** Tabelle ohne `c3-table-wrap`.

## Aktualisieren

```
python scripts/install.py <projekt>/c3 --pruefen
python scripts/install.py <projekt>/c3
```

`--pruefen` meldet veraltete und von Hand geänderte Dateien, ohne etwas zu ändern. Die Art merkt sich `HERKUNFT.txt`. Von Hand geänderte Dateien überschreibt das Skript nur mit `--ersetzen`. Danach das Programm nach der Abnahmeliste prüfen. Die Version steht in der Datei `VERSION` und folgt dem Muster Haupt, Neben, Fehler: Eine neue Hauptversion kann Anpassungen im Projekt verlangen.
