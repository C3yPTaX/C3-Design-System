# Branding

Alle Dateien liegen in [`assets/`](../assets/). Der Stil heißt Glas: eine dunkle Glaskachel mit feiner Lichtkante und cyanfarbenem Licht von unten, darauf helle Formen und genau ein Teil in Cyan. Logo, Marken-Icon und alle Produkt-Icons teilen sich diese Kachel.

Die Formen stehen als Vektor in `scripts/marke.py`, die Farben in `color.brand`. Logos, Icons und Profilbild erzeugt `python scripts/build-assets.py`, die Wallpaper `python scripts/build-wallpapers.py`. Fertige Dateien nie von Hand ändern.

## Übersicht

| Asset | Datei | Einsatz |
| --- | --- | --- |
| Hauptlogo mit Schriftzug | `logo/c3yptax-logo-{256,512,1024}.png`, `logo/c3yptax-logo.svg` | Startbildschirm, Über-Dialog, README, Dokumentation |
| Kompaktlogo ohne Schrift | `mark/c3yptax-mark-{128,256,512,1024}.png`, `mark/c3yptax-mark.svg` | Wenn der Name schon sichtbar ist oder wenig Platz ist |
| Schriftzug | `logo/c3yptax-wordmark.svg` | Neben oder unter dem Kompaktlogo, nur auf dunklem Grund |
| Marken-Icon | `icon/c3yptax.ico` | Zeichen der Marke, Programmicon für Produkte ohne eigenes Produkt-Icon |
| Marken-Icon als PNG | `icon/c3yptax-icon-{16 bis 256}.png` | Favicon, Web-Manifest, plattformübergreifende Apps |
| Icon des Design-Systems | `product-icon/c3-designsystem/` | Produkt-Icon von C3-DesignSystem mit seinem Zeichen |
| Icons ohne eigenes Repository | `product-icon/c3-cleanup/`, `product-icon/c3-scan/`, `product-icon/c3-television/` | Quelle für Produkte, die ihr Icon noch nicht selbst führen |
| Profilbild | `profile/c3yptax-avatar-{256,512,1024}.jpg` | GitHub, Foren, Social Media |
| Wallpaper mit Schriftzug | `wallpaper/c3yptax-wallpaper-wordmark-{1920x1080,2560x1440,3840x2160}.png` | Desktop, Präsentationstitel |
| Wallpaper ohne Schriftzug | `wallpaper/c3yptax-wallpaper-{1920x1080,2560x1440,3840x2160}.png` | Desktop, Hintergrund für Titelfolien mit eigenem Text |

## Originale

`assets/originals/` bewahrt das Logo der Versionen 1 und 2 auf, mit Chip-Rahmen und Leuchten. Die Buchstaben des heutigen Logos sind davon nachgezeichnet. Die Originale bleiben unverändert und werden in neuen Oberflächen nicht mehr verwendet. Prüfsummen stehen in `assets/originals/SHA256SUMS`, `scripts/check.py` meldet jede Veränderung.

## Wallpaper

Die Wallpaper gibt es in Full HD, WQHD und 4K, jeweils mit und ohne Schriftzug.

- Das Kompaktlogo steht klein in der Mitte.
- Der Grund ist `color.bg.canvas` mit einem schwachen Lichthof in Cyan.
- Dünne Höhenlinien geben Tiefe. Sie laufen nur außen, um das Logo bleibt es ruhig.
- Keine Schaltkreislinien, keine Lichtkeile, keine HUD-Leiste.

Alles ist Vektor und wird in jeder Auflösung neu gezeichnet, nichts wird hochskaliert.

## Marken-Icon

Das Marken-Icon ist das Kompaktlogo mit transparenten Ecken.

- **16 bis 32 px:** eigene Fassung mit größeren Buchstaben, weiterer Lücke und ohne Schatten.
- **ab 40 px:** das Kompaktlogo.

Beide Fassungen stecken gemeinsam in `c3yptax.ico` (16, 20, 24, 32, 40, 48, 64, 128, 256 px). Windows wählt je nach Anzeige automatisch die passende Größe, auch bei 125 und 150 Prozent Skalierung.

Verwendung:

- EXE-Dateien, Taskleiste, Fenstersymbol, Startmenü: nur für Produkte ohne eigenes Produkt-Icon (siehe unten).
- Ordner wie `App`: **kein** eigenes Ordnersymbol, keine `desktop.ini`.
- In WinForms: `$form.Icon = New-Object System.Drawing.Icon($pfad)`. Beispiel in [`examples/winforms-demo.ps1`](../examples/winforms-demo.ps1).
- Im Web: `icon/c3yptax-icon-32.png` und `-64.png` als Favicon.

## Produkt-Icons

Jedes Produkt bekommt ein eigenes Programmicon, damit sich die Anwendungen auf dem Desktop und in der Taskleiste unterscheiden. Die Kachel ist bei allen gleich, darauf steht statt C3 ein Produktzeichen. Das Icon mit C3 bleibt das Zeichen der Marke. Solange ein Produkt kein eigenes Zeichen hat, nutzt es `icon/c3yptax.ico`.

`python scripts/build-product-icon.py <zeichen.svg> <zielordner>` erzeugt ICO und PNG in allen Größen, mit `--profil` dazu ein quadratisches Profilbild, zum Beispiel für einen Discord-Server. Beispiele sind die Ordner unter `product-icon/`.

Aufbau der Datei:

- SVG mit `viewBox="0 0 100 100"`. Das Zeichen bleibt zwischen 4 und 96.
- Jede Form trägt eine Klasse. Farben, Strichstärken und Verläufe kommen aus dem Skript und stehen nie in der Datei.

| Klasse | Wirkung |
| --- | --- |
| `vorn` | Fläche in Cyan, der eine Blickpunkt des Zeichens |
| `hinten` | Dunkle Fläche mit heller Kontur |
| `linie-vorn`, `linie-hinten` | Runde Linie in Cyan oder hell |
| `loch`, `linie-loch` | Dunkle Aussparung in einer Cyan-Fläche |
| `status` | Kleiner grüner Punkt, nur wenn das Produkt etwas überwacht |

- Optional zwei Gruppen: `<g id="gross">` und `<g id="klein">`. Bis 24 px gilt die kleine Fassung. Sie lässt Details weg und lohnt sich, sobald das Zeichen mehr als drei Formen hat.
- Ein Zeichen ohne Klassen, wie bis Version 2, erscheint ganz in Cyan.

Regeln für das Zeichen:

- Ein Motiv, das die Aufgabe des Produkts zeigt. Keine Buchstaben, kein C3.
- Genau ein Teil in Cyan, der Rest hell. Bei Linien, die dazugehören, darf Cyan sich wiederholen.
- Runde Ecken und gleichmäßige Lücken von mindestens 8 Einheiten. Feinere Details verschwinden bei 16 px.
- Kein Leuchten, keine Schaltkreise, kein Chip-Rahmen, kein Fadenkreuz.
- Das fertige Icon und sein Zeichen liegen im Produkt. Solange ein Produkt kein erreichbares Repository hat, liegen sie unter `product-icon/<produkt>/` und werden von dort übernommen.

## Regeln

- Hauptlogo, Schriftzug und Wallpaper stehen immer auf dunklem Grund. Kompaktlogo und Icons bringen ihre Kachel mit und funktionieren auch auf hellem.
- Um das Logo bleibt Freiraum von mindestens einem Viertel seiner Breite.
- Logos nicht verzerren, umfärben, beschneiden oder mit Effekten versehen.
- In der Titelleiste einer Anwendung steht das Icon in 16 bis 20 px, nie das Hauptlogo.
- Wallpaper sind keine GUI-Hintergründe. Hinter Formularen, Tabellen und Text bleibt die Fläche ruhig und einfarbig.
- Komplette Wallpaper nie als Icon, Logos nie als dauerhafter Hintergrund.
- Ein Splash-Screen darf das Hauptlogo groß auf `color.bg.canvas` zeigen, für höchstens die Dauer des Ladevorgangs.

## Produktnamen

Produkte heißen `C3-Name`. In Fenstertiteln steht der Produktname, nicht `C3yPTaX`. Die Marke erscheint im Über-Dialog und in der Dokumentation.
