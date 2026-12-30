# Tech-Kontext

## Stack
- C# auf .NET 10 (SDK 10.0.405 installiert), Blazor WebAssembly als PWA (Manifest + Service Worker).
- Daten: lokal im Browser (zuerst); später Sync und Backup über Google Drive mit Google-Anmeldung.
- Hosting: statisch und kostenlos, kein eigener Server (Anbieter noch offen, z. B. GitHub Pages
  oder Cloudflare Pages; Limits nicht geprüft).
- Werkzeuge: `dotnet` CLI, NuGet, Git/GitHub (`stefanpraschberger/FitnessTracker`), Microsoft-Learn-MCP-Server (`.mcp.json`).
- Nicht nötig: MAUI-Workload, Android-SDK, Synology (DS218j unterstützt kein Docker).

## Build / Run
Noch keine Solution vorhanden. Wird im ersten Plan angelegt (`dotnet new`).

## Test
xUnit-Testprojekt, wird im ersten Plan angelegt. Tests laufen mit `dotnet test`.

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
- Browserdaten sind nicht automatisch gesichert; Export/Import oder Drive-Sync nötig.
