# Testprotokoll

## 0.3.6 · Zielwechsel während der Fahrt

Timberborn 1.1.2.9, Rustikalruten auf Plains. `-paternosterTest -tripleLift -largeDeck -redirectLift` schickt vier Biber aufwärts und vier abwärts. Nach zwei, vier, sechs bzw. acht von zwölf Höhenblöcken wechselt das Laufziel auf ein Feld der ursprünglichen Etage. Der Test beobachtet jeden Biber vom Zielwechsel bis zur Ankunft. Er prüft die bestehende Platzreservierung bis zum Ausstieg, die neue Fahrt auf der Gegenstrecke und die sichtbare Höhe zwischen zwei Bildern. Die Probe ändert die Ziele über `Walker.GoTo`.

* Lauf 102 vor der Korrektur. Alle acht Zielwechsel unterbrachen die Fahrt. Acht vertikale Sprünge, keine vollständige Hin- und Rückfahrt. Die reine Messung des Kabinenabstands blieb unauffällig, weil die Modelle den Schacht sofort verließen. Daher prüft der neue Test auch die Höhenänderung unabhängig von der Position im Schacht.
* Läufe 103 und 104 während der Entwicklung. Sieben bzw. acht vollständige Hin- und Rückfahrten. Vor der Startaufstellung hatten Biber bereits selbstständig Plätze reserviert. Die Probe unterbindet im kontrollierten Versuch jetzt autonome Aufträge vor dem Aufbau und bricht bei Vorbuchungen ab.
* Lauf 105 mit bereinigter Startaufstellung. Alle acht behielten ihre Reservierung, stiegen aus und fuhren über den anderen Schacht zurück. 16 Einstiege, acht übernommene Reservierungen, keine gemessenen Sprünge oder Abweichungen zur Kabine.
* Lauf 106 im ursprünglichen Lagerhaus-Testspielstand `DeckPending` mit aktiver KI und Trinkwasser wie bei Lauf 100. Das Lagerhaus wurde fertig, beide Straßenrichtungen und die Bezirkszuordnung stimmten. 32 Einstiege, keine gemessenen Abstandsfehler.
* Läufe 107 und 108 mit `-stagedLift -bothLift -rushLift -liftSpeed300`. Nach teilweisem Pfadabbau führte die Route von Höhe 3 über 5 auf Höhe 4. Die Rückkante hatte die normale Gehgruppe und wurde diagonal geglättet. Ab Lauf 109 fährt der Biber bei derselben Abfrage direkt von 3 nach 4. Lauf 109 erfasste zudem zwei Sprünge beim Versetzen eines bereits fahrenden Testbibers zur Startaufstellung. Die Probe unterbindet Vorbuchungen jetzt auch vor diesem Gruppentest.
* Lauf 110 brach vor dem Gruppentest ab, weil der globale Zähler auch fremde oder bereits vergangene Reservierungen erfasst. Lauf 111 prüfte die aktuell teilnehmenden Biber vor der Aufstellung. Drei Gruppen mit je neun Bibern kamen vollständig an. 48 Straßenrouten und 16 Geländerprüfungen bestanden. Höchstens vier Biber in einer Kabine, kein verlorener Platz, kein verfrühter Einstieg, kein Sprung.
* Lauf 112 mit `-tripleLift -largeDeck -redirectLift -manyStops -repeatRedirect`. Elf Zwischenhalte, acht Zielwechsel und acht zusätzliche Wegaktualisierungen während derselben Fahrten. Alle acht Biber beendeten ihre Hinfahrt und nutzten den anderen Schacht für die Rückfahrt. 16 Einstiege, 16 fortgesetzte Reservierungen, keine Sprünge oder Abstandsfehler.
* Lauf 113 im Spielstand `DeckPending` nach beiden Korrekturen. Lagerhaus fertig, Anschluss in beide Richtungen bestätigt. 46 Einstiege, keine Abstandsfehler und keine besetzten Umlenkungen. Ob die damaligen sieben Messungen aus Lauf 100 dieselbe Ursache hatten, lässt sich anhand des alten Protokolls nicht nachweisen.

Geprüft mit `python -B verify.py run105.log run106.log run111.log run112.log run113.log`, `Check-Circuit.ps1` und `Check-Landing.ps1`. Das reguläre Paket ohne Teststeuerung wurde zweimal identisch gebaut und lokal installiert. SHA-256 `EC33D3D5D93FE0209869A6531ACC77AE3AD25017522C75C8E033473E7450161F`.

## 0.3.5 · Bauen zwölf Blöcke über dem Einstieg

Timberborn 1.1.2.9, Rustikalruten auf Plains. Die Teststeuerung stellt den Paternoster, die Stütze und eine 5 × 5 große Metallplattform bereit. Auf der Plattform legt sie nur einen Bauauftrag an. Die reguläre KI wählt die Biber, transportiert das Material aus dem Bezirkszentrum und erledigt die Bauarbeiten. Der Einstieg liegt auf Höhe 3, die Baufläche auf Höhe 15. Oben gibt es während des Baus keine Pfade und keine Treppe.

* Lauf 93 mit `-paternosterTest -tripleLift -largeDeck`. Keine Zwischenhalte. Der Große Stapel (3 × 3) wurde mit sechs Stämmen gebaut. Nach der Fertigstellung meldete das Spiel erwartungsgemäß den fehlenden Betriebsanschluss.
* Lauf 94 mit zusätzlich `-warehouse -manyStops`. Das Große Lagerhaus (3 × 3, zwei Blöcke hoch) steht mittig mit einem freien Rand. Elf Zwischenhalte ohne Pfad. Alle geprüften Arbeitspositionen waren erreichbar. Beim Zeitlimit des ersten Laufs waren 60 Stämme und 76 Bretter aus dem Vorrat entnommen. Der Test speicherte die offene Baustelle automatisch. Für eine durchgehende Wiederholung ist die Laufzeit jetzt länger.
* Lauf 95 mit denselben Parametern und `-settlementName PaternosterTest16936 -saveName DeckPending`. Eine Kopie des automatischen Testspielstands aus Lauf 94 wurde geladen. Die Biber holten die vier fehlenden Bretter und stellten das Lagerhaus fertig. Die Wegeprüfung ergab je eine durchgehende Fahrt aufwärts und abwärts. Erst nach dem Bau setzte der Test die beiden Pfade vor den Schächten.
* Lauf 96 mit `-paternosterTest -strandedLift -aboveLanding -tallLift`. Am einzelnen Aufwärtsschacht gibt es zwölf Ebenen über dem Einstieg genau einen Arbeitsplatz und keinen Rückweg. Zwei Biber erledigten den Bau und erhielten beide die normale Warnung „Gestrandet“.
* Läufe 97 und 98 zur Kontrolle des Betriebsanschlusses. Bei einer Testabfrage ohne vorberechnete Route löste `FindRoadPath` in Lauf 97 nach Bauabschluss einen Fehler aus. Lauf 98 prüfte die tatsächliche Zuweisung über `DistrictBuilding.District` und `InstantDistrict`. Beide zeigten nach dem Verlegen der Pfade auf das richtige Bezirkszentrum. Für die zusätzliche Straßenprüfung liegt die Türschwelle des Lagerhauses auf Feld (130, 147, 15) bereits im Gebäude. Das Pfadfeld unmittelbar davor liegt auf (130, 146, 15).
* Lauf 99 mit `-paternosterTest -strandedLift -tallLift`. Der Auftrag liegt auf dem einzigen Ausstiegsfeld. Das Spiel findet keinen Arbeitsplatz. Trotz erreichbarer Etage und vorhandener Vorräte blieb der Auftrag über 2.300 Bilder offen. Kein Biber stieg ein.
* Läufe 100 und 101 wiederholen Lauf 95 mit zusätzlichem Trinkwasser für die Siedlung. Das Lagerhaus wurde beide Male fertig. Nach dem Pfadbau bestätigten beide Prüfungen die reguläre und die sofortige Bezirkszuordnung sowie die Straßenroute in beiden Richtungen bis zum Pfadfeld vor dem Eingang (`PositionedEntrance.Coordinates`). Das gelbe Fragezeichen bedeutet, dass noch keine Lagerware ausgewählt wurde. Aufnahme `run101.lift816.png`.
* Offener Animationsbefund in Lauf 100. Sieben Messungen bei zwei Bibern lagen mehr als 0,06 Blöcke von der Kabine entfernt, maximal 0,741 Blöcke. Der Lauf besteht die Animationsprüfung deshalb nicht. Lauf 101 mit zusätzlicher Diagnose meldete eine während der Fahrt geänderte Route und keine Abstandsfehler. Ein ursächlicher Zusammenhang ist unbestätigt. Die Teststeuerung protokolliert jetzt Position, Fahrt und Zeitpunkt der Umplanung.

Paket und Messwerte mit `python -B verify.py run93.log run96.log run99.log run101.log`, `Check-Circuit.ps1` und `Check-Landing.ps1` geprüft. Das reguläre Paket ohne Teststeuerung wurde zweimal identisch gebaut und lokal installiert. SHA-256 `42CA6B36D0916079D0DD0DCA4040D4DE93120C1CC87965ED9A199FC3D3706367`.

## 0.3.4 · Dreifachplattform und Bezirksreichweite

Rustikalruten auf Plains, separate Siedlung. `-paternosterTest -tripleLift` erzeugt einen versenkten Paternoster mit sechs Verlängerungen. Unten liegt das Pfadpaar auf Höhe 3. Auf der Gegenseite stehen zwei Stapel aus je zwei Dreifachplattformen mit Pfaden auf Höhe 6 und ohne Pfade auf Höhe 9. Der Auftrag für eine zusätzliche Dreifachplattform beginnt auf Höhe 9. Als Vorrat gibt es 24 Bretter.

* Lauf 90 mit 0.3.3. Die Laufroute war gültig. Bezirksreichweite und Lieferroute scheiterten. 24 Bretter blieben im Lager. Die Baustelle erhielt keines. Aufnahme `run90.lift700.png`.
* Lauf 91 mit 0.3.4. Gleicher Aufbau und Auftrag. Die Erreichbarkeitsprüfung und die Materiallieferung funktionierten. Nach dem Bau blieben 14 Bretter im Lager. Aufnahmen `run91.lift700.png` und `run91.lift1020.png`.
* Lauf 92 mit 0.3.4. Eine Kopie des automatischen Testspielstands aus Lauf 90 wurde als `TripleBeforeFix.timber` in derselben Testsiedlung geladen. Zusatzparameter `-settlementName PaternosterTest12076 -saveName TripleBeforeFix`. Der bestehende Auftrag wurde ohne Abriss oder neue Pfade fertiggestellt. 14 Bretter blieben übrig. Kein Bewegungsfehler in beiden erfolgreichen Läufen.
* `python -B verify.py run91.log run92.log`, `Check-Circuit.ps1` und `Check-Landing.ps1` bestanden. Reguläres Paket ohne Teststeuerung zweimal identisch gebaut und lokal installiert. SHA-256 `50668290C5953D0CFEF5FC932B4B084FFC74E1981649772244C0E650322D603B`.

## 0.3.3 · Rückkehr nach Bau einer Plattform am Abwärtsschacht

Lauf 89, Rustikalruten auf Plains, separate Siedlung. Probe-Parameter `-paternosterTest -strandedLift -aboveLanding -rescueLift`. Der Test verfolgt die beiden ursprünglichen Fahrgäste anhand ihrer individuellen IDs, ohne ihnen Laufziele zu geben. Er prüft ihre Positionen in der Kabine, die Bezirkszuordnung, die Warnung und den Weg zum Bezirkszentrum.

* Bild 750. Die Baustelle oben ist fertig. Beide Biber stehen auf dem einzigen Ausstiegsfeld ohne Bezirk und mit aktiver Warnung. Keine Rückroute.
* Bild 820. Der Test erteilt den normalen Bauauftrag für die benachbarte Plattform vor dem Abwärtsschacht. Beide oberen Felder bleiben ohne Pfad. Während der Bauphase fand die Prüfung keine Rückroute.
* Bild 1376. Die Plattform ist fertig. Ab Bild 1384 gibt es eine Rückroute. In Bild 1500 sind beide Biber dem Bezirk zugeordnet und beide Warnungen erloschen. Sie stehen noch oben.
* Bilder 2249 und 2508. Die beiden ursprünglichen Biber fahren nacheinander im Abwärtsschacht. In Bild 2291 bzw. 2552 ist der jeweilige Biber unten und kann das Bezirkszentrum erreichen. Auch 100 Bilder später bleiben die Warnungen aus. Ein weiterer Biber fuhr während des Tests nach oben.
* `python -B verify.py run89.log` bestanden. Lokale Aufnahmen `run89.lift790.png`, `run89.lift1411.png`, `run89.lift2254.png`, `run89.lift2576.png`. Reguläres 0.3.3-Paket nach dem Test mit unveränderter Prüfsumme installiert.

## 0.3.3 · Zwei gestrandete Biber

Rustikalruten auf Plains, separate Siedlungen. Im Probe-Build jeweils `-paternosterTest -strandedLift` und die genannten Zusatzparameter verwenden. Unten führen Treppe und zwei Pfade ans Wegenetz. Oben gibt es nur ein einzelnes Feld ohne Pfad vor dem Aufwärtsschacht. Der Test liest Position, Bezirkszuordnung, aktive Warnmeldungen und Routen aus. Er setzt keinen Status.

* Lauf 84 ohne Zusatzparameter. Die Plattform direkt über dem Ausstieg lässt sich von unten bauen. Keine Fahrt.
* Lauf 85 mit `-highLanding`. Der zwei Ebenen hohe Steg verhindert den Bau von unten. Die Baustelle belegt das einzige obere Standfeld selbst. Kein Arbeitsstandort, keine Fahrt.
* Lauf 86 mit `-sendTwo`. Die Plattform wurde von unten gebaut. Erst danach erhielten zwei Biber den Ausstieg als Laufziel. Nach Freigabe der Verhaltenssteuerung zeigte das Spiel zweimal „Gestrandet“.
* Lauf 87 mit `-aboveLanding`. Über dem Ausstieg steht bereits eine Plattform. Auf ihr wird die nächste Plattform als Baustelle platziert. Der einzige Arbeitsstandort liegt direkt darunter auf dem einsamen Ausstiegsfeld. Zwei Biber fuhren selbstständig hinauf, ohne vorgegebene Laufziele. In Bild 400 saßen beide oben und einer hatte das Warnsymbol. Ab Bild 800 war die Plattform fertig und beide hatten den Status „Gestrandet“. Zwei Ausstiege oben, keine Abwärtsfahrt, kein Rückweg zum Bezirkszentrum. Die Biber überlagern sich auf dem gemeinsamen Standfeld.

* Lauf 88 wiederholt den autonomen Bau mit geänderter Kameraposition. Ab Bild 900 bis einschließlich Bild 1500 zwei Biber ohne Bezirk am Ausstieg, zwei verschiedene aktive Warnungen und keine Rückroute. Lokale Aufnahmen `run88.lift425.png` (Bau) und `run88.lift1330.png` (Meldung und Einzelstatus). Prüfung mit deutscher Spielsprache über `python -B verify.py run84.log run85.log run86.log run87.log run88.log`. Reguläres 0.3.3-Paket nach dem Test mit unveränderter Prüfsumme installiert.

## 0.3.3 · Einzelzugänge in getrennten Testsiedlungen

* Lauf 74, Rustikalruten, `-crossLift -railView -liftSpeed300`. Oben nur ein Pfad an der gegenüberliegenden Seite. Seine Öffnung wurde über den Verbindungsdienst und im Kamerabild geprüft. Hin- und Rückweg über den Steg ohne vollständiges Pfadpaar möglich. Nach dem zweiten Pfad neun Straßenrouten einschließlich Bezirksanschluss. Brettertransport, Rückfahrt und Speichern erfolgreich.
* Läufe 75 und 76, Rustikalruten, `-singleLift`. Am oberen Halt fehlt die Fläche vor dem Abwärtsschacht. Der Test entfernt den einzelnen Pfad, schickt einen Biber auf den Steg und prüft das Fehlen eines direkten Rückwegs. Nach einer Verlängerung gelangt der Biber über die nächsthöhere Ebene und den anderen Schacht zurück. Die erste Testtreppe hatte unten keinen geraden Anschluss. Nach Ergänzung dieses Anschlusses verlief die Rückroute über die Treppe. Der Abbruch des Stegs trennte die Verbindung.
* Lauf 77, Eisenzähne, `-stagedLift -bothLift -rushLift -liftSpeed300`. 16 Geländerprüfungen, 48 Straßenrouten und drei Gruppen mit je neun Fahrgästen. Alle 27 erreichten ihr Ziel. Höchstens vier pro Kabine, keine Sprünge, keine ungültigen Einstiege und keine belegte Umkehr.
* Läufe 78 und 79, Rustikalruten, `-singleLift`. Der obere Steg besteht jetzt aus genau einem Feld ohne Nachbarn. In Lauf 78 gab es eine berechnete Umstiegsroute, aber die beiden erwarteten Einstiege fehlten im Log. Der Test prüft nun den tatsächlichen Standort vor der Weiterfahrt, das Erreichen der höheren Etage und beide Einstiege. In Lauf 79 stand der Biber auf dem isolierten Feld, fuhr weiter hinauf und am anderen Schacht wieder hinunter. Nach Abbruch, Rückbau der Verlängerung und Aufbau des einzelnen Feldes auf der anderen Seite gab es nur eine Abwärtsroute. Die Warnanzeige wurde bei diesem Test mit vorgegebenem Laufziel nicht geprüft.
* Läufe 80 bis 82, Eisenzähne, `-stagedLift -crossLift -bareLift`. Auf der obersten Etage gibt es auf beiden Seiten nur Plattformen. Die Baustelle liegt auf der Gegenseite und lässt sich nur von dieser Etage aus fertigstellen. In Lauf 80 funktionierte die Route, aber der Auftrag blieb außerhalb der Baureichweite. Nach der Korrektur der Geländekosten fehlte in Lauf 81 die Schachtgruppe am Anfang der Abwärtsroute. Seit Lauf 82 wird jeder Höhenwechsel ohne Gruppenkennung auf eine aktive Liftverbindung geprüft. Brettertransport nach oben, fertiges Bauwerk, Rückfahrt nach unten und Speichern erfolgreich. Keine Bewegungsfehler und keine besetzten Umlenkungen.

* Lauf 83, Rustikalruten, `-singleLift`. Der abschließende Build bestand den Test mit isolierter Fläche, Umstieg, Treppe, Abriss und einzelnem Abwärtsschacht erneut. Die Arbeitsaufträge in Lauf 82 wurden selbstständig vergeben. In Lauf 83 gab die Teststeuerung dem Biber das Ziel vor.
* `python -B verify.py run74.log run76.log run77.log run79.log run82.log run83.log`, `Check-Circuit.ps1` und `Check-Landing.ps1` bestanden. Das reguläre Paket ohne Teststeuerung ließ sich zweimal identisch bauen. SHA-256 `68FA02C5D6223EFA97B3FE68EBDC5948F3EB5C417756BA36FBBF37AC585E74B2`.

## 0.3.2 · Metallblöcke für beide Bauteile

* Das Paket enthält für beide Fraktionen dieselben Baupläne. `verify.py` prüft alle drei Warenkennungen gegen die installierten Spielvorlagen, beide Rezepte und jeweils 0 Wissenschaftspunkte.
* `-buildLift` beginnt mit Holz und Brettern im Bezirkszentrum. Bei Bild 450 muss das Grundmodul noch im Bau sein. Erst dann erhält das Zentrum zehn Metallblöcke. Nach Abschluss der Arbeiten prüft der Test den Restbestand und die Wege.
* Lauf 72, Eisenzähne, PaternosterTest10412, `-buildLift -stagedLift`. Grundmodul, zwei Verlängerungen und sechs Stege fertiggestellt. Zehn Metallblöcke verbraucht, vier Halte und neun Routenprüfungen erfolgreich.
* Lauf 73, Rustikalruten, PaternosterTest34532, `-buildLift -rearBuild`. Die um 180° gedrehte Anlage mit Eingangstreppe und acht Stegen verbrauchte ebenfalls zehn Metallblöcke. Vier Halte und neun Routenprüfungen erfolgreich.
* `python -B verify.py run72.log run73.log` bestanden. Reguläres Paket zweimal mit identischer SHA-256-Prüfsumme `B9E39F41BB8C1CBFB113511945E6D4BEB11EF2C447842240DDD09A5BF5ADAD56` gebaut. Normale DLL installiert und verglichen. Bereits begonnene Baustellen aus älteren Spielständen wurden mit dem neuen Rezept noch nicht geprüft.

## 0.3.1 · Lokaler Kettenprototyp · 01.01.2027

* Lauf 66, Eisenzähne, `-stagedLift -railView -liftView -liftSpeed300`. Das Grundmodul und der verlängerte Aufzug hatten jeweils vier Räder und zwei Ketten. Warenlieferung, 16 Routen und 18.980 Positionsvergleiche der Kettenbolzen erfolgreich. Danach kamen feste Achslager hinzu.
* Lauf 67, Eisenzähne, `-stagedLift -rushLift -bothLift -liftSpeed300 -railView`. Alle 27 Fahrgäste erreichten ihr Ziel. 48 Routen, maximal vier Biber pro Kabine, gemeinsame Nutzung von beiden Seiten. Bei 19.260 Bolzenvergleichen keine Abweichungen. Keine Sprünge oder besetzten Umkehrfahrten erkannt.
* Lauf 68, Rustikalruten, `-rushLift -chainMovie`. Nach der Aufnahme blieb im zweiten Durchgang ein sichtbares Modell knapp über der unteren Ausstiegskante stehen. 17 von 18 Ankünften wurden erkannt. Nach dem Ablauf der Ausstiegszeit gleicht die Darstellung jetzt ein noch im Schacht befindliches Modell mit der erreichten Wegposition ab.
* Lauf 69, Rustikalruten, `-rushLift -chainMovie -lowerTurn`. Nach der Korrektur kamen alle 18 Fahrgäste an, ohne Sprünge oder Fahrgäste auf einer Umkehr. 15.540 Bolzenvergleiche bestanden. Bei Andrang stehen Wartende weiterhin zeitweise dicht beieinander.
* Lauf 70, Rustikalruten, `-rushLift -chainMovie -followTurn`. Auch mit versetztem Aufnahmebeginn kamen 18 von 18 Bibern an. Keine auffälligen Bolzenpositionen, leere Umkehrfahrten und keine erkannten Sprünge.
* Lauf 71, `-settlementName PaternosterTest23056 -saveName Phase2 -crossLift`. Der bestehende 0.3.0-Testspielstand mit gegenüberliegenden Zu- und Ausgängen wurde mit vier Rädern und zwei Ketten geladen. Neun Routen bestanden.
* `python -B verify.py run66.log run67.log run69.log run70.log run71.log` bestätigte 91 Routenprüfungen der Entwicklungsstände. `Check-Landing.ps1` prüfte beide Bolzen und die beidseitigen Schwellen. `Check-Circuit.ps1` prüfte 309.000 Kabinenpositionen und 74.160 Fahrpläne. Für vier Anlagen und 300 gleichmäßig aufgeteilte Fahrgäste ergaben sich rechnerisch bis zu 9,338 s bei 3,4-facher Zeit. Das ist kein Kolonietest. Das reguläre ZIP war bei zwei Builds identisch (SHA-256 `F8603A722230C2F1450D520F24951BCAA98E7358AB0CDB3AB6F5308B991EC2FC`). Die installierte DLL wurde mit dem regulären Build verglichen.
* Für die lokale Vorschau erzeugt `-chainMovie` eine MJPEG-Datei mit 180 Spielbildern bei 30 Bildern pro Sekunde. Mit `-lowerTurn` schwenkt die Kamera um die untere Umlenkung. `-followTurn` beginnt die Aufnahme drei Sekunden später mit fester Kamera. Diese Optionen sind nur im Testbuild aktiv.

## 0.3.0 · Beidseitige Zugänge · 01.01.2027

* Lauf 61, Rustikalruten, PaternosterTest23056, `-crossLift -liftSpeed300`. Unterer Zugang auf +Y und oberer Zugang ausschließlich auf −Y. Mit einem oberen Pfad keine Verbindung. Nach dem zweiten Pfad neun erfolgreiche Routenprüfungen. Zwei Biber lieferten Bretter und fuhren leer zurück. Baustelle fertig, gespeichert als Phase2. Die Fahrt wurde vor dem Umbau des sichtbaren Kabinenmodells geprüft.
* Lauf 62, Eisenzähne, PaternosterTest31028, `-bothLift -stagedLift -rushLift -liftSpeed300 -railView`, neues Modell. 48 erfolgreiche Routenprüfungen, davon 32 Kombinationen von Zu- und Ausgängen auf den beiden oberen Etagen. Je vier Feldpaare auf beiden Etagen ohne direkte horizontale Verbindung. Entfernung und Wiederaufbau eines hinteren Wegfelds ließen das vordere Paar aktiv. Beide Seiten teilten sich dieselben Kabinen. Alle 27 Fahrgäste erreichten ihr Ziel, höchstens vier pro Kabine. Keine Sprünge, Doppelbelegungen oder Reihenfolgefehler. Wartende standen zeitweise dicht beieinander. Die Prüfung schließt eine direkte Querung aus. Ein regulärer Umweg mit zwei Etagenwechseln bleibt möglich.
* Lauf 63, Rustikalruten, PaternosterTest34308, `-buildLift -rearBuild`. Die um 180° gedrehte Anlage hatte nur auf der lokalen −Y-Seite Stege und einen Zugang. Die Biber bauten die Eingangstreppe, das Grundmodul, zwei Verlängerungen und acht Stege. Vier Halte und neun Routenprüfungen erfolgreich.
* Lauf 64, `-settlementName PaternosterTest23056 -saveName Phase2 -crossLift -railView`. Neun Routenprüfungen nach dem Laden. Sichtprüfung der gegenüberliegenden Ausstiegsseite mit offenen Geländern.
* Lauf 65, `-settlementName PaternosterTest33212 -saveName Phase2`. Die einseitige Anlage aus 0.2.9 blieb benutzbar. Neun Routenprüfungen erfolgreich.
* `python -B verify.py run61.log run62.log run63.log run64.log run65.log` bestätigte 84 Routenprüfungen. `Check-Circuit.ps1` sowie die beidseitige Modellprüfung `Check-Landing.ps1` bestanden. Zwei reguläre Builds ergaben dieselbe ZIP-Prüfsumme (SHA-256 `2E979ED82EA246D91614EE9DC2F64298E0D71D36C1D39056C67719636188EC8E`). Die lokal installierte DLL stimmt mit dem normalen Build ohne Teststeuerung überein.

## 0.2.10 · Bau aus eigener Kraft · 01.01.2027

* Für den Bautest zusätzlich `-buildLift` verwenden. Der Treiber bereitet den Bauplatz vor, gibt dem Bezirkszentrum je 90 Rohholz und Bretter, legt Baustellen an und setzt normale Pfade auf die fertigen Plattformen. Die Biber besorgen Lieferung und Bau. Keine Fertigstellung über `FinishNow`. Dieser Modus beendet das Spiel nach der Routenprüfung ohne eigenen Phase2-Speicherauftrag.
* Lauf 57 wurde abgebrochen. Der Test suchte Stege über `GetBottomObjectAt`. Plattformen belegen nur `Top, Corners`. Dadurch fehlten die für den Weiterbau nötigen Pfade. Der korrigierte Test beobachtet die vorgemerkten Plattformen direkt.
* Lauf 58, Eisenzähne, PaternosterTest34656, `-buildLift -stagedLift`. In der vorbereiteten Grube wurde keine Treppe gebaut. Die Biber errichteten das Grundmodul und beide Verlängerungen bereits vor der Fertigstellung des ersten Stegpaares. Alle sechs Stege wurden ebenfalls fertig. Vier vollständige Halte, neun erfolgreiche Routenprüfungen einschließlich des Bezirkswegs.
* Lauf 59, Rustikalruten, PaternosterTest8976, `-buildLift`. Zwölf Baustellen auf ebenem Boden. Eine Eingangstreppe auf +1, Grundmodul, zwei Verlängerungen und acht Plattformen. Die erste Verlängerung hatte anfangs keinen Zugang. Nach Bau der ersten Plattform wurde sie erreichbar. Vier vollständige Halte und neun erfolgreiche Routenprüfungen.
* Lauf 60, gespeicherte Testsiedlung PaternosterTest33212 aus 0.2.9. Bestehende Anlage, Geländer und neun Routen nach dem Laden geprüft. Eine noch unfertige Verlängerung aus einem älteren Spielstand wurde nicht getestet.
* `python -B verify.py run58.log run59.log run60.log`, `Check-Circuit.ps1` und `Check-Landing.ps1` bestanden. Das reguläre Paket war bei zwei Builds identisch (SHA-256 `FB336D481E898D1FAB570FE2B1559C0AB99252328A7EA36C20A9896701179FFC`). Installierte DLL mit dem regulären Build verglichen.

## 0.2.9 · Geländer auf Stegen · 01.01.2027

* Lauf 54, Eisenzähne, PaternosterTest33212, `-stagedLift -railView`. Die Baustelle und die obere Umkehr blieben geschlossen. Nach Fertigstellung öffneten sich beide Halte. Nach der Erweiterung blieb der obere Zugang mit nur einem Pfad geschlossen. Entfernen und Wiederaufbau eines Pfads am Zwischenhalt schlossen und öffneten den Anschluss. Der benachbarte Halt blieb verbunden.
* Lauf 55, Rustikalruten, PaternosterTest3248, `-railView -liftSpeed300`. Erst der zweite Pfad oben öffnete die Anschlüsse oben und unten. In beiden neuen Testsiedlungen brachten Biber Bretter zur Baustelle und stellten das Gebäude fertig.
* Lauf 56, `-settlementName PaternosterTest33212 -saveName Phase2 -railView`. Beim Laden des Spielstands aus Lauf 54 öffneten sich beide Halte an den Enden der Strecke. Sichtprüfung der Aufnahmen aus Bild 335 in allen drei Läufen und Bild 215 aus Lauf 54. Kein Ladetest mit älteren Modversionen in dieser Serie.
* `python -B verify.py run54.log run55.log run56.log` bestätigte 18 Geländerprüfungen und 34 Routenprüfungen. Auch `Check-Circuit.ps1` und `Check-Landing.ps1` bestanden. Zwei reguläre Builds ergaben dieselbe SHA-256-Prüfsumme für das ZIP-Archiv `5EF739E8CA9661AE6E7AB332E51ADA298EF5C7C16BBD6A26EA9AC5303BCA81CD`. Die installierte DLL stimmt mit dem regulären Build ohne Teststeuerung überein.

## 0.2.8 · Vier Plätze und Zwischenhalte

* Lauf 52, Iron Teeth, PaternosterTest29680, `-stagedLift -rushLift -liftSpeed300`. Drei Gruppen zu je neun Personen. In der zweiten Runde wurden Wege erneut geplant. In der dritten Runde stiegen fünf Biber eine Etage tiefer zu, einer von oben sollte dort aussteigen. Alle 27 erreichten ihr Ziel. Bis zu acht Personen waren gleichzeitig auf verschiedenen Plattformen unterwegs. Maximal vier Personen pro Plattform. Gemeinsames Fahren ab unterschiedlichen Etagen wurde beobachtet. Keine doppelten Plätze, Positionsfehler, vorzeitigen Einstiege, Sprünge oder Reihenfolgefehler. Wartende auf dem Weg standen weiterhin zeitweise dicht beieinander.
* Lauf 53, Folktails, PaternosterTest27884, `-liftSpeed300`. Selbstständiger Bretttransport, fertige Zielbaustelle, je vier Ausstiege oben und unten, erfolgreicher Speichervorgang.
* `python -B verify.py run52.log run53.log` bestätigte 25 Routenprüfungen. `Check-Landing.ps1` bestand. `Check-Circuit.ps1` prüfte zusätzlich in beiden Richtungen die Einteilung 4+4+1, einen Sitzwechsel nach Ausstieg, die Freigabe bei Stornierung und das Warten hinter einer längeren Fahrt. Die Modellrechnung verwendet dieselbe Platzvergabe für vier Anlagen, 100 Startphasen und drei Reihenfolgen der Etagen. Die maximale Dauer betrug 8,859 Sekunden bei gleicher Verteilung. Ein Spieltest mit einer 300-Biber-Kolonie steht aus.
* Zwei normale Builds hatten dieselbe SHA-256-Prüfsumme `AE4323C8E7C363F0E8C67FA5EAE7A604D82A3A1D5A5C9D8ED4C8D14522F09D3D`. Die installierte DLL wurde mit dem normalen Build ohne Teststeuerung verglichen.

## 0.2.7 · Wartebereich und Durchsatz

* Läufe 49 und 50, jeweils `-rushLift -stagedLift`. Bei beiden Durchgängen mit je neun Bibern pro Gruppe kamen alle 18 Personen unten an. An der Einstiegskante wurden pro Bild Paarungen mit weniger als 0,2 Blöcken Abstand gezählt. Diese Summe sank von 1.715 auf 148. Der Zähler kann ein Paar pro Bild in beiden Richtungen erfassen und hängt von der Bildrate ab. Er belegt keine vollständige Trennung der Modelle.
* Lauf 50 mit versetzten Warteplätzen erfasste alle 18 Fahrgäste an der oberen Kante, keine vorzeitigen Einstiege, keine beobachteten Überholvorgänge, keine Sprünge an der Schwelle oder während der Abfahrt. 16 Routen bestanden.
* Lauf 51 mit `-liftSpeed300` setzte im Test den Geschwindigkeitsfaktor für große Kolonien und die höchste normale Stufe. Die gemessene Zeitskalierung betrug 3,4. Neun Routen bestanden, vier Ausstiege pro Richtung, Lieferung und Bau abgeschlossen. Das war eine kleine Testsiedlung mit angepasster Geschwindigkeit. Es wurden keine 300 Biber im Spiel befördert.
* `Check-Circuit.ps1` berechnet zusätzlich für 1.000 mögliche Startphasen den theoretischen Platzbedarf bei 100 Bibern je Obergeschoss. Alle drei Etagen teilen sich die unterste Strecke. Für 0,6 bzw. 1,2 Spielsekunden Vorlauf ergaben sich 14 bzw. 15 Plätze. Einzelheiten in [DESIGN.md](DESIGN.md).
* `python -B verify.py run50.log run51.log` sowie Geometrie- und Umlauftests bestanden. Die lokal installierte DLL stimmt mit dem normalen Build ohne Teststeuerung überein.

## 0.2.6 · Gleichzeitige Abfahrten

Der Parameter `-rushLift` aktiviert einen gesonderten Test in einer frisch erzeugten Testsiedlung. Die Teststeuerung setzt neun Biber auf die oberen Wegfelder und vergibt über `Walker.GoTo` echte Ziele auf beiden Wegen unten. Die zweite Gruppe erhält während der Fahrt erneut denselben Weg, teilweise erst nach dem logischen Wechsel zum unteren Weg. Die Differenz der sichtbaren Fußhöhen zwischen zwei Bildern darf die Fahrgeschwindigkeit mal verstrichener Spielzeit um höchstens 0,015 Blöcke übersteigen. Dieser Test umfasst auch die beiden Wegfelder außerhalb des Schachts. Er endet ohne regulären Phase2-Spielstand.

* Lauf 44 mit der vorherigen Steuerung und Wegänderungen während der Fahrt zeigte bei 18 Abfahrten keine Sprünge.
* Lauf 45 mit gezielter Wegänderung kurz vor dem sichtbaren Ausstieg zeigte neun abrupte Höhenänderungen, darunter Sprünge über drei Ebenen. Die ursprüngliche Prüfung innerhalb des Schachts meldete dabei keinen Fehler.
* Lauf 46 mit getrennter Behandlung von Wegwechsel und Ausstiegsanimation zeigte bei 18 Abfahrten und bis zu neun gleichzeitigen Fahrgästen keine Sprünge mehr.
* Lauf 47, Iron Teeth, `-stagedLift -rushLift`, PaternosterTest28576. In beiden Durchgängen mit je neun Bibern wurde für jeden Fahrgast vor der Abfahrt eine Kabine am oberen Weg erfasst. Alle 18 erreichten den unteren Weg. Keine Fahrt ohne Zuordnung, kein Wechsel des Einstiegszeitpunkts während der Fahrt und keine Höhensprünge. Fünf Neuberechnungen fielen in das Zeitfenster zwischen logischer und sichtbarer Ankunft. Die anlagenweiten Zähler enthalten zusätzlich weitere Bewegungen im Testzeitraum und sind nicht die Anzahl der Testfahrten.

* Lauf 48, Folktails, PaternosterTest21304, regulärer Test mit selbstständigen Lieferungen. Die Baustelle wurde fertig. Je zwei Ausstiege oben und unten wurden gemessen. Keine Fahrt durch die Umkehr, keine Überschreitung der Toleranz. Der Spielstand wurde gespeichert.

`python -B verify.py run47.log run48.log` bestätigte beide Läufe mit zusammen 25 Routenprüfungen. Auch die Geometrie- und Umlauftests bestanden. Die installierte normale DLL wurde nach beiden Tests mit der Buildausgabe abgeglichen. Die SHA-256-Prüfsumme des zweimal gebauten Archivs war jeweils `D17A08E7A71B5403EA4B60A2AA14496EF430317084279C3DE2965D9EE493DE8D`.

## 0.2.5 · Umlauf mit festem Abstand

`Check-Circuit.ps1` kompiliert dieselbe Datei `Circuit.cs` wie der Mod. Geprüft wurden sieben Förderhöhen, Pause und vier Geschwindigkeiten, wechselnde Bildintervalle, beide Richtungen und alle Etagenpaare dieser Anlagen. Ergebnis 297.000 Schritte und 74.160 Fahrpläne bestanden. Die Prüfung umfasst den Übergang über die Umlaufgrenze. Sie prüft die Geometrie und Zeitrechnung unabhängig von der Bewegungssteuerung im Spiel.

Die neue Spielmessung vergleicht bei jeder beobachteten Fahrt die Fußhöhe mit der nächstgelegenen Plattform der richtigen Spur. Sie erfasst Warte- und Einstiegsvorgänge, Bewegungen jeder Kabine pro Bild und die Ausstiege. Abweichungen über 0,06 Blöcke innerhalb des beweglichen Decks gelten als Fehler.

* Lauf 31 zeigte einen Zugriff auf den bereits abgebauten Komponentencache nach dem Speichern. Die Abmeldung verwendet jetzt die beim Anmelden hinterlegten Walker.
* Läufe 32 und 33 zeigten eine Abweichung bei wechselndem Lauftempo. In Lauf 33 wechselte ein Biber zwischen Wartepunkt und Fahrt von 1,35 auf 2,7. Die Geschwindigkeit wird nun beim Lesen des jeweiligen Wegpunkts normiert.
* Lauf 34 zeigte einen einzelnen Messpunkt auf der festen Schwelle bei 0,479 Blöcken vom Schachtzentrum. Die Fahrgastbewegung und die Messgrenze orientieren sich nun an der tatsächlichen Deckkante bei 0,42.
* In den Läufen 35 und 36 traten Abweichungen während der Fahrt auf. Zwei Biber begannen einen Bewegungsschritt gleichzeitig auf einem Feld hinter dem Schacht. Eine automatische Bezirkskorrektur ist als Ursache plausibel, aber nicht bewiesen. Seit Lauf 37 bleibt der logische Weg auf den Frontfeldern. Die Messung erfasst die Position des sichtbaren Charaktermodells nach der Animation, die Fracht über `GoodCarrier` und die Fertigstellung über die echte Baustelle.
* Lauf 37 mit Eisenzähnen zeigte keine Abweichungen mehr. Lauf 38 mit weiter entferntem Bauziel in PaternosterTest33400 bestand 16 Routenprüfungen. Bei 34 Einstiegen und bis zu vier gleichzeitigen Fahrgästen zeigten 842 Messpunkte keine Überschreitung der Toleranz. Die Baustelle wurde fertig. Beide Läufe haben den vollständigen Abnahmetest verfehlt, da an der Anlage mit Zwischenhalten kein Ausstieg an der obersten Etage gemessen wurde. Die Fahrwege zum oberen Halt waren verfügbar. Die Messung des obersten Ausstiegs bleibt für diesen Aufbau offen.

* Lauf 39 auf der Anlage ohne Zwischenhalte erfasste beide oberen Ausstiege. Bei den Rückfahrten stiegen dieselben Biber immer wieder ein. In Lauf 40 zeigte die Diagnose eine Neuberechnung desselben Weges im Abstand von drei Spielsekunden. Der vorübergehende Diagnosezugriff auf die Position beim Entladen verursachte zudem einen Fehler und wurde entfernt. Bei gleichem Fahrtabschnitt setzt die Mod seit Lauf 41 die Fahrt mit derselben Kabine fort.

### Abnahme auf Timberborn 1.1.2.9-2ca4f6e-sw

| Lauf | Spieltest | Messung |
| --- | --- | --- |
| 41 | Folktails, PaternosterTest21420, erhöhter Zugang per Treppe, zwei Halte | 9 Routen, 6 Einstiege, je 3 Ausstiege ganz oben und unten. Zwei Neuberechnungen während der Fahrt übernommen. |
| 42 | Iron Teeth, PaternosterTest3484, Grube, zwei Verlängerungen, Zwischenhalte, Entfernen und Wiederherstellen eines Wegfelds | 16 Routen, 25 Einstiege, bis zu 3 Personen gleichzeitig. 2 Ausstiege oben und 12 unten, 4 Neuberechnungen übernommen. Die Baustelle wurde um eine Ebene angehoben, damit der obere Halt benötigt wird. |
| 43 | PaternosterTest3484, Spielstand Phase2 erneut geladen | Alle 9 Routen einschließlich der Verbindung zum Bezirkszentrum bestanden. Keine Prüfung des Fortsetzens einer laufenden Fahrt beim Laden. |

Beide Testbaustellen wurden mit echten Brettlieferungen fertiggestellt. In zusammen 1.011 Messungen der fahrenden Figuren lag keine Abweichung über der Toleranz. Keine besetzte Umkehr, kein gemessener Stillstand im Schacht und kein Sprung einer Kabine. Die beiden Endhaltezähler erfassen keine Zwischenausstiege. Mehrere Fahrgäste können gleichzeitig dieselbe Plattform belegen. Die Prüfung deckt keine komplette Kolonie im Langzeitbetrieb ab.

Die 34 Routenprüfungen einschließlich Wiederholungen lassen sich mit `python -B verify.py run41.log run42.log run43.log` auswerten. `Check-Landing.ps1` bestätigte die gleich hohen Anschlussflächen beider Schächte und die Geometrie von Kabine und Umlenkrolle. Zwei normale Builds lieferten die gleiche ZIP-Prüfsumme (SHA-256) `FBA39B6F0E763F07A2B151D1D0C509932775863F761717C73EF7C33C93AD84B8`. Die installierte DLL stimmt mit dem normalen Build ohne Teststeuerung überein.

## 0.2.3 · Grundmodul und Verlängerung

Timberborn 1.1.2.9-2ca4f6e-sw, Karte Plains. Die Teststeuerung erzeugte die Bauteile in getrennten Testsiedlungen. Biber transportierten anschließend selbst Bretter über den Aufzug zu einer zusätzlichen Baustelle. Die Zeitwerte messen den längsten beobachteten Stillstand im Schacht in Unity-Spielzeit.

| Lauf | Beobachtung |
| --- | --- |
| 18 | Iron Teeth, PaternosterTest31492. Fundament in der vorbereiteten Grube auf 2. Die unfertige Anlage blieb isoliert. Nach Fertigstellung funktionierten die Halte 3 und 4 in beiden Richtungen. Ebene 5 war trotz zweier Wege gesperrt. Nach zwei Verlängerungen waren auch 5 und bei vollständigem Wegpaar 6 erreichbar. 16 Routen bestanden, Zielbaustelle fertig, längster Stillstand 0,568 s. |
| 19 | Folktails, PaternosterTest28032. Fundament auf 3, erster Halt über Treppe auf 4. Die Vorschau erlaubte am Boden nur das Grundmodul und darüber nur die Verlängerung. 9 Routen bestanden, Zielbaustelle fertig, längster Stillstand 0,533 s. |
| 20 | PaternosterTest31492 erneut geladen. 9 Routen einschließlich der Verbindung vom Bezirkszentrum bestanden. |
| 21 | Älterer Stapel in PaternosterTest19980 erneut geladen. Alle 9 Routen auf den bisherigen Anschlusshöhen 3 bis 6 bestanden. |
| 22 | PaternosterTest28032 erneut geladen. Alle 9 Routen einschließlich des Zugangs über die Treppe bestanden. |

Die fünf Läufe enthalten zusammen 52 erfolgreiche Routenprüfungen mit Wiederholungen. Prüfung mit `python -B verify.py run18.log run19.log run20.log run21.log run22.log`. Das Skript `Check-Landing.ps1` las beide fertigen Modelle über den TimbermeshReader und bestätigte bündige Vorderkanten für beide Schächte auf allen vorbereiteten Höhen.

Zwei normale Builds ergaben dieselbe ZIP-Prüfsumme (SHA-256) `F538C4F079EC118725E9A527FBEBD892783A9F0E2AE72997E4E82A6B62A61D8E`. Die Installation umfasste 13 Dateien. Die installierte DLL stimmte mit der normalen Buildausgabe ohne Teststeuerung überein.

Diese Läufe messen die Wegfindung und den Transport. Die Umkehrbereiche sind reserviert. Eine tatsächliche Bewegung leerer Kabinen zwischen den Schächten ist noch nicht implementiert.

## 0.2.2 · Verbindungen nur zwischen vollständigen Halten

Der neue Test prüft jeden Schacht auf jeder Etage mit `IsOnNavMesh`. Die Plattformen dürfen keine Ziele sein. Pro Fahrt ist eine durchgängige Vertikale mit je einem frontseitigen Ein- und Ausstieg erforderlich. Ein Querschritt im Schacht ist ein Fehler. Die folgenden Protokolle enthalten die tatsächlichen Wegpunkte aus Timberborn.

| Lauf | Beobachtung |
| --- | --- |
| 10–12 | Eine direkte vertikale Wegkante stieß an die Plattformdecke. Die Ersatzverbindung zwischen den äußeren Einstiegsfeldern funktioniert. Nach Bau muss das reguläre Netz vor der Abfrage aktualisiert sein. |
| 13 | Iron Teeth, 16 Routen einschließlich Durchfahrt, Entfernung und Wiederaufbau eines mittleren Wegfelds. Beladene Auffahrt und simultane Nutzung durch zwei Biber beobachtet. |
| 14 | Im Fall eines direkten Paars aus genau zwei Knoten fehlte die Gruppennummer. Die ursprüngliche Bewegung verlief schräg. Die Korrektur identifiziert diese Kanten zusätzlich über die aktiven Anschlüsse. |
| 15 | Folktails, PaternosterTest14232. 9 Routen bestanden. Oberen Rückweg während beladener Auffahrt auf Höhe 3,54 abgebaut. Danach keine Verbindung mehr in beide Richtungen. Der beobachtete Biber stand nach 90 Frames auf dem regulären Netz unten auf Höhe 3. Nach Wiederaufbau Transport und Baustelle abgeschlossen. Längste gemessene unbewegte Zeit im Schacht 0,536 s in Unity-Spielzeit. |
| 16 | Älteren Spielstand Phase2 aus PaternosterTest19980 geladen. Alle 9 Routen einschließlich beider direkten Zweipunktwege bestanden. Kein Schacht als Ziel erreichbar. |
| 17 | Iron Teeth, PaternosterTest26628. Abschließender Test inklusive Baustelle, Erweiterung, Auslassen und Wiederanschließen des mittleren Halts. 16/16 Routen bestanden, beide Träger mit Brettern aufwärts, Baustelle fertig. Längste gemessene unbewegte Zeit 0,800 s in Unity-Spielzeit. |

Prüfbefehl für das neue Paket und die letzten drei Spieltests ist `python -B verify.py run15.log run16.log run17.log`.

Die neue Messung vergleicht aufeinanderfolgende Positionen von `GoodCarrier` im Schachtbereich. Ein einzelner Test liefert keine Garantie für alle Abbrüche oder Unterbrechungen der Simulation. Der Rückweg wird über die normalen Wege sichergestellt, solange sie bestehen. Die Rücksetzung eines Fahrgasts bei Abriss übernimmt das Spiel. Der Zielpunkt kann je nach Umgebung abweichen.

Zur Wiederholung die Startparameter unten verwenden. Für den Abriss während einer Fahrt beim Folktails-Neustart zusätzlich `-interruptLift` setzen. Der Test verändert ausschließlich seine neu erzeugte Testsiedlung. `Check-Landing.ps1` prüft seit 0.2.2 die Höhe des Decks am Segmentende, der Spieltest prüft den Übergang zum Weg.

## 0.2.1 · Höhe der Ausstiegsplattformen

`python -B build.py` und danach `.\Check-Landing.ps1` in PowerShell 7 prüfen die fertige ZIP-Datei mit Timberborns TimbermeshReader und den oberen Wegkanten aus dem Blueprint. Beide Plattformen reichen bis zur vorderen Blockgrenze und enden exakt bei Höhe 1. Vorher lagen die Oberflächen bei 0,10 und 0,575. Die Baustelle bleibt unverändert.

Der Vergleich mit der installierten 0.2.0 zeigte Änderungen nur am fertigen Modell und am Manifest. Die Wegprotokolle der früheren Fahrten in beiden Richtungen wurden erneut geprüft. Bei drei Modulen ab Ebene 3 liegt die oberste Fläche damit auf der protokollierten Ausstiegsebene 6. Wegen der laufenden Partie wurde kein neuer Spielstart und keine Sichtprüfung durchgeführt.

ZIP-Prüfsumme (SHA-256) `D0D461F44175986CD0E4F3E463EAE22382E949FC2F2CD26E3220D8E16279E821`.

## 0.2.0 · Ursprüngliche Spieltests

Timberborn 1.1.2.9-2ca4f6e-sw, Steam Windows, Karte Plains. Eigene Testsiedlungen, keine produktiven Spielstände. Der Testcode ist nur im Probe-Build enthalten. Die Spielelogik des Paternosters ist in beiden Builds dieselbe.

## Spieltests

| Lauf | Aufbau | Ergebnis |
| --- | --- | --- |
| 5 | Folktails, PaternosterTest19980, drei fertige Einzelmodule | 8/8 Verbindungen zwischen den äußeren Halten und 1/1 Route vom Bezirkszentrum. Zwei Träger mit Brettern aufwärts, leere Biber abwärts. Oberes Bauziel fertig. Phase2 gespeichert. |
| 6 | Folktails, Phase2 erneut geladen | Drei Module wiedergefunden, 9/9 Routen mit gleichen Kosten. |
| 8 | Iron Teeth, PaternosterTest31988, zuerst eine Baustelle | Vor Fertigstellung weder Straßen- noch allgemeiner Weg zur oberen Ebene. Nach der Fertigstellung beide Richtungen mit einem Segment. Nach Erweiterung um zwei Segmente beide Richtungen zwischen den Mittelhalten. Insgesamt 13/13 Routen. Zwei verschiedene Träger mit Brettern aufwärts. Oberes Bauziel fertig. Maximal zwei Biber gleichzeitig in Bewegung im Schachtbereich. Phase2 gespeichert. |
| 9 | Folktails, Phase2 mit gemeinsamen Holzmaterialien erneut geladen | 9/9 Routen mit korrekten Fahrspuren. Keine Ausnahme im fertigen Lauf. |

Start des Aufzugs bei (132,137,3), Zugänge bei Y=138 und X=132 bzw. X=133. Ende bei Z=6. Die Wege oberhalb des Bodens liegen auf Plattformen. `FindInstantRoadPath` prüft die Straßenerreichbarkeit. `FindPathUnlimitedRange` liefert die Bewegungspunkte und die folgenden Kosten.

| Strecke | Beobachtete Kosten |
| --- | ---: |
| Einzelne Stufe mit Zu- und Abgang auf gleicher Seite | 3,25 |
| Drei Höhenblöcke, gleiches Zugangsfeld | 5,75 |
| Drei Höhenblöcke, unterschiedliches Zugangsfeld | 6,75 |
| Bezirkszentrum bis oberer linker Weg | 9,75 |

Nach der Korrektur kein Querschritt auf Zwischenebenen der geprüften Durchfahrten. Die Prüfung kontrolliert die X-Position jeder vertikalen Kante sowie die Anzahl der Höhenwechsel. Zusätzlich erfasst sie Biber anhand von `GoodCarrier`, Ortsänderung und tatsächlicher Ladung zwischen den Ebenen. Die protokollierten Beobachtungen sind keine vollständige Fahrtenzählung. Der Paralleltest erfasst gleichzeitig bewegte Biber, keine reservierten Kabinenplätze.

## Testgrenzen

Der Testtreiber erzeugt die Wege und Gebäude mit `ConstructionFactory` nach Prüfung mit `BlockValidator.BlocksValid`. Er setzt das erste unfertige Segment im gestuften Test mit `ConstructionSite.FinishNow` fertig. Zwölf Bretter werden dem Bezirkszentrum für eine separate normale Plattformbaustelle oben bereitgestellt. Warentransport, Bewegung und Fertigstellung dieser Plattform führt das Spiel selbst aus. Die Messung belegt Aufwärtsfahrten mit Gütern und Rückfahrten ohne Güter. Es gab keinen Test mit beladener Abfahrt. Kein vollständiger Maus-/UI-Test, keine Sichtabnahme des Modells und kein Langzeittest. Die normale DLL wurde nach den instrumentierten Läufen installiert und byteweise geprüft.

## Frühere Fehler und Korrekturen

* Lauf 1 endete in der Tastatureingabe des Unity-Batchmodus. Danach normaler Grafikmodus.
* Lauf 2 scheiterte an der Zahl der Bauphasen. Nun statisches Baustellenmodell ohne Fortschrittsstufen.
* Lauf 3 verwendete einen ungeeigneten Cache-Aufruf für freie Wegpunkte. Die Testabfrage verwendet nun FindInstantRoadPath.
* Lauf 4 zeigte unnötige Querschritte bei alternativen gleich teuren Wegen. Die eigene Haltestellengruppe hält die Fahrt im selben Schacht.
* Lauf 7 scheiterte am Folktails-Material unter Iron Teeth. Beide Modelle nutzen jetzt BaseWoodCommon und BaseWoodCommon_Amber. Läufe 8 und 9 bestätigten die Korrektur.

Lokale Rohprotokolle run1.log bis run9.log sind wegen Rechnerkennungen von Git ausgeschlossen. Auch die älteren Teststände PaternosterTest7440 und PaternosterTest31928 sind nur Zwischenstände. Timberborn legte bei Fehlern eigene lokale Fehlerberichte an.

## Wiederholung

1. Spiel schließen. Mit `python -B build.py --probe --install` die Testversion installieren. Keine anderen Gameplay-Mods aktivieren.
2. Timberborn über Steam mit den Argumenten `-skipModManager -paternosterTest -logFile "ABSOLUTER_LOGPFAD"` starten. Einmalig je Lauf setzen, keinen dauerhaften Steam-Startparameter hinterlegen. Für den gestuften Test zusätzlich `-stagedLift` verwenden. Der Treiber erzeugt eine Testsiedlung mit der Prozessnummer, speichert Phase2 und beendet das Spiel. Die Simulation benötigt ein normales Grafikfenster.
3. Für den Ladetest zusätzlich `-settlementName PaternosterTest31492 -saveName Phase2` setzen, wobei der Name durch die gerade erzeugte Testsiedlung ersetzt wird. Der Test erwartet ein Grundmodul mit zwei Verlängerungen oder drei alte Einzelmodule und prüft erneut die Routen. Keine anderen Siedlungen verwenden.
4. Bei geschlossenem Spiel mit `python -B build.py --install` den normalen Mod wiederherstellen. Prüfung mit `python -B verify.py` und optional den Dateinamen der erfolgreichen Protokolle ab Version 0.2.2 als weiteren Argumenten.

Für 0.2.2 ergaben zwei normale Builds dieselbe ZIP-Prüfsumme (SHA-256) `E71920A3C443E99AE6048D95C614E6353AD67F963CEBF1280F5FBED5446D32BE`. Elf Dateien wurden bei der Installation geprüft.
