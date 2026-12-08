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
  <strong>Polski</strong> ·
  <a href="README.nl.md">Nederlands</a> ·
  <a href="README.uk.md">Українська</a>
</p>

# cleaner

**Menedżer zadań dla systemu Windows, który potrafi posprzątać uruchomione aplikacje, a potem przywrócić Twoje programy działające w tle.**

cleaner to lekki menedżer zadań dla systemu Windows napisany w języku C# z użyciem WPF. Oprócz podglądu i kończenia procesów pozwala jednym kliknięciem zamknąć zbędne programy na podstawie białej listy, dokładnie oczyścić system przed wyłączeniem komputera, a po sprzątaniu jednym kliknięciem ponownie uruchomić narzędzia rezydujące w zasobniku systemowym (metody wprowadzania, narzędzia do zrzutów ekranu, tłumacze, kontrolery głośności itp.), eliminując konieczność ręcznego otwierania ich po kolei.

## Podgląd interfejsu

| Okno główne (ciemny motyw) | Okno główne (jasny motyw) |
| :---: | :---: |
| ![Okno główne — ciemny motyw](images/main-dark.png) | ![Okno główne — jasny motyw](images/main-light.png) |

| Interfejs angielski | Okno zasilania i czyszczenia | Menu zasobnika systemowego |
| :---: | :---: | :---: |
| ![Interfejs angielski](images/main-en.png) | ![Okno zasilania](images/power-dialog.png) | ![Menu zasobnika](images/tray-menu.png) |

## Funkcje

- **Monitorowanie działania**: Wyświetla procesy uruchomione w bieżącej sesji, zgrupowane według nazwy programu (z możliwością rozwijania), wraz z tytułem okna, numerem PID, użyciem CPU (%), zużyciem pamięci fizycznej i statusem ochrony; kliknięcie nagłówka kolumny pozwala sortować według pamięci, CPU, PID lub statusu. Obsługuje wyszukiwanie w czasie rzeczywistym (`Ctrl+F`), filtrowanie według statusu, zaznaczanie wielu pozycji przeciągnięciem lewego przycisku myszy, szybkie dodawanie do białej listy lub usuwanie z niej dwukrotnym kliknięciem, menu kontekstowe (zakończ, dodaj/usuń z białej listy, głębokiego zachowania lub ochrony systemu, kopiuj informacje o procesie, otwórz lokalizację pliku), kończenie zaznaczonych procesów klawiszem `Delete` (z możliwością szybkiego cofnięcia przez ponowne uruchomienie z paska powiadomienia) oraz odświeżanie klawiszem `F5`.
- **Czyszczenie jednym kliknięciem**: Zamyka jednym kliknięciem wszystkie programy spoza białej listy i listy ochrony systemu. Pozwala przełączać między trybem „najpierw łagodne zamknięcie → wymuszone zakończenie po przekroczeniu czasu” (regulowany limit oczekiwania 500–4000 ms) a trybem „natychmiastowego wymuszonego zakończenia”. Obsługuje również zamykanie wszystkich okien folderów Eksploratora plików (bez restartowania paska zadań) oraz wyświetlanie okna podglądu i potwierdzenia przed czyszczeniem, a po zakończeniu pokazuje łączną ilość zwolnionej pamięci.
- **Głębokie czyszczenie**: Pozostawia uruchomione wyłącznie programy z listy głębokiego zachowania oraz kluczowe chronione procesy systemowe (z możliwością przełączenia na zwykłą białą listę). Idealne do zwalniania pamięci lub gruntownego czyszczenia przed wyłączeniem komputera.
- **Przywracanie aplikacji w tle**: Na podstawie listy przywracania uruchamia kolejno w tle włączone, a obecnie nieuruchomione aplikacje rezydentne; obsługuje zmianę kolejności przywracania przyciskami w górę/w dół oraz ustawienie opóźnienia stopniowego uruchamiania (0 / 300 / 800 / 1500 ms), a w razie niepowodzenia wyraźnie wskazuje konkretną aplikację i przyczynę błędu. Obsługuje zarówno standardowe pliki `.exe` (wraz z argumentami uruchomieniowymi), jak i aplikacje UWP (`shell:AppsFolder\...`).
- **Okno czyszczenia i zasilania**: Umożliwia wyłączenie lub ponowne uruchomienie komputera po wykonaniu czyszczenia według wybranej strategii, a także bezpośrednie wyłączenie/restart bez czyszczenia. Można dostosować metodę czyszczenia przed wyłączeniem (Głębokie czyszczenie / Czyszczenie jednym kliknięciem / Tylko zamknij foldery / Bez czyszczenia), bufor odliczania (0 / 3 / 5 / 10 sekund, z możliwością anulowania lub natychmiastowego wykonania w dowolnym momencie), czas oczekiwania na zapis danych na dysk po czyszczeniu (0 / 450 / 1000 / 2000 ms) oraz dołączanie parametru wymuszenia `/f`.
- **Biała lista i ochrona przed przypadkowym zamknięciem**:
  - Biała lista, lista głębokiego zachowania i lista ochrony kluczowych procesów systemowych obsługują symbole wieloznaczne `*` oraz `?`, włączanie i wyłączanie pojedynczych reguł, importowanie przez wybór pliku `.exe`, edycję dwukrotnym kliknięciem, zbiorcze usuwanie oraz przywracanie ustawień domyślnych. Zmiany są na bieżąco synchronizowane z plikami `.txt` w tym samym katalogu.
  - 11 kluczowych procesów chroniących przed niebieskim ekranem BSOD (`system`, `idle`, `registry`, `smss`, `csrss`, `wininit`, `winlogon`, `services`, `lsass`, `dwm` oraz sam `cleaner`) jest na stałe zabezpieczonych blokadą jądra i nie zostanie zakończonych w żadnym trybie.
- **Zasobnik systemowy, globalne skróty klawiszowe i menu pulpitu**: Obsługuje minimalizację do zasobnika przy zamykaniu, cichy autostart w zasobniku wraz z systemem, 5 zestawów globalnych skrótów klawiszowych do czyszczenia jednym kliknięciem do wyboru oraz dodawanie skrótu „Głębokie czyszczenie” do menu kontekstowego pustego obszaru pulpitu Windows.
- **Lekkość i animacje**: Po zminimalizowaniu okna lub ukryciu go w zasobniku automatycznie wstrzymuje odświeżanie i animacje oraz zwalnia nieużywaną pamięć; oferuje wbudowany motyw ciemny i jasny (płynne przełączanie skrótem `Ctrl+T`, domyślnie zgodny z motywem systemu) oraz dwujęzyczny interfejs w języku chińskim uproszczonym i angielskim (domyślnie zgodny z językiem systemu, z możliwością zmiany w ustawieniach i zapisania w `cleaner.ini`).

### Parametry wiersza poleceń

| Parametr | Działanie |
| --- | --- |
| `--clean` / `-s` | Wykonuje czyszczenie jednym kliknięciem bez wyświetlania okna i pokazuje powiadomienie w zasobniku po zakończeniu |
| `--deepclean` / `--deep` | Wykonuje głębokie czyszczenie bez wyświetlania interfejsu |
| `--autostart` / `--tray` | Uruchamia program od razu w tle w zasobniku systemowym |
| `--theme Light\|Dark` | Tymczasowo wymusza motyw jasny lub ciemny |
| `--lang zh\|en` | Tymczasowo wymusza interfejs w języku chińskim lub angielskim |

## Budowanie

Środowisko uruchomieniowe i kompilacji: Windows 10 / 11 z wbudowanym w system .NET Framework 4.x — instalacja Visual Studio nie jest wymagana.

```powershell
powershell -ExecutionPolicy Bypass -File src\build.ps1
```

Skrypt wywołuje kompilator `C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe` i generuje plik `cleaner.exe` w katalogu głównym repozytorium. Jeśli brakuje pliku ikony `src\app.ico`, najpierw automatycznie uruchamia `src\generate_logo.ps1`, aby go wygenerować.

## Pliki danych

cleaner odczytuje i zapisuje następujące pliki konfiguracji osobistej w tym samym katalogu co plik wykonywalny (są one dodane do `.gitignore` i nie trafiają do repozytorium):

| Plik | Zastosowanie |
| --- | --- |
| `cleaner.ini` | Ustawienia programu (motyw, język, skróty klawiszowe, zasady czyszczenia i zamykania systemu itp.) |
| `白名单.txt` | Reguły programów zachowywanych podczas czyszczenia jednym kliknięciem |
| `深度保留名单.txt` | Reguły programów zachowywanych podczas głębokiego czyszczenia |
| `系统保护名单.txt` | Reguły ochrony systemu z możliwością dostosowania |
| `常驻恢复清单.txt` | Lista aplikacji w tle do przywracania; przykładowy format znajduje się w pliku [examples/常驻恢复清单.example.txt](../examples/常驻恢复清单.example.txt) |
| `cleaner-error.log` | Dziennik błędów zapisywany w razie niepowodzenia uruchomienia |

Przy pierwszym uruchomieniu pliki list są generowane automatycznie na podstawie wbudowanych szablonów domyślnych.

> Aktualizacja ze starszej wersji „进程与软件清理管家”: przy pierwszym uruchomieniu starszy plik `清理管家配置.ini` zostanie automatycznie skopiowany jako `cleaner.ini` (stary plik pozostaje nienaruszony), a pliki list zachowują dotychczasowe nazwy i nie wymagają migracji. Przełączenie opcji autostartu lub menu kontekstowego pulpitu w nowej wersji automatycznie usunie również pozostałe wpisy rejestru ze starszej wersji.

## Licencja

Copyright (C) 2026 Elvis

Ten projekt jest udostępniany na licencji open source [GNU General Public License v3.0 (GPL-3.0)](../LICENSE): możesz go swobodnie używać, modyfikować i rozpowszechniać, pod warunkiem że publikując zmodyfikowane wersje, udostępnisz cały kod źródłowy na tej samej licencji GPL-3.0.
