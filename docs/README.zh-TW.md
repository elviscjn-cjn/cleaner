<p align="center">
  <a href="../README.md">简体中文</a> ·
  <a href="README.en.md">English</a> ·
  <strong>繁體中文</strong> ·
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

**一個能把常駐軟體「清完再請回來」的 Windows 工作管理員。**

cleaner 是以 C# 和 WPF 撰寫的輕量級 Windows 工作管理員。除了檢視與結束處理程序，它還能依白名單一鍵關閉不需要的軟體、在關機前徹底清場，並且在清理後把平時常駐系統匣的工具（輸入法、截圖、翻譯、音量控制等）一鍵重新啟動，省去逐一手動開啟的麻煩。

## 介面預覽

| 主介面（深色） | 主介面（淺色） |
| :---: | :---: |
| ![主介面深色](images/main-zh-TW.png) | ![主介面淺色](images/main-light-zh-TW.png) |

| 電源與清理對話方塊 | 系統匣快捷選單 |
| :---: | :---: |
| ![電源對話方塊](images/power-dialog-zh-TW.png) | ![系統匣選單](images/tray-menu-zh-TW.png) |

## 功能介紹

- **執行監控**：依軟體名稱合併（可切換展開）顯示目前工作階段執行中的處理程序、視窗標題、PID、CPU 使用率、實體記憶體用量與保護狀態，點擊欄首可依記憶體、CPU、PID 或狀態排序。支援即時搜尋（`Ctrl+F`）、狀態篩選、左鍵拖曳多選、雙擊快速加入或移出白名單、右鍵選單（結束、加減白名單／深度保留／系統保護、複製處理程序資訊、開啟檔案位置）、`Delete` 結束選取項目（支援結束後透過提示列快速重新啟動復原）以及 `F5` 重新整理。
- **一鍵清理**：一鍵關閉所有不在白名單與系統保護名單內的軟體。可在「溫和關閉優先 → 逾時強制結束」（等待上限 500–4000 ms 可調）與「立即強制結束」之間切換，也支援順帶關閉所有檔案總管資料夾視窗（不重新啟動工作列）以及清理前跳出預覽確認視窗，清理完成後會顯示釋放記憶體總額。
- **深度清理**：僅保留「深度保留名單」與系統核心保護處理程序（亦可切換為沿用一般白名單），適合釋放記憶體或關機前清場。
- **恢復常駐軟體**：依「常駐恢復清單」依序靜默啟動已啟用且目前未執行的常駐軟體，支援上移／下移調整恢復順序、設定錯峰啟動延遲（0 / 300 / 800 / 1500 ms），啟動失敗時會明確提示對應軟體與原因；一般 `.exe`（支援附加啟動參數）與 UWP 應用程式（`shell:AppsFolder\...`）皆支援。
- **清理與電源對話方塊**：支援依策略清理後關機或重新啟動，也提供不清理直接關機／重新啟動入口。可自訂關機前清理方式（深度清理 / 一鍵清理 / 僅關資料夾 / 不清理）、倒數緩衝時間（0 / 3 / 5 / 10 秒，期間可隨時取消或立即執行）、清理後寫入磁碟等待時間（0 / 450 / 1000 / 2000 ms）以及是否附加 `/f` 強制參數。
- **白名單與防誤殺保護**：
  - 白名單、深度保留清單、系統核心保護均支援萬用字元 `*` 與 `?`，支援單筆啟停、瀏覽 `.exe` 匯入、雙擊編輯、批次刪除與還原預設，變更會即時同步至同目錄的 `.txt` 檔案。
  - 11 項防藍畫面核心處理程序（`system`、`idle`、`registry`、`smss`、`csrss`、`wininit`、`winlogon`、`services`、`lsass`、`dwm` 與 `cleaner` 本身）由核心鎖固定保護，任何模式都不會結束它們。
- **系統匣、全域熱鍵與桌面選單**：支援關閉視窗縮至系統匣、開機靜默啟動至系統匣、5 組可選的全域一鍵清理熱鍵，以及在 Windows 桌面空白處右鍵選單加入「深度清理」快捷項目。
- **輕量化與動效**：視窗最小化或隱藏至系統匣時自動暫停重新整理與動畫並回收閒置記憶體；內建深色與淺色主題（`Ctrl+T` 流暢切換，預設跟隨系統）及 20 種語言介面（阿拉伯語支援由右至左 RTL 版面配置，預設跟隨系統語言，可在設定中切換並儲存至 `cleaner.ini`）。

### 命令列參數

| 參數 | 作用 |
| --- | --- |
| `--clean` / `-s` | 無介面執行一鍵清理，完成後顯示系統匣通知 |
| `--deepclean` / `--deep` | 無介面執行深度清理 |
| `--autostart` / `--tray` | 啟動後直接靜默駐留系統匣 |
| `--theme Light\|Dark` | 暫時指定淺色或深色主題 |
| `--lang <code>` | 暫時指定介面語言（支援 20 種語言代碼，例如 `zh-TW`、`en`、`ja`、`ar` 等） |

## 建置方法

執行與編譯環境：Windows 10 / 11，只需系統內建的 .NET Framework 4.x，無須安裝 Visual Studio。

```powershell
powershell -ExecutionPolicy Bypass -File src\build.ps1
```

指令碼會呼叫 `C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe`，在儲存庫根目錄產生 `cleaner.exe`。若缺少圖示檔 `src\app.ico`，會先自動執行 `src\generate_logo.ps1` 產生。

## 資料檔案

cleaner 會在執行檔同目錄讀寫以下個人設定檔（已加入 `.gitignore`，不會提交至儲存庫）：

| 檔案 | 用途 |
| --- | --- |
| `cleaner.ini` | 軟體設定（主題、語言、熱鍵、清理與關機策略等） |
| `白名单.txt` | 一鍵清理時保留的軟體規則 |
| `深度保留名单.txt` | 深度清理時保留的軟體規則 |
| `系统保护名单.txt` | 可自訂的系統保護規則 |
| `常驻恢复清单.txt` | 需要恢復的常駐軟體清單，格式範例見 [examples/常驻恢复清单.example.txt](../examples/常驻恢复清单.example.txt) |
| `cleaner-error.log` | 啟動失敗時記錄的錯誤日誌 |

首次執行時，名單檔案會自動依內建預設範本產生。

> 從舊版本「进程与软件清理管家」升級：首次執行時會自動將舊的 `清理管家配置.ini` 複製為 `cleaner.ini`（保留舊檔案），名單檔案沿用原檔名無須遷移；在新版中切換「開機自啟」或「桌面右鍵選單」時會順帶清理舊版留下的登錄檔項目。

## 授權條款

Copyright (C) 2026 Elvis

本專案以 [GNU General Public License v3.0 (GPL-3.0)](../LICENSE) 授權開源：你可以自由使用、修改與再散佈，但發佈修改版本時必須同樣以 GPL-3.0 開源全部原始碼。
