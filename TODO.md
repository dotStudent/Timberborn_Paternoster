# Entwicklungsstand

## Abgeschlossen für den Prototyp

- [x] Installation, Version, SDK, lokale Blueprints, offizielle Dokumentation und Navigationsbibliotheken geprüft.
- [x] Grundmodul 2 × 1 × 4 mit zwei Fahrgastetagen, zwei reservierten Umkehrbereichen und Verlängerung +1 umgesetzt.
- [x] Grube und erhöhter Zugang über Treppe sowie vier Bauvorschauen in Standardausrichtung im Spiel geprüft.
- [x] Automatische Spieltests mit beiden Fraktionen, Baustelle, Erweiterung, Transport und erneutem Laden. Einzelheiten in [TESTS.md](TESTS.md).
- [x] Reproduzierbares ZIP, lokale Installation, Platzhalter und deutsche/englische Texte.
- [x] Schachtwechsel außerhalb der Anlage, Kabinen als normale Ziele entfernt. Einzelzugänge seit 0.3.3 je Fahrtrichtung geprüft.
- [x] Normales Warnsignal bei zwei gestrandeten Bibern nach selbstständig ausgeführtem Bauauftrag in der Testsiedlung geprüft.
- [x] Baureichweite ohne feste Höhenbegrenzung mit einer 5 × 5 großen Metallplattform, einem Großen Stapel und einem Großen Lagerhaus zwölf Ebenen über dem Einstieg getestet.
- [ ] Einzelzugänge bei großen Kolonien über längere Zeit testen.
- [x] Sprünge bei Zielwechseln während der Fahrt gezielt reproduziert und mit acht gleichzeitigen Fahrgästen in beiden Richtungen geprüft. In Lauf 106 am Lagerhaus keine Abweichung gemessen. Die genaue Ursache der einzelnen Bilder aus Lauf 100 lässt sich rückwirkend nicht belegen.
- [ ] Abriss eines Ausstiegs während einer Fahrt und Zielwechsel zu einem vom gebuchten Ausstieg aus unerreichbaren Ziel separat prüfen.
- [x] Gleichmäßiger Umlauf, leere Umkehrfahrten und zeitlich abgestimmter Wartepunkt vor den Schächten.
- [x] Vier Plätze pro Kabine, Reihenfolge am Eingang und Mitnahme ab Zwischenhalten im Gruppentest geprüft.
- [x] Biber errichten Grundmodul, zwei Verlängerungen und Stege ohne zusätzliche Bautreppe. Der Test legt Baustellen und normale Pfade automatisch an.
- [x] Beidseitige Pfadpaare, Fahrten mit gegenüberliegendem Ausstieg, gemeinsame Viererbelegung und Ausschluss direkter horizontaler Schachtverbindungen getestet. Bau von der bisherigen Rückseite mit 180° gedrehter Anlage geprüft.

## Vor der Freigabe über Testsiedlungen hinaus

1. Manuelles Platzieren, Bauvorschau, Auswahl und Bauzugänge in allen vier Orientierungen prüfen. Hohe Baustellen ohne durchgehende Zwischenstege sowie fehlende und nachträglich ergänzte Zugänge prüfen.
2. Gruppierung nach Position und Ausrichtung an versetzten, um 90° oder 180° gedrehten Nachbarn prüfen. Verdeckte Anschlüsse und fremde Dachwege prüfen.
3. Mittleren Segmentabriss, gesperrten Abriss tragender Teile, Wiederaufbau, Speichern während der Fahrt und Laden einer laufenden Baustelle testen. Wegabriss zusätzlich bei Ankunft und während der Abfahrt messen.
4. Normale Gebäude über der Anlage und Anlagen auf bestehenden Gebäuden prüfen. Verhalten eines vollständig überbauten Halts festlegen.
5. Höhen 2 und 3 mit echten Endpunkten ohne Zwischenstopps ergänzen. 3+3+2+1, hohe Stapel und große Kolonien testen. Be- und Entladung in beiden Richtungen, Bots, Bezirksgrenzen und Wegkosten messen.
6. Tatsächliche Wegwahl und Wartezeiten an vier parallelen Anlagen mit 300 Bibern testen. Aufwand der animierten Ketten für viele hohe Anlagen messen. Sichtbarkeit bei ausgeblendeten Etagen und Übergänge mit großen Waren prüfen.
7. Workshop erst nach Abnahme und ausdrücklicher Freigabe. Vorher Veröffentlichungsrechte, Versionsmigration, Vorschau und Übersetzungen prüfen.
