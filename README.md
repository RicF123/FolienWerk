# FolienWerk

Eigenständiger PPTX-Editor für Windows, ohne Microsoft Office. Enthält Texte, Bilder, Formen, Folienreihenfolge, Foliennummern, eigene Objektanimationen, Notizen und eine Referentenansicht für zwei Bildschirme.

## Herunterladen und installieren

Unter [GitHub Releases](https://github.com/RicF123/FolienWerk/releases/latest) die Datei **FolienWerk-Setup-<Version>.exe** herunterladen und starten. Sie installiert FolienWerk für den aktuellen Benutzer ohne Administratorrechte. Desktop- und Startmenüverknüpfungen starten über den stabilen Launcher immer die aktive Version. Die Desktopverknüpfung ist vorausgewählt und lässt sich im Assistenten abwählen. Die App hat ein eigenes Symbol in EXE, Taskleiste und Verknüpfungen.

Alternativ das portable ZIP vollständig entpacken und `Folienwerk-Windows.exe` starten. Die bisherigen ZIP-Updates bleiben kompatibel. Eine Installation lässt sich in Windows unter **Installierte Apps → FolienWerk → Deinstallieren** entfernen. Bei Aktualisierungen zusätzlich erzeugte alte Versionsordner können als Rückfallebene bestehen bleiben.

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
./scripts/Build-Installer.ps1
./scripts/Test-Installer.ps1
```

Der App-Build verwendet den mit Windows gelieferten .NET-Framework-C#-Compiler und benötigt keine NuGet-Pakete. Ausgaben liegen in `dist/`; `build/` enthält generierte Versionsinformationen. Der Installer-Build lädt den offiziellen Inno-Setup-Compiler 6.7.3, prüft dessen festgelegte SHA-256-Summe und entpackt ihn nur portabel in `build/tools/`. Der Installer-Test baut eine separate Variante mit allen Installations-/Verknüpfungspfaden im Testordner und ohne Windows-Deinstallationsregistrierung.

Die Vektorquelle des Symbols liegt in `assets/FolienWerk.svg`; `tools/IconBuilder.cs` erzeugt das Windows-ICO mit neun Größen und die PNG-Vorschau. Die erzeugten Symbole sind eingecheckt, damit der Standard-Build keine Grafikkonvertierung benötigt.

## Eine neue Version veröffentlichen

1. `VERSION` auf eine neue stabile Nummer im Format `MAJOR.MINOR.PATCH` erhöhen.
2. `RELEASE_NOTES.md` aktualisieren.
3. Änderungen nach `main` pushen.

GitHub Actions baut und testet App und Installer auf Windows. Bei Erfolg und einer noch nicht veröffentlichten Versionsnummer erstellt der Workflow einen Tag und ein GitHub Release mit portablem ZIP, Windows-Setup und beiden SHA-256-Dateien. Ein bestehendes Release wird nicht überschrieben. Ohne Änderung an `VERSION` laufen Build und Tests, aber es entsteht kein neues Release. Der Workflow kann auch manuell gestartet werden; Veröffentlichungen sind auf `main` beschränkt.

## Dateikompatibilität

Dies ist kein vollständiger PowerPoint-Ersatz. Unterstützt wird `.pptx`; alte `.ppt`, `.pptm` und verschlüsselte Dateien werden nicht unterstützt. Komplexe Master, Gruppen, SmartArt, Diagramme und gemischte Textformatierungen können abweichen. Eigene Animationen werden in FolienWerk wiedergegeben, aber noch nicht als native PowerPoint-Animationen exportiert. Bei importierten Präsentationen eine Kopie bearbeiten. Weitere Funktionen und Grenzen stehen in `Anleitung.md`.
