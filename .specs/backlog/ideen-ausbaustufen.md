# Ausbaustufen (Ideensammlung)

**Status:** Draft

Keine Spec, sondern die gesammelten Ideen des Projekteigners vom 2026-12-30. Jeder Teil bekommt
über `/sdd-specify` eine eigene Spec; danach wird sein Abschnitt hier durch den Link ersetzt.

## 1. Trainingsplan und Gym-Protokoll
Siehe [Spec 0001](../active/0001-trainingsplan-und-gym-protokoll.md).

## 2. Ziele und Messungen
- Ziel je Periode, z. B. Muskelerhalt, Fokus Schultern, gelenkschonend, Reduktion Bauchfett
- Startwerte (Körpergewicht, Bauchumfang, Körpergröße), Zielwerte am Ende, Messungen dazwischen
- **Vorab klären:** `techContext.md` schließt sensible Gesundheitsdaten aus; Körpermaße fallen
  vermutlich darunter.

## 3. Bedarfsrechner
- Täglicher Kalorienbedarf aus Bewegung bei der Arbeit (sitzend usw.) und geplanten Aktivitäten
- Soll-Werte je nach Ziel: Kalorien (z. B. Defizit), Eiweiß usw., tägliche Wassermenge
- Hinweis, ob das Ziel realistisch ist, und weitere Anmerkungen

## 4. Ernährungstagebuch
- Mahlzeiten, Lebensmittel und Zutaten auswählen; Eiweiß und weitere Nährwerte pro Tag; Wasser
- Produkte per Barcode oder QR-Code übernehmen; Liste der zuletzt verwendeten Lebensmittel
- Vorbild für die Bedienung: FatSecret
- Recherche 2026-12-30: Open Food Facts ist Kandidat
  ([ODbL](https://support.openfoodfacts.org/help/en-gb/12-api-data-reuse/94-are-there-conditions-to-use-the-api),
  [15 Produktabfragen pro Minute](https://openfoodfacts.github.io/openfoodfacts-server/api)); Abruf
  direkt aus dem Browser ungetestet. FatSecret als Datenquelle ungeeignet: Nutzerdaten standardmäßig
  [höchstens 24 Stunden](https://platform.fatsecret.com/terms) speicherbar, kein CSV-Export gefunden.
  Barcode-Scan in [Chrome auf Android](https://developer.chrome.com/docs/capabilities/shape-detection)
  geräteabhängig, daher manuelle Eingabe als Ersatz.

## 5. Rezepte
- Rezepte (z. B. Thunfisch-Bowl) vorab anlegen und beim Kochen ansehen
- Im Tagebuch auswählen, mit Portionen wie 1 oder 1,3 in die Nährwertberechnung übernehmen

## 6. Tages- und Wochenüberblick
- Tag: erledigt oder nicht (Gym, Dehnung/Mobilität, MTB, Laufen, Skifahren), Kaloriendefizit
  erreicht, Wasser getrunken
- Woche: Zusammenfassung

## 7. Dashboard auf der Startseite (vorgesehen als Spec 0003)
Wünsche des Projekteigners vom 2027-01-01, noch nicht befragt. Überschneidet sich mit der Woche aus
Abschnitt 6.
- Wochenübersicht als Kalenderwoche, in der die Aktivitäten dargestellt werden
- Anzeige des aktuell laufenden Plans
- Übersicht aller vergangenen Wochen mit Aufzählung der geleisteten Aktivitäten
- Ansprechend gestaltetes Dashboard
