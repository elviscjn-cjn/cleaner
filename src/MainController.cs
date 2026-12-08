using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Microsoft.Win32;

namespace Cleaner
{
    public partial class MainController
    {
        public Window Win;
        public AppSettings Settings { get { return _settings; } }

        private AppSettings _settings;
        private string _snapshotPath;
        private string _snapshotPage;
        private bool _isAutoStart;
        private bool _isDemoMode;
        private bool _isExiting;
        private bool _isRefreshing;
        private bool _isCleaning;
        private bool _initializingUi = true;
        private IntPtr _hwnd = IntPtr.Zero;

        private const int HOTKEY_ID = 0x5112;
        public static uint WM_SHOW_EXISTING;
        public static uint WM_DEEP_CLEAN;
        public static uint WM_ONEKEY_CLEAN;

        private int _lastTotalApps;
        private int _lastKillableApps;
        private long _lastKillableMem;
        private bool _didStartupTrim;
        private DispatcherTimer _autoRefreshTimer;
        private DispatcherTimer _rollRunningTimer;
        private DispatcherTimer _rollKillTimer;
        private DispatcherTimer _rollMemTimer;
        private Action _toastActionCallback;

        private List<RuleEntry> _whiteRules = new List<RuleEntry>();
        private List<RuleEntry> _deepKeepRules = new List<RuleEntry>();
        private List<RuleEntry> _sysProtectRules = new List<RuleEntry>();
        private List<ResidentAppEntry> _residentApps = new List<ResidentAppEntry>();
        private List<AppRow> _rows = new List<AppRow>();
        private Dictionary<string, int> _nameCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        private ObservableCollection<AppRow> _appCollection = new ObservableCollection<AppRow>();
        private ObservableCollection<RuleEntry> _whiteCollection = new ObservableCollection<RuleEntry>();
        private ObservableCollection<RuleEntry> _deepKeepCollection = new ObservableCollection<RuleEntry>();
        private ObservableCollection<RuleEntry> _sysProtectCollection = new ObservableCollection<RuleEntry>();
        private ObservableCollection<ResidentAppEntry> _residentCollection = new ObservableCollection<ResidentAppEntry>();

        private ICollectionView _appView;
        private ICollectionView _whiteView;
        private ICollectionView _deepKeepView;
        private ICollectionView _sysProtectView;
        private ICollectionView _residentView;

        private string _activeFilter = "All";
        private string _searchQuery = "";
        private string _currentPage = "running";

        private System.Windows.Forms.NotifyIcon _trayIcon;
        private TrayMenuWindow _trayMenuWin;
        private DispatcherTimer _toastTimer;

        // 控件引用
        private Grid RootGrid;
        private Image ImgLogo, ThemeCrossfadeOverlay;
        private RadioButton NavRunning, NavStrategy, NavWhite, NavSysProtect;
        private TextBlock TxtNavRunningCount, TxtNavWhiteCount, TxtNavSysCount, TxtBtnKillableCount, TxtSidebarHotkey;
        private Button BtnCleanAll, BtnDeepClean, BtnPower, BtnRestoreAll;

        private TextBlock TxtPageTitle, TxtPageSubtitle;
        private TextBox TxtSearch;
        private Button BtnClearSearch, BtnRefresh, BtnTheme, BtnWinMin, BtnWinMax, BtnWinClose;
        private TextBlock TxtRefreshGlyph, TxtThemeGlyph, TxtWinMaxGlyph;

        private FrameworkElement PageRunning, PageStrategy, PageWhite, PageSysProtect;
        private Border CardStatRunning, CardStatKillable, CardStatMem, CardStatRules;
        private TextBlock TxtStatRunning, TxtStatRunningSub, TxtStatKillable, TxtStatKillableSub, TxtStatMem, TxtStatMemSub, TxtStatRules, TxtStatRulesSub, TxtResultInfo;
        private RadioButton ChipAll, ChipKill, ChipWhite, ChipSys;
        private Button BtnKillSelected, BtnAddWhiteSelected, BtnRemWhiteSelected;
        private CheckBox ChkGroup;
        private DataGrid GridApps;
        private StackPanel EmptyRunning;

        // 策略自定义页控件
        private RadioButton SubTabOneClick, SubTabDeepPower, SubTabResident;
        private FrameworkElement PanelSubOneClick, PanelSubDeepPower, PanelSubResident;
        private ComboBox CmbOneClickKillMode, CmbOneClickGracefulMs, CmbHotkeyPreset, CmbLanguage;
        private CheckBox ChkOneClickCloseFolders, ChkOneClickConfirm, ChkHotkeyEnabled, ChkDesktopMenu;
        private ComboBox CmbShutdownPreAction, CmbShutdownCountdown, CmbShutdownWaitMs, CmbDeepKillMode;
        private CheckBox ChkShutdownForceFlag, ChkDeepUseCustomList, ChkDeepCloseFolders, ChkDeepConfirm;
        private TextBox TxtDeepRuleInput, TxtDeepNoteInput;
        private Button BtnAddDeepRule, BtnPickDeepExe, BtnResetDeepKeep;
        private DataGrid GridDeepKeep;
        private ComboBox CmbResidentDelay;
        private Button BtnAddResidentExe, BtnResetResident;
        private DataGrid GridResident;

        // 白名单页控件
        private TextBox TxtRuleInput, TxtNoteInput;
        private Button BtnAddRule, BtnPickExe, BtnDelRule, BtnResetRules;
        private DataGrid GridRules;

        // 系统核心保护页控件
        private TextBox TxtSysRuleInput, TxtSysNoteInput;
        private Button BtnAddSysRule, BtnPickSysExe, BtnDelSysRule, BtnResetSysRules;
        private DataGrid GridSysProtect;

        // 底部栏与 Toast
        private TextBlock TxtFooterHint;
        private CheckBox ChkAutoStart, ChkCloseToTray;
        private Border ToastBorder;
        private TranslateTransform ToastTransform;
        private TextBlock ToastIcon, ToastText;
        private Button BtnToastAction;

        private T Find<T>(string name) where T : class
        {
            return Win.FindName(name) as T;
        }

        public MainController(AppSettings settings, string snapshotPath, string snapshotPage, bool isAutoStart, bool isDemoMode)
        {
            _settings = settings;
            _snapshotPath = snapshotPath;
            _snapshotPage = snapshotPage;
            _isAutoStart = isAutoStart;
            _isDemoMode = isDemoMode;

            Win = (Window)App.LoadXaml("MainWindow.xaml");
            BindControls();
            UpdateLocalizedGridHeaders();
            LoadAllRulesFromDisk();
            SetupViews();
            PopulateStrategyControls();
            WireEvents();
            SetupContextMenus();

            BitmapSource logoSrc = Fmt.LoadEmbeddedLogoSource(64);
            if (logoSrc != null)
            {
                if (ImgLogo != null) ImgLogo.Source = logoSrc;
                Win.Icon = logoSrc;
            }

            if (string.IsNullOrEmpty(_snapshotPath))
            {
                SetupTrayIcon();
                _autoRefreshTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(12) };
                _autoRefreshTimer.Tick += delegate
                {
                    if (Win.IsVisible && Win.WindowState != WindowState.Minimized && _currentPage == "running" && !_isRefreshing && !_isCleaning)
                    {
                        RefreshAsync(false);
                    }
                };
            }

            Win.SourceInitialized += delegate
            {
                _hwnd = new WindowInteropHelper(Win).Handle;
                ThemeManager.ApplyWindowChrome(_hwnd, _settings.IsDark);
                HwndSource src = HwndSource.FromHwnd(_hwnd);
                if (src != null) src.AddHook(WndProc);
                RegisterConfiguredHotkey(false);
            };

            Win.StateChanged += delegate
            {
                if (TxtWinMaxGlyph != null)
                {
                    TxtWinMaxGlyph.Text = Win.WindowState == WindowState.Maximized ? "\uE923" : "\uE922";
                }
                if (Win.WindowState == WindowState.Minimized)
                {
                    PauseBackgroundActivity();
                }
                else if (Win.IsVisible && _currentPage == "running")
                {
                    ResumeBackgroundActivity();
                }
            };

            Win.Closing += delegate(object s, CancelEventArgs e)
            {
                if (!_isExiting && string.IsNullOrEmpty(_snapshotPath) && _settings.CloseToTray)
                {
                    e.Cancel = true;
                    PauseBackgroundActivity();
                    Motion.AnimateWindowHide(RootGrid, delegate
                    {
                        Win.Hide();
                        Scanner.TrimIconCache();
                        NativeMethods.TrimWorkingSet();
                        if (_trayIcon != null)
                        {
                            _trayIcon.ShowBalloonTip(1600, UiText.TrayBalloonTitle, UiText.TrayBalloonText, System.Windows.Forms.ToolTipIcon.None);
                        }
                    });
                    return;
                }
                CleanupResources();
            };

            Win.Loaded += delegate
            {
                UpdateThemeIcon();
                if (!string.IsNullOrEmpty(_snapshotPage))
                {
                    string p = _snapshotPage.ToLowerInvariant();
                    if (p == "whitelist" || p == "white") SwitchPage("whitelist", false);
                    else if (p == "strategy" || p == "oneclick") { SwitchPage("strategy", false); SwitchStrategySubTab("oneclick"); }
                    else if (p == "deep" || p == "power") { SwitchPage("strategy", false); SwitchStrategySubTab("deep"); }
                    else if (p == "resident") { SwitchPage("strategy", false); SwitchStrategySubTab("resident"); }
                    else if (p == "sysprotect" || p == "system") SwitchPage("sysprotect", false);
                }
                if (string.IsNullOrEmpty(_snapshotPath))
                {
                    Motion.AnimateWindowEnter(RootGrid);
                    ResumeBackgroundActivity();
                }
                RefreshAsync(false);
            };

            _initializingUi = false;

            if (_isAutoStart && string.IsNullOrEmpty(_snapshotPath))
            {
                IntPtr h = new WindowInteropHelper(Win).EnsureHandle();
                _hwnd = h;
                HwndSource src = HwndSource.FromHwnd(_hwnd);
                if (src != null) src.AddHook(WndProc);
                RegisterConfiguredHotkey(false);
                NativeMethods.TrimWorkingSet();
            }
        }

        private void BindControls()
        {
            RootGrid = Find<Grid>("RootGrid");
            ImgLogo = Find<Image>("ImgLogo");
            ThemeCrossfadeOverlay = Find<Image>("ThemeCrossfadeOverlay");
            NavRunning = Find<RadioButton>("NavRunning");
            NavStrategy = Find<RadioButton>("NavStrategy");
            NavWhite = Find<RadioButton>("NavWhite");
            NavSysProtect = Find<RadioButton>("NavSysProtect");
            TxtNavRunningCount = Find<TextBlock>("TxtNavRunningCount");
            TxtNavWhiteCount = Find<TextBlock>("TxtNavWhiteCount");
            TxtNavSysCount = Find<TextBlock>("TxtNavSysCount");
            TxtBtnKillableCount = Find<TextBlock>("TxtBtnKillableCount");
            TxtSidebarHotkey = Find<TextBlock>("TxtSidebarHotkey");

            BtnCleanAll = Find<Button>("BtnCleanAll");
            BtnDeepClean = Find<Button>("BtnDeepClean");
            BtnPower = Find<Button>("BtnPower");
            BtnRestoreAll = Find<Button>("BtnRestoreAll");

            TxtPageTitle = Find<TextBlock>("TxtPageTitle");
            TxtPageSubtitle = Find<TextBlock>("TxtPageSubtitle");
            TxtSearch = Find<TextBox>("TxtSearch");
            BtnClearSearch = Find<Button>("BtnClearSearch");
            BtnRefresh = Find<Button>("BtnRefresh");
            TxtRefreshGlyph = Find<TextBlock>("TxtRefreshGlyph");
            BtnTheme = Find<Button>("BtnTheme");
            TxtThemeGlyph = Find<TextBlock>("TxtThemeGlyph");
            BtnWinMin = Find<Button>("BtnWinMin");
            BtnWinMax = Find<Button>("BtnWinMax");
            TxtWinMaxGlyph = Find<TextBlock>("TxtWinMaxGlyph");
            BtnWinClose = Find<Button>("BtnWinClose");

            PageRunning = Find<FrameworkElement>("PageRunning");
            PageStrategy = Find<FrameworkElement>("PageStrategy");
            PageWhite = Find<FrameworkElement>("PageWhite");
            PageSysProtect = Find<FrameworkElement>("PageSysProtect");

            CardStatRunning = Find<Border>("CardStatRunning");
            CardStatKillable = Find<Border>("CardStatKillable");
            CardStatMem = Find<Border>("CardStatMem");
            CardStatRules = Find<Border>("CardStatRules");
            TxtStatRunning = Find<TextBlock>("TxtStatRunning");
            TxtStatRunningSub = Find<TextBlock>("TxtStatRunningSub");
            TxtStatKillable = Find<TextBlock>("TxtStatKillable");
            TxtStatKillableSub = Find<TextBlock>("TxtStatKillableSub");
            TxtStatMem = Find<TextBlock>("TxtStatMem");
            TxtStatMemSub = Find<TextBlock>("TxtStatMemSub");
            TxtStatRules = Find<TextBlock>("TxtStatRules");
            TxtStatRulesSub = Find<TextBlock>("TxtStatRulesSub");
            TxtResultInfo = Find<TextBlock>("TxtResultInfo");

            ChipAll = Find<RadioButton>("ChipAll");
            ChipKill = Find<RadioButton>("ChipKill");
            ChipWhite = Find<RadioButton>("ChipWhite");
            ChipSys = Find<RadioButton>("ChipSys");
            BtnKillSelected = Find<Button>("BtnKillSelected");
            BtnAddWhiteSelected = Find<Button>("BtnAddWhiteSelected");
            BtnRemWhiteSelected = Find<Button>("BtnRemWhiteSelected");
            ChkGroup = Find<CheckBox>("ChkGroup");
            GridApps = Find<DataGrid>("GridApps");
            EmptyRunning = Find<StackPanel>("EmptyRunning");

            SubTabOneClick = Find<RadioButton>("SubTabOneClick");
            SubTabDeepPower = Find<RadioButton>("SubTabDeepPower");
            SubTabResident = Find<RadioButton>("SubTabResident");
            PanelSubOneClick = Find<FrameworkElement>("PanelSubOneClick");
            PanelSubDeepPower = Find<FrameworkElement>("PanelSubDeepPower");
            PanelSubResident = Find<FrameworkElement>("PanelSubResident");

            CmbOneClickKillMode = Find<ComboBox>("CmbOneClickKillMode");
            CmbOneClickGracefulMs = Find<ComboBox>("CmbOneClickGracefulMs");
            ChkOneClickCloseFolders = Find<CheckBox>("ChkOneClickCloseFolders");
            ChkOneClickConfirm = Find<CheckBox>("ChkOneClickConfirm");
            ChkHotkeyEnabled = Find<CheckBox>("ChkHotkeyEnabled");
            CmbHotkeyPreset = Find<ComboBox>("CmbHotkeyPreset");
            CmbLanguage = Find<ComboBox>("CmbLanguage");
            ChkDesktopMenu = Find<CheckBox>("ChkDesktopMenu");

            CmbShutdownPreAction = Find<ComboBox>("CmbShutdownPreAction");
            CmbShutdownCountdown = Find<ComboBox>("CmbShutdownCountdown");
            CmbShutdownWaitMs = Find<ComboBox>("CmbShutdownWaitMs");
            ChkShutdownForceFlag = Find<CheckBox>("ChkShutdownForceFlag");
            CmbDeepKillMode = Find<ComboBox>("CmbDeepKillMode");
            ChkDeepUseCustomList = Find<CheckBox>("ChkDeepUseCustomList");
            ChkDeepCloseFolders = Find<CheckBox>("ChkDeepCloseFolders");
            ChkDeepConfirm = Find<CheckBox>("ChkDeepConfirm");

            TxtDeepRuleInput = Find<TextBox>("TxtDeepRuleInput");
            TxtDeepNoteInput = Find<TextBox>("TxtDeepNoteInput");
            BtnAddDeepRule = Find<Button>("BtnAddDeepRule");
            BtnPickDeepExe = Find<Button>("BtnPickDeepExe");
            BtnResetDeepKeep = Find<Button>("BtnResetDeepKeep");
            GridDeepKeep = Find<DataGrid>("GridDeepKeep");

            CmbResidentDelay = Find<ComboBox>("CmbResidentDelay");
            BtnAddResidentExe = Find<Button>("BtnAddResidentExe");
            BtnResetResident = Find<Button>("BtnResetResident");
            GridResident = Find<DataGrid>("GridResident");

            TxtRuleInput = Find<TextBox>("TxtRuleInput");
            TxtNoteInput = Find<TextBox>("TxtNoteInput");
            BtnAddRule = Find<Button>("BtnAddRule");
            BtnPickExe = Find<Button>("BtnPickExe");
            BtnDelRule = Find<Button>("BtnDelRule");
            BtnResetRules = Find<Button>("BtnResetRules");
            GridRules = Find<DataGrid>("GridRules");

            TxtSysRuleInput = Find<TextBox>("TxtSysRuleInput");
            TxtSysNoteInput = Find<TextBox>("TxtSysNoteInput");
            BtnAddSysRule = Find<Button>("BtnAddSysRule");
            BtnPickSysExe = Find<Button>("BtnPickSysExe");
            BtnDelSysRule = Find<Button>("BtnDelSysRule");
            BtnResetSysRules = Find<Button>("BtnResetSysRules");
            GridSysProtect = Find<DataGrid>("GridSysProtect");

            TxtFooterHint = Find<TextBlock>("TxtFooterHint");
            ChkAutoStart = Find<CheckBox>("ChkAutoStart");
            ChkCloseToTray = Find<CheckBox>("ChkCloseToTray");

            ToastBorder = Find<Border>("ToastBorder");
            ToastTransform = Find<TranslateTransform>("ToastTransform");
            ToastIcon = Find<TextBlock>("ToastIcon");
            ToastText = Find<TextBlock>("ToastText");
            BtnToastAction = Find<Button>("BtnToastAction");
        }

        private void LoadAllRulesFromDisk()
        {
            if (_isDemoMode)
            {
                // 演示模式完全脱离本机个人名单与磁盘配置，使用全虚构示例条目保证零隐私泄露且跨语言数据一致
                _whiteRules = new List<RuleEntry>
                {
                    new RuleEntry { Enabled = true, Rule = "demo-editor*", Note = "Demo Editor" },
                    new RuleEntry { Enabled = true, Rule = "demo-music*", Note = "Demo Music" },
                    new RuleEntry { Enabled = true, Rule = "example-sync*", Note = "Cloud Sync" },
                    new RuleEntry { Enabled = true, Rule = "demo-capture*", Note = "Screen Capture" },
                    new RuleEntry { Enabled = true, Rule = "ime-helper*", Note = "IME Helper" },
                    new RuleEntry { Enabled = true, Rule = "tray-tool*", Note = "Tray Utility" },
                    new RuleEntry { Enabled = true, Rule = "audio-mixer*", Note = "Audio Utility" },
                    new RuleEntry { Enabled = true, Rule = "clipboard*", Note = "Clipboard Tool" }
                };
                _deepKeepRules = new List<RuleEntry>
                {
                    new RuleEntry { Enabled = true, Rule = "ime-helper*", Note = "IME Helper" },
                    new RuleEntry { Enabled = true, Rule = "audio-mixer*", Note = "Audio Utility" }
                };
                _sysProtectRules = new List<RuleEntry>();
                foreach (string k in new[] { "system", "idle", "registry", "smss", "csrss", "wininit", "winlogon", "services", "lsass", "dwm", AppInfo.Name })
                {
                    _sysProtectRules.Add(new RuleEntry { Enabled = true, Rule = k, Note = Loc.GetKernelLockedNote(k), IsLocked = true });
                }
                foreach (string s in new[] { "explorer", "svchost", "sihost", "taskhostw", "fontdrvhost", "ctfmon", "powershell", "dwm", "RuntimeBroker", "ShellExperienceHost", "StartMenuExperienceHost", "SearchHost", "TextInputHost", "audiodg", "spoolsv" })
                {
                    if (!_sysProtectRules.Any(r => r.Rule.Equals(s, StringComparison.OrdinalIgnoreCase)))
                        _sysProtectRules.Add(new RuleEntry { Enabled = true, Rule = s, Note = Loc.T("FallbackSysNote"), IsLocked = false });
                }
                _residentApps = new List<ResidentAppEntry>();
                SyncCollectionsFromLists();
                return;
            }

            _whiteRules = WhitelistService.Load();
            _deepKeepRules = WhitelistService.LoadDeepKeep();
            _sysProtectRules = WhitelistService.LoadSystemProtected(true);
            _residentApps = ResidentRestoreService.Load();

            SyncCollectionsFromLists();
        }

        private void SyncCollectionsFromLists()
        {
            ImageSource fallback = Scanner.GetFallbackGlyphIcon();
            _whiteCollection.Clear();
            foreach (RuleEntry r in _whiteRules)
            {
                if (r.Icon == null) r.Icon = fallback;
                _whiteCollection.Add(r);
            }

            _deepKeepCollection.Clear();
            foreach (RuleEntry r in _deepKeepRules)
            {
                if (r.Icon == null) r.Icon = fallback;
                _deepKeepCollection.Add(r);
            }

            _sysProtectCollection.Clear();
            foreach (RuleEntry r in _sysProtectRules)
            {
                if (r.Icon == null) r.Icon = fallback;
                _sysProtectCollection.Add(r);
            }

            _residentCollection.Clear();
            foreach (ResidentAppEntry a in _residentApps)
            {
                if (a.Icon == null) a.Icon = fallback;
                _residentCollection.Add(a);
            }

            UpdateSidebarBadges();
        }

        private void EnsureRuleIconsLoaded(List<RuleEntry> rules)
        {
            ImageSource fallback = Scanner.GetFallbackGlyphIcon();
            for (int i = 0; i < rules.Count; i++)
            {
                if (rules[i].Icon == null || rules[i].Icon == fallback)
                {
                    rules[i].Icon = Scanner.ResolveRuleIcon(rules[i].Rule);
                }
            }
        }

        private void EnsureResidentIconsLoaded()
        {
            ImageSource fallback = Scanner.GetFallbackGlyphIcon();
            for (int i = 0; i < _residentApps.Count; i++)
            {
                if (_residentApps[i].Icon == null || _residentApps[i].Icon == fallback)
                {
                    _residentApps[i].Icon = Scanner.GetIcon(_residentApps[i].Path) ?? Scanner.ResolveRuleIcon(_residentApps[i].Proc);
                }
            }
        }

        private void SetupViews()
        {
            _appView = CollectionViewSource.GetDefaultView(_appCollection);
            _appView.Filter = FilterAppRow;
            GridApps.ItemsSource = _appView;

            _whiteView = CollectionViewSource.GetDefaultView(_whiteCollection);
            _whiteView.Filter = FilterRuleItem;
            GridRules.ItemsSource = _whiteView;

            _deepKeepView = CollectionViewSource.GetDefaultView(_deepKeepCollection);
            _deepKeepView.Filter = FilterRuleItem;
            GridDeepKeep.ItemsSource = _deepKeepView;

            _sysProtectView = CollectionViewSource.GetDefaultView(_sysProtectCollection);
            _sysProtectView.Filter = FilterRuleItem;
            GridSysProtect.ItemsSource = _sysProtectView;

            _residentView = CollectionViewSource.GetDefaultView(_residentCollection);
            GridResident.ItemsSource = _residentView;
        }

        private static void SelectComboByTag(ComboBox cmb, string tag)
        {
            if (cmb == null) return;
            for (int i = 0; i < cmb.Items.Count; i++)
            {
                ComboBoxItem item = cmb.Items[i] as ComboBoxItem;
                if (item != null && item.Tag != null && item.Tag.ToString().Equals(tag, StringComparison.OrdinalIgnoreCase))
                {
                    cmb.SelectedIndex = i;
                    return;
                }
            }
            if (cmb.Items.Count > 0) cmb.SelectedIndex = 0;
        }

        private static string GetComboTag(ComboBox cmb, string fallback)
        {
            if (cmb == null) return fallback;
            ComboBoxItem item = cmb.SelectedItem as ComboBoxItem;
            if (item != null && item.Tag != null) return item.Tag.ToString();
            return fallback;
        }

        private void PopulateLanguageCombo()
        {
            if (CmbLanguage == null) return;
            CmbLanguage.Items.Clear();

            ComboBoxItem sysItem = new ComboBoxItem { Tag = "System" };
            sysItem.SetResourceReference(ContentControl.ContentProperty, "Str_LangSystem");
            CmbLanguage.Items.Add(sysItem);

            for (int i = 0; i < Loc.SupportedLanguages.Length; i++)
            {
                LanguageInfo info = Loc.SupportedLanguages[i];
                ComboBoxItem item = new ComboBoxItem
                {
                    Content = info.NativeName,
                    Tag = info.Code
                };
                if (info.IsRtl) item.FlowDirection = FlowDirection.RightToLeft;
                CmbLanguage.Items.Add(item);
            }
        }

        private void PopulateStrategyControls()
        {
            ChkGroup.IsChecked = _settings.GroupByName;
            ChkCloseToTray.IsChecked = _settings.CloseToTray;
            ChkAutoStart.IsChecked = _isDemoMode ? false : AppSettings.IsAutoStartEnabled();
            ChkDesktopMenu.IsChecked = _isDemoMode ? false : AppSettings.IsDesktopMenuEnabled();

            SelectComboByTag(CmbOneClickKillMode, _settings.OneClickKillMode);
            SelectComboByTag(CmbOneClickGracefulMs, _settings.OneClickGracefulWaitMs.ToString());
            ChkOneClickCloseFolders.IsChecked = _settings.OneClickCloseFolders;
            ChkOneClickConfirm.IsChecked = _settings.OneClickConfirm;
            ChkHotkeyEnabled.IsChecked = _settings.HotkeyEnabled;
            SelectComboByTag(CmbHotkeyPreset, _settings.HotkeyPreset);
            PopulateLanguageCombo();
            SelectComboByTag(CmbLanguage, Loc.NormalizeSettingValue(_settings.Language));

            SelectComboByTag(CmbShutdownPreAction, _settings.ShutdownPreAction);
            SelectComboByTag(CmbShutdownCountdown, _settings.ShutdownCountdownSec.ToString());
            SelectComboByTag(CmbShutdownWaitMs, _settings.ShutdownWaitAfterCleanMs.ToString());
            ChkShutdownForceFlag.IsChecked = _settings.ShutdownForceFlag;
            SelectComboByTag(CmbDeepKillMode, _settings.DeepKillMode);
            ChkDeepUseCustomList.IsChecked = _settings.DeepUseCustomKeepList;
            ChkDeepCloseFolders.IsChecked = _settings.DeepCloseFolders;
            ChkDeepConfirm.IsChecked = _settings.DeepConfirm;
            SelectComboByTag(CmbResidentDelay, _settings.ResidentLaunchDelayMs.ToString());

            UpdateHotkeyHintLabel();
        }

        private void PauseBackgroundActivity()
        {
            if (_autoRefreshTimer != null) _autoRefreshTimer.Stop();
            if (_rollRunningTimer != null) _rollRunningTimer.Stop();
            if (_rollKillTimer != null) _rollKillTimer.Stop();
            if (_rollMemTimer != null) _rollMemTimer.Stop();
            if (_toastTimer != null) _toastTimer.Stop();
        }

        private void ResumeBackgroundActivity()
        {
            if (_autoRefreshTimer != null && string.IsNullOrEmpty(_snapshotPath) && !_isDemoMode)
            {
                _autoRefreshTimer.Start();
            }
        }

        private void UpdateLocalizedGridHeaders()
        {
            if (GridApps != null && GridApps.Columns.Count >= 7)
            {
                GridApps.Columns[0].Header = Loc.T("ColAppProcess");
                GridApps.Columns[1].Header = Loc.T("ColWindowTitle");
                GridApps.Columns[2].Header = Loc.T("ColPid");
                GridApps.Columns[3].Header = Loc.T("ColCpu");
                GridApps.Columns[4].Header = Loc.T("ColMemory");
                GridApps.Columns[5].Header = Loc.T("ColStatus");
                GridApps.Columns[6].Header = Loc.T("ColAction");
            }
            if (GridDeepKeep != null && GridDeepKeep.Columns.Count >= 5)
            {
                GridDeepKeep.Columns[0].Header = Loc.T("ColEnabled");
                GridDeepKeep.Columns[1].Header = Loc.T("ColDeepRule");
                GridDeepKeep.Columns[2].Header = Loc.T("ColNote");
                GridDeepKeep.Columns[3].Header = Loc.T("ColCurStatus");
                GridDeepKeep.Columns[4].Header = Loc.T("ColAction");
            }
            if (GridResident != null && GridResident.Columns.Count >= 5)
            {
                GridResident.Columns[0].Header = Loc.T("ColEnabled");
                GridResident.Columns[1].Header = Loc.T("ColAppName");
                GridResident.Columns[2].Header = Loc.T("ColProcName");
                GridResident.Columns[3].Header = Loc.T("ColPathArgs");
                GridResident.Columns[4].Header = Loc.T("ColAction");
            }
            if (GridRules != null && GridRules.Columns.Count >= 5)
            {
                GridRules.Columns[0].Header = Loc.T("ColEnabled");
                GridRules.Columns[1].Header = Loc.T("ColWhiteRule");
                GridRules.Columns[2].Header = Loc.T("ColWhiteNote");
                GridRules.Columns[3].Header = Loc.T("ColRunMatch");
                GridRules.Columns[4].Header = Loc.T("ColAction");
            }
            if (GridSysProtect != null && GridSysProtect.Columns.Count >= 6)
            {
                GridSysProtect.Columns[0].Header = Loc.T("ColEnabled");
                GridSysProtect.Columns[1].Header = Loc.T("ColSysRule");
                GridSysProtect.Columns[2].Header = Loc.T("ColSysLevel");
                GridSysProtect.Columns[3].Header = Loc.T("ColSysNote");
                GridSysProtect.Columns[4].Header = Loc.T("ColRunMatch");
                GridSysProtect.Columns[5].Header = Loc.T("ColAction");
            }
        }

        private void RefreshComboBoxSelectionDisplay(ComboBox cmb)
        {
            if (cmb == null) return;
            int idx = cmb.SelectedIndex;
            if (idx >= 0)
            {
                bool prev = _initializingUi;
                _initializingUi = true;
                cmb.SelectedIndex = -1;
                cmb.SelectedIndex = idx;
                _initializingUi = prev;
            }
        }

        private void ApplyLanguageChange(string langCode, bool showToast)
        {
            _settings.Language = Loc.NormalizeSettingValue(langCode);
            if (!_isDemoMode) _settings.Save();
            Loc.Apply(_settings.Language);
            if (Win != null) Win.FlowDirection = Loc.CurrentFlowDirection;
            UpdateLocalizedGridHeaders();
            UpdateHotkeyHintLabel();
            SetupContextMenus();

            // 刷新系统内核锁定项说明与标签
            for (int i = 0; i < _sysProtectRules.Count; i++)
            {
                if (_sysProtectRules[i].IsLocked)
                {
                    _sysProtectRules[i].Note = Loc.GetKernelLockedNote(_sysProtectRules[i].Rule);
                }
                _sysProtectRules[i].NotifyLocalizedChanged();
            }

            // 刷新页面标题与副标题
            SwitchPage(_currentPage, false);

            // 刷新下拉框当前展示文本
            RefreshComboBoxSelectionDisplay(CmbOneClickKillMode);
            RefreshComboBoxSelectionDisplay(CmbOneClickGracefulMs);
            RefreshComboBoxSelectionDisplay(CmbLanguage);
            RefreshComboBoxSelectionDisplay(CmbShutdownPreAction);
            RefreshComboBoxSelectionDisplay(CmbShutdownCountdown);
            RefreshComboBoxSelectionDisplay(CmbShutdownWaitMs);
            RefreshComboBoxSelectionDisplay(CmbDeepKillMode);
            RefreshComboBoxSelectionDisplay(CmbResidentDelay);

            // 重建托盘菜单（懒加载：仅清理旧实例，下次右键时按新语言创建）并同步桌面右键菜单标题
            if (_trayMenuWin != null)
            {
                try { _trayMenuWin.Close(); } catch { }
                _trayMenuWin = null;
            }
            if (AppSettings.IsDesktopMenuEnabled())
            {
                AppSettings.SetDesktopMenu(true);
            }

            UpdateSidebarBadges();
            UpdateAllRuleMatches();
            RefreshAsync(false);

            if (showToast) ShowToast(Loc.T("ToastLanguageUpdated"), "Success");
        }

        private void UpdateHotkeyHintLabel()
        {
            if (TxtSidebarHotkey == null) return;
            if (!_settings.HotkeyEnabled)
            {
                TxtSidebarHotkey.Text = Loc.T("HotkeyOffShort");
                TxtSidebarHotkey.ToolTip = Loc.T("HotkeyOffTip");
            }
            else
            {
                string p = _settings.HotkeyPreset ?? "Ctrl+Alt+Shift+F12";
                string shortLbl = p.Contains("End") ? "End" : (p.Contains("+Q") ? "Alt+Q" : "F12");
                TxtSidebarHotkey.Text = shortLbl;
                TxtSidebarHotkey.ToolTip = Loc.F("HotkeyOnTipFmt", p);
            }
        }

        private void RegisterConfiguredHotkey(bool showToast)
        {
            if (_hwnd == IntPtr.Zero) return;
            try { NativeMethods.UnregisterHotKey(_hwnd, HOTKEY_ID); } catch { }
            UpdateHotkeyHintLabel();

            if (!_settings.HotkeyEnabled)
            {
                if (showToast) ShowToast(Loc.T("ToastHotkeyDisabled"), "Info");
                return;
            }

            uint mod, vk;
            _settings.GetHotkeyCodes(out mod, out vk);
            bool ok = NativeMethods.RegisterHotKey(_hwnd, HOTKEY_ID, mod, vk);
            if (_trayIcon != null)
            {
                _trayIcon.Text = UiText.TrayTooltip(_settings.HotkeyPreset);
            }
            if (showToast)
            {
                ShowToast(ok ? Loc.F("ToastHotkeyActiveFmt", _settings.HotkeyPreset) : Loc.T("ToastHotkeyConflict"), ok ? "Success" : "Warn");
            }
        }

        private void WireEvents()
        {
            // 窗口三键
            BtnWinMin.Click += delegate { Win.WindowState = WindowState.Minimized; };
            BtnWinMax.Click += delegate { Win.WindowState = Win.WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized; };
            BtnWinClose.Click += delegate { Win.Close(); };

            // 侧边栏导航
            NavRunning.Checked += delegate { SwitchPage("running", true); };
            NavStrategy.Checked += delegate { SwitchPage("strategy", true); };
            NavWhite.Checked += delegate { SwitchPage("whitelist", true); };
            NavSysProtect.Checked += delegate { SwitchPage("sysprotect", true); };

            // 策略页子标签
            SubTabOneClick.Checked += delegate { SwitchStrategySubTab("oneclick"); };
            SubTabDeepPower.Checked += delegate { SwitchStrategySubTab("deep"); };
            SubTabResident.Checked += delegate { SwitchStrategySubTab("resident"); };

            // 核心动作按钮
            BtnCleanAll.Click += delegate { PerformOneClickClean(false, false); };
            BtnDeepClean.Click += delegate { PerformDeepCleanInteractive(); };
            BtnPower.Click += delegate { PerformPowerMenuInteractive(); };
            BtnRestoreAll.Click += delegate { PerformRestoreInteractive(); };
            BtnRefresh.Click += delegate { RefreshAsync(true); };
            BtnTheme.Click += delegate { ToggleTheme(); };

            // 搜索框
            TxtSearch.TextChanged += delegate
            {
                _searchQuery = (TxtSearch.Text ?? "").Trim().ToLowerInvariant();
                BtnClearSearch.Visibility = string.IsNullOrEmpty(_searchQuery) ? Visibility.Collapsed : Visibility.Visible;
                _appView.Refresh();
                _whiteView.Refresh();
                _deepKeepView.Refresh();
                _sysProtectView.Refresh();
                UpdateFilteredInfo();
            };
            BtnClearSearch.Click += delegate { TxtSearch.Text = ""; TxtSearch.Focus(); };

            // KPI 卡片快捷跳转
            CardStatRunning.MouseLeftButtonUp += delegate { ChipAll.IsChecked = true; _activeFilter = "All"; _appView.Refresh(); UpdateFilteredInfo(); };
            CardStatKillable.MouseLeftButtonUp += delegate { ChipKill.IsChecked = true; _activeFilter = "Kill"; _appView.Refresh(); UpdateFilteredInfo(); };
            CardStatMem.MouseLeftButtonUp += delegate { ChipKill.IsChecked = true; _activeFilter = "Kill"; _appView.Refresh(); UpdateFilteredInfo(); };
            CardStatRules.MouseLeftButtonUp += delegate { SwitchToWhitelistPage(); };

            // 运行页过滤与批量操作
            ChipAll.Checked += delegate { _activeFilter = "All"; if (_appView != null) { _appView.Refresh(); UpdateFilteredInfo(); } };
            ChipKill.Checked += delegate { _activeFilter = "Kill"; if (_appView != null) { _appView.Refresh(); UpdateFilteredInfo(); } };
            ChipWhite.Checked += delegate { _activeFilter = "White"; if (_appView != null) { _appView.Refresh(); UpdateFilteredInfo(); } };
            ChipSys.Checked += delegate { _activeFilter = "System"; if (_appView != null) { _appView.Refresh(); UpdateFilteredInfo(); } };

            ChkGroup.Checked += delegate { if (!_initializingUi) { _settings.GroupByName = true; _settings.Save(); RefreshAsync(false); } };
            ChkGroup.Unchecked += delegate { if (!_initializingUi) { _settings.GroupByName = false; _settings.Save(); RefreshAsync(false); } };

            ChkCloseToTray.Checked += delegate { if (!_initializingUi) { _settings.CloseToTray = true; _settings.Save(); } };
            ChkCloseToTray.Unchecked += delegate { if (!_initializingUi) { _settings.CloseToTray = false; _settings.Save(); } };

            ChkAutoStart.Checked += delegate { if (!_initializingUi) { _settings.AutoStart = true; _settings.Save(); AppSettings.SetAutoStart(true); ShowToast(Loc.T("ToastAutoStartOn"), "Success"); } };
            ChkAutoStart.Unchecked += delegate { if (!_initializingUi) { _settings.AutoStart = false; _settings.Save(); AppSettings.SetAutoStart(false); ShowToast(Loc.T("ToastAutoStartOff"), "Info"); } };

            GridApps.SelectionChanged += delegate { UpdateAppSelectionButtons(); };
            GridApps.MouseDoubleClick += OnGridAppsDoubleClick;
            GridApps.AddHandler(Button.ClickEvent, new RoutedEventHandler(OnGridAppsButtonClick));
            AttachSlideMultiSelect(GridApps);

            BtnKillSelected.Click += delegate { KillSelectedApps(); };
            BtnAddWhiteSelected.Click += delegate { AddSelectedAppsToWhitelist(); };
            BtnRemWhiteSelected.Click += delegate { RemoveSelectedAppsFromWhitelist(); };

            // 策略配置实时自动保存
            CmbOneClickKillMode.SelectionChanged += delegate { if (!_initializingUi) { _settings.OneClickKillMode = GetComboTag(CmbOneClickKillMode, "GracefulFirst"); _settings.Save(); ShowToast(Loc.T("ToastOneClickModeUpdated"), "Success"); } };
            CmbOneClickGracefulMs.SelectionChanged += delegate { if (!_initializingUi) { int v; if (int.TryParse(GetComboTag(CmbOneClickGracefulMs, "1200"), out v)) { _settings.OneClickGracefulWaitMs = v; _settings.Save(); ShowToast(Loc.F("ToastGracefulWaitFmt", v), "Success"); } } };
            ChkOneClickCloseFolders.Click += delegate { _settings.OneClickCloseFolders = ChkOneClickCloseFolders.IsChecked == true; _settings.Save(); ShowToast(Loc.T("ToastFolderOptSaved"), "Success"); };
            ChkOneClickConfirm.Click += delegate { _settings.OneClickConfirm = ChkOneClickConfirm.IsChecked == true; _settings.Save(); ShowToast(Loc.T("ToastConfirmOptSaved"), "Success"); };
            ChkHotkeyEnabled.Click += delegate { _settings.HotkeyEnabled = ChkHotkeyEnabled.IsChecked == true; _settings.Save(); RegisterConfiguredHotkey(true); };
            CmbHotkeyPreset.SelectionChanged += delegate { if (!_initializingUi) { _settings.HotkeyPreset = GetComboTag(CmbHotkeyPreset, "Ctrl+Alt+Shift+F12"); _settings.Save(); RegisterConfiguredHotkey(true); } };
            ChkDesktopMenu.Click += delegate { bool on = ChkDesktopMenu.IsChecked == true; AppSettings.SetDesktopMenu(on); ShowToast(on ? Loc.T("ToastDesktopMenuAdded") : Loc.T("ToastDesktopMenuRemoved"), "Success"); };
            if (CmbLanguage != null)
            {
                CmbLanguage.SelectionChanged += delegate
                {
                    if (!_initializingUi)
                    {
                        string code = GetComboTag(CmbLanguage, "System");
                        ApplyLanguageChange(code, true);
                    }
                };
            }

            CmbShutdownPreAction.SelectionChanged += delegate { if (!_initializingUi) { _settings.ShutdownPreAction = GetComboTag(CmbShutdownPreAction, "DeepClean"); _settings.Save(); ShowToast(Loc.T("ToastShutdownPreUpdated"), "Success"); } };
            CmbShutdownCountdown.SelectionChanged += delegate { if (!_initializingUi) { int v; if (int.TryParse(GetComboTag(CmbShutdownCountdown, "3"), out v)) { _settings.ShutdownCountdownSec = v; _settings.Save(); ShowToast(v == 0 ? Loc.T("ToastCountdownZero") : Loc.F("ToastCountdownSetFmt", v), "Success"); } } };
            CmbShutdownWaitMs.SelectionChanged += delegate { if (!_initializingUi) { int v; if (int.TryParse(GetComboTag(CmbShutdownWaitMs, "450"), out v)) { _settings.ShutdownWaitAfterCleanMs = v; _settings.Save(); ShowToast(Loc.F("ToastShutdownWaitFmt", v), "Success"); } } };
            ChkShutdownForceFlag.Click += delegate { _settings.ShutdownForceFlag = ChkShutdownForceFlag.IsChecked == true; _settings.Save(); ShowToast(Loc.T("ToastForceFlagSaved"), "Success"); };
            CmbDeepKillMode.SelectionChanged += delegate { if (!_initializingUi) { _settings.DeepKillMode = GetComboTag(CmbDeepKillMode, "ForceImmediate"); _settings.Save(); ShowToast(Loc.T("ToastDeepKillModeUpdated"), "Success"); } };
            ChkDeepUseCustomList.Click += delegate { _settings.DeepUseCustomKeepList = ChkDeepUseCustomList.IsChecked == true; _settings.Save(); ShowToast(_settings.DeepUseCustomKeepList ? Loc.T("ToastDeepListCustom") : Loc.T("ToastDeepListWhite"), "Success"); };
            ChkDeepCloseFolders.Click += delegate { _settings.DeepCloseFolders = ChkDeepCloseFolders.IsChecked == true; _settings.Save(); ShowToast(Loc.T("ToastDeepFolderSaved"), "Success"); };
            ChkDeepConfirm.Click += delegate { _settings.DeepConfirm = ChkDeepConfirm.IsChecked == true; _settings.Save(); ShowToast(Loc.T("ToastDeepConfirmSaved"), "Success"); };

            // 深度保留清单操作
            BtnAddDeepRule.Click += delegate { AddRuleGeneric(TxtDeepRuleInput, TxtDeepNoteInput, _deepKeepRules, _deepKeepCollection, WhitelistService.SaveDeepKeep, Loc.T("FallbackDeepNote"), false); };
            TxtDeepRuleInput.KeyDown += delegate(object s, KeyEventArgs e) { if (e.Key == Key.Enter) AddRuleGeneric(TxtDeepRuleInput, TxtDeepNoteInput, _deepKeepRules, _deepKeepCollection, WhitelistService.SaveDeepKeep, Loc.T("FallbackDeepNote"), false); };
            BtnPickDeepExe.Click += delegate { PickExeToRuleList(_deepKeepRules, _deepKeepCollection, WhitelistService.SaveDeepKeep, Loc.T("ListNameDeepKeep"), false); };
            BtnResetDeepKeep.Click += delegate { ResetDeepKeepRules(); };
            GridDeepKeep.AddHandler(Button.ClickEvent, new RoutedEventHandler(OnGridDeepKeepClick));
            GridDeepKeep.AddHandler(CheckBox.ClickEvent, new RoutedEventHandler(OnDeepToggleClick));
            GridDeepKeep.MouseDoubleClick += delegate(object s, MouseButtonEventArgs e)
            {
                RuleEntry r = GridDeepKeep.SelectedItem as RuleEntry;
                if (r != null) EditRuleEntry(r, Loc.T("EditDeepRuleTitle"), _deepKeepRules, WhitelistService.SaveDeepKeep, false);
            };

            // 常驻恢复清单操作
            if (CmbResidentDelay != null)
            {
                CmbResidentDelay.SelectionChanged += delegate
                {
                    if (!_initializingUi)
                    {
                        int v;
                        if (int.TryParse(GetComboTag(CmbResidentDelay, "300"), out v))
                        {
                            _settings.ResidentLaunchDelayMs = v;
                            _settings.Save();
                            ShowToast(Loc.F("ToastResDelayFmt", v), "Success");
                        }
                    }
                };
            }
            if (BtnToastAction != null)
            {
                BtnToastAction.Click += delegate
                {
                    Action cb = _toastActionCallback;
                    _toastActionCallback = null;
                    HideToast();
                    if (cb != null) cb();
                };
            }
            BtnAddResidentExe.Click += delegate { AddResidentFromFile(); };
            BtnResetResident.Click += delegate { ResetResidentList(); };
            GridResident.AddHandler(Button.ClickEvent, new RoutedEventHandler(OnGridResidentClick));
            GridResident.AddHandler(CheckBox.ClickEvent, new RoutedEventHandler(OnResidentToggleClick));

            // 白名单操作
            BtnAddRule.Click += delegate { AddRuleGeneric(TxtRuleInput, TxtNoteInput, _whiteRules, _whiteCollection, WhitelistService.Save, Loc.T("FallbackWhiteNote"), true); };
            TxtRuleInput.KeyDown += delegate(object s, KeyEventArgs e) { if (e.Key == Key.Enter) AddRuleGeneric(TxtRuleInput, TxtNoteInput, _whiteRules, _whiteCollection, WhitelistService.Save, Loc.T("FallbackWhiteNote"), true); };
            TxtNoteInput.KeyDown += delegate(object s, KeyEventArgs e) { if (e.Key == Key.Enter) AddRuleGeneric(TxtRuleInput, TxtNoteInput, _whiteRules, _whiteCollection, WhitelistService.Save, Loc.T("FallbackWhiteNote"), true); };
            BtnPickExe.Click += delegate { PickExeToRuleList(_whiteRules, _whiteCollection, WhitelistService.Save, Loc.T("ListNameWhite"), true); };
            BtnDelRule.Click += delegate { DeleteSelectedWhiteRules(); };
            BtnResetRules.Click += delegate { ResetWhitelistRules(); };
            GridRules.SelectionChanged += delegate { BtnDelRule.IsEnabled = GridRules.SelectedItems.Count > 0; };
            GridRules.AddHandler(Button.ClickEvent, new RoutedEventHandler(OnGridWhiteClick));
            GridRules.AddHandler(CheckBox.ClickEvent, new RoutedEventHandler(OnWhiteToggleClick));
            GridRules.MouseDoubleClick += delegate(object s, MouseButtonEventArgs e)
            {
                RuleEntry r = GridRules.SelectedItem as RuleEntry;
                if (r != null) EditRuleEntry(r, Loc.T("EditWhiteRuleTitle"), _whiteRules, WhitelistService.Save, true);
            };
            AttachSlideMultiSelect(GridRules);

            // 系统核心保护操作
            BtnAddSysRule.Click += delegate { AddRuleGeneric(TxtSysRuleInput, TxtSysNoteInput, _sysProtectRules, _sysProtectCollection, WhitelistService.SaveSystemProtected, Loc.T("FallbackSysNote"), true); };
            TxtSysRuleInput.KeyDown += delegate(object s, KeyEventArgs e) { if (e.Key == Key.Enter) AddRuleGeneric(TxtSysRuleInput, TxtSysNoteInput, _sysProtectRules, _sysProtectCollection, WhitelistService.SaveSystemProtected, Loc.T("FallbackSysNote"), true); };
            BtnPickSysExe.Click += delegate { PickExeToRuleList(_sysProtectRules, _sysProtectCollection, WhitelistService.SaveSystemProtected, Loc.T("ListNameSys"), true); };
            BtnDelSysRule.Click += delegate { DeleteSelectedSysRules(); };
            BtnResetSysRules.Click += delegate { ResetSysProtectRules(); };
            GridSysProtect.SelectionChanged += delegate { BtnDelSysRule.IsEnabled = GridSysProtect.SelectedItems.OfType<RuleEntry>().Any(x => !x.IsLocked); };
            GridSysProtect.AddHandler(Button.ClickEvent, new RoutedEventHandler(OnGridSysClick));
            GridSysProtect.AddHandler(CheckBox.ClickEvent, new RoutedEventHandler(OnSysToggleClick));
            GridSysProtect.MouseDoubleClick += delegate(object s, MouseButtonEventArgs e)
            {
                RuleEntry r = GridSysProtect.SelectedItem as RuleEntry;
                if (r != null && !r.IsLocked) EditRuleEntry(r, Loc.T("EditSysRuleTitle"), _sysProtectRules, WhitelistService.SaveSystemProtected, true);
            };
            AttachSlideMultiSelect(GridSysProtect);

            Win.PreviewKeyDown += OnWindowPreviewKeyDown;
        }

        // ==================== 页面切换与优雅过渡动效 ====================
        public void SwitchToWhitelistPage()
        {
            if (NavWhite != null) NavWhite.IsChecked = true;
            SwitchPage("whitelist", true);
        }

        public void SwitchToStrategyPage(string subTab)
        {
            if (NavStrategy != null) NavStrategy.IsChecked = true;
            SwitchPage("strategy", true);
            SwitchStrategySubTab(subTab);
        }

        private void SwitchPage(string pageKey, bool animate)
        {
            _currentPage = pageKey;
            if (pageKey == "running" && NavRunning != null && NavRunning.IsChecked != true) NavRunning.IsChecked = true;
            else if (pageKey == "strategy" && NavStrategy != null && NavStrategy.IsChecked != true) NavStrategy.IsChecked = true;
            else if (pageKey == "whitelist" && NavWhite != null && NavWhite.IsChecked != true) NavWhite.IsChecked = true;
            else if (pageKey == "sysprotect" && NavSysProtect != null && NavSysProtect.IsChecked != true) NavSysProtect.IsChecked = true;

            PageRunning.Visibility = pageKey == "running" ? Visibility.Visible : Visibility.Collapsed;
            PageStrategy.Visibility = pageKey == "strategy" ? Visibility.Visible : Visibility.Collapsed;
            PageWhite.Visibility = pageKey == "whitelist" ? Visibility.Visible : Visibility.Collapsed;
            PageSysProtect.Visibility = pageKey == "sysprotect" ? Visibility.Visible : Visibility.Collapsed;

            if (pageKey == "running")
            {
                TxtPageTitle.Text = Loc.T("PageRunningTitle");
                TxtPageSubtitle.Text = Loc.T("PageRunningSub");
                if (animate) Motion.AnimatePageEnter(PageRunning);
                ResumeBackgroundActivity();
            }
            else if (pageKey == "strategy")
            {
                TxtPageTitle.Text = Loc.T("PageStrategyTitle");
                TxtPageSubtitle.Text = Loc.T("PageStrategySub");
                if (animate) Motion.AnimatePageEnter(PageStrategy);
                if (_autoRefreshTimer != null) _autoRefreshTimer.Stop();
            }
            else if (pageKey == "whitelist")
            {
                TxtPageTitle.Text = Loc.T("PageWhiteTitle");
                TxtPageSubtitle.Text = Loc.T("PageWhiteSub");
                EnsureRuleIconsLoaded(_whiteRules);
                if (animate) Motion.AnimatePageEnter(PageWhite);
                if (_autoRefreshTimer != null) _autoRefreshTimer.Stop();
            }
            else if (pageKey == "sysprotect")
            {
                TxtPageTitle.Text = Loc.T("PageSysTitle");
                TxtPageSubtitle.Text = Loc.T("PageSysSub");
                EnsureRuleIconsLoaded(_sysProtectRules);
                if (animate) Motion.AnimatePageEnter(PageSysProtect);
                if (_autoRefreshTimer != null) _autoRefreshTimer.Stop();
            }
        }

        private void SwitchStrategySubTab(string sub)
        {
            if (sub == "deep")
            {
                if (SubTabDeepPower != null) SubTabDeepPower.IsChecked = true;
                PanelSubOneClick.Visibility = Visibility.Collapsed;
                PanelSubDeepPower.Visibility = Visibility.Visible;
                PanelSubResident.Visibility = Visibility.Collapsed;
                EnsureRuleIconsLoaded(_deepKeepRules);
                Motion.AnimatePageEnter(PanelSubDeepPower);
            }
            else if (sub == "resident")
            {
                if (SubTabResident != null) SubTabResident.IsChecked = true;
                PanelSubOneClick.Visibility = Visibility.Collapsed;
                PanelSubDeepPower.Visibility = Visibility.Collapsed;
                PanelSubResident.Visibility = Visibility.Visible;
                EnsureResidentIconsLoaded();
                Motion.AnimatePageEnter(PanelSubResident);
            }
            else
            {
                if (SubTabOneClick != null) SubTabOneClick.IsChecked = true;
                PanelSubOneClick.Visibility = Visibility.Visible;
                PanelSubDeepPower.Visibility = Visibility.Collapsed;
                PanelSubResident.Visibility = Visibility.Collapsed;
                Motion.AnimatePageEnter(PanelSubOneClick);
            }
        }

        private void AnimateRefreshIcon()
        {
            if (TxtRefreshGlyph == null) return;
            RotateTransform rt = TxtRefreshGlyph.RenderTransform as RotateTransform;
            if (rt == null) return;
            rt.BeginAnimation(RotateTransform.AngleProperty, new DoubleAnimation(0, 360, TimeSpan.FromMilliseconds(480))
            {
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            });
        }

        // ==================== 列表过滤、扫描与统计 ====================
        private bool FilterAppRow(object obj)
        {
            AppRow r = obj as AppRow;
            if (r == null) return false;
            if (_activeFilter != "All" && !string.Equals(r.Kind, _activeFilter, StringComparison.OrdinalIgnoreCase)) return false;
            if (!string.IsNullOrEmpty(_searchQuery) && r.SearchBlob.IndexOf(_searchQuery, StringComparison.OrdinalIgnoreCase) < 0) return false;
            return true;
        }

        private bool FilterRuleItem(object obj)
        {
            RuleEntry r = obj as RuleEntry;
            if (r == null) return false;
            if (string.IsNullOrEmpty(_searchQuery)) return true;
            return (r.Rule != null && r.Rule.IndexOf(_searchQuery, StringComparison.OrdinalIgnoreCase) >= 0) ||
                   (r.Note != null && r.Note.IndexOf(_searchQuery, StringComparison.OrdinalIgnoreCase) >= 0);
        }

        public async void RefreshAsync(bool showToastWhenDone)
        {
            if (_isRefreshing) return;
            _isRefreshing = true;
            AnimateRefreshIcon();

            try
            {
                ScanSnapshot snap;
                if (_isDemoMode)
                {
                    snap = Scanner.BuildDemoSnapshot();
                }
                else
                {
                    List<RuleEntry> whiteCopy = _whiteRules.ToList();
                    List<RuleEntry> sysCopy = _sysProtectRules.ToList();
                    bool group = _settings.GroupByName;
                    snap = await Task.Run(delegate { return Scanner.Build(whiteCopy, sysCopy, group); });
                }

                HashSet<string> prevSelected = new HashSet<string>(
                    GridApps.SelectedItems.OfType<AppRow>().Select(x => x.Key));

                _rows = snap.Rows;
                _nameCounts = snap.NameCounts;

                _appCollection.Clear();
                for (int i = 0; i < _rows.Count; i++) _appCollection.Add(_rows[i]);

                _appView.Refresh();
                UpdateStats(snap);
                UpdateAllRuleMatches();
                UpdateFilteredInfo();

                if (prevSelected.Count > 0)
                {
                    foreach (AppRow r in _appCollection)
                    {
                        if (prevSelected.Contains(r.Key)) GridApps.SelectedItems.Add(r);
                    }
                }

                if (showToastWhenDone)
                {
                    ShowToast(Loc.F("ToastRefreshedFmt", snap.TotalApps, snap.KillableApps), "Info");
                }

                if (!string.IsNullOrEmpty(_snapshotPath))
                {
                    CaptureSnapshotAndExit();
                }
                else if (_lastTotalApps > 0 && !_didStartupTrim)
                {
                    _didStartupTrim = true;
                    NativeMethods.TrimWorkingSet();
                }
            }
            finally
            {
                _isRefreshing = false;
            }
        }

        private void UpdateStats(ScanSnapshot snap)
        {
            bool animateRoll = string.IsNullOrEmpty(_snapshotPath) && (_lastTotalApps > 0 || _lastKillableApps > 0);
            if (animateRoll)
            {
                _rollRunningTimer = Motion.AnimateIntRoll(TxtStatRunning, _lastTotalApps, snap.TotalApps, 240, _rollRunningTimer);
                _rollKillTimer = Motion.AnimateIntRoll(TxtStatKillable, _lastKillableApps, snap.KillableApps, 240, _rollKillTimer);
                _rollMemTimer = Motion.AnimateBytesRoll(TxtStatMem, _lastKillableMem, snap.KillableMemory, 260, _rollMemTimer);
            }
            else
            {
                TxtStatRunning.Text = snap.TotalApps.ToString();
                TxtStatKillable.Text = snap.KillableApps.ToString();
                TxtStatMem.Text = Fmt.Bytes(snap.KillableMemory);
            }

            _lastTotalApps = snap.TotalApps;
            _lastKillableApps = snap.KillableApps;
            _lastKillableMem = snap.KillableMemory;

            TxtStatRunningSub.Text = Loc.F("StatRunningSubFmt", snap.TotalProcesses);
            TxtNavRunningCount.Text = snap.TotalApps.ToString();

            TxtStatKillableSub.Text = snap.KillableApps > 0 ? Loc.F("StatKillableSubFmt", snap.KillableProcesses) : Loc.T("StatKillableClean");
            TxtBtnKillableCount.Text = snap.KillableApps.ToString();

            TxtStatMemSub.Text = snap.KillableMemory > 0 ? Loc.T("StatMemSubReleasable") : Loc.T("StatMemSubNone");

            UpdateSidebarBadges();
        }

        private void UpdateSidebarBadges()
        {
            int activeWhite = _whiteRules.Count(r => r.Enabled);
            int activeSys = _sysProtectRules.Count(r => r.Enabled);
            if (TxtNavWhiteCount != null) TxtNavWhiteCount.Text = activeWhite.ToString();
            if (TxtNavSysCount != null) TxtNavSysCount.Text = activeSys.ToString();
            if (TxtStatRules != null) TxtStatRules.Text = (activeWhite + activeSys).ToString();
            if (TxtStatRulesSub != null) TxtStatRulesSub.Text = Loc.F("StatRulesSubFmt", activeWhite, activeSys);
        }

        private void UpdateAllRuleMatches()
        {
            UpdateMatchTexts(_whiteRules);
            UpdateMatchTexts(_deepKeepRules);
            UpdateMatchTexts(_sysProtectRules);
            if (_whiteView != null) _whiteView.Refresh();
            if (_deepKeepView != null) _deepKeepView.Refresh();
            if (_sysProtectView != null) _sysProtectView.Refresh();
        }

        private void UpdateMatchTexts(List<RuleEntry> list)
        {
            for (int i = 0; i < list.Count; i++)
            {
                RuleEntry r = list[i];
                if (!r.Enabled)
                {
                    r.MatchCount = 0;
                    r.MatchText = Loc.T("MatchDisabled");
                    continue;
                }
                int matchedProcs = 0;
                foreach (KeyValuePair<string, int> kv in _nameCounts)
                {
                    if (RuleMatcher.IsSingleRuleMatch(kv.Key, r.Rule)) matchedProcs += kv.Value;
                }
                r.MatchCount = matchedProcs;
                r.MatchText = matchedProcs > 0 ? Loc.F("MatchRunningFmt", matchedProcs) : Loc.T("MatchNotRunning");
            }
        }

        private void UpdateFilteredInfo()
        {
            int shown = _appView.Cast<object>().Count();
            int sel = GridApps.SelectedItems.Count;
            TxtResultInfo.Text = sel > 0
                ? Loc.F("ResultCountSelectedFmt", shown, _rows.Count, sel)
                : Loc.F("ResultCountFmt", shown, _rows.Count);
            EmptyRunning.Visibility = shown == 0 ? Visibility.Visible : Visibility.Collapsed;
            UpdateAppSelectionButtons();
        }

        private void UpdateAppSelectionButtons()
        {
            List<AppRow> sel = GridApps.SelectedItems.OfType<AppRow>().ToList();
            BtnKillSelected.IsEnabled = sel.Any(x => x.Kind != "System");
            BtnAddWhiteSelected.IsEnabled = sel.Any(x => x.Kind == "Kill");
            BtnRemWhiteSelected.IsEnabled = sel.Any(x => x.Kind == "White");
        }

        // ==================== 进程与规则交互 ====================
        private void OnGridAppsButtonClick(object sender, RoutedEventArgs e)
        {
            Button btn = e.OriginalSource as Button;
            if (btn == null || btn.Uid != "RowKillBtn") return;
            AppRow row = btn.Tag as AppRow;
            if (row != null) KillRowsWithPrompt(new List<AppRow> { row });
            e.Handled = true;
        }

        private void KillSelectedApps()
        {
            List<AppRow> sel = GridApps.SelectedItems.OfType<AppRow>().ToList();
            if (sel.Count > 0) KillRowsWithPrompt(sel);
        }

        private async void KillRowsWithPrompt(List<AppRow> targetRows)
        {
            List<AppRow> killable = targetRows.Where(x => x.Kind != "System").ToList();
            if (killable.Count == 0)
            {
                ShowToast(Loc.T("ToastAllSysProtected"), "Warn");
                return;
            }

            bool hasWhite = killable.Any(x => x.Kind == "White");
            if (hasWhite || killable.Count >= 3)
            {
                string detail = string.Join("\n", killable.Take(12).Select(x => Loc.F("ConfirmKillDetailFmt", x.Name, x.Count, x.DisplayMemory, x.StatusText)));
                if (killable.Count > 12) detail += Loc.F("ConfirmKillMoreFmt", killable.Count - 12);
                int ans = ConfirmModal.Show(Win, "Danger",
                    hasWhite ? Loc.T("ConfirmKillWhiteTitle") : Loc.F("ConfirmKillMultiTitleFmt", killable.Count),
                    Loc.T("ConfirmKillMsg"), detail, new[] { Loc.T("BtnConfirmKill"), Loc.T("Cancel") }, 1);
                if (ans != 0) return;
            }

            List<Tuple<string, string>> relaunchTargets = killable
                .Where(x => !string.IsNullOrEmpty(x.ExePath) && File.Exists(x.ExePath))
                .Select(x => Tuple.Create(x.Name, x.ExePath))
                .GroupBy(x => x.Item2, StringComparer.OrdinalIgnoreCase)
                .Select(g => g.First())
                .Take(3)
                .ToList();

            List<int> pids = killable.SelectMany(x => x.Pids).Distinct().ToList();
            TaskCompletionSource<bool> animDone = new TaskCompletionSource<bool>();
            Motion.AnimateRowsFadeOut(GridApps, killable.Cast<object>().ToList(), delegate { animDone.TrySetResult(true); });
            await animDone.Task;

            int killed = await Task.Run(delegate
            {
                int k = 0;
                for (int i = 0; i < pids.Count; i++) if (CleanerEngine.KillPid(pids[i])) k++;
                Thread.Sleep(160);
                return k;
            });

            if (relaunchTargets.Count > 0)
            {
                ShowToastWithAction(Loc.F("ToastKilledCountFmt", killed), "Success", Loc.T("BtnUndoRelaunch"), delegate
                {
                    RelaunchKilledApps(relaunchTargets);
                });
            }
            else
            {
                ShowToast(Loc.F("ToastKilledCountFmt", killed), "Success");
            }
            RefreshAsync(false);
        }

        private void RelaunchKilledApps(List<Tuple<string, string>> targets)
        {
            List<string> okNames = new List<string>();
            List<string> failNames = new List<string>();
            for (int i = 0; i < targets.Count; i++)
            {
                try
                {
                    using (Process p = Process.Start(new ProcessStartInfo
                    {
                        FileName = targets[i].Item2,
                        WorkingDirectory = System.IO.Path.GetDirectoryName(targets[i].Item2),
                        UseShellExecute = true
                    })) { }
                    okNames.Add(targets[i].Item1);
                }
                catch
                {
                    failNames.Add(targets[i].Item1);
                }
            }
            if (okNames.Count > 0) ShowToast(Loc.F("ToastRelaunchedFmt", string.Join(", ", okNames)), "Success");
            else if (failNames.Count > 0) ShowToast(Loc.F("ToastRelaunchFailFmt", string.Join(", ", failNames)), "Warn");
            RefreshAsync(false);
        }

        private void OnGridAppsDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (IsInsideInteractivePart(e.OriginalSource as DependencyObject, GridApps)) return;
            AppRow row = GridApps.SelectedItem as AppRow;
            if (row == null) return;
            if (row.Kind == "System")
            {
                ShowToast(Loc.F("ToastRowSysProtectedFmt", row.Name), "Info");
                return;
            }
            if (row.Kind == "Kill") AddRowsToWhitelistInternal(new List<AppRow> { row });
            else RemoveRowsFromWhitelistInternal(new List<AppRow> { row });
        }

        // 规则与常驻恢复清单管理详见 src/RuleManagement.cs
        // 清理执行、电源控制、右键菜单、快捷键与滑动多选详见 src/CleanActions.cs

        // ==================== 主题、Toast、托盘与截图 ====================
        public void ToggleTheme()
        {
            bool nextDark = !_settings.IsDark;
            _settings.Theme = nextDark ? "Dark" : "Light";
            _settings.Save();
            Motion.AnimateThemeCrossfade(RootGrid, ThemeCrossfadeOverlay, delegate
            {
                ThemeManager.Apply(nextDark);
                ThemeManager.ApplyWindowChrome(_hwnd, nextDark);
                UpdateThemeIcon();
            });
            ShowToast(nextDark ? Loc.T("ToastThemeDark") : Loc.T("ToastThemeLight"), "Info");
        }

        private void UpdateThemeIcon()
        {
            if (TxtThemeGlyph != null)
            {
                TxtThemeGlyph.Text = _settings.IsDark ? "\uE706" : "\uE708";
            }
        }

        public void ForceExitApplication()
        {
            _isExiting = true;
            CleanupResources();
            Application.Current.Shutdown();
        }

        public void ShowToast(string text, string kind)
        {
            ShowToastWithAction(text, kind, null, null);
        }

        public void ShowToastWithAction(string text, string kind, string actionLabel, Action onAction)
        {
            if (ToastBorder == null) return;
            ToastText.Text = text ?? "";
            _toastActionCallback = onAction;
            if (BtnToastAction != null)
            {
                if (!string.IsNullOrEmpty(actionLabel) && onAction != null)
                {
                    BtnToastAction.Content = actionLabel;
                    BtnToastAction.Visibility = Visibility.Visible;
                }
                else
                {
                    BtnToastAction.Visibility = Visibility.Collapsed;
                }
            }

            if (kind == "Success")
            {
                ToastIcon.Text = "\uE73E";
                ToastIcon.SetResourceReference(TextBlock.ForegroundProperty, "SuccessBrush");
            }
            else if (kind == "Warn")
            {
                ToastIcon.Text = "\uE7BA";
                ToastIcon.SetResourceReference(TextBlock.ForegroundProperty, "WarningBrush");
            }
            else
            {
                ToastIcon.Text = "\uE946";
                ToastIcon.SetResourceReference(TextBlock.ForegroundProperty, "AccentBrush");
            }

            ToastBorder.Visibility = Visibility.Visible;
            CubicEase ease = new CubicEase { EasingMode = EasingMode.EaseOut };
            ToastBorder.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(180)) { EasingFunction = ease });
            ToastTransform.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(12, 0, TimeSpan.FromMilliseconds(200)) { EasingFunction = ease });

            if (_toastTimer == null)
            {
                _toastTimer = new DispatcherTimer();
                _toastTimer.Tick += delegate { _toastTimer.Stop(); HideToast(); };
            }
            _toastTimer.Interval = TimeSpan.FromMilliseconds(onAction != null ? 4500 : 2800);
            _toastTimer.Stop();
            _toastTimer.Start();
        }

        private void HideToast()
        {
            DoubleAnimation fade = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(160));
            fade.Completed += delegate
            {
                ToastBorder.Visibility = Visibility.Collapsed;
                _toastActionCallback = null;
            };
            ToastBorder.BeginAnimation(UIElement.OpacityProperty, fade);
            ToastTransform.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(0, 8, TimeSpan.FromMilliseconds(160)));
        }

        private void SetupTrayIcon()
        {
            // 懒加载 TrayMenuWindow：仅在真正右键托盘图标时再实例化
            _trayIcon = new System.Windows.Forms.NotifyIcon
            {
                Text = UiText.TrayTooltip(_settings.HotkeyPreset),
                Icon = Fmt.LoadTrayIcon(),
                Visible = true
            };
            _trayIcon.MouseClick += delegate(object s, System.Windows.Forms.MouseEventArgs e)
            {
                if (e.Button == System.Windows.Forms.MouseButtons.Left) ShowMainWindow();
                else if (e.Button == System.Windows.Forms.MouseButtons.Right)
                {
                    if (_trayMenuWin == null) _trayMenuWin = new TrayMenuWindow(this);
                    _trayMenuWin.ShowAtCursor();
                }
            };
        }

        public void ShowMainWindow()
        {
            bool wasHidden = !Win.IsVisible || Win.WindowState == WindowState.Minimized;
            Win.ShowInTaskbar = true;
            Win.Visibility = Visibility.Visible;
            Win.Show();
            if (Win.WindowState == WindowState.Minimized) Win.WindowState = WindowState.Normal;
            if (wasHidden) Motion.AnimateWindowEnter(RootGrid);
            Win.Activate();
            if (_hwnd != IntPtr.Zero) NativeMethods.SetForegroundWindow(_hwnd);
            if (_currentPage == "running")
            {
                ResumeBackgroundActivity();
                RefreshAsync(false);
            }
        }

        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == NativeMethods.WM_HOTKEY && wParam.ToInt32() == HOTKEY_ID)
            {
                PerformOneClickClean(true, false);
                handled = true;
            }
            else if (WM_SHOW_EXISTING != 0 && msg == (int)WM_SHOW_EXISTING)
            {
                ShowMainWindow();
                handled = true;
            }
            else if (WM_DEEP_CLEAN != 0 && msg == (int)WM_DEEP_CLEAN)
            {
                PerformOneClickClean(true, true);
                handled = true;
            }
            else if (WM_ONEKEY_CLEAN != 0 && msg == (int)WM_ONEKEY_CLEAN)
            {
                PerformOneClickClean(true, false);
                handled = true;
            }
            else if (msg == NativeMethods.WM_SETTINGCHANGE || msg == NativeMethods.WM_THEMECHANGED)
            {
                if (string.Equals(_settings.Theme, "System", StringComparison.OrdinalIgnoreCase))
                {
                    bool isDark = _settings.IsDark;
                    ThemeManager.Apply(isDark);
                    ThemeManager.ApplyWindowChrome(_hwnd, isDark);
                    UpdateThemeIcon();
                }
            }
            return IntPtr.Zero;
        }

        private void CleanupResources()
        {
            PauseBackgroundActivity();
            if (_hwnd != IntPtr.Zero)
            {
                try { NativeMethods.UnregisterHotKey(_hwnd, HOTKEY_ID); } catch { }
            }
            if (_trayMenuWin != null) { try { _trayMenuWin.Close(); } catch { } _trayMenuWin = null; }
            if (_trayIcon != null) { try { _trayIcon.Visible = false; _trayIcon.Dispose(); } catch { } _trayIcon = null; }
        }

        private void CaptureSnapshotAndExit()
        {
            Win.Dispatcher.BeginInvoke(DispatcherPriority.ContextIdle, new Action(delegate
            {
                try
                {
                    string pageLower = (_snapshotPage ?? "").ToLowerInvariant();
                    if (pageLower == "tray")
                    {
                        TrayMenuWindow tm = new TrayMenuWindow(this);
                        tm.Left = -10000;
                        tm.Top = -10000;
                        tm.Show();
                        tm.UpdateLayout();
                        FrameworkElement content = tm.Content as FrameworkElement;
                        if (content != null)
                        {
                            double wDip = tm.ActualWidth > 50 ? tm.ActualWidth + 32 : 300;
                            double hDip = tm.ActualHeight > 50 ? tm.ActualHeight + 32 : 420;
                            RenderElementWithWallpaper(content, wDip, hDip, 16, 16, _snapshotPath, _settings.IsDark);
                        }
                        tm.Close();
                    }
                    else if (pageLower == "power-dialog" || pageLower == "powerdialog")
                    {
                        Window dlg = (Window)App.LoadXaml("PowerDialog.xaml");
                        string preLabel = _settings.ShutdownPreAction == "DeepClean" ? Loc.T("PowerPreDeep")
                            : (_settings.ShutdownPreAction == "OneClickClean" ? Loc.T("PowerPreOneClick")
                            : (_settings.ShutdownPreAction == "FoldersOnly" ? Loc.T("PowerPreFolders") : Loc.T("PowerPreNone")));
                        ((TextBlock)dlg.FindName("TxtPolicySummary")).Text = Loc.F("PowerSummaryFmt",
                            preLabel, _settings.ShutdownCountdownSec, _settings.ShutdownForceFlag ? Loc.T("PowerForceFlagOn") : Loc.T("PowerForceFlagOff"));
                        ((TextBlock)dlg.FindName("TxtPowerTitle")).Text = Loc.T("PowerTitlePower");
                        ((TextBlock)dlg.FindName("TxtPowerSubtitle")).Text = Loc.T("PowerSubPower");
                        dlg.Left = -10000;
                        dlg.Top = -10000;
                        dlg.Show();
                        dlg.UpdateLayout();
                        FrameworkElement content = dlg.Content as FrameworkElement;
                        if (content != null)
                        {
                            double wDip = dlg.ActualWidth > 100 ? dlg.ActualWidth : 620;
                            double hDip = dlg.ActualHeight > 100 ? dlg.ActualHeight : 420;
                            RenderElementWithWallpaper(content, wDip, hDip, 0, 0, _snapshotPath, _settings.IsDark);
                        }
                        dlg.Close();
                    }
                    else
                    {
                        FrameworkElement content = Win.Content as FrameworkElement;
                        if (content != null)
                        {
                            double wDip = Win.ActualWidth > 100 ? Win.ActualWidth : 1260;
                            double hDip = Win.ActualHeight > 100 ? Win.ActualHeight : 800;
                            RenderElementWithWallpaper(content, wDip, hDip, 0, 0, _snapshotPath, _settings.IsDark);
                        }
                    }
                }
                catch (Exception ex)
                {
                    try { File.WriteAllText(System.IO.Path.Combine(App.BaseDir, "src", "snap_err.txt"), ex.ToString()); } catch { }
                }
                finally
                {
                    _isExiting = true;
                    Win.Close();
                    Application.Current.Shutdown();
                }
            }));
        }

        private static void RenderElementWithWallpaper(FrameworkElement content, double wDip, double hDip, double offsetX, double offsetY, string outPath, bool isDark)
        {
            DrawingVisual dv = new DrawingVisual();
            using (DrawingContext dc = dv.RenderOpen())
            {
                LinearGradientBrush wall = isDark
                    ? new LinearGradientBrush(Color.FromRgb(18, 24, 38), Color.FromRgb(10, 12, 20), 45)
                    : new LinearGradientBrush(Color.FromRgb(226, 234, 246), Color.FromRgb(242, 246, 252), 45);
                dc.DrawRectangle(wall, null, new Rect(0, 0, wDip, hDip));
                bool mirrorRtl = content.FlowDirection == FlowDirection.RightToLeft;
                if (mirrorRtl)
                {
                    dc.PushTransform(new ScaleTransform(-1, 1, wDip / 2.0, 0));
                }
                VisualBrush vb = new VisualBrush(content) { Stretch = Stretch.None };
                dc.DrawRectangle(vb, null, new Rect(offsetX, offsetY, wDip - offsetX * 2, hDip - offsetY * 2));
                if (mirrorRtl)
                {
                    dc.Pop();
                }
            }

            RenderTargetBitmap rtb = new RenderTargetBitmap((int)Math.Ceiling(wDip), (int)Math.Ceiling(hDip), 96, 96, PixelFormats.Pbgra32);
            rtb.Render(dv);
            PngBitmapEncoder enc = new PngBitmapEncoder();
            enc.Frames.Add(BitmapFrame.Create(rtb));
            using (FileStream fs = new FileStream(outPath, FileMode.Create, FileAccess.Write))
            {
                enc.Save(fs);
            }
        }
    }
}
