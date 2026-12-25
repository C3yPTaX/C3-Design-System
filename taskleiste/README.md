# Taskleiste

Macht aus der Taskleiste von Windows 11 schwebendes Glas, passend zum animierten Wallpaper. Sie ist Teil von `C3-Wallpaper.exe` und wird mit `wallpaper\build.ps1` gebaut. Einstellungen stehen dort in der Karte Taskleiste.

| Situation | Darstellung |
| --- | --- |
| Freier Desktop | Schwebende Inseln für Apps und Uhr, dazwischen ist das Wallpaper zu sehen |
| Fenster maximiert oder unten eingerastet | Durchgehende Leiste ohne Lücken, etwas deckender |
| Ausgeschaltet | Die normale Taskleiste von Windows |

Alle Wechsel fließen in `duration.glide` mit `easing.liquid`. Bei reduzierter Bewegung wechselt die Leiste sofort.

## Gestaltung

- Inseln mit `radius.md`. Der Abstand zählt ab dem sichtbaren Symbol, nicht ab der Schaltfläche. So wirken Windows-Symbol und Uhr gleich weit vom Rand entfernt.
- Kante in `glass.edge` und `glass.edgeLow`, Saum in `surface.popover`. Er ist 3 px breit und hält die Hover-Flächen von Windows vom Rand fern. Angedockt bleibt nur eine Linie in `glass.line`, die Deckkraft ist mindestens die von `glass.float`.
- Das Windows-Symbol bleibt klein, auch neben großen Programmsymbolen. Zeigt man darauf, wächst es in `duration.fast` auf die Größe von Windows. Ebenso bei offenem Startmenü und solange Symbole wandern.
- Sind die Transparenzeffekte in Windows aus, ist die Leiste deckend. Die Einstellung wird beim Start gelesen.

## Bauweise

`Leiste.cs` ändert nur Form und Deckkraft des Fensters und legt eine Lichtkante darüber, die Klicks durchlässt. Es lädt keinen Code in den Explorer. Der Schalter Kleine Programmsymbole setzt die Einstellung von Windows für kleinere Schaltflächen, ausgeschaltet bleiben die Symbole immer groß. Ereignisse von Windows wecken das Programm, ein Grundtakt von 250 ms fängt den Rest auf. Angedockt ruht die Suche nach Symbolen. Windows kennt nur eine Größe für Startknopf und Programme zugleich, das kleine Windows-Symbol liegt deshalb als eigenes Bild über dem großen.

`C3-Wallpaper.exe --ende` setzt die Leiste zurück, auch nach einem Absturz.

Grenzen:

- Die Deckkraft gilt für die ganze Leiste, auch für Symbole.
- Das Wallpaper scheint durch, wird aber nicht weichgezeichnet.
- In Inseln entfällt die Schaltfläche zum Anzeigen des Desktops ganz rechts. `Win+D` geht weiter.
- Nur die Leiste auf dem Hauptbildschirm wird gestaltet.
