# FolienWerk

Eigenständiger PPTX-Editor für Windows, ohne Microsoft Office. Enthält Texte, Bilder, Formen, Folienreihenfolge, Foliennummern, eigene Objektanimationen, Notizen und eine Referentenansicht für zwei Bildschirme.

## Herunterladen und installieren

Das aktuelle ZIP unter [GitHub Releases](https://github.com/RicF123/FolienWerk/releases/latest) herunterladen und vollständig entpacken. `Folienwerk-Windows.exe` starten. Für eine Installation ohne Administratorrechte **Hilfe & Updates → Für diesen Benutzer installieren** wählen. Danach den Startmenüeintrag **FolienWerk** benutzen.

Erfordert Windows mit .NET Framework 4.7.2 oder neuer. Die Anwendung wird als unsigniertes portables Windows-Programm bereitgestellt.

## Aktualisieren

**Hilfe & Updates → Updates suchen** prüft das neueste stabile GitHub Release. Optional lässt sich die Prüfung beim Start aktivieren. Vor einem Update fragt die App nach; Downloads werden per SHA-256 und eingebetteter Programmversion geprüft. Vor dem Neustart können geänderte Präsentationen gespeichert werden.

Installationen liegen unter `%LOCALAPPDATA%\FolienWerk\versions\<Version>`. Ein stabiler Launcher und `current.txt` wählen die aktive Version. Alte Versionen bleiben als Rückfallebene erhalten. Eine noch laufende alte EXE wird nicht überschrieben. Wer aus einem alten entpackten ZIP startet, startet dessen alte Version; den Startmenüeintrag verwenden.

Es werden keine Zugangsdaten benötigt. Updateabfragen kontaktieren die öffentliche GitHub-Releases-API; die optionale Startprüfung ist zunächst ausgeschaltet. Es gibt keine Hintergrundaktualisierung ohne Nachfrage.

## Bauen und testen

In PowerShell aus dem Repository:

```powershell
./scripts/Build.ps1
./scripts/Test.ps1
./scripts/Package.ps1
```

Der Build verwendet den mit Windows gelieferten .NET-Framework-C#-Compiler und benötigt keine NuGet-Pakete. Ausgaben liegen in `dist/`; `build/` enthält generierte Versionsinformationen.

## Eine neue Version veröffentlichen

1. `VERSION` auf eine neue stabile Nummer im Format `MAJOR.MINOR.PATCH` erhöhen.
2. `RELEASE_NOTES.md` aktualisieren.
3. Änderungen nach `main` pushen.

GitHub Actions baut und testet die App auf Windows. Bei Erfolg und einer noch nicht veröffentlichten Versionsnummer erstellt der Workflow einen Tag und ein GitHub Release mit `FolienWerk-Windows.zip` und der zugehörigen SHA-256-Datei. Ein bestehendes Release wird nicht überschrieben. Ohne Änderung an `VERSION` laufen Build und Tests, aber es entsteht kein neues Release. Der Workflow kann auch manuell gestartet werden; Veröffentlichungen sind auf `main` beschränkt.

## Dateikompatibilität

Dies ist kein vollständiger PowerPoint-Ersatz. Unterstützt wird `.pptx`; alte `.ppt`, `.pptm` und verschlüsselte Dateien werden nicht unterstützt. Komplexe Master, Gruppen, SmartArt, Diagramme und gemischte Textformatierungen können abweichen. Eigene Animationen werden in FolienWerk wiedergegeben, aber noch nicht als native PowerPoint-Animationen exportiert. Bei importierten Präsentationen eine Kopie bearbeiten. Weitere Funktionen und Grenzen stehen in `Anleitung.md`.
