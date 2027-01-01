# Trainingstage und Übungsverlauf

**Status:** In Progress
**Plan:** [0002-trainingstage-und-uebungsverlauf.plan.md](0002-trainingstage-und-uebungsverlauf.plan.md)

## 1. Zusammenfassung
Trainingstage wie „Pushday“ werden eigenständig angelegt und Plänen nur noch zugewiesen. Trainingstag
und laufendes Training zeigen je Übung die letzten fünf Einheiten, die Übung ihren ganzen Verlauf. Eine
Anmerkung aus dem Training erscheint beim nächsten Mal als Hinweis. Baut auf
[Spec 0001](0001-trainingsplan-und-gym-protokoll.md) auf; das Dashboard folgt als eigene Spec.

## 2. Ziel und Problem
Nach dem ersten Ansehen der App fehlen dem Projekteigner drei Dinge:
- Trainingstage sind an einen Plan gebunden und lassen sich nicht wiederverwenden.
- Frühere Gewichte und Anmerkungen zu einer Übung sind nur einzeln über vergangene Trainings auffindbar.
- Eine Anmerkung wie „nächstes Mal höheres Gewicht“ taucht beim nächsten Mal nicht auf.

Erreicht ist das Ziel, wenn er vor und während einer Übung ohne Suchen sieht, was er zuletzt geschafft
und sich vorgenommen hat.

## 3. Nutzer und Rollen
Unverändert: ein Nutzer, keine Anmeldung, Hauptgerät Android-Handy.

## 4. Umfang
### Enthalten
- Trainingstage anlegen, bearbeiten, kopieren, löschen; Übungen zuordnen und ordnen
- Trainingstag-Ansicht mit letzten fünf Einheiten je Übung und Start des Trainings
- Pläne, denen nur noch Trainingstage zugewiesen werden
- Anmerkung je Übung im Training, mit Hinweis beim nächsten Mal
- Verlauf je Übung mit Gesamtgewicht; neu gestaltete Übungsmaske mit Bildern am Ende

### Nicht enthalten
- Dashboard, Wochenkalender, Rückblick auf vergangene Wochen — weil sie eine eigene Spec (0003) bekommen
- Diagramme zum Verlauf — weil die Liste den genannten Bedarf deckt; später ergänzbar
- Übernahme bisheriger Pläne und Trainings — weil alles vor dem Update
  Eingetragene laut Projekteigner als Testdaten gilt; ernsthaft protokolliert er erst danach
- Eigene Sätze oder Wiederholungen je Plan — weil ein Trainingstag überall gleich sein soll
- Standardkommentar je Übung — weil die Anmerkung ihn ersetzt; Dauerhaftes gehört in die Beschreibung
- Feste Wochentage für Trainingstage — weil der Nutzer trainiert, wann es passt; nur die Reihenfolge zählt

## 5. Ablauf
1. Der Nutzer legt den Trainingstag „Pushday“ an und ordnet ihm Übungen in gewünschter Reihenfolge zu.
2. Er legt einen Plan an und weist ihm Trainingstage aus der Liste zu.
3. Im Gym tippt er auf der Startseite auf „Pushday“, sieht Übungen und letzte Einheiten und startet.
4. Bei einer Übung liest er „Hinweis 28.12.: höheres Gewicht“ und passt das Gewicht an.
5. Er setzt eine neue Anmerkung, tippt auf „Erledigt“ und beendet später das Training.
6. In der Übung sieht er den ganzen Verlauf.

## 6. Geschäftsregeln
Die Regeln aus Spec 0001 gelten weiter, soweit Abschnitt 11 sie nicht ersetzt. Die
Nummern beginnen bei 101, damit sie sich nicht mit denen aus Spec 0001 überschneiden.

- **R101 Trainingstag:** Er gehört zu keinem Plan. Er enthält geordnete Übungen, je mit Satzanzahl,
  Wiederholungen oder Sekunden und optionaler Ersatzübung mit eigenen Werten. Sein Name ist eindeutig,
  unabhängig von Groß- und Kleinschreibung.
- **R102 Änderung:** Eine Änderung am Trainingstag wirkt in allen Plänen ab dem nächsten gestarteten
  Training. Das laufende und vergangene Trainings bleiben davon unverändert.
- **R103 Zuweisung:** Ein Plan enthält mindestens einen Trainingstag, jeden höchstens einmal, in eigener
  Reihenfolge. Ausnahme: Ein abgelaufener Plan kann durch AC-108 Trainingstage verlieren. Die Reihenfolge
  bestimmt „Als Nächstes“; ist der zuletzt trainierte Tag nicht mehr im Plan, ist es der erste.
- **R104 Einheit:** Eine Einheit einer Übung ist ein beendetes Training, in dem genau diese Übung erledigt
  wurde, gleich an welchem Trainingstag und in welchem Plan. Eine Ersatzübung hat eigene Einheiten.
  „Einheit“ meint in dieser Spec nur das, nicht ein ganzes Training oder eine Aktivität.
- **R105 Sortierung:** Einheiten stehen nach Trainingsdatum, die neueste zuerst; bei gleichem Datum die
  später erfasste.
- **R106 Gesamtgewicht:** Summe aus Gewicht × Wiederholungen über alle Sätze. Ein Satz ohne Gewicht zählt
  0. Haben alle Sätze kein Gewicht oder wurde die Einheit in Sekunden protokolliert, gibt es kein
  Gesamtgewicht („–“). Jede Einheit behält die Zählweise, mit der sie protokolliert wurde.
- **R107 Hinweis:** Er zeigt die Anmerkung aus dem letzten beendeten Training, in dem die Übung eine
  Anmerkung hat, auch wenn sie dort nicht erledigt wurde. Er bleibt über weitere Einheiten stehen, bis es
  eine neuere Anmerkung gibt.
- **R108 Nachtragen:** Beim Nachtragen zählen für Hinweis und letzte Einheiten nur Trainings vor dem
  gewählten Datum.
- **R109 Datum:** Einträge aus dem laufenden Kalenderjahr stehen ohne Jahr („28.12.“), andere mit Jahr
  („28.12.2026“).
- **R110 Alte Daten:** Alt ist, was eine App-Version ohne eigenständige Trainingstage gespeichert oder
  gesichert hat. Später Gespeichertes ist nie alt.
- **R111 Bereich:** Zu Wiederholungen oder Sekunden im Trainingstag kann eine obere Grenze gehören, z. B.
  „10–12 Wdh.“; sie ist nicht kleiner als die untere. Mit Bereich belegt das Training je Satz den Wert
  desselben Satzes aus der letzten Einheit vor, ohne Gegenstück den des letzten damaligen Satzes, jeweils auf
  den Bereich begrenzt. Ohne Einheit in derselben Zählweise gilt die untere Grenze. Ohne Bereich gilt R6.

## 7. Datenanforderungen
| Objekt | Pflicht | Optional |
| --- | --- | --- |
| Trainingstag | Name | geordnete Übungen |
| Übung im Trainingstag | Übung, Satzanzahl, Wiederholungen oder Sekunden | obere Grenze (R111), Ersatzübung mit eigenen Werten |
| Plan | Name, Zeitraum, Wochenziele, mindestens ein Trainingstag in Reihenfolge | – |
| Übung im Training | wie Spec 0001 | Anmerkung (ersetzt den Kommentar) |

## 8. UI-Anforderungen
Das Menü erhält den Eintrag „Trainingstage“. Die Skizzen zeigen Inhalt und Reihenfolge, nicht das
endgültige Aussehen; ihre Daten liegen im laufenden Jahr (R109).

**Trainingstag-Ansicht:** lesen und starten; Bearbeiten ist eine eigene Maske.
```
Pushday                      [Bearbeiten]
5 Übungen · im Plan „Winter“
[        Training starten        ]

1  Bankdrücken                3 × 10 Wdh.
   Hinweis 28.12.: höheres Gewicht
   28.12.  10 Wdh. × 20 / 22,5 / 25 kg
           höheres Gewicht
   21.12.  10 Wdh. × 20 / 20 / 22,5 kg
   …  (bis zu 5)
   Ersatz: Liegestütze        3 × 12 Wdh.
2  Schulterdrücken            3 × 10 Wdh.
   Noch keine Einheit
```

Die Planzeile nennt den aktiven Plan, wenn er den Trainingstag enthält, sonst steht dort „nicht im
aktiven Plan“. Bei der Ersatzübung stehen nur Name und Werte.

**Trainingstag bearbeiten:** Name oben, darunter je Übung eine Karte mit Hoch/Runter, Satzanzahl,
Wiederholungen oder Sekunden, Ersatzübung und Entfernen; am Ende „Übung hinzufügen“ mit Suche.

**Plan bearbeiten:** Name, Zeitraum, Wochenziele, zugewiesene Trainingstage mit Hoch/Runter und
Entfernen, dazu eine Auswahl der übrigen Trainingstage. Übungen sind hier nicht bearbeitbar.

**Übung im laufenden Training:** Satzanzahl, Gewichte und „Erledigt“ bleiben wie bisher in der Zeile. Neu
steht der Hinweis direkt unter dem Namen; sobald der Nutzer eine Anmerkung eingibt, steht sie an seiner
Stelle. Aufgeklappt folgen Anmerkung, Wiederholungen oder Sekunden, Wechsel zur Ersatzübung, letzte fünf
Einheiten, Beschreibung, Bilder.

**Übung:**
```
Bankdrücken                  [Bearbeiten]
Hinweis 28.12.: höheres Gewicht

Verlauf
28.12.                     Gesamt 675 kg
10 Wdh. × 20 / 22,5 / 25 kg
höheres Gewicht
21.12.                     Gesamt 625 kg
10 Wdh. × 20 / 20 / 22,5 kg
[Alle 12 Einheiten anzeigen]

Beschreibung
…
Bilder
```
Name, Beschreibung, Zählweise und Löschen liegen hinter „Bearbeiten“.

## 9. Akzeptanzkriterien
Die Nummern beginnen bei 101, damit Testnamen nicht mit denen aus Spec 0001 zusammenfallen.

### Trainingstage
- **AC-101** Wenn der Nutzer einen Trainingstag mit Namen speichert, muss die App ihn mit Übungen,
  Reihenfolge, Werten und Ersatzübungen unverändert wieder anzeigen, auch ohne vorhandenen Plan.
- **AC-102** Falls der Name leer oder nach R101 vergeben ist, muss die App das Speichern ablehnen und den
  Grund nennen.
- **AC-103** Wenn der Nutzer eine Übung im Trainingstag nach oben oder unten verschiebt und speichert,
  muss die App diese Reihenfolge in der Ansicht und im nächsten gestarteten Training verwenden.
- **AC-104** Falls der Nutzer eine Übung zuordnet, die der Trainingstag schon als Haupt- oder
  Ersatzübung enthält, muss die App das ablehnen und den Grund nennen.
- **AC-105** Wenn der Nutzer einen Trainingstag ändert, muss die App die Änderung nach R102 in allen
  Plänen anwenden.
  - *Beispiel:* Gegeben „Pushday“ in Plan A und B — wenn der Nutzer Dips ergänzt, dann enthält das
    nächste Training „Pushday“ in beiden Plänen Dips, das laufende nicht.
- **AC-106** Wenn der Nutzer einen Trainingstag kopiert und einen freien Namen vergibt, muss die App
  einen unabhängigen Trainingstag mit gleichem Inhalt anlegen.
- **AC-107** Falls der Nutzer einen Trainingstag löscht, der einem laufenden oder künftigen Plan
  zugewiesen ist, muss die App das ablehnen und alle diese Pläne nennen.
- **AC-108** Wenn der Nutzer das Löschen eines Trainingstags, der keinem laufenden oder künftigen Plan
  zugewiesen ist, nach Rückfrage bestätigt, muss die App ihn löschen, aus abgelaufenen Plänen entfernen
  und vergangene Trainings sowie ein laufendes Training unverändert lassen.
- **AC-109** Falls der Nutzer eine eigene Übung löscht, die ein Trainingstag enthält, muss die App das
  ablehnen und die betroffenen Trainingstage nennen.

### Trainingstag-Ansicht und Start
- **AC-110** Wenn der Nutzer einen Trainingstag öffnet, muss die App dessen Übungen in Reihenfolge und je
  Hauptübung den Hinweis nach R107 und höchstens die letzten fünf Einheiten nach R104 und R105 mit Datum,
  Wiederholungen oder Sekunden, Gewicht je Satz und Anmerkung zeigen, je Ersatzübung nur Name und Werte.
  - *Beispiel:* Gegeben sieben Einheiten Bankdrücken, zwei davon an einem anderen Trainingstag — wenn der
    Nutzer „Pushday“ öffnet, dann stehen dort die fünf neuesten aus allen sieben.
- **AC-111** Solange eine Übung keine Einheit hat, muss die App dort, wo AC-110, AC-122 und AC-125
  Einheiten verlangen, „Noch keine Einheit“ zeigen.
- **AC-112** Wenn der Nutzer auf der Startseite auf einen Trainingstag tippt, muss die App dessen Ansicht
  öffnen und darf kein Training starten.
- **AC-113** Wenn der Nutzer in der Ansicht „Training starten“ wählt, muss die App ohne weitere Eingabe
  das Training mit den Übungen dieses Tages starten.
- **AC-114** Solange der Trainingstag keine Übung enthält, nicht zum aktiven Plan gehört oder ein Training
  läuft, muss die App den Start für heute verhindern und den Grund nennen. Beim Nachtragen zählt statt des
  aktiven Plans der Plan, der am gewählten Datum galt.

### Plan
- **AC-115** Wenn der Nutzer einen Plan bearbeitet, muss die App vorhandene Trainingstage zum Zuweisen,
  Ordnen und Entfernen anbieten und darf dort keine Übungen bearbeitbar anbieten.
- **AC-116** Falls der Nutzer einen Plan ohne Trainingstag speichert, muss die App das ablehnen und den
  Grund nennen.
- **AC-117** Solange kein Trainingstag vorhanden ist, muss die App im Plan den Weg „Trainingstag anlegen“
  anbieten. Hat der Plan ungespeicherte Eingaben, muss sie vorher rückfragen und darf sie erst nach
  Bestätigung verwerfen.
- **AC-118** Wenn der Nutzer einen Plan als Vorlage kopiert, muss die App dem neuen Plan dieselben
  Trainingstage zuweisen und keine neuen anlegen.
- **AC-119** Wenn der Nutzer einen Trainingstag aus einem Plan entfernt, muss die App ihn in der Liste der
  Trainingstage behalten und „Als Nächstes“ nach R103 bestimmen.

### Anmerkung und letzte Einheiten im Training
- **AC-120** Wenn der Nutzer im Training eine Anmerkung zu einer Übung eingibt, muss die App sie mit
  diesem Training speichern, auch wenn er danach zur Ersatzübung wechselt; die Anmerkung bleibt dann bei
  der Hauptübung.
- **AC-133** Falls der Nutzer ein Training ohne erledigte Übung, aber mit Anmerkung beendet, muss die App
  warnen, dass die Anmerkungen verloren gehen, und Weitermachen oder Beenden anbieten. Beendet er, gilt
  Spec 0001 AC-046.
- **AC-121** Wenn ein Training startet, muss die App bei jeder Übung mit Hinweis nach R107 dessen Text und
  Datum ohne Aufklappen zeigen und das Anmerkungsfeld leer lassen.
  - *Beispiel:* Gegeben am 28.12. dieses Jahres „höheres Gewicht“ — wenn das nächste Training startet, dann
    steht dort „Hinweis 28.12.: höheres Gewicht“.
  - *Beispiel:* Gegeben danach eine erledigte Einheit ohne Anmerkung — dann steht derselbe Hinweis weiter
    dort.
- **AC-134** Solange der Nutzer im laufenden Training eine Anmerkung zu einer Übung eingetragen hat, muss die
  App sie in der zugeklappten Zeile anstelle des Hinweises zeigen.
- **AC-122** Wenn der Nutzer im laufenden Training eine Übung aufklappt, muss die App deren letzte fünf
  Einheiten wie in AC-110 zeigen.
- **AC-123** Wenn der Nutzer zur Ersatzübung wechselt oder eine ungeplante Übung hinzufügt, muss die App
  Hinweis und letzte Einheiten dieser Übung zeigen.
- **AC-124** Wenn der Nutzer ein Training nachträgt, muss die App Hinweis und letzte Einheiten nach R108
  bestimmen.

### Übung
- **AC-125** Wenn der Nutzer eine Übung öffnet, muss die App den Hinweis nach R107 und ihre fünf neuesten
  Einheiten mit Datum,
  Wiederholungen oder Sekunden, Gewicht je Satz, Gesamtgewicht nach R106 und Anmerkung zeigen und bei mehr
  als fünf alle übrigen auf Wunsch einblenden.
  - *Beispiel:* 10 Wdh. × 20 / 22,5 / 25 kg ergibt „675 kg“; Plank 3 × 45 Sek. ergibt „–“.
  - *Beispiel:* Gegeben eine Einheit mit 10 Wdh. und danach die Umstellung auf Sekunden — dann zeigt der
    Verlauf diese Einheit weiter mit „10 Wdh.“ und Gesamtgewicht.
- **AC-126** Wenn der Nutzer ein vergangenes Training korrigiert oder löscht, muss die App Verlauf,
  Gesamtgewicht, letzte Einheiten und Hinweis danach aus den geänderten Daten bestimmen, auch in einem
  laufenden Training; dessen eingetragene und vorbelegte Werte bleiben unverändert.
- **AC-127** Die App muss Bilder in der Übung und in der aufgeklappten Trainingszeile unterhalb aller
  anderen Inhalte zeigen.

### Daten und Anzeige
- **AC-128** Wenn die App nach dem Update erstmals startet und alte Pläne oder Trainings (R110)
  vorfindet, muss sie diese ohne Rückfrage entfernen, auch ein laufendes Training, und eigene Übungen,
  geänderte Texte, Zählweisen, Aktivitäten und eigene Aktivitätsarten behalten.
- **AC-135** Falls das Speichern beim Entfernen nach AC-128 fehlschlägt, muss die App alle alten Daten
  unverändert lassen und das Entfernen beim nächsten Start erneut versuchen.
- **AC-136** Solange der Nutzer nach dem Entfernen nicht „Verstanden“ gewählt hat, muss die App auf der
  Startseite nennen, was entfernt wurde und was geblieben ist, auch nach einem Neustart.
- **AC-137** Wenn die App alte Daten nach AC-128 entfernt, muss sie das Datum der letzten Sicherung
  zurücksetzen, sodass die Erinnerung nach Spec 0001 AC-028 wie ohne Sicherung gilt.
- **AC-129** Falls der Nutzer eine alte Sicherung (R110) einliest, muss die App sie als Ganzes ablehnen,
  den Grund nennen und die vorhandenen Daten unverändert lassen.
- **AC-130** Wenn der Nutzer eine Sicherung erstellt und einliest, muss die App Trainingstage,
  Zuweisungen und Anmerkungen unverändert wiederherstellen.
- **AC-131** Solange keine Internetverbindung besteht, muss die App Trainingstage, Hinweise und Verlauf
  bereitstellen sowie alle fertig geladenen Bilder der Übungen in Trainingstagen.
- **AC-138** Wenn der Nutzer einen Trainingstag bei bestehender Verbindung speichert, muss die App fehlende
  Bilder seiner Haupt- und Ersatzübungen laden, ohne dass das Speichern darauf wartet.
- **AC-139** Wenn die App mit Verbindung startet, muss sie fehlende Bilder aller Übungen in Trainingstagen
  nachladen, auch nach dem Einlesen einer Sicherung.
- **AC-132** Bei 360 Pixel Breite muss die App alle Masken aus Abschnitt 8 ohne waagrechtes Scrollen
  zeigen.
- **AC-140** Wenn der Nutzer im Trainingstag zu einer Haupt- oder Ersatzübung eine obere Grenze speichert, muss
  die App sie überall, wo sie deren Werte nennt, als Bereich zeigen, z. B. „3 × 10–12 Wdh.“.
- **AC-141** Falls die obere Grenze kleiner als die untere ist, muss die App das Speichern des Trainingstags
  mit Grund ablehnen.
- **AC-142** Wenn der Nutzer ein Training startet, muss die App Übungen mit Bereich nach R111 vorbelegen.
- **AC-143** Solange eine Übung im Training aus einem Trainingstag mit Bereich stammt, muss die App diesen in
  ihrer Zeile zeigen, z. B. „Soll: 10–12 Wdh.“.
- **AC-144** Wenn der Nutzer eine Sicherung ohne obere Grenzen einliest, muss die App sie annehmen.

**Abnahme:** Der Projekteigner geht am eigenen Handy durch: „Pushday“ anlegen und einem Plan zuweisen, zwei
Trainings mit Anmerkung protokollieren, Hinweis, letzte Einheiten und Verlauf ansehen. Ob die Masken klar
und übersichtlich sind, entscheidet er nach persönlichem Eindruck; genannte Mängel werden vor dem
Abschluss behoben.

## 10. Technische Hinweise
- Ist-Stand: `TrainingDay` liegt in `TrainingPlan.Days`; `TrainingPlan.CopyAs` vergibt neue Tages-IDs;
  `ExerciseTarget.Comment` ist der Standardkommentar und belegt `TrainingExercise.Comment` vor.
- `FinishedTraining` enthält Sätze, Gewichte und Kommentar bereits; der Verlauf ist daraus ableitbar und
  braucht keine eigene Speicherung. `TrainingHistory` ist der naheliegende Ort.
- Alle Daten liegen in einem JSON-Dokument. Die bisherige Linie „neue Felder nur mit Vorgabewert, keine
  Migration“ reicht hier nicht, weil sich der Aufbau der Pläne ändert; die Sicherung braucht eine neue
  Formatversion. Das Entfernen nach AC-128 darf nur alte Daten nach R110 treffen.
- Beim Beenden entfällt heute die nicht gewählte Übung (`Alternative = null`); AC-120 verlangt, ihre
  Anmerkung zu behalten.
- `ImageKeepingDataStore` leitet die zu speichernden Bilder aus den Plänen ab.
- Mehrere bestehende Tests prüfen Verhalten, das Abschnitt 11 ersetzt, und sind anzupassen.

## 11. Ersetzte Teile von Spec 0001
| Bisher | Neu |
| --- | --- |
| §4 „Verlaufsansicht pro Übung“ ausgeschlossen | AC-125 |
| R6 Kommentar aus dem Plan, AC-011 Vorbelegung des Kommentars | R107, AC-121 |
| R6, AC-011 feste Vorbelegung der Wiederholungen oder Sekunden | bleibt ohne Bereich; mit Bereich R111, AC-142 |
| R10, AC-036 Eindeutigkeit je Trainingstag im Plan | AC-104 |
| AC-001, AC-004 Übungen als Teil des Plans | AC-101, AC-105, AC-115 |
| AC-006 Kopieren mit eigenen Trainingstagen | AC-118 |
| AC-014 Reihenfolge in der aufgeklappten Zeile | AC-122, AC-127 |
| AC-029 Tipp startet das Training | AC-112, AC-113 |
| AC-031 Tag ohne Übungen | AC-114; Kennzeichnung auf der Startseite bleibt |
| AC-034 Löschen eines Trainingstags im Plan, AC-035 | AC-107 bis AC-109, AC-119 |
| AC-014, AC-019 „Kommentar“ | heißt überall „Anmerkung“ |
| AC-046 Beenden ohne erledigte Übung | bleibt, ergänzt um die Warnung nach AC-133 |
| AC-047 Bilder der Übungen in Plänen | AC-131, AC-138, AC-139 |
| §10, AC-026 alte Sicherungen bleiben lesbar | einmalige Ausnahme nach AC-129; künftige Versionen sollen neuere Sicherungen weiter lesen |

## 12. Annahmen
A-002, A-003, A-004 und A-006 sind entschieden (F36, F33, F34, F35 unter *Offene Punkte*) und daher
entfallen.

| ID | Annahme | Warum | Folge, falls falsch |
| --- | --- | --- | --- |
| A-001 | Eigene Übungen und Aktivitäten bleiben beim Update erhalten | Die Zustimmung zum Löschen nannte nur Pläne und Trainings | Unnötiger Aufwand, kein Datenverlust |
| A-005 | Der Verlauf zeigt auch Wiederholungen und Anmerkung | Ohne Wiederholungen ist das Gesamtgewicht nicht nachvollziehbar | Zeilen sind länger als gewünscht |
| A-007 | Ein abgelaufener Plan ohne Trainingstag lässt sich erst verlängern oder kopieren, wenn ihm wieder einer zugewiesen ist (bisher O-2) | R103 verlangt mindestens einen Trainingstag | Ein zusätzlicher Schritt beim Verlängern |
| A-008 | Eine Anmerkung an der Ersatzübung bleibt auch beim Zurückwechseln zur Hauptübung erhalten (bisher O-3) | AC-120 regelt es für die Hauptübung ebenso | Ein Hinweis erscheint, den der Nutzer nicht erwartet |
| A-009 | „Wiederholungen beim Training entsprechend anpassen“ meint Bereich und Vorbelegung vom letzten Mal | Antwort auf den Hinweis, dass die App nur eine Zahl kennt; Rückfrage übersprungen | R111 ist zu ändern |

## 13. Offene Punkte
Keine. O-2 und O-3 sind als Annahmen A-007 und A-008 beantwortet und warten wie A-009 auf Bestätigung.

### Entschieden am 2027-01-01 im Interview
| Frage | Entscheidung | Eingearbeitet in |
| --- | --- | --- |
| Wirkung einer Änderung am Trainingstag | Gilt in allen Plänen | R102, AC-105 |
| Bestehende Pläne und Trainings | Neu anfangen, Löschen ist akzeptiert | AC-128 |
| Anmerkung beim nächsten Training | Als Hinweis mit Datum, Feld leer; Dauer siehe F35 | R107, AC-121 |
| Gesamtgewicht | Gewicht × Wiederholungen | R106, AC-125 |
| Tipp auf den Trainingstag | Erst Ansicht, dann Start; Einheiten auch im Training | AC-112, AC-113, AC-122 |
| Standardkommentar | Entfällt, Ersatzübung bleibt | R101, §4 |
| Löschen eines zugewiesenen Trainingstags | Ablehnen mit Nennung der Pläne; Umfang siehe F25 | AC-107 |

### Entschieden am 2027-01-01 nach der Prüfung
| Befund | Entscheidung | Eingearbeitet in |
| --- | --- | --- |
| F1 | Hinweis und letzte Einheiten ziehen nach einer Korrektur mit, Werte bleiben | R102, AC-126 |
| F2 | Ersatzübung in der Ansicht nur mit Name und Werten | §8, AC-110 |
| F3 | Löschen bleibt, alles vor dem Update gilt als Testdaten | §4, AC-128 |
| F4 | Ablehnen alter Sicherungen ist eine einmalige Ausnahme | §11 |
| F5 | Nachtragen ist von der Startsperre ausgenommen | AC-114 |
| F6 | Wechsel steht nach den Wiederholungen | §8 |
| F7 | Neue Anmerkung ersetzt den Hinweis in der Zeile | §8, AC-134 |
| F8 | Wortlaut überall „Hinweis 28.12.: …“ | AC-121, §5, §8 |
| F9 | Regeln ab R101 nummeriert | §6 |
| F10 | „Einheit“ bleibt, Bedeutung festgelegt | R104 |
| F11 | Anmerkung ohne erledigte Übung nur im Hinweis, nicht im Verlauf | R104, R107 |
| F12 | Zählweise von damals gilt | R106, AC-125 |
| F13 | Alt ist, was vor dem Update gespeichert wurde | R110 |
| F14 | Überall „Anmerkung“ | §2, §11 |
| F15 | Nur der aktive Plan, sonst „nicht im aktiven Plan“ | §8 |
| F16 | Jahr nur außerhalb des laufenden Jahres | R109 |
| F17 | Persönliches Urteil des Projekteigners zählt | Abnahme |
| F18 | Hinweis bleibt bis „Verstanden“ | AC-136 |
| F19 | Zusage gilt für fertig geladene Bilder | AC-131, AC-138 |
| F20 | „Noch keine Einheit“ in allen drei Masken | AC-111 |
| F21 | Hinweis verbindlich in allen drei Masken | AC-110, AC-121, AC-125 |
| F22 | Kriterien sprechen von der App-Version, nicht vom Aufbau | R110, AC-128, AC-129 |
| F23 | Anmerkung bleibt bei der Hauptübung | AC-120 |
| F24 | Rückfrage, bevor Anmerkungen verloren gehen | AC-133 |
| F25 | Nur laufende und künftige Pläne verhindern das Löschen | AC-107, AC-108 |
| F26 | Löschen während des Trainings erlaubt, Training läuft weiter | AC-108 |
| F27 | Nach dem Entfernen ist der erste Tag dran | R103, AC-119 |
| F28 | Automatisch, ganz oder gar nicht | AC-128, AC-135 |
| F29 | Nach dem Update gilt die App als nicht gesichert | AC-137 |
| F30 | Rückfrage, dann Eingaben verwerfen | AC-117 |
| F31 | Fehlende Bilder beim Start nachladen | AC-139 |
| F32 | Bewusst keine Wochentage | §4 |
| F33 | Je Plan höchstens einmal | R103 |
| F34 | Einheiten aller Trainingstage zählen | R104, AC-110 |
| F35 | Hinweis bleibt bis zur nächsten Anmerkung | R107, AC-121 |
| F36 | Alte Sicherungen ganz ablehnen | AC-129 |
| F37 | Name des Trainingstags ist eindeutig | R101, AC-102 |
| F38 | Zuerst Spec 0001 abnehmen, dann 0002 umsetzen | dieser Eintrag (bisher O-1) |

## 14. Definition of Done
Alle Akzeptanzkriterien sind durch Tests oder die genannte Abnahme belegt, das Quality Gate aus
`techContext.md` ist fehlerfrei, Dokumentation und Architektur-Snapshot sind aktuell und der
Projekteigner hat abgenommen.
