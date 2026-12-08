<p align="center">
  <a href="../README.md">简体中文</a> ·
  <strong>English</strong> ·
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
  <a href="README.nl.md">Nederlands</a> ·
  <a href="README.uk.md">Українська</a>
</p>

# cleaner

**A Windows task manager that cleans up running apps—and brings your resident tools right back.**

cleaner is a lightweight Windows task manager written in C# and WPF. Beyond inspecting and terminating processes, it lets you close unwanted applications in one click using a whitelist, sweep the system clean before shutting down, and relaunch your everyday tray utilities (IME, screenshot tools, translators, volume controls, etc.) in one click afterward—saving you the hassle of reopening them manually one by one.

## Screenshots

| Main Window (Dark) | Main Window (Light) |
| :---: | :---: |
| ![Main Window Dark](images/main-dark.png) | ![Main Window Light](images/main-light.png) |

| English UI | Power & Clean Dialog | Tray Context Menu |
| :---: | :---: | :---: |
| ![English UI](images/main-en.png) | ![Power Dialog](images/power-dialog.png) | ![Tray Menu](images/tray-menu.png) |

## Features

- **Process Monitor**: Displays running processes in the current session grouped by application name (expandable on demand), including window title, PID, CPU usage, physical memory usage, and protection status; click column headers to sort by memory, CPU, PID, or status. Supports live search (`Ctrl+F`), status filtering, left-click drag multi-selection, double-click to quickly add or remove whitelist entries, context menu actions (end process, add/remove whitelist, deep-keep, or system protection rules, copy process info, open file location), `Delete` to terminate selected items (with a quick relaunch/undo banner afterward), and `F5` to refresh.
- **One-Click Clean**: Closes all running applications not covered by the whitelist or system protection list in a single click. Switch between "Graceful close first → force kill on timeout" (configurable timeout from 500–4000 ms) and "Force terminate immediately". Optionally closes all File Explorer folder windows (without restarting the taskbar), shows a confirmation preview dialog before cleaning, and displays the total memory freed once finished.
- **Deep Clean**: Keeps only applications in the Deep-Keep List and core system protected processes (or optionally reuses the standard whitelist), ideal for freeing memory or clearing everything before shutdown.
- **Restore Resident Apps**: Silently launches enabled resident apps from the Resident Restore List in order when they are not currently running. Supports moving items up/down to reorder launch sequence, configurable staggered launch delays (0 / 300 / 800 / 1500 ms), and clear error reporting identifying the affected app and reason if launch fails. Both standard `.exe` executables (including launch arguments) and UWP apps (`shell:AppsFolder\...`) are supported.
- **Clean & Power Dialog**: Supports shutting down or restarting after running a configured clean policy, as well as direct shutdown/restart without cleaning. Customize the pre-shutdown clean mode (Deep Clean / One-Click Clean / Close Folders Only / No Clean), countdown buffer (0 / 3 / 5 / 10 seconds, cancellable or executable immediately at any time), post-clean disk flush wait (0 / 450 / 1000 / 2000 ms), and whether to pass the `/f` force flag.
- **Whitelists & Anti-Crash Protection**:
  - Whitelist, Deep-Keep List, and System Protection List all support `*` and `?` wildcards, per-entry toggle, browsing `.exe` files to import, double-click inline editing, batch deletion, and reset to defaults. Changes sync immediately to `.txt` files in the same directory.
  - 11 BSOD-critical core processes (`system`, `idle`, `registry`, `smss`, `csrss`, `wininit`, `winlogon`, `services`, `lsass`, `dwm`, and `cleaner` itself) are permanently locked by the kernel guard and will never be terminated in any mode.
- **System Tray, Global Hotkeys & Desktop Context Menu**: Supports minimizing to tray on close, silent auto-start to tray at Windows login, 5 selectable global hotkeys for One-Click Clean, and adding a "Deep Clean" shortcut to the Windows desktop blank-area context menu.
- **Lightweight & Smooth UI**: Automatically pauses refresh and animations while reclaiming idle memory whenever minimized or hidden to the system tray; includes built-in Dark and Light themes (smooth toggle with `Ctrl+T`, follows the system theme by default) and Simplified Chinese / English bilingual UI (follows the system language by default, switchable in settings and persisted to `cleaner.ini`).

### Command-Line Arguments

| Argument | Description |
| --- | --- |
| `--clean` / `-s` | Run One-Click Clean headlessly and show a tray notification upon completion |
| `--deepclean` / `--deep` | Run Deep Clean headlessly |
| `--autostart` / `--tray` | Start silently and stay minimized in the system tray |
| `--theme Light\|Dark` | Temporarily override the UI theme to Light or Dark |
| `--lang zh\|en` | Temporarily override the UI language to Chinese or English |

## Building from Source

Runtime and build environment: Windows 10 / 11 with the built-in .NET Framework 4.x only—no Visual Studio installation required.

```powershell
powershell -ExecutionPolicy Bypass -File src\build.ps1
```

The script invokes `C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe` and outputs `cleaner.exe` in the repository root. If `src\app.ico` is missing, it automatically runs `src\generate_logo.ps1` first to generate the icon.

## Data Files

cleaner reads and writes the following personal configuration files in the same directory as the executable (ignored via `.gitignore` and not committed to the repository):

| File | Purpose |
| --- | --- |
| `cleaner.ini` | Application settings (theme, language, hotkeys, cleaning and shutdown policies, etc.) |
| `白名单.txt` | Rules for applications preserved during One-Click Clean |
| `深度保留名单.txt` | Rules for applications preserved during Deep Clean |
| `系统保护名单.txt` | Customizable system protection rules |
| `常驻恢复清单.txt` | List of resident apps to restore; see [examples/常驻恢复清单.example.txt](../examples/常驻恢复清单.example.txt) for format examples |
| `cleaner-error.log` | Error log written when startup fails |

On first launch, the list files are automatically generated from built-in default templates.

> Upgrading from the legacy version ("进程与软件清理管家"): On first run, the old `清理管家配置.ini` is automatically copied to `cleaner.ini` (keeping the original file intact), and list files continue using their original filenames with no migration needed. Toggling "Auto-start at login" or "Desktop context menu" in the new version also cleans up leftover registry entries from the legacy version.

## License

Copyright (C) 2026 Elvis

This project is open-sourced under the [GNU General Public License v3.0 (GPL-3.0)](../LICENSE): you are free to use, modify, and redistribute it, provided that any distributed modified version is also released under GPL-3.0 with its complete source code.
