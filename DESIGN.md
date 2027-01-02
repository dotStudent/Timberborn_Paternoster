# Paternoster · Designentscheidungen

## Verbindliches Ziel

* Tragende Grundfläche 2 × 1. Das kleinste Grundmodul ist vier Blöcke hoch. Von unten nach oben folgen untere Umkehr, untere Fahrgastetage, obere Fahrgastetage und obere Umkehr. Das ergibt zwei mögliche Halte mit einem Block Höhenunterschied.
* Beide Fahrgastetagen dienen je nach Fahrtrichtung zum Ein- und Aussteigen. Die zwei Umkehrbereiche gehören allein dem Kabinenumlauf. Auf ebenem Boden liegen die Halte bei +1 und +2. Eine vorbereitete Grube von einem Block Tiefe verschiebt sie auf 0 und +1.
* Jede fertige Verlängerung +1 verschiebt die obere Umkehr einen Block nach oben. Der bisherige Umkehrbereich wird zur möglichen Fahrgastetage. Höhere Verlängerungen +2 und +3 ohne Zwischenhalt bleiben ein späteres Ziel.
* Für den Ausbau können Bauarbeiter ab Höhe des ersten Halts an beiden Längsseiten arbeiten. Bauzeit und Materialkosten gelten pro Verlängerung. Für Stege und andere Gebäude gilt weiterhin die normale Baureichweite.
* Beide Längsseiten sind offen. Lokal X=0 fährt aufwärts, X=1 abwärts. Ein- und Ausstieg können auf unterschiedlichen Seiten liegen. Jede Fahrt wechselt die Etage. Ein direktes Durchqueren auf gleicher Höhe und ein Schachtwechsel innerhalb der Anlage sind ausgeschlossen. Drehung ja, Spiegelung nein.
* Ab 0.3.3 genügt pro Schacht ein begehbares Feld auf einer der beiden Längsseiten. Ein einzelner Pfad öffnet sein Geländer unabhängig vom Nachbarfeld. Auch pfadlose Felder ermöglichen Fahrten. Die Mod verlangt keinen Rückweg und greift nicht in die Warnung für gestrandete Biber ein. Alle Seiten teilen sich dieselben vier Plätze pro Kabine.
* Nur fertiggestellte, bündig ausgerichtete Segmente bilden eine Anlage. Kein Überspringen von Lücken. Kein eigener Kopf- oder Fußbau. Tragfähigkeit bleibt von einer Verbindung unabhängig.
* Die normale Wegfindung und der Warentransport bleiben zuständig. Kein Arbeiter, Strom, Treibstoff, Zeitplan, Schalter oder eigener Fahrgastzustand. Bots sollen denselben Weg verwenden.
* Die richtungsabhängige Bewegung ist verbindlich. Der interne, symmetrische Weggraph ist eine technische Einschränkung der getesteten Version. Die Zuordnung zum Schacht erfolgt vor der Bewegung.
* Offene Kabinen bleiben waagerecht. Oben wechselt eine leere Kabine vom Aufwärts- zum Abwärtsschacht, unten in Gegenrichtung. An den Endhalten muss der letzte Fahrgast die Kabine verlassen haben, bevor sie weiter zur Umkehr fährt. Die Fahrwege enden auf der jeweiligen Etage.

## Synchronisation der Kabinen

* Bei unveränderter Anlage haben alle Plattformen eine feste Position an zwei synchron umlaufenden Ketten. Zwei diagonal versetzte Bolzen verbinden die waagerechten Plattformen mit den Ketten. Die Anzahl der Plattformen hängt ausschließlich von der Förderhöhe ab. Mindestabstand entlang der Kette 1,65 Blöcke, gemeinsame Geschwindigkeit 1,15 Blöcke pro Spielsekunde. Die Simulation kann pausiert werden.
* Am Einstieg wartet der Biber auf der Wegseite bis zur nächsten passenden Durchfahrt. Die Plattform steht zu keinem Zeitpunkt für den Ein- oder Ausstieg still. Der Biber setzt beim Passieren der Kante über und verlässt den Schacht vor der Umkehr. Das gilt auch mit Waren.
* Die Kapazität beträgt vier Fahrgäste pro Plattform in einer 2×2-Anordnung. An jedem Eingang gilt die Ankunftsreihenfolge. Ein Biber reserviert seinen Platz für die gesamte Fahrt. Am Zwischenhalt können nur freie Plätze vergeben werden. Weitere Biber warten auf die nächste passende Kabine. Weder Überholen noch Nachspringen oder Zusatzplattformen sind zulässig.

## Vorläufige Testwerte

### Durchsatz einer Anlage mit drei Obergeschossen

Rechenbeispiel für 300 Biber mit einem gemeinsamen Ausgang auf Ebene 0. Bei der installierten Version 1.1.2.9 ist der schnellste normale Knopf in `UI.zip` unter `Game/SpeedControlPanel` mit `Speed7` belegt. `GameSpeedThrottler` skaliert ab 200 Figuren laut `Configurations/GameSpeedThrottler.blueprint.json` mit 0,4. `SpeedManager.ScaleSpeed` ergibt damit 1 + (7 − 1) × 0,4 = 3,4. Zehn reale Sekunden entsprechen bei voller Simulationsleistung 34 Spielsekunden.

Mit sieben Kabinen und 1,15 Blöcken pro Spielsekunde beträgt der Abstand zweier Durchfahrten 1,439 Spielsekunden. Bei 0,6 Spielsekunden Vorlauf und Ein- und Ausstieg an den Schwellen bleiben je nach Startphase 22 oder 23 nutzbare Ankünfte unten. Bereits 23 × 13 = 299 wäre zu wenig. 22 × 14 = 308 reicht rechnerisch. Bei 1,2 Spielsekunden Vorlauf können es nur 21 Ankünfte sein, dann sind 15 Plätze nötig. Die Rechnung setzt verfügbare Biber an den drei Zugängen und eine optimale Nutzung der Plätze voraus. Sie enthält keine Laufwege von den Arbeitsplätzen oder zum Gebäudeausgang.

Mit vier Anlagen und je vier Plätzen stehen bei gleichmäßiger Verteilung rechnerisch 16 Plätze pro gemeinsamer Durchfahrt zur Verfügung. Beim Modellversuch mit 25 startbereiten Bibern pro Obergeschoss und Anlage, 1,2 Spielsekunden Vorlauf und 100 Startphasen betrug die längste Zeit bis zum letzten Ausstieg 8,86 reale Sekunden. Die Wegfindung garantiert keine gleichmäßige Verteilung auf vier Anlagen.

### Baukosten und Wegkosten

Das Grundmodul kostet 8 Rohholz, 12 Bretter und 6 Metallblöcke in [build.py](build.py). Vier Metallblöcke entfallen auf die vier gelagerten Räder und zwei auf die Ketten. Eine Verlängerung benötigt 4 Rohholz, 6 Bretter und 2 Metallblöcke in [Paternoster.blueprint.json](Paternoster.blueprint.json). Sie verlängert beide Ketten und versetzt die vorhandene obere Umkehr. Das Rezept verwendet für beide Fraktionen das Spielgut `MetalBlock`. Beide Bauteile sind ohne Forschung verfügbar.

Die Verfügbarkeit von Metallblöcken bestimmt den Bauzeitpunkt. Für den Aufzug ist keine eigene Forschung und keine Prüfung auf eine örtliche Schmelzhütte vorgesehen. Auch angelieferte Metallblöcke können verbaut werden.

Für die Baureichweite zählt eine durchgehende Fahrt vom Pfad zum begehbaren Ausstieg als ein Geländeschritt (`LiftDirections.TerrainStep`). Die Höhe und die Zahl der passierten Zwischenhalte spielen dabei keine Rolle. Die Biber brauchen weiterhin einen erreichbaren Arbeitsplatz. Die Mod erzeugt weder Standflächen noch Rückwege.

Bei Straßenverbindungen und der Auswahl zwischen Einwegfahrten kalkuliert die Suche in [Paternoster.cs](Paternoster.cs) und [Transfers.cs](Transfers.cs) mit 1,25 pro Ebene und zwei Schritten für Ein- und Ausstieg. Die Fahrgeschwindigkeit in [Circuit.cs](Circuit.cs) ist davon unabhängig. Die Suche kennt die konkrete Wartezeit am Schacht noch nicht.
