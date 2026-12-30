# Trainingsplan und Gym-Protokoll

**Status:** Draft
**Plan:** _none yet_

## 1. Zusammenfassung
Der Nutzer legt für eine Periode einen Trainingsplan mit Trainingstagen, Übungen und
Ersatzübungen an und protokolliert seine Trainings am Handy. Alles ist vorausgefüllt; er gibt
nur ein, was abweicht. Andere Aktivitäten (HIIT, Mobilität, Skifahren usw.) hakt er ab und sieht
den Wochenstand. Es ist der erste von sechs Teilen, siehe [Ausbaustufen](ideen-ausbaustufen.md).

## 2. Ziel und Problem
Die bisherige Tabelle in Google Docs ist während des Trainings am Handy umständlich. Der Nutzer
will im Gym so wenig wie möglich auf das Handy schauen und trotzdem wissen, welche Gewichte er
zuletzt verwendet hat. Erreicht ist das Ziel, wenn er die Tabelle fürs Training nicht mehr braucht.

## 3. Nutzer und Rollen
Ein Nutzer, eine Rolle, keine Anmeldung. Hauptgerät ist das Android-Handy, Zweitgerät das Notebook.

## 4. Umfang
### Enthalten
- Trainingsplan mit Periode, Wochenzielen, Trainingstagen, Haupt- und Ersatzübungen
- Mitgelieferter Übungskatalog, überschreibbare Texte, eigene Übungen
- Gym-Protokoll mit Vorbelegung, Unterbrechen und Fortsetzen, Korrektur vergangener Trainings
- Abhaken anderer Aktivitäten, auch zusätzlich zum Plan, und Wochenstand
- Sicherung und Wiederherstellung per Datei

### Nicht enthalten
- Pausentimer — weil der Nutzer die Zeit mit der Smartwatch misst
- Aufwärm- und Supersätze — weil sie die Eingabe im Gym aufwendiger machen
- Verlaufsansicht pro Übung — weil sie für die Ablösung der Tabelle nicht nötig ist; später
- Dauer, Strecke oder Übungen bei anderen Aktivitäten — weil Abhaken zunächst genügt
- Ziele, Körpermaße, Kalorien, Ernährung, Rezepte, Tagesüberblick — weil sie eigene Teile sind
- Google-Drive-Abgleich, mehrere Nutzer — weil sie die erste Version deutlich vergrößern
- Zusammenführen von Daten zweier Geräte — weil das Einlesen bewusst ersetzt

## 5. Ablauf
1. Der Nutzer legt einen Plan mit Zeitraum, Wochenzielen und frei benannten
   Trainingstagen (z. B. Push-Day, Pull-Day, Ganzkörpertag) an.
2. Er ordnet zu Beginn der Periode jedem Trainingstag einmalig Übungen zu, je mit Standardwerten
   und optionaler Ersatzübung.
3. Im Gym öffnet er die App und tippt auf den gewünschten Trainingstag, z. B. Push-Day. Der nächste
   in der Reihe ist hervorgehoben. Das Training startet mit den Übungen dieses Tages.
4. Das Arbeitsblatt zeigt eine Zeile pro Übung, z. B. „Schulterdrücken: 10 Wdh. × 20 / 22,5 / 25 kg“.
5. Er ändert bei Bedarf Satzanzahl oder Gewichte und tippt auf „Erledigt“.
6. Er beendet das Training. Der Wochenstand zeigt z. B. „Gym 2/3, HIIT 0/1, Mobilität 1/3“.

## 6. Geschäftsregeln
- **R1 Plan:** Zeiträume von Plänen überschneiden sich nicht. Aktiv ist der Plan, in dessen
  Zeitraum (Start- und Endtag eingeschlossen) der heutige Tag liegt.
- **R2 Wochenziele:** Vorbelegt sind Gym 3, HIIT 1 und Dehnung/Mobilität 3. Sie sind an keine
  Wochentage gebunden. Eine Woche läuft von Montag bis Sonntag.
- **R3 Nächster Trainingstag:** Vorgeschlagen wird der Tag, der in der Planreihenfolge auf den
  zuletzt beendeten folgt; nach dem letzten kommt der erste. Ohne beendetes Training im Plan ist
  es der erste.
- **R4 Ersatzübung:** Je Hauptübung höchstens eine. Ein Wechsel gilt nur für das laufende Training.
- **R5 Gewicht:** Vorbelegt wird je Satz das Gewicht desselben Satzes aus dem letzten Training, in
  dem genau diese Übung erledigt wurde, auch aus einem anderen Plan. Hat der Satz kein Gegenstück,
  gilt das Gewicht des letzten damaligen Satzes. Ohne Vorgeschichte bleibt das Gewicht leer.
- **R6 Sätze, Wiederholungen, Kommentar:** Sie kommen aus den Standardwerten des Plans, getrennt
  für Haupt- und Ersatzübung.
- **R7 Planänderung:** Sie wirkt ab dem nächsten gestarteten Training. Protokolle bleiben unverändert.

## 7. Datenanforderungen
| Objekt | Pflicht | Optional |
| --- | --- | --- |
| Plan | Name, Start- und Enddatum, Wochenziele, mindestens ein Trainingstag | – |
| Trainingstag | Name, Reihenfolge, Übungen | – |
| Übung im Plan | Übung, Satzanzahl, Wiederholungen | Standardkommentar, Ersatzübung mit eigenen Werten |
| Übung | Name | Beschreibung, Bilder |
| Training | Datum, Trainingstag, je Übung Sätze, Gewichte, Wiederholungen, Erledigt-Status | Kommentar je Übung |
| Aktivität | Art, Datum | – |

Gewichte sind in kg, Nachkommastellen sind erlaubt. Körper- oder Gesundheitsdaten fallen nicht an.

## 8. UI-Anforderungen
- Bedienung mit einer Hand am Handy; Satzanzahl, Gewichte und „Erledigt“ liegen direkt in der Zeile.
- Wiederholungen, Kommentar, Ausführung und Wechsel zur Ersatzübung liegen hinter einem Tipp auf
  die Übung.
- Die Oberfläche ist deutsch; Katalogtexte sind englisch, solange der Nutzer sie nicht überschreibt.

## 9. Akzeptanzkriterien

### Plan
- **AC-001** Wenn der Nutzer einen Plan mit allen Pflichtangaben speichert, muss die App ihn mit
  Trainingstagen, Übungen, Ersatzübungen und Standardwerten unverändert wieder anzeigen.
- **AC-002** Wenn der Nutzer einen neuen Plan anlegt, muss die App die Wochenziele aus R2 vorbelegen
  und änderbar anbieten.
- **AC-003** Falls das Enddatum vor dem Startdatum liegt oder der Zeitraum einen anderen Plan
  überschneidet, muss die App das Speichern ablehnen und den Grund nennen.
- **AC-004** Wenn der Nutzer einen Plan ändert, muss die App die Änderung ab dem nächsten gestarteten
  Training verwenden und alle vorhandenen Protokolle unverändert lassen.
- **AC-005** Solange der jüngste Plan abgelaufen und kein Plan aktiv ist, muss die App auf der
  Startseite darauf hinweisen und „Verlängern“ sowie „Als Vorlage kopieren“ anbieten.
- **AC-006** Wenn der Nutzer einen Plan als Vorlage kopiert, muss die App einen neuen Plan mit
  denselben Trainingstagen, Übungen, Standardwerten und Wochenzielen anlegen und den Zeitraum abfragen.

### Übungen
- **AC-007** Wenn der Nutzer einen Suchtext eingibt, muss die App alle Übungen anzeigen, deren
  Originalname oder eigener Name den Text enthält, unabhängig von Groß- und Kleinschreibung.
- **AC-008** Wenn der Nutzer Name oder Beschreibung einer Katalogübung überschreibt, muss die App
  überall den eigenen Text anzeigen.
- **AC-009** Wenn der Nutzer eine eigene Übung nur mit Namen anlegt, muss die App sie speichern und
  in der Suche finden.

### Training
- **AC-010** Wenn der Nutzer die Startseite bei aktivem Plan öffnet, muss die App alle
  Trainingstage des Plans mit Namen anzeigen und den Tag nach R3 hervorheben.
  - *Beispiel:* Gegeben ein Plan mit Push-Day, Pull-Day, Ganzkörpertag und zuletzt beendet Pull-Day —
    wenn der Nutzer die Startseite öffnet, dann ist Ganzkörpertag hervorgehoben.
- **AC-011** Wenn der Nutzer ein Training startet, muss die App Gewichte nach R5 sowie Sätze,
  Wiederholungen und Kommentar nach R6 vorbelegen.
  - *Beispiel:* Gegeben 3 geplante Sätze und zuletzt 20 / 22,5 / 25 kg — wenn das Training startet,
    dann steht 20 / 22,5 / 25 kg in der Zeile; bei 4 geplanten Sätzen 20 / 22,5 / 25 / 25 kg.
- **AC-012** Wenn der Nutzer bei einer Übung ohne Abweichung einmal auf „Erledigt“ tippt, muss die
  App alle vorbelegten Werte als ausgeführt speichern, ohne weitere Eingabe zu verlangen.
- **AC-013** Wenn der Nutzer Satzanzahl oder das Gewicht eines Satzes in der Zeile ändert, muss die
  App nur diese Werte ändern und die Gewichte der übrigen Sätze beibehalten.
- **AC-014** Wenn der Nutzer auf eine Übung tippt, muss die App Wiederholungen und Kommentar
  bearbeitbar anbieten und die Ausführungsbeschreibung einblenden, sofern eine vorhanden ist.
- **AC-015** Wenn der Nutzer zur Ersatzübung wechselt, muss die App deren eigene Vorbelegung nach R5
  und R6 anzeigen und im nächsten Training wieder die Hauptübung verwenden.
- **AC-016** Solange ein Training läuft, muss die App jede Eingabe so speichern, dass sie nach
  Schließen und erneutem Öffnen vorhanden ist und das Training fortgesetzt werden kann.
- **AC-017** Solange ein Training läuft, muss die App das Fortsetzen anbieten und den Start eines
  weiteren Trainings verhindern.
- **AC-018** Wenn der Nutzer das Training beendet, muss die App nicht erledigte Übungen als nicht
  gemacht speichern und sie bei der Vorbelegung nach R5 nicht berücksichtigen.
- **AC-019** Wenn der Nutzer ein vergangenes Training korrigiert, muss die App die korrigierten Werte
  anzeigen und für künftige Vorbelegungen verwenden.
- **AC-020** Solange keine Internetverbindung besteht, muss die App nach dem ersten vollständigen
  Laden Plan, Training, Aktivitäten, Übungssuche und Beschreibungen vollständig bereitstellen.
- **AC-029** Wenn der Nutzer auf der Startseite auf einen Trainingstag tippt, muss die App ohne weitere
  Eingabe ein Training mit genau den Übungen starten, die der Plan diesem Tag zuordnet.

### Aktivitäten und Wochenstand
- **AC-021** Wenn der Nutzer eine Aktivität auswählt (mindestens HIIT, Dehnung/Mobilität, Laufen, MTB,
  Skifahren), muss die App sie ohne weitere Pflichteingabe für den heutigen Tag speichern.
- **AC-022** Die App muss für die laufende Woche je Aktivität Ist und Ziel anzeigen, auch über dem
  Ziel (z. B. „Gym 4/3“), und Aktivitäten ohne Ziel nur mit der Anzahl (z. B. „Skifahren 1“).
- **AC-023** Wenn der Nutzer nach erreichtem Wochenziel ein weiteres Gym-Training startet, muss die App
  es wie jedes andere behandeln, ohne dass der Nutzer den Plan ändert.
- **AC-024** Wenn der Nutzer eine eingetragene Aktivität löscht, muss die App den Wochenstand anpassen.

### Sicherung
- **AC-025** Wenn der Nutzer die Sicherung auslöst, muss die App alle Pläne, Trainings, Aktivitäten,
  eigenen Übungen und überschriebenen Texte in eine Datei exportieren.
- **AC-026** Wenn der Nutzer eine Sicherung einliest und die Rückfrage bestätigt, muss die App alle
  vorhandenen Daten durch den Inhalt der Datei ersetzen, auch auf einem anderen Gerät.
- **AC-027** Falls die Datei unlesbar oder unvollständig ist oder der Nutzer die Rückfrage ablehnt,
  muss die App die vorhandenen Daten unverändert lassen; bei einer fehlerhaften Datei nennt sie den Grund.
- **AC-028** Solange Trainings- oder Plandaten vorhanden sind und die letzte Sicherung mehr als 7 Tage
  zurückliegt oder keine existiert, muss die App auf der Startseite daran erinnern.

**Abnahme:** Der Projekteigner prüft am eigenen Handy: Plan 01.01.–01.03.2027 mit drei
Trainingstagen anlegen, ein Training offline protokollieren und unterbrechen, Vorbelegung beim
nächsten gleichen Trainingstag, zusätzliche Einheit Skifahren, Export und Einlesen am Notebook.

## 10. Technische Hinweise
- Kein Quellcode vorhanden; Lösung, Testprojekt und PWA-Gerüst entstehen im ersten Plan.
- Katalogkandidat: [Free Exercise DB](https://github.com/yuhonas/free-exercise-db) (laut README
  Unlicense, über 800 Übungen als JSON mit Bildern). Gesamtgröße der Bilder prüfen, bevor
  entschieden wird, ob alle offline mitgeliefert werden.
- Browser können lokale Daten verwerfen; dauerhaften Speicher anfordern. Speichertechnik ist offen.
- Die Sicherungsdatei braucht eine Formatversion, damit spätere Versionen sie lesen können.

## 11. Annahmen
| ID | Annahme | Warum | Folge, falls falsch |
| --- | --- | --- | --- |
| A-001 | Die Woche läuft Montag bis Sonntag | In Österreich und Deutschland üblich | Wochenstand zählt falsch |
| A-002 | Wiederholungen gelten je Übung, nicht je Satz | Der bestätigte Ablauf nennt nur Satzanzahl und Gewicht als häufige Änderung | Datenmodell und Zeile ändern sich |
| A-003 | Ein Training zählt zum Tag, an dem es gestartet wurde | Eindeutig, auch über Mitternacht | Einheit landet in der falschen Woche |
| A-004 | Übungen ohne Zusatzgewicht bleiben beim Gewicht leer | Kein Sonderfall in der Bedienung | Eigene Übungsart nötig |

## 12. Offene Punkte
- Sollen auch die **Bilder** des ganzen Katalogs offline verfügbar sein? AC-020 verlangt das nur für
  Texte; die Datenmenge ist nicht geprüft. Klärung im Plan.
- Sind Übungen nach Zeit statt Wiederholungen nötig (z. B. Plank 45 Sekunden)?
- Soll man im Training eine Übung hinzufügen können, die nicht im Plan steht?
- Erlaubt die IT die PWA-Installation auf dem Firmenhandy?

## 13. Definition of Done
Alle Akzeptanzkriterien sind durch Tests oder die genannte Abnahme belegt, das Quality Gate aus
`techContext.md` ist fehlerfrei, die Dokumentation ist aktuell und der Projekteigner hat abgenommen.
