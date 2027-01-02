# Änderungen

## 0.3.6 · Zielwechsel in der Kabine

- Bekommt ein Biber während der Fahrt ein neues erreichbares Ziel, behält er seinen Platz bis zum gebuchten Ausstieg. Dort beginnt der Anschlussweg. Für eine Rückfahrt muss er regulär am anderen Schacht einsteigen.
- Nach dem Entfernen eines Pfads konnte die Wegsuche über die Zieletage hinausfahren und den letzten Abschnitt diagonal zurücklegen. Bei einer bestehenden direkten Verbindung nutzt die Mod jetzt die richtige Etage.

## 0.3.5 · Baustellen auf hohen Etagen (enthalten in 0.3.6)

- Die Baureichweite über den Paternoster hat keine feste Grenze von drei Höhenblöcken mehr. Auch bei mehreren pfadlosen Zwischenhalten zählt eine durchgehende Fahrt vom Wegenetz als ein Geländeschritt.
- Dieselbe Berechnung gilt für einen einzelnen Ausstieg. Der Biber braucht weiterhin einen freien Arbeitsplatz und kann bei fehlendem Rückweg stranden.

## 0.3.4 · Baureichweite für höhere Plattformen (enthalten in 0.3.6)

- Bauarbeiter können Material über den Paternoster auch zum nächsten pfadlosen Halt auf einer Doppel- oder Dreifachplattform bringen. Voraussetzung sind begehbare Felder vor beiden Schächten. Das Problem betraf die Reichweitenprüfung des Bezirks.

## 0.3.3 · Ein- und Ausstieg ohne Pfad

- Begehbare Flächen vor dem passenden Schacht erlauben Ein- und Ausstieg ohne Pfad. Ein einzelner Pfad öffnet sein eigenes Geländer.
- Einwegfahrten sind möglich. Auf einem nur am Aufwärtsschacht erreichbaren Steg kann ein Biber weiter nach oben fahren oder einen vorhandenen Fußweg nutzen. Die Mod garantiert keinen Rückweg.
- Die Bezirkswege nutzen weiterhin vollständige Pfadpaare.
- Ein nachträglich gebauter Steg zum Abwärtsschacht kann gestrandeten Bibern die Rückfahrt ermöglichen. Im Spieltest kehrten beide Biber selbstständig in ihren Bezirk zurück.

## 0.3.2 · Metall für die Mechanik

- Zum Bau des Grundmoduls werden zusätzlich 6 Metallblöcke benötigt, für jede Verlängerung 2. Die Kosten für Holz, Bretter und Forschung bleiben gleich.

## 0.3.1 · Lokaler Kettenprototyp

- Zwei synchronisierte Ketten, vier Umlenkräder mit Achslagern und zwei Befestigungsbolzen pro Plattform. Die Umkehr nutzt mehr Raum im obersten und untersten Block. Die Höhe der Halte und die Fahrgeschwindigkeit bleiben gleich.
- Die Anzahl der Kabinen und die Wartezeit können sich mit der neuen Umlauflänge ändern.
- Wenn ein Bild den Ausstieg überspringt und der Biber auf dem Weg schon steht, übernimmt das Modell dort die Position des Bibers.

## 0.3.0 · Beidseitige Zugänge

- Beide Längsseiten können pro Etage unabhängig angeschlossen werden. Jede Fahrt wechselt die Höhe. Die vier Plätze je Kabine werden gemeinsam vergeben.
- Kabinen und Rahmen sind beidseitig offen. Richtungspfeile, Schwellen und Weggeländer zeigen die Zugänge. Die Fahrtrichtung jedes Schachts bleibt fest.
- Verlängerungen lassen sich von beiden Seiten errichten. Baukosten und Grundfläche bleiben gleich.

## 0.2.10 · Ausbau ohne Hilfstreppe

- Biber können Verlängerungen von der Vorderseite des bereits fertigen Aufzugs aus bauen. So lässt sich die obere Umkehr auch über mehrere Etagen ohne begleitende Treppe versetzen.
- Die Baukosten bleiben gleich. Für den Einstieg auf +1 ist weiterhin ein Zugang nötig.
- Ein neuer Spieltest lässt Biber das Grundmodul, zwei Verlängerungen und die Stege selbst errichten.

## 0.2.9 · Geländer an den Zugängen

- Auf Stegen öffnen sich die Pfadgeländer vor beiden Schächten, sobald der Halt mit einer anderen Etage verbunden ist.
- Bau, Abriss und Laden aktualisieren die Anschlüsse. Die Fahrtrichtungen und die Kapazität bleiben gleich.

## 0.2.8 · Vier Plätze pro Plattform

- Die Fahrgäste stehen in zwei Reihen mit je zwei Plätzen. Bei voller Kabine warten weitere Biber in Ankunftsreihenfolge auf dem Weg.
- Durchfahrende behalten ihren Platz am Zwischenhalt. Aussteigende geben ihn für die nächste Teilstrecke frei.
- Der Gruppentest prüft die Belegung, die Platzpositionen und das Zusteigen an einer zweiten Etage.

## 0.2.7 · Einstieg bei Andrang

- Wartende verteilen sich auf dem Wegfeld und treten vor der Durchfahrt zur Kante. Während der Fahrt sind die Figuren leicht gegeneinander versetzt. Bei großen Gruppen können sich Modelle weiterhin überschneiden.
- Zusätzliche Messungen am oberen Einstieg prüfen verfrühtes Betreten, Überholen und abrupte Positionswechsel.

## 0.2.6 · Ausstieg bei Andrang

- Eine neue Wegberechnung auf dem Zielweg lässt die sichtbare Fahrt bis zum Ausstieg weiterlaufen. Dadurch springt der Biber kurz vor der Ankunft nicht mehr zum oberen Weg und dann hinunter.
- Der Gruppentest verfolgt einzelne Fahrgäste vom Wartebereich bis hinter die untere Schwelle. Er löst auch Wegänderungen im letzten Bewegungsschritt aus.

## 0.2.5 · Fester Umlauf mit Wartepunkt

- Alle Kabinen laufen kontinuierlich mit demselben Tempo und konstantem Abstand. Die Anzahl bleibt je Anlage bis zum Umbau gleich. Bei Andrang gibt es keine zusätzlichen Kabinen und keine Sprünge zum Einstieg.
- Biber warten direkt vor der Kante auf die nächste Durchfahrt. Ein- und Ausstieg erfolgen in Bewegung. Mehrere Biber können dieselbe Plattform nehmen.
- Die Wegfindung hält Fahrgäste bis zum Wechsel auf das Zielfeld auf dem Einstiegsweg. Die sichtbare Figur fährt mit der Kabine. Wechselndes Lauftempo durch Beladung wird ausgeglichen.
- Automatische Tests für Abstand, Geschwindigkeit und Einstiegszeiten sowie neue Messwerte in den Spieltests.

## 0.2.4 · Umlaufende Kabinen

- Eigene offene Holzplattformen und zwei drehende Umlenkräder pro Anlage mit Grundmodul. Das leere Deck wechselt oben und unten waagerecht die Seite.
- Ein- und Ausstieg folgen der sichtbaren Biberposition. Die Fahrwege bleiben unverändert. Keine zusätzlichen Warteplätze oder Kapazitätsgrenzen.
- Schmale Schwellen ersetzen die festen Böden im neuen Schacht. Alte Stapel ohne Umkehrraum erhalten weiterhin statische Flächen.
- Spieltests für die Deckhöhe, leere Seitenwechsel und Darstellung nach dem Laden. Optionale Testkamera ausschließlich im Testbuild.

## 0.2.3 · Zwei Fahrgastetagen zwischen den Umkehrbereichen

- Neues 2 × 1 × 4-Grundmodul auf ebenem Boden oder in einer vorbereiteten Grube. Halte auf +1 und +2 ab Fundament.
- Verlängerung +1 verschiebt die obere Umkehr. Das bisherige Einblockmodul behält für ältere Spielstände seine Vorlagen-ID.
- Neue Bauvorschauprüfung, Übersetzungen für beide Bauteile sowie Tests für Grube, Treppenzugang, gesperrte Umkehr und bündige Plattformen.

## 0.2.2 · Durchfahrt und sichere Halte

- Keine regulären Ziele und keine Querverbindungen auf den beiden Plattformen. Ein- und Ausstieg erfolgen geradeaus. Seitenwechsel finden auf der Straße vor der Anlage statt.
- Beide normalen Wege eines Halts müssen fertig sein. Unvollständige Ebenen werden übersprungen. Ohne weiteren vollständigen Halt besteht keine Fahrt.
- Dynamische Verbindungen auf Basis fertiger Segmente und Wege. Neuaufbau bei Spielstandladen, gezielte Aktualisierung bei Bau und Abriss.
- Testfälle für direkte Zweipunktwege, fehlenden Rückweg, Wegabriss während der Fahrt und Stillstandszeit im Schacht.

## 0.2.1 · Ausstiegshöhe

- Die Oberflächen beider statischen Plattformen schließen am oberen Halt bündig mit dem Weg ab. Bei gestapelten Segmenten bildet dieselbe Fläche den Einstieg der nächsten Etage.
- Das Installationsskript überspringt unveränderte Dateien. Wegnetz, Fahrspuren und Spielstandformat bleiben gleich.

## 0.2.0 · 25.12.2026 · lokaler Prototyp

- Ein stapelbares Segment der Höhe 1 mit vier äußeren Wegeanschlüssen, zwei vertikalen Kanten und zwei ebenen Übergängen.
- Richtungsabhängige Fahrspur durch Bindito und IPathTransformer. Unnötige Querfahrten auf Zwischenebenen bei gleichwertigen Routen beseitigt.
- Eigene Timbermeshes und Testicon, gemeinsame Materialreferenzen für beide Fraktionen, lokalisierte Beschriftungen.
- Normales und getrenntes Testpaket. Automatisierte Weg-, Transport-, Erweiterungs- und Ladetests in getrennten Testsiedlungen.
- Baustellendarstellung auf ein statisches Basismodell korrigiert. Fraktionsgebundene Materialreferenzen ersetzt.

## 0.1 · Analyse

- Zielversion, offizielle Dokumentation, Kantenabgleich, Bauzustände und Stapelregeln untersucht. Symmetrischen Weggraphen als technische Rahmenbedingung dokumentiert.
