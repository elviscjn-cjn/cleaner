using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Cleaner
{
    internal static class NativeMethods
    {
        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        public static extern IntPtr FindWindowEx(IntPtr parentHandle, IntPtr childAfter, string className, string windowTitle);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool PostMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        public static extern uint RegisterWindowMessage(string lpString);

        [DllImport("user32.dll")]
        public static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool DestroyIcon(IntPtr hIcon);

        [DllImport("dwmapi.dll")]
        public static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        [DllImport("dwmapi.dll")]
        public static extern int DwmExtendFrameIntoClientArea(IntPtr hWnd, ref MARGINS pMarInset);

        [DllImport("gdi32.dll")]
        public static extern bool DeleteObject(IntPtr hObject);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool SetProcessWorkingSetSize(IntPtr proc, IntPtr min, IntPtr max);

        [StructLayout(LayoutKind.Sequential)]
        public struct MARGINS
        {
            public int cxLeftWidth;
            public int cxRightWidth;
            public int cyTopHeight;
            public int cyBottomHeight;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct POINT
        {
            public int X;
            public int Y;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        public class MONITORINFO
        {
            public int cbSize = Marshal.SizeOf(typeof(MONITORINFO));
            public RECT rcMonitor = new RECT();
            public RECT rcWork = new RECT();
            public int dwFlags = 0;
        }

        [DllImport("user32.dll")]
        public static extern bool GetCursorPos(out POINT lpPoint);

        [DllImport("user32.dll")]
        public static extern IntPtr MonitorFromPoint(POINT pt, uint dwFlags);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern bool GetMonitorInfo(IntPtr hMonitor, [In, Out] MONITORINFO lpmi);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern IntPtr OpenProcess(uint processAccess, bool bInheritHandle, int processId);

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        public static extern bool QueryFullProcessImageName(IntPtr hProcess, int dwFlags, StringBuilder lpExeName, ref int lpdwSize);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool CloseHandle(IntPtr hObject);

        public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

        [DllImport("user32.dll")]
        public static extern int GetWindowTextLength(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        public const uint PROCESS_QUERY_LIMITED_INFORMATION = 0x1000;
        public const uint WM_CLOSE = 0x0010;
        public const int WM_HOTKEY = 0x0312;
        public const int WM_SETTINGCHANGE = 0x001A;
        public const int WM_THEMECHANGED = 0x031A;
        public static readonly IntPtr HWND_BROADCAST = new IntPtr(0xffff);

        public static string TryGetExePath(int pid)
        {
            IntPtr h = IntPtr.Zero;
            try
            {
                h = OpenProcess(PROCESS_QUERY_LIMITED_INFORMATION, false, pid);
                if (h == IntPtr.Zero) return "";
                StringBuilder sb = new StringBuilder(512);
                int cap = sb.Capacity;
                if (QueryFullProcessImageName(h, 0, sb, ref cap))
                {
                    return sb.ToString();
                }
            }
            catch { }
            finally
            {
                if (h != IntPtr.Zero) CloseHandle(h);
            }
            return "";
        }

        public static Dictionary<int, string> GetTopWindowTitles()
        {
            Dictionary<int, string> map = new Dictionary<int, string>();
            try
            {
                EnumWindows(delegate(IntPtr hWnd, IntPtr lParam)
                {
                    if (!IsWindowVisible(hWnd)) return true;
                    int len = GetWindowTextLength(hWnd);
                    if (len <= 0) return true;
                    StringBuilder sb = new StringBuilder(len + 1);
                    GetWindowText(hWnd, sb, sb.Capacity);
                    string title = sb.ToString().Trim();
                    if (string.IsNullOrEmpty(title)) return true;

                    uint pid;
                    GetWindowThreadProcessId(hWnd, out pid);
                    int ipid = (int)pid;
                    if (ipid > 0 && !map.ContainsKey(ipid))
                    {
                        map[ipid] = title;
                    }
                    return true;
                }, IntPtr.Zero);
            }
            catch { }
            return map;
        }

        /// <summary>
        /// 窗口隐入托盘或内存优化时轻度修剪工作集，降低常驻物理内存占用。
        /// </summary>
        public static void TrimWorkingSet()
        {
            try
            {
                GC.Collect(GC.MaxGeneration, GCCollectionMode.Optimized, false);
                using (Process self = Process.GetCurrentProcess())
                {
                    SetProcessWorkingSetSize(self.Handle, new IntPtr(-1), new IntPtr(-1));
                }
            }
            catch { }
        }
    }

    public static class Fmt
    {
        public static string Bytes(long bytes)
        {
            if (bytes < 0) bytes = 0;
            if (bytes >= 1024L * 1024L * 1024L) return string.Format("{0:F2} GB", bytes / (1024.0 * 1024.0 * 1024.0));
            if (bytes >= 1024L * 1024L) return string.Format("{0:F1} MB", bytes / (1024.0 * 1024.0));
            return string.Format("{0:F0} KB", bytes / 1024.0);
        }

        public static BitmapSource LoadEmbeddedLogoSource(int decodePixelWidth)
        {
            try
            {
                Assembly asm = Assembly.GetExecutingAssembly();
                using (Stream s = asm.GetManifestResourceStream("app_logo.png"))
                {
                    if (s != null)
                    {
                        BitmapImage bi = new BitmapImage();
                        bi.BeginInit();
                        bi.CacheOption = BitmapCacheOption.OnLoad;
                        if (decodePixelWidth > 0) bi.DecodePixelWidth = decodePixelWidth;
                        bi.StreamSource = s;
                        bi.EndInit();
                        bi.Freeze();
                        return bi;
                    }
                }
            }
            catch { }
            return null;
        }

        public static System.Drawing.Icon LoadTrayIcon()
        {
            try
            {
                Assembly asm = Assembly.GetExecutingAssembly();
                using (Stream s = asm.GetManifestResourceStream("app_logo.png"))
                {
                    if (s != null)
                    {
                        using (System.Drawing.Bitmap src = new System.Drawing.Bitmap(s))
                        using (System.Drawing.Bitmap small = new System.Drawing.Bitmap(32, 32, System.Drawing.Imaging.PixelFormat.Format32bppArgb))
                        {
                            using (System.Drawing.Graphics g = System.Drawing.Graphics.FromImage(small))
                            {
                                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                                g.DrawImage(src, 0, 0, 32, 32);
                            }
                            IntPtr hIcon = small.GetHicon();
                            try
                            {
                                using (System.Drawing.Icon temp = System.Drawing.Icon.FromHandle(hIcon))
                                {
                                    return (System.Drawing.Icon)temp.Clone();
                                }
                            }
                            finally
                            {
                                NativeMethods.DestroyIcon(hIcon);
                            }
                        }
                    }
                }
            }
            catch { }
            return System.Drawing.SystemIcons.Shield;
        }
    }

    public class AppRow
    {
        public string Key { get; set; }
        public string Name { get; set; }
        public List<int> Pids { get; set; }
        public int FirstPid { get; set; }
        public int Count { get; set; }
        public double CpuPercent { get; set; }
        public long MemoryBytes { get; set; }
        public double MemoryBarWidth { get; set; }
        public string Title { get; set; }
        public string ExePath { get; set; }
        public string Kind { get; set; } // "Kill", "White", "System"
        public int KindOrder { get; set; }
        public string StatusText { get; set; }
        public ImageSource Icon { get; set; }

        public string CountBadge { get { return Count > 1 ? string.Format("×{0}", Count) : ""; } }
        public string PidText { get { return Count > 1 ? string.Format("{0} ({1})", FirstPid, Count) : FirstPid.ToString(); } }
        public string CpuText { get { return CpuPercent < 0.05 ? "0.0%" : string.Format("{0:F1}%", CpuPercent); } }
        public string DisplayMemory { get { return Fmt.Bytes(MemoryBytes); } }

        public string SearchBlob
        {
            get
            {
                return string.Format("{0} {1} {2} {3} {4}",
                    Name ?? "", Title ?? "", FirstPid, ExePath ?? "", StatusText ?? "").ToLowerInvariant();
            }
        }
    }

    public class ScanSnapshot
    {
        public List<AppRow> Rows;
        public Dictionary<string, int> NameCounts;
        public int TotalApps;
        public int TotalProcesses;
        public int KillableApps;
        public int KillableProcesses;
        public long KillableMemory;
    }

    public static class Scanner
    {
        private const int MaxIconCacheSize = 96;
        private static readonly Dictionary<string, ImageSource> _iconCache = new Dictionary<string, ImageSource>(StringComparer.OrdinalIgnoreCase);
        private static readonly object _iconLock = new object();

        // 轻量级 CPU 采样状态（仅保留上一次 PID -> TotalProcessorTime 毫秒值，无 WMI/PerformanceCounter 开销）
        private static Dictionary<int, double> _prevCpuMs = new Dictionary<int, double>();
        private static long _prevCpuTick = 0;

        private class RawProc
        {
            public int Pid;
            public string Name;
            public long Memory;
            public double CpuPercent;
            public string Title;
            public string Path;
        }

        private static readonly Dictionary<string, string> KnownRuleLogoPaths = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "explorer", @"C:\Windows\explorer.exe" },
            { "cmd", @"C:\Windows\System32\cmd.exe" },
            { "powershell", @"C:\Windows\System32\WindowsPowerShell\v1.0\powershell.exe" },
            { "taskmgr", @"C:\Windows\System32\Taskmgr.exe" }
        };

        public static void TrimIconCache()
        {
            lock (_iconLock)
            {
                if (_iconCache.Count > 48)
                {
                    _iconCache.Clear();
                }
            }
        }

        public static ImageSource GetIcon(string exeOrImgPath)
        {
            if (string.IsNullOrEmpty(exeOrImgPath)) return null;
            lock (_iconLock)
            {
                ImageSource cached;
                if (_iconCache.TryGetValue(exeOrImgPath, out cached)) return cached;
            }

            ImageSource img = null;
            try
            {
                if (File.Exists(exeOrImgPath))
                {
                    using (System.Drawing.Icon ico = System.Drawing.Icon.ExtractAssociatedIcon(exeOrImgPath))
                    {
                        if (ico != null)
                        {
                            using (System.Drawing.Bitmap bmp = ico.ToBitmap())
                            {
                                IntPtr hBmp = bmp.GetHbitmap();
                                try
                                {
                                    BitmapSource bs = Imaging.CreateBitmapSourceFromHBitmap(
                                        hBmp, IntPtr.Zero, Int32Rect.Empty, BitmapSizeOptions.FromWidthAndHeight(24, 24));
                                    bs.Freeze();
                                    img = bs;
                                }
                                finally
                                {
                                    NativeMethods.DeleteObject(hBmp);
                                }
                            }
                        }
                    }
                }
            }
            catch { }

            lock (_iconLock)
            {
                if (_iconCache.Count >= MaxIconCacheSize) _iconCache.Clear();
                _iconCache[exeOrImgPath] = img;
            }
            return img;
        }

        private static ImageSource _fallbackGlyphIcon;
        public static ImageSource GetFallbackGlyphIcon()
        {
            if (_fallbackGlyphIcon != null) return _fallbackGlyphIcon;
            lock (_iconLock)
            {
                if (_fallbackGlyphIcon != null) return _fallbackGlyphIcon;
                _fallbackGlyphIcon = CreateBadgeIcon(System.Drawing.Color.FromArgb(46, 128, 148, 180), System.Drawing.Color.FromArgb(190, 148, 163, 184), null);
            }
            return _fallbackGlyphIcon;
        }

        private static ImageSource CreateBadgeIcon(System.Drawing.Color bgColor, System.Drawing.Color fgColor, string letter)
        {
            try
            {
                using (System.Drawing.Bitmap bmp = new System.Drawing.Bitmap(24, 24, System.Drawing.Imaging.PixelFormat.Format32bppArgb))
                using (System.Drawing.Graphics g = System.Drawing.Graphics.FromImage(bmp))
                {
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                    g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                    g.Clear(System.Drawing.Color.Transparent);
                    using (System.Drawing.SolidBrush bg = new System.Drawing.SolidBrush(bgColor))
                    using (System.Drawing.Drawing2D.GraphicsPath p = new System.Drawing.Drawing2D.GraphicsPath())
                    {
                        int r = 6;
                        p.AddArc(2, 2, r, r, 180, 90);
                        p.AddArc(22 - r, 2, r, r, 270, 90);
                        p.AddArc(22 - r, 22 - r, r, r, 0, 90);
                        p.AddArc(2, 22 - r, r, r, 90, 90);
                        p.CloseFigure();
                        g.FillPath(bg, p);
                        using (System.Drawing.Pen pen = new System.Drawing.Pen(System.Drawing.Color.FromArgb(95, fgColor.R, fgColor.G, fgColor.B), 1.1f))
                            g.DrawPath(pen, p);
                    }
                    if (!string.IsNullOrEmpty(letter))
                    {
                        using (System.Drawing.Font font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold))
                        using (System.Drawing.SolidBrush brush = new System.Drawing.SolidBrush(fgColor))
                        using (System.Drawing.StringFormat sf = new System.Drawing.StringFormat { Alignment = System.Drawing.StringAlignment.Center, LineAlignment = System.Drawing.StringAlignment.Center })
                        {
                            g.DrawString(letter, font, brush, new System.Drawing.RectangleF(2, 2.5f, 20, 20), sf);
                        }
                    }
                    else
                    {
                        using (System.Drawing.SolidBrush dot = new System.Drawing.SolidBrush(fgColor))
                        {
                            g.FillRectangle(dot, 7, 8, 10, 2);
                            g.FillRectangle(dot, 7, 12, 7, 2);
                            g.FillRectangle(dot, 7, 16, 4, 2);
                        }
                    }
                    IntPtr hBmp = bmp.GetHbitmap();
                    try
                    {
                        BitmapSource bs = Imaging.CreateBitmapSourceFromHBitmap(hBmp, IntPtr.Zero, Int32Rect.Empty, BitmapSizeOptions.FromWidthAndHeight(24, 24));
                        bs.Freeze();
                        return bs;
                    }
                    finally { NativeMethods.DeleteObject(hBmp); }
                }
            }
            catch { }
            return null;
        }

        private static List<ResidentAppEntry> _residentCache = new List<ResidentAppEntry>();
        private static DateTime _residentCacheStamp = DateTime.MinValue;

        private static List<ResidentAppEntry> GetResidentEntriesCached()
        {
            string path = ResidentRestoreService.GetFilePath();
            if (!File.Exists(path)) return new List<ResidentAppEntry>();
            DateTime stamp = File.GetLastWriteTimeUtc(path);
            lock (_iconLock)
            {
                if (stamp == _residentCacheStamp) return _residentCache;
            }
            List<ResidentAppEntry> list = ResidentRestoreService.Load();
            lock (_iconLock)
            {
                _residentCache = list;
                _residentCacheStamp = stamp;
            }
            return list;
        }

        public static ImageSource ResolveRuleIcon(string rule)
        {
            if (string.IsNullOrEmpty(rule)) return GetFallbackGlyphIcon();
            string clean = rule.Trim().TrimEnd('*');
            if (clean.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) clean = clean.Substring(0, clean.Length - 4);

            foreach (KeyValuePair<string, string> kv in KnownRuleLogoPaths)
            {
                if (clean.IndexOf(kv.Key, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    kv.Key.IndexOf(clean, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    ImageSource src = GetIcon(kv.Value);
                    if (src != null) return src;
                }
            }
            try
            {
                foreach (ResidentAppEntry e in GetResidentEntriesCached())
                {
                    if (e.IsUwp || string.IsNullOrEmpty(e.Path) || string.IsNullOrEmpty(e.Proc)) continue;
                    if (clean.IndexOf(e.Proc, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        e.Proc.IndexOf(clean, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        ImageSource src = GetIcon(e.Path);
                        if (src != null) return src;
                    }
                }
            }
            catch { }
            return GetFallbackGlyphIcon();
        }

        /// <summary>
        /// 构建全虚构示例进程快照（仅用于 --demo 截图模式，绝不包含任何真实进程、窗口标题或用户数据）。
        /// </summary>
        public static ScanSnapshot BuildDemoSnapshot()
        {
            bool en = Loc.IsEnglish;
            var specs = new[]
            {
                new { Name = "demo-browser",    Pid = 14280, Cnt = 14, MemMB = 1884.0, Cpu = 2.4, Kind = "Kill",   Title = en ? "Release Notes & Docs — Demo Browser" : "项目文档与发行说明 — Demo Browser",          R = 239, G = 68,  B = 68,  L = "B" },
                new { Name = "demo-editor",     Pid = 9640,  Cnt = 6,  MemMB = 968.5,  Cpu = 1.2, Kind = "White",  Title = en ? "cleaner-workspace — Demo Editor" : "cleaner 工作区 — Demo Editor",                 R = 59,  G = 130, B = 246, L = "E" },
                new { Name = "demo-studio",     Pid = 18312, Cnt = 4,  MemMB = 842.0,  Cpu = 3.1, Kind = "Kill",   Title = en ? "Timeline_Draft_04 — Demo Studio" : "剪辑草稿 04 — Demo Studio",                    R = 245, G = 158, B = 11,  L = "S" },
                new { Name = "example-chat",    Pid = 11520, Cnt = 5,  MemMB = 412.6,  Cpu = 0.4, Kind = "Kill",   Title = en ? "General Channel — Example Chat" : "通用频道 — Example Chat",                      R = 16,  G = 185, B = 129, L = "C" },
                new { Name = "demo-music",      Pid = 7420,  Cnt = 3,  MemMB = 264.2,  Cpu = 0.6, Kind = "White",  Title = en ? "Focus Playlist — Demo Music" : "专注歌单 — Demo Music",                           R = 34,  G = 197, B = 94,  L = "M" },
                new { Name = "demo-notes",      Pid = 16044, Cnt = 2,  MemMB = 198.4,  Cpu = 0.1, Kind = "Kill",   Title = en ? "Weekly Checklist — Demo Notes" : "本周清单 — Demo Notes",                         R = 168, G = 85,  B = 247, L = "N" },
                new { Name = "example-sync",    Pid = 6212,  Cnt = 3,  MemMB = 142.8,  Cpu = 0.2, Kind = "White",  Title = en ? "Cloud Sync · Up to date" : "云同步 · 已是最新",                                R = 14,  G = 165, B = 233, L = "Y" },
                new { Name = "example-service", Pid = 12896, Cnt = 4,  MemMB = 118.5,  Cpu = 0.3, Kind = "Kill",   Title = "",                                                                                R = 249, G = 115, B = 22,  L = "X" },
                new { Name = "demo-capture",    Pid = 5108,  Cnt = 2,  MemMB = 86.3,   Cpu = 0.0, Kind = "White",  Title = en ? "Tray Ready" : "托盘待命中",                                                      R = 20,  G = 184, B = 166, L = "P" },
                new { Name = "explorer",        Pid = 4120,  Cnt = 1,  MemMB = 156.4,  Cpu = 0.5, Kind = "System", Title = en ? "Desktop Shell" : "桌面外壳",                                                   R = 100, G = 116, B = 139, L = "W" },
                new { Name = "dwm",             Pid = 2248,  Cnt = 1,  MemMB = 134.2,  Cpu = 0.8, Kind = "System", Title = en ? "Desktop Window Manager" : "桌面窗口管理器",                                   R = 100, G = 116, B = 139, L = "D" },
                new { Name = "powershell",      Pid = 19804, Cnt = 2,  MemMB = 94.6,   Cpu = 0.1, Kind = "System", Title = "Windows PowerShell",                                                              R = 59,  G = 130, B = 246, L = ">" }
            };

            List<AppRow> rows = new List<AppRow>();
            Dictionary<string, int> counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            long maxBytes = (long)(specs[0].MemMB * 1024 * 1024);
            int totalProcs = 0;
            int killApps = 0;
            int killProcs = 0;
            long killMem = 0;

            for (int i = 0; i < specs.Length; i++)
            {
                var sp = specs[i];
                long bytes = (long)(sp.MemMB * 1024 * 1024);
                string statusText = sp.Kind == "System" ? Loc.T("StatusSystem") : (sp.Kind == "White" ? Loc.T("StatusWhite") : Loc.T("StatusKill"));
                int order = sp.Kind == "System" ? 3 : (sp.Kind == "White" ? 2 : 1);
                System.Drawing.Color fg = System.Drawing.Color.FromArgb(245, sp.R, sp.G, sp.B);
                System.Drawing.Color bg = System.Drawing.Color.FromArgb(42, sp.R, sp.G, sp.B);

                rows.Add(new AppRow
                {
                    Key = sp.Name.ToLowerInvariant(),
                    Name = sp.Name,
                    Pids = new List<int> { sp.Pid },
                    FirstPid = sp.Pid,
                    Count = sp.Cnt,
                    CpuPercent = sp.Cpu,
                    MemoryBytes = bytes,
                    MemoryBarWidth = Math.Max(4.0, Math.Min(92.0, ((double)bytes / maxBytes) * 92.0)),
                    Title = sp.Title,
                    ExePath = "",
                    Kind = sp.Kind,
                    KindOrder = order,
                    StatusText = statusText,
                    Icon = CreateBadgeIcon(bg, fg, sp.L)
                });
                counts[sp.Name] = sp.Cnt;
                totalProcs += sp.Cnt;
                if (sp.Kind == "Kill")
                {
                    killApps++;
                    killProcs += sp.Cnt;
                    killMem += bytes;
                }
            }

            rows = rows.OrderByDescending(x => x.MemoryBytes).ToList();

            return new ScanSnapshot
            {
                Rows = rows,
                NameCounts = counts,
                TotalApps = rows.Count,
                TotalProcesses = totalProcs,
                KillableApps = killApps,
                KillableProcesses = killProcs,
                KillableMemory = killMem
            };
        }

        public static ScanSnapshot Build(List<RuleEntry> whiteRules, List<RuleEntry> sysProtectRules, bool groupByName)
        {
            RuleMatcher whiteMatcher = new RuleMatcher(whiteRules);
            RuleMatcher sysMatcher = new RuleMatcher(sysProtectRules);
            Dictionary<int, string> titles = NativeMethods.GetTopWindowTitles();

            int currentSession = 0;
            int selfPid = 0;
            using (Process self = Process.GetCurrentProcess())
            {
                currentSession = self.SessionId;
                selfPid = self.Id;
            }

            long nowTick = Stopwatch.GetTimestamp();
            double elapsedMs = _prevCpuTick > 0 ? (nowTick - _prevCpuTick) * 1000.0 / Stopwatch.Frequency : 0;
            int cpuCores = Math.Max(1, Environment.ProcessorCount);
            Dictionary<int, double> nextCpuMs = new Dictionary<int, double>(128);

            List<RawProc> rawList = new List<RawProc>(128);
            Dictionary<string, int> nameCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            Process[] allProcs = Process.GetProcesses();
            for (int i = 0; i < allProcs.Length; i++)
            {
                Process p = allProcs[i];
                try
                {
                    if (p.Id == selfPid || p.Id <= 4) continue;
                    if (p.SessionId != currentSession) continue;

                    string name = p.ProcessName;
                    long mem = 0;
                    try { mem = p.WorkingSet64; } catch { }

                    double cpuPct = 0;
                    try
                    {
                        double totalMs = p.TotalProcessorTime.TotalMilliseconds;
                        nextCpuMs[p.Id] = totalMs;
                        double prevMs;
                        if (elapsedMs > 80 && _prevCpuMs.TryGetValue(p.Id, out prevMs))
                        {
                            double delta = totalMs - prevMs;
                            if (delta > 0) cpuPct = Math.Min(100.0, (delta / (elapsedMs * cpuCores)) * 100.0);
                        }
                    }
                    catch { }

                    string title = "";
                    if (!titles.TryGetValue(p.Id, out title))
                    {
                        try { title = p.MainWindowTitle; } catch { title = ""; }
                    }

                    string path = NativeMethods.TryGetExePath(p.Id);

                    rawList.Add(new RawProc
                    {
                        Pid = p.Id,
                        Name = name,
                        Memory = mem,
                        CpuPercent = cpuPct,
                        Title = title ?? "",
                        Path = path ?? ""
                    });

                    int prevCount;
                    if (nameCounts.TryGetValue(name, out prevCount)) nameCounts[name] = prevCount + 1;
                    else nameCounts[name] = 1;
                }
                catch { }
                finally
                {
                    try { p.Dispose(); } catch { }
                }
            }

            _prevCpuMs = nextCpuMs;
            _prevCpuTick = nowTick;

            List<AppRow> rows = new List<AppRow>(rawList.Count);
            if (groupByName)
            {
                var groups = rawList.GroupBy(x => x.Name, StringComparer.OrdinalIgnoreCase);
                foreach (var g in groups)
                {
                    List<RawProc> items = g.OrderByDescending(x => x.Memory).ToList();
                    string name = items[0].Name;
                    bool isSys = WhitelistService.IsKernelLocked(name) || sysMatcher.IsMatch(name);
                    bool isWhite = !isSys && whiteMatcher.IsMatch(name);

                    string kind = isSys ? "System" : (isWhite ? "White" : "Kill");
                    int kindOrder = isSys ? 3 : (isWhite ? 2 : 1);
                    string statusText = isSys ? Loc.T("StatusSystem") : (isWhite ? Loc.T("StatusWhite") : Loc.T("StatusKill"));

                    string bestTitle = "";
                    string bestPath = "";
                    long sumMem = 0;
                    double sumCpu = 0;
                    List<int> pids = new List<int>(items.Count);

                    for (int i = 0; i < items.Count; i++)
                    {
                        RawProc rp = items[i];
                        pids.Add(rp.Pid);
                        sumMem += rp.Memory;
                        sumCpu += rp.CpuPercent;
                        if (string.IsNullOrEmpty(bestTitle) && !string.IsNullOrEmpty(rp.Title)) bestTitle = rp.Title;
                        if (string.IsNullOrEmpty(bestPath) && !string.IsNullOrEmpty(rp.Path)) bestPath = rp.Path;
                    }

                    rows.Add(new AppRow
                    {
                        Key = name.ToLowerInvariant(),
                        Name = name,
                        Pids = pids,
                        FirstPid = pids[0],
                        Count = pids.Count,
                        CpuPercent = Math.Min(100.0, sumCpu),
                        MemoryBytes = sumMem,
                        Title = bestTitle,
                        ExePath = bestPath,
                        Kind = kind,
                        KindOrder = kindOrder,
                        StatusText = statusText
                    });
                }
            }
            else
            {
                for (int i = 0; i < rawList.Count; i++)
                {
                    RawProc rp = rawList[i];
                    bool isSys = WhitelistService.IsKernelLocked(rp.Name) || sysMatcher.IsMatch(rp.Name);
                    bool isWhite = !isSys && whiteMatcher.IsMatch(rp.Name);

                    string kind = isSys ? "System" : (isWhite ? "White" : "Kill");
                    int kindOrder = isSys ? 3 : (isWhite ? 2 : 1);
                    string statusText = isSys ? Loc.T("StatusSystem") : (isWhite ? Loc.T("StatusWhite") : Loc.T("StatusKill"));

                    rows.Add(new AppRow
                    {
                        Key = rp.Name.ToLowerInvariant() + "|" + rp.Pid.ToString(),
                        Name = rp.Name,
                        Pids = new List<int> { rp.Pid },
                        FirstPid = rp.Pid,
                        Count = 1,
                        CpuPercent = rp.CpuPercent,
                        MemoryBytes = rp.Memory,
                        Title = rp.Title,
                        ExePath = rp.Path,
                        Kind = kind,
                        KindOrder = kindOrder,
                        StatusText = statusText
                    });
                }
            }

            rows = rows.OrderByDescending(x => x.MemoryBytes).ToList();

            long maxMem = rows.Count > 0 ? Math.Max(rows[0].MemoryBytes, 64L * 1024L * 1024L) : 1024L * 1024L * 1024L;
            ImageSource fallbackIcon = GetFallbackGlyphIcon();
            for (int i = 0; i < rows.Count; i++)
            {
                double ratio = (double)rows[i].MemoryBytes / (double)maxMem;
                rows[i].MemoryBarWidth = Math.Max(4.0, Math.Min(92.0, ratio * 92.0));
                // 轻量化按需提取：仅对前 40 个高内存进程或带可见窗口的进程提取 EXE 图标，其余复用冻结的共享图标
                if (i < 40 || !string.IsNullOrEmpty(rows[i].Title))
                {
                    rows[i].Icon = GetIcon(rows[i].ExePath) ?? fallbackIcon;
                }
                else
                {
                    rows[i].Icon = fallbackIcon;
                }
            }

            HashSet<string> killAppNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            int killProcs = 0;
            long killMem = 0;
            for (int i = 0; i < rawList.Count; i++)
            {
                RawProc rp = rawList[i];
                bool isSys = WhitelistService.IsKernelLocked(rp.Name) || sysMatcher.IsMatch(rp.Name);
                if (!isSys && !whiteMatcher.IsMatch(rp.Name))
                {
                    killAppNames.Add(rp.Name);
                    killProcs++;
                    killMem += rp.Memory;
                }
            }

            return new ScanSnapshot
            {
                Rows = rows,
                NameCounts = nameCounts,
                TotalApps = nameCounts.Count,
                TotalProcesses = rawList.Count,
                KillableApps = killAppNames.Count,
                KillableProcesses = killProcs,
                KillableMemory = killMem
            };
        }
    }
}
