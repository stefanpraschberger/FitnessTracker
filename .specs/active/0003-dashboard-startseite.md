# Dashboard auf der Startseite

**Status:** In Progress
**Plan:** [0003-dashboard-startseite.plan.md](0003-dashboard-startseite.plan.md)

## 1. Zusammenfassung
Die Startseite wird zum Dashboard: oben der laufende Plan mit dem nächsten Trainingstag, darunter die
Woche als Kalender, ein Diagramm der letzten acht Wochen und die vergangenen Wochen als Liste. Ein Tipp
auf einen Tag zeigt dessen Einträge und nimmt neue auf. Die Spec baut auf
[Spec 0001](0001-trainingsplan-und-gym-protokoll.md) und
[Spec 0002](0002-trainingstage-und-uebungsverlauf.md) auf; ihre Regeln R1 bis R3, R8, R9,
R11, R101, R103 und R109 gelten weiter.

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
- Serien wie „4 Wochen in Folge“ — weil die erste Version klein bleiben und sich zuerst bewähren soll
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
- **R201 Einheit:** Ein nach R8 zählendes Gym-Training oder ein Eintrag einer Aktivitätsart. Ein laufendes
  Training ist keine Einheit, bis es beendet ist. Ein Training, in dem nach einer Korrektur keine Übung
  mehr erledigt ist, ist keine Einheit mehr; es bleibt unter „Trainings“ erhalten. In Spec 0002 (R104)
  meint „Einheit“ dagegen eine einzelne erledigte Übung.
- **R210 Art:** *Aktivitätsarten* sind die fünf vorgegebenen und die eigenen Arten, ohne Gym. *Arten*
  umfassen Gym und alle Aktivitätsarten. Die Anzeigetexte „Noch keine Aktivität“ und „keine Aktivität“
  schließen Gym ein. Angezeigt wird immer der volle Name, z. B. „Dehnung/Mobilität“.
- **R202 Woche:** Montag bis Sonntag, bezeichnet mit Kalenderwoche nach ISO 8601 und Zeitraum, z. B.
  „KW 2 · 11.01.–17.01.“. Jedes Datum des Dashboards außerhalb des laufenden Kalenderjahres trägt nach R109
  sein Jahr, z. B. im Jahr 2027 „KW 53 · 28.12.2026–03.01.“. Die *laufende* Woche enthält den heutigen Tag, *vergangene* liegen davor.
- **R203 Kürzel:** Gym G, HIIT H, Dehnung/Mobilität M, Laufen L, MTB B, Skifahren S. Eine eigene Art
  bekommt den kürzesten Anfang ihres Namens, den noch keine Art als Kürzel hat, z. B. „Sc“ für Schwimmen;
  Groß- und Kleinschreibung zählt dabei nicht. Früher angelegte Arten gehen vor.
  Gibt es keinen freien Anfang, ist das Kürzel der ganze Name mit der ersten freien Zahl ab 2, z. B. „G2“
  für eine eigene Art „G“.
- **R204 Ziele:** Für jede Woche gelten die Ziele des Plans, der in ihr zuletzt galt, auch wenn er vor dem Sonntag
  endete, in seiner heutigen Fassung. In der laufenden Woche zählen nur Pläne, die heute oder früher begonnen
  haben. Galt an keinem dieser Tage ein Plan, hat die Woche keine Ziele.
- **R205 Ziel:** Nur ein Wochenziel ab 1 ist ein Ziel; 0 wirkt wie kein Ziel. Es ist erreicht, wenn die
  Anzahl der Einheiten mindestens so groß ist.
- **R206 Gezeigte Arten:** Eine Woche nennt jede Art, für die es ein Ziel oder mindestens eine Einheit
  gibt, in der Reihenfolge Gym, vorgegebene Arten, eigene Arten.
- **R207 Planfortschritt:** Gezählt werden Kalenderwochen von der Woche des Planbeginns bis zur Woche des
  Planendes, beide eingeschlossen. Ein Plan vom 01.01. bis 01.03.2027 hat 10 Wochen; am 15.01.2027 ist
  „Woche 3 von 10“.
- **R208 Rückblick:** Er reicht von der letzten vergangenen Woche bis zur Woche der ältesten Einheit, die
  neueste zuerst. Wochen ohne Einheit dazwischen gehören dazu.
- **R209 Farbe:** Jede vorgegebene Art und Gym haben je eine eigene Farbe, dieselbe in Kalender,
  Zielständen und Diagramm. Eigene Arten bekommen in der Reihenfolge ihres Anlegens Farben aus einer eigenen
  Reihe, die Gym und die vorgegebenen Arten nie haben; erst wenn sie aufgebraucht ist, teilen sich eigene
  Arten eine Farbe. Farbe ist nie der einzige Hinweis auf die Art.
- **R211 Meldungen:** Update-Meldung (Spec 0002, AC-136) und gemeldete Speicherfehler stehen über der
  Plankarte, die Erinnerung an die Sicherung (AC-028) direkt darunter.

## 6. Daten
Alle Angaben leitet die App aus beendeten Trainings, Aktivitäten, Arten und Plänen ab. Es kommen keine
neuen Datenfelder und keine sensiblen Daten hinzu; bestehende Daten und Sicherungen bleiben unverändert nutzbar.

## 7. UI-Anforderungen
Die Skizze zeigt Inhalt und Reihenfolge, nicht das endgültige Aussehen. Sie kürzt „Dehnung/Mobilität“ aus
Platzgründen ab.
```
[laufendes Training]
[Update-Meldung, Speicherfehler]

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
Einträge und eigene Arten

Letzte 8 Wochen
(gestapelte Balken, Summe darüber, KW darunter)
■ G Gym  ■ H HIIT  ■ M Mobilität

Vergangene Wochen
KW 1 · 04.01.–10.01.   2 von 3 Zielen
Gym 3/3 ✓ · HIIT 1/1 ✓ · Mobilität 2/3
KW 53 · 28.12.2026–03.01.   0 von 3 Zielen
keine Aktivität
[Alle 23 Wochen anzeigen]
```

Ohne aktiven Plan stehen an der Stelle der Plankarte die bisherigen Hinweise aus AC-005 und AC-032.

## 8. Akzeptanzkriterien
IDs beginnen bei AC-201, damit sie sich nicht mit denen der Specs 0001 und 0002 überschneiden.

### Plankarte
- **AC-201** Solange ein Plan aktiv ist, muss die App auf der Startseite Planname, Fortschritt nach R207
  als Text und Balken und den nächsten Trainingstag nach R3 mit Name, Anzahl der Übungen und Datum seines
  nach R9 letzten Trainings, das nach R201 als Einheit zählt, zeigen; ohne ein solches steht dort „noch nie trainiert“.
- **AC-202** Solange ein Plan aktiv ist, muss die App alle übrigen Trainingstage des Plans in
  Planreihenfolge darunter zeigen.
- **AC-203** Wenn der Nutzer auf einen Trainingstag der Plankarte tippt, muss die App dessen Ansicht öffnen.
- **AC-204** Solange ein Trainingstag des Plans keine Übung enthält, muss die App ihn in der Plankarte als
  „noch ohne Übungen“ kennzeichnen und den Weg zum Ergänzen anbieten.
- **AC-205** Die App muss die Startseite in dieser Reihenfolge anzeigen und nicht zutreffende Teile
  weglassen: laufendes Training, Meldungen über der Plankarte nach R211, Plankarte (ohne aktiven Plan die
  Hinweise aus AC-005 und AC-032), Erinnerung an die Sicherung, Wochenkalender mit Tagesansicht, Diagramm,
  Rückblick.

### Wochenkalender
- **AC-206** Wenn der Nutzer die Startseite öffnet, muss die App die laufende Woche mit Bezeichnung nach
  R202, sieben Tagen mit Wochentag und Datum und hervorgehobenem heutigen Tag zeigen.
- **AC-207** Die App muss an jedem Tag je Art mit Einheiten deren Kürzel nach R203 in der Farbe nach R209 zeigen und ab zwei
  Einheiten derselben Art die Anzahl anfügen.
  - *Beispiel:* Gegeben am Freitag ein beendetes Training und zwei Dehneinheiten — wenn der Nutzer die
    Startseite öffnet, dann stehen beim Freitag „G“ und „M2“.
- **AC-208** Die App muss unter dem Kalender für jede Art nach R206 Kürzel in der Farbe nach R209, Name, Anzahl und, falls
  vorhanden, das Ziel nach R204 zeigen und ein erreichtes Ziel mit einem Häkchen kennzeichnen.
  - *Beispiel:* Gegeben Ziel Gym 3 und vier Trainings — dann steht dort „Gym 4/3 ✓“.
- **AC-209** Solange die gezeigte Woche weder Einheiten noch Ziele hat, muss die App „Noch keine Aktivität“
  statt der Zielstände zeigen.

### Tagesansicht
- **AC-210** Wenn der Nutzer die Startseite öffnet, muss die App den heutigen Tag als gewählt zeigen.
- **AC-211** Wenn der Nutzer einen Tag bis einschließlich heute antippt, muss die App dessen Datum, jede
  Einheit mit Namen (bei Gym der Name des Trainingstags) und die Knöpfe zum Eintragen aller
  Aktivitätsarten zeigen. Die Einheiten stehen in der Reihenfolge nach R206, innerhalb einer Art die zuletzt
  erfasste am Ende; ohne Einheit steht dort „Keine Einträge“.
- **AC-212** Wenn der Nutzer einen dieser Knöpfe wählt, muss die App die Aktivität für den gewählten Tag
  speichern und Kalender, Zielstände, Diagramm und Rückblick anpassen.
- **AC-213** Wenn der Nutzer eine Aktivität in der Tagesansicht löscht, muss die App sie entfernen und
  dieselben Anzeigen anpassen.
- **AC-214** Wenn der Nutzer in der Tagesansicht auf ein Gym-Training tippt, muss die App dessen Protokoll öffnen.
- **AC-215** Falls der Nutzer einen künftigen Tag antippt, muss die App die bisherige Auswahl beibehalten.
- **AC-216** Falls das Speichern aus AC-212, AC-213 oder AC-228 fehlschlägt, muss die App das melden, die
  Änderung sichtbar behalten, solange die Seite geöffnet bleibt, und „Erneut versuchen“ anbieten.

### Rückblick
- **AC-217** Die App muss die neuesten vier Wochen nach R208 zeigen, je mit Bezeichnung nach R202. Zu jeder
  Woche mit Einheiten muss sie jede Art nach R206 mit Anzahl und, falls vorhanden, Ziel nach R204 nennen und
  ein erreichtes Ziel mit einem Häkchen kennzeichnen.
- **AC-218** Solange eine vergangene Woche mindestens ein Ziel hat, muss die App die Zahl der erreichten
  und aller Ziele nach R205 nennen.
  - *Beispiel:* Gegeben Ziele Gym 3, HIIT 1, Mobilität 3 und 3, 1 und 2 Einheiten — dann steht dort
    „2 von 3 Zielen“.
- **AC-219** Solange eine vergangene Woche keine Einheit hat, muss die App sie mit „keine Aktivität“ und,
  falls sie Ziele hat, mit der Zielzählung nach AC-218 zeigen, z. B. „0 von 3 Zielen“, ohne einzelne Arten.
- **AC-220** Solange es mehr als vier Wochen nach R208 gibt, muss die App einen Knopf mit ihrer
  Gesamtzahl anbieten. Wenn der Nutzer ihn wählt, muss sie alle Wochen zeigen und den Knopf entfernen.
- **AC-221** Solange es keine Woche nach R208 gibt, muss die App „Noch keine vergangene Woche“ zeigen.
- **AC-222** Wenn der Nutzer auf eine vergangene Woche tippt, muss die App sie im Wochenkalender zeigen,
  diesen in den sichtbaren Bereich holen und „Zur aktuellen Woche“ anbieten. Bis der Nutzer
  einen Tag antippt, muss sie statt der Tagesansicht „Tippe auf einen Tag“ ohne Knöpfe zum Eintragen zeigen
  und darf keinen Tag als gewählt markieren.
- **AC-223** Wenn der Nutzer „Zur aktuellen Woche“ wählt, muss die App die laufende Woche mit dem heutigen
  Tag als Auswahl zeigen.
- **AC-224** Falls an keinem Tag einer vergangenen Woche ein Plan galt, muss die App für sie nur Anzahlen ohne
  Ziele zeigen.

### Diagramm
- **AC-225** Die App muss für die laufende und die sieben Wochen davor je einen Balken zeigen, dessen
  Abschnitte die Einheiten je Art in deren Farbe darstellen, mit Kalenderwoche darunter und Summe darüber.
  Die Abschnitte stehen von unten nach oben in der Reihenfolge nach R206. Unter dem Diagramm muss eine Legende
  Farbe, Kürzel und Name jeder dargestellten Art nennen. Eine Woche ohne Einheit behält ihren Platz und zeigt 0.
- **AC-226** Die App muss zu jedem Balken Woche und Anzahl je Art als Text für Bildschirmleser bereitstellen.
- **AC-227** Solange in diesen acht Wochen keine Einheit liegt, muss die App das Diagramm weglassen.

### Übrige Seiten und Betrieb
- **AC-228** Wenn der Nutzer auf der Seite „Aktivitäten“ eine Art und ein Datum bis einschließlich heute
  wählt, muss die App die Aktivität für dieses Datum speichern; bei einem künftigen Datum muss sie das
  ablehnen und den Grund nennen. Das Datum ist mit heute vorbelegt, und nach dem Speichern muss die App Art
  und Datum bestätigen.
- **AC-229** Solange keine Internetverbindung besteht, muss die App nach dem ersten vollständigen Laden alle Teile des Dashboards zeigen und
  Eintragen und Löschen ermöglichen.
- **AC-230** Bei 360 Pixel Breite muss die App die Startseite ohne waagrechtes Scrollen zeigen, auch mit
  sieben Tagen zu je vier Arten und einem 50 Zeichen langen Namen eines Trainingstags.
- **AC-231** Wenn der Nutzer die App an einem späteren Tag wieder in den Vordergrund holt, muss die Startseite
  den neuen Tag als heute, die neue laufende Woche und heute als gewählten Tag zeigen. Bleibt sie über
  Mitternacht sichtbar, geschieht das erst beim nächsten Wechsel in den Vordergrund.
- **AC-232** Die App muss unter den Knöpfen zum Eintragen den Weg „Einträge und eigene Arten“ zur Seite
  „Aktivitäten“ anbieten.

**Abnahme:** Der Projekteigner prüft am eigenen Handy: nächstes Training öffnen, für heute und einen
früheren Tag eintragen, eine vergangene Woche ansehen und dort nachtragen, Diagramm lesen. Ob das Dashboard
ansprechend und übersichtlich ist, entscheidet er nach persönlichem Eindruck; genannte Mängel werden vor
dem Abschluss behoben.

## 9. Technische Hinweise
- Ist-Stand: `Home.razor` zeigt Plan und Meldungen, `WeekOverview.razor` Zielstände und Eintragen mit
  Datumsfeld. `WeekSummary.For(data, today)` zählt nur die laufende Woche und nimmt die Ziele des am
  übergebenen Tag aktiven Plans; für vergangene Wochen ist der zuletzt in der Woche gültige Plan zu suchen.
- `TrainingPlans.ActiveOn(date)` und `TrainingPlan.NextDayId` liefern Plan und nächsten Tag. Auswertungen
  gehören in die Domain, nicht in die Komponenten.
- Aktivitätsarten haben heute weder Kürzel noch Farbe. Beides ist ableitbar und muss nicht gespeichert werden.
- Ein Zusatzpaket für das Diagramm wäre zustimmungspflichtig; gestapelte Balken gehen ohne.
- Farben an einer Stelle festlegen, damit das geplante dunkle Farbschema (Spec 0004) sie austauschen kann.
  Den Kontrast im Dunkeln prüft erst Spec 0004.
- `ActivityTests`, `HomePageTests` und die Browsertests prüfen Datumsfeld und Zielstände der Startseite und
  sind anzupassen.

## 10. Ersetzte Teile früherer Specs
| Bisher | Neu |
| --- | --- |
| AC-010 alle Trainingstage gleich als Liste, nächster hervorgehoben | AC-201, AC-202 |
| AC-021 früheres Datum über ein Feld auf der Startseite | AC-211, AC-212, AC-228 |
| AC-022 jede Aktivitätsart, auch mit Anzahl 0 und ohne Ziel | AC-208 mit R206 |
| Meldung „… eingetragen.“ auf der Startseite | entfällt, weil der Eintrag sofort beim Tag erscheint; auf „Aktivitäten“ gilt AC-228 |
| AC-112 Tipp auf der Startseite | bleibt, umgesetzt mit AC-203 |

## 11. Annahmen
A-201, A-203 und A-206 sind entschieden (F32, F33 und F16 unter *Offene Punkte*) und daher entfallen.

| ID | Annahme | Warum | Folge, falls falsch |
| --- | --- | --- | --- |
| A-202 | Heute ist vorausgewählt, damit Eintragen wie bisher einen Tipp braucht | AC-021 verlangt Eintragen ohne weitere Eingabe | Tagesansicht belegt Platz, den er nicht will |
| A-204 | Löschen in der Tagesansicht fragt nicht nach | Die Seite „Aktivitäten“ löscht heute ebenso | Versehentliches Löschen |
| A-205 | „zuletzt“ zählt Trainings dieses Trainingstags aus allen Plänen | Trainingstage gelten planübergreifend (R101) | Datum stammt aus einem alten Plan |

## 12. Offene Punkte
- **O-203** ~~Endet ein Plan mitten in der laufenden Woche, verschwinden seine Ziele ab dem nächsten Tag?~~
  Entschieden am 2027-01-01 durch den Projekteigner: Die Ziele bleiben bis Sonntag stehen (R204).

### Interview

| Frage | Entscheidung (2027-01-01) | Eingearbeitet |
| --- | --- | --- |
| Was steht oben? | Nächstes Training zuerst | AC-205 |
| Darstellung der Woche | 7 Spalten mit Kürzeln | AC-206 bis AC-208 |
| Tippen auf einen Tag | Anzeigen und eintragen | AC-211 bis AC-214 |
| Plananzeige | Nächster Tag groß, Rest klein, Fortschritt | AC-201, AC-202 |
| Rückblick | 4 Wochen, Rest per Knopf, Tipp zeigt sie im Kalender | AC-217, AC-220, AC-222 |
| Ziele in vergangenen Wochen | Plan von damals; genauer durch F30 | R204, AC-218, AC-224 |
| Umfang | Diagramm ja, Serie später | AC-225, §3 |
| Diagramm | Alle Arten, gestapelt | AC-225 |
| Dunkles Farbschema | Eigene Spec 0004 | §3 |

### Prüfung mit /sdd-clarify (2027-01-01)
Vom Projekteigner entschieden:

| Befund | Entscheidung | Eingearbeitet |
| --- | --- | --- |
| F1 Woche mit Zielen, aber ohne Einheit | „keine Aktivität“ mit Zielzählung | AC-217, AC-219 |
| F2 Arten im Diagramm nur an der Farbe erkennbar | Legende unter dem Diagramm | AC-225 |
| F3 Jahr bei Wochen und Daten | Wie in der übrigen App nach R109 | R202 |
| F9 Ziel 0 | Wie kein Ziel | R205, R206 |
| F16 Farbe eigener Arten | Eigene Farbreihe | R209 |
| F23 Vergangene Woche ohne gewählten Tag | Aufforderung „Tippe auf einen Tag“ | AC-222 |
| F24 Kein freies Kürzel | Nummer anhängen | R203 |
| F30, O-201 Plan endet vor dem Sonntag | Der letzte in der Woche gültige Plan zählt | R204, AC-224 |
| F31, O-202 Mitternacht | Umstellung beim Zurückkehren in die App | AC-231 |

Im Auftrag des Projekteigners von Claude entschieden („alle 25 Fragen sollst du selber beantworten“):

| Befund | Entscheidung | Eingearbeitet |
| --- | --- | --- |
| F4, F15, F18 Platz der Meldungen | Feste Reihenfolge; Speicherfehler und Update über, Sicherung unter der Plankarte | R211, AC-205 |
| F5 Knopf nach dem Aufklappen | Verschwindet | AC-220 |
| F6 Offline beim ersten Aufruf | Gilt nach dem ersten vollständigen Laden | AC-229 |
| F7 Geerbte Regeln | R101, R103 und R109 ergänzt | §1 |
| F8 „Keine neuen Eingaben“ | Gemeint sind Datenfelder | §6 |
| F10, F11 Art, Aktivität, Eintrag | Begriffe festgelegt | R210 |
| F12 Einheit anders als in Spec 0002 | Unterschied benannt | R201 |
| F13 „zuletzt“ | Nur Trainings, die als Einheit zählen | AC-201 |
| F14 Name der Mobilität | Immer „Dehnung/Mobilität“, nur die Skizze kürzt | R210, §7 |
| F17 Farbe in Kalender und Zielständen | Verbindlich | AC-207, AC-208 |
| F19 Kein Tag gewählt | Als prüfbare Pflicht formuliert | AC-222 |
| F20 Häkchen im Rückblick | Verbindlich | AC-217 |
| F21 Datum auf „Aktivitäten“ | Mit heute vorbelegt | AC-228 |
| F22 Lesbarkeit im Dunkeln | Prüft erst Spec 0004; hier nur eine Stelle für Farben | §9 |
| F25 Tag ohne Einheit | „Keine Einträge“ | AC-211 |
| F26 Training ohne erledigte Übung | Gewollt: fehlt im Dashboard, bleibt unter „Trainings“ | R201 |
| F27 Speicherfehler auf „Aktivitäten“ | Gleiches Verhalten | AC-216 |
| F28 Reihenfolge | Nach R206, in der Tagesansicht je Art nach Erfassung | AC-211, AC-225 |
| F29 Meldung und Link der Startseite | Meldung entfällt dort, Link bleibt | §10, AC-228, AC-232 |
| F32 Arten ohne Ziel und Einheit | Entfallen in den Zielständen, damit sie auf 360 Pixel kurz bleiben; AC-022 ist ersetzt | R206, §10 |
| F33 „B“ für MTB | „B“ wie Bike; der Name steht in Zielständen und Legende | R203 |
| F34 Begründung für Serien | Erste Version klein halten | §3 |

## 13. Definition of Done
Alle Kriterien sind durch Tests oder die Abnahme belegt, die Qualitätsprüfungen laufen ohne Befund, Memory
Bank und Plan sind nachgeführt, und der Projekteigner hat das Dashboard angenommen.
