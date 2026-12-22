<p align="center">
  <img src="assets/logo/c3yptax-logo-256.png" width="160" alt="C3yPTaX">
</p>

# C3yPTaX Design System

Die gemeinsame Designgrundlage aller C3yPTaX-Projekte: Farben, Schrift, Abstände, Bewegung, Komponentenregeln und Branding. Technologieunabhängig, mit einem Profil für Weboberflächen und einem für Windows-Programme.

**Glas über weichem Licht, fließende Bewegung, Cyan als einziger Akzent.** Das Logo darf auffallen, die Oberfläche hält sich zurück.

## Vorschau

[`examples/preview.html`](examples/preview.html) im Browser öffnen. Keine Installation nötig. Die Vorschau zeigt eine realistische Verwaltungsansicht, ein Windows-Programm im Profil Desktop, alle Komponenten, die Farbpalette und die Animationen zum Ausprobieren.

## Aufbau

```
assets/
  originals/     Gelieferte Grafiken, unverändert, mit Prüfsummen
  logo/          Hauptlogo mit Schriftzug als PNG
  mark/          Kompaktlogo ohne Schrift
  icon/          Programmicon als ICO und PNG
  profile/       Profilbild
  wallpaper/     Wallpaper in Full HD, WQHD und 4K, mit und ohne Schriftzug
  product-icon/  Vorlage für Produkt-Icons
tokens/
  tokens.json    Einzige Quelle aller Designwerte (W3C Design Tokens)
  c3.css         Generiert: CSS-Variablen, Profil Web
  c3-theme.ps1   Generiert: PowerShell-Hashtable, Profil Desktop
  tokens-desktop.json  Generiert: alle Tokens im Profil Desktop
guidelines/      Branding, Sprache, Bewegung, Umsetzung pro Plattform
components/      Spezifikationen der Bedienelemente
examples/        Designvorschau, Referenzkomponenten für Web (CSS, JS) und Windows (C#), WinForms-Beispiel
scripts/         Erzeugen von Tokens und Assets, Qualitätsprüfung
DESIGN.md        Designsprache und verbindliche Regeln
AGENTS.md        Anweisungen für Claude und andere KI-Werkzeuge
```

## Verwendung

### In einem HTML-Projekt

`tokens/c3.css` ins Projekt kopieren und einbinden. Für fertige Komponenten samt Animationen zusätzlich `examples/c3-ui.css` und `examples/c3-ui.js`.

```html
<link rel="stylesheet" href="c3.css">
<link rel="stylesheet" href="c3-ui.css">
<style>
  .panel { padding: var(--c3-space-6); color: var(--c3-color-text-secondary); }
</style>

<div class="c3-lights" aria-hidden="true"></div>
<div class="c3-card panel">Glasfläche</div>
<script src="c3-ui.js"></script>
```

### In PowerShell und WinForms

`tokens/c3-theme.ps1` und das Produkt-Icon ins Projekt kopieren. Ohne eigenes Produkt-Icon `assets/icon/c3yptax.ico`.

```powershell
. "$PSScriptRoot\c3-theme.ps1"
$form.BackColor = $C3.Color.Bg.Canvas
$form.Icon = New-Object System.Drawing.Icon("$PSScriptRoot\Resources\c3yptax.ico")
```

Für fertige Komponenten samt Animationen zusätzlich `examples/c3-winforms.cs`. Die Datei läuft in Windows PowerShell 5.1 und in C#-Projekten:

```powershell
Add-Type -ReferencedAssemblies System.Windows.Forms, System.Drawing, System.Core, Accessibility -TypeDefinition ([IO.File]::ReadAllText("$PSScriptRoot\c3-winforms.cs"))
[C3Ui.Native]::EnableDpi()
[C3Ui.Theme]::Load($C3)
```

[`examples/winforms-demo.ps1`](examples/winforms-demo.ps1) zeigt jeden Baustein im Einsatz. In einem C#-Projekt wird die Datei mitkompiliert, `Theme.Load` bekommt dann ein verschachteltes Dictionary mit denselben Schlüsseln wie `$C3`. Die Datei lässt sich mit .NET Framework 4.8 und mit .NET 10 übersetzen.

### In anderen Technologien

`tokens/tokens.json`, für Windows-Programme `tokens/tokens-desktop.json`, mit einem JSON-Parser lesen oder mit Style Dictionary in das passende Format umwandeln. Hinweise in [guidelines/platforms.md](guidelines/platforms.md).

### In Claude-Sessions

Das Repository als Referenz angeben, zum Beispiel:

> Gestalte die Oberfläche nach dem C3yPTaX Design System (github.com/C3yPTaX/C3-Design-System). Lies zuerst AGENTS.md.

Claude und andere Werkzeuge finden in [AGENTS.md](AGENTS.md) die verbindlichen Regeln und die Reihenfolge, in der die Dateien gelesen werden.

## Werte ändern

1. `tokens/tokens.json` bearbeiten.
2. `python scripts/build-tokens.py` ausführen.
3. `python scripts/check.py` ausführen. Prüft Kontraste, Sprachregeln, Originale und ob alles generiert ist.

Neue Grafiken kommen nach `assets/originals/`, danach `python scripts/build-assets.py` (benötigt Pillow) und die Prüfsumme in `SHA256SUMS` ergänzen.

Die Wallpaper erzeugt `python scripts/build-wallpapers.py` (benötigt Pillow und NumPy). Der Lauf dauert ein bis zwei Minuten.

Das Programmicon eines Produkts erzeugt `python scripts/build-product-icon.py <zeichen.svg> <zielordner>` (benötigt Pillow und resvg-py). Regeln für das Zeichen in [guidelines/branding.md](guidelines/branding.md).

Die Prüfung läuft auch automatisch bei jedem Push über GitHub Actions.

## Dokumentation

- [DESIGN.md](DESIGN.md): Haltung, Farbe, Glas, Typografie, Raster, Form, Zustände
- [guidelines/branding.md](guidelines/branding.md): Logos, Icons, Wallpaper
- [guidelines/writing.md](guidelines/writing.md): Sprache und Texte
- [guidelines/motion.md](guidelines/motion.md): Bewegung und Animation
- [guidelines/platforms.md](guidelines/platforms.md): HTML, WinForms, andere Frameworks
- [components/](components/): Buttons, Formulare, Container, Navigation, Rückmeldung, Daten

## Marke

`C3yPTaX` ist die projektübergreifende Entwicklermarke. Einzelne Produkte nutzen dieses Design-System, sind aber nicht Teil davon. Logos und Grafiken in `assets/` sind Markenzeichen von C3yPTaX und nicht zur Verwendung in fremden Projekten bestimmt.
