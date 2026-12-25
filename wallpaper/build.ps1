# Baut App\C3-Wallpaper.exe mit dem Compiler, der zu Windows gehört. Es muss nichts installiert werden.
#
#   powershell -ExecutionPolicy Bypass -File wallpaper\build.ps1

$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
$app = Join-Path $PSScriptRoot 'App'
$exe = Join-Path $app 'C3-Wallpaper.exe'
$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'

[void](New-Item -ItemType Directory -Force $app)
# Ein laufendes Wallpaper hält die Datei fest
if (Test-Path -LiteralPath $exe) {
    Start-Process $exe '--ende' -Wait
    Get-Process C3-Wallpaper -ErrorAction SilentlyContinue | Wait-Process -Timeout 5
}

& $csc -nologo -optimize -codepage:65001 -target:winexe -platform:x64 "-out:$exe" `
    "-win32manifest:$PSScriptRoot\programm.manifest" "-win32icon:$root\assets\icon\c3yptax.ico" `
    -r:System.Windows.Forms.dll -r:System.Drawing.dll -r:System.Core.dll -r:Accessibility.dll `
    "-lib:$(Split-Path $csc)\WPF" -r:WindowsBase.dll -r:UIAutomationClient.dll -r:UIAutomationTypes.dll `
    "-res:$PSScriptRoot\szene.glsl,szene.glsl" "-res:$root\assets\originals\c3yptax-mark.jpg,mark.jpg" `
    "-res:$root\assets\originals\c3yptax-logo.png,logo.png" `
    "$PSScriptRoot\Programm.cs" "$PSScriptRoot\Desktop.cs" "$PSScriptRoot\Szene.cs" "$PSScriptRoot\Platine.cs" "$PSScriptRoot\Symbole.cs" "$PSScriptRoot\Ordnung.cs" "$PSScriptRoot\Ordner.cs" "$root\taskleiste\Leiste.cs" "$root\ui\c3-winforms.cs" "$root\tokens\c3-theme.cs"
if ($LASTEXITCODE -ne 0) { throw 'Der Bau ist fehlgeschlagen.' }
Write-Host "Fertig: $exe"
