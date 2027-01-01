# Plan — Trainingstage und Übungsverlauf

**Spec:** [0002-trainingstage-und-uebungsverlauf.md](0002-trainingstage-und-uebungsverlauf.md)
**Status:** In Progress
**Last updated:** 2027-01-01
**Current step:** T-008 (Abnahme)

## Approach

Zuerst entsteht die Auswertung des Verlaufs, weil sie nichts Bestehendes ändert. Dann wird der
Trainingstag vom Plan gelöst (der Plan hält nur noch Verweise), direkt danach der Umgang mit alten
Daten. Erst darauf bauen die Masken auf. Verlauf, Hinweis und Gesamtgewicht werden aus den beendeten
Trainings abgeleitet und nicht gespeichert. Kein neues Paket.

Berührte Memory-Bank-Dateien: `systemPatterns.md`, `techContext.md`, `activeContext.md`.

**Quality gates:** `dotnet format --verify-no-changes` · `dotnet build -warnaserror` · `dotnet test`

**Ausnahme auf Wunsch des Projekteigners (2027-01-01, „ohne nachfrage alle aktivitäten umsetzen“):** Die
Testbestätigung nach jedem neuen Test und die Stopps nach jedem Schritt entfallen für diesen Plan. Die
Umsetzung beginnt vor der Abnahme von Spec 0001; er prüft am Ende beides. Tests laufen weiterhin zuerst rot.

## Research

- Überblick: `TrainingPlan.Days` nutzen Startseite, Planeditor, Nachtragen, Kopieren, `AppData`,
  `DataCheck` und `ImageKeepingDataStore`. `TrainingExercise.Comment` nutzen Training und Protokoll.
- Alle Daten liegen in einem JSON-Dokument (`IndexedDbAppDataStore`), Schreiben ersetzt es als Ganzes.
  Das Entfernen alter Daten ist damit unteilbar. Alt ist ein Dokument ohne `trainingDays`.
- `DataCheck` prüft Pläne beim Einlesen; abgelaufene Pläne ohne Trainingstag (AC-108) müssen zulässig sein.
- Keine externen Fakten nötig, keine Websuche.
- Annahmen: A-001, A-005, A-007, A-008 der Spec.

## Stages

1. T-001 → T-002 → T-003 — Datenmodell, Trainingstage, Pläne, alte Daten
2. T-004 → T-005 → T-006 — Ansicht mit Start, Anmerkung im Training, Übungsmaske
3. T-007 → T-008 — Bilder, schmale Bildschirme, Doku und alle Prüfungen
4. T-009 — Bereich für Wiederholungen (Ergänzung vom 2027-01-01)

No parallel stage: Alle Schritte berühren `AppData` oder dieselben Seiten.

## Steps

### T-001 — Verlauf, Hinweis und Gesamtgewicht auswerten

- **Covers:** AC-125, AC-126 (Regeln R104 bis R107)
- **Do:** `TrainingHistory` um Einheiten und letzte Anmerkung erweitern, `TrainingExercise` um Gesamtgewicht.
- **Verify:** `dotnet test tests/FitnessTracker.Tests --filter ExerciseHistoryTests`
- [x] **Verified (T-001):** 2027-01-01 · rot: `ExerciseHistoryTests` (`Not implemented`) · grün: `dotnet test tests/FitnessTracker.Tests` 255 von 255, Build 0 Warnungen, Format ohne Befund
- **Notes:** —

### T-002 — Trainingstage eigenständig anlegen und Plänen zuweisen

- **Covers:** AC-101 bis AC-109, AC-115 bis AC-119
- **Do:** `TrainingDays` in der Domain, `TrainingPlan` mit Verweisen; Liste und Editor für Trainingstage,
  Planeditor mit Zuweisung, Startseite, Nachtragen und Kopieren anpassen; Standardkommentar entfernen.
- **Verify:** `dotnet test tests/FitnessTracker.Tests`
- [x] **Verified (T-002):** 2027-01-01 · rot: `TrainingDayEditorTests`, `PlanPagesTests`, `PlanMaintenanceTests` (`Not implemented`, Bedienelemente fehlen) · grün: `dotnet test tests/FitnessTracker.Tests` 255 von 255, Build 0 Warnungen, Format ohne Befund
- **Notes:** Größer als ein üblicher Schritt, weil das Modell nur als Ganzes kompiliert. Die reinen Domain-Regeltests waren nur als Kompilierfehler rot, weil die Regeln vor dem ersten Lauf standen.

### T-003 — Alte Daten entfernen, Sicherung im neuen Format

- **Covers:** AC-128, AC-129, AC-130, AC-135, AC-136, AC-137
- **Do:** Laden erkennt alte Dokumente und ersetzt sie; Hinweis auf der Startseite; Formatversion 2.
- **Verify:** `dotnet test tests/FitnessTracker.Tests --filter "OldDataTests|BackupTests"`
- [x] **Verified (T-003):** 2027-01-01 · rot: `OldDataTests` (AC-128, AC-135 bis AC-137), `BackupTests` (AC-129) · grün: `dotnet test tests/FitnessTracker.Tests` 255 von 255, Build 0 Warnungen, Format ohne Befund; Datenwechsel zusätzlich im echten Browser
- **Notes:** —

### T-004 — Trainingstag-Ansicht mit letzten Einheiten und Start

- **Covers:** AC-110 bis AC-114
- **Do:** Ansicht mit Hinweis, Einheiten, Startknopf und Grund der Sperre; Startseite verlinkt darauf.
- **Verify:** `dotnet test tests/FitnessTracker.Tests --filter TrainingDayPageTests`
- [x] **Verified (T-004):** 2027-01-01 · rot: `TrainingDayPageTests` (`Not implemented`) · grün: `dotnet test tests/FitnessTracker.Tests` 255 von 255, Build 0 Warnungen, Format ohne Befund
- **Notes:** —

### T-005 — Anmerkung, Hinweis und letzte Einheiten im Training

- **Covers:** AC-120 bis AC-124, AC-126, AC-127, AC-133, AC-134
- **Do:** Arbeitsblattzeile erweitern, Anmerkung der nicht gewählten Übung behalten, Warnung beim Beenden.
- **Verify:** `dotnet test tests/FitnessTracker.Tests --filter TrainingNoteTests`
- [x] **Verified (T-005):** 2027-01-01 · rot: `TrainingNoteTests` (Anzeige und Rückfrage fehlen) · grün: `dotnet test tests/FitnessTracker.Tests` 255 von 255, Build 0 Warnungen, Format ohne Befund
- **Notes:** —

### T-006 — Übungsmaske mit Verlauf

- **Covers:** AC-109, AC-111, AC-125, AC-126, AC-127
- **Do:** Hinweis und Verlauf zuerst, Bilder am Ende, Bearbeiten und Löschen hinter einem Knopf.
- **Verify:** `dotnet test tests/FitnessTracker.Tests --filter "ExerciseDetailsPageTests|ExerciseHistoryPageTests"`
- [x] **Verified (T-006):** 2027-01-01 · rot: `ExerciseDetailsPageTests`, `ExerciseHistoryPageTests` (Knopf und Verlauf fehlen) · grün: `dotnet test tests/FitnessTracker.Tests` 255 von 255, Build 0 Warnungen, Format ohne Befund
- **Notes:** —

### T-007 — Bilder der Trainingstage offline, 360 Pixel Breite

- **Covers:** AC-131, AC-132, AC-138, AC-139
- **Do:** Bilder aus Trainingstagen ableiten; Browsertests an den neuen Ablauf anpassen und ergänzen.
- **Verify:** `dotnet test tests/FitnessTracker.BrowserTests`
- [x] **Verified (T-007):** 2027-01-01 · `dotnet test tests/FitnessTracker.BrowserTests` 21 von 21; AC-131, AC-132 und AC-128 im Browser waren sofort grün, weil die Umsetzung schon stand
- **Notes:** —

### T-008 — Doku abgleichen und alle Prüfungen ausführen

- **Covers:** AC-101 bis AC-139
- **Do:** Memory Bank abgleichen. Architektur-Snapshot: keine Änderung, weil kein Modul hinzukommt.
- **Verify:** alle Quality Gates; manual: Abnahme laut Spec §9 durch den Projekteigner am Handy, weil die
  Spec sein Urteil über die Masken verlangt
- [ ] **Verified (T-008):** Teil „alle Prüfungen“ erledigt: 276 von 276 Tests, Build 0 Warnungen, Format ohne Befund (2027-01-01). Offen: Abnahme am Handy durch den Projekteigner
- **Notes:** —

### T-009 — Bereich für Wiederholungen und Vorbelegung vom letzten Mal

- **Covers:** AC-140 bis AC-144 (Regel R111)
- **Do:** obere Grenze am `ExerciseTarget`, Bereich an der `TrainingExercise`, Editor, Anzeige im Training.
- **Verify:** alle Quality Gates
- [x] **Verified (T-009):** 2027-01-01 · rot: 10 Tests (AC-140 bis AC-144) · grün: 302 Unit- und 24 Browsertests, Build 0 Warnungen, Format ohne Befund
- **Notes:** Der rote Lauf von AC-144 lag an einem Fehler im Test, nicht an fehlendem Verhalten.

## Traceability

| Acceptance criterion | Steps | Code / files | Test | State |
| --- | --- | --- | --- | --- |
| AC-101 bis AC-109 | T-002, T-006 | `Plans/TrainingDays.cs`, `TrainingDayEditorPage`, `TrainingDaysPage`, `AppData.cs` | `TrainingDayTests`, `TrainingDayEditorTests`, `PlanMaintenanceTests` | proven |
| AC-110 bis AC-114 | T-004 | `TrainingDayPage`, `UnitList`, `HintLine`, `Home` | `TrainingDayPageTests` | proven |
| AC-115 bis AC-119 | T-002 | `PlanEditorPage`, `CopyPlanPage`, `TrainingPlan.cs` | `PlanPagesTests`, `TrainingPlansTests`, `PlanMaintenanceTests` | proven |
| AC-120 bis AC-124, AC-133, AC-134 | T-005 | `WorksheetRow`, `TrainingPage`, `AppData.cs` (`FinishTraining`) | `TrainingNoteTests` | proven |
| AC-125 bis AC-127 | T-001, T-005, T-006 | `TrainingHistory.cs`, `ExerciseDetailsPage` | `ExerciseHistoryTests`, `ExerciseHistoryPageTests`, `TrainingNoteTests` | proven |
| AC-128 bis AC-130, AC-135 bis AC-137 | T-003 | `OldData.cs`, `IndexedDbAppDataStore.cs`, `BackupFile.cs`, `BackupPage`, `Home` | `OldDataTests`, `BackupTests`, `HomePageTests`, Browser `TrainingDayTests` | proven |
| AC-131, AC-132, AC-138, AC-139 | T-007 | `ImageKeepingDataStore.cs`, `app.css` | Browser `TrainingDayTests` und `ImageTests`, `ImageTests` | proven |
| AC-140 bis AC-144 | T-009 | `TrainingDay.cs`, `TrainingDays.cs`, `RunningTraining.cs`, `TrainingExercise.cs`, `PlannedExercises`, `WorksheetRow`, `PlanTexts.cs` | `TrainingDayEditorTests`, `StartTrainingTests`, `WorksheetPageTests`, `BackupTests`, Browser `TrainingDayTests` | proven |

## Session handoff

- **Done so far:** T-001 bis T-007, T-009, Doku und alle Prüfungen aus T-008
- **Next action:** Abnahme durch den Projekteigner, danach `/sdd-compile` in einer neuen Sitzung
- **Open decisions:** A-007 bis A-009 der Spec bestätigen
- **Baseline:** 256fc89
- **Environment:** `dotnet run` mit `--pathbase=/…` nur aus PowerShell; Git Bash wandelt den Pfad um.
