using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace Cleaner
{
    public partial class MainController
    {
        // ==================== 一键清理、深度清理、电源控制与恢复常驻 ====================
        public async void PerformOneClickClean(bool isSilentHotkey, bool isDeep)
        {
            if (_isCleaning) return;

            if (!isSilentHotkey && !isDeep && _settings.OneClickConfirm)
            {
                List<AppRow> killTargets = _rows.Where(x => x.Kind == "Kill").ToList();
                if (killTargets.Count == 0)
                {
                    ShowToast(Loc.T("ToastNoKillTargets"), "Info");
                    return;
                }
                string preview = string.Join("\n", killTargets.Take(12).Select(x => string.Format("• {0} ({1})", x.Name, x.DisplayMemory)));
                if (killTargets.Count > 12) preview += Loc.F("ConfirmCleanMoreFmt", killTargets.Count);
                int ans = ConfirmModal.Show(Win, "Danger",
                    Loc.F("ConfirmOneClickTitleFmt", killTargets.Count),
                    _settings.OneClickKillMode == "GracefulFirst"
                        ? Loc.F("ConfirmOneClickGracefulFmt", _settings.OneClickGracefulWaitMs)
                        : Loc.T("ConfirmOneClickForce"),
                    preview, new[] { Loc.T("BtnCleanNow"), Loc.T("Cancel") }, 0);
                if (ans != 0) return;
            }

            _isCleaning = true;
            BtnCleanAll.IsEnabled = false;

            try
            {
                bool closeFolders = isDeep ? _settings.DeepCloseFolders : _settings.OneClickCloseFolders;
                if (closeFolders) CleanerEngine.CloseFolderWindows();

                List<RuleEntry> whiteCopy = _whiteRules.ToList();
                List<RuleEntry> deepCopy = _deepKeepRules.ToList();
                List<RuleEntry> sysCopy = _sysProtectRules.ToList();
                AppSettings stCopy = _settings;

                CleanResult res = await Task.Run(delegate
                {
                    CleanResult cr = CleanerEngine.CleanWithCustomPolicy(whiteCopy, deepCopy, sysCopy, stCopy, isDeep);
                    Thread.Sleep(200);
                    return cr;
                });

                string msg = Loc.F("CleanResultFmt",
                    isDeep ? Loc.T("CleanLabelDeep") : Loc.T("CleanLabelOneClick"),
                    res.KilledApps, res.KilledProcesses, Fmt.Bytes(res.FreedBytes));

                if (isSilentHotkey && !Win.IsVisible && _trayIcon != null)
                {
                    _trayIcon.ShowBalloonTip(2500, isDeep ? Loc.T("BalloonDeepDone") : Loc.T("BalloonOneClickDone"), msg, System.Windows.Forms.ToolTipIcon.Info);
                }
                else
                {
                    ShowToast(msg, "Success");
                }

                RefreshAsync(false);
            }
            finally
            {
                BtnCleanAll.IsEnabled = true;
                _isCleaning = false;
            }
        }

        public void PerformDeepCleanInteractive()
        {
            if (!_settings.DeepConfirm)
            {
                PerformOneClickClean(false, true);
                return;
            }
            PowerActionModal.ShowPowerOrDeepClean(Win, "DeepClean", this);
        }

        public void PerformPowerMenuInteractive()
        {
            PowerActionModal.ShowPowerOrDeepClean(Win, "Power", this);
        }

        public async void ExecuteSystemPowerAction(bool isReboot, bool useCustomPreClean)
        {
            if (_isCleaning) return;
            _isCleaning = true;

            try
            {
                ShowToast(isReboot ? Loc.T("ToastPowerRebooting") : Loc.T("ToastPowerShuttingDown"), "Warn");

                if (useCustomPreClean)
                {
                    string pre = _settings.ShutdownPreAction ?? "DeepClean";
                    if (pre.Equals("DeepClean", StringComparison.OrdinalIgnoreCase))
                    {
                        if (_settings.DeepCloseFolders) CleanerEngine.CloseFolderWindows();
                        List<RuleEntry> w = _whiteRules.ToList();
                        List<RuleEntry> d = _deepKeepRules.ToList();
                        List<RuleEntry> s = _sysProtectRules.ToList();
                        await Task.Run(delegate { CleanerEngine.CleanWithCustomPolicy(w, d, s, _settings, true); });
                    }
                    else if (pre.Equals("OneClickClean", StringComparison.OrdinalIgnoreCase))
                    {
                        if (_settings.OneClickCloseFolders) CleanerEngine.CloseFolderWindows();
                        List<RuleEntry> w = _whiteRules.ToList();
                        List<RuleEntry> d = _deepKeepRules.ToList();
                        List<RuleEntry> s = _sysProtectRules.ToList();
                        await Task.Run(delegate { CleanerEngine.CleanWithCustomPolicy(w, d, s, _settings, false); });
                    }
                    else if (pre.Equals("FoldersOnly", StringComparison.OrdinalIgnoreCase))
                    {
                        CleanerEngine.CloseFolderWindows();
                    }

                    if (_settings.ShutdownWaitAfterCleanMs > 0)
                    {
                        await Task.Delay(_settings.ShutdownWaitAfterCleanMs);
                    }
                }

                _isExiting = true;
                CleanupResources();

                string args = (isReboot ? "/r" : "/s") + (_settings.ShutdownForceFlag ? " /f" : "") + " /t 0";
                using (Process p = new Process())
                {
                    p.StartInfo.FileName = "shutdown.exe";
                    p.StartInfo.Arguments = args;
                    p.StartInfo.CreateNoWindow = true;
                    p.StartInfo.UseShellExecute = false;
                    p.Start();
                }

                Application.Current.Shutdown();
            }
            catch (Exception ex)
            {
                _isCleaning = false;
                ShowToast(Loc.F("ToastPowerFailFmt", ex.Message), "Warn");
            }
        }

        public void ForceExitForSystemShutdown()
        {
            _isExiting = true;
            CleanupResources();
        }

        public async void PerformRestoreInteractive()
        {
            BtnRestoreAll.IsEnabled = false;
            ShowToast(Loc.T("ToastRestoring"), "Info");
            try
            {
                List<ResidentAppEntry> copy = _residentApps.ToList();
                int delayMs = _settings.ResidentLaunchDelayMs;
                RestoreReport report = await Task.Run(delegate
                {
                    RestoreReport rep = CleanerEngine.RestoreResidentApps(copy, delayMs);
                    Thread.Sleep(350);
                    return rep;
                });

                if (report.FailedDetails.Count > 0)
                {
                    ShowToast(Loc.F("ToastRestoredFailFmt", report.LaunchedCount, report.FailedDetails.Count, report.FailedDetails.Count), "Warn");
                    if (Win.IsVisible)
                    {
                        ConfirmModal.Show(Win, "Info", Loc.T("RestoreFailTitle"), Loc.T("RestoreFailMsg"),
                            string.Join("\n", report.FailedDetails), new[] { Loc.T("BtnGotIt") }, 0);
                    }
                }
                else if (report.LaunchedCount == 0 && report.AlreadyRunningCount == 0)
                {
                    ShowToast(Loc.T("ToastRestoredNone"), "Info");
                }
                else if (report.AlreadyRunningCount > 0)
                {
                    ShowToast(Loc.F("ToastRestoredFullFmt", report.LaunchedCount, report.AlreadyRunningCount), "Success");
                }
                else
                {
                    ShowToast(Loc.F("ToastRestoredFmt", report.LaunchedCount), "Success");
                }
                RefreshAsync(false);
            }
            finally
            {
                BtnRestoreAll.IsEnabled = true;
            }
        }

        // ==================== 右键菜单、左键滑动多选、键盘快捷键 ====================
        private void SetupContextMenus()
        {
            ContextMenu cm = new ContextMenu();
            cm.Items.Add(CreateMenuItem(Loc.T("CtxKillSelected"), "\uE711", "Delete", delegate { KillSelectedApps(); }));
            cm.Items.Add(new Separator());
            cm.Items.Add(CreateMenuItem(Loc.T("CtxAddWhite"), "\uE83D", "", delegate { AddSelectedAppsToWhitelist(); }));
            cm.Items.Add(CreateMenuItem(Loc.T("CtxRemWhite"), "\uE738", "", delegate { RemoveSelectedAppsFromWhitelist(); }));
            cm.Items.Add(CreateMenuItem(Loc.T("CtxAddDeepKeep"), "\uE74D", "", delegate
            {
                List<AppRow> sel = GridApps.SelectedItems.OfType<AppRow>().ToList();
                if (sel.Count > 0) AddRowsToDeepKeep(sel);
            }));
            cm.Items.Add(new Separator());
            cm.Items.Add(CreateMenuItem(Loc.T("CtxAddSys"), "\uE72E", "", delegate
            {
                List<AppRow> sel = GridApps.SelectedItems.OfType<AppRow>().ToList();
                if (sel.Count > 0) AddRowsToSysProtect(sel);
            }));
            cm.Items.Add(CreateMenuItem(Loc.T("CtxDisableSys"), "\uE785", "", delegate
            {
                List<AppRow> sel = GridApps.SelectedItems.OfType<AppRow>().ToList();
                if (sel.Count > 0) RemoveRowsFromSysProtect(sel);
            }));
            cm.Items.Add(new Separator());
            cm.Items.Add(CreateMenuItem(Loc.T("CtxCopyInfo"), "\uE8C8", "Ctrl+C", delegate { CopySelectedToClipboard(); }));
            cm.Items.Add(CreateMenuItem(Loc.T("CtxOpenLocation"), "\uE8B7", "", delegate { OpenSelectedFileLocation(); }));
            GridApps.ContextMenu = cm;
        }

        private MenuItem CreateMenuItem(string header, string glyph, string gesture, Action onClick)
        {
            MenuItem mi = new MenuItem { Header = header, InputGestureText = gesture };
            TextBlock tb = new TextBlock { FontFamily = (FontFamily)Application.Current.FindResource("IconFont"), Text = glyph, FontSize = 13 };
            tb.SetResourceReference(TextBlock.ForegroundProperty, "SubTextBrush");
            mi.Icon = tb;
            mi.Click += delegate { onClick(); };
            return mi;
        }

        private void CopySelectedToClipboard()
        {
            List<AppRow> sel = GridApps.SelectedItems.OfType<AppRow>().ToList();
            if (sel.Count == 0) return;
            string text = string.Join("\r\n", sel.Select(x => string.Format("{0}\tPID:{1}\tCPU:{2}\t{3}\t{4}\t{5}", x.Name, x.FirstPid, x.CpuText, x.DisplayMemory, x.StatusText, x.ExePath)));
            try { Clipboard.SetText(text); ShowToast(Loc.F("ToastCopiedFmt", sel.Count), "Info"); } catch { }
        }

        private void OpenSelectedFileLocation()
        {
            AppRow row = GridApps.SelectedItem as AppRow;
            if (row == null || string.IsNullOrEmpty(row.ExePath) || !File.Exists(row.ExePath))
            {
                ShowToast(Loc.T("ToastNoExePath"), "Warn");
                return;
            }
            try { Process.Start("explorer.exe", "/select,\"" + row.ExePath + "\""); } catch { }
        }

        private void OnWindowPreviewKeyDown(object sender, KeyEventArgs e)
        {
            ModifierKeys mods = Keyboard.Modifiers;
            bool ctrl = (mods & ModifierKeys.Control) == ModifierKeys.Control;
            bool inTextBox = Keyboard.FocusedElement is TextBox;

            if (e.Key == Key.F5) { RefreshAsync(true); e.Handled = true; return; }
            if (ctrl && e.Key == Key.F) { TxtSearch.Focus(); TxtSearch.SelectAll(); e.Handled = true; return; }
            if (ctrl && e.Key == Key.T) { ToggleTheme(); e.Handled = true; return; }
            if (e.Key == Key.Escape && !string.IsNullOrEmpty(TxtSearch.Text)) { TxtSearch.Text = ""; e.Handled = true; return; }
            if (inTextBox) return;

            if (ctrl && e.Key == Key.C && _currentPage == "running") { CopySelectedToClipboard(); e.Handled = true; return; }
            if ((e.Key == Key.Delete || (ctrl && e.Key == Key.D)))
            {
                if (_currentPage == "running") { KillSelectedApps(); e.Handled = true; }
                else if (_currentPage == "whitelist") { DeleteSelectedWhiteRules(); e.Handled = true; }
                else if (_currentPage == "sysprotect") { DeleteSelectedSysRules(); e.Handled = true; }
            }
        }

        private void AttachSlideMultiSelect(DataGrid grid)
        {
            bool dragging = false;
            int anchorIdx = -1;
            HashSet<object> keepExisting = null;

            grid.PreviewMouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e)
            {
                DependencyObject dep = e.OriginalSource as DependencyObject;
                if (IsInsideInteractivePart(dep, grid)) return;
                DataGridRow row = FindVisualParent<DataGridRow>(dep);
                if (row == null) return;

                int idx = grid.Items.IndexOf(row.Item);
                if (idx < 0) return;

                bool ctrl = (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control;
                bool shift = (Keyboard.Modifiers & ModifierKeys.Shift) == ModifierKeys.Shift;
                if (shift) return;

                dragging = true;
                anchorIdx = idx;
                keepExisting = ctrl ? new HashSet<object>(grid.SelectedItems.Cast<object>()) : new HashSet<object>();
            };

            grid.PreviewMouseMove += delegate(object s, MouseEventArgs e)
            {
                if (!dragging || e.LeftButton != MouseButtonState.Pressed) { dragging = false; return; }
                DependencyObject dep = e.OriginalSource as DependencyObject;
                DataGridRow row = FindVisualParent<DataGridRow>(dep);
                if (row == null) return;
                int currIdx = grid.Items.IndexOf(row.Item);
                if (currIdx < 0) return;

                int lo = Math.Min(anchorIdx, currIdx);
                int hi = Math.Max(anchorIdx, currIdx);
                grid.SelectedItems.Clear();
                if (keepExisting != null)
                {
                    foreach (object k in keepExisting) grid.SelectedItems.Add(k);
                }
                for (int i = lo; i <= hi; i++)
                {
                    object item = grid.Items[i];
                    if (!grid.SelectedItems.Contains(item)) grid.SelectedItems.Add(item);
                }
            };

            grid.PreviewMouseLeftButtonUp += delegate { dragging = false; };
            grid.MouseLeave += delegate { if (Mouse.LeftButton != MouseButtonState.Pressed) dragging = false; };
        }

        private static bool IsInsideInteractivePart(DependencyObject dep, DependencyObject stopAt)
        {
            DependencyObject curr = dep;
            while (curr != null && curr != stopAt)
            {
                if (curr is ButtonBase || curr is ScrollBar || curr is Thumb || curr is DataGridColumnHeader) return true;
                curr = VisualTreeHelper.GetParent(curr);
            }
            return false;
        }

        private static T FindVisualParent<T>(DependencyObject d) where T : DependencyObject
        {
            DependencyObject curr = d;
            while (curr != null)
            {
                if (curr is T) return (T)curr;
                curr = VisualTreeHelper.GetParent(curr);
            }
            return null;
        }
    }
}
