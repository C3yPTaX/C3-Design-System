<p align="center">
  <img src="assets/logo/c3yptax-logo-256.png" width="160" alt="C3yPTaX">
</p>

# C3yPTaX Design System

Die gemeinsame Designgrundlage aller C3yPTaX-Projekte: Farben, Schrift, Abstände, Bewegung, Komponentenregeln und Branding. Technologieunabhängig, mit einem Profil für Weboberflächen und einem für Windows-Programme.

**Glas über weichem Licht, fließende Bewegung, Cyan als einziger Akzent.** Das Logo darf auffallen, die Oberfläche hält sich zurück.

## Schnellstart

```
git clone https://github.com/C3yPTaX/C3-Design-System
python C3-Design-System/scripts/install.py MeinTool/c3 --fuer powershell --start
```

Das legt ein lauffähiges Programm mit allen nötigen Dateien an. Statt `powershell` geht auch `csharp` oder `web`. Mehr dazu, auch zum Umstellen vorhandener Tools: [guidelines/adoption.md](guidelines/adoption.md).

**Mit einer KI** genügt dieser Satz:

> Gestalte die Oberfläche nach dem C3yPTaX Design System (github.com/C3yPTaX/C3-Design-System). Lies dort zuerst AGENTS.md und halte dich daran.

## Ansehen

- **Web:** [`examples/preview.html`](examples/preview.html) im Browser öffnen
- **Windows:** `powershell -ExecutionPolicy Bypass -File examples\winforms-demo.ps1`

Beide zeigen alle Bausteine mit ihren Zuständen und Bewegungen zum Ausprobieren.

## Aufbau

```
AGENTS.md        Einstieg für KI-Werkzeuge
DESIGN.md        Designsprache und verbindliche Regeln
VERSION          Stand, den install.py in die Projekte schreibt
ui/              Fertige Bausteine zum Übernehmen
  winforms.md      Referenz Windows    c3-winforms.cs, c3-winforms.ps1
  web.md           Referenz Web        c3-ui.css, c3-ui.js
tokens/          Designwerte. tokens.json ist die einzige Quelle, der Rest ist generiert
components/      Aussehen und Verhalten jedes Bausteins
guidelines/      Übernahme, Sprache, Bewegung, Bauweise, Branding
examples/        Vorschau, Windows-Demo und Grundgerüste
assets/          Logos, Icons, Wallpaper
scripts/         Übernehmen, Erzeugen, Prüfen
wallpaper/       Animiertes Wallpaper für Windows, siehe guidelines/branding.md
taskleiste/      Glas-Taskleiste, Teil des Wallpaper-Programms
```

## Werte ändern

1. `tokens/tokens.json` bearbeiten.
2. `python scripts/build-tokens.py` ausführen.
3. `python scripts/check.py` ausführen. Prüft Kontraste, Sprachregeln, Originale, Links und ob Tokens, Referenz und Code zusammenpassen.
4. `VERSION` erhöhen.

Neue Grafiken kommen nach `assets/originals/`, danach `python scripts/build-assets.py` (benötigt Pillow) und die Prüfsumme in `SHA256SUMS` ergänzen.

Die Wallpaper erzeugt `python scripts/build-wallpapers.py` (benötigt Pillow und NumPy). Der Lauf dauert ein bis zwei Minuten.

Das Programmicon eines Produkts erzeugt `python scripts/build-product-icon.py <zeichen.svg> <zielordner>` (benötigt Pillow und resvg-py). Regeln für das Zeichen in [guidelines/branding.md](guidelines/branding.md).

Die Prüfung läuft auch automatisch bei jedem Push über GitHub Actions.

## Marke

`C3yPTaX` ist die projektübergreifende Entwicklermarke. Einzelne Produkte nutzen dieses Design-System, sind aber nicht Teil davon. Logos und Grafiken in `assets/` sind Markenzeichen von C3yPTaX und nicht zur Verwendung in fremden Projekten bestimmt.
