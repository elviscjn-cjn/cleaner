using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;

namespace Cleaner
{
    public class CleanResult
    {
        public int KilledApps;
        public int KilledProcesses;
        public long FreedBytes;
    }

    public class RestoreReport
    {
        public int LaunchedCount;
        public int AlreadyRunningCount;
        public List<string> FailedDetails = new List<string>();
    }

    public static class CleanerEngine
    {
        public static bool KillPid(int pid)
        {
            try
            {
                using (Process p = Process.GetProcessById(pid))
                {
                    if (p.HasExited) return true;
                    p.Kill();
                    return true;
                }
            }
            catch (ArgumentException) { return true; }
            catch
            {
                try
                {
                    using (Process tk = new Process())
                    {
                        tk.StartInfo.FileName = "taskkill.exe";
                        tk.StartInfo.Arguments = string.Format("/F /PID {0}", pid);
                        tk.StartInfo.CreateNoWindow = true;
                        tk.StartInfo.UseShellExecute = false;
                        tk.Start();
                        tk.WaitForExit(800);
                        if (tk.ExitCode == 0) return true;
                    }
                }
                catch { }
                try
                {
                    using (Process tk = new Process())
                    {
                        tk.StartInfo.FileName = "taskkill.exe";
                        tk.StartInfo.Arguments = string.Format("/F /T /PID {0}", pid);
                        tk.StartInfo.CreateNoWindow = true;
                        tk.StartInfo.UseShellExecute = false;
                        tk.Start();
                        tk.WaitForExit(1000);
                        return tk.ExitCode == 0;
                    }
                }
                catch { }
            }
            return false;
        }

        public static int CloseFolderWindows()
        {
            int count = 0;
            try
            {
                IntPtr hwnd = IntPtr.Zero;
                while ((hwnd = NativeMethods.FindWindowEx(IntPtr.Zero, hwnd, "CabinetWClass", null)) != IntPtr.Zero)
                {
                    NativeMethods.PostMessage(hwnd, NativeMethods.WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
                    count++;
                }
            }
            catch { }
            try
            {
                Type shellType = Type.GetTypeFromProgID("Shell.Application");
                if (shellType != null)
                {
                    dynamic shell = Activator.CreateInstance(shellType);
                    dynamic windows = shell.Windows();
                    int c = windows.Count;
                    for (int i = c - 1; i >= 0; i--)
                    {
                        try
                        {
                            dynamic w = windows.Item(i);
                            if (w != null)
                            {
                                string fullName = w.FullName;
                                if (fullName != null && fullName.EndsWith("explorer.exe", StringComparison.OrdinalIgnoreCase))
                                {
                                    w.Quit();
                                    count++;
                                }
                            }
                        }
                        catch { }
                    }
                }
            }
            catch { }
            return count;
        }

        public static CleanResult CleanWithCustomPolicy(
            List<RuleEntry> whiteRules,
            List<RuleEntry> deepKeepRules,
            List<RuleEntry> sysProtectRules,
            AppSettings settings,
            bool isDeepClean)
        {
            RuleMatcher sysMatcher = new RuleMatcher(sysProtectRules);
            RuleMatcher keepMatcher = (isDeepClean && settings.DeepUseCustomKeepList)
                ? new RuleMatcher(deepKeepRules)
                : new RuleMatcher(whiteRules);

            bool gracefulFirst = isDeepClean
                ? string.Equals(settings.DeepKillMode, "GracefulFirst", StringComparison.OrdinalIgnoreCase)
                : string.Equals(settings.OneClickKillMode, "GracefulFirst", StringComparison.OrdinalIgnoreCase);

            int waitMs = Math.Max(200, settings.OneClickGracefulWaitMs);
            int currentSession = 0;
            int selfPid = 0;
            using (Process self = Process.GetCurrentProcess())
            {
                currentSession = self.SessionId;
                selfPid = self.Id;
            }

            List<Tuple<int, string, long>> targets = new List<Tuple<int, string, long>>();
            Process[] allProcs = Process.GetProcesses();
            for (int i = 0; i < allProcs.Length; i++)
            {
                Process p = allProcs[i];
                try
                {
                    if (p.Id == selfPid || p.Id <= 4) continue;
                    if (p.SessionId != currentSession) continue;

                    string name = p.ProcessName;
                    if (WhitelistService.IsKernelLocked(name) || sysMatcher.IsMatch(name)) continue;
                    if (keepMatcher.IsMatch(name)) continue;

                    long mem = 0;
                    try { mem = p.WorkingSet64; } catch { }
                    targets.Add(Tuple.Create(p.Id, name, mem));

                    if (gracefulFirst)
                    {
                        try { p.CloseMainWindow(); } catch { }
                    }
                }
                catch { }
                finally
                {
                    try { p.Dispose(); } catch { }
                }
            }

            if (gracefulFirst && targets.Count > 0)
            {
                Stopwatch sw = Stopwatch.StartNew();
                while (sw.ElapsedMilliseconds < waitMs)
                {
                    bool anyAlive = false;
                    for (int i = 0; i < targets.Count; i++)
                    {
                        try
                        {
                            using (Process p = Process.GetProcessById(targets[i].Item1))
                            {
                                if (!p.HasExited) { anyAlive = true; break; }
                            }
                        }
                        catch { }
                    }
                    if (!anyAlive) break;
                    Thread.Sleep(80);
                }
            }

            HashSet<string> killedAppNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            int killedProcs = 0;
            long freed = 0;

            for (int i = 0; i < targets.Count; i++)
            {
                int pid = targets[i].Item1;
                string name = targets[i].Item2;
                long mem = targets[i].Item3;

                bool alreadyGone = false;
                try
                {
                    using (Process p = Process.GetProcessById(pid))
                    {
                        alreadyGone = p.HasExited;
                    }
                }
                catch (ArgumentException) { alreadyGone = true; }
                catch { }

                if (alreadyGone || KillPid(pid))
                {
                    killedAppNames.Add(name);
                    killedProcs++;
                    freed += mem;
                }
            }

            return new CleanResult
            {
                KilledApps = killedAppNames.Count,
                KilledProcesses = killedProcs,
                FreedBytes = freed
            };
        }

        /// <summary>
        /// 按列表顺序恢复常驻软件，支持错峰延迟启动并收集失败明细。
        /// </summary>
        public static RestoreReport RestoreResidentApps(List<ResidentAppEntry> apps, int launchDelayMs)
        {
            RestoreReport report = new RestoreReport();
            if (apps == null) return report;

            bool firstLaunched = false;
            for (int i = 0; i < apps.Count; i++)
            {
                ResidentAppEntry app = apps[i];
                if (app == null || !app.Enabled || string.IsNullOrWhiteSpace(app.Path)) continue;

                string label = string.IsNullOrWhiteSpace(app.Name) ? app.Proc : app.Name;

                bool running = false;
                try
                {
                    if (!string.IsNullOrWhiteSpace(app.Proc))
                    {
                        Process[] existing = Process.GetProcessesByName(app.Proc);
                        try
                        {
                            if (existing != null && existing.Length > 0) running = true;
                        }
                        finally
                        {
                            if (existing != null)
                            {
                                for (int k = 0; k < existing.Length; k++)
                                {
                                    try { existing[k].Dispose(); } catch { }
                                }
                            }
                        }
                    }
                }
                catch { }

                if (running)
                {
                    report.AlreadyRunningCount++;
                    continue;
                }

                if (firstLaunched && launchDelayMs > 0)
                {
                    Thread.Sleep(launchDelayMs);
                }

                try
                {
                    if (app.IsUwp || app.Path.StartsWith("shell:", StringComparison.OrdinalIgnoreCase))
                    {
                        using (Process p = Process.Start(new ProcessStartInfo
                        {
                            FileName = "explorer.exe",
                            Arguments = app.Path,
                            UseShellExecute = true
                        })) { }
                        report.LaunchedCount++;
                        firstLaunched = true;
                    }
                    else if (File.Exists(app.Path))
                    {
                        using (Process p = Process.Start(new ProcessStartInfo
                        {
                            FileName = app.Path,
                            Arguments = app.Args ?? "",
                            WorkingDirectory = System.IO.Path.GetDirectoryName(app.Path),
                            UseShellExecute = true
                        })) { }
                        report.LaunchedCount++;
                        firstLaunched = true;
                    }
                    else
                    {
                        report.FailedDetails.Add(string.Format("• {0}: {1} ({2})", label, Loc.T("RestoreFailNotFound"), app.Path));
                    }
                }
                catch (Exception ex)
                {
                    report.FailedDetails.Add(string.Format("• {0}: {1}", label, ex.Message));
                }
            }
            return report;
        }
    }
}
