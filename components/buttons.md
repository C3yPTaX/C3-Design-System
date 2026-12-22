# Buttons

## Varianten

| Variante | Fläche | Text | Einsatz |
| --- | --- | --- | --- |
| Primär | `accent.default` | `text.onAccent` | Die eine Hauptaktion eines Bereichs: Speichern, Anlegen, Starten |
| Sekundär | `glass.control`, Rahmen `glass.line` | `text.primary` | Alle anderen Aktionen: Abbrechen, Exportieren |
| Ghost | transparent | `text.secondary` | Werkzeugleisten, Tabellenzeilen, Schließen-Symbol |
| Destruktiv | `status.dangerSolid` | Weiß | Endgültiges Löschen, meist im Bestätigungsdialog |
| Halten | `status.dangerSubtle`, Füllung `status.dangerSolid` | `status.danger`, auf der Füllung Weiß | Löschen ohne Dialog |

## Maße

| Größe | Web | Desktop | Innenabstand seitlich | Einsatz |
| --- | --- | --- | --- | --- |
| Klein | 32 px | 28 px | 12 px | Tabellenzeilen, Werkzeugleisten, Karten |
| Standard | 40 px | 32 px | 16 px | Überall sonst |
| Groß | 44 px | 40 px | 20 px | Einzelne Hauptaktion auf leeren Seiten, Touch |

Symbol-Buttons sind so breit wie hoch, mit 16 px Symbol. Radius `control`, also rund, Schrift `label`, Abstand Symbol zu Text 8 px.

## Zustände

| Zustand | Primär | Sekundär | Ghost |
| --- | --- | --- | --- |
| Hover | `accent.hover` | `surface.controlHover` | Fläche `glass.line`, Text `text.primary` |
| Gedrückt | `accent.pressed`, Skalierung `scale.press` | `surface.controlPressed`, `scale.press` | wie Hover, `scale.press` |
| Fokus | 2 px Ring `border.focus`, 2 px Abstand | gleich | gleich |
| Deaktiviert | `surface.disabled`, Text `text.disabled` | gleich | gleich |
| Laden | Spinner links, Text wird zur Verlaufsform (`Wird gespeichert`), gesperrt, die Farbe bleibt | gleich | gleich |

Der destruktive Button wird beim Hover dunkler statt heller, damit der weiße Text lesbar bleibt.

## Halten zum Bestätigen

- Beschriftung nennt die Geste: `Zum Löschen halten`.
- Funktioniert mit Maus, Finger, Enter und Leertaste. Loslassen vor dem Ende bricht ab.
- Ein kurzer Klick unter 350 ms öffnet den Bestätigungsdialog. So bleibt die Aktion erreichbar, wenn jemand nicht halten kann.
- Danach zeigt ein Toast das Ergebnis.

## Button wird Fortschritt

- Nur bei bekannter Dauer über 1 Sekunde. Sonst der Spinner aus der Tabelle oben.
- Die Breite bleibt stehen. Aus der Fläche wird ein 8 px hoher Balken, darüber steht der Prozentwert.
- Fertig: Haken und Ergebnis (`Installiert`), nach etwa 2 Sekunden wieder die Beschriftung.
- Fehler: Fläche in `status.dangerSolid` mit `Erneut versuchen`. Die Ursache steht daneben oder in einem Toast.

## Regeln

- Höchstens ein primärer Button pro Bereich. In Dialogen steht er rechts außen.
- Beschriftung ist ein Verb, gegebenenfalls mit Objekt: `Speichern`, `Profil anlegen`. Nie `OK` oder `Ja`.
- Symbole nur, wenn sie die Bedeutung schneller machen (Plus, Download). Nicht jeder Button braucht eines.
- Symbol-Buttons ohne Text haben immer einen Tooltip und eine zugängliche Bezeichnung.
- Buttons werden nicht abgeschnitten. Wenn der Text nicht passt, wird er kürzer.
- Deaktivierte Buttons erklären sich durch den Kontext. Wenn nicht klar ist, warum, lieber aktiv lassen und beim Klick erklären.

## Bewegung

Farbwechsel `fast` mit `standard`, Drücken `instant`. Kein Hover-Anheben bei Buttons.
