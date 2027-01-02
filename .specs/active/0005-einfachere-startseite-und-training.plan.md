# Plan — Einfachere Startseite und direktere Eingabe im Training

**Spec:** [0005-einfachere-startseite-und-training.md](0005-einfachere-startseite-und-training.md)
**Status:** In Progress
**Last updated:** 2027-01-02
**Current step:** T-005, nur die Abnahme am Handy ist offen

## Approach

Zuerst kommt die einzige Datenänderung (geleerte Hinweise), dann die Trainingszeile, der Trainingstag und die
Startseite. Aufklappbare Teile sind `<details>`-Elemente: ohne eigenen Zustand und mit Tastatur bedienbar.
Kein neues Paket.

Berührte Memory-Bank-Dateien: `systemPatterns.md`, `activeContext.md`.

**Quality gates:** `dotnet format --verify-no-changes` · `dotnet build -warnaserror` · `dotnet test`

**Ausnahme auf Wunsch des Projekteigners (2027-01-02, „ja, passt so, alle vier Punkte direkt umsetzen“):**
Plan-Freigabe, Testbestätigung und Stopps nach jedem Schritt entfallen. Tests laufen weiterhin zuerst rot.

## Research

- Überblick: `WorksheetRow` dient Training und Protokoll, `UnitList` zusätzlich der Übungsseite (dort bleiben fünf
  Einheiten). Die strenge Prüfung beim Einlesen verlangt jede nicht-nullbare Eigenschaft; das neue Feld ist
  daher nullbar, damit ältere Sicherungen lesbar bleiben (AC-317).
- Keine externen Fakten nötig.

## Stages

1. T-001 → T-002 → T-003 — Hinweise leeren, Training, Trainingstag
2. T-004 → T-005 — Startseite, Browsertests und alle Prüfungen

No parallel stage: Die Schritte teilen `app.css`, `AppData` und Komponenten.

## Steps

### T-001 — Hinweise leeren

- **Covers:** AC-314, AC-317 (R301)
- **Do:** `AppData.ClearedHints`, `TrainingHistory` berücksichtigt sie.
- **Verify:** `dotnet test tests/FitnessTracker.Tests --filter "ClearedHintTests|BackupTests"`
- [x] **Verified (T-001):** 2027-01-02, GitHub Actions Lauf 53317148088 (e8716cc): Build, Format und alle Unit-Tests grün
- **Notes:** Gilt für T-001 bis T-004: Rot belegt am 2027-01-02 (17 Tests, „Not implemented“ oder fehlende Elemente).
  Smart App Control blockiert `FitnessTracker.Tests.dll` lokal; grün belegt über `.github/workflows/tests.yml`. Der erste
  Lauf fand in AC-302 ein fehlendes Leerzeichen vor der Anmerkung (`DayDetails`), behoben in e8716cc.

### T-002 — Gewicht und Wiederholungen je Satz direkt ändern

- **Covers:** AC-310 bis AC-316
- **Do:** `WorksheetRow`, `HintLine`, `UnitList`, `TrainingPage`.
- **Verify:** `dotnet test tests/FitnessTracker.Tests --filter "WorksheetPageTests|TrainingNoteTests"`
- [x] **Verified (T-002):** 2027-01-02, GitHub Actions Lauf 53317148088 (e8716cc): Build, Format und alle Unit-Tests grün
- **Notes:** —

### T-003 — Trainingstag als kompakte Liste

- **Covers:** AC-308, AC-309
- **Do:** `TrainingDayPage`.
- **Verify:** `dotnet test tests/FitnessTracker.Tests --filter TrainingDayPageTests`
- [x] **Verified (T-003):** 2027-01-02, GitHub Actions Lauf 53317148088 (e8716cc): Build, Format und alle Unit-Tests grün
- **Notes:** —

### T-004 — Startseite neu ordnen

- **Covers:** AC-301 bis AC-307
- **Do:** `Home`, `DayDetails`, `PlanCard`, `PastWeeks`, `WeekChart`, neu `ActivityEntry`.
- **Verify:** `dotnet test tests/FitnessTracker.Tests --filter "DashboardTests|HomePageTests"`
- [x] **Verified (T-004):** 2027-01-02, GitHub Actions Lauf 53317148088 (e8716cc): Build, Format und alle Unit-Tests grün
- **Notes:** —

### T-005 — Browsertests, Doku und alle Prüfungen

- **Covers:** AC-301 bis AC-318
- **Do:** Browsertests anpassen und ergänzen, Memory Bank abgleichen. Architektur-Snapshot unverändert.
- **Verify:** alle Quality Gates; manual: Abnahme laut Spec §9 durch den Projekteigner am Handy, weil die Spec
  sein Urteil verlangt
- [ ] **Verified (T-005):** —
- **Notes:** 2027-01-02: Build 0 Warnungen, Format ohne Befund. Browsertests 22 von 24 grün; rot waren ein
  abgeschnittenes Zahlenfeld bei 360 Pixel und ein veralteter Erwartungstext in `BackupTests`. Beides ist geändert,
  aber nicht erneut geprüft, weil danach auch `FitnessTracker.BrowserTests.dll` blockiert war. Ansicht bei
  360 Pixel an Bildern geprüft. Nachtrag 2027-01-02: Testbibliotheken weiter blockiert. Ersatzweise Trainingstag und
  Training per Playwright-Skript in Chrome gegen den Entwicklungsserver geprüft (18 von 18 Prüfungen; AC-308, AC-309,
  AC-310, AC-311, AC-313, AC-314, AC-318 ohne Startseite; zweistellige Zahlen). Ersetzt `dotnet test` nicht.
  Browsertests laufen seitdem auf GitHub (`tests.yml`, Job `browser`). Lauf 53320383769 fand bei 360 Pixel ein
  abgeschnittenes „100“ im Feld für Wiederholungen: Bootstrap überstimmte den Innenabstand; behoben in `app.css`.
  Lauf 53321025061: Derselbe Test lud neu, bevor der geleerte Hinweis gespeichert war; er wartet nun auf das Speichern.
  Lauf 53321724464: zwei andere Tests rot, vermutlich aus demselben Grund; alle drei warten nun über
  `StoredDocument.WaitUntilAsync`. Lauf 53322407103 (4d8823c): alle Quality Gates samt Browsertests grün. Offen bleibt die Abnahme.

## Traceability

| Acceptance criterion | Steps | Code / files | Test | State |
| --- | --- | --- | --- | --- |
| AC-301 bis AC-307 | T-004 | `Home`, `DayDetails`, `PlanCard`, `PastWeeks`, `ActivityEntry`, `TrainingTexts.cs` | `Activities/DashboardTests.cs`, Browser `DashboardTests` | verified |
| AC-308, AC-309 | T-003 | `TrainingDayPage`, `UnitList` | `TrainingDayPageTests` | verified |
| AC-310 bis AC-316 | T-001, T-002 | `WorksheetRow`, `HintLine`, `TrainingPage`, `ClearedHint.cs`, `TrainingHistory.cs` | `WorksheetPageTests`, `TrainingNoteTests`, `ClearedHintTests` | verified |
| AC-317 | T-001 | `AppData.cs`, `DataCheck.cs` | `BackupTests` | verified |
| AC-318 | T-005 | `app.css` | Browser `TrainingDayTests`, `DashboardTests` | verified |

## Session handoff

- **Done so far:** T-001 bis T-004; T-005 bis auf die Abnahme, nach main übernommen
- **Next action:** Abnahme am Handy durch den Projekteigner (Spec §9)
- **Open decisions:** A-301 bis A-303 der Spec bestätigen
- **Baseline:** e3e27ff
- **Environment:** Smart App Control kann frisch gebaute Testbibliotheken blockieren (0x800711C7).
