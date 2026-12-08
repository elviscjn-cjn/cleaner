<p align="center">
  <a href="../README.md">简体中文</a> ·
  <a href="README.en.md">English</a> ·
  <a href="README.zh-TW.md">繁體中文</a> ·
  <a href="README.ja.md">日本語</a> ·
  <a href="README.ko.md">한국어</a> ·
  <a href="README.es.md">Español</a> ·
  <a href="README.fr.md">Français</a> ·
  <strong>Deutsch</strong> ·
  <a href="README.ru.md">Русский</a> ·
  <a href="README.pt.md">Português</a> ·
  <a href="README.it.md">Italiano</a> ·
  <a href="README.ar.md">العربية</a> ·
  <a href="README.hi.md">हिन्दी</a> ·
  <a href="README.id.md">Bahasa Indonesia</a> ·
  <a href="README.vi.md">Tiếng Việt</a> ·
  <a href="README.th.md">ไทย</a> ·
  <a href="README.tr.md">Türkçe</a> ·
  <a href="README.pl.md">Polski</a> ·
  <a href="README.nl.md">Nederlands</a> ·
  <a href="README.uk.md">Українська</a>
</p>

# cleaner

**Ein Windows-Task-Manager, der aufräumt und Ihre Hintergrundprogramme anschließend direkt wieder zurückholt.**

cleaner ist ein schlanker Windows-Task-Manager, entwickelt in C# und WPF. Neben dem Anzeigen und Beenden von Prozessen schließt er unerwünschte Programme anhand einer Whitelist mit einem Klick, räumt vor dem Herunterfahren gründlich auf und startet Ihre gewohnten Tray-Tools (Eingabemethoden, Screenshot-Tools, Übersetzer, Lautstärkeregelung usw.) nach der Bereinigung mit einem Klick wieder neu, sodass Sie diese nicht einzeln manuell öffnen müssen.

## Oberflächenvorschau

| Hauptfenster (Dunkel) | Hauptfenster (Hell) |
| :---: | :---: |
| ![Hauptfenster dunkel](images/main-dark.png) | ![Hauptfenster hell](images/main-light.png) |

| Englische Oberfläche | Energie- & Bereinigungsdialog | Tray-Schnellmenü |
| :---: | :---: | :---: |
| ![Englische Oberfläche](images/main-en.png) | ![Energiedialog](images/power-dialog.png) | ![Tray-Menü](images/tray-menu.png) |

## Funktionen

- **Laufzeitüberwachung**: Zeigt die aktiven Prozesse der aktuellen Sitzung gruppiert nach Programmnamen (aufklappbar) mit Fenstertitel, PID, CPU-Auslastung, physischer Speicherauslastung und Schutzstatus an; ein Klick auf eine Spaltenüberschrift sortiert nach Speicher, CPU, PID oder Status. Unterstützt Echtzeitsuche (`Ctrl+F`), Statusfilter, Mehrfachauswahl per Ziehen mit der linken Maustaste, Doppelklick zum schnellen Hinzufügen oder Entfernen aus der Whitelist, Kontextmenü (Beenden, Hinzufügen/Entfernen für Whitelist, Tiefen-Aufbewahrungsliste und Systemschutz, Prozessinformationen kopieren, Dateispeicherort öffnen), `Delete` zum Beenden der Auswahl (mit schnellem Rückgängigmachen durch Neustart über die Hinweiszeile nach dem Beenden) sowie `F5` zum Aktualisieren.
- **Ein-Klick-Bereinigung**: Schließt mit einem Klick alle Programme, die weder auf der Whitelist noch auf der Systemschutzliste stehen. Bietet die Wahl zwischen „Erst sanft schließen → nach Zeitüberschreitung erzwingen“ (Wartezeit zwischen 500–4000 ms einstellbar) und „Sofort erzwingen“, schließt auf Wunsch auch alle Ordnerfenster des Datei-Explorers (ohne die Taskleiste neu zu starten), zeigt optional vorab einen Vorschau- und Bestätigungsdialog und blendet nach Abschluss der Bereinigung den insgesamt freigegebenen Speicher ein.
- **Tiefenbereinigung**: Behält nur Einträge der Tiefen-Aufbewahrungsliste und den Kernsystemschutz (wahlweise kann auch die normale Whitelist übernommen werden) — ideal zum Freigeben von Arbeitsspeicher oder zum Aufräumen vor dem Herunterfahren.
- **Hintergrundprogramme wiederherstellen**: Startet gemäß der Wiederherstellungsliste der Reihe nach still alle aktivierten, derzeit nicht laufenden Hintergrundprogramme; unterstützt das Verschieben nach oben/unten zum Anpassen der Wiederherstellungsreihenfolge, eine gestaffelte Startverzögerung (0 / 300 / 800 / 1500 ms) sowie klare Hinweise mit Programmname und Ursache bei Startfehlern. Unterstützt sowohl herkömmliche `.exe`-Dateien (inklusive Startparametern) als auch UWP-Apps (`shell:AppsFolder\...`).
- **Bereinigungs- & Energiedialog**: Ermöglicht das Herunterfahren oder Neustarten nach einer richtlinienbasierten Bereinigung sowie direktes Herunterfahren/Neustarten ohne Bereinigung. Anpassbar sind die Bereinigungsmethode vor dem Herunterfahren (Tiefenbereinigung / Ein-Klick-Bereinigung / nur Ordner schließen / keine Bereinigung), der Countdown-Puffer (0 / 3 / 5 / 10 Sekunden, jederzeit abbrechbar oder sofort ausführbar), die Wartezeit zum Speichern auf die Festplatte nach der Bereinigung (0 / 450 / 1000 / 2000 ms) sowie die optionale Übergabe des Erzwingen-Parameters `/f`.
- **Whitelists & Schutz vor versehentlichem Beenden**:
  - Whitelist, Tiefen-Aufbewahrungsliste und Kernsystemschutz unterstützen die Platzhalter `*` und `?`, das einzelne Aktivieren/Deaktivieren, den Import durch Durchsuchen von `.exe`-Dateien, Bearbeitung per Doppelklick, Massenlöschung sowie das Zurücksetzen auf Standardwerte. Änderungen werden in Echtzeit mit den `.txt`-Dateien im selben Verzeichnis synchronisiert.
  - 11 Bluescreen-kritische Kernprozesse (`system`, `idle`, `registry`, `smss`, `csrss`, `wininit`, `winlogon`, `services`, `lsass`, `dwm` sowie `cleaner` selbst) sind dauerhaft per Kernsperre geschützt und werden in keinem Modus beendet.
- **Infobereich (Tray), globale Hotkeys & Desktop-Kontextmenü**: Unterstützt Minimieren in den Infobereich beim Schließen, stillen Autostart in den Infobereich beim Systemstart, 5 wählbare globale Hotkeys für die Ein-Klick-Bereinigung sowie das Hinzufügen einer Schnellverknüpfung „Tiefenbereinigung“ zum Kontextmenü einer freien Fläche auf dem Windows-Desktop.
- **Leichtgewichtig & Animationen**: Beim Minimieren oder Ausblenden des Fensters in den Infobereich werden Aktualisierung und Animationen automatisch pausiert und ungenutzter Speicher freigegeben; enthält ein integriertes dunkles und helles Design (`Ctrl+T` zum sanften Umschalten, folgt standardmäßig dem System) sowie eine zweisprachige Oberfläche auf vereinfachtem Chinesisch und Englisch (folgt standardmäßig der Systemsprache, in den Einstellungen umschaltbar und in `cleaner.ini` gespeichert).

### Befehlszeilenparameter

| Parameter | Wirkung |
| --- | --- |
| `--clean` / `-s` | Führt die Ein-Klick-Bereinigung ohne Oberfläche aus und zeigt nach Abschluss eine Tray-Benachrichtigung an |
| `--deepclean` / `--deep` | Führt die Tiefenbereinigung ohne Oberfläche aus |
| `--autostart` / `--tray` | Startet direkt still im Infobereich (Tray) |
| `--theme Light\|Dark` | Legt vorübergehend das helle oder dunkle Design fest |
| `--lang zh\|en` | Legt vorübergehend die chinesische oder englische Oberfläche fest |

## Erstellen (Build)

Laufzeit- und Build-Umgebung: Windows 10 / 11 mit dem im System enthaltenen .NET Framework 4.x; Visual Studio ist nicht erforderlich.

```powershell
powershell -ExecutionPolicy Bypass -File src\build.ps1
```

Das Skript ruft `C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe` auf und erzeugt `cleaner.exe` im Stammverzeichnis des Repositorys. Fehlt die Symboldatei `src\app.ico`, wird zuvor automatisch `src\generate_logo.ps1` ausgeführt, um sie zu erstellen.

## Datendateien

cleaner liest und schreibt folgende persönliche Konfigurationsdateien im selben Verzeichnis wie die ausführbare Datei (sie sind bereits in `.gitignore` eingetragen und werden nicht ins Repository übertragen):

| Datei | Zweck |
| --- | --- |
| `cleaner.ini` | Programmeinstellungen (Design, Sprache, Hotkey, Bereinigungs- und Herunterfahrstrategien usw.) |
| `白名单.txt` | Regeln für Programme, die bei der Ein-Klick-Bereinigung behalten werden |
| `深度保留名单.txt` | Regeln für Programme, die bei der Tiefenbereinigung behalten werden |
| `系统保护名单.txt` | Anpassbare Systemschutzregeln |
| `常驻恢复清单.txt` | Liste der wiederherzustellenden Hintergrundprogramme; Formatbeispiel siehe [examples/常驻恢复清单.example.txt](../examples/常驻恢复清单.example.txt) |
| `cleaner-error.log` | Fehlerprotokoll bei fehlgeschlagenem Start |

Beim ersten Start werden die Listendateien automatisch anhand der integrierten Standardvorlagen erstellt.

> Upgrade von der älteren Version „进程与软件清理管家“: Beim ersten Start wird die alte Datei `清理管家配置.ini` automatisch nach `cleaner.ini` kopiert (die alte Datei bleibt erhalten), während die Listendateien ihre ursprünglichen Dateinamen behalten und keine Migration erfordern. Beim Umschalten von „Autostart“ oder „Desktop-Kontextmenü“ in der neuen Version werden verbleibende Registrierungseinträge der alten Version gleich mit bereinigt.

## Lizenz

Copyright (C) 2026 Elvis

Dieses Projekt ist Open Source unter der [GNU General Public License v3.0 (GPL-3.0)](../LICENSE): Sie dürfen es frei verwenden, ändern und weiterverbreiten, müssen jedoch bei der Veröffentlichung geänderter Versionen den gesamten Quellcode ebenfalls unter GPL-3.0 offenlegen.
