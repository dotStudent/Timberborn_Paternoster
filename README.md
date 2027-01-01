# Paternoster für Timberborn

Ein Aufzug für **Rustikalruten und Eisenzähne** auf **2 × 1 Feldern**. In einem Schacht geht es nach oben, im anderen nach unten. **Beide Längsseiten sind offen.** Jede Kabine nimmt bis zu vier Biber mit, auch wenn sie Waren tragen. Der Aufzug braucht weder Energie noch Personal.

**[Paternoster.zip herunterladen · Version 0.3.2](https://github.com/dotStudent/Timberborn_Paternoster/releases/download/v0.3.2/Paternoster.zip)** · [Zur Release-Seite](https://github.com/dotStudent/Timberborn_Paternoster/releases/tag/v0.3.2)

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

| Bauteil | Größe | Rohholz | Bretter | Metallblöcke | Wissenschaftspunkte |
|---|---|---:|---:|---:|---:|
| Paternoster – Grundmodul | 2 × 1 × 4 | 8 | 12 | 6 | 0 |
| Paternoster – Verlängerung +1 | 2 × 1 × 1 | 4 | 6 | 2 | 0 |

Ein Grundmodul mit zwei Verlängerungen kostet insgesamt **16 Rohholz, 24 Bretter und 10 Metallblöcke**. Beide Bauteile sind von Anfang an sichtbar. Du kannst sie ohne zusätzliche Forschung bauen, sobald die Materialien im Bezirk verfügbar sind.

**Jeder Zugang braucht zwei fertige Pfade nebeneinander**, je einen direkt vor jedem Schacht. Die zwei Pfadfelder kommen zur Grundfläche des Aufzugs hinzu.

Auf jeder Etage kannst du eine oder beide Längsseiten anschließen. Für beide Seiten brauchst du vier Pfadfelder. Ein einzelner Pfad auf jeder Seite reicht nicht. Die Biber können unten auf der Dorfseite einsteigen und oben auf der Gebäudeseite aussteigen. **Jede Fahrt wechselt die Etage.** Beide Seiten teilen sich die vier Plätze einer Kabine.

Auf Stegen erkennst du am Geländer, ob der Halt nutzbar ist. Sobald mindestens zwei Etagen vollständig angeschlossen sind, öffnet sich das Geländer vor beiden Schächten. Entfernst du einen der beiden Pfade, schließt es sich am verbleibenden Pfad wieder.

<p align="center">
  <a href="Paternoster-Oben.png"><img src="Paternoster-Oben.png" width="340" alt="Obere Umlenkung mit zwei Ketten und geöffnetem Steggeländer"></a>
  <a href="Paternoster-Unten.png"><img src="Paternoster-Unten.png" width="340" alt="Untere Umlenkung mit zwei versetzten Rädern und leerer Kabine beim Schachtwechsel"></a>
  <br>
  <em>Obere und untere Umlenkung. Die Biber steigen aus, bevor die leeren Kabinen die Seite wechseln.</em>
</p>

### Auf ebenem Boden ohne Grube

1. Setze das **Grundmodul** auf ebenes Gelände. Richte eine der beiden langen Seiten zu den geplanten Pfaden aus. Die Pfeile markieren die Fahrtrichtung der Schächte.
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

**Die Verlängerungen lassen sich ohne Hilfstreppe bis zur Spitze bauen.** Lass den unteren Halt für die Bauarbeiter zugänglich. Sie können von beiden Längsseiten aus arbeiten. Du kannst mehrere Verlängerungen auf einmal planen. Die Biber bauen sie von unten nach oben.

Für die Stege gilt weiter die normale Baureichweite. Baue jeweils die zwei Plattformen vor den Schächten und lege darauf gleich beide Pfade. Sobald die Etage erreichbar ist, können die Biber von dort aus weiterbauen. Auf ebenem Boden brauchst du weiterhin einen Zugang zum ersten Halt auf +1, etwa eine einzelne Treppe. Mit versenktem Grundmodul entfällt auch diese.

Die Kabinen fahren durchgehend. Pro Einstieg zählt die Ankunftsreihenfolge. Bei drei durchfahrenden Bibern kann am Zwischenhalt nur einer zusteigen. Wer keinen Platz für die ganze Strecke bekommt, wartet auf eine spätere Kabine. Oben und unten wechseln die Kabinen leer die Seite.

<p align="center">
  <a href="Paternoster-Baubeispiel.png"><img src="Paternoster-Baubeispiel.png" width="420" alt="Paternoster an einem mehrstöckigen Gebäude mit der oberen Umlenkrolle über dem höchsten Halt"></a>
  <br>
  <em>Baubeispiel aus Version 0.2.8. Über dem obersten Halt wechseln die leeren Kabinen die Seite.</em>
</p>

## Wenn etwas nicht funktioniert

| Problem | Prüfe zuerst |
|---|---|
| Der Mod fehlt in der Liste. | Liegen `manifest.json` und `Paternoster.dll` direkt unter `Mods\Paternoster`? Ein doppelter Ordner `Paternoster\Paternoster` verhindert die Erkennung. |
| Die Bauteile fehlen. | Ist **Paternoster (Prototype)** aktiv und wurde das Spiel neu gestartet? Suche unter **Pfade und Strukturen**. |
| Biber fahren an einer Etage vorbei. | Sind beide Pfade direkt vor der offenen Seite fertig und auf einer Halteebene? Ein einzelner Pfad reicht nicht. |
| Niemand benutzt die Anlage. | Prüfe mindestens zwei vollständige Halte, die Verbindung zum Bezirkszentrum und ein erreichbares Ziel. Andere Wege können günstiger sein. |
| Die Verlängerung lässt sich nicht platzieren. | Prüfe, ob beide Felder genau über demselben Aufzug liegen und die Ausrichtung übereinstimmt. |
| Die Verlängerung wird nicht fertig. | Ist das Modul direkt darunter fertig? Erreichen Bauarbeiter eine Längsseite? Sind Rohholz, Bretter und ab 0.3.2 auch Metallblöcke vorhanden? |

## Spielstände und Updates

- Sichere deinen Spielstand vor einem Update. Beende Timberborn und ersetze den bisherigen Mod-Ordner durch den gleichnamigen Ordner aus der neuen ZIP-Datei. Vermeide mehrere Kopien des Mods.
- Seit 0.3.2 brauchst du für den Bau Metallblöcke. Bereits begonnene Baustellen aus älteren Versionen wurden mit dem neuen Rezept noch nicht getestet.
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

`Paternoster.blueprint.json` definiert die Verlängerung. `build.py` leitet das Grundmodul daraus ab. `Paternoster.cs` verbindet die Halte und legt die Fahrspur fest. `Cabins.cs` steuert Kabinen, Ketten und Umlenkräder. `assets.py` erzeugt die sieben selbst entworfenen Timbermeshes und das Testicon. Materialnamen verweisen auf im Spiel vorhandene Materialien. Fraktionslisten, Übersetzungen und Manifest werden beim Build zusammengeführt. Generierte Binärdateien und lokale Protokolle sind von Git ausgeschlossen.
