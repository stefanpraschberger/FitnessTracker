# Systemmuster

## Architekturstil

Siehe den `architecture:`-Snapshot in `AGENTS.md` — die einzige Quelle für Strukturfakten.
Diese Datei hält das *Warum*: Entscheidungen und Muster.

## Wichtige Entscheidungen
- Blazor-WebAssembly-PWA statt MAUI-App · 2026-12-30 · Firmengerät erlaubt ggf. keine APK-Installation; PWA braucht weder Android-SDK noch Store · provenance: human (/sdd-setup)
- Local-first, kein eigener Server · 2026-12-30 · Hosting muss kostenlos sein; DS218j taugt nicht als Server · provenance: human (/sdd-setup)
- Google Drive als späterer Sync und Backup, Google-Konto als Anmeldung · 2026-12-30 · Daten liegen bereits bei Google, Ehefrau hat Konto · provenance: human (/sdd-setup)
- Version 1 nur ein Nutzer; Mehrbenutzer ergibt sich später über getrennte Konten und Daten pro Konto · 2026-12-30 · provenance: human (/sdd-setup)

## Muster
- Vier Bausteine: UI, Domain, Storage (Schnittstelle plus lokale Implementierung), Sync (Google Drive, später). Domain hängt von nichts ab; UI kennt nur Domain und die Storage-Schnittstelle.
