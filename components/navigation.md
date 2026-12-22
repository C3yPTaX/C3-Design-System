# Navigation, Tabs und Menüs

## Fensteraufbau

```
+--------------------------------------------------+
| Titelleiste 44 px   Icon  Produktname            |
+------------+-------------------------------------+
| Seiten-    | Seitentitel               Aktionen  |
| leiste     |                                     |
| 232 px     | Inhalt                              |
|            |                                     |
| Status     |                                     |
+------------+-------------------------------------+
```

Die Seitenleiste schwebt als Glasfläche mit `space.page` Abstand zum Rand. Im Web entfällt die Titelleiste, am Desktop bleibt es die native. Bei abgeschalteter Transparenz bleibt die Form gleich, nur die Fläche wird deckend.

Unter 760 px Breite wird aus der Seitenleiste eine schwebende untere Leiste, Symbol über Beschriftung, 52 px hoch. Am besten höchstens fünf Einträge. Sind es mehr, zeigt nur der aktive seinen Namen.

Kleine Werkzeuge bis fünf Bereiche brauchen keine Seitenleiste. Am Desktop stehen dann Tabs mit Linie direkt unter der Titelleiste, ohne Seitentitel. Im Web stehen Tabs mit Spur unter dem Seitentitel.

## Seitenleiste

| Eigenschaft | Wert |
| --- | --- |
| Breite | Web 232 px, Desktop 200 px |
| Fläche | `glass.panel` mit Lichtkante und Radius `lg`, ohne Glas `surface.card` |
| Innenabstand | Web 12 px, Desktop 8 px |
| Eintrag | Web 40 px, Desktop 32 px hoch, 2 px Abstand, Radius `sm`, Symbol 16 px plus Text `body` |
| Abschnittstitel | `caption`, `text.muted`, normale Schreibweise |
| Normal | Text `text.secondary`, Symbol `text.muted` |
| Hover | Fläche `glass.line`, Text `text.primary` |
| Aktiv | Fläche `glass.active`, ohne Glas `accent.subtle`. Symbol `accent.text` |

Die aktive Markierung gleitet beim Wechsel zum neuen Eintrag und streckt sich dabei. Zähler rechts im Eintrag als kleine runde Marke in `glass.line`. Unten in der Seitenleiste dürfen Verbindungsstatus und Version stehen.

Höchstens sieben Einträge pro Abschnitt. Einstellungen und Hilfe stehen unten.

## Tabs

| Eigenschaft | Wert |
| --- | --- |
| Höhe | Web 40 px, Desktop 32 px |
| Schrift | `label` |
| Spur | `glass.field`, Radius `control`, 3 px Innenabstand |
| Normal | `text.secondary` |
| Hover | `text.primary` |
| Aktiv | `text.primary` auf einer runden Markierung in `glass.active` |

**Tabs mit Linie** sind die Hauptnavigation eines Windows-Programms: 40 px hoch, ohne Spur, aktiver Tab in `accent.text` mit 2 px Linie in `accent.default` darunter. Die Linie gleitet genauso. Höchstens eine solche Leiste pro Fenster, Tabs darunter haben eine Spur.

- Tabs wechseln Ansichten desselben Inhalts. Sie lösen keine Aktionen aus.
- Die Markierung gleitet zum neuen Tab, die vordere Kante geht vor, die hintere zieht nach. Der neue Inhalt blendet ein und rückt 4 px hoch (`normal`).
- Tastatur: Pfeiltasten links und rechts wechseln den Tab, am Ende geht es vorne weiter.
- Höchstens sechs Tabs. Beschriftungen ein Wort, höchstens zwei.

## Menüs

Kontextmenüs und Aktionsmenüs (Button mit drei Punkten) teilen sich das Aussehen des Dropdowns:

- Popover in `glass.float` mit Lichtkante, Radius `md`, Schatten `md`, mindestens 180 px breit.
- Einträge in `size.row.compact` mit Symbol in `text.muted`. Tastenkürzel rechtsbündig in `caption`.
- Gruppen durch eine Trennlinie. Destruktive Einträge stehen zuletzt und sind in `status.danger`.
- Das Menü öffnet am Auslöser. In der linken Fensterhälfte steht es bündig zur linken Kante, sonst zur rechten. Ohne Platz nach unten klappt es nach oben.
- Im Web wächst es aus der Mitte seines Auslösers, damit klar ist, wozu es gehört.
- Klick außerhalb, Escape oder Scrollen schließt.

Bewegung: wie Dropdown. Öffnen `slow` `liquid`, Schließen `fast` `exit`.

## Schritte

Für Abläufe mit fester Reihenfolge: Einrichtung, Installation, Bestellung. Im Web `c3-steps`, unter Windows `C3Steps`. Den Satz unter dem Titel gibt es nur im Web.

| Zustand | Marke | Titel |
| --- | --- | --- |
| Offen | Kreis 24 px mit Rahmen `border.control`, Nummer in `text.muted` | `text.secondary` |
| Aktiv | Rahmen 2 px `accent.default`, Nummer in `accent.text` | `text.primary` |
| Erledigt | Rahmen `status.successBorder`, Symbol `check` in `status.success` | `text.primary` |
| Fehler | Rahmen `status.dangerBorder`, Symbol `close` in `status.danger` | `status.danger` |

- Untereinander mit 12 px zwischen Marke und Text, verbunden durch eine Linie in `glass.line`. Nebeneinander für höchstens fünf kurze Schritte, unter 760 px wieder untereinander.
- Titel `label`, darunter optional ein Satz in `small` und `text.muted`, der sagt, was gerade geschieht oder was fehlt.
- Es ist immer höchstens ein Schritt aktiv. Der aktive Schritt dreht und pulsiert nicht, Laufendes zeigt ein Fortschritt daneben.
- Der Zustand steht für Sprachausgaben als Text am Schritt (`Erledigt`, `Aktiv`, `Fehler`, `Offen`).
- Beim Wechsel gehen Farben in `normal` über, das Symbol blendet ein.

## Titelleiste

Die native Titelleiste von Windows wird dunkel geschaltet (siehe [platforms.md](../guidelines/platforms.md)). Wenn eine eigene Titelleiste gezeichnet wird: `size.titlebar` hoch, `bg.subtle`, Icon 20 px, Produktname in `label`, Fensterknöpfe 46 px breit, Schließen beim Hover in `status.dangerSolid`.
