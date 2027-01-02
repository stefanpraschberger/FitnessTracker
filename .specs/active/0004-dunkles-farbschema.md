# Dunkles Farbschema

**Status:** In Progress
**Plan:** [0004-dunkles-farbschema.plan.md](0004-dunkles-farbschema.plan.md)

## 1. Zusammenfassung
Die App erhält ein dunkelgraues Farbschema. Sie folgt der Hell/Dunkel-Einstellung des Geräts; im Menü kann der
Nutzer fest „Hell“ oder „Dunkel“ wählen.

## 2. Ziel und Problem
Die App ist heute immer hell, auch wenn das Handy auf dunkel steht. Der Projekteigner wünscht seit dem 2027-01-01,
dass alle Masken der Einstellung des Handys folgen. Erreicht ist das Ziel, wenn im dunklen Schema auf jeder Seite
alles gut lesbar ist.

## 3. Nutzer und Rollen
Ein Nutzer, wie in Spec 0001.

## 4. Umfang
### Im Umfang
- Dunkles Schema für alle Seiten, samt Menü, Ladeanzeige und Fehlerleiste
- Auswahl „Wie das Gerät“, „Hell“, „Dunkel“ unten im Menü
- Auswahl je Gerät merken

### Nicht im Umfang
- Übungsbilder abdunkeln — weil der Projekteigner sie unverändert möchte
- Farbschema in der Sicherungsdatei — weil Handy und PC verschieden eingestellt sein dürfen
- Eigene Seite „Einstellungen“ — weil eine einzelne Auswahl im Menü genügt
- Weitere Schemas wie Schwarz oder Dunkelblau — weil Dunkelgrau gewählt ist
- Neues Aussehen des hellen Schemas — weil der Wunsch nur das dunkle betrifft
- Startbild, das Android vor dem Laden der App zeigt — weil es nicht zur Abnahme gehört (A-403)

## 5. Ablauf
1. Der Nutzer öffnet die App und sieht sie im Schema seines Geräts.
2. Er öffnet das Menü und wählt unter „Sicherung“ ein anderes Schema.
3. Die App wechselt das Schema und behält es beim nächsten Öffnen bei.

## 6. Geschäftsregeln
- **R401 Geltendes Schema:** Bei „Hell“ und „Dunkel“ gilt die Auswahl, bei „Wie das Gerät“ die Einstellung des Geräts.
- **R402 Standard:** Ohne gespeicherte oder mit unlesbarer Auswahl gilt „Wie das Gerät“.
- **R403 Je Gerät:** Die Auswahl gehört zum Gerät, nicht zu den Trainingsdaten.

## 7. UI-Anforderungen
```
Menü
  …
  Sicherung
  ─────────────────────────────
  Farbschema
  [Wie das Gerät] [Hell] [Dunkel]
```
Dunkles Schema: dunkelgrauer Hintergrund, hellgraue Schrift, Karten leicht abgesetzt. Die blau-violette Kopfleiste
und die Farben der Aktivitäten bleiben gleich.

## 8. Akzeptanzkriterien
IDs beginnen bei AC-401.

### Auswahl
- **AC-401** Die App muss im Menü unter „Sicherung“ die Auswahl „Wie das Gerät“, „Hell“ und „Dunkel“ anbieten und die
  geltende Auswahl kennzeichnen.
- **AC-402** Wenn der Nutzer eine Auswahl trifft, muss die App die geöffnete Seite ohne Neuladen nach R401 anzeigen.
  Eingaben auf der Seite müssen dabei erhalten bleiben.
- **AC-403** Solange „Wie das Gerät“ gilt, muss die App das Schema zeigen, das am Gerät eingestellt ist, auch nachdem
  der Nutzer es bei geöffneter App am Gerät umgestellt hat.
- **AC-404** Solange „Hell“ oder „Dunkel“ gilt, muss die App dieses Schema unabhängig vom Gerät zeigen.
- **AC-405** Wenn der Nutzer die App erneut öffnet, auch ohne Netz, muss sie seine letzte Auswahl anwenden.
- **AC-406** Falls keine Auswahl gespeichert oder die gespeicherte unlesbar ist, muss die App nach R402 starten.
- **AC-407** Falls das Gerät die Auswahl nicht speichern kann, muss die App sie bis zum Schließen anwenden und
  bedienbar bleiben.
- **AC-408** Wenn der Nutzer eine Sicherung erstellt oder einliest, muss die App die Auswahl unverändert lassen und
  darf sie nicht in die Datei schreiben.

### Lesbarkeit
- **AC-409** Im dunklen Schema muss die App auf jeder Seite Text mit einem Kontrast von mindestens 4,5:1 zu seinem
  Hintergrund zeigen. Das gilt auch für Links, Beschriftungen von Knöpfen, Hinweise, Meldungen, Platzhalter,
  Ladeanzeige und Fehlerleiste, nicht für gesperrte Bedienelemente und Bilder.
- **AC-410** Im dunklen Schema muss die App Seiten, Karten, Eingabefelder, Auswahllisten und Meldungen mit dunklem
  Hintergrund zeigen. Ausgenommen sind Knöpfe, Aktivitätsfarben und Bilder.
- **AC-411** Im hellen Schema muss die App Farben wie vor dieser Änderung zeigen.
- **AC-412** Die App muss Übungsbilder in beiden Schemas unverändert zeigen.
- **AC-413** Bei 360 Pixel Breite muss die App das geöffnete Menü mit der Auswahl ohne waagrechtes Scrollen zeigen.

**Abnahme:** Der Projekteigner prüft am eigenen Handy, ob im dunklen Schema auf jeder Seite Texte, Hinweise,
Fehlermeldungen und Knöpfe gut lesbar sind.

## 9. Annahmen
| ID | Annahme | Begründung | Folge, falls falsch |
| --- | --- | --- | --- |
| A-401 | „Gut lesbar“ heißt Kontrast 4,5:1 | Üblicher Mindestwert für Text (WCAG 2, Stufe AA); so ist es messbar | AC-409 ändert sich |
| A-402 | Die Farben der Aktivitäten bleiben gleich, auch das Violett mit 2,75:1 auf Dunkelgrau | Der Projekteigner hat Unterscheidbarkeit nicht als Abnahmepunkt gewählt; das Kürzel steht dabei | Eigene Farben für das dunkle Schema |
| A-403 | Ein kurzes helles Aufblitzen beim Start ist hinnehmbar | Nicht als Abnahmepunkt gewählt | Zusätzliches Kriterium für den Start |
| A-404 | „Wie das Gerät“ statt „Wie das Handy“ | Die App läuft auch am PC | Nur der Text ändert sich |

## 10. Offene Punkte
Keine.

## 11. Technische Hinweise
- Bootstrap 5.3.3 liegt bei und enthält ein dunkles Schema (`data-bs-theme`); die Masken nutzen überwiegend
  dessen Farbvariablen.
- Feste Farben, die auf #212529 zu schwach sind (berechnet am 2027-01-02): Links #0071c1 3,04:1; Umrissknöpfe und
  `text-danger` 3,3 bis 3,4:1; `.validation-message` 3,86:1. Helle Schrift auf dem gelben Hinweis (#fff6dc) und auf
  der Fehlerleiste hätte nur 1,2 bis 1,3:1. Betroffen sind auch Sicherungssymbol und Fokusrahmen in `app.css`.
- Die Auswahl liegt außerhalb von `AppData`, sonst käme sie in die Sicherung (R403). Zugriff auf den Browser nur
  hinter einer Schnittstelle in `FitnessTracker.Storage`, laut Architektur nicht direkt aus der Oberfläche.
- Ein Tipp im Menü klappt es heute zu (`NavMenu`); ob das auch für die Auswahl gilt, entscheidet der Plan.
- Browsertests laufen auf GitHub (`tests.yml`); Playwright kann das Schema des Geräts vorgeben.

## 12. Definition of Done
Alle Kriterien sind durch Tests belegt, alle Quality Gates sind grün, die Memory Bank ist abgeglichen und der
Projekteigner hat abgenommen.
