using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Windows;
using System.Windows.Media;

namespace Cleaner
{
    /// <summary>
    /// 支持的界面语言元数据。
    /// Metadata for a supported UI language.
    /// </summary>
    public sealed class LanguageInfo
    {
        public string Code { get; private set; }
        public string NativeName { get; private set; }
        public bool IsRtl { get; private set; }

        public LanguageInfo(string code, string nativeName, bool isRtl)
        {
            Code = code;
            NativeName = nativeName;
            IsRtl = isRtl;
        }
    }

    /// <summary>
    /// 集中管理 20 种语言的界面资源，支持系统语言自动检测、运行时热切换、RTL 布局与英文兜底回退。
    /// Centralized 20-language UI localization with system locale detection, live switching, RTL support, and English fallback.
    /// </summary>
    public static class Loc
    {
        public static readonly LanguageInfo[] SupportedLanguages = new LanguageInfo[]
        {
            new LanguageInfo("zh-CN", "简体中文", false),
            new LanguageInfo("en", "English", false),
            new LanguageInfo("zh-TW", "繁體中文", false),
            new LanguageInfo("ja", "日本語", false),
            new LanguageInfo("ko", "한국어", false),
            new LanguageInfo("es", "Español", false),
            new LanguageInfo("fr", "Français", false),
            new LanguageInfo("de", "Deutsch", false),
            new LanguageInfo("ru", "Русский", false),
            new LanguageInfo("pt", "Português", false),
            new LanguageInfo("it", "Italiano", false),
            new LanguageInfo("ar", "العربية", true),
            new LanguageInfo("hi", "हिन्दी", false),
            new LanguageInfo("id", "Bahasa Indonesia", false),
            new LanguageInfo("vi", "Tiếng Việt", false),
            new LanguageInfo("th", "ไทย", false),
            new LanguageInfo("tr", "Türkçe", false),
            new LanguageInfo("pl", "Polski", false),
            new LanguageInfo("nl", "Nederlands", false),
            new LanguageInfo("uk", "Українська", false)
        };

        private static readonly Dictionary<string, Dictionary<string, string>> _tableCache =
            new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);

        private static string _currentCode = "en";
        private static Dictionary<string, string> _currentTable = En;

        public static string CurrentCode
        {
            get { return _currentCode; }
        }

        public static bool IsEnglish
        {
            get { return string.Equals(_currentCode, "en", StringComparison.OrdinalIgnoreCase); }
        }

        public static bool IsRtl
        {
            get { return string.Equals(_currentCode, "ar", StringComparison.OrdinalIgnoreCase); }
        }

        public static FlowDirection CurrentFlowDirection
        {
            get { return IsRtl ? FlowDirection.RightToLeft : FlowDirection.LeftToRight; }
        }

        /// <summary>
        /// 将配置值或系统区域标识规范化为 20 种受支持语言代码之一；无法匹配时返回 null。
        /// </summary>
        public static string NormalizeLanguageCode(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return null;
            string s = raw.Trim().Replace('_', '-');
            if (s.Equals("System", StringComparison.OrdinalIgnoreCase) ||
                s.Equals("Auto", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            // 精确匹配
            for (int i = 0; i < SupportedLanguages.Length; i++)
            {
                if (SupportedLanguages[i].Code.Equals(s, StringComparison.OrdinalIgnoreCase))
                    return SupportedLanguages[i].Code;
            }

            string lower = s.ToLowerInvariant();

            // 中文变体细分（兼容旧配置 "zh" 以及繁/简区域标签）
            if (lower == "zh" || lower == "zh-cn" || lower == "zh-sg" || lower == "zh-chs" ||
                lower == "zh-hans" || lower.StartsWith("zh-hans-", StringComparison.Ordinal))
            {
                return "zh-CN";
            }
            if (lower == "zh-tw" || lower == "zh-hk" || lower == "zh-mo" || lower == "zh-cht" ||
                lower == "zh-hant" || lower.StartsWith("zh-hant-", StringComparison.Ordinal))
            {
                return "zh-TW";
            }

            // 印尼语旧代码兼容
            if (lower == "in" || lower.StartsWith("in-", StringComparison.Ordinal))
            {
                return "id";
            }

            // 主语言前缀匹配（如 ja-JP -> ja, pt-BR -> pt, ar-SA -> ar, de-AT -> de）
            int dash = lower.IndexOf('-');
            string prefix = dash > 0 ? lower.Substring(0, dash) : lower;
            for (int i = 0; i < SupportedLanguages.Length; i++)
            {
                if (SupportedLanguages[i].Code.Equals(prefix, StringComparison.OrdinalIgnoreCase))
                    return SupportedLanguages[i].Code;
            }

            return null;
        }

        /// <summary>
        /// 解析最终生效的语言代码：为 System/Auto/空 时跟随系统语言，不在 20 种列表内则回退到 en；
        /// 显式指定了不在列表内的语言代码时也直接回退到 en。
        /// </summary>
        public static string ResolveLanguageCode(string langSetting)
        {
            if (string.IsNullOrWhiteSpace(langSetting) ||
                langSetting.Trim().Equals("System", StringComparison.OrdinalIgnoreCase) ||
                langSetting.Trim().Equals("Auto", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    string sysName = CultureInfo.CurrentUICulture.Name;
                    string sysCode = NormalizeLanguageCode(sysName);
                    if (!string.IsNullOrEmpty(sysCode)) return sysCode;
                }
                catch { }
                return "en";
            }

            string explicitCode = NormalizeLanguageCode(langSetting);
            return string.IsNullOrEmpty(explicitCode) ? "en" : explicitCode;
        }

        /// <summary>
        /// 规范化保存在 cleaner.ini 中的语言配置值（"System" 或标准语言代码）。
        /// </summary>
        public static string NormalizeSettingValue(string langSetting)
        {
            if (string.IsNullOrWhiteSpace(langSetting) ||
                langSetting.Trim().Equals("System", StringComparison.OrdinalIgnoreCase) ||
                langSetting.Trim().Equals("Auto", StringComparison.OrdinalIgnoreCase))
            {
                return "System";
            }
            string code = NormalizeLanguageCode(langSetting);
            return string.IsNullOrEmpty(code) ? "System" : code;
        }

        private static Dictionary<string, string> LoadTable(string code)
        {
            if (string.Equals(code, "zh-CN", StringComparison.OrdinalIgnoreCase)) return Zh;
            if (string.Equals(code, "en", StringComparison.OrdinalIgnoreCase)) return En;

            Dictionary<string, string> cached;
            if (_tableCache.TryGetValue(code, out cached)) return cached;

            Dictionary<string, string> dict = new Dictionary<string, string>(StringComparer.Ordinal);
            try
            {
                Assembly asm = Assembly.GetExecutingAssembly();
                string resName = "locale_" + code + ".txt";
                using (Stream s = asm.GetManifestResourceStream(resName))
                {
                    if (s != null)
                    {
                        using (StreamReader sr = new StreamReader(s, Encoding.UTF8, true))
                        {
                            string line;
                            while ((line = sr.ReadLine()) != null)
                            {
                                if (line.Length == 0 || line[0] == '#') continue;
                                int eq = line.IndexOf('=');
                                if (eq <= 0) continue;
                                string k = line.Substring(0, eq).Trim();
                                if (k.Length == 0) continue;
                                string rawVal = line.Substring(eq + 1);
                                string val = UnescapeValue(rawVal).Replace("{APP}", AppInfo.Name);
                                dict[k] = val;
                            }
                        }
                    }
                }
            }
            catch { }

            _tableCache[code] = dict;
            return dict;
        }

        private static string UnescapeValue(string s)
        {
            if (string.IsNullOrEmpty(s) || s.IndexOf('\\') < 0) return s;
            StringBuilder sb = new StringBuilder(s.Length);
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (c == '\\' && i + 1 < s.Length)
                {
                    char next = s[i + 1];
                    if (next == 'n') { sb.Append('\n'); i++; continue; }
                    if (next == 'r') { sb.Append('\r'); i++; continue; }
                    if (next == 't') { sb.Append('\t'); i++; continue; }
                    if (next == '\\') { sb.Append('\\'); i++; continue; }
                }
                sb.Append(c);
            }
            return sb.ToString();
        }

        private static string BuildFontChain(string code, bool isDisplay)
        {
            string segoe = isDisplay ? "Segoe UI Variable Display" : "Segoe UI Variable Text";
            const string universalTail = "Segoe UI, Microsoft YaHei UI, Microsoft JhengHei UI, Yu Gothic UI, Malgun Gothic, Nirmala UI, Leelawadee UI, Tahoma";
            switch (code)
            {
                case "zh-TW":
                    return segoe + ", Microsoft JhengHei UI, Microsoft YaHei UI, " + universalTail;
                case "ja":
                    return segoe + ", Yu Gothic UI, Microsoft YaHei UI, " + universalTail;
                case "ko":
                    return segoe + ", Malgun Gothic, " + universalTail;
                case "hi":
                    return "Nirmala UI, " + segoe + ", " + universalTail;
                case "th":
                    return "Leelawadee UI, " + segoe + ", " + universalTail;
                case "ar":
                    return "Segoe UI, Tahoma, " + segoe + ", " + universalTail;
                default:
                    return segoe + ", " + universalTail;
            }
        }

        public static void Apply(string langSetting)
        {
            _currentCode = ResolveLanguageCode(langSetting);
            _currentTable = LoadTable(_currentCode);

            Application app = Application.Current;
            if (app == null) return;
            ResourceDictionary res = app.Resources;

            // 先用英文兜底写入全部字符串，避免任何缺失键变成空白或 key 名
            foreach (KeyValuePair<string, string> kv in En)
            {
                res["Str_" + kv.Key] = kv.Value;
            }

            if (_currentTable != null && _currentTable != En)
            {
                foreach (KeyValuePair<string, string> kv in _currentTable)
                {
                    if (!string.IsNullOrEmpty(kv.Value))
                    {
                        res["Str_" + kv.Key] = kv.Value;
                    }
                }
            }

            // 同步 RTL 方向、方向图标与多脚本原生字体回退链
            res["AppFlowDirection"] = CurrentFlowDirection;
            res["GlyphChevron"] = IsRtl ? "\uE76B" : "\uE76C";
            res["AppFont"] = new FontFamily(BuildFontChain(_currentCode, false));
            res["DisplayFont"] = new FontFamily(BuildFontChain(_currentCode, true));
        }

        public static string T(string key)
        {
            if (string.IsNullOrEmpty(key)) return "";
            string val;
            if (_currentTable != null && _currentTable.TryGetValue(key, out val) && !string.IsNullOrEmpty(val))
                return val;
            if (En.TryGetValue(key, out val) && !string.IsNullOrEmpty(val))
                return val;
            if (Zh.TryGetValue(key, out val) && !string.IsNullOrEmpty(val))
                return val;
            return key;
        }

        public static string F(string key, params object[] args)
        {
            string fmt = T(key);
            try
            {
                return string.Format(fmt, args);
            }
            catch
            {
                string enFmt;
                if (En.TryGetValue(key, out enFmt))
                {
                    try { return string.Format(enFmt, args); } catch { }
                }
                return fmt;
            }
        }

        public static string GetKernelLockedNote(string procName)
        {
            if (string.IsNullOrEmpty(procName)) return T("KernelNoteDefault");
            if (procName.Equals(AppInfo.Name, StringComparison.OrdinalIgnoreCase)) return UiText.SelfProtectNote;
            string key = "KernelNote_" + procName.ToLowerInvariant();
            string val;
            if (_currentTable != null && _currentTable.TryGetValue(key, out val) && !string.IsNullOrEmpty(val))
                return val;
            if (En.TryGetValue(key, out val) && !string.IsNullOrEmpty(val))
                return val;
            return T("KernelNoteDefault");
        }

        private static readonly Dictionary<string, string> Zh = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            // 品牌与通用
            { "AppSubtitle", "关机清场与进程控制" },
            { "Protected", "受保护" },
            { "Cancel", "取消" },
            { "CancelEsc", "取消 (Esc)" },
            { "Confirm", "确认" },
            { "SaveChanges", "保存修改" },
            { "CloseEsc", "关闭 (Esc)" },
            { "Edit", "编辑" },
            { "Delete", "删除" },
            { "BrowseDots", "浏览..." },
            { "BrowseExeDots", "浏览 EXE..." },
            { "DeleteSelected", "删除选中" },
            { "ResetDefaults", "恢复默认" },
            { "ErrorTitle", "错误" },
            { "ConfirmDialogTitle", "确认提示" },
            { "EditRuleDialogTitle", "编辑规则" },

            // 侧边栏
            { "NavSectionWorkspace", "工作台" },
            { "NavRunning", "运行监控" },
            { "NavStrategy", "清理与关机" },
            { "NavBadgeCustom", "自定义" },
            { "NavSectionProtection", "保护规则" },
            { "NavWhite", "白名单管理" },
            { "NavSysProtect", "系统核心保护" },

            // 侧边栏操作区
            { "BtnCleanAll", "一键清理" },
            { "TipCleanAll", "按自定义一键清理策略关闭非白名单软件" },
            { "BtnDeepClean", "深度清理" },
            { "TipDeepClean", "执行深度纯净清理（仅保留深度保留清单与系统核心）" },
            { "BtnPower", "清理关机" },
            { "TipPower", "关机 / 重启前自动执行清理，彻底告别关机卡死" },
            { "BtnRestoreAll", "恢复常驻软件" },
            { "TipRestoreAll", "一键静默拉起自定义常驻清单中未运行的软件" },
            { "TipSidebarHotkey", "当前全局快捷清理热键" },
            { "HotkeyOffShort", "热键关" },
            { "HotkeyOffTip", "全局一键清理热键已停用" },
            { "HotkeyOnTipFmt", "全局一键清理热键: {0}" },

            // 标题栏与搜索
            { "SearchPlaceholder", "搜索进程、标题、规则 (Ctrl+F)..." },
            { "TipClearSearch", "清空搜索 (Esc)" },
            { "TipRefresh", "刷新进程列表 (F5)" },
            { "TipTheme", "切换深色 / 浅色外观 (Ctrl+T)" },
            { "TipWinMin", "最小化" },
            { "TipWinMax", "最大化 / 还原" },
            { "TipWinClose", "关闭" },

            // 页面标题与副标题
            { "PageRunningTitle", "运行监控" },
            { "PageRunningSub", "实时查看进程占用，支持拖动多选与一键保护" },
            { "PageStrategyTitle", "清理与关机策略" },
            { "PageStrategySub", "自定义一键清理、深度保留清单、关机倒计时与常驻恢复" },
            { "PageWhiteTitle", "白名单管理" },
            { "PageWhiteSub", "支持通配符 *、单条启停开关与双击编辑（实时同步 白名单.txt）" },
            { "PageSysTitle", "系统核心保护" },
            { "PageSysSub", "内核级防蓝屏锁 + 可自定义系统保护规则（实时同步 系统保护名单.txt）" },

            // KPI 卡片
            { "StatRunningTitle", "正在运行" },
            { "TipStatRunning", "点击查看全部正在运行的软件" },
            { "StatRunningSubFmt", "款 · {0} 进程" },
            { "StatKillableTitle", "待清理目标" },
            { "TipStatKillable", "点击筛选待清理非白名单软件" },
            { "StatKillableSubFmt", "{0} 个待清理进程" },
            { "StatKillableClean", "当前环境已纯净" },
            { "StatMemTitle", "可释放内存" },
            { "TipStatMem", "点击查看待清理内存占用排行" },
            { "StatMemSubReleasable", "一键可释放" },
            { "StatMemSubNone", "无需清理" },
            { "StatRulesTitle", "有效保护规则" },
            { "TipStatRules", "点击前往白名单可视化管理" },
            { "StatRulesSubFmt", "白名单 {0} + 系统 {1}" },

            // 运行监控过滤条与表格
            { "ChipAll", "全部" },
            { "ChipKill", "待清理" },
            { "ChipWhite", "白名单" },
            { "ChipSys", "系统保护" },
            { "BtnKillSelected", "结束选中" },
            { "TipKillSelected", "结束选中的进程 (Delete)" },
            { "BtnAddWhiteSelected", "+ 加入白名单" },
            { "TipAddWhiteSelected", "将选中进程加入白名单" },
            { "BtnRemWhiteSelected", "移出白名单" },
            { "TipRemWhiteSelected", "将选中进程移出白名单" },
            { "ChkGroup", "合并同名" },
            { "TipChkGroup", "将同名多进程合并为单行" },
            { "ResultCountFmt", "{0} / {1} 项" },
            { "ResultCountSelectedFmt", "{0} / {1} · 已选 {2}" },
            { "ColAppProcess", "软件 / 进程" },
            { "ColWindowTitle", "窗口标题" },
            { "ColPid", "PID" },
            { "ColCpu", "CPU" },
            { "ColMemory", "物理内存" },
            { "ColStatus", "保护状态" },
            { "ColAction", "操作" },
            { "BtnRowKill", "结束" },
            { "TipRowKill", "立即结束该进程" },
            { "EmptyRunningTitle", "没有匹配的进程" },
            { "EmptyRunningSub", "当前筛选条件非常纯净，或尝试清空搜索关键词" },
            { "StatusSystem", "系统保护" },
            { "StatusWhite", "白名单" },
            { "StatusKill", "待清理" },

            // 策略子导航
            { "SubTabOneClick", "一键清理与热键" },
            { "SubTabDeepPower", "深度清理与关机" },
            { "SubTabResident", "常驻恢复清单" },

            // 子页 2A: 一键清理与热键
            { "SecOneClickTitle", "一键清理执行方式" },
            { "SecOneClickSub", "决定点击「一键清理」或按下全局热键时如何关闭非白名单软件，所有修改实时保存生效" },
            { "OptKillModeTitle", "进程关闭策略" },
            { "OptKillModeSub", "「温和优先」会先请求软件正常退出保存数据，超时再强杀；「立即强杀」速度最快" },
            { "KillModeGraceful", "温和关闭优先 → 超时强杀" },
            { "KillModeForce", "立即强制结束 (极速)" },
            { "OptGracefulWaitTitle", "温和退出等待上限" },
            { "OptGracefulWaitSub", "仅在「温和优先」模式生效，超过该时间未退出的进程将被强制终止" },
            { "WaitMs500", "500 毫秒 (紧凑)" },
            { "WaitMs1200", "1200 毫秒 (推荐)" },
            { "WaitMs2500", "2500 毫秒 (宽裕)" },
            { "WaitMs4000", "4000 毫秒 (安全落盘)" },
            { "OptCloseFoldersTitle", "同时关闭所有资源管理器文件夹窗口" },
            { "OptCloseFoldersSub", "一键清理时自动关掉桌面打开的各个文件夹窗口（不会重启任务栏）" },
            { "OptOneClickConfirmTitle", "清理前弹出目标清单确认" },
            { "OptOneClickConfirmSub", "开启后点击「一键清理」会先预览待关闭应用名单（全局盲按热键不受此限制）" },

            { "SecHotkeyTitle", "全局快捷键与系统集成" },
            { "SecHotkeySub", "常驻托盘时在任何全屏或桌面界面下触发清理" },
            { "OptHotkeyEnableTitle", "启用全局一键清理热键" },
            { "OptHotkeyEnableSub", "关闭后将释放系统热键占用" },
            { "OptHotkeyPresetTitle", "热键组合" },
            { "OptHotkeyPresetSub", "修改后立即重新注册系统热键" },
            { "OptDesktopMenuTitle", "桌面右键菜单添加「深度清理」入口" },
            { "OptDesktopMenuSub", "在 Windows 桌面空白处右键可直接触发静默深度清理" },
            { "DesktopMenuVerb", "深度清理" },

            { "SecGeneralTitle", "界面与语言" },
            { "SecGeneralSub", "切换软件显示语言，设置实时保存至 cleaner.ini" },
            { "OptLanguageTitle", "显示语言 / Language" },
            { "OptLanguageSub", "默认跟随 Windows 系统语言，也可在此手动指定" },
            { "LangSystem", "跟随系统 (Auto)" },
            { "LangZh", "简体中文" },
            { "LangEn", "English" },

            // 子页 2B: 深度清理与关机
            { "CardPowerPolicyTitle", "关机与重启前策略" },
            { "OptShutdownPreAction", "关机前执行清理" },
            { "PreActionDeep", "深度纯净清理 (推荐)" },
            { "PreActionOneClick", "一键常规清理" },
            { "PreActionFolders", "仅关闭文件夹窗口" },
            { "PreActionNone", "不清理直接执行" },
            { "OptShutdownCountdown", "关机前倒计时缓冲" },
            { "Countdown0", "0 秒 (立即执行)" },
            { "Countdown3", "3 秒 (可取消)" },
            { "Countdown5", "5 秒 (可取消)" },
            { "Countdown10", "10 秒 (防误触)" },
            { "OptShutdownWait", "清理后落盘等待" },
            { "ShutdownWait0", "0 毫秒 (不等待)" },
            { "ShutdownWait450", "450 毫秒 (推荐)" },
            { "ShutdownWait1000", "1000 毫秒 (稳妥)" },
            { "ShutdownWait2000", "2000 毫秒 (充分落盘)" },
            { "OptShutdownForce", "附带强制关机参数 (/f 防卡死)" },

            { "CardDeepPolicyTitle", "深度清理模式配置" },
            { "OptDeepKillMode", "深度清理终止方式" },
            { "DeepKillForce", "立即强制结束 (推荐)" },
            { "DeepKillGraceful", "温和优先 → 超时强杀" },
            { "OptDeepUseCustom", "使用下方专属「深度保留清单」（忽略普通白名单）" },
            { "OptDeepCloseFolders", "深度清理时关闭所有文件夹窗口" },
            { "OptDeepConfirm", "点击「深度清理」时先弹出确认面板" },

            { "DeepKeepListTitle", "深度清理保留清单" },
            { "DeepKeepListHint", " · 实时同步 深度保留名单.txt" },
            { "BtnResetDeepKeep", "恢复默认保留项" },
            { "PhDeepRule", "进程名或通配符 (如 wetype*)" },
            { "PhDeepNote", "用途说明" },
            { "BtnAddDeepRule", "+ 添加保留" },
            { "ColEnabled", "启用" },
            { "ColDeepRule", "保留进程规则 (支持 *)" },
            { "ColNote", "备注说明" },
            { "ColCurStatus", "当前状态" },

            // 子页 2C: 常驻恢复清单
            { "ResidentListTitle", "自定义常驻恢复软件清单" },
            { "ResidentListHint", " · 按顺序静默拉起已启用且未运行的程序" },
            { "ResidentDelayLabel", "启动间隔" },
            { "ResDelay0", "0 ms (同时)" },
            { "ResDelay300", "300 ms (推荐)" },
            { "ResDelay800", "800 ms (平稳)" },
            { "ResDelay1500", "1500 ms (错峰)" },
            { "ToastResDelayFmt", "常驻启动间隔已设为 {0}ms" },
            { "TipMoveUp", "上移恢复顺序" },
            { "TipMoveDown", "下移恢复顺序" },
            { "BtnUndoRelaunch", "重新启动" },
            { "ToastRelaunchedFmt", "已重新启动：{0}" },
            { "ToastRelaunchFailFmt", "重新启动失败：{0}" },
            { "ToastRestoredFullFmt", "常驻恢复完成：拉起 {0} 款，已在运行 {1} 款" },
            { "ToastRestoredFailFmt", "常驻恢复：成功 {0} 款，失败 {1} 款（{2}）" },
            { "ToastRestoredNone", "常驻清单中暂无需要拉起的软件" },
            { "RestoreFailNotFound", "文件不存在" },
            { "RestoreFailTitle", "部分常驻软件启动失败" },
            { "RestoreFailMsg", "以下软件未能启动，请检查路径或启动参数是否正确：" },
            { "BtnGotIt", "知道了" },
            { "BtnAddResidentExe", "+ 浏览添加程序" },
            { "BtnResetResident", "恢复默认列表" },
            { "ColAppName", "软件名称" },
            { "ColProcName", "进程名" },
            { "ColPathArgs", "程序路径与参数" },

            // 页面 3: 白名单
            { "PhWhiteRule", "进程名或通配符 (如 steam*)" },
            { "PhWhiteNote", "备注用途 (如 Steam 客户端)" },
            { "BtnAddRule", "+ 添加规则" },
            { "TipPickExe", "选择程序自动生成规则" },
            { "TipResetRules", "恢复预设白名单规则" },
            { "ColWhiteRule", "白名单规则 (通配符)" },
            { "ColWhiteNote", "备注用途" },
            { "ColRunMatch", "运行匹配" },
            { "TipEditRule", "编辑规则与备注" },
            { "TipDelRule", "删除此规则" },

            // 页面 4: 系统核心保护
            { "SysProtectBanner", "系统核心保护在「一键清理」和「深度清理」中均优先受保护。11 项防蓝屏底座由内核锁定，其余所有保护项均可自由启停、编辑、新增或删除（同步至 系统保护名单.txt）。" },
            { "PhSysRule", "进程名或通配符 (如 explorer)" },
            { "PhSysNote", "保护原因备注" },
            { "BtnAddSysRule", "+ 添加保护" },
            { "ColSysRule", "保护进程 / 规则" },
            { "ColSysLevel", "保护级别" },
            { "ColSysNote", "用途说明" },

            // 底部栏
            { "FooterHint", "左键拖动多选  ·  双击切换白名单  ·  Delete 结束选中  ·  Ctrl+F 搜索" },
            { "ChkAutoStart", "开机静默托盘" },
            { "TipAutoStart", "随系统登录启动并静默常驻托盘" },
            { "ChkCloseToTray", "关闭缩至托盘" },

            // 规则状态与锁
            { "LockKernel", "内核锁定" },
            { "LockCustom", "可自定义" },
            { "MatchNotRunning", "未运行" },
            { "MatchDisabled", "已停用" },
            { "MatchRunningFmt", "运行中 ({0})" },
            { "StatusPending", "待检测" },

            // 电源对话框
            { "PowerDlgWindowTitle", "清理与电源控制" },
            { "PowerTitlePower", "清理与系统电源" },
            { "PowerSubPower", "关机或重启前按你自定义的策略自动清场，彻底解决后台卡死转圈" },
            { "PowerTitleDeep", "深度纯净清理" },
            { "PowerSubDeepCustom", "按你的「深度保留清单」与「系统核心保护」清场，其余软件与后台全部关闭" },
            { "PowerSubDeepWhite", "当前已配置为沿用普通白名单与系统核心保护执行深度清理" },
            { "BtnCustomPolicy", "自定义策略" },
            { "PowerSummaryFmt", "当前策略：关机前{0} · 倒计时 {1} 秒 · {2}" },
            { "PowerPreDeep", "深度纯净清理" },
            { "PowerPreOneClick", "一键常规清理" },
            { "PowerPreFolders", "仅关文件夹窗口" },
            { "PowerPreNone", "不清理直接执行" },
            { "PowerForceFlagOn", "强制参数 /f" },
            { "PowerForceFlagOff", "常规关机" },
            { "CardCleanShutdownTitle", "按策略清理并关机" },
            { "CardBadgeRec", "推荐" },
            { "CardCleanShutdownDesc", "自动关闭后台应用与文件夹窗口，完成后平稳关机" },
            { "CardCleanRebootTitle", "按策略清理并重启" },
            { "CardCleanRebootDesc", "清空无响应后台与内存占用，完成后立即重启系统" },
            { "CardJustCleanTitle", "仅执行深度纯净清理（不关机）" },
            { "CardJustCleanDesc", "仅保留「深度保留清单」与系统核心，极致释放内存与后台占用" },
            { "CountdownUpcomingFmt", "即将执行：{0}" },
            { "CountdownSub", "可随时点击取消中断，或点击立即执行跳过等待" },
            { "BtnExecuteNow", "立即执行" },
            { "BtnDirectShutdown", "直接关机 (不清理)" },
            { "BtnDirectReboot", "直接重启 (不清理)" },
            { "ActCleanReboot", "按策略清理并重启" },
            { "ActDirectReboot", "直接重启" },
            { "ActCleanShutdown", "按策略清理并关机" },
            { "ActDirectShutdown", "直接关机" },

            // 规则编辑对话框
            { "EditRuleTitleDefault", "编辑保护规则" },
            { "EditRuleSubDefault", "支持通配符 * 和 ?（例如 steam* 匹配所有 Steam 相关进程）" },
            { "EditRuleSubSync", "支持通配符 * 与 ?（实时同步至配置文件）" },
            { "EditField1Rule", "进程名 / 匹配规则" },
            { "EditField2Note", "备注说明" },
            { "EditField3Path", "程序路径或 shell:AppsFolder" },
            { "EditField4Args", "启动参数（可选）" },
            { "EditResidentTitle", "编辑常驻恢复软件" },
            { "EditResidentSub", "配置程序路径与静默启动参数（UWP 应用支持 shell:AppsFolder 路径）" },
            { "EditResidentField1", "显示名称" },
            { "EditResidentField2", "检测进程名（不含 .exe，避免重复拉起）" },
            { "EditDeepRuleTitle", "编辑深度保留规则" },
            { "EditWhiteRuleTitle", "编辑白名单规则" },
            { "EditSysRuleTitle", "编辑系统保护规则" },

            // 托盘与气泡
            { "TrayBalloonTitle", AppInfo.Name + " 已在后台待命" },
            { "TrayBalloonText", "右键托盘图标可快速清理或关机" },
            { "TrayOpenMain", "打开主界面" },
            { "TrayOneClick", "一键清理非白名单" },
            { "TrayDeepClean", "深度纯净清理" },
            { "TrayCleanShutdown", "按策略清理并关机" },
            { "TrayCleanReboot", "按策略清理并重启" },
            { "TrayRestore", "恢复常驻软件" },
            { "TrayStrategy", "自定义清理与关机策略" },
            { "TrayWhitelist", "白名单与系统保护" },
            { "TrayToggleTheme", "切换深浅外观" },
            { "TrayExit", "彻底退出 " + AppInfo.Name },

            // 右键菜单
            { "CtxKillSelected", "结束选中进程" },
            { "CtxAddWhite", "加入白名单保护" },
            { "CtxRemWhite", "移出白名单" },
            { "CtxAddDeepKeep", "加入深度保留清单" },
            { "CtxAddSys", "加入系统核心保护" },
            { "CtxDisableSys", "停用自定义系统保护" },
            { "CtxCopyInfo", "复制进程信息" },
            { "CtxOpenLocation", "打开文件所在位置" },

            // 各类 Toast 与弹窗确认
            { "ToastHotkeyDisabled", "已停用全局快捷键" },
            { "ToastHotkeyActiveFmt", "全局热键已生效：{0}" },
            { "ToastHotkeyConflict", "热键注册冲突，请换一个组合" },
            { "ToastAutoStartOn", "已开启开机静默托盘启动" },
            { "ToastAutoStartOff", "已关闭开机自启" },
            { "ToastOneClickModeUpdated", "已更新一键清理终止策略" },
            { "ToastGracefulWaitFmt", "温和退出等待已设为 {0}ms" },
            { "ToastFolderOptSaved", "已保存文件夹清理设置" },
            { "ToastConfirmOptSaved", "已保存清理前确认设置" },
            { "ToastDesktopMenuAdded", "已添加桌面右键「深度清理」" },
            { "ToastDesktopMenuRemoved", "已移除桌面右键入口" },
            { "ToastShutdownPreUpdated", "已更新关机前自动清理策略" },
            { "ToastCountdownZero", "已设为 0 秒立即关机" },
            { "ToastCountdownSetFmt", "关机倒计时缓冲已设为 {0} 秒" },
            { "ToastShutdownWaitFmt", "清理落盘缓冲已设为 {0}ms" },
            { "ToastForceFlagSaved", "已保存强制关机参数设置" },
            { "ToastDeepKillModeUpdated", "已更新深度清理终止方式" },
            { "ToastDeepListCustom", "深度清理将使用专属「深度保留清单」" },
            { "ToastDeepListWhite", "深度清理将沿用普通白名单" },
            { "ToastDeepFolderSaved", "已保存深度清理文件夹选项" },
            { "ToastDeepConfirmSaved", "已保存深度清理确认面板选项" },
            { "ToastLanguageUpdated", "界面语言已切换为简体中文" },
            { "ToastRefreshedFmt", "已刷新：{0} 款软件运行中，{1} 款待清理" },
            { "ToastAllSysProtected", "选中的进程均受「系统核心保护」，如需结束请先在系统保护页关闭对应开关" },
            { "ConfirmKillDetailFmt", "• {0} ({1} 个进程, {2}) [{3}]" },
            { "ConfirmKillMoreFmt", "\n... 以及其余 {0} 项" },
            { "ConfirmKillWhiteTitle", "确认结束受白名单保护的进程？" },
            { "ConfirmKillMultiTitleFmt", "确认结束选中的 {0} 款软件？" },
            { "ConfirmKillMsg", "进程将被强制终止，未保存数据可能丢失。" },
            { "BtnConfirmKill", "确认结束" },
            { "ToastKilledCountFmt", "已结束 {0} 个进程" },
            { "ToastRowSysProtectedFmt", "{0} 当前处于系统核心保护，可在「系统核心保护」页自定义" },
            { "NoteFromRunning", "从运行监控加入保护" },
            { "ToastAddedWhiteFmt", "已将 {0} 项加入白名单保护" },
            { "ToastRemovedWhiteFmt", "已从白名单移出 {0} 条匹配规则" },
            { "NoteFromDeepKeep", "深度清理时强制保留" },
            { "ToastAddedDeepFmt", "已将 {0} 项加入「深度保留清单」" },
            { "NoteFromSysProtect", "用户自定义系统级保护" },
            { "ToastAddedSysFmt", "已将 {0} 项升级至「系统核心保护」" },
            { "ToastDisabledSysFmt", "已停用 {0} 项自定义系统保护" },
            { "ToastKernelCannotDisable", "选中的是内核级防蓝屏进程，无法取消保护" },
            { "ToastRuleExistsFmt", "规则 {0} 已存在" },
            { "ToastRuleAddedFmt", "已添加规则：{0}" },
            { "OfdAddRuleTitleFmt", "选择要加入「{0}」的程序" },
            { "OfdExeFilter", "可执行程序 (*.exe)|*.exe|所有文件 (*.*)|*.*" },
            { "OfdExeOnlyFilter", "可执行程序 (*.exe)|*.exe" },
            { "NoteImportedFileFmt", "从文件导入 ({0})" },
            { "ToastImportedFmt", "已导入 {0} 项至{1}" },
            { "ToastRuleSavedFmt", "已保存规则修改：{0}" },
            { "ToastWhiteDeletedFmt", "已删除白名单规则：{0}" },
            { "ToastWhiteDeletedCountFmt", "已删除 {0} 条白名单规则" },
            { "ConfirmResetWhiteTitle", "恢复默认白名单规则？" },
            { "ConfirmResetWhiteMsg", "将重置为预设白名单（会覆盖当前 白名单.txt 的自定义修改）。" },
            { "BtnConfirmReset", "确认恢复" },
            { "ToastResetWhiteDone", "已恢复默认白名单" },
            { "ToastDeepDeletedFmt", "已移除深度保留规则：{0}" },
            { "ConfirmResetDeepTitle", "恢复默认深度保留清单？" },
            { "ConfirmResetDeepMsg", "将重置为默认的显卡驱动、输入法与核心工具保留项。" },
            { "ToastResetDeepDone", "已恢复默认深度保留清单" },
            { "ToastSysDeletedFmt", "已移除系统保护规则：{0}" },
            { "ToastSysDeletedCountFmt", "已移除 {0} 条自定义系统保护规则" },
            { "ConfirmResetSysTitle", "恢复默认系统核心保护列表？" },
            { "ConfirmResetSysMsg", "将重置为默认 47 项系统/桌面/显卡/安全组件保护（内核锁保持不变）。" },
            { "ToastResetSysDone", "已恢复默认系统核心保护" },
            { "ToastResidentUpdatedFmt", "已更新常驻软件：{0}" },
            { "ToastResidentRemovedFmt", "已移除常驻软件：{0}" },
            { "OfdAddResidentTitle", "选择要加入常驻恢复的程序" },
            { "ToastResidentAddedFmt", "已添加常驻恢复软件：{0}" },
            { "ConfirmResetResidentTitle", "恢复默认常驻恢复清单？" },
            { "ConfirmResetResidentMsg", "将重置为预设的常驻软件启动列表。" },
            { "ToastResetResidentDone", "已恢复默认常驻清单" },
            { "ToastNoKillTargets", "当前没有待清理的非白名单软件" },
            { "ConfirmCleanMoreFmt", "\n... 共 {0} 款软件" },
            { "ConfirmOneClickTitleFmt", "确认一键清理这 {0} 款软件？" },
            { "ConfirmOneClickGracefulFmt", "将先温和请求关闭（最多等 {0}ms），未退出再强杀。" },
            { "ConfirmOneClickForce", "将立即强制结束所有待清理软件。" },
            { "BtnCleanNow", "立即清理" },
            { "CleanResultFmt", "{0}完成：已关闭 {1} 款软件 ({2} 个进程)，释放 {3}" },
            { "CleanLabelDeep", "深度清理" },
            { "CleanLabelOneClick", "一键清理" },
            { "BalloonDeepDone", "深度清理完成" },
            { "BalloonOneClickDone", "一键清理完成" },
            { "StandaloneCleanTextFmt", "已关闭 {0} 款软件 ({1} 个进程)，释放 {2}" },
            { "ToastPowerRebooting", "正在按策略清理并准备重启..." },
            { "ToastPowerShuttingDown", "正在按策略清理并准备关机..." },
            { "ToastPowerFailFmt", "执行电源指令失败: {0}" },
            { "ToastRestoring", "正在静默唤醒自定义常驻软件..." },
            { "ToastRestoredFmt", "常驻恢复完成：已新拉起 {0} 款软件" },
            { "ToastCopiedFmt", "已复制 {0} 项进程信息" },
            { "ToastNoExePath", "无法获取该进程的可执行文件路径" },
            { "ToastThemeDark", "已切换至曜石深色外观" },
            { "ToastThemeLight", "已切换至云母浅色外观" },
            { "ErrXamlNotFoundFmt", "未找到内嵌 XAML 资源: {0}" },
            { "ErrStartupFmt", "启动发生异常: {0}" },

            // 规则默认备注与列表名
            { "ListNameDeepKeep", "深度保留清单" },
            { "ListNameWhite", "白名单" },
            { "ListNameSys", "系统核心保护" },
            { "FallbackWhiteNote", "自定义白名单保护规则" },
            { "FallbackDeepNote", "深度清理保留规则" },
            { "FallbackSysNote", "自定义系统保护进程" },
            { "CatCustomSys", "可自定义系统保护" },
            { "CatKernelSys", "内核级防蓝屏" },

            // 内核保护说明
            { "SelfProtectNote", AppInfo.Name + " 自身防误杀保护" },
            { "WhitelistFileFooter", "支持通配符 *，通过「" + AppInfo.Name + "」可视化界面实时同步保存" },
            { "KernelNoteDefault", "Windows 核心进程（内核锁）" },
            { "KernelNote_system", "Windows 内核系统进程（内核锁）" },
            { "KernelNote_idle", "系统空闲进程（内核锁）" },
            { "KernelNote_registry", "系统注册表核心进程（内核锁）" },
            { "KernelNote_smss", "会话管理器子系统（内核锁）" },
            { "KernelNote_csrss", "客户端/服务器运行时子系统（内核锁）" },
            { "KernelNote_wininit", "Windows 启动初始化程序（内核锁）" },
            { "KernelNote_winlogon", "Windows 登录管理器（内核锁）" },
            { "KernelNote_services", "服务控制管理器（内核锁）" },
            { "KernelNote_lsass", "本地安全认证子系统（内核锁）" },
            { "KernelNote_dwm", "桌面窗口管理器 DWM（内核锁）" },

            // 演示模式示例窗口标题（全虚构，不含真实数据）
            { "DemoTitleBrowser", "项目文档与发行说明 — Demo Browser" },
            { "DemoTitleEditor", "cleaner 工作区 — Demo Editor" },
            { "DemoTitleStudio", "剪辑草稿 04 — Demo Studio" },
            { "DemoTitleChat", "通用频道 — Example Chat" },
            { "DemoTitleMusic", "专注歌单 — Demo Music" },
            { "DemoTitleNotes", "本周清单 — Demo Notes" },
            { "DemoTitleSync", "云同步 · 已是最新" },
            { "DemoTitleCapture", "托盘待命中" },
            { "DemoTitleExplorer", "桌面外壳" },
            { "DemoTitleDwm", "桌面窗口管理器" }
        };

        private static readonly Dictionary<string, string> En = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            // Brand & common
            { "AppSubtitle", "Process & Shutdown Manager" },
            { "Protected", "Protected" },
            { "Cancel", "Cancel" },
            { "CancelEsc", "Cancel (Esc)" },
            { "Confirm", "Confirm" },
            { "SaveChanges", "Save" },
            { "CloseEsc", "Close (Esc)" },
            { "Edit", "Edit" },
            { "Delete", "Delete" },
            { "BrowseDots", "Browse..." },
            { "BrowseExeDots", "Browse EXE..." },
            { "DeleteSelected", "Delete" },
            { "ResetDefaults", "Reset" },
            { "ErrorTitle", "Error" },
            { "ConfirmDialogTitle", "Confirm" },
            { "EditRuleDialogTitle", "Edit Rule" },

            // Sidebar
            { "NavSectionWorkspace", "Workspace" },
            { "NavRunning", "Processes" },
            { "NavStrategy", "Cleanup & Power" },
            { "NavBadgeCustom", "Custom" },
            { "NavSectionProtection", "Protection" },
            { "NavWhite", "Whitelist" },
            { "NavSysProtect", "System Protection" },

            // Sidebar action dock
            { "BtnCleanAll", "One-Click Clean" },
            { "TipCleanAll", "Close all non-whitelisted apps using your cleanup policy" },
            { "BtnDeepClean", "Deep Clean" },
            { "TipDeepClean", "Keep only the deep-keep list and system core processes" },
            { "BtnPower", "Power" },
            { "TipPower", "Clean background apps before shutting down or restarting" },
            { "BtnRestoreAll", "Restore startup apps" },
            { "TipRestoreAll", "Silently relaunch stopped apps from your resident list" },
            { "TipSidebarHotkey", "Global quick-clean hotkey" },
            { "HotkeyOffShort", "Off" },
            { "HotkeyOffTip", "Global quick-clean hotkey is disabled" },
            { "HotkeyOnTipFmt", "Global quick-clean hotkey: {0}" },

            // Title bar & search
            { "SearchPlaceholder", "Search processes, rules (Ctrl+F)..." },
            { "TipClearSearch", "Clear search (Esc)" },
            { "TipRefresh", "Refresh processes (F5)" },
            { "TipTheme", "Toggle Dark / Light theme (Ctrl+T)" },
            { "TipWinMin", "Minimize" },
            { "TipWinMax", "Maximize / Restore" },
            { "TipWinClose", "Close" },

            // Page titles & subtitles
            { "PageRunningTitle", "Processes" },
            { "PageRunningSub", "Monitor apps, drag to select, double-click to whitelist" },
            { "PageStrategyTitle", "Cleanup & Power" },
            { "PageStrategySub", "One-click clean, deep-keep, power & startup restore" },
            { "PageWhiteTitle", "Whitelist" },
            { "PageWhiteSub", "Wildcard *, per-rule toggles & double-click edit (白名单.txt)" },
            { "PageSysTitle", "System Protection" },
            { "PageSysSub", "Kernel locks + custom system rules (系统保护名单.txt)" },

            // KPI cards
            { "StatRunningTitle", "Running" },
            { "TipStatRunning", "Show all running apps" },
            { "StatRunningSubFmt", "apps · {0} procs" },
            { "StatKillableTitle", "Cleanable" },
            { "TipStatKillable", "Filter non-whitelisted apps to clean" },
            { "StatKillableSubFmt", "{0} processes" },
            { "StatKillableClean", "All clean" },
            { "StatMemTitle", "Reclaimable RAM" },
            { "TipStatMem", "View cleanable apps by memory usage" },
            { "StatMemSubReleasable", "working set" },
            { "StatMemSubNone", "nothing to free" },
            { "StatRulesTitle", "Active Rules" },
            { "TipStatRules", "Open whitelist manager" },
            { "StatRulesSubFmt", "Whitelist {0} + System {1}" },

            // Running page toolbar & grid
            { "ChipAll", "All" },
            { "ChipKill", "Cleanable" },
            { "ChipWhite", "Whitelist" },
            { "ChipSys", "System" },
            { "BtnKillSelected", "Kill" },
            { "TipKillSelected", "Terminate selected processes (Delete)" },
            { "BtnAddWhiteSelected", "+ Whitelist" },
            { "TipAddWhiteSelected", "Add selected processes to whitelist" },
            { "BtnRemWhiteSelected", "- Whitelist" },
            { "TipRemWhiteSelected", "Remove selected processes from whitelist" },
            { "ChkGroup", "Group" },
            { "TipChkGroup", "Merge processes with the same name into one row" },
            { "ResultCountFmt", "{0} / {1} items" },
            { "ResultCountSelectedFmt", "{0} / {1} · {2} selected" },
            { "ColAppProcess", "App / Process" },
            { "ColWindowTitle", "Window Title" },
            { "ColPid", "PID" },
            { "ColCpu", "CPU" },
            { "ColMemory", "Memory" },
            { "ColStatus", "Status" },
            { "ColAction", "Action" },
            { "BtnRowKill", "Kill" },
            { "TipRowKill", "Terminate this process" },
            { "EmptyRunningTitle", "No matching processes" },
            { "EmptyRunningSub", "Nothing matches the current filter, or try clearing the search box" },
            { "StatusSystem", "System" },
            { "StatusWhite", "Whitelist" },
            { "StatusKill", "Cleanable" },

            // Strategy sub-tabs
            { "SubTabOneClick", "One-Click & Hotkey" },
            { "SubTabDeepPower", "Deep Clean & Power" },
            { "SubTabResident", "Startup Restore List" },

            // Sub-page 2A: One-Click & Hotkey
            { "SecOneClickTitle", "One-Click Clean Behavior" },
            { "SecOneClickSub", "Controls how non-whitelisted apps are closed via One-Click Clean or the global hotkey" },
            { "OptKillModeTitle", "Termination method" },
            { "OptKillModeSub", "Graceful first lets apps save and exit before force-killing; Force immediate is fastest" },
            { "KillModeGraceful", "Graceful first → Force kill" },
            { "KillModeForce", "Force kill immediately (Fast)" },
            { "OptGracefulWaitTitle", "Graceful exit timeout" },
            { "OptGracefulWaitSub", "Used in Graceful first mode; processes still alive after this timeout are force-killed" },
            { "WaitMs500", "500 ms (Tight)" },
            { "WaitMs1200", "1200 ms (Recommended)" },
            { "WaitMs2500", "2500 ms (Relaxed)" },
            { "WaitMs4000", "4000 ms (Safe flush)" },
            { "OptCloseFoldersTitle", "Close File Explorer folder windows" },
            { "OptCloseFoldersSub", "Closes open folder windows during cleanup without restarting the taskbar" },
            { "OptOneClickConfirmTitle", "Confirm target list before cleaning" },
            { "OptOneClickConfirmSub", "Preview apps to be closed when clicking One-Click Clean (global hotkey skips prompt)" },

            { "SecHotkeyTitle", "Global Hotkey & Shell Integration" },
            { "SecHotkeySub", "Trigger cleanup from anywhere while running in the system tray" },
            { "OptHotkeyEnableTitle", "Enable global quick-clean hotkey" },
            { "OptHotkeyEnableSub", "Turn off to release the system-wide shortcut" },
            { "OptHotkeyPresetTitle", "Hotkey combination" },
            { "OptHotkeyPresetSub", "Re-registers immediately after changing" },
            { "OptDesktopMenuTitle", "Add \"Deep Clean\" to Desktop context menu" },
            { "OptDesktopMenuSub", "Right-click empty desktop space to trigger a silent deep clean" },
            { "DesktopMenuVerb", "Deep Clean" },

            { "SecGeneralTitle", "Interface & Language" },
            { "SecGeneralSub", "Change display language; saved automatically to cleaner.ini" },
            { "OptLanguageTitle", "Language / 语言" },
            { "OptLanguageSub", "Follows Windows UI language by default, or pick one manually" },
            { "LangSystem", "Follow System (Auto)" },
            { "LangZh", "简体中文" },
            { "LangEn", "English" },

            // Sub-page 2B: Deep Clean & Power
            { "CardPowerPolicyTitle", "Pre-Shutdown & Reboot Policy" },
            { "OptShutdownPreAction", "Pre-shutdown cleanup" },
            { "PreActionDeep", "Deep clean (Recommended)" },
            { "PreActionOneClick", "One-click clean" },
            { "PreActionFolders", "Close folders only" },
            { "PreActionNone", "None (direct)" },
            { "OptShutdownCountdown", "Countdown buffer" },
            { "Countdown0", "0 sec (Immediate)" },
            { "Countdown3", "3 sec (Cancellable)" },
            { "Countdown5", "5 sec (Cancellable)" },
            { "Countdown10", "10 sec (Safe)" },
            { "OptShutdownWait", "Wait after cleanup" },
            { "ShutdownWait0", "0 ms (No wait)" },
            { "ShutdownWait450", "450 ms (Recommended)" },
            { "ShutdownWait1000", "1000 ms (Steady)" },
            { "ShutdownWait2000", "2000 ms (Full flush)" },
            { "OptShutdownForce", "Pass force flag (/f) to prevent hangs" },

            { "CardDeepPolicyTitle", "Deep Clean Options" },
            { "OptDeepKillMode", "Deep clean method" },
            { "DeepKillForce", "Force kill (Recommended)" },
            { "DeepKillGraceful", "Graceful first → Force" },
            { "OptDeepUseCustom", "Use dedicated Deep-Keep List below (ignore regular whitelist)" },
            { "OptDeepCloseFolders", "Close all folder windows during deep clean" },
            { "OptDeepConfirm", "Show confirmation dialog when clicking Deep Clean" },

            { "DeepKeepListTitle", "Deep-Keep List" },
            { "DeepKeepListHint", " · Synced to 深度保留名单.txt" },
            { "BtnResetDeepKeep", "Reset defaults" },
            { "PhDeepRule", "Process or wildcard (e.g. wetype*)" },
            { "PhDeepNote", "Note" },
            { "BtnAddDeepRule", "+ Add" },
            { "ColEnabled", "On" },
            { "ColDeepRule", "Keep Rule (* supported)" },
            { "ColNote", "Note" },
            { "ColCurStatus", "Status" },

            // Sub-page 2C: Resident Restore List
            { "ResidentListTitle", "Startup / Resident Restore List" },
            { "ResidentListHint", " · Launches enabled stopped apps in order below" },
            { "ResidentDelayLabel", "Delay" },
            { "ResDelay0", "0 ms (All at once)" },
            { "ResDelay300", "300 ms (Recommended)" },
            { "ResDelay800", "800 ms (Smooth)" },
            { "ResDelay1500", "1500 ms (Staggered)" },
            { "ToastResDelayFmt", "Startup launch delay set to {0} ms" },
            { "TipMoveUp", "Move up launch order" },
            { "TipMoveDown", "Move down launch order" },
            { "BtnUndoRelaunch", "Relaunch" },
            { "ToastRelaunchedFmt", "Relaunched: {0}" },
            { "ToastRelaunchFailFmt", "Failed to relaunch: {0}" },
            { "ToastRestoredFullFmt", "Restored: {0} launched, {1} already running" },
            { "ToastRestoredFailFmt", "Restore: {0} launched, {1} failed ({2})" },
            { "ToastRestoredNone", "No stopped startup apps to launch" },
            { "RestoreFailNotFound", "file not found" },
            { "RestoreFailTitle", "Some startup apps failed to launch" },
            { "RestoreFailMsg", "Check executable paths or launch arguments for the items below:" },
            { "BtnGotIt", "OK" },
            { "BtnAddResidentExe", "+ Add App" },
            { "BtnResetResident", "Reset defaults" },
            { "ColAppName", "App Name" },
            { "ColProcName", "Process" },
            { "ColPathArgs", "Executable Path / UWP URI" },

            // Page 3: Whitelist
            { "PhWhiteRule", "Process or wildcard (e.g. steam*)" },
            { "PhWhiteNote", "Note (e.g. Steam Client)" },
            { "BtnAddRule", "+ Add Rule" },
            { "TipPickExe", "Pick an EXE to auto-create a rule" },
            { "TipResetRules", "Restore default whitelist rules" },
            { "ColWhiteRule", "Whitelist Rule (Wildcard)" },
            { "ColWhiteNote", "Note" },
            { "ColRunMatch", "Status" },
            { "TipEditRule", "Edit rule and note" },
            { "TipDelRule", "Delete rule" },

            // Page 4: System Protection
            { "SysProtectBanner", "System Protection takes priority in both One-Click Clean and Deep Clean. 11 critical processes are kernel-locked to prevent BSOD; all other entries can be toggled, edited, added, or removed (synced to 系统保护名单.txt)." },
            { "PhSysRule", "Process or wildcard (e.g. explorer)" },
            { "PhSysNote", "Protection note" },
            { "BtnAddSysRule", "+ Protect" },
            { "ColSysRule", "Protected Process / Rule" },
            { "ColSysLevel", "Level" },
            { "ColSysNote", "Description" },

            // Footer
            { "FooterHint", "Drag to multi-select  ·  Double-click to toggle whitelist  ·  Del to kill  ·  Ctrl+F search" },
            { "ChkAutoStart", "Start in tray" },
            { "TipAutoStart", "Launch silently into the tray at Windows sign-in" },
            { "ChkCloseToTray", "Close to tray" },

            // Rule badges & status
            { "LockKernel", "Kernel Lock" },
            { "LockCustom", "Custom" },
            { "MatchNotRunning", "Not running" },
            { "MatchDisabled", "Disabled" },
            { "MatchRunningFmt", "Running ({0})" },
            { "StatusPending", "Pending" },

            // Power dialog
            { "PowerDlgWindowTitle", "Cleanup & Power" },
            { "PowerTitlePower", "Cleanup & Power" },
            { "PowerSubPower", "Clean background apps by your policy before shutting down or restarting" },
            { "PowerTitleDeep", "Deep Clean" },
            { "PowerSubDeepCustom", "Keeps only your Deep-Keep List and System Protection, closing everything else" },
            { "PowerSubDeepWhite", "Currently configured to reuse your regular Whitelist and System Protection" },
            { "BtnCustomPolicy", "Edit Policy" },
            { "PowerSummaryFmt", "Policy: {0} · Countdown {1}s · {2}" },
            { "PowerPreDeep", "Deep clean" },
            { "PowerPreOneClick", "One-click clean" },
            { "PowerPreFolders", "Folders only" },
            { "PowerPreNone", "No pre-clean" },
            { "PowerForceFlagOn", "Force /f" },
            { "PowerForceFlagOff", "Normal" },
            { "CardCleanShutdownTitle", "Clean & Shut Down" },
            { "CardBadgeRec", "Recommended" },
            { "CardCleanShutdownDesc", "Close background apps and folder windows, then shut down cleanly" },
            { "CardCleanRebootTitle", "Clean & Restart" },
            { "CardCleanRebootDesc", "Clear background processes and memory, then restart immediately" },
            { "CardJustCleanTitle", "Deep Clean Only (Stay On)" },
            { "CardJustCleanDesc", "Keep only Deep-Keep List and system core to free maximum memory" },
            { "CountdownUpcomingFmt", "Up next: {0}" },
            { "CountdownSub", "Click Cancel to abort, or Run Now to skip the countdown" },
            { "BtnExecuteNow", "Run Now" },
            { "BtnDirectShutdown", "Shut down (no clean)" },
            { "BtnDirectReboot", "Restart (no clean)" },
            { "ActCleanReboot", "Clean & Restart" },
            { "ActDirectReboot", "Direct Restart" },
            { "ActCleanShutdown", "Clean & Shut Down" },
            { "ActDirectShutdown", "Direct Shut Down" },

            // Rule edit dialog
            { "EditRuleTitleDefault", "Edit Rule" },
            { "EditRuleSubDefault", "Supports * and ? wildcards (e.g. steam* matches all Steam processes)" },
            { "EditRuleSubSync", "Supports * and ? wildcards (synced immediately to disk)" },
            { "EditField1Rule", "Process Name / Pattern" },
            { "EditField2Note", "Note" },
            { "EditField3Path", "Executable Path or shell:AppsFolder" },
            { "EditField4Args", "Launch Arguments (Optional)" },
            { "EditResidentTitle", "Edit Startup Restore App" },
            { "EditResidentSub", "Configure executable path and arguments (UWP supports shell:AppsFolder)" },
            { "EditResidentField1", "Display Name" },
            { "EditResidentField2", "Process Name (without .exe, prevents duplicate launches)" },
            { "EditDeepRuleTitle", "Edit Deep-Keep Rule" },
            { "EditWhiteRuleTitle", "Edit Whitelist Rule" },
            { "EditSysRuleTitle", "Edit System Protection Rule" },

            // Tray & balloon
            { "TrayBalloonTitle", AppInfo.Name + " is running in the tray" },
            { "TrayBalloonText", "Right-click the tray icon to clean or power off" },
            { "TrayOpenMain", "Open " + AppInfo.Name },
            { "TrayOneClick", "One-Click Clean" },
            { "TrayDeepClean", "Deep Clean" },
            { "TrayCleanShutdown", "Clean & Shut Down" },
            { "TrayCleanReboot", "Clean & Restart" },
            { "TrayRestore", "Restore startup apps" },
            { "TrayStrategy", "Cleanup & Power Settings" },
            { "TrayWhitelist", "Whitelist & Protection" },
            { "TrayToggleTheme", "Toggle Dark / Light" },
            { "TrayExit", "Exit " + AppInfo.Name },

            // Context menu
            { "CtxKillSelected", "Kill Selected" },
            { "CtxAddWhite", "Add to Whitelist" },
            { "CtxRemWhite", "Remove from Whitelist" },
            { "CtxAddDeepKeep", "Add to Deep-Keep List" },
            { "CtxAddSys", "Add to System Protection" },
            { "CtxDisableSys", "Disable Custom Protection" },
            { "CtxCopyInfo", "Copy Process Info" },
            { "CtxOpenLocation", "Open File Location" },

            // Toasts & dialogs
            { "ToastHotkeyDisabled", "Global hotkey disabled" },
            { "ToastHotkeyActiveFmt", "Global hotkey active: {0}" },
            { "ToastHotkeyConflict", "Hotkey conflict — try another combination" },
            { "ToastAutoStartOn", "Start in tray at login enabled" },
            { "ToastAutoStartOff", "Auto-start disabled" },
            { "ToastOneClickModeUpdated", "One-click termination mode updated" },
            { "ToastGracefulWaitFmt", "Graceful timeout set to {0} ms" },
            { "ToastFolderOptSaved", "Folder cleanup setting saved" },
            { "ToastConfirmOptSaved", "Pre-clean confirmation setting saved" },
            { "ToastDesktopMenuAdded", "Added \"Deep Clean\" to Desktop context menu" },
            { "ToastDesktopMenuRemoved", "Removed Desktop context menu entry" },
            { "ToastShutdownPreUpdated", "Pre-shutdown cleanup policy updated" },
            { "ToastCountdownZero", "Countdown set to 0s (immediate)" },
            { "ToastCountdownSetFmt", "Shutdown countdown set to {0}s" },
            { "ToastShutdownWaitFmt", "Post-clean wait set to {0} ms" },
            { "ToastForceFlagSaved", "Force shutdown flag setting saved" },
            { "ToastDeepKillModeUpdated", "Deep clean termination mode updated" },
            { "ToastDeepListCustom", "Deep clean will use the dedicated Deep-Keep List" },
            { "ToastDeepListWhite", "Deep clean will reuse the regular Whitelist" },
            { "ToastDeepFolderSaved", "Deep clean folder option saved" },
            { "ToastDeepConfirmSaved", "Deep clean confirmation option saved" },
            { "ToastLanguageUpdated", "Language switched to English" },
            { "ToastRefreshedFmt", "Refreshed: {0} running, {1} cleanable" },
            { "ToastAllSysProtected", "Selected processes are under System Protection. Disable the rule first if needed." },
            { "ConfirmKillDetailFmt", "• {0} ({1} procs, {2}) [{3}]" },
            { "ConfirmKillMoreFmt", "\n... and {0} more" },
            { "ConfirmKillWhiteTitle", "Kill whitelisted processes?" },
            { "ConfirmKillMultiTitleFmt", "Kill {0} selected apps?" },
            { "ConfirmKillMsg", "Processes will be terminated immediately. Unsaved data may be lost." },
            { "BtnConfirmKill", "Kill" },
            { "ToastKilledCountFmt", "Killed {0} processes" },
            { "ToastRowSysProtectedFmt", "{0} is under System Protection (editable on the System Protection tab)" },
            { "NoteFromRunning", "Added from Processes" },
            { "ToastAddedWhiteFmt", "Added {0} item(s) to Whitelist" },
            { "ToastRemovedWhiteFmt", "Removed {0} matching rule(s) from Whitelist" },
            { "NoteFromDeepKeep", "Kept during Deep Clean" },
            { "ToastAddedDeepFmt", "Added {0} item(s) to Deep-Keep List" },
            { "NoteFromSysProtect", "User system protection" },
            { "ToastAddedSysFmt", "Added {0} item(s) to System Protection" },
            { "ToastDisabledSysFmt", "Disabled {0} custom protection rule(s)" },
            { "ToastKernelCannotDisable", "Kernel-locked critical processes cannot be unprotected" },
            { "ToastRuleExistsFmt", "Rule {0} already exists" },
            { "ToastRuleAddedFmt", "Rule added: {0}" },
            { "OfdAddRuleTitleFmt", "Select apps to add to {0}" },
            { "OfdExeFilter", "Executables (*.exe)|*.exe|All files (*.*)|*.*" },
            { "OfdExeOnlyFilter", "Executables (*.exe)|*.exe" },
            { "NoteImportedFileFmt", "Imported ({0})" },
            { "ToastImportedFmt", "Imported {0} item(s) into {1}" },
            { "ToastRuleSavedFmt", "Rule saved: {0}" },
            { "ToastWhiteDeletedFmt", "Deleted whitelist rule: {0}" },
            { "ToastWhiteDeletedCountFmt", "Deleted {0} whitelist rule(s)" },
            { "ConfirmResetWhiteTitle", "Reset default whitelist?" },
            { "ConfirmResetWhiteMsg", "This resets to the built-in preset and overwrites custom edits in 白名单.txt." },
            { "BtnConfirmReset", "Reset" },
            { "ToastResetWhiteDone", "Whitelist reset to defaults" },
            { "ToastDeepDeletedFmt", "Removed deep-keep rule: {0}" },
            { "ConfirmResetDeepTitle", "Reset default Deep-Keep List?" },
            { "ConfirmResetDeepMsg", "This restores default GPU driver, IME, and core tool keep rules." },
            { "ToastResetDeepDone", "Deep-Keep List reset to defaults" },
            { "ToastSysDeletedFmt", "Removed system protection rule: {0}" },
            { "ToastSysDeletedCountFmt", "Removed {0} custom system rule(s)" },
            { "ConfirmResetSysTitle", "Reset default System Protection?" },
            { "ConfirmResetSysMsg", "Restores the 47 default system/shell/GPU/security rules (kernel locks unchanged)." },
            { "ToastResetSysDone", "System Protection reset to defaults" },
            { "ToastResidentUpdatedFmt", "Updated startup app: {0}" },
            { "ToastResidentRemovedFmt", "Removed startup app: {0}" },
            { "OfdAddResidentTitle", "Select app to add to Startup Restore List" },
            { "ToastResidentAddedFmt", "Added startup app: {0}" },
            { "ConfirmResetResidentTitle", "Reset Startup Restore List?" },
            { "ConfirmResetResidentMsg", "Resets the startup restore list to its default state." },
            { "ToastResetResidentDone", "Startup Restore List reset" },
            { "ToastNoKillTargets", "No cleanable apps running" },
            { "ConfirmCleanMoreFmt", "\n... {0} apps total" },
            { "ConfirmOneClickTitleFmt", "Clean {0} apps?" },
            { "ConfirmOneClickGracefulFmt", "Will request graceful close (up to {0} ms), then force-kill remaining processes." },
            { "ConfirmOneClickForce", "All target apps will be force-killed immediately." },
            { "BtnCleanNow", "Clean Now" },
            { "CleanResultFmt", "{0} done: closed {1} apps ({2} procs), freed {3}" },
            { "CleanLabelDeep", "Deep clean" },
            { "CleanLabelOneClick", "One-click clean" },
            { "BalloonDeepDone", "Deep Clean Complete" },
            { "BalloonOneClickDone", "One-Click Clean Complete" },
            { "StandaloneCleanTextFmt", "Closed {0} apps ({1} procs), freed {2}" },
            { "ToastPowerRebooting", "Cleaning before restart..." },
            { "ToastPowerShuttingDown", "Cleaning before shutdown..." },
            { "ToastPowerFailFmt", "Power action failed: {0}" },
            { "ToastRestoring", "Restoring startup apps..." },
            { "ToastRestoredFmt", "Restore complete: launched {0} app(s)" },
            { "ToastCopiedFmt", "Copied {0} process item(s)" },
            { "ToastNoExePath", "Cannot resolve executable path for this process" },
            { "ToastThemeDark", "Switched to Dark theme" },
            { "ToastThemeLight", "Switched to Light theme" },
            { "ErrXamlNotFoundFmt", "Embedded XAML resource not found: {0}" },
            { "ErrStartupFmt", "Startup error: {0}" },

            // Rule default notes & list names
            { "ListNameDeepKeep", "Deep-Keep List" },
            { "ListNameWhite", "Whitelist" },
            { "ListNameSys", "System Protection" },
            { "FallbackWhiteNote", "Custom whitelist rule" },
            { "FallbackDeepNote", "Deep-keep rule" },
            { "FallbackSysNote", "Custom system protection" },
            { "CatCustomSys", "Custom System Protection" },
            { "CatKernelSys", "Kernel Anti-BSOD" },

            // Kernel protection notes
            { "SelfProtectNote", AppInfo.Name + " self-protection" },
            { "WhitelistFileFooter", "Wildcard * supported; synced in real time via " + AppInfo.Name },
            { "KernelNoteDefault", "Windows critical process (kernel-locked)" },
            { "KernelNote_system", "Windows kernel system process (kernel-locked)" },
            { "KernelNote_idle", "System idle process (kernel-locked)" },
            { "KernelNote_registry", "Windows registry core process (kernel-locked)" },
            { "KernelNote_smss", "Session Manager Subsystem (kernel-locked)" },
            { "KernelNote_csrss", "Client/Server Runtime Subsystem (kernel-locked)" },
            { "KernelNote_wininit", "Windows Start-Up Application (kernel-locked)" },
            { "KernelNote_winlogon", "Windows Logon Application (kernel-locked)" },
            { "KernelNote_services", "Service Control Manager (kernel-locked)" },
            { "KernelNote_lsass", "Local Security Authority Subsystem (kernel-locked)" },
            { "KernelNote_dwm", "Desktop Window Manager (kernel-locked)" },

            // Demo mode synthetic window titles (purely fictional, no real user data)
            { "DemoTitleBrowser", "Release Notes & Docs — Demo Browser" },
            { "DemoTitleEditor", "cleaner-workspace — Demo Editor" },
            { "DemoTitleStudio", "Timeline_Draft_04 — Demo Studio" },
            { "DemoTitleChat", "General Channel — Example Chat" },
            { "DemoTitleMusic", "Focus Playlist — Demo Music" },
            { "DemoTitleNotes", "Weekly Checklist — Demo Notes" },
            { "DemoTitleSync", "Cloud Sync · Up to date" },
            { "DemoTitleCapture", "Tray Ready" },
            { "DemoTitleExplorer", "Desktop Shell" },
            { "DemoTitleDwm", "Desktop Window Manager" }
        };
    }
}
