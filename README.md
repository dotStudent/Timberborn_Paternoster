# Paternoster für Timberborn

Ein Aufzug für **Rustikalruten und Eisenzähne** auf nur **2 × 1 Feldern**. Eine Seite fährt nach oben, die andere nach unten. Die offenen Kabinen nehmen jeweils vier Biber mit, auch wenn sie Waren tragen. Der Aufzug braucht weder Energie noch Personal.

**[Paternoster.zip herunterladen · Version 0.2.8](https://github.com/dotStudent/Timberborn_Paternoster/releases/download/v0.2.8/Paternoster.zip)** · [Zur Release-Seite](https://github.com/dotStudent/Timberborn_Paternoster/releases/tag/v0.2.8)

> [!IMPORTANT]
> Dies ist eine Testversion für **Timberborn 1.1.2.9 unter Windows**. Probiere sie in einer neuen Testsiedlung oder mit einer Kopie deines Spielstands aus. Der Mod enthält eine C#-DLL. Lade ihn nur aus einer Quelle, der du vertraust.

## Installation

1. Lade oben **Paternoster.zip** herunter. Auf der Release-Seite findest du die Datei unter **Assets**. Die automatisch erzeugten Archive mit der Bezeichnung **Source code** enthalten nur den Quellcode.
2. Öffne in Timberborn im Hauptmenü **Mods → Lokale Mods durchsuchen**. Lass das Explorer-Fenster offen und beende das Spiel. Der Ordner liegt normalerweise unter `Dokumente\Timberborn\Mods`.
3. Öffne die ZIP-Datei und kopiere den enthaltenen Ordner **Paternoster** komplett in den geöffneten Mods-Ordner. Du brauchst keine zusätzlichen Programme zum Bauen des Mods.
4. Starte Timberborn, öffne **Mods** und aktiviere **Paternoster (Prototype)**. Starte das Spiel danach neu.
5. Öffne deine Testsiedlung. Im Baumenü **Pfade und Strukturen** findest du beide Bauteile.

So sollte der entpackte Ordner aussehen. Die beiden Dateien liegen direkt im Ordner `Paternoster`.

```text
Timberborn
└── Mods
    └── Paternoster
        ├── manifest.json
        ├── Paternoster.dll
        ├── Buildings
        ├── Localizations
        └── TemplateCollections
```

## Den ersten Aufzug bauen

| Bauteil | Größe | Baukosten | Forschung |
|---|---|---|---|
| Paternoster – Grundmodul | 2 × 1 × 4 | 8 Rohholz, 12 Bretter | 0 |
| Paternoster – Verlängerung +1 | 2 × 1 × 1 | 4 Rohholz, 6 Bretter | 0 |

**Jeder Halt braucht zwei fertige Pfade nebeneinander**, je einen direkt vor jedem Schacht. Beide Zugänge liegen auf derselben Seite. Die zwei Felder vor der Anlage kommen zur Grundfläche des Aufzugs hinzu.

<p align="center">
  <a href="Paternoster-Baubeispiel.png"><img src="Paternoster-Baubeispiel.png" width="420" alt="Paternoster an einem mehrstöckigen Gebäude mit Pfaden vor beiden Schächten und der oberen Umlenkrolle über dem höchsten Halt"></a>
  <br>
  <em>Die Pfade führen auf jeder Etage vor beide Schächte. Über dem obersten Halt wechseln die leeren Kabinen die Seite.</em>
</p>

### Auf ebenem Boden ohne Grube

1. Setze das **Grundmodul** auf ebenes Gelände. Drehe die offene Seite zu den geplanten Pfaden.
2. Baue direkt davor zwei Plattformen mit einer Höhe von einem Block. Lege oben auf beide je einen Pfad. Schließe diesen unteren Halt über eine Treppe an dein Wegenetz an.
3. Baue auf den beiden Pfadfeldern die nächste Plattformebene. Lege auch dort zwei Pfade und verbinde sie mit dem oberen Stockwerk.
4. Lass alles fertigbauen. Für einen ersten Test kannst du oben eine Baustelle anlegen, die nur über den Aufzug erreichbar ist. Die Biber wählen den Weg selbst.

### Einstieg auf Geländehöhe

Wenn du bereits eine Grube ausheben kannst, versenke das Grundmodul in einer **2 × 1 großen und einen Block tiefen Grube**. Dann liegen die unteren Pfade direkt auf dem Gelände. Für den oberen Halt reicht eine Plattformebene.

| Ebene des Grundmoduls | Auf ebenem Boden | In der Grube |
|---|---:|---:|
| Obere Umkehr, ohne Zugang | +3 | +2 |
| Oberer Halt mit zwei Pfaden | +2 | +1 |
| Unterer Halt mit zwei Pfaden | +1 | 0 |
| Untere Umkehr, ohne Zugang | 0 | −1 |

Alle Höhen beziehen sich auf das Gelände vor dem Aufzug.

### Weitere Stockwerke anschließen

Setze die **Verlängerung +1** bündig und in derselben Ausrichtung auf den Aufzug. Die obere Umkehr wandert um einen Block nach oben. Auf der frei gewordenen Ebene kannst du mit zwei Pfaden einen weiteren Halt einrichten. Für drei Obergeschosse mit Einstieg auf Geländehöhe brauchst du ein versenktes Grundmodul und zwei Verlängerungen.

Die Kabinen fahren durchgehend. Pro Einstieg zählt die Ankunftsreihenfolge. Bei drei durchfahrenden Bibern kann am Zwischenhalt nur einer zusteigen. Wer keinen Platz für die ganze Strecke bekommt, wartet auf eine spätere Kabine. Oben und unten wechseln die Kabinen leer die Seite.

## Wenn etwas nicht funktioniert

| Problem | Prüfe zuerst |
|---|---|
| Der Mod fehlt in der Liste. | Liegen `manifest.json` und `Paternoster.dll` direkt unter `Mods\Paternoster`? Ein doppelter Ordner `Paternoster\Paternoster` verhindert die Erkennung. |
| Die Bauteile fehlen. | Ist **Paternoster (Prototype)** aktiv und wurde das Spiel neu gestartet? Suche unter **Pfade und Strukturen**. |
| Biber fahren an einer Etage vorbei. | Sind beide Pfade direkt vor der offenen Seite fertig und auf einer Halteebene? Ein einzelner Pfad reicht nicht. |
| Niemand benutzt die Anlage. | Prüfe mindestens zwei vollständige Halte, die Verbindung zum Bezirkszentrum und ein erreichbares Ziel. Andere Wege können günstiger sein. |
| Die Verlängerung lässt sich nicht platzieren. | Prüfe, ob beide Felder genau über demselben Aufzug liegen und die Ausrichtung übereinstimmt. |

## Spielstände und Updates

- Sichere deinen Spielstand vor einem Update. Beende Timberborn und ersetze den bisherigen Mod-Ordner durch den gleichnamigen Ordner aus der neuen ZIP-Datei. Vermeide mehrere Kopien des Mods.
- Zum Deaktivieren öffne **Mods**, deaktiviere **Paternoster (Prototype)** und starte Timberborn neu. Verwende dann einen Spielstand ohne eingebaute Paternoster. Behalte für ältere Spielstände die passende Mod-Version.
- Das Laden mitten in einer Fahrt ist noch nicht abgesichert. Bei großem Andrang können sich Wartende auf dem Pfad optisch überdecken. Mehrere Aufzüge teilen sich keine Warteschlange. Die Wegfindung berücksichtigt ihre Auslastung bisher nicht.
- Alte Stapel aus Version 0.2.2 behalten feste Plattformen. Für umlaufende Kabinen ist ein Grundmodul ab Version 0.2.3 erforderlich.

---

## Für Entwickler

Für die Bezirksprüfung bleibt der Biber während der Fahrt logisch auf dem Einstiegsweg. Sein sichtbares Modell folgt der Plattform. Bei der Ankunft wechselt die Wegposition auf den Ausstiegsweg. Berechnet das Spiel dieselbe Strecke neu, wird die begonnene Fahrt fortgesetzt.

## Reproduzierbarer Build

Im Projektordner unter Windows mit lokalem Timberborn, Python 3.13 und .NET SDK 10. Der Build ruft Roslyn direkt mit Referenzen auf die lokal installierten DLLs auf. Keine Paketinstallation, kein Netzwerk, kein Unity-Projekt. Standardpfad ist `C:\Program Files (x86)\Steam\steamapps\common\Timberborn`. Für andere Installationsorte zuerst `$env:TIMBERBORN_DIR` auf das Verzeichnis von Timberborn.exe setzen.

```powershell
python -B build.py
python -B verify.py
.\Check-Circuit.ps1
.\Check-Landing.ps1
```

Der erste Befehl erzeugt Paternoster.zip und die DLL im vorhandenen Projektordner. Die Installation ist optional und schreibt nur die enthaltenen Dateien in den eigenen Mod-Ordner.

```powershell
python -B build.py --install
```

**Teststeuerung** ist nur mit `--probe` enthalten. Sie ist für automatisierte Tests in einer neu angelegten Siedlung reserviert. [Testprotokoll und Startparameter](TESTS.md) beachten. Nach Tests die normale Version installieren. Bei einem Spielupdate zuerst Commit und Spielversion dokumentieren und den Versionsabgleich in build.py erst nach erneuter API-Prüfung anpassen.

## Projekt

[Design](DESIGN.md) · [Architektur und Quellen](ARCHITECTURE.md) · [Testprotokoll](TESTS.md) · [Offene Arbeiten](TODO.md) · [Änderungen](CHANGELOG.md)

`Paternoster.blueprint.json` definiert die Verlängerung. `build.py` leitet das Grundmodul daraus ab. `Paternoster.cs` verbindet die Halte und legt die Fahrspur fest. `Cabins.cs` steuert die Darstellung von Kabinen und Umlenkrädern. `assets.py` erzeugt die fünf selbst entworfenen Timbermeshes und das Testicon. Materialnamen verweisen auf im Spiel vorhandene Materialien. Fraktionslisten, Übersetzungen und Manifest werden beim Build zusammengeführt. Generierte Binärdateien und lokale Protokolle sind von Git ausgeschlossen.
