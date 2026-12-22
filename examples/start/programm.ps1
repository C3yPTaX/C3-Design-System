# Grundgerüst für ein Windows-Programm nach dem C3yPTaX Design System.
# Start: powershell -ExecutionPolicy Bypass -File .\programm.ps1
# Namen, Seiten und Symboldatei anpassen. Alle Bausteine: ui/winforms.md im Design-System.

. "$PSScriptRoot\c3\c3-winforms.ps1"
$md = $C3.Size.Control.Md

$form = New-C3Window 'C3-Beispiel' 900 492 "$PSScriptRoot\programm.ico"

# Seitenleiste
$side = Add-C3Card $form '' 16 16 $C3.Size.Sidebar 460 'Top, Bottom, Left'
[void](Add-C3Text $side 'C3-Beispiel' $T::Heading 'text' 20 16 160 32)
$nav = Add-C3 $side 'C3Nav' @{}
$nav.Add('Übersicht', 'grid'); $nav.Add('Einstellungen', 'settings')
Set-C3Bounds $nav 8 64 184 ($nav.FitHeight / $T::Scale)
$status = Add-C3 $side 'C3Status' @{ Text = 'Bereit'; Info = 'Version 1.0' }
Set-C3Bounds $status 20 424 160 20 'Bottom, Left'

# Seiten liegen übereinander, die Navigation blendet zwischen ihnen um
$pages = foreach ($title in 'Übersicht', 'Einstellungen') {
    $page = Add-C3Area $form 240 0 660 492
    [void](Add-C3Text $page $title $T::Display 'text' 0 16 400 28)
    $page
}
$start, $options = $pages

# Übersicht
$card = Add-C3Card $start 'Neues Profil' 0 64 644 176 'Top, Left, Right'
[void](Add-C3Text $card 'Name' $T::Label 'secondary' 16 48 300 18)
$name = Add-C3 $card 'C3Field' @{ Placeholder = 'Zum Beispiel Turnier' }
Set-C3Bounds $name 16 70 300 $md
$name.Box.AccessibleName = 'Name'
$hint = Add-C3 $card 'C3Hint' @{}
Set-C3Bounds $hint 16 104 300 20
$save = Add-C3Button $card 'Speichern' 'Primary' '' 16 128
$save.Add_Click({
    if (-not $name.Box.Text.Trim()) { $name.Error = $true; $hint.Show('Bitte einen Namen eingeben.', 'error'); return }
    [C3Ui.C3Toast]::Show($form, 'ok', 'Gespeichert', "$($name.Box.Text.Trim()) wurde angelegt.")
    $name.Box.Clear()
})
$name.Box.Add_TextChanged({ $name.Error = $false; $hint.Show('', '') })

# Einstellungen
$card = Add-C3Card $options '' 0 64 644 64 'Top, Left, Right'
[void](Add-C3Text $card 'Beim Start laden' $T::Label 'text' 16 14 480 18)
[void](Add-C3Text $card 'Aktiv nach jedem Neustart' $T::Caption '' 16 33 480 16)
$auto = Add-C3 $card 'C3Switch' @{ AccessibleName = 'Beim Start laden'; Checked = $true }
Set-C3Bounds $auto 592 22 36 20 'Top, Right'

Connect-C3Pages $nav $pages
[void]$form.ShowDialog()
$form.Dispose()
