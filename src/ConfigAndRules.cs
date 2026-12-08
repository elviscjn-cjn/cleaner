using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Media;
using Microsoft.Win32;

namespace Cleaner
{
    public class RuleEntry : INotifyPropertyChanged
    {
        private string _rule;
        private string _note;
        private bool _enabled = true;
        private bool _isLocked;
        private int _matchCount;
        private string _matchText;
        private ImageSource _icon;
        private string _category;

        public string Rule
        {
            get { return _rule; }
            set { _rule = value; OnPropertyChanged("Rule"); }
        }

        public string Note
        {
            get { return _note; }
            set { _note = value; OnPropertyChanged("Note"); }
        }

        public bool Enabled
        {
            get { return _enabled; }
            set
            {
                if (_isLocked && !value) return;
                _enabled = value;
                OnPropertyChanged("Enabled");
                OnPropertyChanged("CanToggle");
            }
        }

        public bool IsLocked
        {
            get { return _isLocked; }
            set
            {
                _isLocked = value;
                OnPropertyChanged("IsLocked");
                OnPropertyChanged("CanToggle");
                OnPropertyChanged("CanDelete");
                OnPropertyChanged("LockBadge");
            }
        }

        public bool CanToggle { get { return !_isLocked; } }
        public bool CanDelete { get { return !_isLocked; } }
        public string LockBadge { get { return _isLocked ? Loc.T("LockKernel") : Loc.T("LockCustom"); } }

        public void NotifyLocalizedChanged()
        {
            OnPropertyChanged("LockBadge");
        }

        public int MatchCount
        {
            get { return _matchCount; }
            set { _matchCount = value; OnPropertyChanged("MatchCount"); }
        }

        public string MatchText
        {
            get { return _matchText; }
            set { _matchText = value; OnPropertyChanged("MatchText"); }
        }

        public ImageSource Icon
        {
            get { return _icon; }
            set { _icon = value; OnPropertyChanged("Icon"); }
        }

        public string Category
        {
            get { return _category; }
            set { _category = value; OnPropertyChanged("Category"); }
        }

        public RuleEntry()
        {
            _rule = "";
            _note = "";
            _enabled = true;
            _matchText = Loc.T("MatchNotRunning");
            _category = "";
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name)
        {
            PropertyChangedEventHandler h = PropertyChanged;
            if (h != null) h(this, new PropertyChangedEventArgs(name));
        }
    }

    public class ResidentAppEntry : INotifyPropertyChanged
    {
        private string _name;
        private string _proc;
        private string _path;
        private string _args;
        private bool _isUwp;
        private bool _enabled = true;
        private string _statusText = "";
        private ImageSource _icon;

        public string Name
        {
            get { return _name; }
            set { _name = value; OnPropertyChanged("Name"); }
        }
        public string Proc
        {
            get { return _proc; }
            set { _proc = value; OnPropertyChanged("Proc"); }
        }
        public string Path
        {
            get { return _path; }
            set { _path = value; OnPropertyChanged("Path"); }
        }
        public string Args
        {
            get { return _args; }
            set { _args = value; OnPropertyChanged("Args"); }
        }
        public bool IsUwp
        {
            get { return _isUwp; }
            set { _isUwp = value; OnPropertyChanged("IsUwp"); }
        }
        public bool Enabled
        {
            get { return _enabled; }
            set { _enabled = value; OnPropertyChanged("Enabled"); }
        }
        public string StatusText
        {
            get { return _statusText; }
            set { _statusText = value; OnPropertyChanged("StatusText"); }
        }
        public ImageSource Icon
        {
            get { return _icon; }
            set { _icon = value; OnPropertyChanged("Icon"); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name)
        {
            PropertyChangedEventHandler h = PropertyChanged;
            if (h != null) h(this, new PropertyChangedEventArgs(name));
        }
    }

    public class RuleMatcher
    {
        private class CompiledRule
        {
            public RuleEntry Entry;
            public string Pattern;
        }

        private readonly List<CompiledRule> _compiled = new List<CompiledRule>();

        public RuleMatcher(IEnumerable<RuleEntry> rules)
        {
            if (rules == null) return;
            foreach (RuleEntry r in rules)
            {
                if (r == null || !r.Enabled || string.IsNullOrWhiteSpace(r.Rule)) continue;
                string cleaned = NormalizeProcName(r.Rule);
                if (!string.IsNullOrEmpty(cleaned))
                {
                    _compiled.Add(new CompiledRule { Entry = r, Pattern = cleaned });
                }
            }
        }

        public static string NormalizeProcName(string name)
        {
            if (string.IsNullOrEmpty(name)) return "";
            string n = name.Trim();
            if (n.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
            {
                n = n.Substring(0, n.Length - 4).Trim();
            }
            return n;
        }

        /// <summary>
        /// 零内存分配的通配符匹配（支持 * 与 ?，忽略大小写），替代 RegexOptions.Compiled 以彻底消除动态 IL 内存泄漏。
        /// Zero-allocation iterative wildcard matcher (* and ?, case-insensitive).
        /// </summary>
        public static bool WildcardMatch(string text, string pattern)
        {
            if (string.IsNullOrEmpty(pattern)) return false;
            if (text == null) return false;

            int ti = 0, pi = 0;
            int starIdx = -1, matchIdx = 0;
            int tLen = text.Length, pLen = pattern.Length;

            while (ti < tLen)
            {
                if (pi < pLen && (pattern[pi] == '?' || char.ToLowerInvariant(pattern[pi]) == char.ToLowerInvariant(text[ti])))
                {
                    ti++;
                    pi++;
                }
                else if (pi < pLen && pattern[pi] == '*')
                {
                    starIdx = pi;
                    matchIdx = ti;
                    pi++;
                }
                else if (starIdx != -1)
                {
                    pi = starIdx + 1;
                    matchIdx++;
                    ti = matchIdx;
                }
                else
                {
                    return false;
                }
            }

            while (pi < pLen && pattern[pi] == '*') pi++;
            return pi == pLen;
        }

        public static bool IsSingleRuleMatch(string procName, string rulePattern)
        {
            string n = NormalizeProcName(procName);
            string p = NormalizeProcName(rulePattern);
            return WildcardMatch(n, p);
        }

        public bool IsMatch(string procName)
        {
            if (string.IsNullOrEmpty(procName)) return false;
            string n = NormalizeProcName(procName);
            for (int i = 0; i < _compiled.Count; i++)
            {
                if (WildcardMatch(n, _compiled[i].Pattern)) return true;
            }
            return false;
        }

        public List<RuleEntry> GetMatchingRules(string procName)
        {
            List<RuleEntry> res = new List<RuleEntry>();
            if (string.IsNullOrEmpty(procName)) return res;
            string n = NormalizeProcName(procName);
            for (int i = 0; i < _compiled.Count; i++)
            {
                if (WildcardMatch(n, _compiled[i].Pattern)) res.Add(_compiled[i].Entry);
            }
            return res;
        }
    }

    public static class RuleFileHelper
    {
        public static List<RuleEntry> ParseRuleText(string content, Dictionary<string, string> defaultNotes, string fallbackNote)
        {
            List<RuleEntry> list = new List<RuleEntry>();
            HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (string.IsNullOrEmpty(content)) return list;

            string[] lines = content.Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string rawLine in lines)
            {
                string line = rawLine.Trim();
                if (string.IsNullOrEmpty(line)) continue;

                bool enabled = true;
                if (line.StartsWith("# [DISABLED]", StringComparison.OrdinalIgnoreCase))
                {
                    enabled = false;
                    line = line.Substring("# [DISABLED]".Length).Trim();
                }
                else if (line.StartsWith("#") || line.StartsWith("//") || line.StartsWith(";"))
                {
                    continue;
                }

                string rulePart = line;
                string notePart = "";

                int hashIdx = line.IndexOf('#');
                if (hashIdx >= 0)
                {
                    rulePart = line.Substring(0, hashIdx).Trim();
                    notePart = line.Substring(hashIdx + 1).Trim();
                }
                else
                {
                    int slashIdx = line.IndexOf("//");
                    if (slashIdx >= 0)
                    {
                        rulePart = line.Substring(0, slashIdx).Trim();
                        notePart = line.Substring(slashIdx + 2).Trim();
                    }
                }

                if (rulePart.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
                {
                    rulePart = rulePart.Substring(0, rulePart.Length - 4).Trim();
                }

                if (!string.IsNullOrEmpty(rulePart) && !seen.Contains(rulePart))
                {
                    seen.Add(rulePart);
                    if (defaultNotes != null && (string.IsNullOrEmpty(notePart) || notePart == fallbackNote))
                    {
                        string defNote;
                        if (defaultNotes.TryGetValue(rulePart, out defNote))
                            notePart = defNote;
                        else if (defaultNotes.TryGetValue(rulePart + "*", out defNote))
                            notePart = defNote;
                    }
                    list.Add(new RuleEntry
                    {
                        Rule = rulePart,
                        Note = string.IsNullOrEmpty(notePart) ? fallbackNote : notePart,
                        Enabled = enabled
                    });
                }
            }
            return list;
        }

        public static Dictionary<string, string> ExtractNotesFromTemplate(string template)
        {
            Dictionary<string, string> notes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (string.IsNullOrEmpty(template)) return notes;
            string[] lines = template.Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string raw in lines)
            {
                string line = raw.Trim();
                if (string.IsNullOrEmpty(line) || line.StartsWith("#")) continue;
                int idx = line.IndexOf('#');
                if (idx > 0)
                {
                    string r = line.Substring(0, idx).Trim();
                    string n = line.Substring(idx + 1).Trim();
                    if (!string.IsNullOrEmpty(r) && !string.IsNullOrEmpty(n))
                    {
                        notes[r] = n;
                    }
                }
            }
            return notes;
        }

        public static void SaveRuleList(string filePath, string headerTitle, string headerDesc, IEnumerable<RuleEntry> rules)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("# ====================================================================");
                sb.AppendLine("# " + headerTitle);
                sb.AppendLine("# " + headerDesc);
                sb.AppendLine("# ====================================================================");
                sb.AppendLine();
                foreach (RuleEntry r in rules)
                {
                    if (r == null || string.IsNullOrWhiteSpace(r.Rule) || r.IsLocked) continue;
                    string prefix = r.Enabled ? "" : "# [DISABLED] ";
                    if (!string.IsNullOrEmpty(r.Note))
                    {
                        sb.AppendLine(string.Format("{0}{1,-24} # {2}", prefix, r.Rule.Trim(), r.Note.Trim()));
                    }
                    else
                    {
                        sb.AppendLine(prefix + r.Rule.Trim());
                    }
                }
                File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
            }
            catch { }
        }
    }

    public static class WhitelistService
    {
        // 内核级防蓝屏锁（仅极少数杀掉必然蓝屏/黑屏的系统底座与 cleaner 自身）
        public static readonly Dictionary<string, string> KernelLockedProcesses = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "system", "Windows 内核系统进程（内核锁）" },
            { "idle", "系统空闲进程（内核锁）" },
            { "registry", "系统注册表核心进程（内核锁）" },
            { "smss", "会话管理器子系统（内核锁）" },
            { "csrss", "客户端/服务器运行时子系统（内核锁）" },
            { "wininit", "Windows 启动初始化程序（内核锁）" },
            { "winlogon", "Windows 登录管理器（内核锁）" },
            { "services", "服务控制管理器（内核锁）" },
            { "lsass", "本地安全认证子系统（内核锁）" },
            { "dwm", "桌面窗口管理器 DWM（内核锁）" },
            { AppInfo.Name, AppInfo.Name + " self-protection" }
        };

        // 可自定义系统核心保护默认模板（所有条目皆可启停、编辑、新增、删除）
        public static readonly string DefaultSystemProtectTemplate =
@"# ====================================================================
# 系统核心保护规则 (可完全自定义，支持通配符 *)
# 启用中的规则在「一键清理」和「深度清理」中均会被跳过保护
# ====================================================================
explorer                 # Windows 桌面壳与任务栏
svchost                  # Windows 系统服务宿主
fontdrvhost              # 系统字体驱动宿主
sihost                   # Shell 基础设施宿主
taskhostw                # Windows 任务宿主进程
RuntimeBroker            # UWP 权限代理进程
dllhost                  # COM 代理宿主
smartscreen              # Windows Defender SmartScreen
SearchHost               # 系统搜索宿主
SearchApp                # 系统搜索界面
StartMenuExperienceHost  # Windows 开始菜单
ShellExperienceHost      # Windows 外壳体验宿主
ShellHost                # 系统外壳宿主
ApplicationFrameHost     # UWP 应用窗口框架
SystemSettings           # Windows 系统设置
SystemSettingsBroker     # 系统设置代理
DataExchangeHost         # 数据交换宿主
UserOOBEBroker           # 系统初始化代理
rundll32                 # 系统 DLL 运行宿主
ctfmon                   # 输入法语言栏框架
ChsIME                   # 微软拼音输入法
TextInputHost            # Windows 文本输入体验
TabTip                   # 触摸键盘与手写面板
cmd                      # 命令提示符
powershell               # Windows PowerShell
pwsh                     # PowerShell 7+
conhost                  # 控制台窗口宿主
csc                      # C# 编译器
taskmgr                  # 任务管理器
wpcmon                   # 家长控制监控
unsecapp                 # WMI 异步接收器
backgroundTaskHost       # 后台任务宿主
LockApp                  # Windows 锁屏界面
SecurityHealthSystray    # Windows 安全中心托盘
SecurityHealthService    # Windows 安全中心服务
MsMpEng                  # Defender 反恶意软件引擎
NisSrv                   # Defender 网络检查服务
nvcontainer              # NVIDIA 驱动容器服务
NVDisplay.Container      # NVIDIA 显示驱动容器
nvsphelper64             # NVIDIA 辅助进程
NVIDIA Overlay           # NVIDIA 叠加层与录屏
NVIDIA Share             # NVIDIA 共享录屏组件
audiodg                  # Windows 音频设备图形隔离
WmiPrvSE                 # WMI 提供程序宿主
spoolsv                  # 打印后台处理程序
wlanext                  # 无线网络扩展框架
";

        // 深度纯净清理保留名单默认模板（可完全自定义，支持通配符 *）
        public static readonly string DefaultDeepKeepTemplate =
@"# ====================================================================
# 深度清理保留清单 (深度清理/关机前仅保留此处启用的进程与系统核心)
# 支持通配符 *，可自由增删改与启停
# ====================================================================
nvcontainer*             # NVIDIA 驱动容器
NVDisplay.Container*     # NVIDIA 显示容器
nvsphelper64*            # NVIDIA 驱动辅助
NVIDIA Overlay*          # NVIDIA 叠加层
ctfmon*                  # 输入法框架
ChsIME*                  # 微软输入法
TextInputHost*           # 系统文本输入
TabTip*                  # 输入法面板
wetype*                  # 微信输入法
Sogou*                   # 搜狗输入法
";

        public static readonly string DefaultTemplate =
@"# ====================================================================
# 软件清理白名单 (在此名单中的软件将绝对不会被一键清理工具关闭)
# ====================================================================
# 以下为通用示例，请按自己的需要增删
wetype*                  # 微信输入法
Sogou*                   # 搜狗输入法
PowerToys*               # PowerToys 全套组件
Microsoft.CmdPal*        # 命令面板
Everything*              # Everything 文件搜索
OneDrive*                # OneDrive 同步
msedgewebview2*          # WebView2 运行时（许多应用依赖）
Widget*                  # Windows 小组件
PhoneExperience*         # 手机连接
CrossDevice*             # 跨设备服务
";

        public static string GetFilePath()
        {
            return AppInfo.DataPath(AppInfo.WhitelistFileName);
        }

        public static string GetDeepKeepFilePath()
        {
            return AppInfo.DataPath(AppInfo.DeepKeepFileName);
        }

        public static string GetSystemProtectFilePath()
        {
            return AppInfo.DataPath(AppInfo.SystemProtectFileName);
        }

        public static bool IsKernelLocked(string procName)
        {
            if (string.IsNullOrEmpty(procName)) return false;
            string n = procName;
            if (n.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) n = n.Substring(0, n.Length - 4);
            if (KernelLockedProcesses.ContainsKey(n)) return true;
            // 过渡期兼容：不误杀改名前的旧版进程
            foreach (string legacy in Legacy.ProcessNames)
                if (n.Equals(legacy, StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

        public static List<RuleEntry> Load()
        {
            Dictionary<string, string> notes = RuleFileHelper.ExtractNotesFromTemplate(DefaultTemplate);
            string path = GetFilePath();
            string fallback = Loc.T("FallbackWhiteNote");
            if (!File.Exists(path))
            {
                try { File.WriteAllText(path, DefaultTemplate, Encoding.UTF8); } catch { }
                return RuleFileHelper.ParseRuleText(DefaultTemplate, notes, fallback);
            }
            try
            {
                string text = File.ReadAllText(path, Encoding.UTF8);
                return RuleFileHelper.ParseRuleText(text, notes, fallback);
            }
            catch
            {
                return RuleFileHelper.ParseRuleText(DefaultTemplate, notes, fallback);
            }
        }

        public static void Save(IEnumerable<RuleEntry> rules)
        {
            RuleFileHelper.SaveRuleList(
                GetFilePath(),
                "软件清理白名单 (在此名单中的软件将不会被一键清理工具关闭)",
                UiText.WhitelistFileFooter,
                rules);
        }

        public static List<RuleEntry> LoadDeepKeep()
        {
            Dictionary<string, string> notes = RuleFileHelper.ExtractNotesFromTemplate(DefaultDeepKeepTemplate);
            string path = GetDeepKeepFilePath();
            string fallback = Loc.T("FallbackDeepNote");
            if (!File.Exists(path))
            {
                try { File.WriteAllText(path, DefaultDeepKeepTemplate, Encoding.UTF8); } catch { }
                return RuleFileHelper.ParseRuleText(DefaultDeepKeepTemplate, notes, fallback);
            }
            try
            {
                string text = File.ReadAllText(path, Encoding.UTF8);
                return RuleFileHelper.ParseRuleText(text, notes, fallback);
            }
            catch
            {
                return RuleFileHelper.ParseRuleText(DefaultDeepKeepTemplate, notes, fallback);
            }
        }

        public static void SaveDeepKeep(IEnumerable<RuleEntry> rules)
        {
            RuleFileHelper.SaveRuleList(
                GetDeepKeepFilePath(),
                "深度清理保留清单 (深度清理/关机前仅保留此处启用的进程与系统核心)",
                "支持通配符 *，可自由增删改与启停",
                rules);
        }

        public static List<RuleEntry> LoadSystemProtected(bool includeKernelLocked)
        {
            Dictionary<string, string> notes = RuleFileHelper.ExtractNotesFromTemplate(DefaultSystemProtectTemplate);
            string path = GetSystemProtectFilePath();
            List<RuleEntry> customRules;
            string fallback = Loc.T("FallbackSysNote");
            if (!File.Exists(path))
            {
                try { File.WriteAllText(path, DefaultSystemProtectTemplate, Encoding.UTF8); } catch { }
                customRules = RuleFileHelper.ParseRuleText(DefaultSystemProtectTemplate, notes, fallback);
            }
            else
            {
                try
                {
                    string text = File.ReadAllText(path, Encoding.UTF8);
                    customRules = RuleFileHelper.ParseRuleText(text, notes, fallback);
                }
                catch
                {
                    customRules = RuleFileHelper.ParseRuleText(DefaultSystemProtectTemplate, notes, fallback);
                }
            }

            List<RuleEntry> result = new List<RuleEntry>();
            // 可自定义的系统保护规则优先置顶，方便直接开关与编辑
            foreach (RuleEntry r in customRules)
            {
                if (IsKernelLocked(r.Rule)) continue;
                r.IsLocked = false;
                r.Category = Loc.T("CatCustomSys");
                result.Add(r);
            }
            // 内核级防蓝屏锁沉底分组展示
            if (includeKernelLocked)
            {
                foreach (KeyValuePair<string, string> kv in KernelLockedProcesses)
                {
                    result.Add(new RuleEntry
                    {
                        Rule = kv.Key,
                        Note = Loc.GetKernelLockedNote(kv.Key),
                        Enabled = true,
                        IsLocked = true,
                        Category = Loc.T("CatKernelSys")
                    });
                }
            }
            return result;
        }

        public static void SaveSystemProtected(IEnumerable<RuleEntry> rules)
        {
            RuleFileHelper.SaveRuleList(
                GetSystemProtectFilePath(),
                "系统核心保护规则 (可完全自定义，支持通配符 *)",
                "启用中的规则在「一键清理」和「深度清理」中均会被跳过保护（内核防蓝屏进程另由底座强制锁定）",
                rules);
        }

        public static List<RuleEntry> ParseText(string content)
        {
            Dictionary<string, string> notes = RuleFileHelper.ExtractNotesFromTemplate(DefaultTemplate);
            return RuleFileHelper.ParseRuleText(content, notes, Loc.T("FallbackWhiteNote"));
        }
    }

    public static class ResidentRestoreService
    {
        public static string GetFilePath()
        {
            return AppInfo.DataPath(AppInfo.ResidentListFileName);
        }

        public static List<ResidentAppEntry> GetDefaults()
        {
            return new List<ResidentAppEntry>
            {
                // 默认为空：常驻软件因人而异，请在界面中添加，或参考 examples/常驻恢复清单.example.txt
            };
        }

        public static List<ResidentAppEntry> Load()
        {
            string path = GetFilePath();
            if (!File.Exists(path))
            {
                List<ResidentAppEntry> defs = GetDefaults();
                Save(defs);
                return defs;
            }
            List<ResidentAppEntry> list = new List<ResidentAppEntry>();
            try
            {
                string[] lines = File.ReadAllLines(path, Encoding.UTF8);
                foreach (string raw in lines)
                {
                    string line = raw.Trim();
                    if (string.IsNullOrEmpty(line) || line.StartsWith("#")) continue;
                    string[] parts = line.Split('\t');
                    if (parts.Length < 4) continue;
                    list.Add(new ResidentAppEntry
                    {
                        Enabled = parts[0].Equals("1") || parts[0].Equals("true", StringComparison.OrdinalIgnoreCase),
                        Name = parts[1],
                        Proc = parts[2],
                        Path = parts[3],
                        Args = parts.Length > 4 ? parts[4] : "",
                        IsUwp = parts.Length > 5 ? (parts[5].Equals("1") || parts[5].Equals("true", StringComparison.OrdinalIgnoreCase)) : parts[3].StartsWith("shell:", StringComparison.OrdinalIgnoreCase)
                    });
                }
                if (list.Count == 0) return GetDefaults();
            }
            catch
            {
                return GetDefaults();
            }
            return list;
        }

        public static void Save(IEnumerable<ResidentAppEntry> items)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("# 常驻软件恢复清单 (制表符分隔: 启用\t名称\t进程名\t路径\t启动参数\t是否UWP)");
                foreach (ResidentAppEntry a in items)
                {
                    if (a == null || string.IsNullOrWhiteSpace(a.Path)) continue;
                    sb.AppendLine(string.Format("{0}\t{1}\t{2}\t{3}\t{4}\t{5}",
                        a.Enabled ? "1" : "0",
                        (a.Name ?? "").Replace("\t", " "),
                        (a.Proc ?? "").Replace("\t", " "),
                        (a.Path ?? "").Replace("\t", " "),
                        (a.Args ?? "").Replace("\t", " "),
                        a.IsUwp ? "1" : "0"));
                }
                File.WriteAllText(GetFilePath(), sb.ToString(), Encoding.UTF8);
            }
            catch { }
        }
    }

    public class AppSettings
    {
        public const string AutoStartRegKey = AppInfo.AutoStartValueName;
        public const string DesktopMenuRegKey = AppInfo.DesktopMenuRegKey;

        // 基础显示与系统行为
        public string Theme; // "System", "Dark", "Light"
        public string Language; // "System", "zh", "en"
        public bool GroupByName;
        public bool CloseToTray;
        public bool AutoStart;

        // 1. 一键清理自定义策略
        public string OneClickKillMode;       // "GracefulFirst" or "ForceImmediate"
        public int OneClickGracefulWaitMs;    // 500 - 5000
        public bool OneClickCloseFolders;     // 是否关闭资源管理器窗口
        public bool OneClickConfirm;          // 清理前是否二次确认
        public bool HotkeyEnabled;            // 是否注册全局热键
        public string HotkeyPreset;           // "Ctrl+Alt+Shift+F12", "Ctrl+Alt+F12", "Ctrl+Shift+F12", "Alt+Shift+Q"

        // 2. 深度清理自定义策略
        public bool DeepUseCustomKeepList;    // true=仅保留深度保留名单+系统保护; false=同白名单+系统保护
        public string DeepKillMode;           // "ForceImmediate" or "GracefulFirst"
        public bool DeepCloseFolders;         // 深度清理是否关文件夹
        public bool DeepConfirm;              // 点击深度清理按钮时是弹电源/确认面板还是直接执行

        // 3. 关机与重启自定义策略
        public string ShutdownPreAction;      // "DeepClean", "OneClickClean", "FoldersOnly", "None"
        public int ShutdownCountdownSec;      // 0, 3, 5, 10
        public bool ShutdownForceFlag;        // shutdown /f
        public int ShutdownWaitAfterCleanMs;  // 清理完成后等待系统落盘毫秒数
        public string DefaultPowerAction;     // "Shutdown" or "Reboot"

        // 4. 常驻恢复延迟策略
        public int ResidentLaunchDelayMs;     // 0, 300, 800, 1500

        public AppSettings()
        {
            Theme = "System";
            Language = "System";
            GroupByName = true;
            CloseToTray = true;
            AutoStart = false;

            OneClickKillMode = "GracefulFirst";
            OneClickGracefulWaitMs = 1200;
            OneClickCloseFolders = true;
            OneClickConfirm = false;
            HotkeyEnabled = true;
            HotkeyPreset = "Ctrl+Alt+Shift+F12";

            DeepUseCustomKeepList = true;
            DeepKillMode = "ForceImmediate";
            DeepCloseFolders = true;
            DeepConfirm = true;

            ShutdownPreAction = "DeepClean";
            ShutdownCountdownSec = 3;
            ShutdownForceFlag = true;
            ShutdownWaitAfterCleanMs = 450;
            DefaultPowerAction = "Shutdown";
            ResidentLaunchDelayMs = 300;
        }

        public bool IsDark
        {
            get
            {
                if (string.Equals(Theme, "System", StringComparison.OrdinalIgnoreCase) || string.IsNullOrEmpty(Theme))
                {
                    return ThemeManager.IsSystemDark();
                }
                return !string.Equals(Theme, "Light", StringComparison.OrdinalIgnoreCase);
            }
        }

        public void GetHotkeyCodes(out uint modifiers, out uint vk)
        {
            string p = HotkeyPreset ?? "Ctrl+Alt+Shift+F12";
            if (p.Equals("Ctrl+Alt+F12", StringComparison.OrdinalIgnoreCase))
            {
                modifiers = 0x0002 | 0x0001; // Ctrl+Alt
                vk = 0x7B; // F12
            }
            else if (p.Equals("Ctrl+Shift+F12", StringComparison.OrdinalIgnoreCase))
            {
                modifiers = 0x0002 | 0x0004; // Ctrl+Shift
                vk = 0x7B; // F12
            }
            else if (p.Equals("Ctrl+Alt+End", StringComparison.OrdinalIgnoreCase))
            {
                modifiers = 0x0002 | 0x0001; // Ctrl+Alt
                vk = 0x23; // End
            }
            else if (p.Equals("Alt+Shift+Q", StringComparison.OrdinalIgnoreCase))
            {
                modifiers = 0x0001 | 0x0004; // Alt+Shift
                vk = 0x51; // Q
            }
            else
            {
                modifiers = 0x0002 | 0x0001 | 0x0004; // Ctrl+Alt+Shift
                vk = 0x7B; // F12
            }
        }

        public static bool IsAutoStartEnabled()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(AppInfo.RunKeyPath, false))
                {
                    if (key != null) return key.GetValue(AutoStartRegKey) != null;
                }
            }
            catch { }
            return false;
        }

        public static void SetAutoStart(bool enable)
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(AppInfo.RunKeyPath, true))
                {
                    if (key != null)
                    {
                        if (enable)
                        {
                            string exePath = AppInfo.DataPath(AppInfo.ExeFileName);
                            if (!File.Exists(exePath))
                            {
                                try { exePath = Process.GetCurrentProcess().MainModule.FileName; } catch { }
                            }
                            key.SetValue(AutoStartRegKey, string.Format("\"{0}\" --autostart", exePath), RegistryValueKind.String);
                        }
                        else
                        {
                            key.DeleteValue(AutoStartRegKey, false);
                        }
                        // 一次性迁移：用户在新版中切换自启时，清掉改名前旧版写入的自启项，避免开机启动两份
                        key.DeleteValue(Legacy.AutoStartValueName, false);
                    }
                }
            }
            catch { }
        }

        public static bool IsDesktopMenuEnabled()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(DesktopMenuRegKey, false))
                {
                    return key != null;
                }
            }
            catch { }
            return false;
        }

        public static void SetDesktopMenu(bool enable)
        {
            try
            {
                if (enable)
                {
                    string exePath = AppInfo.DataPath(AppInfo.ExeFileName);
                    if (!File.Exists(exePath))
                    {
                        try { exePath = Process.GetCurrentProcess().MainModule.FileName; } catch { }
                    }
                    using (RegistryKey key = Registry.CurrentUser.CreateSubKey(DesktopMenuRegKey))
                    {
                        if (key != null)
                        {
                            key.SetValue("MUIVerb", Loc.T("DesktopMenuVerb"), RegistryValueKind.String);
                            key.SetValue("Icon", string.Format("\"{0}\",0", exePath), RegistryValueKind.String);
                            using (RegistryKey cmdKey = key.CreateSubKey("command"))
                            {
                                if (cmdKey != null) cmdKey.SetValue("", string.Format("\"{0}\" --deepclean", exePath), RegistryValueKind.String);
                            }
                        }
                    }
                }
                else
                {
                    Registry.CurrentUser.DeleteSubKeyTree(DesktopMenuRegKey, false);
                }
                // 一次性迁移：用户在新版中切换桌面右键菜单时，移除旧版留下的菜单项，避免出现两个「深度清理」
                Registry.CurrentUser.DeleteSubKeyTree(Legacy.DesktopMenuRegKey, false);
            }
            catch { }
        }

        private static string GetPath()
        {
            return AppInfo.DataPath(AppInfo.ConfigFileName);
        }

        public static AppSettings Load()
        {
            AppSettings s = new AppSettings();
            Legacy.MigrateConfigFile();
            string path = GetPath();
            if (!File.Exists(path)) return s;
            try
            {
                string[] lines = File.ReadAllLines(path, Encoding.UTF8);
                for (int i = 0; i < lines.Length; i++)
                {
                    string line = lines[i].Trim();
                    if (string.IsNullOrEmpty(line) || line.StartsWith("#")) continue;
                    int eq = line.IndexOf('=');
                    if (eq <= 0) continue;
                    string k = line.Substring(0, eq).Trim();
                    string v = line.Substring(eq + 1).Trim();
                    int intVal;

                    if (k.Equals("Theme", StringComparison.OrdinalIgnoreCase)) s.Theme = v;
                    else if (k.Equals("Language", StringComparison.OrdinalIgnoreCase)) s.Language = v;
                    else if (k.Equals("GroupByName", StringComparison.OrdinalIgnoreCase)) s.GroupByName = v.Equals("true", StringComparison.OrdinalIgnoreCase);
                    else if (k.Equals("CloseToTray", StringComparison.OrdinalIgnoreCase)) s.CloseToTray = v.Equals("true", StringComparison.OrdinalIgnoreCase);
                    else if (k.Equals("AutoStart", StringComparison.OrdinalIgnoreCase)) s.AutoStart = v.Equals("true", StringComparison.OrdinalIgnoreCase);
                    else if (k.Equals("OneClickKillMode", StringComparison.OrdinalIgnoreCase)) s.OneClickKillMode = v;
                    else if (k.Equals("OneClickGracefulWaitMs", StringComparison.OrdinalIgnoreCase) && int.TryParse(v, out intVal)) s.OneClickGracefulWaitMs = Math.Max(200, Math.Min(10000, intVal));
                    else if (k.Equals("OneClickCloseFolders", StringComparison.OrdinalIgnoreCase)) s.OneClickCloseFolders = v.Equals("true", StringComparison.OrdinalIgnoreCase);
                    else if (k.Equals("OneClickConfirm", StringComparison.OrdinalIgnoreCase)) s.OneClickConfirm = v.Equals("true", StringComparison.OrdinalIgnoreCase);
                    else if (k.Equals("HotkeyEnabled", StringComparison.OrdinalIgnoreCase)) s.HotkeyEnabled = v.Equals("true", StringComparison.OrdinalIgnoreCase);
                    else if (k.Equals("HotkeyPreset", StringComparison.OrdinalIgnoreCase)) s.HotkeyPreset = v;
                    else if (k.Equals("DeepUseCustomKeepList", StringComparison.OrdinalIgnoreCase)) s.DeepUseCustomKeepList = v.Equals("true", StringComparison.OrdinalIgnoreCase);
                    else if (k.Equals("DeepKillMode", StringComparison.OrdinalIgnoreCase)) s.DeepKillMode = v;
                    else if (k.Equals("DeepCloseFolders", StringComparison.OrdinalIgnoreCase)) s.DeepCloseFolders = v.Equals("true", StringComparison.OrdinalIgnoreCase);
                    else if (k.Equals("DeepConfirm", StringComparison.OrdinalIgnoreCase)) s.DeepConfirm = v.Equals("true", StringComparison.OrdinalIgnoreCase);
                    else if (k.Equals("ShutdownPreAction", StringComparison.OrdinalIgnoreCase)) s.ShutdownPreAction = v;
                    else if (k.Equals("ShutdownCountdownSec", StringComparison.OrdinalIgnoreCase) && int.TryParse(v, out intVal)) s.ShutdownCountdownSec = Math.Max(0, Math.Min(30, intVal));
                    else if (k.Equals("ShutdownForceFlag", StringComparison.OrdinalIgnoreCase)) s.ShutdownForceFlag = v.Equals("true", StringComparison.OrdinalIgnoreCase);
                    else if (k.Equals("ShutdownWaitAfterCleanMs", StringComparison.OrdinalIgnoreCase) && int.TryParse(v, out intVal)) s.ShutdownWaitAfterCleanMs = Math.Max(0, Math.Min(5000, intVal));
                    else if (k.Equals("DefaultPowerAction", StringComparison.OrdinalIgnoreCase)) s.DefaultPowerAction = v;
                    else if (k.Equals("ResidentLaunchDelayMs", StringComparison.OrdinalIgnoreCase) && int.TryParse(v, out intVal)) s.ResidentLaunchDelayMs = Math.Max(0, Math.Min(10000, intVal));
                }
            }
            catch { }
            return s;
        }

        public void Save()
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("Theme=" + Theme);
                sb.AppendLine("Language=" + (string.IsNullOrEmpty(Language) ? "System" : Language));
                sb.AppendLine("GroupByName=" + (GroupByName ? "true" : "false"));
                sb.AppendLine("CloseToTray=" + (CloseToTray ? "true" : "false"));
                sb.AppendLine("AutoStart=" + (AutoStart ? "true" : "false"));
                sb.AppendLine("OneClickKillMode=" + OneClickKillMode);
                sb.AppendLine("OneClickGracefulWaitMs=" + OneClickGracefulWaitMs);
                sb.AppendLine("OneClickCloseFolders=" + (OneClickCloseFolders ? "true" : "false"));
                sb.AppendLine("OneClickConfirm=" + (OneClickConfirm ? "true" : "false"));
                sb.AppendLine("HotkeyEnabled=" + (HotkeyEnabled ? "true" : "false"));
                sb.AppendLine("HotkeyPreset=" + HotkeyPreset);
                sb.AppendLine("DeepUseCustomKeepList=" + (DeepUseCustomKeepList ? "true" : "false"));
                sb.AppendLine("DeepKillMode=" + DeepKillMode);
                sb.AppendLine("DeepCloseFolders=" + (DeepCloseFolders ? "true" : "false"));
                sb.AppendLine("DeepConfirm=" + (DeepConfirm ? "true" : "false"));
                sb.AppendLine("ShutdownPreAction=" + ShutdownPreAction);
                sb.AppendLine("ShutdownCountdownSec=" + ShutdownCountdownSec);
                sb.AppendLine("ShutdownForceFlag=" + (ShutdownForceFlag ? "true" : "false"));
                sb.AppendLine("ShutdownWaitAfterCleanMs=" + ShutdownWaitAfterCleanMs);
                sb.AppendLine("DefaultPowerAction=" + DefaultPowerAction);
                sb.AppendLine("ResidentLaunchDelayMs=" + ResidentLaunchDelayMs);
                File.WriteAllText(GetPath(), sb.ToString(), Encoding.UTF8);
            }
            catch { }
        }
    }
}
