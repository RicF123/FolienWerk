# Folienwerk für Windows

## Version 1.7.0: Windows-Installer und App-Symbol

FolienWerk-Setup-1.7.0.exe starten. Der Installer richtet die App ohne Administratorrechte ein und erstellt eine Startmenüverknüpfung sowie standardmäßig eine Desktopverknüpfung. Diese lässt sich während der Installation abwählen. App, Setup und Verknüpfungen verwenden das neue violette FolienWerk-Symbol. Die Deinstallation ist über Windows „Installierte Apps“ möglich. Installation, Verknüpfungsziele und -symbole sowie Deinstallation wurden in einer isolierten Testvariante geprüft.

## Version 1.5.3: Nur die Foliennummer anzeigen

Automatische Foliennummern werden ohne Hintergrundfläche und ohne Rahmen dargestellt. Auch zuvor gespeicherte helle Nummernkästen werden transparent dargestellt. Der PPTX-Export enthält weder Füllung noch sichtbare Kontur der Nummer. Transparenz in der Darstellung sowie im Export wurde geprüft.

## Version 1.5.2: Foliennummern ohne Rahmen

Die Umrandung der automatischen Foliennummern wurde aus der Anzeige und dem PPTX-Export entfernt.

## Korrektur 1.5.1: Nummern sichtbar einschalten

**Folie → Foliennummerierung …** öffnet jetzt einen Dialog mit einer unmittelbaren Folienvorschau. Beim ersten Öffnen ist **Automatisch nummerieren (einschalten)** vorausgewählt. Erst **Nummerierung anwenden** übernimmt die Einstellung; Abbrechen lässt die Datei unverändert.

Neue Nummern verwenden standardmäßig eine gut lesbare Schrift unten rechts innerhalb der Folie und einen hellen Hintergrund. Winzige oder außerhalb der Folie liegende Nummernfelder aus importierten Vorlagen werden nicht mehr ungeprüft übernommen. **Position der bisherigen Nummer verwenden** ist eine getrennte Option; dabei werden Größe und Position gegen zu kleine Werte und die Foliengrenzen abgesichert. Schriftgröße und Nummernhintergrund sind einstellbar.

Für schon vorhandene, manuell eingetippte Zahlen **Alte Zahlen unten rechts ersetzen** einschalten und die Vorschau prüfen. Die Erkennung berücksichtigt jetzt auch rechtsbündige, breite Textfelder und Beschriftungen wie „Seite 37“, „Folie 37“ und „37 von 80“. Sie bleibt eine Erkennung anhand von Text und Position; Zahlen in Bildern oder nicht unterstützten Gruppen werden nicht automatisch geändert.

Gezielte Tests prüfen die tatsächlich gezeichnete Ziffer bei einer außerhalb der Folie liegenden, zu kleinen Vorlage auf schwarzem Hintergrund, beide Schalterstellungen im Dialog, die erweiterte Erkennung und Speichern/Wiederöffnen. Die bisherigen Nummerierungsprüfungen einschließlich Hinzufügen, Löschen, Umsortieren und Rückgängig bestehen. Die konkrete betroffene Benutzerdatei lag für diese Korrektur nicht vor.

## Version 1.5: optionale automatische Foliennummern

Unter **Folie → Foliennummerierung …** einstellen und **Übernehmen** drücken:

- **Automatisch:** Nummern richten sich nach der aktuellen Folienreihenfolge. Hinzufügen, Löschen, Duplizieren und Verschieben aktualisieren die Anzeige automatisch.
- **Ausblenden:** Erkannte Foliennummern werden verborgen.
- **Unverändert:** Vorhandene Zahlen bleiben wie importiert. Dies ist die Standardeinstellung für bisherige Dateien.

Optional sind eine **Startnummer**, **Erste Folie auslassen** und **Gesamtzahl anzeigen** verfügbar. Wird die erste Folie ausgelassen, beginnt die zweite Folie mit der eingestellten Startnummer. Die Gesamtzahl zählt dann nur die übrigen Folien. Beispiel bei Startnummer 1: zweite Folie „1 / 9“ in einer Präsentation mit zehn Folien.

Echte PowerPoint-Foliennummernfelder und Foliennummern-Platzhalter werden erkannt. Ohne vorhandene Vorlage wird die Nummer unten rechts eingefügt. **Manuelle Zahlen unten rechts ersetzen** ist eine zusätzliche, standardmäßig ausgeschaltete Option: Sie erkennt reine Zahlen oder „Zahl / Gesamtzahl“ in kleinen Textfeldern im unteren rechten Folienbereich. Der Dialog nennt die Zahl solcher Kandidaten. Diese Erkennung ist eine Positions-/Texterkennung und kann keine inhaltliche Unterscheidung garantieren; nach Aktivierung die betroffenen Folien prüfen. Für das Ausblenden manuell eingetragener Zahlen muss dieselbe Option aktiviert sein. Zahlen in Bildern oder nicht unterstützten Gruppen werden nicht erkannt.

Die Nummern erscheinen im Editor, in Vorschauen, in der Präsentation und im PNG-Export. Optionen und aktuelle Zahlen werden in der PPTX gespeichert; die Nummer selbst wird als echtes `slidenum`-Feld exportiert. Die Gesamtzahl ist zusätzlich gespeicherter Text und wird bei Änderungen in Folienwerk neu berechnet. Die Startnummer der Präsentation wird beim automatischen Export entsprechend gesetzt. Bei Textfeldern mit gemischtem Inhalt wird ein erkanntes Foliennummernfeld als Nummerierung behandelt; komplexe Master-/Layoutkombinationen können weiterhin abweichen.

Geprüft: automatische Aktualisierung nach Hinzufügen/Löschen/Umsortieren und Rückgängig, Startnummer, ausgelassene erste Folie, Gesamtzahl, optionale Erkennung manueller Footerzahlen, Ausblenden, Einstellungen nach Speichern/Öffnen, echtes PPTX-Nummernfeld und gerenderte Nummern. Eine unabhängige PPTX-Bibliothek konnte die exportierte Nummer ohne Doppelnummer lesen. Navigation, Verschieben, Referentenansicht und Bildimport bestehen ihre bisherigen Tests. Ein vollständiger visueller Test mit Microsoft PowerPoint wurde nicht durchgeführt.

## Version 1.4.1: Folien verschieben, Navigation und lesbare Buttons

**Folienreihenfolge:** Eine Folienminiatur links mit gedrückter linker Maustaste an die gewünschte Stelle ziehen. Die violette Linie zeigt die Einfügeposition vor bzw. hinter einer Folie. Am oberen und unteren Rand scrollt die Übersicht beim Ziehen weiter. Notizen und Animationen bleiben an der verschobenen Folie. **Strg+Z/Y** macht das Verschieben rückgängig bzw. wiederholt es. Beim Speichern wird die neue Reihenfolge übernommen.

**Präsentationsnavigation – gilt auch in der Referentenansicht:**

- **← / Bild auf:** vorherige Folie.
- **→ / Leertaste / Bild ab:** sofort nächste Folie, unabhängig von noch offenen Animationen.
- **↓ / Klick auf die Publikumsfolie / Nächster Effekt:** einzelne Effektgruppe abspielen; nach dem letzten Effekt gegebenenfalls zur nächsten Folie wechseln.
- **R:** aktuelle Folie einschließlich Animationen neu starten.
- **Esc:** Präsentation beenden.

Die Referentenansicht bietet getrennte Knöpfe für „Nächste Folie“ und „Nächster Effekt“. Buttons besitzen jetzt helle Flächen, dunkle größere Schrift, Rahmen sowie größere Abstände und berücksichtigen den Windows-Hochkontrastmodus.

Geprüft wurden die Tastatur-Befehlsbehandlung in beiden Präsentationsfenstern, Navigation trotz noch ausstehender Animationen, Buttonkontrast, Einfügepositionen und simulierte Drag-and-drop-Ereignisse, Rückgängig/Wiederholen sowie das Speichern der Reihenfolge mit Notizen und Effekten. Die bisherigen Referenten-, Lösch-, Bild- und Animationstests bestehen ebenfalls. Ein vollständiger visueller Test mit echter Maus und zwei physischen Bildschirmen wurde nicht durchgeführt.

## Version 1.4: Referentenansicht auf zwei Bildschirmen

1. Beide Bildschirme anschließen und in Windows den Anzeigemodus **Erweitern** einstellen. Im Modus „Duplizieren“ lassen sich Notizen und Publikumsbild nicht trennen.
2. Notizen vorab unter **Folie → Notizen bearbeiten …** pro Folie eingeben. Mit **Strg+S** werden sie als reguläre PPTX-Notizen gespeichert. Bestehende Notizen aus anderen PPTX-Dateien werden eingelesen. Beim Bearbeiten werden die Notizen als einfacher Text gespeichert.
3. **F5** bzw. **Präsentieren** wählen. Im Startdialog den Publikumsmonitor auswählen, **Referentenansicht** aktivieren und einen anderen Bildschirm für die Referentenansicht wählen.
4. **Starten** öffnet die Folie auf dem Publikumsmonitor. Die Referentenansicht zeigt die aktuelle Folie samt laufenden Animationen, eine statische Vorschau der nächsten Folie, die aktuellen Notizen, Uhrzeit und Vortragsdauer.

Das Publikumsfenster enthält ausschließlich die Folie mit gegebenenfalls schwarzen Rändern; Notizen und Bedienelemente sind dort nicht enthalten. **Nächster Effekt / weiter** spielt die nächste Effektgruppe und wechselt danach die Folie. **Nächste Folie überspringend** wechselt direkt zur nächsten Folie. **←**, **→**, **Leertaste**, **Bild auf/ab**, **R** und **Esc** funktionieren auch in der Referentenansicht. Notizen lassen sich dort lesen und mit der Maus scrollen; zum Bearbeiten die Präsentation beenden und den Notizeneditor öffnen.

**Bildschirme tauschen** vertauscht die beiden Ansichten. **Beenden** bzw. **Esc** schließt beide Präsentationsfenster. Wenn einer der gewählten Monitore getrennt wird oder keine getrennten Anzeigen mehr verfügbar sind, wird die Präsentation beendet. Ist nur ein Bildschirm verfügbar, lässt sich die Referentenansicht nicht aktivieren; die normale Präsentation bleibt nutzbar.

Geprüft wurden Notizimport/-export einschließlich Unicode und leerer Notizen, unabhängige Notizen beim Duplizieren, Standard-PPTX-Lesbarkeit mit einer unabhängigen Bibliothek, Synchronisierung von Folien/Notizen/Vorschauen, gemeinsamer Animationszustand, Trennung der Publikumsinhalte und konfigurierte Monitorzuordnung mit simulierten Bildschirmkoordinaten. Die bisherigen Layout-, Lösch-, Bild- und Animationstests bestehen. Der vollständige Betrieb mit zwei physischen Monitoren einschließlich DPI-Wechsel und Ab-/Anstecken wurde hier nicht an echter Hardware getestet.

## Korrektur 1.3.1: Bilder einfügen

Bilder lassen sich über **Bild einfügen …**, **Einfügen → Bild aus Datei …** oder **Strg+Umschalt+I** in die aktuelle Folie einfügen. Es können mehrere Bilddateien gleichzeitig ausgewählt werden.

Bilddateien können auch direkt aus dem Explorer auf die Folienarbeitsfläche gezogen werden. Eine einzelne PPTX-Datei wird beim Ablegen weiterhin als Präsentation geöffnet.

Für kopierte Bilder **Strg+V** auf der Arbeitsfläche oder **Einfügen → Bild aus Zwischenablage** verwenden. Das funktioniert für Bilddaten, etwa kopierte Screenshots, sowie für im Explorer kopierte Bilddateien. Kopierte Texte oder bloße Bild-URLs sind keine Bilddaten. Texteingaben und das Eigenschaftenfenster behalten ihre eigenen Einfügebefehle. Intern kopierte Folienwerk-Objekte bleiben ebenfalls einfügbar.

Unterstützt werden PNG, JPEG/JFIF, BMP, GIF, TIFF und ICO, soweit der Windows-Bilddecoder sie lesen kann. GIF und TIFF werden als statisches Einzelbild eingefügt. SVG, HEIC und WebP sind nicht zugesichert; solche Bilder bei Bedarf zuerst als PNG/JPG speichern. Bilder werden als PNG eingebettet, mit Transparenz und ohne dauerhafte Sperre der Quelldatei. Kameraorientierung wird berücksichtigt, sofern als EXIF-Angabe vorhanden. Grenzen: 64 MB pro Datei und 64 Millionen Pixel pro Bild.

Geprüft: Laden von PNG/JPEG/BMP/GIF/TIFF, Bildnormalisierung für den Zwischenablagepfad, tatsächliche Darstellung auf der Folie, simuliertes Datei-Drop-Ereignis auf der Arbeitsfläche, Mehrfachimport, Rückgängig/Wiederholen, Speichern/Öffnen und Transparenz. Eine unabhängige PPTX-Bibliothek konnte die eingebetteten Bilder ebenfalls lesen. Die echte Windows-Zwischenablage und der Dateiauswahldialog wurden nicht automatisiert bedient.

## Version 1.3: Objektanimationen

Im Menü **Animationen …** lassen sich Texte, Formen und Bilder innerhalb einer Folie animieren. Unterstützt werden Erscheinen, Verschwinden, Ein-/Ausblenden, Ein-/Ausfliegen, Zoom ein/aus, Wischen ein/aus, Pulsieren, Drehen und Hüpfen.

1. Ein Objekt auswählen und **Animationen …** öffnen.
2. Objekt, Effekt, Startart, Dauer und Verzögerung wählen und **Effekt hinzufügen** drücken.
3. Für einen weiteren Effekt **Neuen Effekt vorbereiten** drücken, die Einstellungen wählen und erneut **Effekt hinzufügen** drücken. So kann dasselbe Objekt zuerst erscheinen und später verschwinden.
4. Vorhandene Effekte links auswählen, um ihre Einstellungen zu ändern. Die Pfeilknöpfe ändern die Reihenfolge; **Effekt entfernen** löscht den gewählten Eintrag.
5. **Vorschau** spielt die aktuelle Folie ab. **Übernehmen** speichert die Änderungen im geöffneten Dokument; **Strg+S** speichert die PPTX-Datei.

Startarten: **Beim_Klicken**, **Mit_Vorheriger**, **Nach_Vorheriger**. Ein erster Effekt mit „Mit“ oder „Nach“ startet automatisch beim Betreten der Folie. Dauer und Verzögerung sind bis 30 Sekunden einstellbar. Erscheinen und Verschwinden sind unmittelbar; die Dauer ist für diese beiden Effekte ohne sichtbare Bedeutung. Die Richtung gilt für Flug- und Wischeffekte.

Im Präsentationsmodus startet ein Klick, die rechte Pfeiltaste oder die Leertaste die nächste Effektgruppe. Ein Klick während einer laufenden Gruppe beendet diese sofort. Erst wenn keine Effekte mehr ausstehen, geht es zur nächsten Folie. **R** startet die aktuelle Folie samt Animationen neu; **←** geht zur vorherigen Folie und **Esc** beendet die Wiedergabe.

**Dateikompatibilität:** Die neuen Effekte werden als Folienwerk-Erweiterung in der PPTX gespeichert und beim erneuten Öffnen in Folienwerk wiederhergestellt. Sie werden derzeit nicht als native PowerPoint-Animationssequenz exportiert und deshalb in Microsoft PowerPoint nicht abgespielt. Bereits vorhandene native PowerPoint-Animationen bleiben wie bisher erhalten, werden von Folienwerk aber nicht ausgewertet. PNG-Export zeigt den statischen Bearbeitungsstand mit allen Objekten.

Geprüft: Erscheinen und Verschwinden desselben Objekts über mehrere Klicks, gleichzeitige und automatische Starts, Verzögerungen, Zwischenzustände aller Effekte, gerenderte Transparenz, Speichern/Öffnen, unabhängige Undo-Kopien sowie Entfernen und Wiederherstellen von Objektanimationen beim Löschen/Rückgängig. Die bisherigen Layout- und Löschtests bestehen ebenfalls. Das Animationsfenster wurde am Bildschirm kontrolliert; der vollständige Ablauf mit echter Maus-/Tastatureingabe wurde nicht durchgehend geprüft.

## Korrektur 1.2.1: Folien löschen

Eine Folie links in der Übersicht auswählen und **Entf** drücken. Alternativ den Knopf **Folie löschen**, das Menü **Folie → Folie löschen** oder das Rechtsklickmenü der Folienübersicht verwenden. **Objekt löschen** entfernt weiterhin nur das ausgewählte Element auf der Arbeitsfläche.

Beim Löschen der einzigen Folie wird eine leere Folie angelegt. **Strg+Z** stellt die gelöschte Folie mit ihrem Inhalt wieder her; **Strg+Y** wiederholt das Löschen.

Geprüft wurden die Löschaktionen für Folien und Objekte, Auswahl und Aktualisierung der Folienübersicht, Löschen am Listenende und der einzigen Folie, Rückgängig/Wiederholen sowie Speichern und erneutes Öffnen nach dem Löschen. Die Tests rufen die Anwendungsmethoden auf; ein vollständiger Test mit echter Tastatureingabe wurde nicht durchgeführt.

## Layout-Update 1.2

Text und Bild lassen sich jetzt kontrollierter gemeinsam verwenden:

- Importierte Text-Platzhalter übernehmen Position und Größe aus Folienlayout bzw. Master, sofern dort hinterlegt.
- Textfelder berücksichtigen Innenabstände, Zeilenumbruch, vertikale Ausrichtung und vorhandene Schriftverkleinerung.
- Bildausschnitte und Spiegelungen werden in der Vorschau berücksichtigt. Positionsänderungen erhalten diese Angaben in der PPTX.
- Neu eingefügte Texte und Bilder suchen freien Platz. Ist die Folie bereits voll, werden neue Objekte versetzt eingefügt; bestehende Inhalte werden nicht automatisch umgebaut.
- Beim Vergrößern oder Verkleinern eines Bildes bleibt das Seitenverhältnis gesperrt. Mit Shift beim Ziehen oder „Seitenverhältnis sperren“ in den Eigenschaften lässt sich das aufheben.
- Verschobene Objekte rasten an Folien- und Objektkanten sowie Mittellinien ein. Alt beim Ziehen deaktiviert das Einrasten.
- **Anordnen → Text links · Bild rechts** bzw. **Bild links · Text rechts** setzt genau ein Textfeld und ein Bild in zwei Spalten mit festen Abständen. Diese Änderung lässt sich rückgängig machen. Weitere Formen bleiben an ihrer Position.

Das Update wurde mit gezielten Tests für Layoutvererbung, Bildbeschnitt, Textabstände, Speichern/Öffnen, überlappungsfreie Platzierung bei freiem Platz, Zweispaltenlayout, Einrasten, Textbegrenzung und maßgleiche Darstellung bei 96/192 DPI geprüft. Die gerenderte Testfolie wurde visuell kontrolliert. Komplexe Gruppen, gemischte Textformatierungen und vollständige PowerPoint-Layouttreue bleiben Einschränkungen. Eine konkrete betroffene Benutzerdatei lag für diese Prüfung nicht vor.

Starte **Folienwerk-Windows.exe** per Doppelklick. Keine Installation, kein Microsoft Office, kein Konto und keine Internetverbindung erforderlich. Die Anwendung verwendet das in Windows enthaltene .NET Framework 4.x. Getestet auf diesem Windows-System; kein signiertes Installationspaket.

## Funktionen

- PPTX-Dateien öffnen, bearbeiten und speichern; Dateien auch ins Fenster ziehen.
- Folien hinzufügen, duplizieren, löschen und über das Menü „Folie“ umsortieren.
- Texte, Rechtecke, Ellipsen, Dreiecke und Bilder hinzufügen.
- Text per Doppelklick bearbeiten; Schrift, Größe, Ausrichtung und Farben ändern.
- Objekte mit der Maus verschieben; Griff unten rechts zum Ändern der Größe.
- Position, Größe und Drehung rechts im Eigenschaftenfenster bearbeiten.
- Ebenenreihenfolge, Kopieren/Einfügen, Rückgängig/Wiederholen.
- Hintergrundfarbe, Vollbild-Präsentation und PNG-Export.

## Tastatur

Strg+O öffnen · Strg+N neu · Strg+S speichern · Strg+Umschalt+S speichern unter · Strg+Z/Y rückgängig/wiederholen · Strg+C/V Objekt kopieren/einfügen · Entf Objekt löschen · F5 präsentieren.

Im Präsentationsmodus: Pfeiltasten, Bild auf/ab oder Leertaste zum Wechseln; Esc beendet die Präsentation. Textfelder und Eigenschafteneingaben verwenden ihre eigenen Tastenkombinationen.

## Grenzen dieser ersten Version

Dies ist ein grundlegender eigenständiger Editor, kein vollständiger Ersatz für Windows PowerPoint. Unterstützt wird das XML-basierte **.pptx**-Format; alte .ppt-Dateien, .pptm und verschlüsselte Dateien werden nicht unterstützt.

Die Darstellung importierter Dateien ist vereinfacht. Komplexe Folienmaster, Designs, manche Formen, Transparenz, Effekte, gemischte Textformatierungen und Schriften können anders aussehen. Nicht unterstützte Objekte wie Gruppen, Diagramme, Tabellen und Medien erscheinen im Editor als Platzhalter; im Präsentationsmodus werden diese Platzhalter ausgeblendet.

Unveränderte Originalobjekte und weitere Paketbestandteile bleiben beim Speichern erhalten. Verschieben und Größenänderungen erhalten vorhandene Textformatierungen. Bearbeitung von Text oder Schriftformatierung vereinheitlicht die Formatierung des betroffenen Textobjekts. Das Speichern bietet keine Garantie für einen verlustfreien PowerPoint-Roundtrip. Bei importierten Dateien mit „Speichern unter“ eine Kopie bearbeiten.

Nicht enthalten: Wiedergabe/Bearbeitung fremder PowerPoint-Animationen, Übergangseditor, SmartArt-Editor, Tabellen-/Diagrammeditor, Video-/Audiowiedergabe, VBA, Zusammenarbeit, Rechtschreibprüfung und PDF-Ausgabe. Originalanimationen bleiben im Paket, können aber nach strukturellen Änderungen ungültige Objektverweise enthalten. Folienverweise können nach dem Duplizieren oder Löschen abweichen.

## Prüfung und Quellcode

Automatisch geprüft: PPTX schreiben/lesen, Unicode und XML-Sonderzeichen, Bilder, Textänderungen, Position, erneutes Speichern, unabhängige Modellkopien und GDI-Rendering. Eine unabhängige Python-PPTX-Bibliothek konnte den erzeugten Export mit Text und Bild lesen. Die Oberfläche wurde gestartet und visuell kontrolliert; der weitere UI-Test wurde vom Benutzer mit Esc beendet. Kein Test gegen Microsoft PowerPoint, da es hier nicht installiert ist.

Der vollständige Quellcode liegt in `Folienwerk.cs`. `Bauen.ps1` kompiliert ihn mit dem Windows-.NET-Framework-Compiler neu.

## Update: schärfere Darstellung

DPI-Unterstützung für Windows-Skalierung und mehrere Monitore, automatische Skalierung der Oberfläche, angepasste Folienminiaturen, geglättete Schrift und hochwertige Bildinterpolation. PNG-Export jetzt mit 3840 Pixel Breite (bei 16:9: 3840 × 2160). Die Originalauflösung eingefügter Bilder bleibt maßgeblich. Erfordert .NET Framework 4.7.2 oder neuer. Die EXE und die danebenliegende .exe.config zusammen behalten. Der Build bindet Folienwerk.manifest ein.

Dateitests und 4K-Rendering bestanden. Die Darstellung bei mehreren physischen Monitoren und allen Windows-Skalierungsstufen wurde nicht visuell geprüft.
