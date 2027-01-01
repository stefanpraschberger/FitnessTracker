# Trainingsplan und Gym-Protokoll

**Status:** In Progress
**Plan:** [0001-trainingsplan-und-gym-protokoll.plan.md](0001-trainingsplan-und-gym-protokoll.plan.md)

## 1. Zusammenfassung
Der Nutzer legt für eine Periode einen Trainingsplan mit Trainingstagen, Übungen und
Ersatzübungen an und protokolliert seine Trainings am Handy. Bekannte Werte sind vorausgefüllt; er gibt
nur ein, was abweicht. Andere Aktivitäten (HIIT, Mobilität, Skifahren usw.) hakt er ab und sieht
den Wochenstand. Es ist der erste von sechs Teilen, siehe [Ausbaustufen](../backlog/ideen-ausbaustufen.md).

## 2. Ziel und Problem
Die bisherige Tabelle in Google Docs ist während des Trainings am Handy umständlich. Der Nutzer
will im Gym so wenig wie möglich auf das Handy schauen und trotzdem wissen, welche Gewichte er
zuletzt verwendet hat. Erreicht ist das Ziel, wenn er die Tabelle fürs Training nicht mehr braucht.

## 3. Nutzer und Rollen
Ein Nutzer, eine Rolle, keine Anmeldung. Hauptgerät ist das Android-Handy, Zweitgerät das Notebook.

## 4. Umfang
### Enthalten
- Trainingsplan mit Periode, Wochenzielen, Trainingstagen, Haupt- und Ersatzübungen
- Übungen nach Wiederholungen oder nach Sekunden (z. B. Plank)
- Mitgelieferter Übungskatalog mit Bildern, überschreibbare Texte, eigene Übungen
- Gym-Protokoll mit Vorbelegung, Unterbrechen und Fortsetzen, Verwerfen, ungeplanten Übungen
- Liste vergangener Trainings mit Korrigieren, Löschen und Nachtragen
- Abhaken anderer Aktivitäten, auch eigener Arten und zusätzlich zum Plan, und Wochenstand
- Sicherung und Wiederherstellung per Datei

### Nicht enthalten
- Pausentimer — weil der Nutzer die Zeit mit der Smartwatch misst
- Aufwärm- und Supersätze — weil sie die Eingabe im Gym aufwendiger machen
- Verlaufsansicht pro Übung — weil sie für die Ablösung der Tabelle nicht nötig ist; später
- Dauer, Strecke oder Übungen bei anderen Aktivitäten — weil Abhaken zunächst genügt
- Gym abhaken ohne Protokoll — weil der Wochenstand mit den Protokollen übereinstimmen soll
- Gym-Training ohne aktiven Plan — weil jedes Training aus einem Trainingstag des Plans kommt
- Eigene Bilder zu Übungen — weil überschreibbare Texte genügen; später ergänzbar
- Ziele, Körpermaße, Kalorien, Ernährung, Rezepte, Tagesüberblick — weil sie eigene Teile sind
- Google-Drive-Abgleich, mehrere Nutzer — weil sie die erste Version deutlich vergrößern
- Zusammenführen von Daten zweier Geräte — weil das Einlesen bewusst ersetzt

## 5. Ablauf
1. Der Nutzer legt einen Plan mit Zeitraum, Wochenzielen und frei benannten
   Trainingstagen (z. B. Push-Day, Pull-Day, Ganzkörpertag) an.
2. Er ordnet zu Beginn der Periode jedem Trainingstag einmalig Übungen zu, je mit Standardwerten
   und optionaler Ersatzübung. Das geht auch in mehreren Etappen.
3. Im Gym öffnet er die App und tippt auf den gewünschten Trainingstag, z. B. Push-Day. Der nächste
   in der Reihe ist hervorgehoben. Das Training startet mit den Übungen dieses Tages.
4. Das Arbeitsblatt zeigt eine Zeile pro Übung, z. B. „Schulterdrücken: 10 Wdh. × 20 / 22,5 / 25 kg“.
5. Er ändert bei Bedarf Satzanzahl oder Gewichte und tippt auf „Erledigt“.
6. Er beendet das Training. Der Wochenstand zeigt z. B. „Gym 2/3, HIIT 0/1, Mobilität 1/3“.

## 6. Geschäftsregeln
- **R1 Plan:** Zeiträume von Plänen überschneiden sich nicht. Aktiv ist der Plan, in dessen
  Zeitraum (Start- und Endtag eingeschlossen) der heutige Tag liegt.
- **R2 Wochenziele:** Vorbelegt sind Gym 3, HIIT 1 und Dehnung/Mobilität 3. Sie sind an keine
  Wochentage gebunden. Eine Woche läuft von Montag bis Sonntag. Es gelten die Ziele des heute
  aktiven Plans; gezählt wird die ganze Woche, auch Einheiten aus der Zeit vor Planbeginn.
- **R3 Nächster Trainingstag:** Hervorgehoben wird der Tag, der in der aktuellen Planreihenfolge auf
  den zuletzt beendeten folgt; nach dem letzten kommt der erste. Ohne beendetes Training im Plan
  oder wenn der zuletzt trainierte Tag gelöscht ist, ist es der erste.
- **R4 Ersatzübung:** Je Hauptübung höchstens eine. Ein Wechsel gilt nur für das laufende Training.
- **R5 Gewicht:** Vorbelegt wird je Satz das Gewicht desselben Satzes aus dem letzten Training, in
  dem genau diese Übung erledigt wurde, auch aus einem anderen Plan. Hat der Satz kein Gegenstück,
  gilt das Gewicht des letzten damaligen Satzes. Ohne Vorgeschichte bleibt das Gewicht leer. Ein
  leeres Gewicht ist zulässig und bedeutet „ohne Zusatzgewicht“.
- **R6 Sätze, Wiederholungen oder Sekunden, Kommentar:** Sie kommen aus den Standardwerten des Plans,
  getrennt für Haupt- und Ersatzübung. Der Standardwert für Wiederholungen oder Sekunden gilt
  zunächst für jeden Satz und ist im Training je Satz änderbar.
- **R7 Planänderung:** Sie wirkt ab dem nächsten gestarteten Training. Protokolle bleiben unverändert.
- **R8 Gym-Einheit:** Gym zählt nur über ein protokolliertes Training, und zwar sobald es beendet und
  mindestens eine Übung erledigt ist.
- **R9 Zuletzt:** „Zuletzt“ und „letztes Training“ richten sich nach dem Trainingsdatum, nicht nach dem
  Zeitpunkt der Eingabe. Bei gleichem Datum gilt das später erfasste Training.
- **R10 Eindeutigkeit:** Eine Übung kommt je Trainingstag und je Training nur einmal vor, als Haupt-
  oder als Ersatzübung.
- **R11 Mehrere Einträge:** Jeder Eintrag einer Aktivität zählt, auch mehrere derselben Art am selben Tag.
- **R12 Gültige Eingaben:** Sätze, Wiederholungen und Sekunden sind ganze Zahlen ab 1. Das Gewicht ist
  leer oder mindestens 0; Komma und Punkt gelten als Dezimalzeichen. Namen sind nicht leer.
  Übungsnamen sind eindeutig.
- **R13 Zählweise:** Jede Übung zählt Wiederholungen, bis der Nutzer sie einmalig auf Sekunden umstellt.
- **R14 Ungeplante Übung:** Satzanzahl und Wiederholungen oder Sekunden kommen aus dem letzten Training,
  in dem sie erledigt wurde, das Gewicht nach R5. Ohne Vorgeschichte gelten 3 × 10 Wiederholungen
  oder 3 × 30 Sekunden.
- **R15 Nachtragen von Gym:** Zur Auswahl stehen die Trainingstage des Plans, in dessen Zeitraum das
  gewählte Datum liegt. Gewichte werden aus dem letzten Training vor diesem Datum vorbelegt.

## 7. Datenanforderungen
| Objekt | Pflicht | Optional |
| --- | --- | --- |
| Plan | Name, Start- und Enddatum, Wochenziele, mindestens ein Trainingstag | – |
| Trainingstag | Name, Reihenfolge | Übungen |
| Übung im Plan | Übung, Satzanzahl, Wiederholungen oder Sekunden | Standardkommentar, Ersatzübung mit eigenen Werten |
| Übung | Name, Zählweise (Wiederholungen oder Sekunden) | Beschreibung; Bilder nur bei Katalogübungen |
| Training | Datum, Trainingstag, je Übung Erledigt-Status und je Satz Wiederholungen oder Sekunden | Gewicht je Satz, Kommentar je Übung |
| Aktivitätsart | Name | Wochenziel im Plan |
| Aktivität | Art, Datum | – |

Gewichte sind in kg, Nachkommastellen sind erlaubt. Körper- oder Gesundheitsdaten fallen nicht an.

## 8. UI-Anforderungen
- Bedienung mit einer Hand am Handy; Satzanzahl, Gewichte und „Erledigt“ liegen direkt in der Zeile.
- Wiederholungen oder Sekunden, Kommentar, Ausführung und Wechsel zur Ersatzübung liegen hinter
  einem Tipp auf die Übung.
- Sind die Wiederholungen aller Sätze gleich, zeigt die Zeile einen Wert („10 Wdh. × 20 / 22,5 / 25 kg“),
  sonst je Satz einen („10 / 10 / 7 Wdh. × 20 / 22,5 / 25 kg“). Für Sekunden gilt dasselbe.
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
- **AC-005** Solange kein Plan aktiv und kein künftiger Plan angelegt ist, aber mindestens ein
  abgelaufener existiert, muss die App auf der Startseite auf den Plan mit dem spätesten Enddatum
  hinweisen und für ihn „Verlängern“ sowie „Als Vorlage kopieren“ anbieten.
- **AC-006** Wenn der Nutzer einen Plan als Vorlage kopiert, muss die App einen neuen Plan mit
  denselben Trainingstagen, Übungen, Ersatzübungen, Standardwerten beider und Wochenzielen anlegen
  und den Zeitraum abfragen.
- **AC-030** Wenn der Nutzer einen Plan verlängert, muss die App nur dessen Enddatum abfragen und
  ändern; bei einer Überschneidung gilt AC-003.
- **AC-031** Wenn der Nutzer einen Plan mit einem Trainingstag ohne Übungen speichert, muss die App ihn
  speichern, den Tag auf der Startseite als „noch ohne Übungen“ kennzeichnen und seinen Start verhindern.
- **AC-032** Solange noch nie ein Plan angelegt wurde oder der nächste Plan erst beginnt, muss die App auf
  der Startseite den Grund nennen: „Noch kein Plan“ mit „Plan anlegen“ oder „Plan beginnt am <Datum>“.
- **AC-033** Solange kein Plan aktiv ist, muss die App den Start eines Gym-Trainings verhindern, das
  Eintragen anderer Aktivitäten erlauben und sie im Wochenstand ohne Ziel anzeigen.
- **AC-034** Wenn der Nutzer das Löschen eines Plans, eines Trainingstags oder einer eigenen Übung nach
  Rückfrage bestätigt, muss die App das Element löschen und vorhandene Protokolle mit Namen und
  Werten unverändert anzeigen.
- **AC-035** Falls der Nutzer eine Übung löscht, die ein Plan noch enthält, muss die App das Löschen
  ablehnen und darauf hinweisen, dass er sie zuerst aus dem Plan entfernen muss.
- **AC-036** Falls der Nutzer einem Trainingstag eine Übung zuordnet, die dort schon als Haupt- oder
  Ersatzübung vorkommt, muss die App die Zuordnung ablehnen und den Grund nennen.

### Übungen
- **AC-007** Wenn der Nutzer einen Suchtext eingibt, muss die App alle Übungen anzeigen, deren
  Originalname oder eigener Name den Text enthält, unabhängig von Groß- und Kleinschreibung.
- **AC-008** Wenn der Nutzer Name oder Beschreibung einer Katalogübung überschreibt, muss die App
  überall den eigenen Text anzeigen.
- **AC-009** Wenn der Nutzer eine eigene Übung nur mit Namen anlegt, muss die App sie speichern und
  in der Suche finden; sie zählt zunächst Wiederholungen (R13).
- **AC-037** Wenn der Nutzer für eine Übung Sekunden statt Wiederholungen festlegt, muss die App ihre
  Werte in Plan, Training und Protokoll als Sekunden anzeigen, z. B. „Plank: 3 × 45 Sek.“.
- **AC-038** Falls der Nutzer eine Übung mit einem bereits vergebenen Namen anlegt oder so umbenennt, muss
  die App das ablehnen und den Grund nennen.
- **AC-039** Falls der Nutzer einen nach R12 ungültigen Wert eingibt, muss die App den vorherigen Wert
  beibehalten und den Grund nennen.

### Training
- **AC-010** Wenn der Nutzer die Startseite bei aktivem Plan öffnet, muss die App alle
  Trainingstage des Plans mit Namen anzeigen und den Tag nach R3 hervorheben.
  - *Beispiel:* Gegeben ein Plan mit Push-Day, Pull-Day, Ganzkörpertag und zuletzt beendet Pull-Day —
    wenn der Nutzer die Startseite öffnet, dann ist Ganzkörpertag hervorgehoben.
  - *Beispiel:* Gegeben Pull-Day am Mittwoch und am Donnerstag nachgetragen Push-Day vom Montag —
    wenn der Nutzer die Startseite öffnet, dann ist Ganzkörpertag hervorgehoben.
- **AC-029** Wenn der Nutzer auf der Startseite auf einen Trainingstag mit Übungen tippt, muss die App
  ohne weitere Eingabe ein Training mit genau den Übungen starten, die der Plan diesem Tag zuordnet.
- **AC-011** Wenn der Nutzer ein Training startet, muss die App Gewichte nach R5 sowie Sätze,
  Wiederholungen oder Sekunden und Kommentar nach R6 vorbelegen.
  - *Beispiel:* Gegeben 3 geplante Sätze und zuletzt 20 / 22,5 / 25 kg — wenn das Training startet,
    dann steht 20 / 22,5 / 25 kg in der Zeile; bei 4 geplanten Sätzen 20 / 22,5 / 25 / 25 kg.
- **AC-012** Wenn der Nutzer bei einer Übung ohne Abweichung einmal auf „Erledigt“ tippt, muss die
  App alle vorbelegten Werte als ausgeführt speichern, ohne weitere Eingabe zu verlangen, auch bei
  leerem Gewicht.
- **AC-013** Wenn der Nutzer Satzanzahl oder das Gewicht eines Satzes in der Zeile ändert, muss die
  App nur diese Werte ändern und die Gewichte der übrigen Sätze beibehalten. Ein zusätzlicher Satz
  kommt ans Ende und erhält das Gewicht des bisher letzten; beim Verringern entfällt der letzte.
  - *Beispiel:* Gegeben 20 / 22,5 / 25 kg — Plus ergibt 20 / 22,5 / 25 / 25 kg, Minus 20 / 22,5 kg.
- **AC-014** Wenn der Nutzer auf eine Übung tippt, muss die App Wiederholungen oder Sekunden je Satz und
  den Kommentar bearbeitbar anbieten sowie Ausführungsbeschreibung und Katalogbilder einblenden,
  sofern vorhanden.
- **AC-015** Wenn der Nutzer zur Ersatzübung wechselt, muss die App deren eigene Vorbelegung nach R5
  und R6 anzeigen und im nächsten Training wieder die Hauptübung verwenden.
- **AC-040** Solange ein Training läuft, muss die App Werte erledigter Übungen änderbar halten, ohne
  „Erledigt“ aufzuheben, und „Erledigt“ mit einem zweiten Tipp zurücknehmen.
- **AC-041** Solange eine Übung erledigt ist, muss die App den Wechsel zur Ersatzübung verhindern.
- **AC-042** Wenn der Nutzer im laufenden Training eine Übung hinzufügt, muss die App sie nur in dieses
  Training aufnehmen, nach R14 vorbelegen und den Plan unverändert lassen.
- **AC-043** Falls der Nutzer eine Übung hinzufügt, die das Training schon enthält, muss die App das
  ablehnen und den Grund nennen.
- **AC-016** Solange ein Training läuft, muss die App jede Eingabe so speichern, dass sie nach
  Schließen und erneutem Öffnen vorhanden ist und das Training fortgesetzt werden kann.
- **AC-044** Falls das Speichern einer Eingabe fehlschlägt, muss die App das sofort melden, die Eingabe
  sichtbar behalten, solange sie geöffnet bleibt, und „Erneut versuchen“ anbieten.
- **AC-017** Solange ein Training läuft, muss die App das Fortsetzen anbieten und den Start eines
  weiteren Trainings verhindern.
- **AC-045** Wenn der Nutzer das laufende Training verwirft, muss die App es löschen, als wäre es nie
  gestartet worden; sind bereits Übungen erledigt, fragt sie vorher nach.
- **AC-018** Wenn der Nutzer das Training beendet, muss die App nicht erledigte Übungen als nicht
  gemacht speichern und sie bei der Vorbelegung nach R5 nicht berücksichtigen.
- **AC-046** Falls der Nutzer ein Training ohne erledigte Übung beendet, muss die App es nicht speichern
  und die Hervorhebung nach R3 unverändert lassen.
- **AC-020** Solange keine Internetverbindung besteht, muss die App nach dem ersten vollständigen
  Laden Plan, Training, Aktivitäten, Übungssuche und Beschreibungen vollständig bereitstellen.
- **AC-047** Solange keine Internetverbindung besteht, muss die App die Bilder aller Übungen anzeigen, die
  der Nutzer bei bestehender Verbindung als Haupt- oder Ersatzübung in einen Plan übernommen hat;
  bei anderen Übungen zeigt sie die Beschreibung ohne Bild.

### Vergangene Trainings
- **AC-048** Wenn der Nutzer die Liste der Trainings öffnet, muss die App alle beendeten Trainings mit
  Datum und Trainingstag zeigen, das neueste zuerst, und jedes zum Ansehen und Korrigieren öffnen.
- **AC-019** Wenn der Nutzer ein vergangenes Training korrigiert, muss die App Sätze, Gewichte,
  Wiederholungen oder Sekunden, Kommentar und „Erledigt“ änderbar anbieten, Datum, Trainingstag und
  Übungen unveränderlich halten und die korrigierten Werte für künftige Vorbelegungen verwenden.
- **AC-049** Wenn der Nutzer das Löschen eines vergangenen Trainings nach Rückfrage bestätigt, muss die
  App es entfernen und Wochenstand, R3 und R5 nur noch aus den verbleibenden Trainings bestimmen.
- **AC-050** Wenn der Nutzer ein Gym-Training für einen früheren Tag nachträgt, muss die App es unter
  diesem Datum speichern, in der Woche dieses Datums zählen und nach R15 vorbelegen.
- **AC-054** Falls am gewählten Datum kein Plan galt, muss die App das Nachtragen eines Gym-Trainings
  ablehnen und den Grund nennen.

### Aktivitäten und Wochenstand
- **AC-021** Wenn der Nutzer eine Aktivität auswählt, muss die App sie ohne weitere Pflichteingabe für
  den heutigen Tag speichern und optional ein früheres Datum erlauben. Vorgegeben sind HIIT,
  Dehnung/Mobilität, Laufen, MTB und Skifahren.
- **AC-051** Wenn der Nutzer eine eigene Aktivitätsart mit einem Namen anlegt, muss die App sie wie die
  vorgegebenen zur Auswahl anbieten und im Plan ein Wochenziel dafür erlauben.
- **AC-022** Die App muss für die laufende Woche für Gym (gezählt nach R8) und für jede Aktivitätsart
  Ist und Ziel anzeigen, auch über dem Ziel (z. B. „Gym 4/3“), und Arten ohne Ziel nur mit der
  Anzahl (z. B. „Skifahren 1“).
- **AC-023** Wenn der Nutzer nach erreichtem Wochenziel ein weiteres Gym-Training startet, muss die App
  es wie jedes andere behandeln, ohne dass der Nutzer den Plan ändert.
- **AC-024** Wenn der Nutzer eine eingetragene Aktivität löscht, muss die App den Wochenstand anpassen.

### Sicherung
- **AC-025** Wenn der Nutzer die Sicherung auslöst, muss die App alle Pläne, Trainings einschließlich
  eines laufenden, Aktivitäten, eigenen Aktivitätsarten, eigenen Übungen, Zählweisen und
  überschriebenen Texte in eine Datei exportieren.
- **AC-026** Wenn der Nutzer eine Sicherung einliest und die Rückfrage bestätigt, muss die App alle
  vorhandenen Daten durch den Inhalt der Datei ersetzen, auch auf einem anderen Gerät. Ein in der
  Datei enthaltenes laufendes Training bietet sie danach zum Fortsetzen an.
- **AC-052** Wenn die App vor dem Einlesen rückfragt, muss sie das Datum der Sicherung und das des letzten
  Eintrags in der App nennen, bei einer älteren Sicherung warnen und bei einem laufenden Training
  darauf hinweisen, dass es ersetzt wird.
- **AC-027** Falls die Datei unlesbar oder unvollständig ist oder der Nutzer die Rückfrage ablehnt,
  muss die App die vorhandenen Daten unverändert lassen; bei einer fehlerhaften Datei nennt sie den
  Grund. Unvollständig ist eine Datei, sobald eine Pflichtangabe fehlt oder ein Eintrag auf etwas
  verweist, das nicht in der Datei steht; sie wird dann als Ganzes abgelehnt.
- **AC-053** Falls die Datei aus einer neueren App-Version stammt, muss die App sie ablehnen, den Grund
  nennen und die vorhandenen Daten unverändert lassen.
- **AC-028** Solange Trainings- oder Plandaten vorhanden sind und die letzte Sicherung mehr als 7 Tage
  zurückliegt oder keine existiert, muss die App auf der Startseite daran erinnern.

**Abnahme:** Der Projekteigner prüft am eigenen Handy: Plan 01.01.–01.03.2027 mit drei
Trainingstagen anlegen, ein Training offline protokollieren und unterbrechen, Vorbelegung beim
nächsten gleichen Trainingstag, zusätzliche Einheit Skifahren, Export und Einlesen am Notebook.

## 10. Technische Hinweise
- Kein Quellcode vorhanden; Lösung, Testprojekt und PWA-Gerüst entstehen im ersten Plan.
- Katalogkandidat: [Free Exercise DB](https://github.com/yuhonas/free-exercise-db) (laut README
  Unlicense, über 800 Übungen als JSON mit Bildern). Bilder werden je Übung nachgeladen und lokal
  gehalten (AC-047), nicht als Ganzes mitgeliefert.
- Browser können lokale Daten verwerfen; dauerhaften Speicher anfordern. Speichertechnik: siehe Plan.
- Die Sicherungsdatei braucht eine Formatversion, damit spätere Versionen sie lesen können.
- Verweise einer Sicherung auf Katalogübungen gelten als vorhanden, weil der Katalog Teil der App ist.
- Protokolle müssen Namen selbst enthalten, damit sie das Löschen überstehen (AC-034).

## 11. Annahmen
A-002 und A-004 sind entschieden (siehe F39 und F1 unter *Offene Punkte*) und daher entfallen.

| ID | Annahme | Warum | Folge, falls falsch |
| --- | --- | --- | --- |
| A-001 | Die Woche läuft Montag bis Sonntag | In Österreich und Deutschland üblich | Wochenstand zählt falsch |
| A-003 | Ein Training zählt zum Tag, an dem es gestartet wurde | Eindeutig, auch über Mitternacht | Einheit landet in der falschen Woche |
| A-005 | „Letzter Eintrag“ (AC-052) ist das späteste Datum von Trainings und Aktivitäten | Die Spec definiert den Begriff nicht | Warnung vor älterer Sicherung fehlt nach reinen Planänderungen |
| A-006 | Nachtragen ist nur für Tage vor heute möglich | Heute wird regulär gestartet | Ein Training von heute muss gestartet statt nachgetragen werden |
| A-007 | Laufen, MTB, Skifahren und eigene Arten können ein Wochenziel haben; leer heißt ohne Ziel | §7 nennt das Wochenziel je Aktivitätsart als optional | Zu viele Felder im Planeditor |

## 12. Offene Punkte

### Aus der Prüfung vom 2026-12-30, nicht besprochen
- **F5** Zielgerät: §9 „am eigenen Handy“ und §3 „Hauptgerät ist das Android-Handy“ gegen die Frage: Erlaubt
  die IT die PWA-Installation auf dem Firmenhandy?
- **F10** „Standardwerte“ ist nicht definiert; R6 zählt den Kommentar dazu, §7 führt ihn getrennt.
- **F11** „Kommentar“ meint den Standardkommentar des Plans oder die Notiz zum Training. Gilt eine
  Änderung im Training nur dort?
- **F12** Sind „Mobilität“ und „Dehnung/Mobilität“ dieselbe Aktivität?
- **F13** AC-008 „überall den eigenen Text anzeigen“: Gilt das auch für vergangene Protokolle?
- **F14** AC-016 „das Training fortgesetzt werden kann“: Passiv ohne Akteur.
- **F16** AC-020: Woran ist das „erste vollständige Laden“ erkennbar? Sicherung und Einlesen fehlen.
- **F19** AC-023 „wie jedes andere behandeln“ nennt keine eigene Beobachtung.
- **F21** §8 „Bedienung mit einer Hand“, „Die Oberfläche ist deutsch“ und §2 „so wenig wie möglich auf das
  Handy schauen“ haben kein Akzeptanzkriterium.
- **F22** AC-020 „nach dem ersten vollständigen Laden“ setzt eine Web-Auslieferung voraus.
- **F40** Die Begründung von A-003 nennt einen Vorteil, keinen Grund, warum der Nutzer es so will.

### Entschieden am 2026-12-30
| Befund | Entscheidung | Eingearbeitet in |
| --- | --- | --- |
| F1 | Leeres Gewicht erlaubt, bedeutet „ohne Zusatzgewicht“ | R5, §7, AC-012 |
| F2 | Tag ohne Übungen speicherbar, aber nicht startbar | §7, AC-031 |
| F3 | Ersatzübungen werden mitkopiert | AC-006 |
| F4 | Nur Katalogbilder | §4, §7, AC-014 |
| F6 | Gym zählt nur über ein protokolliertes Training | R8, AC-022 |
| F7 | Spätestes Enddatum, Hinweis nur ohne Folgeplan | AC-005 |
| F8 | „Zuletzt“ nach Trainingsdatum | R3, R9 |
| F9 | „Verlängern“ ändert nur das Enddatum | AC-030 |
| F15 | Korrigierbar sind nur die Werte | AC-019 |
| F17 | Eigene Aktivitätsarten mit Wochenziel | AC-021, AC-051 |
| F18 | Zählt, wenn beendet und mindestens eine Übung erledigt | R8 |
| F20 | Fehlerhafte Datei wird als Ganzes abgelehnt | AC-027 |
| F23 | Ohne aktiven Plan kein Gym-Training | AC-032, AC-033 |
| F24 | Verwerfen möglich, leere Trainings nicht gespeichert | AC-045, AC-046 |
| F25 | Aktivitäten und Gym nachtragbar, jeder Eintrag zählt | R11, AC-021, AC-050 |
| F26 | Sätze am Ende ändern, Gewicht des letzten übernehmen | AC-013 |
| F27 | Bis zum Beenden alles änderbar | AC-040, AC-041 |
| F28 | Liste mit Löschen, neuestes zuerst | AC-048, AC-049 |
| F29 | Löschen erlaubt, Protokolle bleiben | AC-034, AC-035 |
| F30 | Ziele des aktiven Plans, ganze Woche zählt | R2 |
| F31 | Laufendes Training wird gesichert und ersetzt, mit Hinweis | AC-025, AC-026, AC-052 |
| F32 | Rückfrage mit Vergleich und Warnung | AC-052, AC-053 |
| F33 | Meldung, Eingaben bleiben, erneut versuchen | AC-044 |
| F34 | Ungültiges und doppelte Übungsnamen ablehnen | R12, AC-038, AC-039 |
| F35 | Jede Übung nur einmal pro Training | R10, AC-036, AC-043 |
| F36 | Übungen nach Wiederholungen oder Sekunden | §7, AC-037 |
| F37 | Ungeplante Übung nur für dieses Training | AC-042 |
| F38 | Offline nur Bilder der Übungen in Plänen | AC-047 |
| F39 | Wiederholungen je Satz änderbar, einheitlich vorbelegt | R6, §8, AC-014 |
| O-1 | Zählweise ist Wiederholungen, bis der Nutzer umstellt | R13, AC-009 |
| O-2 | Ungeplante Übung: Werte vom letzten Mal, sonst 3 × 10 oder 3 × 30 Sek. | R14, AC-042 |
| O-3 | Nachtragen mit dem damals gültigen Plan und Gewichten von davor | R15, AC-050, AC-054 |

## 13. Definition of Done
Alle Akzeptanzkriterien sind durch Tests oder die genannte Abnahme belegt, das Quality Gate aus
`techContext.md` ist fehlerfrei, die Dokumentation ist aktuell und der Projekteigner hat abgenommen.
