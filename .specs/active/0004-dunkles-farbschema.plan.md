# Plan — Dunkles Farbschema

**Spec:** [0004-dunkles-farbschema.md](0004-dunkles-farbschema.md)
**Status:** In Progress
**Last updated:** 2027-01-02
**Current step:** T-003 (Tests warten auf Bestätigung)

## Approach

Das dunkle Schema von Bootstrap 5.3.3 (`data-bs-theme="dark"` am `<html>`) trägt die Masken, `app.css` ergänzt nur
unsere festen Farben. Ein kleines Skript im `<head>` setzt das Attribut vor dem ersten Zeichnen und folgt dem Gerät;
die Oberfläche spricht es über eine Schnittstelle in Storage an. Kein neues Paket.

Zuerst kommen die Farben, weil dunkel sonst unlesbar wäre, zuletzt die Auswahl. Veröffentlicht wird erst nach T-004:
Die Arbeit läuft auf einem Branch.

Berührte Memory-Bank-Dateien: `systemPatterns.md` (Entscheidung zum Schema), `activeContext.md`.

**Quality gates:** `dotnet format --verify-no-changes` · `dotnet build -warnaserror` · `dotnet test`

## Research

Bestandsaufnahme am 2027-01-02, alles im Repo nachgesehen; keine externen Fakten nötig.

- Bootstrap bringt im dunklen Schema Hintergrund #212529, Schrift #dee2e6, `color-scheme: dark`, Links #6ea8fe und
  passende Farben für `alert-*`, Auswahllisten und Schließen-Knöpfe mit. Karten und Listen nutzen den
  Seitenhintergrund; für „leicht abgesetzt“ bekommen sie #2b3035.
- Nicht angepasst werden von Bootstrap `text-danger`, `text-success` und die Umrissknöpfe (3,3 bis 3,4:1). Die hellen
  Töne #ea868f, #75b798, #a7acb1 und #6ea8fe erreichen auf #2b3035 mindestens 5,2:1.
- Das weiße Kürzel auf Gym-Blau (`--kind-0`) hat 4,13:1. Im dunklen Schema wird es schwarz (5,09:1); die Farbe selbst
  bleibt (A-402). Die übrigen Kürzel liegen ab 4,52:1, gefüllte Knöpfe ab 4,53:1, Menüeinträge ab 4,52:1.
  Das heutige Datum (Weiß auf #0d6efd) liegt mit 4,50:1 genau an der Grenze und wird mitgeprüft.
- `NavMenu` klappt bei jedem Tipp im Menü zu. Die Auswahl hält das Menü offen, damit die Wirkung sichtbar ist und
  der Nutzer vergleichen kann.
- Der Service Worker legt alle `.js`- und `.css`-Dateien der App offline ab, das neue Skript also auch.
- Alle Trainingsdaten stehen in `AppData`. Die Auswahl kommt in `localStorage` und gelangt so nicht in die Sicherung.

## Stages

1. T-001 ‖ T-002 — unabhängig: Farben und Gerät folgen, getrennte Dateien
2. T-003 — Auswahl im Menü
3. T-004 — Doku und alle Prüfungen

Parallel: Stufe 1.

## Steps

### T-001 — Alle Seiten im dunklen Schema lesbar

- **Covers:** AC-409, AC-410, AC-411, AC-412
- **Files:** `src/FitnessTracker.App/wwwroot/css/app.css`, `tests/FitnessTracker.BrowserTests/DarkColorsTests.cs`
- **Do:** Block `[data-bs-theme=dark]` in `app.css`: Links, `text-danger`, `text-success`, Umrissknöpfe, Karten und
  Listen, Hinweis, Sicherungssymbol, Fokusrahmen, Prüfmeldungen, Fehlerleiste, Ladeanzeige, Kürzel auf Gym-Blau.
  Bestehende helle Regeln bleiben unberührt. Der Browsertest setzt das Attribut selbst, öffnet jede Seite mit
  Beispieldaten samt Hinweis, Fehlermeldung und Fehlerleiste, berechnet den Kontrast jedes sichtbaren Textes
  und nennt jede Stelle unter 4,5:1. Verläufe (Menü) prüft er gegen beide Endfarben. Weitere Fälle: dunkle Flächen,
  Bilder ohne Filter, helle Farben mit festen Sollwerten.
- **Verify:** `dotnet test tests/FitnessTracker.BrowserTests --filter DarkColorsTests`
- [x] **Verified (T-001):** 2027-01-02, GitHub Actions Lauf 53325765119 (b5d2b06): Browsertests DarkColorsTests grün; zuvor rot in 0b5388e
- **Notes:** Auch `text-secondary` passt Bootstrap nicht an (3,29:1); kommt zu den Farben dazu. Rot belegt am 2027-01-02
  lokal mit denselben Prüfungen per Skript in Chrome: 21 von 23 Ansichten unter 4,5:1 oder mit heller Fläche.

### T-002 — App folgt dem Gerät

- **Covers:** AC-403, AC-406
- **Files:** `src/FitnessTracker.Storage/wwwroot/color-scheme.js`, `src/FitnessTracker.App/wwwroot/index.html`,
  `tests/FitnessTracker.BrowserTests/DeviceSchemeTests.cs`
- **Do:** Skript liest die gespeicherte Auswahl, fällt bei fehlendem, unbekanntem oder gesperrtem Wert auf „Wie das
  Gerät“ zurück, setzt `data-bs-theme` und reagiert auf die Umstellung am Gerät. `index.html` lädt es im `<head>`
  vor den Stilen. Der Test gibt das Geräteschema über Playwright vor und stellt es bei offener Seite um.
- **Verify:** `dotnet test tests/FitnessTracker.BrowserTests --filter DeviceSchemeTests`
- [x] **Verified (T-002):** 2027-01-02, GitHub Actions Lauf 53347789647 (ec04724): DeviceSchemeTests grün; zuvor rot in 36aebc2
- **Notes:** Rot belegt am 2027-01-02, GitHub Actions Lauf 53330389702 (36aebc2): AC-403 und beide AC-406-Fälle scheitern
  mit `Expected: "dark", Received: ""`, weil das Attribut `data-bs-theme` noch nicht gesetzt wird. Grün folgt mit `color-scheme.js`.

### T-003 — Auswahl im Menü

- **Covers:** AC-401, AC-402, AC-404, AC-405, AC-407, AC-408, AC-413
- **Do:** `IColorScheme` mit `BrowserColorScheme` in Storage (Auswahl lesen und setzen), Anmeldung in `Program.cs`, neue
  Komponente `ColorSchemeChoice` mit drei Optionsfeldern unter „Sicherung“ in `NavMenu`; ein Tipp darauf klappt
  das Menü nicht zu. `color-scheme.js` speichert die Auswahl und behält sie bei Speicherfehlern bis zum
  Schließen. Unit-Tests für Anzeige und Kennzeichnung (`ColorSchemeChoiceTests`), Browsertests für Umschalten mit
  offener Eingabe, Neustart ohne Netz, gesperrten Speicher, Sicherung und 360 Pixel.
  Sieben Kriterien, weil alle an derselben kleinen Komponente und demselben Skript hängen.
- **Verify:** `dotnet test --filter ColorSchemeChoiceTests`
- [ ] **Verified (T-003):** —
- **Notes:** Rot belegt am 2027-01-02, GitHub Actions Lauf 53348496986 (93bd3ab): Unit- und Browsertests scheitern, weil die Komponente `ColorSchemeChoice` nur einen Stub mit „Not implemented“ hat. AC-408 ist schon grün (Negativkontrolle: Sicherung enthält kein Schema).

### T-004 — Doku und alle Prüfungen

- **Covers:** AC-401 bis AC-413
- **Do:** `systemPatterns.md` und `activeContext.md` abgleichen. Architektur-Snapshot unverändert: keine neuen Module,
  Einstiegspunkte oder Grenzen.
- **Verify:** alle Quality Gates; manual: Abnahme laut Spec §8 durch den Projekteigner am Handy, weil die Spec sein
  Urteil verlangt
- [ ] **Verified (T-004):** —
- **Notes:** —

## Traceability

| Acceptance criterion | Steps | Code / files | Test | State |
| --- | --- | --- | --- | --- |
| AC-401 | T-003 | — | — | open |
| AC-402 | T-003 | — | — | open |
| AC-403 | T-002 | — | — | open |
| AC-404 | T-003 | — | — | open |
| AC-405 | T-003 | — | — | open |
| AC-406 | T-002 | — | — | open |
| AC-407 | T-003 | — | — | open |
| AC-408 | T-003 | — | — | open |
| AC-409 | T-001 | — | — | open |
| AC-410 | T-001 | — | — | open |
| AC-411 | T-001 | — | — | open |
| AC-412 | T-001 | — | — | open |
| AC-413 | T-003 | — | — | open |

## Session handoff

- **Done so far:** T-001 und T-002 belegt (Farben, Gerät folgen)
- **Next action:** Tests T-003 bestätigen, dann Auswahl umsetzen
- **Open decisions:** Bestätigung der Tests je Schritt (Regel TDD in `AGENTS.md`); A-401 bis A-404 der Spec
- **Baseline:** 8f12fc6
- **Environment:** Smart App Control blockiert lokale Testläufe (0x800711C7). Rot und Grün werden daher auf GitHub über
  `tests.yml` belegt; dafür braucht jeder Lauf einen Commit und Push auf den Branch.
