# Active Context

Last updated: 2027-01-02
Current branch: spec-0004-dunkles-farbschema
Current phase: act

## Now
Spec 0005 ist umgesetzt, auf GitHub vollständig grün getestet und in main. Der Projekteigner prüft Spec 0001 bis 0005.

## Active Spec
- Spec: [0004 Dunkles Farbschema](../.specs/active/0004-dunkles-farbschema.md) · [Plan](../.specs/active/0004-dunkles-farbschema.plan.md), in Arbeit: T-001
- Spec: [0005 Einfachere Startseite und Training](../.specs/active/0005-einfachere-startseite-und-training.md) · [Plan](../.specs/active/0005-einfachere-startseite-und-training.plan.md), offen: T-005 (Abnahme)
- Spec: [0003 Dashboard auf der Startseite](../.specs/active/0003-dashboard-startseite.md) · [Plan](../.specs/active/0003-dashboard-startseite.plan.md), offen: T-006 (Abnahme)
- Spec: [0002 Trainingstage und Übungsverlauf](../.specs/active/0002-trainingstage-und-uebungsverlauf.md) · [Plan](../.specs/active/0002-trainingstage-und-uebungsverlauf.plan.md), offen: T-008 (Abnahme)
- Spec: [0001 Trainingsplan und Gym-Protokoll](../.specs/active/0001-trainingsplan-und-gym-protokoll.md) · [Plan](../.specs/active/0001-trainingsplan-und-gym-protokoll.plan.md), offen: T-013 (Handprüfung) und T-023 (Abnahme)
- Acceptance criteria in focus: Abnahme laut §9 (0001, 0002) und §8 (0003); AC-015, AC-041 bis AC-043

## Changed Recently
- Startseite: Woche zuerst, Training im Kalender aufklappbar, Nebensachen eingeklappt; Training: Werte je Satz direkt änderbar, Hinweis leerbar.
- Bereich für Wiederholungen („10–12“) am Trainingstag, Vorbelegung vom letzten Mal (Spec 0002, R111).
- Startseite als Dashboard: Plankarte, Wochenkalender mit Tagesansicht, Diagramm über acht Wochen, vergangene Wochen.
- Eintragen mit Datum auf „Aktivitäten“; Startseite aktualisiert sich bei Rückkehr an einem neuen Tag.
- Trainingstage eigenständig: Liste, Ansicht mit letzten Einheiten und Start, Editor, Kopieren; Pläne verweisen nur darauf.
- Anmerkung je Übung im Training, Hinweis beim nächsten Mal, Rückfrage vor dem Verlust.
- Übungsmaske: Hinweis und Verlauf mit Gesamtgewicht zuerst, Bilder am Ende, Bearbeiten hinter einem Knopf.
- Alte Pläne und Trainings werden beim ersten Start einmalig entfernt; Sicherung im Format 2.

## Decisions in Flight
- A-301 bis A-303 in Spec 0005 warten auf Bestätigung.
- A-005 bis A-007 in Spec 0001 sowie A-007 bis A-009 in Spec 0002 warten auf Bestätigung.
- A-202, A-204 und A-205 in Spec 0003 warten auf Bestätigung.
- A-401 bis A-404 in [Spec 0004](../.specs/active/0004-dunkles-farbschema.md) (dunkles Farbschema, Draft) warten auf Bestätigung.

## Blockers / Questions
- Smart App Control blockiert seit 2027-01-02 lokal gebaute Testbibliotheken (0x800711C7); Tests laufen daher auf GitHub (`tests.yml`, auf jedem Branch außer main).
- IT-Freigabe fürs Firmenhandy: PWA-Installation und Google-Konto erlaubt? (kein Blocker für die Entwicklung)

## Next
1. Projekteigner prüft die veröffentlichte App am Handy (Spec 0001 bis 0003 und 0005).
2. Nach der Abnahme `/sdd-compile` für alle Specs in einer neuen Sitzung.
3. [Plan 0004](../.specs/active/0004-dunkles-farbschema.plan.md) (dunkles Farbschema): T-001, Tests bestätigen, dann umsetzen.

## Validation
- Done: Build, Format, Unit- und Browsertests grün für 4d8823c (GitHub, Lauf 53322407103, 2027-01-02).
- Done: Trainingstag und Training (Spec 0005) per Skript in Chrome geprüft, 18 von 18 (2027-01-02).
- Pending: Abnahme am Handy.
- Known issues: Browsertests brechen unter Last gelegentlich an der Zeitgrenze ab.
