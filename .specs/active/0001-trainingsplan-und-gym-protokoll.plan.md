# Plan — Trainingsplan und Gym-Protokoll

**Spec:** [0001-trainingsplan-und-gym-protokoll.md](0001-trainingsplan-und-gym-protokoll.md)
**Status:** In Progress
**Last updated:** 2027-01-01
**Current step:** T-023 (nur noch Handprüfungen)

## Approach

Zuerst entsteht ein leeres, offline lauffähiges und veröffentlichtes Gerüst, weil Offline-Betrieb,
Speichern und Hosting die größten Risiken sind. Danach folgt der kürzeste Weg zu einem
protokollierten Training (Etappen 3 bis 5), dann Wochenstand und Sicherung und zuletzt die Pflege
vergangener Trainings und Pläne.

- **Projekte:** `src/FitnessTracker.Domain` (Modelle und Regeln, ohne Abhängigkeiten),
  `src/FitnessTracker.Storage` (Schnittstelle und IndexedDB-Umsetzung), `src/FitnessTracker.App`
  (Blazor-WebAssembly-PWA), `tests/FitnessTracker.Tests` (xUnit, bUnit),
  `tests/FitnessTracker.BrowserTests` (Playwright mit installiertem Chrome gegen die veröffentlichte App).
- **Daten:** zwei JSON-Dokumente in IndexedDB, eines für alle dauerhaften Daten und eines für das
  laufende Training, gemeinsam in einer Transaktion geschrieben. So ist das Einlesen einer Sicherung
  unteilbar, und jede Eingabe im Training schreibt nur wenig.
- **Regeln R1 bis R15** liegen als reine Funktionen in Domain; „heute“ kommt aus `TimeProvider`.
- **Testnamen** beginnen mit der Kriteriennummer (`AC011_…`), darauf filtern die `Verify:`-Zeilen.

Langlebige Entscheidungen stehen in [systemPatterns.md](../../.memory-bank/systemPatterns.md). Die
Umsetzung ändert außerdem `techContext.md` und `activeContext.md`.

**Quality gates:** `dotnet format --verify-no-changes` · `dotnet build -warnaserror` · `dotnet test`

## Research

- Bestand: kein Quellcode, keine Aufrufer, keine betroffenen Specs in `done/`. SDK 10.0.405, Vorlagen
  `blazorwasm` und `xunit` sowie Chrome sind installiert.
- [Blazor PWA](https://learn.microsoft.com/en-us/aspnet/core/blazor/progressive-web-app/?view=aspnetcore-10.0) —
  offline nur in der veröffentlichten App; Updates greifen erst nach vollständigem Schließen; alles in
  `wwwroot` steht im Offline-Manifest. Abgerufen 2026-12-30.
- [Blazor auf GitHub Pages](https://learn.microsoft.com/aspnet/core/blazor/host-and-deploy/webassembly/github-pages?view=aspnetcore-10.0) —
  `.nojekyll`, `404.html` und `*.js binary` in `.gitattributes` nötig, Basispfad ist der Repo-Name.
  Abgerufen 2026-12-30.
- [Blazor-Basispfad](https://learn.microsoft.com/aspnet/core/blazor/host-and-deploy/app-base-path?view=aspnetcore-10.0) —
  Links ohne führenden Schrägstrich. Abgerufen 2026-12-30.
- [JavaScript-Module in Blazor](https://learn.microsoft.com/aspnet/core/blazor/javascript-interoperability/call-javascript-from-dotnet?view=aspnetcore-10.0) —
  Einbindung über `import` und `IJSObjectReference`. Abgerufen 2026-12-30.
- [Blazor-Komponenten testen](https://learn.microsoft.com/aspnet/core/blazor/test?view=aspnetcore-10.0) — bUnit für
  Komponenten, Playwright für Verhalten im Browser. Abgerufen 2026-12-30.
- [bUnit](https://www.nuget.org/packages/bunit) 2.16.3 (MIT, net10.0) und
  [Microsoft.Playwright](https://www.nuget.org/packages/Microsoft.Playwright) 1.66.1 — aktuelle stabile Versionen.
  Abgerufen 2026-12-30.
- [Dauerhafter Speicher](https://web.dev/articles/persistent-storage) — Chrome löscht selten von selbst,
  dauerhafter Speicher ist anforderbar. Abgerufen 2026-12-30.
- [GitHub Pages Limits](https://docs.github.com/en/pages/getting-started-with-github-pages/github-pages-limits) —
  1 GB, etwa 100 GB Datenverkehr pro Monat. Abgerufen 2026-12-30.
- [Free Exercise DB](https://github.com/yuhonas/free-exercise-db) — Unlicense, 897 Übungen, keine doppelten
  Namen, 2 ohne Anleitung; JSON 1 MB, 1.746 Bilder mit 94 MB; Abruf aus dem Browser erlaubt
  (`Access-Control-Allow-Origin: *`). Gemessen 2026-12-30.
- Annahme: GitHub Pages braucht im Gratis-Tarif ein öffentliches Repo. T-003 prüft das vor dem Einrichten.
- Annahme: Die Bilder werden von `raw.githubusercontent.com` mit festem Commit geladen; Abrufgrenzen sind
  nicht geprüft. T-022 kapselt die Adresse an einer Stelle, damit sie austauschbar bleibt.

## Stages

1. T-001 → T-002 — Gerüst, das im echten Browser offline startet
2. T-003 — App ist unter ihrer Adresse erreichbar und am Handy installierbar
3. T-004 → T-005 → T-006 → T-007 — Übungen suchen, Plan mit Trainingstagen anlegen
4. T-008 → T-009 → T-010 — Trainingstag antippen, Arbeitsblatt ausfüllen
5. T-011 → T-012 → T-013 — unterbrechen, beenden, verwerfen, Ersatz- und ungeplante Übungen; **ab
   hier ist ein echtes Training möglich**
6. T-014 → T-015 — Aktivitäten und Wochenstand
7. T-016 → T-017 — Sicherung und Wiederherstellung
8. T-018 → T-019 — vergangene Trainings korrigieren, löschen, nachtragen
9. T-020 → T-021 — Pläne verlängern, kopieren, löschen
10. T-022 → T-023 — Bilder offline, Doku-Abgleich, letzte Prüfungen

No parallel stage: Fast alle Schritte erweitern dieselben Dateien (Datenmodell, Startseite,
Navigation) oder brauchen das Ergebnis des vorigen; das Kriterium „keine gemeinsame Datei“ ist nicht erfüllt.

## Ausnahme zur Arbeitsweise

2026-12-31: Der Projekteigner lässt T-010 bis T-023 ohne Rückfragen umsetzen und prüft am Ende. Die
Bestätigung der Tests (TDD-Vorgabe) ist damit für diesen Lauf ausgesetzt. Commit, Push, neue Pakete
und Datenmigrationen bleiben zustimmungspflichtig.

## Steps

### T-001 — Solution mit Projekten und Quality Gates anlegen

- **Covers:** AC-020 (Grundlage)
- **Do:** Solution und die fünf Projekte aus *Approach* anlegen, Beispielseiten der Vorlage entfernen,
  Nullable und Warnungen als Fehler zentral in `Directory.Build.props`, Zeilenenden und `*.js binary` in
  `.gitattributes`. Pakete bUnit und Microsoft.Playwright nur in den Testprojekten; die Installation vorher
  bestätigen lassen (Ask-first). Architektur-Snapshot in `AGENTS.md` auf genau diese Einträge setzen:
  - entrypoints: `src/FitnessTracker.App/Program.cs` (Blazor-WebAssembly-PWA)
  - modules: `src/FitnessTracker.App` (UI), `src/FitnessTracker.Domain` (Modelle und Regeln),
    `src/FitnessTracker.Storage` (Speicherschnittstelle, IndexedDB); „planned: Sync“ bleibt
  - boundaries: unverändert
- **Verify:** `dotnet format --verify-no-changes; dotnet build -warnaserror; dotnet test` mit je einem
  Starttest für Domain und App
- [x] **Verified (T-001):** 2026-12-30 · rot: `Home_shows_the_app_name` (kein `h1` gefunden) · grün: `dotnet build -warnaserror` 0 Warnungen, 0 Fehler; `dotnet format --verify-no-changes` ohne Befund; `dotnet test` 2 von 2 bestanden · Gegenprobe: `Domain_references_only_the_base_class_library` wird bei einer ASP.NET-Abhängigkeit in Domain rot
- **Notes:** `coverlet.collector` aus der xUnit-Vorlage entfernt. `FitnessTracker.BrowserTests` enthält noch keinen Test, der erste kommt mit T-002. `manifest.webmanifest` trägt noch den Vorlagennamen `FitnessTracker.App`, T-002 ersetzt ihn.

### T-002 — App startet offline im echten Browser

- **Covers:** AC-020
- **Do:** Deutsche App-Hülle mit Navigation und Manifest. Browsertest, der die App veröffentlicht, lokal
  ausliefert, einmal lädt, das Netz abschaltet und neu lädt. Dauerhaften Speicher beim Start anfordern.
- **Verify:** `dotnet test tests/FitnessTracker.BrowserTests --filter "FullyQualifiedName~AC020"`
- [x] **Verified (T-002):** 2026-12-30 · rot: `AC020_app_requests_persistent_storage_on_start` (0 statt 1 Aufruf), `AC020_app_installs_under_its_own_name` („FitnessTracker.App“) · sofort grün: `AC020_app_starts_without_network_after_first_load` (Blazor-Vorlage), Gegenprobe ohne Service Worker schlägt mit `ERR_CONNECTION_REFUSED` fehl · grün: Browsertests 3 von 3, `dotnet test` gesamt 5 von 5, Build 0 Warnungen, Format ohne Befund
- **Notes:** Die Prüfung deutscher Zahlen- und Datumsformate ist mit Zustimmung des Projekteigners nach T-006 verschoben, weil die App noch keine anzeigt. Browsertests veröffentlichen die App selbst (etwa 20 bis 40 Sekunden).

### T-003 — Auf GitHub Pages veröffentlichen

- **Covers:** AC-020
- **Do:** GitHub-Workflow für Build, Tests (ohne Browsertests) und Veröffentlichung; `.nojekyll` und
  `404.html`. Basispfad **vor** `dotnet publish` in `index.html` und Service Worker setzen, damit die
  Prüfsummen im Offline-Manifest stimmen. Ask-first: Repo-Sichtbarkeit, Pages-Einstellung, Push.
- **Verify:** Workflow-Lauf grün (`gh run list` oder Actions-Seite); manual: Der Projekteigner öffnet und
  installiert die App am Handy und startet sie im Flugmodus, weil das Zielgerät nicht automatisiert
  erreichbar ist
- [x] **Verified (T-003):** 2026-12-31 · Workflow-Läufe 52844130452 und 52916731204 grün; alle 54 Offline-Dateien passen zu ihren Prüfsummen; manuell: Projekteigner bestätigt den Start am Handy mit und ohne WLAN
- **Notes:** Der Basispfad `/FitnessTracker/` steht mit Zustimmung des Projekteigners fest in `index.html`, `service-worker.published.js` und `launchSettings.json`, statt beim Veröffentlichen ersetzt zu werden; so prüfen die Browsertests die ausgelieferte Fassung. `404.html` entsteht im Workflow als Kopie von `index.html`. `.nojekyll` ist nicht nötig: `_framework` ist live abrufbar.

### T-004 — Eigene Übungen dauerhaft speichern

- **Covers:** AC-009, AC-038
- **Do:** Speicherschnittstelle und IndexedDB-Modul, Modell für Übung und Zählweise, Seite „Übungen“ mit
  Anlegen und Namensprüfung (R12, R13).
- **Verify:** `dotnet test --filter "FullyQualifiedName~AC009|FullyQualifiedName~AC038"`, darunter ein
  Browsertest, der nach Neuladen die gespeicherte Übung findet
- [x] **Verified (T-004):** 2026-12-30 · rot: 15 Regel- und Seitentests (`Not implemented`, Eingabefeld fehlt) und der Browsertest (Link „Übungen“ fehlt) · grün: `dotnet test` 22 von 22 (17 Regeln und Oberfläche, 5 Browser), Build 0 Warnungen, Format ohne Befund
- **Notes:** Begonnen, während T-003 auf GitHub wartet (Störung bei Actions). Umbenennen gibt es bisher nur als Regel in `ExerciseLibrary.Rename`, die Bedienung folgt in T-005. Die Suche umfasst nur eigene Übungen. Leere Namen (AC-039) sind hier schon geprüft.

### T-005 — Übungskatalog durchsuchen und überschreiben

- **Covers:** AC-007, AC-008, AC-037
- **Do:** Katalog-JSON mit der App ausliefern, Suche über Originalnamen und eigenen Namen,
  Übungsdetails mit überschreibbarem Namen und Text und Umstellung auf Sekunden.
- **Verify:** `dotnet test --filter "FullyQualifiedName~AC007|FullyQualifiedName~AC008|FullyQualifiedName~AC037"`
- [x] **Verified (T-005):** 2026-12-31 · rot: 14 neue Tests · grün: `dotnet test` 36 von 36 (29 Regeln und Oberfläche, 7 Browser), Build 0 Warnungen, Format ohne Befund
- **Notes:** Katalog aus Free Exercise DB, Commit `a304abf2afcf2d2e89db658431f2a1ae52b5ebf1`, gekürzt auf Id, Name und Anleitung (661 KB). Bildpfade fehlen bewusst: Sie lauten immer `<Id>/<Nummer>.jpg` (für T-022). Die Übungsseite zeigt das Formular erst nach dem Laden, damit frühes Speichern keine Daten überschreibt.

### T-006 — Plan mit Zeitraum, Zielen und Trainingstagen anlegen

- **Covers:** AC-001, AC-002, AC-003
- **Do:** Modell für Plan, Trainingstag und Wochenziele, Prüfung nach R1, Planeditor für Kopfdaten und
  sortierbare Trainingstage. Browsertest für deutsche Datums- und Zahlenformate (aus T-002).
- **Verify:** `dotnet test --filter "FullyQualifiedName~AC001|FullyQualifiedName~AC002|FullyQualifiedName~AC003"`
- [x] **Verified (T-006):** 2026-12-31 · rot: 29 neue Testfälle (`Not implemented`, Eingabefelder und Link „Pläne“ fehlen) · sofort grün: ältere gespeicherte Daten bleiben lesbar · grün: `dotnet test` 66 von 66 (56 Regeln und Oberfläche, 10 Browser), Build 0 Warnungen, Format ohne Befund
- **Notes:** Sprache fest auf `de-DE` in `Program.cs`, dazu nur die Sprachdatei `icudt_EFIGS.dat` ([Blazor-Globalisierung](https://learn.microsoft.com/aspnet/core/blazor/globalization-localization), abgerufen 2026-12-31). Wochenziel 0 ist erlaubt. Entfernen geht nur bei noch nicht gespeicherten Trainingstagen, gespeicherte folgen in T-021. Deutsche Dezimalzahlen prüft T-010, weil vorher keine angezeigt werden.

### T-007 — Übungen und Ersatzübungen zuordnen

- **Covers:** AC-001, AC-036, AC-037, AC-039
- **Do:** Im Planeditor Übungen je Trainingstag mit Sätzen, Wiederholungen oder Sekunden, Kommentar und
  optionaler Ersatzübung; Eindeutigkeit nach R10, Eingabeprüfung nach R12.
- **Verify:** `dotnet test --filter "FullyQualifiedName~AC001|FullyQualifiedName~AC036|FullyQualifiedName~AC037|FullyQualifiedName~AC039"`
- [x] **Verified (T-007):** 2026-12-31 · rot: 24 neue Testfälle (`Not implemented`, Bedienelemente fehlen) · sofort grün: Pläne ohne Übungen bleiben lesbar · grün: `dotnet test` 91 von 91 (80 Regeln und Oberfläche, 11 Browser), Build 0 Warnungen, Format ohne Befund
- **Notes:** Startwerte im Plan sind 3 × 10 Wiederholungen oder 3 × 30 Sekunden wie in R14. Übungen stehen in der Reihenfolge des Hinzufügens, Umsortieren ist nicht verlangt. Die Eingabefelder der Übungen gehören zu einem leeren zweiten Formular, damit die Eingabetaste am Handy nicht den ganzen Plan speichert. `PositiveNumber` ist für AC-039 in T-010 wiederverwendbar.

### T-008 — Startseite mit Trainingstagen und Planstatus

- **Covers:** AC-010, AC-031, AC-032, AC-033
- **Do:** Hervorhebung nach R3 und R9, Kennzeichnung leerer Tage, Hinweise ohne aktiven Plan, Sperre des
  Gym-Starts ohne aktiven Plan.
- **Verify:** `dotnet test --filter "FullyQualifiedName~AC010|FullyQualifiedName~AC031|FullyQualifiedName~AC032|FullyQualifiedName~AC033"`
- [x] **Verified (T-008):** 2026-12-31 · rot: 24 neue Testfälle (`Not implemented`, Anzeige fehlt) · grün: `dotnet test` 115 von 115 (103 Regeln und Oberfläche, 12 Browser), Build 0 Warnungen, Format ohne Befund
- **Notes:** Ist der nach R3 folgende Tag leer, bleibt er hervorgehoben und als leer gekennzeichnet. `FinishedTraining` (Plan, Tag, Datum; Reihenfolge der Liste = Reihenfolge der Eingabe) ist das Minimum für R3 und R9, T-009 und T-012 bauen darauf auf. Die Startsperre steht als Regel in `TrainingPlans.CanStart`, der Start-Knopf folgt in T-009. „Kein aktiver Plan“ nach dem letzten Plan ist vorläufig bis T-020. Das heutige Datum wird beim Öffnen der Startseite ermittelt; bleibt sie über Mitternacht offen, aktualisiert sie sich nicht von selbst.

### T-009 — Training mit Vorbelegung starten

- **Covers:** AC-004, AC-011, AC-017, AC-029
- **Do:** Modell für Training und Satz, Start per Tipp, Vorbelegung nach R5 und R6 als Kopie der Planwerte,
  damit Planänderungen Protokolle nicht berühren; nur ein laufendes Training.
- **Verify:** `dotnet test --filter "FullyQualifiedName~AC004|FullyQualifiedName~AC011|FullyQualifiedName~AC017|FullyQualifiedName~AC029"`
- [x] **Verified (T-009):** 2026-12-31 · rot: 21 neue Testfälle (`Not implemented`, Start-Knopf und Trainingsseite fehlen) · grün: `dotnet test` 136 von 136 (123 Regeln und Oberfläche, 13 Browser), Build 0 Warnungen, Format ohne Befund
- **Notes:** Nicht vor T-012 veröffentlichen: Ein gestartetes Training lässt sich bis dahin weder beenden noch verwerfen und blockiert die Startseite. Das laufende Training liegt vorerst in `AppData.RunningTraining` im selben JSON-Dokument; die im Ansatz geplante Trennung in zwei Dokumente entscheidet T-011. Name und Zählweise werden ins Training kopiert (AC-034). Das Zeilenformat nach §8 steht schon in `TrainingTexts.RowText`; es zeigt höchstens zwei Nachkommastellen, T-010 legt die Eingabegrenze fest.

### T-010 — Arbeitsblatt ausfüllen

- **Covers:** AC-012, AC-013, AC-014, AC-039, AC-040
- **Do:** Eine Zeile je Übung mit großen Tasten für Sätze, Gewichten je Satz und „Erledigt“; Detailansicht
  für Wiederholungen oder Sekunden je Satz, Kommentar und Beschreibung; Zeilenformat nach §8.
- **Verify:** `dotnet test --filter "FullyQualifiedName~AC012|FullyQualifiedName~AC013|FullyQualifiedName~AC014|FullyQualifiedName~AC039|FullyQualifiedName~AC040"`
- [x] **Verified (T-010):** 2026-12-31 · rot: 26 Testfälle (`Not implemented`, Bedienelemente fehlen) · grün: `dotnet test` 163 von 163 (149 Regeln und Oberfläche, 14 Browser), Build 0 Warnungen, Format ohne Befund
- **Notes:** Testbestätigung per Ausnahme übersprungen. Die Zeile ist die Komponente `WorksheetRow`; T-018 verwendet sie wieder. Gewichte dürfen beliebig viele Nachkommastellen haben, die Zeile zeigt höchstens drei.

### T-011 — Training unterbrechungssicher speichern

- **Covers:** AC-016, AC-017, AC-020, AC-044
- **Do:** Jede Eingabe sofort speichern, laufendes Training nach dem Öffnen fortsetzen, Meldung mit
  „Erneut versuchen“ bei Fehlern. Browsertest offline: Seite mitten im Training schließen und neu öffnen.
- **Verify:** `dotnet test --filter "FullyQualifiedName~AC016|FullyQualifiedName~AC017|FullyQualifiedName~AC020|FullyQualifiedName~AC044"`
- [x] **Verified (T-011):** 2026-12-31 · rot: `AC044_*` (keine Meldung, kein „Erneut versuchen“) · sofort grün: `AC016_*` (seit T-010) · grün: `dotnet test` 179 von 179, Build 0 Warnungen, Format ohne Befund
- **Notes:** Abweichung: Alles bleibt in einem JSON-Dokument, das laufende Training wird nicht in ein zweites ausgelagert. So entfällt eine Datenmigration, und das Einlesen einer Sicherung bleibt von selbst unteilbar.

### T-012 — Training beenden oder verwerfen

- **Covers:** AC-010, AC-018, AC-045, AC-046
- **Do:** Beenden mit Kennzeichnung nicht erledigter Übungen, leere Trainings nicht speichern, Verwerfen mit
  Rückfrage bei erledigten Übungen.
- **Verify:** `dotnet test --filter "FullyQualifiedName~AC010|FullyQualifiedName~AC018|FullyQualifiedName~AC045|FullyQualifiedName~AC046"`
- [x] **Verified (T-012):** 2026-12-31 · rot: `AC018_*`, `AC045_*`, `AC046_*`, `AC010_*` · grün: `dotnet test` 179 von 179, Build 0 Warnungen, Format ohne Befund
- **Notes:** Rückfragen sind Teil der Seite (`ConfirmButton`), kein Browserdialog.

### T-013 — Ersatzübung und ungeplante Übung im Training

- **Covers:** AC-015, AC-041, AC-042, AC-043
- **Do:** Wechsel zur Ersatzübung, Sperre bei erledigter Übung, Übung aus dem Katalog hinzufügen mit
  Vorbelegung nach R14 und Eindeutigkeit nach R10.
- **Verify:** `dotnet test --filter "FullyQualifiedName~AC015|FullyQualifiedName~AC041|FullyQualifiedName~AC042|FullyQualifiedName~AC043"`;
  manual: Der Projekteigner bedient ein Training am Handy mit einer Hand, weil Bedienbarkeit nicht automatisch prüfbar ist
- [ ] **Verified (T-013):** —
- **Notes:** Automatischer Teil grün (2026-12-31, `dotnet test` 179 von 179, `AC015_*`, `AC041_*`, `AC042_*`, `AC043_*` vorher rot). Offen: Handprüfung durch den Projekteigner, darum noch nicht abgehakt. Ersatzübung und Vorbelegung werden beim Start festgehalten, beim Wechsel bleiben eingegebene Werte je Variante erhalten.

### T-014 — Aktivitäten abhaken und Wochenstand anzeigen

- **Covers:** AC-020, AC-021, AC-022, AC-023, AC-024, AC-033
- **Do:** Vorgegebene Aktivitätsarten, Eintrag mit einem Tipp oder früherem Datum, Löschen; Wochenstand nach
  R2, R8 und R11 auf der Startseite, ohne aktiven Plan ohne Ziele.
- **Verify:** `dotnet test --filter "FullyQualifiedName~AC020|FullyQualifiedName~AC021|FullyQualifiedName~AC022|FullyQualifiedName~AC023|FullyQualifiedName~AC024|FullyQualifiedName~AC033"`
- [x] **Verified (T-014):** 2026-12-31 · rot: `AC021_*`, `AC022_*`, `AC024_*`, `AC033_*` · grün: `dotnet test` 188 von 188 (173 Regeln und Oberfläche, 15 Browser), Build 0 Warnungen, Format ohne Befund
- **Notes:** Löschen eines Eintrags auf der Seite „Aktivitäten“ ohne Rückfrage, die Spec verlangt keine. Ein Datum in der Zukunft wird abgelehnt. F12 offen: „Mobilität“ und „Dehnung/Mobilität“ gelten als dieselbe Art.

### T-015 — Eigene Aktivitätsarten mit Wochenziel

- **Covers:** AC-022, AC-051
- **Do:** Aktivitätsart mit Namen anlegen, in Auswahl, Planeditor und Wochenstand aufnehmen.
- **Verify:** `dotnet test --filter "FullyQualifiedName~AC022|FullyQualifiedName~AC051"`
- [x] **Verified (T-015):** 2026-12-31 · rot: `AC051_*` · grün: `dotnet test` 188 von 188, Build 0 Warnungen, Format ohne Befund
- **Notes:** Wochenziele gibt es auch für Laufen, MTB und Skifahren, leer bedeutet ohne Ziel. Namen eigener Arten müssen neu sein.

### T-016 — Sicherung exportieren und daran erinnern

- **Covers:** AC-025, AC-028
- **Do:** JSON-Datei mit Formatversion, Erstellungsdatum und allen Daten einschließlich laufendem Training
  als Download; Erinnerung auf der Startseite nach mehr als 7 Tagen.
- **Verify:** `dotnet test --filter "FullyQualifiedName~AC025|FullyQualifiedName~AC028"`
- [x] **Verified (T-016):** 2026-12-31 · rot: `AC025_*`, `AC028_*` · grün: `dotnet test` 208 von 208 (192 Regeln und Oberfläche, 16 Browser), Build 0 Warnungen, Format ohne Befund
- **Notes:** Der Download läuft über `IFileDownload` in Storage, damit die Oberfläche keine Browser-APIs direkt nutzt.

### T-017 — Sicherung prüfen und einlesen

- **Covers:** AC-026, AC-027, AC-052, AC-053
- **Do:** Datei vollständig prüfen (Pflichtangaben, Verweise, Formatversion), Rückfrage mit Vergleich und
  Warnungen, dann alles in einer Transaktion ersetzen. Browsertest: Export aus einem Browserprofil, Einlesen in ein leeres.
- **Verify:** `dotnet test --filter "FullyQualifiedName~AC026|FullyQualifiedName~AC027|FullyQualifiedName~AC052|FullyQualifiedName~AC053"`
- [x] **Verified (T-017):** 2026-12-31 · rot: `AC026_*`, `AC027_*`, `AC052_*`, `AC053_*` · grün: `dotnet test` 208 von 208, Build 0 Warnungen, Format ohne Befund; Browsertest Export in ein leeres Profil
- **Notes:** Annahme: „Letzter Eintrag“ ist das späteste Datum von Trainings und Aktivitäten. Verweise von Protokollen auf gelöschte Pläne oder Übungen gelten nicht als fehlerhaft, weil AC-034 sie erlaubt. Die Browsertests brechen unter Last gelegentlich an der Zeitgrenze ab und laufen bei Wiederholung durch.

### T-018 — Vergangene Trainings ansehen, korrigieren, löschen

- **Covers:** AC-019, AC-048, AC-049
- **Do:** Liste mit dem neuesten zuerst, Detailansicht auf Basis des Arbeitsblatts mit festem Datum und festen
  Übungen, Löschen nach Rückfrage.
- **Verify:** `dotnet test --filter "FullyQualifiedName~AC019|FullyQualifiedName~AC048|FullyQualifiedName~AC049"`
- [x] **Verified (T-018):** 2026-12-31 · rot: `AC019_*`, `AC048_*`, `AC049_*` · grün: `dotnet test` 199 Regeln und Oberfläche, Build 0 Warnungen, Format ohne Befund; Browsertests gesammelt in T-023
- **Notes:** —

### T-019 — Gym-Training nachtragen

- **Covers:** AC-050, AC-054
- **Do:** Früheres Datum wählen, Trainingstage des damals gültigen Plans anbieten, Vorbelegung und Ablehnung
  nach R15.
- **Verify:** `dotnet test --filter "FullyQualifiedName~AC050|FullyQualifiedName~AC054"`
- [x] **Verified (T-019):** 2027-01-01 · rot: `AC050_*`, `AC054_*`, `AC017_*` · grün: `dotnet test` 199 Regeln und Oberfläche, Build 0 Warnungen, Format ohne Befund; Browsertests gesammelt in T-023
- **Notes:** Nachtragen nur für Tage vor heute. Vorbelegt wird nur aus Trainings mit früherem Datum, auch für ungeplant hinzugefügte Übungen.

### T-020 — Plan verlängern und als Vorlage kopieren

- **Covers:** AC-005, AC-006, AC-030
- **Do:** Hinweis auf den zuletzt abgelaufenen Plan, neues Enddatum am selben Plan, Kopie einschließlich
  Ersatzübungen mit neuem Zeitraum.
- **Verify:** `dotnet test --filter "FullyQualifiedName~AC005|FullyQualifiedName~AC006|FullyQualifiedName~AC030"`
- [x] **Verified (T-020):** 2027-01-01 · rot: `AC005_*`, `AC006_*`, `AC030_*` · grün: `dotnet test` 209 Regeln und Oberfläche, Build 0 Warnungen, Format ohne Befund; Browsertests gesammelt in T-023
- **Notes:** Verlängern und Kopieren sind eigene Seiten, erreichbar über den Hinweis auf der Startseite.

### T-021 — Pläne, Trainingstage und eigene Übungen löschen

- **Covers:** AC-034, AC-035
- **Do:** Löschen nach Rückfrage, Ablehnung bei Übungen in Plänen; Protokolle zeigen gespeicherte Namen.
- **Verify:** `dotnet test --filter "FullyQualifiedName~AC034|FullyQualifiedName~AC035"`
- [x] **Verified (T-021):** 2027-01-01 · rot: `AC034_*`, `AC035_*` · grün: `dotnet test` 209 Regeln und Oberfläche, Build 0 Warnungen, Format ohne Befund; Browsertests gesammelt in T-023
- **Notes:** Plan und gespeicherter Trainingstag werden nach der Rückfrage sofort gelöscht, ohne „Speichern“. Der letzte Trainingstag eines Plans lässt sich nur mit dem Plan löschen.

### T-022 — Bilder anzeigen und offline halten

- **Covers:** AC-014, AC-047
- **Do:** Katalogbilder bei der Beschreibung anzeigen; beim Übernehmen in einen Plan lokal speichern, auch für
  Ersatzübungen; früher angelegte Pläne beim nächsten Start mit Netz nachladen. Offline ohne Bild nur Text.
- **Verify:** `dotnet test --filter "FullyQualifiedName~AC014|FullyQualifiedName~AC047"`, AC-047 im Browser ohne Netz
- [x] **Verified (T-022):** 2027-01-01 · rot: nur als Kompilierfehler der Platzhalter, ersatzweise Gegenprobe: ohne den Bild-Cache im Service Worker scheitert `AC047_*` im Browser (`naturalWidth` 0) · grün: `dotnet test` 231 von 231 (214 Regeln und Oberfläche, 17 Browser), Build 0 Warnungen, Format ohne Befund
- **Notes:** Die Bilder speichert ein Aufsatz auf dem Speicher (`ImageKeepingDataStore`) nach jedem Speichern eines Plans und beim App-Start. Je Übung werden `0.jpg` und `1.jpg` angefragt, fehlende werden ausgeblendet. Browsertests sperren den Bilderserver.

### T-023 — Doku abgleichen und alle Prüfungen ausführen

- **Covers:** AC-001 bis AC-054
- **Do:** `README.md`, `techContext.md` (Build, Test, Veröffentlichung), `systemPatterns.md` und
  `activeContext.md` abgleichen; der Architektur-Snapshot enthält genau die Einträge aus T-001.
- **Verify:** `dotnet format --verify-no-changes; dotnet build -warnaserror; dotnet test`; manual: Abnahme laut Spec §9
  durch den Projekteigner am Handy, weil die Spec ihn als Prüfer nennt
- [ ] **Verified (T-023):** —
- **Notes:** Automatischer Teil grün (2027-01-01): `dotnet format --verify-no-changes` ohne Befund, `dotnet build -warnaserror` 0 Warnungen, `dotnet test` 234 von 234 (216 Regeln und Oberfläche, 18 Browser). Ergänzt: Lesbarkeit der veröffentlichten Datenform, AC-020 für Aktivitäten, Suche und Beschreibung, AC-037 für Training und Protokoll, Zeilenlayout auf schmalen Bildschirmen. `README.md` beschreibt die FeatherSpec-Vorlage und blieb unverändert. Offen: Abnahme durch den Projekteigner, darum nicht abgehakt.

## Traceability
