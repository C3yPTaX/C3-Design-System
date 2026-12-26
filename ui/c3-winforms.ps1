# C3yPTaX Design System: Start für PowerShell-Programme mit Fenster (WinForms)
#
# Lädt Tokens und Bausteine, schaltet die DPI-Unterstützung ein und bringt Helfer zum Aufbauen mit.
# Diese Datei, c3-theme.ps1 und c3-winforms.cs liegen im selben Ordner. Im Programm genügt am Anfang:
#
#   . "$PSScriptRoot\c3\c3-winforms.ps1"
#
# Danach stehen bereit: $C3 (Tokens), $T (skalierte Werte und Schriften) und die Funktionen unten.
# $T ist nur ein Kurzname für kleine Programme. PowerShell unterscheidet $T und $t nicht, deshalb nutzen
# die Helfer hier immer [C3Ui.Theme]. Größere Programme schreiben das genauso.
# Hat das Programm $C3 oder die Skalierung (Theme.Load) schon selbst gesetzt, bleibt es dabei.
# Referenz aller Bausteine: ui/winforms.md im Design-System. Nicht im Programm ändern, sondern dort.

if ($PSVersionTable.PSEdition -eq 'Core') { throw 'Die C3-Bausteine brauchen Windows PowerShell 5.1 (powershell.exe), nicht PowerShell 7.' }
if ([Threading.Thread]::CurrentThread.ApartmentState -ne 'STA') { throw 'Fenster brauchen einen STA-Thread. Mit powershell.exe -STA starten.' }

Add-Type -AssemblyName System.Windows.Forms, System.Drawing
if (-not $C3 -or -not $C3.Color) {
    if (Test-Path -LiteralPath "$PSScriptRoot\c3-theme.ps1") { . "$PSScriptRoot\c3-theme.ps1" }
    elseif (Test-Path -LiteralPath "$PSScriptRoot\..\tokens\c3-theme.ps1") { . "$PSScriptRoot\..\tokens\c3-theme.ps1" }
}
if (-not $C3) { throw "c3-theme.ps1 fehlt neben $PSCommandPath." }
if (-not $C3.Color.Glass -or -not $C3.Font.StylePt) { throw 'Das vorhandene $C3 stammt aus einer c3-theme.ps1 vor 2.0. Die aktuelle Datei aus tokens/ verwenden oder $C3 vor dem Laden nicht setzen.' }
if (-not ('C3Ui.Theme' -as [type])) {
    Add-Type -ReferencedAssemblies System.Windows.Forms, System.Drawing, System.Core, Accessibility -TypeDefinition ([IO.File]::ReadAllText("$PSScriptRoot\c3-winforms.cs"))
}
# Muss vor dem ersten Fenster laufen
[C3Ui.Native]::EnableDpi()
[System.Windows.Forms.Application]::EnableVisualStyles()
if (-not [C3Ui.Theme]::Loaded) { [C3Ui.Theme]::Load($C3) }
$T = [C3Ui.Theme]

# Alle Maße der Helfer gelten für 96 dpi und werden hier einmal skaliert -----------------

# Ein eigenes S des Programms bleibt bestehen, die Helfer brauchen es nicht
if (-not (Test-Path -LiteralPath Function:\S)) { function S([double]$px) { return [C3Ui.Theme]::S($px) } }

function New-C3Window([string]$title, $w, $h, [string]$icon) {
    $form = New-Object C3Ui.C3Window
    $form.Text = $title
    $form.ClientSize = New-Object System.Drawing.Size([C3Ui.Theme]::S($w), [C3Ui.Theme]::S($h))
    $form.MinimumSize = $form.Size
    if ($icon -and (Test-Path -LiteralPath $icon)) { $form.Icon = New-Object System.Drawing.Icon((Resolve-Path -LiteralPath $icon).ProviderPath) }
    return $form
}

# Baustein anlegen, Eigenschaften setzen, in den Behälter legen. Kommt es auf die Reihenfolge an, [ordered]@{} nehmen.
function Add-C3($parent, [string]$type, [System.Collections.IDictionary]$set = @{}) {
    $c = New-Object "C3Ui.$type"
    foreach ($k in $set.Keys) { $c.$k = $set[$k] }
    $parent.Controls.Add($c)
    return $c
}

function Set-C3Bounds($c, $x, $y, $w, $h, [string]$anchor = 'Top, Left') {
    if ($c.Parent -and $c.Parent.Tag -eq 'area') { $x += 8 }
    if ($c.Parent -and $c.Parent.Tag -eq 'scroll') { $x += 8; $y += 4 }
    # Bedienbares hat außen Platz für den Fokusring, deshalb Place statt SetBounds
    # Die Breite ergibt sich aus beiden Kanten. So schließen Dinge mit gleicher Kante bei jeder Skalierung bündig ab.
    $left = [C3Ui.Theme]::S($x); $width = [C3Ui.Theme]::S($x + $w) - $left
    if ($c -is [C3Ui.C3Interactive]) { $c.Place($left, [C3Ui.Theme]::S($y), $width, [C3Ui.Theme]::S($h)) } else { $c.SetBounds($left, [C3Ui.Theme]::S($y), $width, [C3Ui.Theme]::S($h)) }
    $c.Anchor = $anchor
}

function Add-C3Text($parent, [string]$text, $font, [string]$tone, $x, $y, $w, $h, [switch]$wrap) {
    $l = Add-C3 $parent 'C3Text' @{ Font = $font; Tone = $tone; Wrap = [bool]$wrap; Text = $text }
    Set-C3Bounds $l $x $y $w $h
    return $l
}

# Ohne Breite richtet sich der Button nach seinem Text
function Add-C3Button($parent, [string]$text, [string]$kind, [string]$icon, $x, $y, $w = 0, $h = $C3.Size.Control.Md) {
    $b = Add-C3 $parent 'C3Button' @{ Text = $text; Kind = $kind; Icon = $icon }
    if (-not $w) { $w = $b.FitWidth([C3Ui.Theme]::S($h)) / [C3Ui.Theme]::Scale }
    Set-C3Bounds $b $x $y $w $h
    return $b
}

function Add-C3Card($parent, [string]$title, $x, $y, $w, $h, [string]$anchor = 'Top, Left') {
    $c = Add-C3 $parent 'C3Card' @{ Title = $title }
    Set-C3Bounds $c $x $y $w $h $anchor
    return $c
}

# Durchscheinender Bereich. Seiten und Tab-Inhalte liegen jeweils übereinander und starten unsichtbar.
# Links reicht er 8 px weiter, damit Fokusringe am Rand nicht abgeschnitten werden.
function Add-C3Area($parent, $x, $y, $w, $h) {
    $p = Add-C3 $parent 'C3Page' @{ Visible = $false; Tag = 'area' }
    Set-C3Bounds $p ($x - 8) $y ($w + 8) $h 'Top, Bottom, Left, Right'
    return $p
}

# Scrollender Bereich. Der Inhalt kommt in .Body, 0/0 ist dort die linke obere Ecke bei $x/$y.
# Links und oben reicht der Bereich weiter, damit Fokusringe Platz haben. Rechts bleiben 12 px für den Balken.
function Add-C3Scroll($parent, $x, $y, $w, $h, [string]$anchor = 'Top, Bottom, Left, Right') {
    $c = Add-C3 $parent 'C3Scroll' @{}
    $c.Body.Tag = 'scroll'
    Set-C3Bounds $c ($x - 8) ($y - 4) ($w + 8) ($h + 4) $anchor
    return $c
}

# Navigation oder Tabs mit ihren Seiten verbinden. Der Wechsel blendet weich über.
function Connect-C3Pages($selector, $pages, $distance = 8) {
    $state = @{ Now = $pages[$selector.Selected] }
    $state.Now.Visible = $true
    $selector.Add_SelectedChanged({
        $next = $pages[$selector.Selected]; $old = $state.Now; $state.Now = $next
        [C3Ui.C3Fade]::Run($old, $next, [C3Ui.Theme]::S($distance))
    }.GetNewClosure())
}

# Rechte Kante eines Buttons in 96 dpi, für Reihen
function Get-C3Right($c) { return ($c.Right / [C3Ui.Theme]::Scale) - 4 }

# Bild einmal in bester Qualität auf die Zielgröße bringen, sonst wirkt es ausgefranst
function Add-C3Image($parent, [string]$path, $x, $y, $size) {
    $box = New-Object System.Windows.Forms.PictureBox
    $box.SetBounds([C3Ui.Theme]::S($x), [C3Ui.Theme]::S($y), [C3Ui.Theme]::S($size), [C3Ui.Theme]::S($size))
    $box.BackColor = [System.Drawing.Color]::Transparent
    if (Test-Path -LiteralPath $path) {
        $source = [System.Drawing.Image]::FromFile((Resolve-Path -LiteralPath $path).ProviderPath)
        $small = New-Object System.Drawing.Bitmap $box.Width, $box.Height
        $g = [System.Drawing.Graphics]::FromImage($small)
        $g.InterpolationMode = 'HighQualityBicubic'; $g.PixelOffsetMode = 'HighQuality'
        $g.DrawImage($source, 0, 0, $small.Width, $small.Height)
        $g.Dispose(); $source.Dispose()
        $box.Image = $small
    }
    $parent.Controls.Add($box)
    return $box
}
