# Active Context

Last updated: 2027-01-01
Current branch: main
Current phase: act

## Now
Spec 0003 (Dashboard) ist umgesetzt. Der Projekteigner prüft Spec 0001 bis 0003.

## Active Spec
- Spec: [0003 Dashboard auf der Startseite](../.specs/active/0003-dashboard-startseite.md) · [Plan](../.specs/active/0003-dashboard-startseite.plan.md), offen: T-006 (Abnahme)
- Spec: [0002 Trainingstage und Übungsverlauf](../.specs/active/0002-trainingstage-und-uebungsverlauf.md) · [Plan](../.specs/active/0002-trainingstage-und-uebungsverlauf.plan.md), offen: T-008 (Abnahme)
- Spec: [0001 Trainingsplan und Gym-Protokoll](../.specs/active/0001-trainingsplan-und-gym-protokoll.md) · [Plan](../.specs/active/0001-trainingsplan-und-gym-protokoll.plan.md), offen: T-013 (Handprüfung) und T-023 (Abnahme)
- Acceptance criteria in focus: Abnahme laut §9 (0001, 0002) und §8 (0003); AC-015, AC-041 bis AC-043

## Changed Recently
- Bereich für Wiederholungen („10–12“) am Trainingstag, Vorbelegung vom letzten Mal (Spec 0002, R111).
- Startseite als Dashboard: Plankarte, Wochenkalender mit Tagesansicht, Diagramm über acht Wochen, vergangene Wochen.
- Eintragen mit Datum auf „Aktivitäten“; Startseite aktualisiert sich bei Rückkehr an einem neuen Tag.
- Trainingstage eigenständig: Liste, Ansicht mit letzten Einheiten und Start, Editor, Kopieren; Pläne verweisen nur darauf.
- Anmerkung je Übung im Training, Hinweis beim nächsten Mal, Rückfrage vor dem Verlust.
- Übungsmaske: Hinweis und Verlauf mit Gesamtgewicht zuerst, Bilder am Ende, Bearbeiten hinter einem Knopf.
- Alte Pläne und Trainings werden beim ersten Start einmalig entfernt; Sicherung im Format 2.

## Decisions in Flight
- A-005 bis A-007 in Spec 0001 sowie A-007 bis A-009 in Spec 0002 warten auf Bestätigung.
- A-202, A-204 und A-205 in Spec 0003 warten auf Bestätigung.
- Dunkles Farbschema danach als Spec 0004 ([Ideen](../.specs/backlog/ideen-ausbaustufen.md)).

## Blockers / Questions
- IT-Freigabe fürs Firmenhandy: PWA-Installation und Google-Konto erlaubt? (kein Blocker für die Entwicklung)

## Next
1. Projekteigner prüft die veröffentlichte App am Handy (Spec 0001 bis 0003).
2. Nach der Abnahme `/sdd-compile` für alle drei Specs in einer neuen Sitzung.
3. `/sdd-specify` für Spec 0004 (dunkles Farbschema).

## Validation
- Done: Build, Format und 326 von 326 Tests grün (2027-01-01).
- Pending: Handprüfung und Abnahme am Handy.
- Known issues: Browsertests brechen unter Last gelegentlich an der Zeitgrenze ab.
