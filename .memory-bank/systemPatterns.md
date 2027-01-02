# Systemmuster

## Architekturstil

Siehe den `architecture:`-Snapshot in `AGENTS.md` — die einzige Quelle für Strukturfakten.
Diese Datei hält das *Warum*: Entscheidungen und Muster.

## Wichtige Entscheidungen
- Blazor-WebAssembly-PWA statt MAUI-App · 2026-12-30 · Firmengerät erlaubt ggf. keine APK-Installation; PWA braucht weder Android-SDK noch Store · provenance: human (/sdd-setup)
- Local-first, kein eigener Server · 2026-12-30 · Hosting muss kostenlos sein; DS218j taugt nicht als Server · provenance: human (/sdd-setup)
- Google Drive als späterer Sync und Backup, Google-Konto als Anmeldung · 2026-12-30 · Daten liegen bereits bei Google, Ehefrau hat Konto · provenance: human (/sdd-setup)
- Version 1 nur ein Nutzer; Mehrbenutzer ergibt sich später über getrennte Konten und Daten pro Konto · 2026-12-30 · provenance: human (/sdd-setup)
- Hosting auf GitHub Pages · 2026-12-30 · kostenlos, kein weiteres Konto; braucht im Gratis-Tarif voraussichtlich ein öffentliches Repo · provenance: human (/sdd-plan) · [Plan 0001](../.specs/active/0001-trainingsplan-und-gym-protokoll.plan.md)
- Lokale Daten in IndexedDB über ein eigenes kleines JavaScript-Modul · 2026-12-30 · kein Zusatzpaket nötig · provenance: /sdd-plan · [Plan 0001](../.specs/active/0001-trainingsplan-und-gym-protokoll.plan.md)
- Alle Daten einschließlich des laufenden Trainings in einem JSON-Dokument; neue Felder nur mit Vorgabewert · 2027-01-01 · Einlesen einer Sicherung bleibt unteilbar, alte Daten bleiben ohne Migration lesbar · provenance: Umsetzung T-011 · [Plan 0001](../.specs/active/0001-trainingsplan-und-gym-protokoll.plan.md)
- Sicherung mit Formatversion; beim Einlesen strenge Prüfung auf Pflichtangaben, beim normalen Laden nicht · 2027-01-01 · fehlerhafte Dateien als Ganzes ablehnen, eigene Daten nie aussperren · provenance: Umsetzung T-017 · [Plan 0001](../.specs/active/0001-trainingsplan-und-gym-protokoll.plan.md)
- Bilder in eigenem Cache `exercise-images`, den der Service Worker bei Bildanfragen liest · 2027-01-01 · übersteht App-Updates, die den Offline-Cache ersetzen · provenance: Umsetzung T-022 · [Plan 0001](../.specs/active/0001-trainingsplan-und-gym-protokoll.plan.md)
- Übungskatalog Free Exercise DB: Texte in der App, Bilder nur für Übungen in Trainingstagen lokal · 2026-12-30 · alle Bilder wären 94 MB · provenance: human (/sdd-clarify) · [Plan 0001](../.specs/active/0001-trainingsplan-und-gym-protokoll.plan.md)
- Tests mit xUnit, bUnit und Playwright · 2026-12-30 · Offline-Betrieb und Speichern sind nur im echten Browser nachweisbar · provenance: /sdd-plan · [Plan 0001](../.specs/active/0001-trainingsplan-und-gym-protokoll.plan.md)
- Trainingstage eigenständig, Pläne halten nur Verweise · 2027-01-01 · eine Änderung am Trainingstag gilt in allen Plänen · provenance: human (/sdd-specify) · [Plan 0002](../.specs/active/0002-trainingstage-und-uebungsverlauf.plan.md)
- Verlauf, Hinweis und Gesamtgewicht werden aus beendeten Trainings abgeleitet, nicht gespeichert · 2027-01-01 · Korrekturen wirken ohne Abgleich · provenance: /sdd-plan · [Plan 0002](../.specs/active/0002-trainingstage-und-uebungsverlauf.plan.md)
- Alte Pläne und Trainings (Dokument ohne `trainingDays`) werden beim Laden einmalig entfernt, Sicherungen vor Format 2 abgelehnt · 2027-01-01 · galten als Testdaten; einmalige Ausnahme · provenance: human (/sdd-clarify) · [Plan 0002](../.specs/active/0002-trainingstage-und-uebungsverlauf.plan.md)
- Wochenstände und Ziele werden aus Einträgen und Plänen abgeleitet; es zählt der letzte Plan, der in der Woche galt · 2027-01-01 · Ziele früherer Pläne bleiben im Rückblick richtig · provenance: human (/sdd-clarify) · [Plan 0003](../.specs/active/0003-dashboard-startseite.plan.md)
- Farben der Aktivitätsarten nur als CSS-Variablen in `app.css` · 2027-01-01 · das dunkle Farbschema (Spec 0004) kann sie zentral tauschen · provenance: /sdd-plan · [Plan 0003](../.specs/active/0003-dashboard-startseite.plan.md)
- Rückkehr in die App meldet der Dienst `IAppResume` aus Storage · 2027-01-01 · die UI greift nicht direkt auf Browser-APIs zu · provenance: /sdd-plan · [Plan 0003](../.specs/active/0003-dashboard-startseite.plan.md)
- Aufklappbare Teile sind `<details>`-Elemente ohne eigenen Zustand · 2027-01-02 · einfach und mit Tastatur bedienbar · provenance: /sdd-plan · [Plan 0005](../.specs/active/0005-einfachere-startseite-und-training.plan.md)
- Neue Felder im Datendokument sind nullbar · 2027-01-02 · die strenge Prüfung verlangt sonst das Feld und lehnt ältere Sicherungen ab · provenance: Umsetzung T-001 · [Plan 0005](../.specs/active/0005-einfachere-startseite-und-training.plan.md)

## Muster
- Vier Bausteine: UI, Domain, Storage (Schnittstelle plus lokale Implementierung), Sync (Google Drive, später). Domain hängt von nichts ab; UI kennt nur Domain und die Storage-Schnittstelle.
