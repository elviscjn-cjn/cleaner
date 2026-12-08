using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Markup;

namespace Cleaner
{
    public static class App
    {
        public static readonly string BaseDir = AppDomain.CurrentDomain.BaseDirectory;

        public static object LoadXaml(string resourceName)
        {
            Assembly asm = Assembly.GetExecutingAssembly();
            using (Stream s = asm.GetManifestResourceStream(resourceName))
            {
                if (s == null) throw new InvalidOperationException(Loc.F("ErrXamlNotFoundFmt", resourceName));
                return XamlReader.Load(s);
            }
        }

        private static void ShowStandaloneNotification(string title, string text)
        {
            try
            {
                using (System.Windows.Forms.NotifyIcon ni = new System.Windows.Forms.NotifyIcon())
                {
                    ni.Icon = Fmt.LoadTrayIcon();
                    ni.Visible = true;
                    ni.ShowBalloonTip(2800, title, text, System.Windows.Forms.ToolTipIcon.Info);
                    DateTime end = DateTime.Now.AddMilliseconds(2200);
                    while (DateTime.Now < end)
                    {
                        System.Windows.Forms.Application.DoEvents();
                        Thread.Sleep(50);
                    }
                    ni.Visible = false;
                }
            }
            catch { }
        }

        [STAThread]
        public static void Main(string[] args)
        {
            try
            {
                bool isDeepCleanArg = args != null && args.Any(a =>
                    a.Equals("--deepclean", StringComparison.OrdinalIgnoreCase) ||
                    a.Equals("-deepclean", StringComparison.OrdinalIgnoreCase) ||
                    a.Equals("-deep", StringComparison.OrdinalIgnoreCase) ||
                    a.Equals("--deep", StringComparison.OrdinalIgnoreCase));

                bool isQuickCleanArg = args != null && args.Any(a =>
                    a.Equals("-s", StringComparison.OrdinalIgnoreCase) ||
                    a.Equals("-silent", StringComparison.OrdinalIgnoreCase) ||
                    a.Equals("-clean", StringComparison.OrdinalIgnoreCase) ||
                    a.Equals("--clean", StringComparison.OrdinalIgnoreCase));

                MainController.WM_SHOW_EXISTING = NativeMethods.RegisterWindowMessage(AppInfo.MsgShowExisting);
                MainController.WM_DEEP_CLEAN = NativeMethods.RegisterWindowMessage(AppInfo.MsgDeepClean);
                MainController.WM_ONEKEY_CLEAN = NativeMethods.RegisterWindowMessage(AppInfo.MsgOneKeyClean);

                if (isDeepCleanArg || isQuickCleanArg)
                {
                    bool createdNew;
                    using (Mutex m = new Mutex(true, AppInfo.SingletonMutexName, out createdNew))
                    {
                        if (!createdNew)
                        {
                            uint targetMsg = isDeepCleanArg ? MainController.WM_DEEP_CLEAN : MainController.WM_ONEKEY_CLEAN;
                            NativeMethods.PostMessage(NativeMethods.HWND_BROADCAST, targetMsg, IntPtr.Zero, IntPtr.Zero);
                            return;
                        }
                    }

                    AppSettings st = AppSettings.Load();
                    Loc.Apply(st.Language);
                    if (isDeepCleanArg ? st.DeepCloseFolders : st.OneClickCloseFolders) CleanerEngine.CloseFolderWindows();
                    CleanResult res = CleanerEngine.CleanWithCustomPolicy(
                        WhitelistService.Load(),
                        WhitelistService.LoadDeepKeep(),
                        WhitelistService.LoadSystemProtected(true),
                        st,
                        isDeepCleanArg);

                    string title = isDeepCleanArg ? Loc.T("BalloonDeepDone") : Loc.T("BalloonOneClickDone");
                    string text = Loc.F("StandaloneCleanTextFmt", res.KilledApps, res.KilledProcesses, Fmt.Bytes(res.FreedBytes));
                    ShowStandaloneNotification(title, text);
                    return;
                }

                string snapshotPath = null;
                string snapshotPage = null;
                string themeOverride = null;
                string langOverride = null;
                bool isAutoStart = false;
                bool isDemoMode = false;

                if (args != null)
                {
                    for (int i = 0; i < args.Length; i++)
                    {
                        if (args[i].Equals("--snapshot", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length) snapshotPath = args[++i];
                        else if (args[i].Equals("--page", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length) snapshotPage = args[++i];
                        else if (args[i].Equals("--theme", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length) themeOverride = args[++i];
                        else if (args[i].Equals("--lang", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length) langOverride = args[++i];
                        else if (args[i].Equals("--autostart", StringComparison.OrdinalIgnoreCase) || args[i].Equals("--tray", StringComparison.OrdinalIgnoreCase)) isAutoStart = true;
                        else if (args[i].Equals("--demo", StringComparison.OrdinalIgnoreCase)) isDemoMode = true;
                    }
                }

                Mutex singleMutex = null;
                if (string.IsNullOrEmpty(snapshotPath))
                {
                    bool createdNew;
                    singleMutex = new Mutex(true, AppInfo.SingletonMutexName, out createdNew);
                    if (!createdNew)
                    {
                        NativeMethods.PostMessage(NativeMethods.HWND_BROADCAST, MainController.WM_SHOW_EXISTING, IntPtr.Zero, IntPtr.Zero);
                        return;
                    }
                }

                Application app = new Application();
                AppSettings settings = isDemoMode ? new AppSettings() : AppSettings.Load();
                if (!string.IsNullOrEmpty(themeOverride)) settings.Theme = themeOverride;
                if (!string.IsNullOrEmpty(langOverride)) settings.Language = langOverride;

                ThemeManager.Apply(settings.IsDark);
                Loc.Apply(settings.Language);
                app.Resources.MergedDictionaries.Add((ResourceDictionary)LoadXaml("Styles.xaml"));
                app.ShutdownMode = ShutdownMode.OnExplicitShutdown;

                MainController controller = new MainController(settings, snapshotPath, snapshotPage, isAutoStart, isDemoMode);
                app.SessionEnding += delegate { controller.ForceExitForSystemShutdown(); };

                if (isAutoStart) app.Run();
                else app.Run(controller.Win);

                if (singleMutex != null) { try { singleMutex.ReleaseMutex(); } catch { } }
            }
            catch (Exception ex)
            {
                try { File.WriteAllText(AppInfo.DataPath(AppInfo.ErrorLogFileName), ex.ToString(), Encoding.UTF8); } catch { }
                MessageBox.Show(Loc.F("ErrStartupFmt", ex.Message), Loc.T("ErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
