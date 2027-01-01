# Active Context

Last updated: 2027-01-01
Current branch: main
Current phase: act

## Now
Spec 0002 ist umgesetzt. Der Projekteigner prüft jetzt Spec 0001 und 0002 gemeinsam.

## Active Spec
- Spec: [0002 Trainingstage und Übungsverlauf](../.specs/active/0002-trainingstage-und-uebungsverlauf.md) · [Plan](../.specs/active/0002-trainingstage-und-uebungsverlauf.plan.md), offen: T-008 (Abnahme)
- Spec: [0001 Trainingsplan und Gym-Protokoll](../.specs/active/0001-trainingsplan-und-gym-protokoll.md) · [Plan](../.specs/active/0001-trainingsplan-und-gym-protokoll.plan.md), offen: T-013 (Handprüfung) und T-023 (Abnahme)
- Acceptance criteria in focus: Abnahme laut §9 beider Specs; AC-015, AC-041 bis AC-043

## Changed Recently
- Trainingstage eigenständig: Liste, Ansicht mit letzten Einheiten und Start, Editor, Kopieren; Pläne verweisen nur darauf.
- Anmerkung je Übung im Training, Hinweis beim nächsten Mal, Rückfrage vor dem Verlust.
- Übungsmaske: Hinweis und Verlauf mit Gesamtgewicht zuerst, Bilder am Ende, Bearbeiten hinter einem Knopf.
- Alte Pläne und Trainings werden beim ersten Start einmalig entfernt; Sicherung im Format 2.

## Decisions in Flight
- A-005 bis A-007 in Spec 0001 sowie A-007 und A-008 in Spec 0002 warten auf Bestätigung.
- Dashboard: [Spec 0003](../.specs/backlog/0003-dashboard-startseite.md) (Draft); dunkles Farbschema danach als Spec 0004 ([Ideen](../.specs/backlog/ideen-ausbaustufen.md)).

## Blockers / Questions
- IT-Freigabe fürs Firmenhandy: PWA-Installation und Google-Konto erlaubt? (kein Blocker für die Entwicklung)

## Next
1. Projekteigner prüft die App am Handy (veröffentlicht mit 5245483).
2. `/sdd-clarify` für Spec 0003 in einer neuen Sitzung, danach `/sdd-plan`.
3. Nach der Abnahme `/sdd-compile` für beide Specs in einer neuen Sitzung.
4. `/sdd-specify` für Spec 0004 (dunkles Farbschema).

## Validation
- Done: Build, Format und 276 von 276 Tests grün (2027-01-01).
- Pending: Handprüfung und Abnahme am Handy.
- Known issues: Browsertests brechen unter Last gelegentlich an der Zeitgrenze ab.
