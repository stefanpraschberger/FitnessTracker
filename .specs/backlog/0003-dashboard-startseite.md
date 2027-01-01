# Dashboard auf der Startseite

**Status:** Draft
**Plan:** _none yet_

## 1. Zusammenfassung
Die Startseite wird zum Dashboard: oben der laufende Plan mit dem nächsten Trainingstag, darunter die
Woche als Kalender, ein Diagramm der letzten acht Wochen und die vergangenen Wochen als Liste. Ein Tipp
auf einen Tag zeigt dessen Einträge und nimmt neue auf. Die Spec baut auf
[Spec 0001](../active/0001-trainingsplan-und-gym-protokoll.md) und
[Spec 0002](../active/0002-trainingstage-und-uebungsverlauf.md) auf; ihre Regeln R1 bis R3, R8, R9 und
R11 gelten weiter.

## 2. Ziel und Problem
Heute nennt die Startseite nur Summen der laufenden Woche. An welchem Tag etwas geschah und wie frühere
Wochen liefen, ist nur über lange Listen auf anderen Seiten zu finden. Künftig erkennt der Nutzer auf
einer Seite, was als Nächstes ansteht, was er diese Woche getan hat und ob er seine Ziele hält.

**Nutzer:** der Projekteigner allein, vor allem am Handy; keine Rollen.

## 3. Umfang
### Enthalten
- Plankarte mit Fortschritt und großem nächsten Trainingstag
- Wochenkalender mit Kürzeln, Zielständen und Tagesansicht zum Eintragen und Löschen
- Rückblick auf alle vergangenen Wochen mit Zielerreichung
- Diagramm der letzten acht Wochen
- Eintragen mit freiem Datum auf der Seite „Aktivitäten“

### Nicht enthalten
- Dunkles Farbschema — weil es alle Masken betrifft und eine eigene Spec (0004) bekommt
- Serien wie „4 Wochen in Folge“ — weil der Nutzer sie nicht für diese Version gewählt hat
- Kalorien, Wasser, Körpermesswerte — weil die App dafür noch keine Daten hat
- Trainings im Kalender nachtragen, korrigieren oder löschen — weil es das unter „Trainings“ schon gibt
- Geplante Termine im Kalender — weil Trainingstage bewusst keine Wochentage haben (Spec 0002, §4)
- Wochenziele je Woche festhalten — weil der Nutzer die Bewertung nach dem Plan gewählt hat (R204)

## 4. Ablauf
1. Der Nutzer öffnet die App und sieht „Als Nächstes: Pushday“ und „Woche 3 von 10“.
2. Darunter sieht er im Kalender, an welchen Tagen er was getan hat, und die Zielstände.
3. Er tippt auf „HIIT“; der Eintrag erscheint beim heutigen Tag.
4. Er tippt auf den Dienstag und trägt dort eine vergessene Dehneinheit ein.
5. Er scrollt zum Diagramm und zu den vergangenen Wochen und tippt auf eine davon; der Kalender zeigt sie.
6. Mit „Zur aktuellen Woche“ kehrt er zurück.

## 5. Regeln
- **R201 Einheit:** Ein nach R8 zählendes Gym-Training oder ein Eintrag einer Aktivität. Ein laufendes
  Training ist keine Einheit, bis es beendet ist.
- **R202 Woche:** Montag bis Sonntag, bezeichnet mit Kalenderwoche nach ISO 8601 und Zeitraum, z. B.
  „KW 53 · 28.12.–03.01.“. Die *laufende* Woche enthält den heutigen Tag, *vergangene* liegen davor.
- **R203 Kürzel:** Gym G, HIIT H, Dehnung/Mobilität M, Laufen L, MTB B, Skifahren S. Eine eigene Art
  bekommt den kürzesten Anfang ihres Namens, den noch keine Art als Kürzel hat, z. B. „Sc“ für Schwimmen;
  Groß- und Kleinschreibung zählt dabei nicht. Früher angelegte Arten gehen vor.
- **R204 Ziele:** Für die laufende Woche gelten die Ziele des heute aktiven Plans (R2). Für eine
  vergangene Woche gelten die Ziele des Plans, in dessen Zeitraum ihr Sonntag liegt, in seiner heutigen
  Fassung. Gibt es keinen, hat die Woche keine Ziele.
- **R205 Zielerreichung:** Ein Ziel ist erreicht, wenn die Anzahl mindestens so groß ist. In „2 von 3
  Zielen“ zählen nur Ziele ab 1.
- **R206 Gezeigte Arten:** Eine Woche nennt jede Art, für die es ein Ziel ab 1 oder mindestens eine Einheit
  gibt, in der Reihenfolge Gym, vorgegebene Arten, eigene Arten.
- **R207 Planfortschritt:** Gezählt werden Kalenderwochen von der Woche des Planbeginns bis zur Woche des
  Planendes, beide eingeschlossen. Ein Plan vom 01.01. bis 01.03.2027 hat 10 Wochen; am 15.01.2027 ist
  „Woche 3 von 10“.
- **R208 Rückblick:** Er reicht von der letzten vergangenen Woche bis zur Woche der ältesten Einheit, die
  neueste zuerst. Wochen ohne Einheit dazwischen gehören dazu.
- **R209 Farbe:** Jede vorgegebene Art und Gym haben je eine eigene Farbe, dieselbe in Kalender,
  Zielständen und Diagramm. Farbe ist nie der einzige Hinweis auf die Art.

## 6. Daten
Alle Angaben leitet die App aus beendeten Trainings, Aktivitäten, Arten und Plänen ab. Es kommen keine
neuen Eingaben und keine sensiblen Daten hinzu; bestehende Daten und Sicherungen bleiben unverändert nutzbar.

## 7. UI-Anforderungen
Die Skizze zeigt Inhalt und Reihenfolge, nicht das endgültige Aussehen.
```
[laufendes Training, Hinweise]

Winter                 Woche 3 von 10
▓▓▓▓▓▓░░░░░░░░░░░░░░
ALS NÄCHSTES
Pushday                             ›
6 Übungen · zuletzt 08.01.
[Pullday]  [Ganzkörpertag]
[Erinnerung an die Sicherung]

Diese Woche      KW 2 · 11.01.–17.01.
Mo  Di  Mi  Do [Fr] Sa  So
11  12  13  14  15  16  17
G       H       G
M               M2
G Gym 2/3        H HIIT 1/1 ✓
M Mobilität 3/3 ✓

Freitag, 15.01.
Pullday                             ›
Dehnung/Mobilität                   ✕
Dehnung/Mobilität                   ✕
Eintragen: [HIIT] [Mobilität] …

Letzte 8 Wochen
(gestapelte Balken, Summe darüber, KW darunter)

Vergangene Wochen
KW 1 · 04.01.–10.01.   2 von 3 Zielen
Gym 3/3 ✓ · HIIT 1/1 ✓ · Mobilität 2/3
KW 53 · 28.12.–03.01.  keine Aktivität
[Alle 23 Wochen anzeigen]
```

Ohne aktiven Plan stehen an der Stelle der Plankarte die bisherigen Hinweise aus AC-005 und AC-032.

## 8. Akzeptanzkriterien
IDs beginnen bei AC-201, damit sie sich nicht mit denen der Specs 0001 und 0002 überschneiden.

### Plankarte
- **AC-201** Solange ein Plan aktiv ist, muss die App auf der Startseite Planname, Fortschritt nach R207
  als Text und Balken und den nächsten Trainingstag nach R3 mit Name, Anzahl der Übungen und Datum seines
  letzten beendeten Trainings zeigen; ohne ein solches steht dort „noch nie trainiert“.
- **AC-202** Solange ein Plan aktiv ist, muss die App alle übrigen Trainingstage des Plans in
  Planreihenfolge darunter zeigen.
- **AC-203** Wenn der Nutzer auf einen Trainingstag der Plankarte tippt, muss die App dessen Ansicht öffnen.
- **AC-204** Solange ein Trainingstag des Plans keine Übung enthält, muss die App ihn in der Plankarte als
  „noch ohne Übungen“ kennzeichnen und den Weg zum Ergänzen anbieten.
- **AC-205** Die App muss die Startseite in der Reihenfolge laufendes Training, Plankarte, Wochenkalender
  mit Tagesansicht, Diagramm, Rückblick anzeigen; ohne laufendes Training beginnt sie mit der Plankarte.
  Meldungen dürfen dazwischen stehen.

### Wochenkalender
- **AC-206** Wenn der Nutzer die Startseite öffnet, muss die App die laufende Woche mit Bezeichnung nach
  R202, sieben Tagen mit Wochentag und Datum und hervorgehobenem heutigen Tag zeigen.
- **AC-207** Die App muss an jedem Tag je Art mit Einheiten deren Kürzel nach R203 zeigen und ab zwei
  Einheiten derselben Art die Anzahl anfügen.
  - *Beispiel:* Gegeben am Freitag ein beendetes Training und zwei Dehneinheiten — wenn der Nutzer die
    Startseite öffnet, dann stehen beim Freitag „G“ und „M2“.
- **AC-208** Die App muss unter dem Kalender für jede Art nach R206 Kürzel, Name, Anzahl und, falls
  vorhanden, das Ziel nach R204 zeigen und ein erreichtes Ziel mit einem Häkchen kennzeichnen.
  - *Beispiel:* Gegeben Ziel Gym 3 und vier Trainings — dann steht dort „Gym 4/3 ✓“.
- **AC-209** Solange die gezeigte Woche weder Einheiten noch Ziele hat, muss die App „Noch keine Aktivität“
  statt der Zielstände zeigen.

### Tagesansicht
- **AC-210** Wenn der Nutzer die Startseite öffnet, muss die App den heutigen Tag als gewählt zeigen.
- **AC-211** Wenn der Nutzer einen Tag bis einschließlich heute antippt, muss die App dessen Datum, jede
  Einheit mit Namen (bei Gym der Name des Trainingstags) und die Knöpfe zum Eintragen aller
  Aktivitätsarten zeigen.
- **AC-212** Wenn der Nutzer einen dieser Knöpfe wählt, muss die App die Aktivität für den gewählten Tag
  speichern und Kalender, Zielstände, Diagramm und Rückblick anpassen.
- **AC-213** Wenn der Nutzer eine Aktivität in der Tagesansicht löscht, muss die App sie entfernen und
  dieselben Anzeigen anpassen.
- **AC-214** Wenn der Nutzer in der Tagesansicht auf ein Gym-Training tippt, muss die App dessen Protokoll öffnen.
- **AC-215** Falls der Nutzer einen künftigen Tag antippt, muss die App die bisherige Auswahl beibehalten.
- **AC-216** Falls das Speichern aus AC-212 oder AC-213 fehlschlägt, muss die App das melden, die Änderung
  sichtbar behalten und „Erneut versuchen“ anbieten.

### Rückblick
- **AC-217** Die App muss die neuesten vier Wochen nach R208 zeigen, je mit Bezeichnung nach R202 und jeder
  Art nach R206 mit Anzahl und, falls vorhanden, Ziel nach R204.
- **AC-218** Solange eine vergangene Woche mindestens ein Ziel ab 1 hat, muss die App die Zahl der erreichten
  und aller Ziele nach R205 nennen.
  - *Beispiel:* Gegeben Ziele Gym 3, HIIT 1, Mobilität 3 und 3, 1 und 2 Einheiten — dann steht dort
    „2 von 3 Zielen“.
- **AC-219** Solange eine vergangene Woche keine Einheit hat, muss die App sie mit „keine Aktivität“ zeigen.
- **AC-220** Solange es mehr als vier Wochen nach R208 gibt, muss die App einen Knopf mit ihrer
  Gesamtzahl anbieten und auf Tippen alle zeigen.
- **AC-221** Solange es keine Woche nach R208 gibt, muss die App „Noch keine vergangene Woche“ zeigen.
- **AC-222** Wenn der Nutzer auf eine vergangene Woche tippt, muss die App sie im Wochenkalender zeigen,
  diesen in den sichtbaren Bereich holen und „Zur aktuellen Woche“ anbieten. Ein Tag ist dann erst nach
  einem weiteren Tipp gewählt.
- **AC-223** Wenn der Nutzer „Zur aktuellen Woche“ wählt, muss die App die laufende Woche mit dem heutigen
  Tag als Auswahl zeigen.
- **AC-224** Falls am Sonntag einer vergangenen Woche kein Plan galt, muss die App für sie nur Anzahlen ohne
  Ziele zeigen.

### Diagramm
- **AC-225** Die App muss für die laufende und die sieben Wochen davor je einen Balken zeigen, dessen
  Abschnitte die Einheiten je Art in deren Farbe darstellen, mit Kalenderwoche darunter und Summe darüber.
  Eine Woche ohne Einheit behält ihren Platz und zeigt 0.
- **AC-226** Die App muss zu jedem Balken Woche und Anzahl je Art als Text für Bildschirmleser bereitstellen.
- **AC-227** Solange in diesen acht Wochen keine Einheit liegt, muss die App das Diagramm weglassen.

### Übrige Seiten und Betrieb
- **AC-228** Wenn der Nutzer auf der Seite „Aktivitäten“ eine Art und ein Datum bis einschließlich heute
  wählt, muss die App die Aktivität für dieses Datum speichern; bei einem künftigen Datum muss sie das
  ablehnen und den Grund nennen.
- **AC-229** Solange keine Internetverbindung besteht, muss die App alle Teile des Dashboards zeigen und
  Eintragen und Löschen ermöglichen.
- **AC-230** Bei 360 Pixel Breite muss die App die Startseite ohne waagrechtes Scrollen zeigen, auch mit
  sieben Tagen zu je vier Arten und einem 50 Zeichen langen Namen eines Trainingstags.

**Abnahme:** Der Projekteigner prüft am eigenen Handy: nächstes Training öffnen, für heute und einen
früheren Tag eintragen, eine vergangene Woche ansehen und dort nachtragen, Diagramm lesen. Ob das Dashboard
ansprechend und übersichtlich ist, entscheidet er nach persönlichem Eindruck; genannte Mängel werden vor
dem Abschluss behoben.

## 9. Technische Hinweise
- Ist-Stand: `Home.razor` zeigt Plan und Meldungen, `WeekOverview.razor` Zielstände und Eintragen mit
  Datumsfeld. `WeekSummary.For(data, today)` zählt nur die laufende Woche und nimmt die Ziele des am
  übergebenen Tag aktiven Plans; der Sonntag als Stichtag passt dazu ohne neue Speicherung.
- `TrainingPlans.ActiveOn(date)` und `TrainingPlan.NextDayId` liefern Plan und nächsten Tag. Auswertungen
  gehören in die Domain, nicht in die Komponenten.
- Aktivitätsarten haben heute weder Kürzel noch Farbe. Beides ist ableitbar und muss nicht gespeichert werden.
- Ein Zusatzpaket für das Diagramm wäre zustimmungspflichtig; gestapelte Balken gehen ohne.
- Farben so wählen, dass sie mit dem geplanten dunklen Farbschema (Spec 0004) lesbar bleiben.
- `ActivityTests`, `HomePageTests` und die Browsertests prüfen Datumsfeld und Zielstände der Startseite und
  sind anzupassen.

## 10. Ersetzte Teile früherer Specs
| Bisher | Neu |
| --- | --- |
| AC-010 alle Trainingstage gleich als Liste, nächster hervorgehoben | AC-201, AC-202 |
| AC-021 früheres Datum über ein Feld auf der Startseite | AC-211, AC-212, AC-228 |
| AC-022 jede Aktivitätsart, auch mit Anzahl 0 und ohne Ziel | AC-208 mit R206 |
| AC-112 Tipp auf der Startseite | bleibt, umgesetzt mit AC-203 |

## 11. Annahmen
| ID | Annahme | Warum | Folge, falls falsch |
| --- | --- | --- | --- |
| A-201 | Arten ohne Ziel und ohne Einheit fehlen in den Zielständen | Der gewählte Entwurf zeigte nur Arten mit Einheiten oder Ziel | Der Nutzer vermisst „Laufen 0“ |
| A-202 | Heute ist vorausgewählt, damit Eintragen wie bisher einen Tipp braucht | AC-021 verlangt Eintragen ohne weitere Eingabe | Tagesansicht belegt Platz, den er nicht will |
| A-203 | MTB bekommt „B“, weil M für Mobilität steht | Der Entwurf nutzte M für Mobilität | Kürzel wird nicht erkannt |
| A-204 | Löschen in der Tagesansicht fragt nicht nach | Die Seite „Aktivitäten“ löscht heute ebenso | Versehentliches Löschen |
| A-205 | „zuletzt“ zählt Trainings dieses Trainingstags aus allen Plänen | Trainingstage gelten planübergreifend (R101) | Datum stammt aus einem alten Plan |
| A-206 | Eigene Arten dürfen sich Farben teilen | Beliebig viele gut unterscheidbare Farben gibt es nicht; das Kürzel bleibt eindeutig | Abschnitte im Diagramm sind verwechselbar |

## 12. Offene Punkte
- **O-201** Endet ein Plan vor dem Sonntag und folgt keiner, verliert diese Woche nach R204 ihre Ziele,
  sobald sie vergangen ist. Soll stattdessen der letzte Plan zählen, der in der Woche galt?
- **O-202** Bleibt die Startseite über Mitternacht offen, zeigt sie bis zum nächsten Öffnen den alten Tag.
  Genügt das?

| Frage | Entscheidung (2027-01-01) | Eingearbeitet |
| --- | --- | --- |
| Was steht oben? | Nächstes Training zuerst | AC-205 |
| Darstellung der Woche | 7 Spalten mit Kürzeln | AC-206 bis AC-208 |
| Tippen auf einen Tag | Anzeigen und eintragen | AC-211 bis AC-214 |
| Plananzeige | Nächster Tag groß, Rest klein, Fortschritt | AC-201, AC-202 |
| Rückblick | 4 Wochen, Rest per Knopf, Tipp zeigt sie im Kalender | AC-217, AC-220, AC-222 |
| Ziele in vergangenen Wochen | Plan, der am Sonntag galt | R204, AC-218, AC-224 |
| Umfang | Diagramm ja, Serie später | AC-225, §3 |
| Diagramm | Alle Arten, gestapelt | AC-225 |
| Dunkles Farbschema | Eigene Spec 0004 | §3 |

## 13. Definition of Done
Alle Kriterien sind durch Tests oder die Abnahme belegt, die Qualitätsprüfungen laufen ohne Befund, Memory
Bank und Plan sind nachgeführt, und der Projekteigner hat das Dashboard angenommen.
