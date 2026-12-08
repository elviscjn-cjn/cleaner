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
  <strong>Italiano</strong> ·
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

**Un task manager per Windows che ripulisce i processi e richiama subito i tuoi programmi residenti.**

cleaner è un task manager leggero per Windows scritto in C# e WPF. Oltre a visualizzare e terminare i processi, permette di chiudere con un clic i software superflui in base a una whitelist, fare pulizia completa prima dello spegnimento e rilanciare con un solo clic gli strumenti residenti nella barra di sistema (metodo di input, acquisizione schermo, traduzione, controllo del volume, ecc.) dopo la pulizia, risparmiandoti la fatica di riaprirli manualmente uno per uno.

## Anteprima dell'interfaccia

| Finestra principale (Scuro) | Finestra principale (Chiaro) |
| :---: | :---: |
| ![Finestra principale scuro](images/main-dark.png) | ![Finestra principale chiaro](images/main-light.png) |

| Interfaccia in inglese | Finestra di alimentazione e pulizia | Menu rapido della barra di sistema |
| :---: | :---: | :---: |
| ![Interfaccia in inglese](images/main-en.png) | ![Finestra di alimentazione](images/power-dialog.png) | ![Menu della barra di sistema](images/tray-menu.png) |

## Funzionalità

- **Monitoraggio dei processi**: mostra i processi attivi della sessione corrente raggruppati per nome del programma (espandibili), con titolo della finestra, PID, percentuale CPU, utilizzo della memoria fisica e stato di protezione; facendo clic sull'intestazione di colonna è possibile ordinare per memoria, CPU, PID o stato. Supporta ricerca in tempo reale (`Ctrl+F`), filtro per stato, selezione multipla trascinando con il tasto sinistro, doppio clic per aggiungere o rimuovere rapidamente dalla whitelist, menu contestuale (termina, aggiungi/rimuovi da whitelist, lista di conservazione profonda o protezione di sistema, copia informazioni del processo, apri percorso del file), `Delete` per terminare la selezione (con possibilità di annullare riavviando rapidamente tramite la barra di notifica dopo la chiusura) e `F5` per aggiornare.
- **Pulizia con un clic**: chiude con un clic tutti i programmi non presenti nella whitelist né nella lista di protezione di sistema. Consente di scegliere tra «chiusura graduale prima → terminazione forzata al timeout» (tempo massimo di attesa regolabile tra 500–4000 ms) e «terminazione forzata immediata», con opzioni per chiudere anche tutte le finestre di cartelle di Esplora file (senza riavviare la barra delle applicazioni) e mostrare una finestra di anteprima e conferma prima della pulizia, visualizzando la memoria totale liberata al termine.
- **Pulizia profonda**: mantiene solo i processi nella lista di conservazione profonda e nella protezione centrale di sistema (con opzione per riutilizzare la whitelist ordinaria), ideale per liberare memoria o ripulire tutto prima di spegnere il PC.
- **Ripristino dei programmi residenti**: avvia silenziosamente in sequenza i programmi residenti abilitati e attualmente non in esecuzione secondo la lista di ripristino, consentendo di spostare le voci su/giù per regolare l'ordine di ripristino, impostare un ritardo di avvio scaglionato (0 / 300 / 800 / 1500 ms) e mostrando chiaramente il programma e il motivo in caso di avvio non riuscito; supporta sia i normali `.exe` (anche con argomenti di avvio) sia le app UWP (`shell:AppsFolder\...`).
- **Finestra di pulizia e alimentazione**: supporta lo spegnimento o il riavvio dopo la pulizia secondo il criterio scelto, offrendo anche un accesso diretto per spegnere o riavviare senza pulizia. È possibile personalizzare la modalità di pulizia prima dello spegnimento (pulizia profonda / pulizia con un clic / chiudi solo le cartelle / nessuna pulizia), il conto alla rovescia di sicurezza (0 / 3 / 5 / 10 secondi, annullabile o eseguibile subito in qualsiasi momento), il tempo di attesa per la scrittura su disco dopo la pulizia (0 / 450 / 1000 / 2000 ms) e l'aggiunta opzionale del parametro forzato `/f`.
- **Whitelist e protezione da chiusure accidentali**:
  - Whitelist, lista di conservazione profonda e protezione centrale di sistema supportano i caratteri jolly `*` e `?`, l'attivazione/disattivazione per singola voce, l'importazione sfogliando file `.exe`, la modifica con doppio clic, l'eliminazione multipla e il ripristino dei valori predefiniti, con sincronizzazione in tempo reale nei file `.txt` della stessa cartella.
  - 11 processi critici di sistema anti-BSOD (`system`, `idle`, `registry`, `smss`, `csrss`, `wininit`, `winlogon`, `services`, `lsass`, `dwm` e `cleaner` stesso) sono bloccati in modo permanente da una protezione a livello kernel e non vengono mai terminati in nessuna modalità.
- **Area di notifica, scorciatoie globali e menu del desktop**: supporta la riduzione nella barra di sistema alla chiusura, l'avvio silenzioso nell'area di notifica all'avvio di Windows, 5 combinazioni selezionabili di scorciatoie globali per la pulizia con un clic e l'aggiunta del comando rapido «Pulizia profonda» al menu contestuale di uno spazio vuoto del desktop di Windows.
- **Leggerezza e animazioni**: quando la finestra viene ridotta a icona o nascosta nell'area di notifica, mette automaticamente in pausa aggiornamento e animazioni e recupera la memoria inattiva; include temi scuro e chiaro integrati (`Ctrl+T` per un passaggio fluido, segue il sistema per impostazione predefinita) e interfaccia bilingue in cinese semplificato e inglese (segue la lingua di sistema per impostazione predefinita, selezionabile nelle impostazioni e salvata in `cleaner.ini`).

### Parametri da riga di comando

| Parametro | Funzione |
| --- | --- |
| `--clean` / `-s` | Esegue la pulizia con un clic senza interfaccia e mostra una notifica nella barra di sistema al termine |
| `--deepclean` / `--deep` | Esegue la pulizia profonda senza interfaccia |
| `--autostart` / `--tray` | Avvia direttamente in modo silenzioso nell'area di notifica |
| `--theme Light\|Dark` | Imposta temporaneamente il tema chiaro o scuro |
| `--lang zh\|en` | Imposta temporaneamente l'interfaccia in cinese o inglese |

## Compilazione

Ambiente di esecuzione e compilazione: Windows 10 / 11; è sufficiente il .NET Framework 4.x integrato nel sistema, senza dover installare Visual Studio.

```powershell
powershell -ExecutionPolicy Bypass -File src\build.ps1
```

Lo script richiama `C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe` e genera `cleaner.exe` nella directory radice del repository. Se manca il file icona `src\app.ico`, esegue automaticamente prima `src\generate_logo.ps1` per crearlo.

## File di dati

cleaner legge e scrive i seguenti file di configurazione personali nella stessa directory dell'eseguibile (già inclusi in `.gitignore`, non vengono inviati al repository):

| File | Scopo |
| --- | --- |
| `cleaner.ini` | Impostazioni del programma (tema, lingua, scorciatoia, criteri di pulizia e spegnimento, ecc.) |
| `白名单.txt` | Regole dei programmi da mantenere durante la pulizia con un clic |
| `深度保留名单.txt` | Regole dei programmi da mantenere durante la pulizia profonda |
| `系统保护名单.txt` | Regole personalizzabili di protezione di sistema |
| `常驻恢复清单.txt` | Elenco dei programmi residenti da ripristinare; vedi l'esempio di formato in [examples/常驻恢复清单.example.txt](../examples/常驻恢复清单.example.txt) |
| `cleaner-error.log` | Registro degli errori salvato in caso di avvio non riuscito |

Al primo avvio, i file delle liste vengono generati automaticamente dai modelli predefiniti integrati.

> Aggiornamento dalla versione precedente «进程与软件清理管家»: al primo avvio il vecchio file `清理管家配置.ini` viene copiato automaticamente in `cleaner.ini` (mantenendo il file originale), mentre i file delle liste conservano i nomi originali senza richiedere migrazione; attivando o disattivando «Avvio automatico» o «Menu contestuale del desktop» nella nuova versione vengono ripulite anche le voci di registro rimaste dalla versione precedente.

## Licenza

Copyright (C) 2026 Elvis

Questo progetto è distribuito in open source sotto licenza [GNU General Public License v3.0 (GPL-3.0)](../LICENSE): puoi usarlo, modificarlo e ridistribuirlo liberamente, ma pubblicando versioni modificate devi rilasciare anch'esse l'intero codice sorgente sotto GPL-3.0.
