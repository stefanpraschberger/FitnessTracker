# Einfachere Startseite und direktere Eingabe im Training

**Status:** In Progress
**Plan:** [0005-einfachere-startseite-und-training.plan.md](0005-einfachere-startseite-und-training.plan.md)

## 1. Zusammenfassung
Die Startseite zeigt zuerst die Woche und blendet Nebensachen ein, statt alles auf einmal zu zeigen. Vergangene
Trainings sind direkt im Kalender lesbar. Im Training ändert der Nutzer Gewicht und Wiederholungen je Satz ohne
Aufklappen. Nummer 0004 bleibt für das dunkle Farbschema reserviert.

## 2. Ziel und Problem
Rückmeldung des Projekteigners vom 2027-01-02 nach dem Test von Spec 0002 und 0003: „sehr viel Info auf der
Startseite“, Trainingstag und Training zeigen zu viele vergangene Einheiten, Wiederholungen sind umständlich
zu ändern.

## 3. Nutzer und Rollen
Ein Nutzer, wie in Spec 0001.

## 4. Umfang
### Im Umfang
- Startseite neu geordnet, vergangene Wochen und übrige Trainingstage eingeklappt, Sicherung als Symbol
- Training im Kalender mit Übungen, Wiederholungen und Gewichten ansehen
- Trainingstag als kompakte Liste, letzte zwei Einheiten auf Wunsch
- Training: Wiederholungen direkt ändern, Hinweis leeren, letzte zwei Einheiten auf Wunsch

### Nicht im Umfang
- Dunkles Farbschema — weil dafür Spec 0004 vorgesehen ist
- Änderungen an Plänen, Übungen und „Aktivitäten“ — weil die Rückmeldung sie nicht nennt
- Auswahl, welche Teile die Startseite zeigt — weil eine feste, einfache Ordnung zuerst erprobt wird

## 5. Ablauf
1. Der Nutzer öffnet die App und sieht die laufende Woche.
2. Er tippt auf einen Tag, dann auf das Training, und liest Übungen, Wiederholungen und Gewichte.
3. Er öffnet das nächste Training, startet es und passt Gewicht und Wiederholungen je Satz an.
4. Er leert einen Hinweis, den er umgesetzt hat.

## 6. Geschäftsregeln
Die Regeln der Specs 0001 bis 0003 gelten weiter, soweit Abschnitt 10 sie nicht ersetzt.

- **R301 Geleerter Hinweis:** Leert der Nutzer einen Hinweis nach R107, zeigt die App ihn nirgends mehr als
  Hinweis. Die Anmerkung bleibt im alten Training und in „Letzte Einheiten“ erhalten. Eine neuere Anmerkung
  ergibt wieder einen Hinweis; eine ältere rückt nicht nach.
- **R302 Letzte zwei:** „Letzte zwei Einheiten“ sind die zwei neuesten nach R104 und R105. Sie sind beim Öffnen
  einer Seite ausgeblendet.
- **R303 Wiederholungen außerhalb des Bereichs:** Im Training ist jede ganze Zahl ab 1 zulässig, auch unter
  oder über dem Bereich nach R111.

## 7. Daten
Neu ist je Übung, bis zu welcher Anmerkung der Hinweis geleert wurde. Bestehende Daten und Sicherungen ohne
diese Angabe bleiben lesbar. Keine sensiblen Daten.

## 8. UI-Anforderungen
Die Skizzen zeigen Inhalt und Reihenfolge, nicht das endgültige Aussehen.

**Startseite**
```
FitnessTracker                      [!]   Symbol nur, wenn eine Sicherung fehlt
[Trainingsplan B läuft · Fortsetzen]      nur bei laufendem Training

Diese Woche        KW 53 · 28.12.–03.01.
Mo  Di  Mi  Do  Fr [Sa] So
28  29  30  31  1   2   3
G   G   G   G
G Gym 4/3 ✓   H HIIT 0/1   M Mobilität 0/3

Donnerstag, 31.12.
G Trainingsplan A                     ▾
  Hackenschmidt      11/10/10 × 95 kg
  Lat-Zug eng        11/10 × 100 kg
  [Training bearbeiten]

▸ Vergangene Wochen                       eingeklappt: Diagramm und Wochenliste

ALS NÄCHSTES
Trainingsplan B                       ›
▸ Anderer Trainingstag                    eingeklappt: übrige Tage
Winter · Woche 53 von 66

Eintragen für Donnerstag, 31.12.
[HIIT] [Mobilität] [Laufen] …
Einträge und eigene Arten
```

**Trainingstag**
```
Trainingsplan B                [Bearbeiten]
7 Übungen · im Plan „Winter“
[ Training starten ]
[ ] Letzte zwei Einheiten zeigen

Hip Thrust                    3 × 10–12 Wdh.
  Hinweis 30.12.: Gewicht steigern
Lying Leg Curls               2 × 10–12 Wdh.
…
```
Jede Übung ist eine Zeile statt einer Karte; die Ersatzübung steht klein darunter.

**Übung im Training**
```
Hip Thrust                 Soll: 10–12 Wdh.
Hinweis 30.12.: Gewicht steigern      [✕]
Satz 1   [ 140 ] kg    [−] 12 [+] Wdh.
Satz 2   [ 140 ] kg    [−] 11 [+] Wdh.
Satz 3   [ 140 ] kg    [−] 10 [+] Wdh.
[− Satz] [+ Satz]               [Erledigt]
▸ Letzte zwei Einheiten
▸ Anmerkung, Ausführung, Ersatzübung
```

## 9. Akzeptanzkriterien
IDs beginnen bei AC-301.

### Kalender und Startseite
- **AC-301** Die App muss die Startseite in dieser Reihenfolge anzeigen und nicht zutreffende Teile weglassen:
  laufendes Training, Update-Meldung und Speicherfehler, Wochenkalender mit Zielständen, Einheiten des
  gewählten Tages, „Vergangene Wochen“, nächster Trainingstag (ohne aktiven Plan die Hinweise aus AC-005 und
  AC-032), Knöpfe zum Eintragen.
- **AC-302** Wenn der Nutzer in der Tagesansicht auf ein Gym-Training tippt, muss die App darunter jede erledigte
  Übung mit Wiederholungen oder Sekunden und Gewicht je Satz und, falls vorhanden, Anmerkung zeigen; ein
  weiterer Tipp blendet sie aus.
- **AC-303** Solange ein Training so eingeblendet ist, muss die App den Weg zu dessen Protokoll anbieten.
- **AC-304** Wenn der Nutzer die Startseite öffnet, muss die App „Vergangene Wochen“ eingeklappt zeigen. Wenn er
  es aufklappt, muss sie Diagramm und Wochenliste nach Spec 0003 zeigen.
- **AC-305** Solange die Erinnerung nach AC-028 zutrifft, muss die App statt des Meldungstextes ein Symbol oben auf
  der Startseite zeigen. Wenn der Nutzer es antippt, muss sie den Text mit dem Weg zur Sicherung zeigen.
- **AC-306** Solange ein Plan aktiv ist, muss die App den nächsten Trainingstag und den Planfortschritt zeigen und
  die übrigen Trainingstage erst nach einem Tipp auf „Anderer Trainingstag“.
- **AC-307** Die App muss über den Knöpfen zum Eintragen das gewählte Datum nennen. Solange kein Tag gewählt ist,
  muss sie die Knöpfe weglassen.

### Trainingstag
- **AC-308** Wenn der Nutzer einen Trainingstag öffnet, muss die App je Übung Name, Sätze, Wiederholungen oder
  Sekunden, Hinweis und Ersatzübung zeigen, aber keine vergangene Einheit.
- **AC-309** Wenn der Nutzer „Letzte zwei Einheiten zeigen“ einschaltet, muss die App sie nach R302 bei allen
  Übungen zeigen, ohne Einheit „Noch keine Einheit“; beim Ausschalten muss sie sie ausblenden.

### Training
- **AC-310** Die App muss im laufenden Training und im Protokoll je Satz Gewicht und Wiederholungen oder Sekunden
  ohne Aufklappen änderbar zeigen.
- **AC-311** Wenn der Nutzer bei einem Satz Minus oder Plus wählt, muss die App dessen Wiederholungen oder
  Sekunden um 1 ändern und die übrigen Sätze beibehalten; bei 1 muss Minus gesperrt sein.
- **AC-312** Wenn der Nutzer eine Zahl ab 1 außerhalb des Bereichs einträgt, muss die App sie nach R303 speichern.
- **AC-313** Wenn der Nutzer im Training eine Übung ansieht, muss die App ihre letzten zwei Einheiten erst nach
  einem Tipp auf „Letzte zwei Einheiten“ zeigen.
- **AC-314** Wenn der Nutzer einen Hinweis im Training leert, muss die App ihn nach R301 dauerhaft ausblenden.
- **AC-315** Solange eine eigene Anmerkung an der Stelle des Hinweises steht, muss der Knopf zum Leeren
  diese Anmerkung entfernen und den Hinweis wieder zeigen, falls er nicht geleert wurde.
- **AC-316** Falls das Speichern aus AC-311, AC-314 oder AC-315 fehlschlägt, muss die App das melden und „Erneut
  versuchen“ anbieten.

### Daten und Anzeige
- **AC-317** Wenn der Nutzer eine Sicherung ohne Angaben zu geleerten Hinweisen einliest, muss die App sie annehmen.
- **AC-318** Bei 360 Pixel Breite muss die App Startseite, Trainingstag und Training ohne waagrechtes Scrollen zeigen.

**Abnahme:** Der Projekteigner prüft am eigenen Handy, ob die Startseite einfach genug ist und ob er im Training
Wiederholungen mit einer Hand ändern kann.

## 10. Ersetzte Teile früherer Specs
| Bisher | Neu |
| --- | --- |
| Spec 0001, AC-014 Wiederholungen nach dem Aufklappen | AC-310, AC-311 |
| Spec 0001, §8 zusammengefasste Werte in der Trainingszeile | AC-310: Name in der Zeile, Werte je Satz in Feldern |
| Spec 0002, AC-110 letzte fünf Einheiten am Trainingstag | AC-308, AC-309 |
| Spec 0002, AC-122 letzte fünf Einheiten im Training | AC-313 |
| Spec 0002, R107 Hinweis bleibt bis zur neueren Anmerkung | R301 |
| Spec 0003, AC-202 übrige Trainingstage immer sichtbar | AC-306 |
| Spec 0003, AC-205 Reihenfolge | AC-301 |
| Spec 0003, AC-211 Knöpfe in der Tagesansicht | AC-301, AC-307 |
| Spec 0003, AC-214 Tipp öffnet das Protokoll | AC-302, AC-303 |

## 11. Annahmen
| ID | Annahme | Begründung | Folge, falls falsch |
| --- | --- | --- | --- |
| A-301 | „Die vergangenen 2 Übungen“ meint die letzten zwei Einheiten derselben Übung | Beide Seiten zeigen heute die letzten fünf Einheiten je Übung | R302, AC-309, AC-313 ändern sich |
| A-302 | „Hinweisfeld leeren“ meint den gelben Hinweis vom letzten Mal | Er bleibt heute stehen, bis es eine neuere Anmerkung gibt | R301, AC-314 entfallen |
| A-303 | Das Training im Kalender ist zum Lesen; geändert wird im Protokoll | „einzusehen“ | Eingabefelder auch im Kalender |

## 12. Offene Punkte
- **O-301** ~~Reihenfolge der Startseite~~ Zugestimmt am 2027-01-02 durch den Projekteigner (AC-301).

## 13. Technische Hinweise
- Das Protokoll ist heute schon über Kalendertag und Trainingsname erreichbar; neu ist die Anzeige ohne Seitenwechsel.
- `WorksheetRow` dient Training und Protokoll; `UnitList` zeigt fest fünf Einheiten.
- Smart App Control blockierte am 2027-01-02 frisch gebaute Testbibliotheken (0x800711C7). Ohne Lösung sind die
  Quality Gates lokal nicht nachweisbar; GitHub Actions führt nur Build, Format und Unit-Tests aus.

## 14. Definition of Done
Alle Kriterien sind durch Tests belegt, alle Quality Gates sind grün, die Memory Bank ist abgeglichen und der
Projekteigner hat abgenommen.
