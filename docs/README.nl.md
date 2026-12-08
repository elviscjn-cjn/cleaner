<p align="center">
  <a href="../README.md">简体中文</a> ·
  <a href="README.en.md">English</a> ·
  <a href="README.zh-TW.md">繁體中文</a> ·
  <a href="README.ja.md">日本語</a> ·
  <a href="README.ko.md">한국어</a> ·
  <a href="README.es.md">Español</a> ·
  <a href="README.fr.md">Français</a> ·
  <a href="README.de.md">Deutsch</a> ·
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
  <strong>Nederlands</strong> ·
  <a href="README.uk.md">Українська</a>
</p>

# cleaner

**Een lichtgewicht Windows-taakbeheerder die ongewenste software opruimt en je vaste achtergrondprogramma's daarna direct weer terugbrengt.**

cleaner is een lichtgewicht taakbeheerder voor Windows, geschreven in C# en WPF. Naast het bekijken en beëindigen van processen kun je met één klik ongewenste programma's sluiten op basis van een whitelist, de computer vóór het afsluiten grondig opschonen en na het opschonen al je vaste systeemvak-tools (invoermethoden, schermopname, vertaaltools, volumeregeling enz.) met één klik weer opstarten, zodat je ze niet stuk voor stuk handmatig hoeft te openen.

## Interfacevoorbeeld

| Hoofdvenster (donker) | Hoofdvenster (licht) |
| :---: | :---: |
| ![Hoofdvenster donker](images/main-dark.png) | ![Hoofdvenster licht](images/main-light.png) |

| Engelse interface | Dialoogvenster voor opschonen en afsluiten | Systeemvakmenu |
| :---: | :---: | :---: |
| ![Engelse interface](images/main-en.png) | ![Dialoogvenster voor afsluiten](images/power-dialog.png) | ![Systeemvakmenu](images/tray-menu.png) |

## Functies

- **Procesbewaking**: Toont actieve processen van de huidige sessie gegroepeerd op programmanaam (uitklapbaar), inclusief venstertitel, PID, CPU-percentage, fysiek geheugengebruik en beschermingsstatus; klik op een kolomkop om te sorteren op geheugen, CPU, PID of status. Ondersteunt live zoeken (`Ctrl+F`), statusfiltering, meervoudige selectie door te slepen met de linkermuisknop, dubbelklikken om snel toe te voegen aan of te verwijderen uit de whitelist, een contextmenu (beëindigen, toevoegen aan/verwijderen uit whitelist, diepe behoudslijst of systeembescherming, procesgegevens kopiëren, bestandslocatie openen), geselecteerde items beëindigen met `Delete` (met snelle optie om het proces via de meldingsbalk opnieuw te starten en de actie ongedaan te maken) en vernieuwen met `F5`.
- **Opschonen met één klik**: Sluit met één klik alle programma's die niet op de whitelist of de systeembeschermingslijst staan. Je kunt schakelen tussen "eerst netjes afsluiten → na time-out geforceerd beëindigen" (wachttijd instelbaar van 500–4000 ms) en "direct geforceerd beëindigen". Ondersteunt ook het direct sluiten van alle mapvensters van Verkenner (zonder de taakbalk opnieuw op te starten) en een voorbeeld-/bevestigingsvenster vóór het opschonen, en toont na afloop het totaal vrijgemaakte geheugen.
- **Grondige opschoning**: Behoudt alleen programma's op de diepe behoudslijst en essentiële beveiligde systeemprocessen (kan desgewenst worden omgeschakeld naar de gewone whitelist). Ideaal om geheugen vrij te maken of alles op te ruimen vóór het afsluiten.
- **Vaste apps herstellen**: Start op basis van de herstellijst één voor één op de achtergrond alle ingeschakelde vaste achtergrondprogramma's die momenteel niet actief zijn opnieuw op; ondersteunt omhoog/omlaag verplaatsen om de herstelvolgorde aan te passen en een gespreide opstartvertraging (0 / 300 / 800 / 1500 ms), en geeft bij een mislukte start duidelijk het betreffende programma en de oorzaak aan. Zowel gewone `.exe`-bestanden (inclusief opstartparameters) als UWP-apps (`shell:AppsFolder\...`) worden ondersteund.
- **Dialoogvenster voor opschonen en energiebeheer**: Ondersteunt afsluiten of opnieuw opstarten na opschoning volgens het gekozen beleid, maar biedt ook een directe optie om af te sluiten of opnieuw op te starten zonder op te schonen. Je kunt de opschoningsmethode vóór het afsluiten aanpassen (Grondige opschoning / Opschonen met één klik / Alleen mappen sluiten / Niet opschonen), de aftelbuffer instellen (0 / 3 / 5 / 10 seconden, op elk moment te annuleren of direct uit te voeren), de wachttijd voor schijfsynchronisatie na opschoning kiezen (0 / 450 / 1000 / 2000 ms) en bepalen of de forceerparameter `/f` wordt meegegeven.
- **Whitelist en bescherming tegen per ongeluk beëindigen**:
  - De whitelist, diepe behoudslijst en kern-systeembescherming ondersteunen de jokertekens `*` en `?`, afzonderlijk in- en uitschakelen van regels, importeren door naar `.exe`-bestanden te bladeren, bewerken via dubbelklikken, in bulk verwijderen en standaardwaarden herstellen. Wijzigingen worden direct gesynchroniseerd met de `.txt`-bestanden in dezelfde map.
  - 11 kritieke anti-BSOD-kernprocessen (`system`, `idle`, `registry`, `smss`, `csrss`, `wininit`, `winlogon`, `services`, `lsass`, `dwm` en `cleaner` zelf) zijn vast vergrendeld door de kernbeveiliging en worden in geen enkele modus beëindigd.
- **Systeemvak, globale sneltoetsen en bureaubladmenu**: Ondersteunt minimaliseren naar het systeemvak bij sluiten, stil automatisch starten naar het systeemvak bij aanmelden, 5 selecteerbare globale sneltoetsen voor opschonen met één klik en een snelkoppeling voor "Grondige opschoning" in het contextmenu van het Windows-bureaublad.
- **Lichtgewicht en animaties**: Pauzeert automatisch het vernieuwen en animaties en geeft inactief geheugen vrij zodra het venster wordt geminimaliseerd of naar het systeemvak wordt verborgen; bevat een ingebouwd donker en licht thema (vloeiend schakelen met `Ctrl+T`, volgt standaard het systeemthema) en een tweetalige interface in Vereenvoudigd Chinees en Engels (volgt standaard de systeemtaal en kan in de instellingen worden gewijzigd en opgeslagen in `cleaner.ini`).

### Opdrachtregelparameters

| Parameter | Functie |
| --- | --- |
| `--clean` / `-s` | Voert opschonen met één klik uit zonder venster en toont na afloop een systeemvakmelding |
| `--deepclean` / `--deep` | Voert grondige opschoning uit zonder gebruikersinterface |
| `--autostart` / `--tray` | Start direct stil op in het systeemvak |
| `--theme Light\|Dark` | Gebruikt tijdelijk het lichte of donkere thema |
| `--lang zh\|en` | Gebruikt tijdelijk de Chinese of Engelse interface |

## Compileren

Uitvoerings- en bouwomgeving: Windows 10 / 11 met het standaard ingebouwde .NET Framework 4.x; Visual Studio is niet vereist.

```powershell
powershell -ExecutionPolicy Bypass -File src\build.ps1
```

Het script roept `C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe` aan en genereert `cleaner.exe` in de hoofdmap van de repository. Als het pictogrambestand `src\app.ico` ontbreekt, wordt eerst automatisch `src\generate_logo.ps1` uitgevoerd om het aan te maken.

## Gegevensbestanden

cleaner leest en schrijft de volgende persoonlijke configuratiebestanden in dezelfde map als het uitvoerbare bestand (deze staan in `.gitignore` en worden niet gecommit naar de repository):

| Bestand | Doel |
| --- | --- |
| `cleaner.ini` | Programma-instellingen (thema, taal, sneltoetsen, opschonings- en afsluitbeleid enz.) |
| `白名单.txt` | Regels voor software die behouden blijft bij opschonen met één klik |
| `深度保留名单.txt` | Regels voor software die behouden blijft bij grondige opschoning |
| `系统保护名单.txt` | Aanpasbare regels voor systeembescherming |
| `常驻恢复清单.txt` | Lijst met vaste apps die hersteld moeten worden; zie [examples/常驻恢复清单.example.txt](../examples/常驻恢复清单.example.txt) voor een formaatvoorbeeld |
| `cleaner-error.log` | Foutlogboek dat wordt geschreven als het opstarten mislukt |

Bij de eerste keer opstarten worden de lijstbestanden automatisch aangemaakt op basis van de ingebouwde standaardsjablonen.

> Upgraden vanaf de oudere versie "进程与软件清理管家": bij de eerste start wordt het oude bestand `清理管家配置.ini` automatisch gekopieerd naar `cleaner.ini` (het oude bestand blijft behouden). De lijstbestanden behouden hun oorspronkelijke namen en hoeven niet te worden gemigreerd. Wanneer je in de nieuwe versie "Automatisch starten bij opstarten" of "Bureaublad-contextmenu" aan- of uitzet, worden ook oude registervermeldingen van de vorige versie automatisch opgeruimd.

## Licentie

Copyright (C) 2026 Elvis

Dit project is open source uitgebracht onder de [GNU General Public License v3.0 (GPL-3.0)](../LICENSE): je mag het vrij gebruiken, aanpassen en herdistribueren, maar bij het publiceren van gewijzigde versies moet je eveneens de volledige broncode onder GPL-3.0 open source beschikbaar stellen.
