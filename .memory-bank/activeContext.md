# Active Context

Last updated: 2026-12-31
Current branch: main
Current phase: act

## Now
Die App ist auf GitHub Pages veröffentlicht und läuft am Handy auch ohne WLAN. Etappe 3 ist fertig: Übungen, Katalog und Pläne mit Trainingstagen, Übungen und Ersatzübungen. Die Startseite zeigt die Trainingstage und den nächsten Tag. Ein Training lässt sich mit Vorbelegung starten (nur lokal, noch nicht veröffentlicht). Als Nächstes folgt das Arbeitsblatt.

## Active Spec
- Spec: [0001 Trainingsplan und Gym-Protokoll](../.specs/active/0001-trainingsplan-und-gym-protokoll.md) (In Progress)
- Plan: [0001 Plan](../.specs/active/0001-trainingsplan-und-gym-protokoll.plan.md) (In Progress, 23 Schritte in 10 Etappen)
- Current task: T-010 (noch nicht begonnen)
- Acceptance criteria in focus: AC-012, AC-013, AC-014, AC-039, AC-040

## Changed Recently
- T-009: Training per Tipp starten, Gewichte aus dem letzten Training vorbelegt.
- T-008: Startseite mit Trainingstagen, nächstem Tag und Planstatus.
- T-007: Übungen und Ersatzübungen je Trainingstag mit Sätzen, Wiederholungen oder Sekunden und Kommentar.
- T-006: Pläne mit Zeitraum, Wochenzielen und sortierbaren Trainingstagen; Sprache fest auf Deutsch.
- T-005: Übungskatalog (897 Übungen) mit Suche und Detailseite für Name, Beschreibung und Zählweise.
- T-004: Eigene Übungen dauerhaft in IndexedDB.
- T-003: Veröffentlichung auf GitHub Pages, am Handy bestätigt.
- Etappe 1 (T-001, T-002): Solution mit fünf Projekten, Startseite, dauerhafter Speicher, Browsertests.
- `/sdd-plan` für Spec 0001: Plan geschrieben, Technikentscheidungen in `systemPatterns.md`.
- `/sdd-clarify` für Spec 0001: 40 Befunde, 29 entschieden und eingearbeitet, 11 als offene Punkte in der Spec.
- Spec 0001 geschrieben; übrige Ideen in [Ausbaustufen](../.specs/backlog/ideen-ausbaustufen.md) gesammelt.
- `/sdd-setup`: Memory Bank, Architektur-Snapshot (geplant), Stil-Vorgaben und Quality Gate angelegt.

## Decisions in Flight
–

## Blockers / Questions
- IT-Freigabe fürs Firmenhandy: PWA-Installation und Google-Konto erlaubt? (kein Blocker für die Entwicklung)

## Next
1. T-010: Arbeitsblatt ausfüllen; zuerst rote Tests. T-009 bis T-012 gesammelt veröffentlichen.

## Validation
- Done: Build, Format und 136 von 136 Tests grün (2026-12-31, nach T-009).
- Pending: –
- Known issues: –
