# C3yPTaX Design System: WinForms-Beispiel
#
# Zeigt alle Bausteine aus c3-winforms.cs in einem nativen Windows-Fenster, dazu die Bewegungen
# aus guidelines/motion.md. Die Seiten entsprechen der Web-Vorschau in preview.html.
#
# Start unter Windows mit Windows PowerShell 5.1:
#   powershell -ExecutionPolicy Bypass -File .\examples\winforms-demo.ps1

Add-Type -AssemblyName System.Windows.Forms, System.Drawing
. "$PSScriptRoot\..\tokens\c3-theme.ps1"
Add-Type -ReferencedAssemblies System.Windows.Forms, System.Drawing, System.Core, Accessibility -TypeDefinition ([IO.File]::ReadAllText("$PSScriptRoot\c3-winforms.cs"))

[C3Ui.Native]::EnableDpi()
[System.Windows.Forms.Application]::EnableVisualStyles()
[C3Ui.Theme]::Load($C3)

# Helfer. Alle Maße gelten für 96 dpi und werden hier einmal skaliert. --------------

$T = [C3Ui.Theme]
$md = $C3.Size.Control.Md
function S([double]$px) { return [C3Ui.Theme]::S($px) }

# Control anlegen, Eigenschaften setzen, in den Behälter legen
function Add-C3($parent, [string]$type, [System.Collections.IDictionary]$set) {
    $c = New-Object "C3Ui.$type"
    foreach ($k in $set.Keys) { $c.$k = $set[$k] }
    $parent.Controls.Add($c)
    return $c
}

function Set-C3Bounds($c, $x, $y, $w, $h, [string]$anchor = 'Top, Left') {
    if ($c.Parent -and $c.Parent.Tag -eq 'area') { $x += 8 }
    # Bedienbares hat außen Platz für den Fokusring, deshalb Place statt SetBounds
    # Die Breite ergibt sich aus beiden Kanten. So schließen Dinge mit gleicher Kante bei jeder Skalierung bündig ab.
    $left = S $x; $width = (S ($x + $w)) - $left
    if ($c -is [C3Ui.C3Interactive]) { $c.Place($left, (S $y), $width, (S $h)) } else { $c.SetBounds($left, (S $y), $width, (S $h)) }
    $c.Anchor = $anchor
}

function Add-C3Text($parent, [string]$text, $font, [string]$tone, $x, $y, $w, $h, [switch]$wrap) {
    $l = Add-C3 $parent 'C3Text' @{ Font = $font; Tone = $tone; Wrap = [bool]$wrap; Text = $text }
    Set-C3Bounds $l $x $y $w $h
    return $l
}

# Ohne Breite richtet sich der Button nach seinem Text
function Add-C3Button($parent, [string]$text, [string]$kind, [string]$icon, $x, $y, $w = 0, $h = $md) {
    $b = Add-C3 $parent 'C3Button' @{ Text = $text; Kind = $kind; Icon = $icon }
    if (-not $w) { $w = $b.FitWidth((S $h)) / $T::Scale }
    Set-C3Bounds $b $x $y $w $h
    return $b
}

function Add-C3Card($parent, [string]$title, $x, $y, $w, $h, [string]$anchor = 'Top, Left') {
    $c = Add-C3 $parent 'C3Card' @{ Title = $title }
    Set-C3Bounds $c $x $y $w $h $anchor
    return $c
}

# Durchscheinender Bereich. Seiten und Tab-Inhalte liegen jeweils übereinander.
# Links reicht er 8 px weiter, damit Fokusringe am Rand nicht abgeschnitten werden.
function Add-C3Area($parent, $x, $y, $w, $h) {
    $p = Add-C3 $parent 'C3Page' @{ Visible = $false; Tag = 'area' }
    Set-C3Bounds $p ($x - 8) $y ($w + 8) $h 'Top, Bottom, Left, Right'
    return $p
}

# Rechte Kante eines Controls in 96 dpi, für Reihen
function Get-C3Right($c) { return ($c.Right / $T::Scale) - 4 }

# Fenster --------------------------------------------------------------------------

$form = New-Object C3Ui.C3Window
$form.Text = 'C3 Manager'
$form.ClientSize = New-Object System.Drawing.Size((S 900), (S 492))
$iconPath = Join-Path $PSScriptRoot '..\assets\icon\c3yptax.ico'
if (Test-Path $iconPath) { $form.Icon = New-Object System.Drawing.Icon($iconPath) }

# Seitenleiste. Logo, Symbole, Überschrift und Status beginnen auf derselben Linie.
$side = Add-C3Card $form '' 16 16 $C3.Size.Sidebar 460 'Top, Bottom, Left'
$logo = New-Object System.Windows.Forms.PictureBox
$logo.SetBounds((S 20), (S 12), (S 40), (S 40))
$logo.BackColor = [System.Drawing.Color]::Transparent
$logoPath = Join-Path $PSScriptRoot '..\assets\icon\c3yptax-icon-128.png'
if (Test-Path $logoPath) {
    # Einmal in bester Qualität auf die Zielgröße bringen, sonst wirkt das Logo ausgefranst
    $source = [System.Drawing.Image]::FromFile((Resolve-Path $logoPath))
    $small = New-Object System.Drawing.Bitmap $logo.Width, $logo.Height
    $g = [System.Drawing.Graphics]::FromImage($small)
    $g.InterpolationMode = 'HighQualityBicubic'; $g.PixelOffsetMode = 'HighQuality'
    $g.DrawImage($source, 0, 0, $small.Width, $small.Height)
    $g.Dispose(); $source.Dispose()
    $logo.Image = $small
}
$side.Controls.Add($logo)
[void](Add-C3Text $side 'C3 Manager' $T::Heading 'text' 72 16 116 32)
[void](Add-C3Text $side 'Anwendung' $T::Caption '' 20 64 160 16)

$nav = Add-C3 $side 'C3Nav' @{}
$nav.Add('Übersicht', 'grid'); $nav.Add('Profile', 'layers'); $nav.Add('Bausteine', 'blocks'); $nav.Add('Bewegung', 'motion'); $nav.Add('Einstellungen', 'settings')
Set-C3Bounds $nav 8 88 184 ($nav.FitHeight / $T::Scale)

$status = Add-C3 $side 'C3Status' @{ Text = 'Verbunden'; Info = 'Version 2.0' }
Set-C3Bounds $status 20 424 160 20 'Bottom, Left'

$pages = foreach ($p in @(
        @('Übersicht', 'Profile, Geräte und letzte Aktivitäten'), @('Profile', 'Suchen, filtern und bearbeiten'),
        @('Bausteine', 'Alle Bedienelemente mit ihren Zuständen'), @('Bewegung', 'Die Interaktionen zum Ausprobieren'),
        @('Einstellungen', 'Änderungen gelten sofort'))) {
    $page = Add-C3Area $form 240 0 660 492
    [void](Add-C3Text $page $p[0] $T::Display 'text' 0 16 400 28)
    [void](Add-C3Text $page $p[1] $T::Body 'secondary' 0 44 400 20)
    $page
}
$pageHome, $pageProfiles, $pageParts, $pageMotion, $pageOptions = $pages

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
$f4 = Add-C3 $c 'C3Field' @{ Enabled = $false }
$f4.Box.Text = 'Gesperrt'
Set-C3Bounds $f4 16 304 138 $md
$f5 = Add-C3 $c 'C3Field' @{ ReadOnly = $true }
$f5.Box.Text = 'Nur lesen'
Set-C3Bounds $f5 162 304 138 $md

$c = Add-C3Card $partForms 'Auswahl' 328 0 316 352 'Top, Left, Right'
[void](Add-C3Text $c 'Gerät' $T::Label 'secondary' 16 48 138 18)
$s1 = Add-C3 $c 'C3Select' @{ AccessibleName = 'Gerät' }
foreach ($o in 'Controller A', 'Controller B', 'Controller C') { $s1.Add($o) }
Set-C3Bounds $s1 16 70 138 $md
[void](Add-C3Text $c 'Verzögerung in ms' $T::Label 'secondary' 162 48 138 18)
$n1 = Add-C3 $c 'C3Number' ([ordered]@{ Maximum = 500; Step = 5; Value = 120 })
$n1.Box.AccessibleName = 'Verzögerung in Millisekunden'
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
$c = Add-C3Card $partDialogs 'Dialoge' 0 0 316 132
$answer = Add-C3Text $c 'Noch keine Antwort' $T::Caption '' 16 100 284 20
$b = Add-C3Button $c 'Rückfrage' 'Secondary' '' 16 56
$b.Add_Click({
    $yes = [C3Ui.C3Dialog]::Ask($form, 'Profil löschen?', 'Das Profil wird dauerhaft entfernt. Verbundene Geräte wechseln zum Standardprofil.', 'Löschen', $true)
    $answer.Text = $(if ($yes) { 'Antwort: Löschen' } else { 'Antwort: Abbrechen' })
})
$b = Add-C3Button $c 'Hinweis' 'Secondary' '' ((Get-C3Right $b) + 8) 56
$b.Add_Click({ [C3Ui.C3Dialog]::Tell($form, 'Neustart nötig', 'Die neue Firmware wird beim nächsten Start aktiv.'); $answer.Text = 'Hinweis gelesen' })
$b = Add-C3Button $c 'Formular' 'Secondary' '' ((Get-C3Right $b) + 8) 56
$b.Add_Click({ Show-C3NewProfile })

$c = Add-C3Card $partDialogs 'Aufklappen' 0 144 316 208
$acc = Add-C3 $c 'C3Accordion' @{}
$acc.Add('Erweiterte Optionen', 'Hier stehen Einstellungen, die man selten braucht.')
$acc.Add('Protokoll', 'Die letzten Ereignisse werden sieben Tage aufbewahrt.')
$acc.Add('Diagnose', 'Prüft Kabel, Treiber und Firmware.')
Set-C3Bounds $acc 16 44 284 152

$c = Add-C3Card $partDialogs '' 328 0 316 352 'Top, Left, Right'
$empty = Add-C3 $c 'C3Empty' @{ Icon = 'layers'; Title = 'Noch keine Profile'; Text = 'Lege ein Profil an, um schnell zu wechseln.' }
Set-C3Bounds $empty 0 60 316 160 'Top, Left, Right'
$b = Add-C3Button $c 'Profil anlegen' 'Primary' 'plus' 0 228
$b.Left = [int](((S 316) - $b.Width) / 2); $b.Anchor = 'Top'
$b.Add_Click({ Show-C3NewProfile })

$parts[0].Visible = $true
$script:part = $parts[0]
$tabs.Add_SelectedChanged({ $next = $parts[$tabs.Selected]; $old = $script:part; $script:part = $next; [C3Ui.C3Fade]::Run($old, $next) })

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
$mtText[0].Visible = $true
$script:mtNow = $mtText[0]
$mt.Add_SelectedChanged({ $next = $mtText[$mt.Selected]; $old = $script:mtNow; $script:mtNow = $next; [C3Ui.C3Fade]::Run($old, $next, 0) })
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

$c = Add-C3Card $pageOptions '' 0 80 644 192 'Top, Left, Right'
$y = 0
foreach ($o in @(@('Beim Start laden', 'Aktiv nach jedem Neustart', $true), @('Automatisch sichern', 'Nach jeder Änderung', $false), @('Mitteilungen', 'Bei Fehlern und Updates', $true))) {
    if ($y) { $rule = Add-C3 $c 'C3Rule' @{}; Set-C3Bounds $rule 16 $y 612 1 'Top, Left, Right' }
    [void](Add-C3Text $c $o[0] $T::Label 'text' 16 ($y + 14) 480 18)
    [void](Add-C3Text $c $o[1] $T::Caption '' 16 ($y + 33) 480 16)
    $sw = Add-C3 $c 'C3Switch' @{ AccessibleName = $o[0]; Checked = $o[2] }
    Set-C3Bounds $sw 592 ($y + 22) 36 20 'Top, Right'
    $y += 64
}
$c = Add-C3Card $pageOptions '' 0 284 644 64 'Top, Left, Right'
[void](Add-C3Text $c 'Zurücksetzen' $T::Label 'text' 16 14 400 18)
[void](Add-C3Text $c 'Stellt alle Einstellungen wieder auf Standard' $T::Caption '' 16 33 400 16)
$reset = Add-C3Button $c 'Zurücksetzen' 'Secondary' '' 0 16
$reset.Left = (S 628) - $reset.Width + (S 4); $reset.Anchor = 'Top, Right'
$reset.Add_Click({
    if ([C3Ui.C3Dialog]::Ask($form, 'Einstellungen zurücksetzen?', 'Deine Profile bleiben erhalten.', 'Zurücksetzen', $false)) {
        [C3Ui.C3Toast]::Show($form, 'ok', 'Zurückgesetzt', 'Alle Einstellungen stehen auf Standard.')
    }
})

# Start ----------------------------------------------------------------------------

$pages[0].Visible = $true
$script:page = $pages[0]
$nav.Add_SelectedChanged({ $next = $pages[$nav.Selected]; $old = $script:page; $script:page = $next; [C3Ui.C3Fade]::Run($old, $next) })
$form.MinimumSize = $form.Size
$form.ActiveControl = $field.Box

[void]$form.ShowDialog()
$form.Dispose()
