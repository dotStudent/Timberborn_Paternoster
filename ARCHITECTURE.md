# Architektur und Machbarkeit

## Referenzinstallation

Steam für Windows, App 1062090, Build 27054605. `Timberborn_Data/StreamingAssets/Version.txt` und das Spielprotokoll melden 1.1.2.9-2ca4f6e-sw, Unity 6000.5.11f1. Installationspfad siehe README. .NET SDK 10.0.402, Python 3.13.3 und Git 2.18.0 waren vorhanden. Kein Unity-Editor am Standardpfad und kein Blender im Suchpfad erforderlich. Die Analyse nutzte das vorhandene Mono.Cecil aus dem lokalen Paketcache. Der Build braucht es nicht.

## Quellen und Versionsbindung

* [Offizielle Werkzeuge und Beispiele](https://github.com/mechanistry/timberborn-modding) und [Wiki](https://github.com/mechanistry/timberborn-modding/wiki). Das Wiki berücksichtigt auch den Experimental-Zweig. Maßgeblich für die Signaturen sind daher die lokalen DLLs.
* [Blueprints](https://github.com/mechanistry/timberborn-modding/wiki/Blueprints), [Ordner und Manifest](https://github.com/mechanistry/timberborn-modding/wiki/Mod-directory-structure), [Modelle](https://github.com/mechanistry/timberborn-modding/wiki/Assets), [Lokalisierung](https://github.com/mechanistry/timberborn-modding/wiki/Translations).
* [C# ohne Unity-Editor](https://github.com/mechanistry/timberborn-modding/wiki/Coding-basics), [Bindito und Komponenten](https://github.com/mechanistry/timberborn-modding/wiki/Timberborn-architecture), [Mod-Manager](https://github.com/mechanistry/timberborn-modding/wiki/Mod-management).
* Lokal untersucht wurden `StreamingAssets/Modding/Blueprints.zip`, das mitgelieferte ModTemplates-Beispiel und `Timberborn_Data/Managed`. Keine Spiel-DLL, Spielgeometrie oder Textur wird ausgeliefert.

## Bauzugang für Verlängerungen

Timberborn 1.1.2.9 berechnet in `ConstructionSiteAccessible` die niedrigste Arbeitsebene aus `CoordinatesAtBaseZ.z - 1`. Bei der Verlängerung liegt der höchste bisherige Halt wegen der oberen Umkehr zwei Ebenen unter der Baustelle. `PaternosterExtensionSpec` bindet nur für die Verlängerung einen eigenen `IConstructionSiteAccessProvider` ein. Auch das Spiel verwendet diese Schnittstelle in `WonderAccessProvider`.

`LiftConstructionAccess` verfolgt beide Schachtfelder bis zum Grundmodul. Nur eine lückenlose Folge fertiger, gleich ausgerichteter Teile ermöglicht tiefere Bauzugänge. Der `BlockObjectAccessGenerator` prüft begehbare Standorte ab dem ersten Halt. Unterhalb des normalen Bereichs akzeptiert die Mod die beiden Felder an jeder Längsseite. Ein zusätzlicher `INavMeshListener` überwacht die tieferen Felder während der Bauzeit. Das Spiel verwaltet Materiallieferung, Bauzeit und Tragfähigkeit. Diese Bauzugänge erlauben keine Fahrten auf unfertigen Teilen.

## Geländer auf Stegen

Die Blueprints beider Bauteile tragen `PaternosterEntranceSpec`. Ein `TemplateModule` ergänzt dort `LiftPathEntrance` als `IPathConnectionEnforcer`. Damit erkennt Timberborns `IConnectionService` für das dynamische Pfadmodell die Kante vom Pfad zum Schacht. Derselbe Mechanismus kommt im Spiel bei Toren zum Einsatz.

`LiftNetwork.Refresh` erfasst jeden fertigen Pfad auf einer Fahrgastetage separat. Jede Öffnung gilt nur für das Paar aus Pfad und benachbarter Schachtzelle in der gedrehten Bauausrichtung. Ändert sich eine Öffnung, aktualisiert `LateUpdateSingleton` das Modell des noch vorhandenen Pfads über `BlockObjectModelController.UpdateModel()`. Die Öffnungen werden beim Laden neu aufgebaut. Es entstehen keine zusätzlichen Navigationskanten oder Ziele in den Schächten.

## Bauhöhe und Halte

`build.py` erzeugt aus der Vorlage für die Verlängerung das Grundmodul `PaternosterStart`. Die acht Zellen belegen vier Schichten. Nur das unterste Paar benötigt Boden oder eine tragende Fläche. Das oberste Paar trägt weitere Gebäude. `LiftPlacement` prüft als `IBlockObjectValidator` in der Vorschau mit `IBlockService.GetBottomObjectAt` die beiden Zellen darunter. Eine Verlängerung muss vollständig auf demselben, gleich ausgerichteten Aufzug stehen. Ein neues Grundmodul darf keinen vorhandenen Schacht überbauen.

Für ein Fundament auf z und n fertige, lückenlos aufgesetzte Verlängerungen liegen die Umkehrbereiche bei z und z+3+n. Die möglichen Halte reichen von z+1 bis z+2+n. Die obere Umkehr wandert bei Fertigstellung einer Verlängerung um eine Ebene. Der unterste und der oberste Bereich gehören zum Bauvolumen. Die schmalen Schwellen im Rahmen lassen die beiden Schächte frei.

Die bisherige Vorlagen-ID `Paternoster1` bleibt erhalten. Zusammenhängende Stapel nur aus diesen alten Einheiten verwenden die bisherigen Grenzhöhen. Die Kompatibilitätserkennung setzt voraus, dass normale Bauregeln das Entfernen tragender Teile unter bereits fertigen Verlängerungen verhindern. Frei schwebende Verlängerungen etwa durch andere Mods wären von Altbauten nicht unterscheidbar.

## Vom Blueprint zur Bewegung

1. Der Build ergänzt je eine TemplateCollection mit `Blueprints#append`. Beide Fraktionen verwenden dieselben zwei Vorlagen. Es gibt keinen Arbeitsplatzeingang. Die statischen `EdgeGroups` sind leer. Es gibt weder `PathSpec` noch automatisch erzeugte Fußböden auf den Schächten.
2. Der gewöhnliche Weg, die gerade Treppe und die Wendeltreppe bieten nach außen halbe Kanten an. `NavMeshSource.UpdateConnectionBetweenNodes` verlangt zwei Angebote mit identischer Gruppen-ID. `RoadNavMeshGraph.ConnectNodes` trägt beide Richtungen ein. Eine halbe Kante allein ergibt keine Einbahnstraße. Die Treppen belegen für den oberen Anschluss eine zweite Ebene.
3. `LiftNetwork` verarbeitet `EnteredFinishedStateEvent` und `ExitedFinishedStateEvent`. Der Schlüssel der Anlage bleibt die gedrehte Position des ersten Wegfelds auf der lokalen +Y-Seite und die Richtung in den Schacht. Auf jeder Etage prüft die Mod alle vier Zugangsfelder einzeln. Eine Lücke im Schacht trennt die Anlage.
4. Über `INavMeshService.AddEdge` und `RemoveEdge` ändert die Mod nur die betroffenen Verbindungen zwischen jeweils zwei aufeinanderfolgenden vollständigen Halten. Die Suchkante verbindet das untere Wegfeld der Aufwärtsseite mit dem oberen der Abwärtsseite und umgekehrt. Eine rein vertikale Kante zwischen den Straßen würde durch die Decke der normalen Plattform gesperrt. Die Schachtpositionen selbst fehlen im Weggraphen. Ein Biber kann daher keine der Plattformen als reguläres Ziel wählen.
5. Bindito registriert im Game-Kontext einen `IPathTransformer`. Auf der tatsächlichen Fahrt bleibt der Biber auf derselben Schachtseite. Er geht vom Zugang in den Schacht, fährt senkrecht und tritt geradeaus auf das Feld davor. Eine seitliche Korrektur des Ziels erfolgt dort. Bei mehreren aufeinanderfolgenden Fahrten im selben Schacht entfällt der Zwischenausstieg. Bei Wegen mit nur zwei Knoten und beim Übergang vom Gelände zum Straßenweg kann die Gruppenkennung fehlen. Der Transformer erkennt die Fahrt dann am aktiven Paar der beiden Wegkoordinaten.
6. Es gibt keine zusätzlichen gespeicherten Zustände, keine Harmony-Patches und keinen eigenen Tick für Biber. Das Spiel erzeugt beim Laden die Fertigstellungsereignisse erneut. Die Teststeuerung ist nur im separaten Probe-Build enthalten.

## Einzelzugänge ab 0.3.3

Bei einem Übergang vom Straßen- zum Geländenetz kann die Spielroute die Zielebene überspringen und direkt wieder umkehren. Die zweite Kante kann dabei als normaler Fußweg markiert sein. `LiftPathTransformer` prüft die tatsächliche Kantengruppe im Verbindungsverzeichnis und ersetzt den Umweg nur bei übereinstimmender Anlage und registrierter Direktverbindung. Ein nötiger Wechsel der Schachtseite erfolgt auf dem Steg. Die Korrektur erzeugt keine neue Verbindung auf derselben Ebene.

Ein fertiger Pfad, ein regulärer ebener Schritt im Geländenetz oder eine freie Standfläche auf Gelände bzw. einem fertigen begehbaren Boden kommen als Zugang infrage. Die Prüfung einzelner Böden ohne Nachbarn liest die interne Blueprint-Eigenschaft `BlockObjectNavMeshSettingsSpec.GenerateFloorsOnStackable` per Reflection. Die Mod merkt sich die betroffenen Felder und die Ebene darunter. Änderungen im Navigationsnetz markieren betroffene Anlagen. Der nächste `LateUpdateSingleton` berechnet sie außerhalb der Benachrichtigung neu.

Zwei benachbarte, miteinander verbundene Felder erlauben Fahrten in beiden Richtungen. Nur vollständige Pfadpaare erhalten Straßenkanten. Ein Halt auf freier Fläche erhält Geländekanten. Dabei bleiben die direkten Straßenverbindungen zwischen vollständigen Halten bestehen.

`RoadSpillFlowFieldGenerator` verwendet `TerrainNavMeshGraph.GetCheapNeighbors`. Die installierte Version zählt nur Verbindungen mit Kosten bis 1. Ab 0.3.5 kostet eine beidseitige Geländekante unabhängig von der Höhe einen Schritt. Das kann auch die Routenwahl im Gelände beeinflussen. Die Straßenkosten und die Kabinengeschwindigkeit bleiben unverändert.

Innerhalb einer zusammenhängenden Anlage verbindet `LiftNetwork` jeden begehbaren Halt ohne vollständiges Pfadpaar direkt mit den nächstgelegenen vollständigen Pfadpaaren darunter und darüber. So verbraucht eine Fahrt auch bei vielen Zwischenhalten nur einen Geländeschritt. Die Verbindungen zwischen benachbarten Haltepaaren bleiben erhalten. Bei einer Lücke oder einem neuen Grundmodul beginnt die Suche neu. Für einen Einzelzugang rechnet `LiftNavigation.FindRoadToTerrainPath` ebenfalls einen Schritt auf die Geländereichweite an. Die Auswahl der günstigsten Einwegfahrt berücksichtigt die tatsächliche Höhe.

Ein Standplatz ohne direkt begehbares Nachbarfeld verschwindet normalerweise aus dem Geländenetz. Eine Geländekante vom Feld zu sich selbst hält ihn für die Dauer der Verbindung als Standort gültig. Diese Kante erreicht keine andere Zelle und zählt weder als Bodenbeleg noch als Fahrstrecke.

Bei nur einem erreichbaren Schacht erzeugt `LiftNetwork` gerichtete Fahrten zwischen den jeweiligen Feldern desselben Schachts. Diese Fahrten stehen außerhalb des symmetrischen Weggraphen. `LiftNavigation` in `Transfers.cs` versucht zuerst die unveränderte Spielroute. Falls diese fehlt, sucht die Mod nach einer Kombination aus gerichteten Fahrten und vom Spiel bestätigten Gehstrecken. Für die Bewegung entstehen die gleichen Einstiegspunkte, Schachtgruppen und Ausstiege wie bei regulären Fahrten. Ein oberer Steg kann den Umstieg zum Abwärtsschacht ermöglichen. Die Bezirkssuche nach reinen Straßen bleibt unverändert.

Die geprüfte Spielversion bietet keinen öffentlichen Filter für gerichtete Kanten. Ein Bindito-`IProvisionListener` ergänzt daher bei `Accessible`, `Walker` und `PositionDestinationFactory` den Dienst im privaten Feld `_navigationService` per Reflection. Die Abhängigkeit ist versionsgebunden. Die Mod verändert keine Spieldateien, verwendet kein Harmony und speichert keine Routentabelle im Spielstand. Die Ermittlung des Gestrandet-Status bleibt beim Spiel.

## Beidseitige Halte ab 0.3.0

Zwischen aufeinanderfolgenden nutzbaren Höhen werden alle Kombinationen der vollständigen Seitenpaare verbunden. Es gibt keine horizontale Schachtkante. Eine Fahrt in ein anderes Stockwerk und eine zweite Fahrt zurück sind weiterhin zwei gültige Etagenwechsel. Der Aufzug sperrt keine regulären Umwege im übrigen Netz.

`LiftDirections` kodiert in jeder Gruppe die feste Schachtausrichtung und beide Zugangsrichtungen. Bei Talfahrt vertauschen sich die Rollen von oberem und unterem Zugang. Der Transformer fasst Fahrten im selben Schacht zusammen und behält die erste Einstiegsseite und die letzte Ausstiegsseite. `LiftBoarding` verwendet beide Richtungen getrennt für Wartepunkt, Kabinenkante und Zielweg. Die Plätze beziehen sich auf das Koordinatensystem der Kabine. Beide Seiten nutzen dieselbe Buchungsliste.

## Ketten und Lager ab 0.3.1

Zwei versetzte Ketten laufen auf vier Rädern. Als mechanische Referenz diente die [Animation von RokerHRO](https://commons.wikimedia.org/wiki/File:Paternoster_animated.gif). Alle Bauteile wurden für die Mod modelliert. Zwei Bolzen sitzen an diagonal gegenüberliegenden Ecken der Kabine. Ihre lokalen Positionen sind (+0,385, −0,022, +0,45) und (−0,385, −0,043, −0,45). Räder und Lager übernehmen den jeweiligen Versatz.

Pro Kabinenabstand wird eine ganze Zahl an Kettengliedern eingeplant. Jeder Kabinenbolzen trifft damit ein Gelenk. Ein Glied wird auf der Geraden und im Bogen jeweils zwischen zwei Gelenken ausgerichtet. Die Länge folgt der Sehne, die Animation simuliert keine Kräfte. Beide Ketten eines Stapels teilen ein dynamisches Unity-Mesh. Dreieckslisten, UVs und Farben bleiben konstant. Die Geometrie wird beim Neubau der Anlage und beim Entladen freigegeben.

## Kabinenumlauf ab 0.2.4

* Die neue Datei `Cabins.cs` enthält den Umlauf. Bei Bau- und Abrissereignissen meldet `LiftNetwork` die betroffene Säule an `LiftAnimation`. Die Darstellung wird in `ILateUpdatableSingleton.LateUpdateSingleton` auf dem Hauptthread erzeugt. Wegänderungen allein lösen keinen Neuaufbau aus. Mehrere Ereignisse einer Säule während des Ladens werden zusammengefasst.
* `IAssetLoader.Load<BinaryData>`, `TimbermeshReader.ReadFromStream` und `StaticMeshBuilder.BuildMesh` laden je eine eigene Plattform und ein eigenes Rad. Die Instanzen teilen Geometrie und Spielmaterial. `ILevelVisibilityService` gibt die sichtbare Höhe vor. `Unload` entfernt die Instanzen und die selbst erzeugten Meshes.
* Der lokale Nullpunkt liegt am unteren Einstieg des Aufwärtsschachts. Die lokale X-Achse zeigt zur Gegenfahrbahn und Z nach außen. Auf zwei vertikalen Geraden und zwei Halbkreisen mit Radius 0,5 bleiben die Kabinen aufrecht. Bei Förderhöhe h beginnen die Bögen seit 0.3.1 bei −0,425 und h+1,14. Der Kabinenboden erreicht −0,925 und h+1,64. Die Unterkante der tiefsten Kabine liegt über dem Fußrahmen. Die Oberkante des höchsten Geländers liegt unter dem Dach.
* Seit 0.2.5 bestimmt `Circuit.cs` aus der gemeinsamen Spielzeit `Time.timeAsDouble`, der Umlauflänge und der Kabinennummer die Position. Nachbarn haben stets den Abstand Umlauflänge / Kabinenzahl entlang der Kette. Die Anzahl ist der ganzzahlige Anteil der Umlauflänge geteilt durch 1,65. Die Umlenkungen sind Teil derselben Strecke. Der Fahrgast hat keinen Einfluss auf die Kabinenposition.
* `Boarding.cs` bindet `Walker.StartedNewPath` für bestehende und neu erzeugte Charaktere. Für Wege mit einem modernen Aufzug erhält der spielinterne `PathFollower` über `StartMovingAlongPath` eine eigene Liste mit zusätzlichen Wegpunkten. Der Weggraph und die ursprünglichen Ziele bleiben erhalten. Altanlagen verwenden weiter ihre bisherigen Wege.
* Der Wartebereich liegt auf dem Weg zwischen 0,5625 und 0,53125 Blöcken vor der Schachtmitte. Der erste Schritt ist bewusst sehr langsam. Sobald `PathFollower.MovedAlongPath` die Ankunft meldet, plant `Gate` die nächste Durchfahrt. Die Berechnung verwendet die Spielzeit und `ITickService.TickIntervalInSeconds` wie der lokale `PathFollower`. Der Biber überquert die feste Schwelle in 0,04 Spielsekunden und erreicht bei Durchfahrt der Kabine deren Kante bei 0,42.
* Die Simulation benötigt vom Einstieg bis zum Ziel die Höhenänderung geteilt durch 1,15 Spielblöcke pro Spielsekunde. Währenddessen bleibt die logische Position auf dem Einstiegsweg. Der `PathFollower` legt dazu 0,375 Blöcke innerhalb dieses Feldes zurück und wechselt zum Ausstieg mit dem im Spiel vorgesehenen Geschwindigkeitswert `float.MaxValue`. So vermeidet der Mod ungültige Bezirkspositionen in den Gebäudezellen. Der echte Weg endet erst nach dem Ausstieg. `Ride` liefert die Geschwindigkeiten über `IReadOnlyList<PathCorner>` und gleicht Änderungen von `WalkerSpeedManager.GetWalkerSpeedAtCurrentPosition` pro Bewegungsschritt aus. Weitere Wegpunkte halten das Abbremsen am Ziel außerhalb der Fahrt.
* Die Anzeige folgt mit `CharacterModel.Position` und `CharacterModel.Rotation` derselben Spielzeit wie die Kabine. Beim Ein- und Aussteigen legt der Biber je 0,18 Höhenblöcke diagonal zurück. Seine Füße bleiben bis zur Ausstiegskante auf Deckhöhe. Die Darstellung endet nach der Schwelle, bei einem neuen Weg oder wenn die Säule ihre Geometrie ändert. Eine Beförderung ist keine Warenbuchung durch die Mod. Das Spiel führt die Lieferung aus. Beim Entladen meldet die Mod die gespeicherten Walker ab, da der Komponentencache bereits fehlen kann.

* Bei einer erneuten Routenberechnung vergleicht `Ride.Resume` den ersten Fahrtabschnitt der neuen Route mit dem gerade befahrenen Abschnitt. Bei identischen Endpunkten, Richtung, Umlauflänge und Halteposition übernimmt die Mod den Eintrittszeitpunkt, den letzten Simulationsschritt und den verbleibenden Abschnitt. Das Spiel beginnt die neue Liste mit dem nächsten Wegpunkt.
* Bei einem Zielwechsel während der Fahrt steht der logische Walker zunächst noch am Einstieg. Würde er sofort der neuen Route folgen, spränge sein Modell aus der Kabine zurück. Deshalb sucht `Ride.FinishCrossing` vom gebuchten Ausstieg aus einen Weg zum letzten Wegpunkt des neuen Auftrags. Solange die Anlage unverändert ist, der Walker am erwarteten Einstiegsfeld steht und der Anschlussweg existiert, übernimmt `Ride.Resume` die Restfahrt samt Platz. `AppendRoute` hängt den Anschlussweg an und behandelt weitere Fahrten wie gewöhnlich. Vor dem Einstieg kann der Biber seine Reservierung aufgeben. Bei abgerissenem Ausstieg, geänderter Anlage oder unerreichbarem Anschluss bleibt die neue Spielroute maßgeblich.

* Ab 0.2.6 unterscheidet die Mod zwischen dem Wechsel des logischen Wegfelds und dem sichtbaren Ausstieg. `PathFollower` kann der sichtbaren Figur einen Simulationsschritt voraus sein. Nach dem Wechsel zum Zielweg markiert `Ride.Moved` den Abschnitt als `Landed`. Beim anschließenden `Walker.StartedNewPath` bleibt die Darstellung bis zum Ende der Ausstiegsschwelle aktiv. Wird sofort eine weitere Fahrt geplant, übernimmt sie die verbleibende Darstellung über `Gate.Finishing`. Bei Tod und Entladen wird die Darstellung verworfen.

### Platzvergabe ab 0.2.8

* Jede zusammenhängende Anlage erhält beim Aufbau ein eigenes `CabinBookings`. Alle Halte beider Spuren verwenden dasselbe Objekt. Die erste Meldung am Wartepunkt entscheidet über die Reihenfolge je Einstieg. Die Planung berücksichtigt 0,26 Spielsekunden zum Sammeln und 0,36 zum Vortreten.
* Für eine Durchfahrt zum Zeitpunkt t am Kettenweg s bezeichnet der ganzzahlige Wert (t × Geschwindigkeit − s) / Kabinenabstand dieselbe Kabine auf allen durchfahrenen Ebenen. Die Kennung wechselt nach einem vollständigen Umlauf. Eine Reservierung umfasst einen der vier Plätze vom Einstieg einschließlich bis zum Ausstieg ausschließlich. Getrennte Strecken können denselben Platz nutzen. Die Gegenrichtung liegt auf einem eigenen Abschnitt der Kette.
* Die Suche beginnt frühestens bei der zuletzt vergebenen Durchfahrt am selben Eingang. Sie überspringt volle Kabinen, bis ein Platz über die gesamte Strecke frei ist. Bei unveränderter Route übernimmt `Ride.Resume` die Reservierung. Ein Abbruch gibt sie frei. Beendete Fahrten entfernt die nächste Platzanfrage. Reservierungen bleiben im Arbeitsspeicher.
* Die zwei Spalten liegen bei ±0,155 und die Reihen bei ±0,135 relativ zur Kabinenmitte. Die nächste Gruppe tritt zur Kante vor. Weitere Gruppen teilen sich den hinteren Teil des Wegfelds.

## Grenzen

Die reguläre Wegfindung übernimmt die Ziele. Änderungen während einer Fahrt behandelt Timberborn über `NavMeshObserver` und den nächstgelegenen begehbaren Punkt. Das kann zu einer sichtbaren Positionskorrektur führen. Eine Rückkehr zum ursprünglichen Einstieg ist dabei nicht garantiert.

Die Suchkosten des symmetrischen Graphen können insbesondere bei vielen Halten über der tatsächlichen Fahrzeit liegen. Vorschau, Dachwege, fremde Wegtypen und das Laden mitten in einer Fahrt benötigen weitere Tests. Der Build ist auf die geprüfte numerische Version festgelegt.
