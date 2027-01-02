# Tech-Kontext

## Stack
- C# auf .NET 10 (SDK 10.0.405 installiert), Blazor WebAssembly als PWA (Manifest + Service Worker).
- Daten: lokal im Browser (zuerst); später Sync und Backup über Google Drive mit Google-Anmeldung.
- Hosting: GitHub Pages, statisch und kostenlos, kein eigener Server (Einrichtung in Plan 0001, T-003).
- Werkzeuge: `dotnet` CLI, NuGet, Git/GitHub (`stefanpraschberger/FitnessTracker`), Microsoft-Learn-MCP-Server (`.mcp.json`).
- Nicht nötig: MAUI-Workload, Android-SDK, Synology (DS218j unterstützt kein Docker).

## Build / Run
- Solution: `FitnessTracker.slnx`; gemeinsame Einstellungen in `Directory.Build.props` (Warnungen sind Fehler).
- Bauen: `dotnet build`; lokal starten: `dotnet run --project src/FitnessTracker.App --launch-profile http -- --pathbase=/FitnessTracker`, dann `http://localhost:5278/FitnessTracker/` öffnen. Ohne das Argument findet die App ihre Dateien nicht, weil `dotnet run` den Pfad aus `launchSettings.json` nicht übernimmt.
- Veröffentlichen: Push auf `main` startet `.github/workflows/pages.yml` (Build, Format, Tests ohne Browsertests, GitHub Pages).
- Testen auf Branches: Push auf jeden anderen Branch startet `.github/workflows/tests.yml` (Job `test`: Build, Format, Unit-Tests; Job `browser`: Browsertests mit Chrome; keine Veröffentlichung).

## Test
- `tests/FitnessTracker.Tests`: xUnit und bUnit für Regeln und Oberfläche.
- `tests/FitnessTracker.BrowserTests`: Playwright mit installiertem Chrome gegen die veröffentlichte App.
- Alle Tests laufen mit `dotnet test`.
- Die Browsertests sperren den Bilderserver (`raw.githubusercontent.com`); unter Last brechen sie gelegentlich an der Zeitgrenze ab und laufen bei Wiederholung durch.

## Quality gates
Nach jedem abgeschlossenen Umsetzungsschritt, in dieser Reihenfolge, bis zu null Warnungen und Fehlern:
1. `dotnet format --verify-no-changes`
2. `dotnet build -warnaserror`
3. `dotnet test`

## Constraints
- Zielgerät ist ein unternehmensverwaltetes Android-Handy. Ob PWA-Installation und Google-Konto
  erlaubt sind, muss bei der IT geklärt werden (offen).
- Daten sind unkritisch (Trainingspläne, Ernährung, Rezepte); keine sensiblen Gesundheitsdaten speichern.
- Google-Anmeldung erfordert ein kostenloses Google-Cloud-Projekt; im Testmodus sind
  Nutzer einzeln einzutragen und Anmeldungen können ablaufen (zu prüfen).
- Browserdaten sind nicht automatisch gesichert; Sicherung und Einlesen per Datei unter „Sicherung“.
- Katalogbilder kommen zur Laufzeit von `raw.githubusercontent.com` (fester Commit, Adresse in `CatalogImages.cs`).
