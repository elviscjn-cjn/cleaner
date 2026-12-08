<p align="center">
  <strong>简体中文</strong> ·
  <a href="docs/README.en.md">English</a> ·
  <a href="docs/README.zh-TW.md">繁體中文</a> ·
  <a href="docs/README.ja.md">日本語</a> ·
  <a href="docs/README.ko.md">한국어</a> ·
  <a href="docs/README.es.md">Español</a> ·
  <a href="docs/README.fr.md">Français</a> ·
  <a href="docs/README.de.md">Deutsch</a> ·
  <a href="docs/README.ru.md">Русский</a> ·
  <a href="docs/README.pt.md">Português</a> ·
  <a href="docs/README.it.md">Italiano</a> ·
  <a href="docs/README.ar.md">العربية</a> ·
  <a href="docs/README.hi.md">हिन्दी</a> ·
  <a href="docs/README.id.md">Bahasa Indonesia</a> ·
  <a href="docs/README.vi.md">Tiếng Việt</a> ·
  <a href="docs/README.th.md">ไทย</a> ·
  <a href="docs/README.tr.md">Türkçe</a> ·
  <a href="docs/README.pl.md">Polski</a> ·
  <a href="docs/README.nl.md">Nederlands</a> ·
  <a href="docs/README.uk.md">Українська</a>
</p>

# cleaner

**一个能把常驻软件“清完再请回来”的 Windows 任务管理器。**

cleaner 是用 C# 和 WPF 编写的轻量级 Windows 任务管理器。除了查看和结束进程，它还能按白名单一键关掉不需要的软件、在关机前彻底清场，并且在清理之后把你平时常驻托盘的工具（输入法、截图、翻译、音量控制等）一键重新拉起来，省去一个个手动打开的麻烦。

## 界面预览

| 主界面（深色） | 主界面（浅色） |
| :---: | :---: |
| ![主界面深色](docs/images/main-zh-CN.png) | ![主界面浅色](docs/images/main-light-zh-CN.png) |

| 电源与清理对话框 | 托盘快捷菜单 |
| :---: | :---: |
| ![电源对话框](docs/images/power-dialog-zh-CN.png) | ![托盘菜单](docs/images/tray-menu-zh-CN.png) |

## 功能介绍

- **运行监控**：按软件名合并（可切换展开）显示当前会话的运行进程、窗口标题、PID、CPU 占比、物理内存占用和保护状态，点击列头可按内存、CPU、PID 或状态排序。支持实时搜索（`Ctrl+F`）、状态筛选、左键拖动多选、双击快速加入或移出白名单、右键菜单（结束、加减白名单/深度保留/系统保护、复制进程信息、打开文件位置）、`Delete` 结束选中（支持清理后通过提示条快速重新启动撤销）以及 `F5` 刷新。
- **一键清理**：一键关闭所有不在白名单和系统保护名单里的软件。可在「温和关闭优先 → 超时强杀」（等待上限 500–4000 ms 可调）与「立即强制结束」之间切换，也支持顺带关闭所有文件资源管理器文件夹窗口（不重启任务栏）以及清理前弹窗预览确认，清理完成后显示释放内存总额。
- **深度清理**：仅保留「深度保留名单」和系统核心保护进程（也可切换为沿用普通白名单），适合释放内存或关机前清场。
- **恢复常驻软件**：按「常驻恢复清单」依次静默启动已启用且当前未运行的常驻软件，支持上移/下移调整恢复顺序、设置错峰启动延迟（0 / 300 / 800 / 1500 ms），启动失败时会明确提示对应软件与原因；普通 `.exe`（支持附带启动参数）和 UWP 应用（`shell:AppsFolder\...`）均支持。
- **清理与电源对话框**：支持按策略清理后关机或重启，也提供不清理直接关机/重启入口。可自定义关机前清理方式（深度清理 / 一键清理 / 仅关文件夹 / 不清理）、倒计时缓冲（0 / 3 / 5 / 10 秒，期间可随时取消或立即执行）、清理后落盘等待时间（0 / 450 / 1000 / 2000 ms）以及是否附带 `/f` 强制参数。
- **白名单与防误杀保护**：
  - 白名单、深度保留清单、系统核心保护均支持通配符 `*` 和 `?`，支持单条启停、浏览 `.exe` 导入、双击编辑、批量删除与恢复默认，修改实时同步到同目录的 `.txt` 文件。
  - 11 项防蓝屏核心进程（`system`、`idle`、`registry`、`smss`、`csrss`、`wininit`、`winlogon`、`services`、`lsass`、`dwm` 与 `cleaner` 自身）由内核锁固定保护，任何模式都不会结束它们。
- **托盘、全局热键与桌面菜单**：支持关闭缩至托盘、开机静默启动到托盘、5 组可选的全局一键清理热键，以及在 Windows 桌面空白处右键菜单添加「深度清理」快捷入口。
- **轻量化与动效**：窗口最小化或隐藏至托盘时自动暂停刷新与动画并回收闲置内存；内建深色与浅色主题（`Ctrl+T` 平滑切换，默认跟随系统）及 20 种语言界面（阿拉伯语支持从右到左 RTL 布局，默认跟随系统语言，可在设置中切换并保存至 `cleaner.ini`）。

### 命令行参数

| 参数 | 作用 |
| --- | --- |
| `--clean` / `-s` | 无界面执行一键清理，完成后弹出托盘通知 |
| `--deepclean` / `--deep` | 无界面执行深度清理 |
| `--autostart` / `--tray` | 启动后直接静默驻留托盘 |
| `--theme Light\|Dark` | 临时指定浅色或深色主题 |
| `--lang <code>` | 临时指定界面语言（支持 20 种语言代码，如 `zh-CN`、`en`、`ja`、`ar` 等） |

## 构建方法

运行与编译环境：Windows 10 / 11，只需系统自带的 .NET Framework 4.x，不需要安装 Visual Studio。

```powershell
powershell -ExecutionPolicy Bypass -File src\build.ps1
```

脚本会调用 `C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe`，在仓库根目录生成 `cleaner.exe`。如果缺少图标文件 `src\app.ico`，会先自动运行 `src\generate_logo.ps1` 生成。

## 数据文件

cleaner 会在可执行文件同目录读写以下个人配置文件（已加入 `.gitignore`，不会提交到仓库）：

| 文件 | 用途 |
| --- | --- |
| `cleaner.ini` | 软件设置（主题、语言、热键、清理与关机策略等） |
| `白名单.txt` | 一键清理时保留的软件规则 |
| `深度保留名单.txt` | 深度清理时保留的软件规则 |
| `系统保护名单.txt` | 可自定义的系统保护规则 |
| `常驻恢复清单.txt` | 需要恢复的常驻软件清单，格式示例见 [examples/常驻恢复清单.example.txt](examples/常驻恢复清单.example.txt) |
| `cleaner-error.log` | 启动失败时记录的错误日志 |

首次运行时，名单文件会自动按内置默认模板生成。

> 从旧版本“进程与软件清理管家”升级：首次运行时会自动把旧的 `清理管家配置.ini` 复制为 `cleaner.ini`（保留旧文件），名单文件沿用原文件名无需迁移；在新版中切换“开机自启”或“桌面右键菜单”时会顺带清理旧版留下的注册表项。

## 许可证

Copyright (C) 2026 Elvis

本项目以 [GNU General Public License v3.0 (GPL-3.0)](LICENSE) 协议开源：你可以自由使用、修改和再分发，但发布修改版本时必须同样以 GPL-3.0 开源全部源代码。
