# Plan — Dashboard auf der Startseite

**Spec:** [0003-dashboard-startseite.md](0003-dashboard-startseite.md)
**Status:** In Progress
**Last updated:** 2027-01-01
**Current step:** T-006 (Abnahme)

## Approach

Zuerst entsteht die Auswertung in der Domain (Wochen, Arten, Ziele), weil alle Anzeigen darauf beruhen. Dann
folgen die Teile der Startseite von oben nach unten und zuletzt „Aktivitäten“ und der Tageswechsel. Alles wird
aus vorhandenen Daten abgeleitet. Kein neues Paket: Das Diagramm besteht aus HTML und CSS.

Berührte Memory-Bank-Dateien: `systemPatterns.md`, `activeContext.md`.

**Quality gates:** `dotnet format --verify-no-changes` · `dotnet build -warnaserror` · `dotnet test`

**Ausnahme auf Wunsch des Projekteigners (2027-01-01, „direkt alles umsetzen. sobald alles fertig implementiert
ist prüfe ich“):** Plan-Freigabe, Testbestätigung nach jedem neuen Test und Stopps nach jedem Schritt entfallen
für diesen Plan. Tests laufen weiterhin zuerst rot.

## Research

- Überblick: `Home.razor` und `WeekOverview.razor` bilden die Startseite; `WeekSummary` wird nur dort und in
  `ActivityTests` verwendet. Acht Testklassen rendern Startseite oder „Aktivitäten“ und brauchen den neuen Dienst
  für die Rückkehr in die App. Alte Ziele stehen im Plan; es gibt keine Löschfunktion für Arten.
- Berechnete Eigenschaften an gespeicherten Records landen im JSON; Fortschritt daher als Methode.
- O-203 ist entschieden (2027-01-01): Ziele bleiben bis Sonntag stehen, R204 ist angepasst.
- [ISOWeek.GetWeekOfYear](https://learn.microsoft.com/dotnet/api/system.globalization.isoweek.getweekofyear?view=net-11.0) —
  Kalenderwoche nach ISO 8601 ist in .NET eingebaut, abgerufen 2027-01-01
- [FocusAsync](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.elementreferenceextensions.focusasync?view=aspnetcore-11.0) —
  holt das Element standardmäßig in den sichtbaren Bereich (AC-222), abgerufen 2027-01-01
- [.NET aus JavaScript aufrufen](https://learn.microsoft.com/aspnet/core/blazor/javascript-interoperability/call-dotnet-from-javascript?view=aspnetcore-11.0) —
  `DotNetObjectReference` muss freigegeben werden (AC-231), abgerufen 2027-01-01

## Stages

1. T-001 → T-002 → T-003 — Auswertung, Plankarte, Wochenkalender mit Tagesansicht
2. T-004 → T-005 — Rückblick, Diagramm, „Aktivitäten“, Tageswechsel
3. T-006 — Browsertests, Doku, alle Prüfungen

No parallel stage: T-002 bis T-005 ändern alle `Home.razor` und `app.css`.

## Steps

### T-001 — Wochen, Arten und Ziele auswerten

- **Covers:** AC-207, AC-208, AC-217, AC-218, AC-224 (Regeln R201 bis R208)
- **Do:** `Week`, `ActivityKind` und `WeekSummary` in der Domain; Planfortschritt am `TrainingPlan`.
- **Verify:** `dotnet test tests/FitnessTracker.Tests --filter WeekSummaryTests`
- [x] **Verified (T-001):** 2027-01-01 · rot: gemeinsamer Lauf vor der Umsetzung, 37 Tests rot („Not implemented“ oder fehlende Elemente) · grün: 288 von 288 Unit-Tests
- **Notes:** Die Tests für T-001 bis T-005 liefen gemeinsam zuerst rot, nicht je Schritt.
  O-203 nachgezogen: zwei Fälle des neuen R204-Tests rot, dann grün; der Test der alten Regel ist ersetzt.

### T-002 — Plankarte mit Fortschritt und nächstem Tag

- **Covers:** AC-201 bis AC-205
- **Do:** `PlanCard.razor`, Reihenfolge der Meldungen in `Home.razor`.
- **Verify:** `dotnet test tests/FitnessTracker.Tests --filter "HomePageTests|DashboardTests"`
- [x] **Verified (T-002):** 2027-01-01 · rot: gemeinsamer Lauf vor der Umsetzung, 37 Tests rot („Not implemented“ oder fehlende Elemente) · grün: 288 von 288 Unit-Tests
- **Notes:** —

### T-003 — Wochenkalender und Tagesansicht

- **Covers:** AC-206 bis AC-216, AC-232
- **Do:** `WeekOverview.razor` wird Kalender mit Zielständen, `DayDetails.razor` zeigt, trägt ein und löscht;
  Farben zentral in `app.css`.
- **Verify:** `dotnet test tests/FitnessTracker.Tests --filter "DashboardTests|ActivityTests"`
- [x] **Verified (T-003):** 2027-01-01 · rot: gemeinsamer Lauf vor der Umsetzung, 37 Tests rot („Not implemented“ oder fehlende Elemente) · grün: 288 von 288 Unit-Tests
- **Notes:** Mehr als sechs Kriterien, weil Kalender und Tagesansicht nur zusammen bedienbar sind.

### T-004 — Rückblick und Diagramm

- **Covers:** AC-217 bis AC-227
- **Do:** `PastWeeks.razor` und `WeekChart.razor`; eine vergangene Woche im Kalender zeigen.
- **Verify:** `dotnet test tests/FitnessTracker.Tests --filter DashboardTests`
- [x] **Verified (T-004):** 2027-01-01 · rot: gemeinsamer Lauf vor der Umsetzung, 37 Tests rot („Not implemented“ oder fehlende Elemente) · grün: 288 von 288 Unit-Tests
- **Notes:** Zwischen Wochentitel und Zielzählung fehlte ein Leerzeichen; der Test fand es, der Code ist korrigiert.

### T-005 — Eintragen auf „Aktivitäten“ und Tageswechsel

- **Covers:** AC-216, AC-228, AC-231
- **Do:** Eintragen mit Datum in `ActivitiesPage.razor`; Dienst `IAppResume` in Storage meldet die Rückkehr.
- **Verify:** `dotnet test tests/FitnessTracker.Tests --filter "ActivityTests|DashboardTests"`
- [x] **Verified (T-005):** 2027-01-01 · rot: gemeinsamer Lauf vor der Umsetzung, 37 Tests rot („Not implemented“ oder fehlende Elemente) · grün: 288 von 288 Unit-Tests
- **Notes:** —

### T-006 — Browsertests, Doku und alle Prüfungen

- **Covers:** AC-201 bis AC-232, darunter AC-222, AC-229, AC-230 und AC-231 im echten Browser
- **Do:** Browsertests ergänzen und anpassen, Memory Bank abgleichen. Architektur-Snapshot unverändert, weil
  kein Modul hinzukommt.
- **Verify:** alle Quality Gates; manual: Abnahme laut Spec §8 durch den Projekteigner am Handy, weil die Spec
  sein Urteil über die Gestaltung verlangt
- [ ] **Verified (T-006):** —
- **Notes:** 2027-01-01: Format und Build ohne Meldung, 292 Unit- und 24 Browsertests grün. Die drei neuen
  Browsertests entstanden nach der Umsetzung und liefen daher nicht rot (außer einer falsch erwarteten Anzahl im
  Test). Ansicht bei 360 und 1280 Pixel an Bildern geprüft. Offen: Abnahme durch den Projekteigner.

## Traceability

| Acceptance criterion | Steps | Code / files | Test | State |
| --- | --- | --- | --- | --- |
| AC-201 bis AC-205 | T-002 | `PlanCard.razor`, `Home.razor`, `TrainingPlan.cs` | `Activities/DashboardTests.cs`; AC-203: `TrainingDayPageTests` (AC112), AC-204: `HomePageTests` (AC031) | verified |
| AC-206 bis AC-216, AC-232 | T-001, T-003 | `WeekOverview.razor`, `DayDetails.razor`, `ActivityButtons.razor`, `KindBadge.razor`, `ActivityKind.cs`, `app.css` | `Activities/DashboardTests.cs`, `WeekSummaryTests.cs` | verified |
| AC-217 bis AC-224 | T-001, T-004 | `PastWeeks.razor`, `WeekSummary.cs`, `Week.cs`, `WeekTexts.cs` | `Activities/DashboardTests.cs`, `WeekSummaryTests.cs`; AC-222 auch im Browser | verified |
| AC-225 bis AC-227 | T-004 | `WeekChart.razor` | `Activities/DashboardTests.cs` | verified |
| AC-228, AC-231 | T-005, T-006 | `ActivitiesPage.razor`, `IAppResume.cs`, `BrowserAppResume.cs`, `app-resume.js` | `Activities/DashboardTests.cs`, `ActivityTests.cs`; AC-231 auch im Browser | verified |
| AC-229, AC-230 | T-006 | alle Teile der Startseite | `tests/FitnessTracker.BrowserTests/DashboardTests.cs` | verified |

## Session handoff

- **Done so far:** T-001 bis T-005; T-006 bis auf die Abnahme, alle Prüfungen grün
- **Next action:** Abnahme durch den Projekteigner, danach `/sdd-compile` in einer neuen Sitzung
- **Open decisions:** keine
- **Baseline:** 3e020a6
- **Environment:** `dotnet run` mit `--pathbase=/…` nur aus PowerShell; Git Bash wandelt den Pfad um.
