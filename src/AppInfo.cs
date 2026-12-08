using System;
using System.IO;
using System.Reflection;

[assembly: AssemblyTitle("cleaner")]
[assembly: AssemblyProduct("cleaner")]
[assembly: AssemblyDescription("cleaner - a Windows task manager that can restore your resident apps")]
[assembly: AssemblyVersion("2.0.0.0")]
[assembly: AssemblyFileVersion("2.0.0.0")]

namespace Cleaner
{
    /// <summary>
    /// 程序身份与文件名的唯一出处。改名 / 本地化时只需改这里。
    /// Single source of truth for the app identity and on-disk file names.
    /// </summary>
    public static class AppInfo
    {
        public const string Name = "cleaner";
        public const string ExeFileName = Name + ".exe";

        // 进程间通信 / 单实例
        public const string SingletonMutexName = @"Local\cleaner_Singleton";
        public const string MsgShowExisting = "cleaner_ShowExisting";
        public const string MsgDeepClean = "cleaner_DeepClean";
        public const string MsgOneKeyClean = "cleaner_OneKeyClean";

        // 注册表（HKCU）
        public const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
        public const string AutoStartValueName = "cleaner";
        public const string DesktopMenuRegKey = @"Software\Classes\DesktopBackground\Shell\cleanerDeep";

        // 程序自身文件
        public const string ConfigFileName = "cleaner.ini";
        public const string ErrorLogFileName = "cleaner-error.log";

        // 用户数据名单（文件名与程序名无关，保持不变以兼容现有用户数据；见 README）
        public const string WhitelistFileName = "白名单.txt";
        public const string DeepKeepFileName = "深度保留名单.txt";
        public const string SystemProtectFileName = "系统保护名单.txt";
        public const string ResidentListFileName = "常驻恢复清单.txt";

        public static string DataPath(string fileName)
        {
            return Path.Combine(App.BaseDir, fileName);
        }
    }

    /// <summary>
    /// 界面上与程序名相关的文字。后续英文界面会话可在此处扩展为完整的资源表。
    /// UI strings that mention the app; intended as the seed of a full string table for localization.
    /// </summary>
    public static class UiText
    {
        public const string WindowTitle = AppInfo.Name;
        public static string TrayBalloonTitle { get { return Loc.T("TrayBalloonTitle"); } }
        public static string TrayBalloonText { get { return Loc.T("TrayBalloonText"); } }
        public static string TrayMenuExit { get { return Loc.T("TrayExit"); } }
        public static string SelfProtectNote { get { return Loc.T("SelfProtectNote"); } }
        public static string WhitelistFileFooter { get { return Loc.T("WhitelistFileFooter"); } }

        public static string TrayTooltip(string hotkey)
        {
            return AppInfo.Name + " (" + hotkey + ")";
        }
    }

    /// <summary>
    /// 旧版本（改名前）留下的名字，仅用于一次性迁移与过渡期兼容。
    /// Names used by versions before the rename to "cleaner". Only for one-time migration / coexistence.
    /// </summary>
    internal static class Legacy
    {
        // 旧 exe 进程名：新版不应误杀仍在运行的旧版
        public static readonly string[] ProcessNames = { "进程与软件清理管家", "AppCleanerGUI" };

        // 旧配置文件名（清理管家配置.ini）
        public const string ConfigFileName = "清理管家配置.ini";

        // 旧注册表项
        public const string AutoStartValueName = "CleanMaster_Elvis";
        public const string DesktopMenuRegKey = @"Software\Classes\DesktopBackground\Shell\CleanMasterDeep";

        /// <summary>
        /// 首次运行新版时：若 cleaner.ini 不存在而旧配置存在，则复制一份（不删除旧文件，旧版仍可继续使用）。
        /// </summary>
        public static void MigrateConfigFile()
        {
            try
            {
                string newPath = AppInfo.DataPath(AppInfo.ConfigFileName);
                string oldPath = AppInfo.DataPath(ConfigFileName);
                if (!File.Exists(newPath) && File.Exists(oldPath)) File.Copy(oldPath, newPath, false);
            }
            catch { }
        }
    }
}
