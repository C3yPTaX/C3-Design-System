# Tabellen und Listen

## Tabelle

| Eigenschaft | Wert |
| --- | --- |
| Kopfzeile | Web 36 px, Desktop 28 px, `caption` in Semibold, `text.muted`, Linie darunter `glass.line` |
| Zeile | Web 44 px, kompakt 36 px. Desktop 32 px, kompakt 28 px |
| Zeilenlinie | 1 px `glass.line` |
| Text | `body`. Erste Spalte `text.primary`, weitere `text.secondary` |
| Zellabstand | 12 px seitlich, erste und letzte Spalte 16 px |
| Hover | Fläche `glass.edgeLow`, `fast` |
| Ausgewählt | Fläche `glass.active` mit Radius `sm`, 8 px Abstand zum Kartenrand, erste Spalte in `accent.text` |

Regeln:

- Keine Zebrastreifen und keine senkrechten Linien.
- Text linksbündig, Zahlen rechtsbündig mit gleich breiten Ziffern.
- Status als Badge in einer eigenen Spalte.
- Zeilenaktionen rechts: höchstens eine sichtbare Aktion als kleiner Button, der Rest im Aktionsmenü. Die Aktionsspalte hat eine feste Breite, damit nichts springt.
- Jede Spalte ist mindestens so breit wie ihr längster Inhalt. Der übrige Platz verteilt sich nach festen Anteilen. Reicht er nicht, geben nur die breitesten Spalten nach und ihre langen Texte brechen in zwei Zeilen `caption` um.
- Spaltenköpfe sind kurz und vollständig. Lange Werte in Zellen dürfen umbrechen oder die Tabelle scrollt waagerecht. Beschriftungen werden nicht abgeschnitten.
- Über der Tabelle eine Werkzeugleiste: Suche links, Filter daneben, seltene Aktionen rechts.
- Am Desktop scrollt die Tabelle in ihrer Karte, die Kopfzeile bleibt stehen. Die Bildlaufleiste ist 4 px breit und wird unter dem Mauszeiger breiter.
- Unter der Tabelle die Anzahl der Einträge in `caption`.
- Ein Klick auf den Spaltenkopf darf sortieren: aufsteigend, absteigend, ursprünglich. Ein kleiner Chevron zeigt die Richtung, nach oben für aufsteigend. Der Kopf ist per Tab erreichbar, Enter und Leertaste sortieren, die Richtung steht für Sprachausgaben am Kopf.
- Zahlen sortieren nach Wert, Daten nach Zeit, alles andere nach Alphabet ohne Rücksicht auf Groß und Klein. Zahlen mit Einheit gelten als Text. Im Web stehen in gemischten Spalten Zahlen vor Daten und Daten vor Text. Bei Gleichstand bleibt die Reihenfolge. Spalten ohne Inhalt zum Sortieren, etwa Aktionen, haben keinen Button.
- Kommt während einer Sortierung eine Zeile dazu, wird sie einsortiert. Nach dem Zurücksetzen steht sie dort, wo das Programm sie eingefügt hat.
- Lädt die Seite ihre Zeilen nach oder sortiert der Server, setzt die Tabelle nur den Zustand und meldet die Wahl. Im Web `data-sortable` an `c3-table`, unter Windows `C3Table` mit `Sortable` und `SortBy`.
- Ist die Tabelle nach Zeit geordnet, erscheinen neue Einträge oben. Sonst dort, wo sie hingehören. Sie blenden ein und leuchten in `glass.active` auf, das über `loop` ausklingt.
- Leere Tabelle zeigt den leeren Zustand aus [feedback.md](feedback.md), keine leere Kopfzeile.

## Liste

Für einfache Abfolgen wie Aktivität, Benachrichtigungen oder Dateien.

- Eintrag im Web mindestens 48 px, am Desktop 40 px, Trennlinie `glass.line`, letzter Eintrag ohne Linie.
- Links ein Symbol in `text.muted`, bei Status in der Statusfarbe, ohne Fläche dahinter, dann Text in `small`, rechts Zeit oder Wert in `caption`.
- Wichtige Begriffe im Text dürfen in Semibold und `text.primary` stehen.
- Klickbare Einträge bekommen Hover wie Tabellenzeilen und einen Radius `sm`.

## Protokoll

Für laufende Meldungen eines Vorgangs. Im Web `c3-log` mit `C3.log`, unter Windows `C3Log`.

- Vertiefte Fläche `glass.field` mit Radius `sm`, im Web 240 px hoch, wenn die Umgebung nichts vorgibt.
- Eine Zeile hat Zeit, Art und Text: Zeit in `text.muted` mit gleich breiten Ziffern, die Art als Symbol 14 px in der Statusfarbe (`ok`, `info`, `warn`, `error`), der Text in `code` mit 12 px und `text.secondary`. Warnungen und Fehler stehen in `text.primary`. Zeilen ohne Art haben kein Symbol.
- Lange Texte brechen um, nichts wird abgeschnitten.
- Das Protokoll folgt dem Ende. Scrollt jemand nach oben (Rad, Finger, Pfeil nach oben, Bild auf, Umschalt und Leertaste, Pos1 oder Ziehen am Balken), bleibt es stehen und zeigt unten rechts den Knopf `Zum Ende`. Am Ende angekommen oder mit der Taste Ende folgt es wieder. Neue Zeilen und ein Klick ins Protokoll halten es nie an. Solange beim Markieren die Maustaste gedrückt ist, springt nichts unter dem Zeiger weg.
- Auch bei tausenden Zeilen bleibt es flüssig: Gesetzt und gezeichnet wird nur, was zu sehen ist, markieren und kopieren lässt sich trotzdem alles.
- Wird es erst später sichtbar oder ändert sich seine Breite, steht es danach wieder am Ende.
- Es hält höchstens eine feste Zahl von Zeilen, die ältesten fallen weg. Voreingestellt sind im Web 500, unter Windows 5000 (`Limit`).
- Unter Windows steht der Text in `body`, mit `Mono` in `code`.
- Neue Zeilen blenden nicht ein und verschieben nichts weich. Es wird höchstens einmal je Bild gesprungen, verdeckt gar nicht.
- Per Tastatur erreichbar und scrollbar. Geheimnisse wie Keys und Passwörter stehen nie im Protokoll.

## Kennzahlen

Kennzahlen stehen nebeneinander in einer gemeinsamen Karte, getrennt durch Linien in `glass.line`: Beschriftung `small` in `text.muted`, Wert im Web `title`, am Desktop `heading`, darunter eine Zeile Kontext in `caption`. Positive Entwicklung darf in `status.success` stehen, sonst bleibt alles neutral. Keine Diagramme ohne Achsen und Beschriftung.
