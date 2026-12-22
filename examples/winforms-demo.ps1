# C3yPTaX Design System: WinForms-Beispiel
#
# Zeigt alle Bausteine aus ui/c3-winforms.cs in einem nativen Windows-Fenster, dazu die Bewegungen
# aus guidelines/motion.md. Die Seiten entsprechen der Web-Vorschau in preview.html.
#
# Start unter Windows mit Windows PowerShell 5.1:
#   powershell -ExecutionPolicy Bypass -File .\examples\winforms-demo.ps1

. "$PSScriptRoot\..\ui\c3-winforms.ps1"
$md = $C3.Size.Control.Md

# Fenster --------------------------------------------------------------------------

$form = New-C3Window 'C3 Manager' 900 492 "$PSScriptRoot\..\assets\icon\c3yptax.ico"

# Seitenleiste. Logo, Symbole, Überschrift und Status beginnen auf derselben Linie.
$side = Add-C3Card $form '' 16 16 $C3.Size.Sidebar 460 'Top, Bottom, Left'
[void](Add-C3Image $side "$PSScriptRoot\..\assets\icon\c3yptax-icon-128.png" 20 12 40)
[void](Add-C3Text $side 'C3 Manager' $T::Heading 'text' 72 16 116 32)
[void](Add-C3Text $side 'Anwendung' $T::Caption '' 20 64 160 16)

$nav = Add-C3 $side 'C3Nav' @{}
$nav.Add('Übersicht', 'grid'); $nav.Add('Profile', 'layers'); $nav.Add('Bausteine', 'blocks'); $nav.Add('Einrichtung', 'device'); $nav.Add('Bewegung', 'motion'); $nav.Add('Einstellungen', 'settings')
Set-C3Bounds $nav 8 88 184 ($nav.FitHeight / $T::Scale)

$status = Add-C3 $side 'C3Status' @{ Text = 'Verbunden'; Info = 'Version 2.0' }
Set-C3Bounds $status 20 424 160 20 'Bottom, Left'

$pages = foreach ($p in @(
        @('Übersicht', 'Profile, Geräte und letzte Aktivitäten'), @('Profile', 'Suchen, filtern und bearbeiten'),
        @('Bausteine', 'Alle Bedienelemente mit ihren Zuständen'), @('Einrichtung', 'Gerät wählen, verbinden und mitlesen'), @('Bewegung', 'Die Interaktionen zum Ausprobieren'),
        @('Einstellungen', 'Änderungen gelten sofort'))) {
    $page = Add-C3Area $form 240 0 660 492
    [void](Add-C3Text $page $p[0] $T::Display 'text' 0 16 400 28)
    [void](Add-C3Text $page $p[1] $T::Body 'secondary' 0 44 400 20)
    $page
}
$pageHome, $pageProfiles, $pageParts, $pageSetup, $pageMotion, $pageOptions = $pages

# Übersicht ------------------------------------------------------------------------

$stats = Add-C3 $pageHome 'C3Stats' @{}
$stats.Add('Profile', '14', '3 Entwürfe', '')
$stats.Add('Verbundene Geräte', '1 von 3', 'Controller A aktiv', '')
$stats.Add('Letzte Synchronisierung', '09:42', 'Erfolgreich', 'ok')
Set-C3Bounds $stats 0 80 644 88 'Top, Left, Right'

$list = Add-C3 $pageHome 'C3List' @{ Title = 'Zuletzt geändert' }
$list.Add('Standardprofil', 'Verbunden', 'ok', 'Heute, 09:42')
$list.Add('Präzision', 'Getrennt', '', 'Gestern, 18:10')
$list.Add('Streaming', 'Firmware veraltet', 'warn', '12. Nov.')
$list.Add('Testlauf', 'Entwurf', '', '8. Nov.')
$list.Add('Aufnahme', 'Getrennt', '', '5. Nov.')
$list.Add('Schreibtisch', 'Getrennt', '', '2. Nov.')
Set-C3Bounds $list 0 180 356 296 'Top, Left, Right'

$card = Add-C3Card $pageHome 'Neues Profil' 368 180 276 192 'Top, Right'
[void](Add-C3Text $card 'Profilname' $T::Label 'secondary' 16 48 244 18)
$field = Add-C3 $card 'C3Field' @{ Placeholder = 'Zum Beispiel Turnier' }
Set-C3Bounds $field 16 70 244 $md
$field.Box.MaxLength = 18
$field.Box.AccessibleName = 'Profilname'
$hint = Add-C3 $card 'C3Hint' @{}
Set-C3Bounds $hint 16 108 244 20
$hintText = 'Später jederzeit änderbar.'
$hint.Show($hintText, '')
# Beide Buttons gleich breit, zusammen so breit wie das Feld
$btnCancel = Add-C3Button $card 'Abbrechen' 'Secondary' '' 16 144 118
$btnSave = Add-C3Button $card 'Profil anlegen' 'Primary' '' 142 144 118

$device = Add-C3Card $pageHome 'Controller A' 368 384 276 92 'Top, Right'
$deviceStatus = Add-C3 $device 'C3Status' @{ Text = 'Verbunden'; Info = 'Firmware 2.4.1' }
Set-C3Bounds $deviceStatus 16 54 244 20

function Update-C3Count {
    $stats.Set(0, "$($script:profiles)")
    $nav.SetCount(1, "$($script:profiles)")
}
function Add-C3Profile([string]$name, [string]$device = 'Kein Gerät') {
    $script:profiles++
    $list.Prepend($name, 'Neu', 'info', 'Gerade eben')
    $table.Prepend('info', $name, $device, 'Neu', 'Gerade eben')
    Update-C3Count
}

$btnSave.Add_Click({
    $name = $field.Box.Text.Trim()
    if (-not $name) {
        $field.Error = $true
        $hint.Show('Bitte einen Namen eingeben.', 'error')
        [void]$field.Box.Focus()
        return
    }
    Add-C3Profile $name
    $field.Box.Clear()
    $hint.Show('Das Profil wurde angelegt.', 'ok')
})
$btnCancel.Add_Click({ $field.Error = $false; $field.Box.Clear(); $hint.Show($hintText, '') })
# Sobald wieder ein Name im Feld steht, verschwindet die Meldung
$field.Box.Add_TextChanged({ if ($field.Box.Text.Trim()) { $field.Error = $false; $hint.Show($hintText, '') } })
$field.Box.Add_KeyDown({ param($s, $e)
    if ($e.KeyCode -eq 'Return') { $e.SuppressKeyPress = $true; $btnSave.PerformClick() }
    if ($e.KeyCode -eq 'Escape') { $e.SuppressKeyPress = $true; $btnCancel.PerformClick() }
})

# Profile --------------------------------------------------------------------------

$search = Add-C3 $pageProfiles 'C3Field' @{ Placeholder = 'Profile durchsuchen'; Icon = 'search'; Pill = $true }
Set-C3Bounds $search 0 80 200 $md
$search.Box.AccessibleName = 'Profile durchsuchen'
$filter = Add-C3 $pageProfiles 'C3Select' @{ AccessibleName = 'Status' }
foreach ($o in 'Alle Status', 'Verbunden', 'Getrennt', 'Entwurf', 'Firmware veraltet') { $filter.Add($o) }
Set-C3Bounds $filter 208 80 156 $md
$btnExport = Add-C3Button $pageProfiles 'Exportieren' 'Secondary' 'download' 0 80
$btnNew = Add-C3Button $pageProfiles 'Neues Profil' 'Primary' 'plus' 0 80
$btnNew.Left = (S 652) - $btnNew.Width + (S 4); $btnNew.Anchor = 'Top, Right'
$btnExport.Left = $btnNew.Left - $btnExport.Width; $btnExport.Anchor = 'Top, Right'

$table = Add-C3 $pageProfiles 'C3Table' @{}
$table.AddColumn('Name', 30, $false, $false); $table.AddColumn('Gerät', 21, $false, $false)
$table.AddColumn('Status', 27, $true, $false); $table.AddColumn('Geändert', 22, $false, $true)
$rows = @(
    @('ok', 'Standardprofil', 'Verbunden', 'Controller A', 'Heute, 09:42'), @('', 'Präzision', 'Getrennt', 'Controller B', 'Gestern, 18:10'),
    @('warn', 'Streaming', 'Firmware veraltet', 'Controller C', '12. Nov.'), @('', 'Testlauf', 'Entwurf', 'Kein Gerät', '8. Nov.'),
    @('', 'Aufnahme', 'Getrennt', 'Controller B', '5. Nov.'), @('', 'Schreibtisch', 'Getrennt', 'Controller A', '2. Nov.'),
    @('', 'Rennspiel', 'Getrennt', 'Controller A', '30. Okt.'), @('', 'Nachtmodus', 'Entwurf', 'Kein Gerät', '27. Okt.'),
    @('', 'Zweitgerät', 'Getrennt', 'Controller B', '21. Okt.'), @('warn', 'Werkstatt', 'Firmware veraltet', 'Controller C', '18. Okt.'),
    @('', 'Unterwegs', 'Getrennt', 'Controller A', '11. Okt.'), @('', 'Vorführung', 'Getrennt', 'Controller B', '4. Okt.'),
    @('', 'Vorlage', 'Entwurf', 'Kein Gerät', '1. Okt.'), @('', 'Sicherung', 'Getrennt', 'Controller A', '24. Sept.'))
foreach ($r in $rows) { $table.AddRow($r[0], [string[]]@($r[1], $r[3], $r[2], $r[4])) }
Set-C3Bounds $table 0 124 644 324 'Top, Bottom, Left, Right'
$count = Add-C3Text $pageProfiles "$($table.Count) Profile" $T::Caption '' 0 456 300 20
$count.Anchor = 'Bottom, Left'
$table.Add_ViewChanged({ $count.Text = $(if ($table.Count -eq 1) { '1 Profil' } else { "$($table.Count) Profile" }) })
$script:profiles = $rows.Count
Update-C3Count

$applyFilter = { $table.Filter($search.Box.Text.Trim(), $(if ($filter.SelectedIndex -gt 0) { $filter.Selected } else { '' })) }
$search.Box.Add_TextChanged($applyFilter)
$filter.Add_SelectedChanged($applyFilter)

function Remove-C3Profile {
    $name = $table.SelectedName
    if (-not $name) { return }
    if (-not [C3Ui.C3Dialog]::Ask($form, 'Profil löschen?', "Das Profil $name wird dauerhaft entfernt. Das lässt sich nicht rückgängig machen.", 'Löschen', $true)) { return }
    $table.RemoveSelected()
    $list.Remove($name)
    $script:profiles--
    Update-C3Count
    [C3Ui.C3Toast]::Show($form, 'ok', 'Gelöscht', "Das Profil $name wurde entfernt.")
}
$rowMenu = New-Object C3Ui.C3Menu
$rowMenu.Add('Duplizieren', 'copy', '', [Action] { Add-C3Profile "$($table.SelectedName) 2" })
$rowMenu.Add('Exportieren', 'download', '', [Action] { $btnExport.PerformClick() })
$rowMenu.AddRule()
$rowMenu.AddDanger('Löschen', 'trash', [Action] { Remove-C3Profile })
$table.Add_MenuRequested([Action[System.Drawing.Point]] { param($at) $rowMenu.ShowAt($table, $at) })
$table.Add_KeyDown({ param($s, $e) if ($e.KeyCode -eq 'Delete') { Remove-C3Profile } })

$btnExport.Add_Click({
    $btnExport.Busy = $true
    [void][C3Ui.Motion]::Later(1600, [Action] {
        $btnExport.Busy = $false
        [C3Ui.C3Toast]::Show($form, 'ok', 'Export fertig', "$($table.Count) Profile wurden gespeichert.")
    })
})

function Show-C3NewProfile {
    $d = New-Object C3Ui.C3Dialog $form, 'Neues Profil', 'Das Profil kann später jederzeit geändert werden.', 460, 172
    $y = $d.ContentTop
    [void](Add-C3Text $d.Body 'Name' $T::Label 'secondary' 16 ($y + 8) 428 18)
    $name = Add-C3 $d.Body 'C3Field' @{ Placeholder = 'Zum Beispiel Turnier' }
    Set-C3Bounds $name 16 ($y + 30) 428 $md
    $name.Box.MaxLength = 18; $name.Box.AccessibleName = 'Name'
    [void](Add-C3Text $d.Body 'Gerät' $T::Label 'secondary' 16 ($y + 74) 428 18)
    $pick = Add-C3 $d.Body 'C3Select' @{ AccessibleName = 'Gerät' }
    foreach ($o in 'Controller A', 'Controller B', 'Controller C') { $pick.Add($o) }
    Set-C3Bounds $pick 16 ($y + 96) 428 $md
    $standard = Add-C3 $d.Body 'C3Check' @{ Text = 'Als Standard verwenden'; Checked = $true }
    Set-C3Bounds $standard 16 ($y + 140) ($standard.FitWidth() / $T::Scale) 24
    $ok = New-Object C3Ui.C3Button; $ok.Text = 'Profil anlegen'; $ok.Kind = 'Primary'
    $no = New-Object C3Ui.C3Button; $no.Text = 'Abbrechen'
    $ok.Add_Click({
        $script:newName = $name.Box.Text.Trim(); $script:newDevice = $pick.Selected
        if ($script:newName) { $d.CloseDialog($true) } else { $name.Error = $true; [void]$name.Box.Focus() }
    })
    $no.Add_Click({ $d.CloseDialog($false) })
    $name.Box.Add_TextChanged({ $name.Error = $false; $d.KeepOpen = [bool]$name.Box.Text.Trim() })
    $name.Box.Add_KeyDown({ param($s, $e) if ($e.KeyCode -eq 'Return') { $e.SuppressKeyPress = $true; $ok.PerformClick() } })
    $d.AddAction($ok); $d.AddAction($no)
    if ($d.Wait()) {
        Add-C3Profile $script:newName $script:newDevice
        [C3Ui.C3Toast]::Show($form, 'ok', 'Profil angelegt', "$($script:newName) wurde hinzugefügt.")
    }
}
$btnNew.Add_Click({ Show-C3NewProfile })

# Bausteine ------------------------------------------------------------------------

$tabs = Add-C3 $pageParts 'C3Tabs' @{}
foreach ($o in 'Buttons', 'Formulare', 'Rückmeldung', 'Dialoge') { $tabs.Add($o) }
Set-C3Bounds $tabs 0 80 ($tabs.FitWidth() / $T::Scale) $md
$parts = 1..4 | ForEach-Object { Add-C3Area $pageParts 0 124 660 368 }
$partButtons, $partForms, $partStates, $partDialogs = $parts

# Buttons
$c = Add-C3Card $partButtons 'Arten' 0 0 644 104 'Top, Left, Right'
$b = Add-C3Button $c 'Speichern' 'Primary' '' 16 56
$b = Add-C3Button $c 'Bearbeiten' 'Secondary' '' ((Get-C3Right $b) + 8) 56
$b = Add-C3Button $c 'Zurück' 'Ghost' '' ((Get-C3Right $b) + 8) 56
$b = Add-C3Button $c 'Löschen' 'Danger' 'trash' ((Get-C3Right $b) + 8) 56
$b = Add-C3Button $c 'Gesperrt' 'Secondary' '' ((Get-C3Right $b) + 8) 56
$b.Enabled = $false
$link = Add-C3 $c 'C3Link' @{ Text = 'Anleitung öffnen' }
Set-C3Bounds $link ((Get-C3Right $b) + 16) 60 ($link.FitWidth() / $T::Scale) 24

$c = Add-C3Card $partButtons 'Größen' 0 116 316 112
$b = Add-C3Button $c 'Klein' 'Secondary' '' 16 62 0 $C3.Size.Control.Sm
$b = Add-C3Button $c 'Normal' 'Secondary' '' ((Get-C3Right $b) + 8) 60
$b = Add-C3Button $c 'Groß' 'Secondary' '' ((Get-C3Right $b) + 8) 56 0 $C3.Size.Control.Lg

$c = Add-C3Card $partButtons 'Mit Symbol' 328 116 316 112 'Top, Left, Right'
$x = 16
foreach ($o in @(@('refresh', 'Neu laden'), @('copy', 'Kopieren'), @('edit', 'Bearbeiten'))) {
    $b = Add-C3Button $c '' 'Ghost' $o[0] $x 60 $md
    [C3Ui.C3Tip]::Set($b, $o[1])
    $x += $md + 4
}
$btnBusy = Add-C3Button $c 'Neu laden' 'Secondary' 'refresh' ($x + 8) 60
$btnBusy.Add_Click({ $btnBusy.Busy = $true; [void][C3Ui.Motion]::Later(2000, [Action] { $btnBusy.Busy = $false }) })

$c = Add-C3Card $partButtons 'Umschalten' 0 240 316 112
$seg = Add-C3 $c 'C3Tabs' @{ Style = 'Segment' }
foreach ($o in 'Tag', 'Woche', 'Monat') { $seg.Add($o) }
Set-C3Bounds $seg 16 60 ($seg.FitWidth() / $T::Scale) $C3.Size.Control.Sm

$c = Add-C3Card $partButtons 'Tabs mit Linie' 328 240 316 112 'Top, Left, Right'
$lineTabs = Add-C3 $c 'C3Tabs' @{ Style = 'Line' }
foreach ($o in 'Allgemein', 'Geräte', 'Verlauf') { $lineTabs.Add($o) }
Set-C3Bounds $lineTabs 16 52 284 40 'Top, Left, Right'

# Formulare
$c = Add-C3Card $partForms 'Eingaben' 0 0 316 352
[void](Add-C3Text $c 'Name' $T::Label 'secondary' 16 48 284 18)
$f1 = Add-C3 $c 'C3Field' @{ Placeholder = 'Zum Beispiel Turnier' }
Set-C3Bounds $f1 16 70 284 $md
[void](Add-C3Text $c 'Adresse' $T::Label 'secondary' 16 114 284 18)
$f2 = Add-C3 $c 'C3Field' @{ Error = $true }
$f2.Box.Text = '192.168.0'
Set-C3Bounds $f2 16 136 284 $md
$h2 = Add-C3 $c 'C3Hint' @{}
$h2.Show('Es fehlt der letzte Block.', 'error')
Set-C3Bounds $h2 16 172 284 20
# Geprüft wird beim Verlassen, behoben verschwindet die Meldung sofort
$isAddress = { $f2.Box.Text -match '^\d{1,3}(\.\d{1,3}){3}$' }
$f2.Box.Add_TextChanged({ if (& $isAddress) { $f2.Error = $false; $h2.Show('Die Adresse ist gültig.', 'ok') } })
$f2.Box.Add_LostFocus({ if (-not (& $isAddress)) { $f2.Error = $true; $h2.Show('Es fehlt der letzte Block.', 'error') } })
[void](Add-C3Text $c 'Notiz' $T::Label 'secondary' 16 204 284 18)
$f3 = Add-C3 $c 'C3Field' @{ Multiline = $true }
$f3.Box.Text = "Für Turniere am Wochenende.`r`nEmpfindlichkeit vorher prüfen."
Set-C3Bounds $f3 16 226 284 66
$f4 = Add-C3 $c 'C3Field' @{ Secret = $true; Placeholder = 'Passwort' }
$f4.Box.Text = 'Beispielwort'
$f4.Box.AccessibleName = 'Passwort'
Set-C3Bounds $f4 16 304 138 $md
$f5 = Add-C3 $c 'C3Field' @{ Enabled = $false }
$f5.Box.Text = 'Gesperrt'
Set-C3Bounds $f5 162 304 138 $md

$c = Add-C3Card $partForms 'Auswahl' 328 0 316 352 'Top, Left, Right'
[void](Add-C3Text $c 'Gerät' $T::Label 'secondary' 16 48 138 18)
$s1 = Add-C3 $c 'C3Select' @{ AccessibleName = 'Gerät' }
foreach ($o in 'Controller A', 'Controller B', 'Controller C') { $s1.Add($o) }
Set-C3Bounds $s1 16 70 138 $md
[void](Add-C3Text $c 'Haltezeit' $T::Label 'secondary' 162 48 138 18)
$n1 = Add-C3 $c 'C3Number' ([ordered]@{ Maximum = 30; Step = 0.1; Decimals = 1; Unit = 's'; Value = 0.8 })
$n1.Box.AccessibleName = 'Haltezeit in Sekunden'
Set-C3Bounds $n1 162 70 138 $md
[void](Add-C3Text $c 'Empfindlichkeit' $T::Label 'secondary' 16 114 200 18)
$sv = Add-C3Text $c '60 %' $T::Label 'text' 220 114 80 18
$sv.End = $true
$sl = Add-C3 $c 'C3Slider' @{ Value = 60; AccessibleName = 'Empfindlichkeit' }
Set-C3Bounds $sl 16 136 284 24
$sl.Add_ValueChanged({ $sv.Text = "$($sl.Value) %" })
$y = 176
foreach ($o in @(@('Beim Start laden', $true), @('Ton abspielen', $false))) {
    $k = Add-C3 $c 'C3Check' @{ Text = $o[0]; Checked = $o[1] }
    Set-C3Bounds $k 16 $y ($k.FitWidth() / $T::Scale) 24
    $y += 28
}
$k = Add-C3 $c 'C3Check' @{ Text = 'Gesperrt'; Checked = $true; Enabled = $false }
Set-C3Bounds $k 180 176 ($k.FitWidth() / $T::Scale) 24
$rule = Add-C3 $c 'C3Rule' @{}
Set-C3Bounds $rule 16 244 284 1 'Top, Left, Right'
$y = 256
foreach ($o in 'Schnell', 'Ausgewogen', 'Sparsam') {
    $k = Add-C3 $c 'C3Radio' @{ Text = $o }
    Set-C3Bounds $k 16 $y ($k.FitWidth() / $T::Scale) 24
    if ($o -eq 'Ausgewogen') { $k.Checked = $true }
    $y += 28
}

# Rückmeldung
$c = Add-C3Card $partStates 'Fortschritt' 0 0 316 208
[void](Add-C3Text $c 'Firmware wird übertragen' $T::Body 'secondary' 16 52 220 18)
$pv = Add-C3Text $c '40 %' $T::Label 'text' 240 52 60 18
$pv.End = $true
$pb = Add-C3 $c 'C3Progress' @{ Value = 0.4 }
Set-C3Bounds $pb 16 78 284 4
[void](Add-C3Text $c 'Geräte werden gesucht' $T::Body 'secondary' 16 98 284 18)
$pe = Add-C3 $c 'C3Progress' @{ Endless = $true }
Set-C3Bounds $pe 16 124 284 4
$sp = Add-C3 $c 'C3Spinner' @{ Text = 'Wird geprüft' }
Set-C3Bounds $sp 16 160 110 24
$btnStep = Add-C3Button $c 'Weiter' 'Secondary' '' 0 156
$btnStep.Left = (S 300) - $btnStep.Width + (S 4)
$btnStep.Add_Click({
    $pb.Value = $(if ($pb.Value -ge 1) { 0 } else { $pb.Value + 0.2 })
    $pv.Text = "$([Math]::Round($pb.Value * 100)) %"
})

$c = Add-C3Card $partStates 'Status' 0 220 316 132
$x = 16; $y = 56
foreach ($o in @(@('ok', 'Verbunden'), @('warn', 'Firmware veraltet'), @('error', 'Fehler beim Lesen'), @('', 'Getrennt'))) {
    $k = Add-C3 $c 'C3Status' @{ Text = $o[1]; Ink = 'secondary' }
    $k.Tone = $o[0]
    Set-C3Bounds $k $x $y 140 24
    if ($x -eq 16) { $x = 160 } else { $x = 16; $y += 32 }
}

$c = Add-C3Card $partStates 'Hinweise' 328 0 316 208 'Top, Left, Right'
$y = 48
foreach ($o in @(@('info', 'Neue Firmware', 'Version 2.5 steht bereit.'), @('warn', 'Akku fast leer', 'Noch etwa zehn Minuten.'))) {
    $k = Add-C3 $c 'C3Alert' @{ Tone = $o[0]; Title = $o[1]; Text = $o[2] }
    Set-C3Bounds $k 16 $y 284 64 'Top, Left, Right'
    $y += 72
}
$c = Add-C3Card $partStates 'Toasts' 328 220 316 132 'Top, Left, Right'
$b = Add-C3Button $c 'Erfolg' 'Secondary' 'ok' 16 60
$b.Tone = 'ok'
$b.Add_Click({ [C3Ui.C3Toast]::Show($form, 'ok', 'Gespeichert', 'Das Profil ist aktuell.') })
$b = Add-C3Button $c 'Fehler' 'Secondary' 'error' ((Get-C3Right $b) + 8) 60
$b.Tone = 'error'
$b.Add_Click({ [C3Ui.C3Toast]::Show($form, 'error', 'Verbindung verloren', 'Prüfe das Kabel und verbinde das Gerät neu.') })

# Dialoge
$c = Add-C3Card $partDialogs 'Dialoge' 0 0 316 172
$answer = Add-C3Text $c 'Noch keine Antwort' $T::Caption '' 16 140 284 20
$b = Add-C3Button $c 'Rückfrage' 'Secondary' '' 16 56
$b.Add_Click({
    $yes = [C3Ui.C3Dialog]::Ask($form, 'Profil löschen?', 'Das Profil wird dauerhaft entfernt. Verbundene Geräte wechseln zum Standardprofil.', 'Löschen', $true)
    $answer.Text = $(if ($yes) { 'Antwort: Löschen' } else { 'Antwort: Abbrechen' })
})
$b = Add-C3Button $c 'Hinweis' 'Secondary' '' ((Get-C3Right $b) + 8) 56
$b.Add_Click({ [C3Ui.C3Dialog]::Tell($form, 'Neustart nötig', 'Die neue Firmware wird beim nächsten Start aktiv.'); $answer.Text = 'Hinweis gelesen' })
$b = Add-C3Button $c 'Formular' 'Secondary' '' ((Get-C3Right $b) + 8) 56
$b.Add_Click({ Show-C3NewProfile })

$b = Add-C3Button $c 'Mit Ablaufzeit' 'Secondary' 'clock' 16 96
$b.Add_Click({
    $how = [C3Ui.C3Dialog]::Countdown($form, 'Gerät neu starten?', 'Der Neustart beginnt in {0} Sekunden von selbst.', 'Jetzt neu starten', 10, $false)
    $answer.Text = $(switch ("$how") { 'Confirmed' { 'Antwort: sofort' } 'Elapsed' { 'Zeit abgelaufen' } default { 'Antwort: Abbrechen' } })
})
$longText = @'
Neu in dieser Version:

Profile lassen sich jetzt als Datei sichern und auf einem anderen PC einlesen. Vorhandene Profile mit gleichem Namen bleiben erhalten.

Die Verbindung zum Gerät wird nach dem Ruhezustand von selbst wieder aufgebaut. Dauert das länger als zehn Sekunden, erscheint ein Hinweis.

Die Liste der Geräte zeigt den Stand der Firmware. Veraltete Geräte lassen sich dort direkt aktualisieren.

Das Protokoll merkt sich die letzten sieben Tage. Ältere Einträge fallen von selbst weg.

Behoben:

Nach dem Umbenennen eines Profils sprang die Auswahl an den Anfang der Liste. Beim Export fehlten Umlaute im Dateinamen.
'@
$b = Add-C3Button $c 'Drei Buttons' 'Secondary' '' ((Get-C3Right $b) + 8) 96
$b.Add_Click({
    $pick = [C3Ui.C3Dialog]::Choose($form, 'Version 2.5 installieren?', $longText, @('Installieren', 'Beim Beenden', 'Später'))
    $answer.Text = "Antwort: $(@('keine', 'Installieren', 'Beim Beenden', 'Später')[$pick + 1])"
})

$c = Add-C3Card $partDialogs 'Aufklappen' 0 184 316 168
$acc = Add-C3 $c 'C3Accordion' @{}
$acc.Add('Erweiterte Optionen', 'Hier stehen Einstellungen, die man selten braucht.')
$acc.Add('Protokoll', 'Die letzten Ereignisse werden sieben Tage aufbewahrt.')
$acc.Add('Diagnose', 'Prüft Kabel, Treiber und Firmware.')
Set-C3Bounds $acc 16 40 284 124

$c = Add-C3Card $partDialogs '' 328 0 316 352 'Top, Left, Right'
$empty = Add-C3 $c 'C3Empty' @{ Icon = 'layers'; Title = 'Noch keine Profile'; Text = 'Lege ein Profil an, um schnell zu wechseln.' }
Set-C3Bounds $empty 0 60 316 160 'Top, Left, Right'
$b = Add-C3Button $c 'Profil anlegen' 'Primary' 'plus' 0 228
$b.Left = [int](((S 316) - $b.Width) / 2); $b.Anchor = 'Top'
$b.Add_Click({ Show-C3NewProfile })

Connect-C3Pages $tabs $parts

# Einrichtung ----------------------------------------------------------------------

$steps = Add-C3 $pageSetup 'C3Steps' @{}
foreach ($o in 'Gerät wählen', 'Verbinden', 'Firmware prüfen', 'Fertig') { $steps.Add($o) }
$steps.Active = 0
Set-C3Bounds $steps 0 84 644 48 'Top, Left, Right'

# Karten im selben Behälter gehören zusammen, deshalb liegen sie auf einer eigenen Fläche
$choices = Add-C3Area $pageSetup 0 148 316 268
$choices.Visible = $true
$y = 0
foreach ($o in @(
        @{ Text = 'Controller A'; Sub = 'Firmware 2.4.1'; Status = 'Bereit'; Tone = 'ok'; Icon = 'device'; Badge = 'Neu' },
        @{ Text = 'Controller B'; Sub = 'Firmware 2.4.1'; Status = 'Getrennt'; Icon = 'device' },
        @{ Text = 'Controller C'; Sub = 'Firmware 2.2.0'; Icon = 'device'; Locked = 'Erst Firmware aktualisieren' })) {
    $k = Add-C3 $choices 'C3Choice' $o
    Set-C3Bounds $k 0 $y 316 80
    $y += 88
}
$choices.Controls[0].Checked = $true

$log = Add-C3 $pageSetup 'C3Log' @{}
Set-C3Bounds $log 328 148 316 256 'Top, Bottom, Left, Right'
$btnConnect = Add-C3Button $pageSetup 'Verbinden' 'Primary' '' 0 420
$btnConnect.Anchor = 'Bottom, Left'
$btnClear = Add-C3Button $pageSetup 'Leeren' 'Ghost' 'trash' 0 420
$btnClear.Left = (S 644) - $btnClear.Width + (S 4); $btnClear.Anchor = 'Bottom, Right'
$btnClear.Add_Click({ $log.Clear() })

$script:setup = 0
$setupTimer = New-Object System.Windows.Forms.Timer
$setupTimer.Interval = 900
$setupTimer.Add_Tick({
    $script:setup++
    $steps.Active = [Math]::Min(4, $script:setup + 1)
    switch ($script:setup) {
        1 { $log.Add('ok', "$($script:chosen.Text) ist verbunden.") }
        2 { $log.Add('warn', 'Es gibt eine neuere Firmware. Die Verbindung klappt trotzdem, manche Funktionen fehlen aber.') }
        3 { $log.Add('ok', 'Einrichtung fertig.'); $setupTimer.Stop(); $script:chosen.Loading = $false; $btnConnect.Enabled = $true }
    }
})
$btnConnect.Add_Click({
    $script:chosen = $choices.Controls | Where-Object { $_.Checked }
    $script:setup = 0
    $btnConnect.Enabled = $false; $script:chosen.Loading = $true
    $steps.Active = 1
    $log.Add('info', "Verbindung zu $($script:chosen.Text) wird aufgebaut.")
    $setupTimer.Start()
})

# Bewegung -------------------------------------------------------------------------

[void](Add-C3Text $pageMotion 'Reduzierte Bewegung' $T::Body 'secondary' 460 28 140 24)
$calm = Add-C3 $pageMotion 'C3Switch' @{ AccessibleName = 'Reduzierte Bewegung'; Checked = -not [C3Ui.Motion]::Enabled }
Set-C3Bounds $calm 608 30 36 20

$c = Add-C3Card $pageMotion 'Schalter' 0 80 206 192
$y = 56
foreach ($o in @(@('Vibration', $true), @('Automatik', $false), @('Ton', $true))) {
    [void](Add-C3Text $c $o[0] $T::Body 'text' 16 $y 120 20)
    $k = Add-C3 $c 'C3Switch' @{ AccessibleName = $o[0]; Checked = $o[1] }
    Set-C3Bounds $k 154 $y 36 20
    $y += 40
}

$c = Add-C3Card $pageMotion 'Halten' 218 80 208 192
$holdText = Add-C3Text $c 'Ein kurzer Klick fragt stattdessen nach.' $T::Caption '' 16 48 176 36 -wrap
$hold = Add-C3 $c 'C3HoldButton' @{ Text = 'Zum Löschen halten' }
Set-C3Bounds $hold 16 144 176 $md
$hold.Add_Held({ [C3Ui.C3Toast]::Show($form, 'ok', 'Gelöscht', 'Das Profil Testlauf wurde entfernt.') })
$hold.Add_Click({
    if ([C3Ui.C3Dialog]::Ask($form, 'Profil löschen?', 'Das Profil Testlauf wird dauerhaft entfernt. Das lässt sich nicht rückgängig machen.', 'Löschen', $true)) {
        [C3Ui.C3Toast]::Show($form, 'ok', 'Gelöscht', 'Das Profil Testlauf wurde entfernt.')
    }
})

$c = Add-C3Card $pageMotion 'Button wird Fortschritt' 438 80 206 192
[void](Add-C3Text $c 'Jeder zweite Versuch schlägt zur Probe fehl.' $T::Caption '' 16 48 174 36 -wrap)
$run = Add-C3 $c 'C3ProgressButton' @{ Text = 'Installieren'; DoneText = 'Installiert'; Primary = $true }
Set-C3Bounds $run 16 144 174 $md
$script:tries = 0
$runTimer = New-Object System.Windows.Forms.Timer
$runTimer.Interval = 260
$runTimer.Add_Tick({
    if ($script:tries % 2 -eq 0 -and $run.Progress -ge 0.55) { $runTimer.Stop(); $run.Fail(); return }
    if ($run.Progress -ge 0.99) { $runTimer.Stop(); $run.Finish(); return }
    $run.Progress = $run.Progress + 0.13
})
$run.Add_Click({ if ($run.State -eq 'done') { return }; $script:tries++; $run.Start(); $runTimer.Start() })

$skeleton = Add-C3 $pageMotion 'C3List' @{ Title = 'Skeleton' }
$skeleton.Add('Controller A', 'Verbunden', 'ok', '2.4.1')
$skeleton.Add('Controller B', 'Getrennt', '', '2.4.1')
$skeleton.Add('Controller C', 'Veraltet', 'warn', '2.2.0')
Set-C3Bounds $skeleton 0 284 316 192
$btnLoad = Add-C3Button $skeleton 'Neu laden' 'Ghost' 'refresh' 0 10 0 $C3.Size.Control.Sm
$btnLoad.Left = (S 304) - $btnLoad.Width + (S 4)
$btnLoad.Add_Click({
    $btnLoad.Enabled = $false; $skeleton.Loading = $true
    [void][C3Ui.Motion]::Later(2200, [Action] { $skeleton.Loading = $false; $btnLoad.Enabled = $true })
})

$c = Add-C3Card $pageMotion 'Tabs und Menü' 328 284 316 192
$mt = Add-C3 $c 'C3Tabs' @{}
foreach ($o in 'Tasten', 'Sticks', 'Licht') { $mt.Add($o) }
Set-C3Bounds $mt 16 52 ($mt.FitWidth() / $T::Scale) $md
$mtText = foreach ($o in 'Belegung der Tasten ändern.', 'Totzone und Kurve einstellen.', 'Farbe und Helligkeit wählen.') {
    $a = Add-C3 $c 'C3Page' @{ Visible = $false }
    Set-C3Bounds $a 16 96 284 20
    [void](Add-C3Text $a $o $T::Body 'secondary' 0 0 284 20)
    $a
}
Connect-C3Pages $mt $mtText 0
$btnMenu = Add-C3Button $c 'Aktionen' 'Secondary' '' 16 144
$btnMenu.Dropdown = $true
$btnMenu.Width = $btnMenu.FitWidth($btnMenu.Height) + (S 8)
$menu = New-Object C3Ui.C3Menu
$menuText = Add-C3Text $c '' $T::Caption '' 140 144 160 $md
$menu.Add('Bearbeiten', 'edit', 'Strg+E', [Action] { $menuText.Text = 'Bearbeiten gewählt' })
$menu.Add('Duplizieren', 'copy', 'Strg+D', [Action] { $menuText.Text = 'Duplizieren gewählt' })
$menu.Add('Exportieren', 'download', '', [Action] { $menuText.Text = 'Exportieren gewählt' })
$menu.AddRule()
$menu.AddDanger('Löschen', 'trash', [Action] { $menuText.Text = 'Löschen gewählt' })
$btnMenu.Add_Click({ $menu.Toggle($btnMenu) })

$calm.Add_CheckedChanged({ [C3Ui.Motion]::Enabled = -not $calm.Checked })

# Einstellungen --------------------------------------------------------------------

$scroll = Add-C3Scroll $pageOptions 0 80 652 396
$options = $scroll.Body
$c = Add-C3Card $options '' 0 0 636 384
$y = 0
foreach ($o in @(
        @('Beim Start laden', 'Aktiv nach jedem Neustart', $true), @('Automatisch sichern', 'Nach jeder Änderung', $false),
        @('Mitteilungen', 'Bei Fehlern und Updates', $true), @('Ton', 'Bei Fehlern kurz ankündigen', $false),
        @('Protokoll führen', 'Bleibt sieben Tage auf diesem PC', $true), @('Vorabversionen', 'Neue Funktionen früher ausprobieren', $false))) {
    if ($y) { $rule = Add-C3 $c 'C3Rule' @{}; Set-C3Bounds $rule 16 $y 604 1 'Top, Left, Right' }
    [void](Add-C3Text $c $o[0] $T::Label 'text' 16 ($y + 14) 480 18)
    [void](Add-C3Text $c $o[1] $T::Caption '' 16 ($y + 33) 480 16)
    $sw = Add-C3 $c 'C3Switch' @{ AccessibleName = $o[0]; Checked = $o[2] }
    Set-C3Bounds $sw 584 ($y + 22) 36 20 'Top, Right'
    $y += 64
}

# Die Sprache gilt hier für die festen Texte der Bausteine, zum Beispiel in Dialogen und im Protokoll
$c = Add-C3Card $options '' 0 396 636 64
[void](Add-C3Text $c 'Sprache' $T::Label 'text' 16 14 200 18)
[void](Add-C3Text $c 'Feste Texte der Bausteine' $T::Caption '' 16 33 200 16)
$language = Add-C3 $c 'C3Tabs' @{ Style = 'Segment'; AccessibleName = 'Sprache' }
foreach ($o in 'Deutsch', 'English', 'Ελληνικά') { $language.Add($o) }
$w = $language.FitWidth() / [C3Ui.Theme]::Scale
Set-C3Bounds $language (620 - $w) 18 $w $C3.Size.Control.Sm 'Top, Right'
$language.Add_SelectedChanged({ [C3Ui.Texts]::Use(@('de', 'en', 'el')[$language.Selected]) })

$c = Add-C3Card $options '' 0 472 636 64
[void](Add-C3Text $c 'Zurücksetzen' $T::Label 'text' 16 14 400 18)
[void](Add-C3Text $c 'Stellt alle Einstellungen wieder auf Standard' $T::Caption '' 16 33 400 16)
$reset = Add-C3Button $c 'Zurücksetzen' 'Secondary' '' 0 16
$reset.Left = (S 620) - $reset.Width + (S 4); $reset.Anchor = 'Top, Right'
$reset.Add_Click({
    if ([C3Ui.C3Dialog]::Ask($form, 'Einstellungen zurücksetzen?', 'Deine Profile bleiben erhalten.', 'Zurücksetzen', $false)) {
        [C3Ui.C3Toast]::Show($form, 'ok', 'Zurückgesetzt', 'Alle Einstellungen stehen auf Standard.')
    }
})

# Start ----------------------------------------------------------------------------

Connect-C3Pages $nav $pages
$form.ActiveControl = $field.Box

[void]$form.ShowDialog()
$form.Dispose()
