# Active Context

Last updated: 2027-01-01
Current branch: main
Current phase: act

## Now
Plan 0001 ist bis auf die Handprüfungen umgesetzt. Alles seit T-010 liegt nur lokal und wartet auf die Prüfung durch den Projekteigner.

## Active Spec
- Spec: [0001 Trainingsplan und Gym-Protokoll](../.specs/active/0001-trainingsplan-und-gym-protokoll.md) (In Progress)
- Plan: [0001 Plan](../.specs/active/0001-trainingsplan-und-gym-protokoll.plan.md) (In Progress)
- Current task: T-013 (Handprüfung) und T-023 (Abnahme)
- Acceptance criteria in focus: AC-015, AC-041, AC-042, AC-043, Abnahme laut Spec §9

## Changed Recently
- T-010 bis T-013: Arbeitsblatt, Speichern mit „Erneut versuchen“, Beenden, Verwerfen, Ersatz- und ungeplante Übungen.
- T-014, T-015: Aktivitäten, Wochenstand, eigene Arten.
- T-016, T-017: Sicherung und Einlesen.
- T-018 bis T-021: vergangene Trainings, Nachtragen, Pläne verlängern, kopieren, löschen.
- T-022: Bilder offline.

## Decisions in Flight
- Annahmen A-005 bis A-007 in Spec 0001 warten auf Bestätigung.
- Änderungswünsche vom 2027-01-01: [Spec 0002](../.specs/backlog/0002-trainingstage-und-uebungsverlauf.md) (Draft) löst Trainingstage vom Plan; das Dashboard folgt als Spec 0003 ([Ideen](../.specs/backlog/ideen-ausbaustufen.md)).

## Blockers / Questions
- IT-Freigabe fürs Firmenhandy: PWA-Installation und Google-Konto erlaubt? (kein Blocker für die Entwicklung)

## Next
1. Projekteigner prüft die App.
2. Nach Zustimmung committen und pushen (veröffentlicht auf GitHub Pages).
3. Handprüfung T-013 und Abnahme T-023, dann `/sdd-compile`.
4. `/sdd-plan` für Spec 0002 (am 2027-01-01 geprüft; Umsetzung erst nach Abnahme von 0001); Spec 0003 (Dashboard) mit `/sdd-specify`.

## Validation
- Done: Build, Format und 234 von 234 Tests grün (2027-01-01).
- Pending: Handprüfung und Abnahme am Handy.
- Known issues: Browsertests brechen unter Last gelegentlich an der Zeitgrenze ab.
