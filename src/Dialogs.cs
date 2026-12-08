using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Threading;

namespace Cleaner
{
    public static class ConfirmModal
    {
        public static int Show(Window owner, string kind, string title, string message, string detailText, string[] buttons, int defaultIndex)
        {
            Window dlg = (Window)App.LoadXaml("Dialog.xaml");
            if (owner != null && owner.IsVisible)
            {
                dlg.Owner = owner;
                dlg.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            }
            else
            {
                dlg.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            }

            Motion.AttachDialogAnimations(dlg);

            Border badge = (Border)dlg.FindName("IconBadge");
            TextBlock glyph = (TextBlock)dlg.FindName("IconGlyph");
            TextBlock txtTitle = (TextBlock)dlg.FindName("TxtTitle");
            TextBlock txtMsg = (TextBlock)dlg.FindName("TxtMessage");
            Border detailBox = (Border)dlg.FindName("DetailBox");
            TextBlock txtDetail = (TextBlock)dlg.FindName("TxtDetail");
            WrapPanel btnPanel = (WrapPanel)dlg.FindName("BtnPanel");

            txtTitle.Text = title ?? "";
            txtMsg.Text = message ?? "";

            if (kind == "Danger")
            {
                badge.SetResourceReference(Border.BackgroundProperty, "ChipKillBg");
                glyph.SetResourceReference(TextBlock.ForegroundProperty, "ChipKillFg");
                glyph.Text = "\uE7BA";
            }
            else if (kind == "Success")
            {
                badge.SetResourceReference(Border.BackgroundProperty, "ChipWhiteBg");
                glyph.SetResourceReference(TextBlock.ForegroundProperty, "ChipWhiteFg");
                glyph.Text = "\uE73E";
            }
            else
            {
                badge.SetResourceReference(Border.BackgroundProperty, "RowSelectBrush");
                glyph.SetResourceReference(TextBlock.ForegroundProperty, "AccentBrush");
                glyph.Text = "\uE946";
            }

            if (!string.IsNullOrEmpty(detailText))
            {
                detailBox.Visibility = Visibility.Visible;
                txtDetail.Text = detailText;
            }

            int result = -1;
            for (int i = 0; i < buttons.Length; i++)
            {
                int idx = i;
                Button b = new Button();
                b.Content = buttons[i];
                b.Height = 32;
                b.Padding = new Thickness(15, 0, 15, 0);
                b.Margin = new Thickness(8, 0, 0, 0);

                if (idx == 0 && kind == "Danger") b.Style = (Style)Application.Current.FindResource("BtnDanger");
                else if (idx == 0 && kind == "Info") b.Style = (Style)Application.Current.FindResource("BtnAccent");
                else b.Style = (Style)Application.Current.FindResource("BtnBase");

                if (idx == defaultIndex) b.IsDefault = true;
                if (idx == buttons.Length - 1) b.IsCancel = true;

                b.Click += delegate { result = idx; Motion.CloseDialogAnimated(dlg); };
                btnPanel.Children.Add(b);
            }

            dlg.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e)
            {
                if (e.ButtonState == MouseButtonState.Pressed && e.OriginalSource is DependencyObject)
                {
                    if (!Motion.IsDescendantOfButton((DependencyObject)e.OriginalSource))
                    {
                        try { dlg.DragMove(); } catch { }
                    }
                }
            };

            dlg.ShowDialog();
            return result;
        }
    }

    public static class RuleEditModal
    {
        public static bool ShowEditRule(Window owner, string title, string subtitle, ref string ruleVal, ref string noteVal)
        {
            Window dlg = (Window)App.LoadXaml("RuleEditDialog.xaml");
            if (owner != null && owner.IsVisible) dlg.Owner = owner;
            else dlg.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            Motion.AttachDialogAnimations(dlg);

            ((TextBlock)dlg.FindName("TxtEditTitle")).Text = title;
            ((TextBlock)dlg.FindName("TxtEditSub")).Text = subtitle;
            TextBox f1 = (TextBox)dlg.FindName("TxtField1");
            TextBox f2 = (TextBox)dlg.FindName("TxtField2");
            f1.Text = ruleVal ?? "";
            f2.Text = noteVal ?? "";

            bool saved = false;
            ((Button)dlg.FindName("BtnCloseEdit")).Click += delegate { Motion.CloseDialogAnimated(dlg); };
            ((Button)dlg.FindName("BtnEditCancel")).Click += delegate { Motion.CloseDialogAnimated(dlg); };
            ((Button)dlg.FindName("BtnEditSave")).Click += delegate
            {
                if (string.IsNullOrWhiteSpace(f1.Text)) return;
                saved = true;
                Motion.CloseDialogAnimated(dlg);
            };

            Grid header = (Grid)dlg.FindName("HeaderGrid");
            header.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e)
            {
                if (e.ButtonState == MouseButtonState.Pressed && !Motion.IsDescendantOfButton((DependencyObject)e.OriginalSource))
                {
                    try { dlg.DragMove(); } catch { }
                }
            };

            dlg.Loaded += delegate { f1.Focus(); f1.SelectAll(); };
            dlg.ShowDialog();

            if (saved)
            {
                ruleVal = f1.Text.Trim();
                noteVal = f2.Text.Trim();
            }
            return saved;
        }

        public static bool ShowEditResident(Window owner, ResidentAppEntry item)
        {
            Window dlg = (Window)App.LoadXaml("RuleEditDialog.xaml");
            if (owner != null && owner.IsVisible) dlg.Owner = owner;
            else dlg.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            Motion.AttachDialogAnimations(dlg);

            ((TextBlock)dlg.FindName("TxtEditTitle")).Text = Loc.T("EditResidentTitle");
            ((TextBlock)dlg.FindName("TxtEditSub")).Text = Loc.T("EditResidentSub");
            ((TextBlock)dlg.FindName("LblField1")).Text = Loc.T("EditResidentField1");
            ((TextBlock)dlg.FindName("LblField2")).Text = Loc.T("EditResidentField2");
            ((StackPanel)dlg.FindName("PanelExtraFields")).Visibility = Visibility.Visible;

            TextBox f1 = (TextBox)dlg.FindName("TxtField1");
            TextBox f2 = (TextBox)dlg.FindName("TxtField2");
            TextBox f3 = (TextBox)dlg.FindName("TxtField3");
            TextBox f4 = (TextBox)dlg.FindName("TxtField4");
            f1.Text = item.Name ?? "";
            f2.Text = item.Proc ?? "";
            f3.Text = item.Path ?? "";
            f4.Text = item.Args ?? "";

            bool saved = false;
            ((Button)dlg.FindName("BtnCloseEdit")).Click += delegate { Motion.CloseDialogAnimated(dlg); };
            ((Button)dlg.FindName("BtnEditCancel")).Click += delegate { Motion.CloseDialogAnimated(dlg); };
            ((Button)dlg.FindName("BtnEditSave")).Click += delegate
            {
                if (string.IsNullOrWhiteSpace(f1.Text) || string.IsNullOrWhiteSpace(f3.Text)) return;
                saved = true;
                Motion.CloseDialogAnimated(dlg);
            };

            Grid header = (Grid)dlg.FindName("HeaderGrid");
            header.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e)
            {
                if (e.ButtonState == MouseButtonState.Pressed && !Motion.IsDescendantOfButton((DependencyObject)e.OriginalSource))
                {
                    try { dlg.DragMove(); } catch { }
                }
            };

            dlg.ShowDialog();
            if (saved)
            {
                item.Name = f1.Text.Trim();
                item.Proc = f2.Text.Trim();
                item.Path = f3.Text.Trim();
                item.Args = f4.Text.Trim();
                item.IsUwp = item.Path.StartsWith("shell:", StringComparison.OrdinalIgnoreCase);
            }
            return saved;
        }
    }

    public static class PowerActionModal
    {
        public static void ShowPowerOrDeepClean(Window owner, string mode, MainController controller)
        {
            Window dlg = (Window)App.LoadXaml("PowerDialog.xaml");
            if (owner != null && owner.IsVisible)
            {
                dlg.Owner = owner;
                dlg.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            }
            else
            {
                dlg.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            }
            Motion.AttachDialogAnimations(dlg);

            AppSettings st = controller.Settings;

            Button btnCardCleanShutdown = (Button)dlg.FindName("BtnCardCleanShutdown");
            Button btnCardCleanReboot = (Button)dlg.FindName("BtnCardCleanReboot");
            Button btnCardJustClean = (Button)dlg.FindName("BtnCardJustClean");
            Button btnDirectShutdown = (Button)dlg.FindName("BtnDirectShutdown");
            Button btnDirectReboot = (Button)dlg.FindName("BtnDirectReboot");
            Button btnCancelPower = (Button)dlg.FindName("BtnCancelPower");
            Button btnCloseDlg = (Button)dlg.FindName("BtnCloseDlg");
            Button btnGotoStrategy = (Button)dlg.FindName("BtnGotoStrategy");

            TextBlock txtTitle = (TextBlock)dlg.FindName("TxtPowerTitle");
            TextBlock txtSubtitle = (TextBlock)dlg.FindName("TxtPowerSubtitle");
            TextBlock txtPolicySummary = (TextBlock)dlg.FindName("TxtPolicySummary");

            StackPanel panelActions = (StackPanel)dlg.FindName("PanelActions");
            Border panelCountdown = (Border)dlg.FindName("PanelCountdown");
            Grid footerBar = (Grid)dlg.FindName("FooterBar");
            TextBlock txtCdTitle = (TextBlock)dlg.FindName("TxtCountdownTitle");
            TextBlock txtCdSec = (TextBlock)dlg.FindName("TxtCountdownSec");
            Border cdFill = (Border)dlg.FindName("CountdownBarFill");
            Button btnAbortCd = (Button)dlg.FindName("BtnAbortCountdown");
            Button btnExecNow = (Button)dlg.FindName("BtnExecuteNow");

            string preLabel = st.ShutdownPreAction == "DeepClean" ? Loc.T("PowerPreDeep")
                : (st.ShutdownPreAction == "OneClickClean" ? Loc.T("PowerPreOneClick")
                : (st.ShutdownPreAction == "FoldersOnly" ? Loc.T("PowerPreFolders") : Loc.T("PowerPreNone")));
            txtPolicySummary.Text = Loc.F("PowerSummaryFmt",
                preLabel, st.ShutdownCountdownSec, st.ShutdownForceFlag ? Loc.T("PowerForceFlagOn") : Loc.T("PowerForceFlagOff"));

            if (string.Equals(mode, "DeepClean", StringComparison.OrdinalIgnoreCase))
            {
                txtTitle.Text = Loc.T("PowerTitleDeep");
                txtSubtitle.Text = st.DeepUseCustomKeepList
                    ? Loc.T("PowerSubDeepCustom")
                    : Loc.T("PowerSubDeepWhite");
                btnCardJustClean.Visibility = Visibility.Visible;
                btnDirectShutdown.Visibility = Visibility.Collapsed;
                btnDirectReboot.Visibility = Visibility.Collapsed;
            }
            else
            {
                txtTitle.Text = Loc.T("PowerTitlePower");
                txtSubtitle.Text = Loc.T("PowerSubPower");
                btnCardJustClean.Visibility = Visibility.Collapsed;
                btnDirectShutdown.Visibility = Visibility.Visible;
                btnDirectReboot.Visibility = Visibility.Visible;
            }

            DispatcherTimer cdTimer = null;
            Action pendingPowerExec = null;

            Action<bool, bool> startPowerWithOptionalCountdown = delegate(bool isReboot, bool useCustomPreClean)
            {
                pendingPowerExec = delegate
                {
                    dlg.Close();
                    controller.ExecuteSystemPowerAction(isReboot, useCustomPreClean);
                };

                if (st.ShutdownCountdownSec <= 0)
                {
                    pendingPowerExec();
                    return;
                }

                panelActions.Visibility = Visibility.Collapsed;
                footerBar.Visibility = Visibility.Collapsed;
                panelCountdown.Visibility = Visibility.Visible;
                Motion.AnimatePageEnter(panelCountdown);

                int totalMs = st.ShutdownCountdownSec * 1000;
                Stopwatch sw = Stopwatch.StartNew();
                string actionName = isReboot ? (useCustomPreClean ? Loc.T("ActCleanReboot") : Loc.T("ActDirectReboot")) : (useCustomPreClean ? Loc.T("ActCleanShutdown") : Loc.T("ActDirectShutdown"));
                txtCdTitle.Text = Loc.F("CountdownUpcomingFmt", actionName);
                txtCdSec.Text = st.ShutdownCountdownSec + "s";

                cdFill.BeginAnimation(FrameworkElement.WidthProperty, null);
                cdFill.Width = 460;
                cdFill.BeginAnimation(FrameworkElement.WidthProperty, new DoubleAnimation(460, 0, TimeSpan.FromMilliseconds(totalMs)));

                cdTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(100) };
                cdTimer.Tick += delegate
                {
                    long rem = totalMs - sw.ElapsedMilliseconds;
                    if (rem <= 0)
                    {
                        cdTimer.Stop();
                        if (pendingPowerExec != null) pendingPowerExec();
                    }
                    else
                    {
                        txtCdSec.Text = string.Format("{0:F1}s", rem / 1000.0);
                    }
                };
                cdTimer.Start();
            };

            btnAbortCd.Click += delegate
            {
                if (cdTimer != null) cdTimer.Stop();
                cdFill.BeginAnimation(FrameworkElement.WidthProperty, null);
                panelCountdown.Visibility = Visibility.Collapsed;
                panelActions.Visibility = Visibility.Visible;
                footerBar.Visibility = Visibility.Visible;
            };

            btnExecNow.Click += delegate
            {
                if (cdTimer != null) cdTimer.Stop();
                if (pendingPowerExec != null) pendingPowerExec();
            };

            btnCardCleanShutdown.Click += delegate { startPowerWithOptionalCountdown(false, true); };
            btnCardCleanReboot.Click += delegate { startPowerWithOptionalCountdown(true, true); };
            btnDirectShutdown.Click += delegate { startPowerWithOptionalCountdown(false, false); };
            btnDirectReboot.Click += delegate { startPowerWithOptionalCountdown(true, false); };

            btnCardJustClean.Click += delegate
            {
                dlg.Close();
                controller.PerformOneClickClean(false, true);
            };

            btnGotoStrategy.Click += delegate
            {
                if (cdTimer != null) cdTimer.Stop();
                dlg.Close();
                controller.SwitchToStrategyPage("deep");
            };

            btnCancelPower.Click += delegate { if (cdTimer != null) cdTimer.Stop(); Motion.CloseDialogAnimated(dlg); };
            btnCloseDlg.Click += delegate { if (cdTimer != null) cdTimer.Stop(); Motion.CloseDialogAnimated(dlg); };
            dlg.Closed += delegate { if (cdTimer != null) cdTimer.Stop(); };

            Grid headerGrid = (Grid)dlg.FindName("HeaderGrid");
            headerGrid.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e)
            {
                if (e.ButtonState == MouseButtonState.Pressed && !Motion.IsDescendantOfButton((DependencyObject)e.OriginalSource))
                {
                    try { dlg.DragMove(); } catch { }
                }
            };

            dlg.ShowDialog();
        }
    }

    public class TrayMenuWindow : Window
    {
        private readonly MainController _controller;
        private readonly Border _rootBorder;

        public TrayMenuWindow(MainController controller)
        {
            _controller = controller;
            this.MinWidth = 264;
            this.MaxWidth = 356;
            this.SizeToContent = SizeToContent.WidthAndHeight;
            this.WindowStyle = WindowStyle.None;
            this.AllowsTransparency = true;
            this.Background = Brushes.Transparent;
            this.ShowInTaskbar = false;
            this.Topmost = true;
            this.ResizeMode = ResizeMode.NoResize;
            this.FlowDirection = Loc.CurrentFlowDirection;
            this.SetResourceReference(Control.FontFamilyProperty, "AppFont");

            Border root = new Border();
            root.CornerRadius = new CornerRadius(11);
            root.SetResourceReference(Border.BackgroundProperty, "ModalBgBrush");
            root.SetResourceReference(Border.BorderBrushProperty, "LineBrush");
            root.BorderThickness = new Thickness(1);
            root.Padding = new Thickness(6);
            root.Effect = new DropShadowEffect { BlurRadius = 24, ShadowDepth = 5, Opacity = 0.42, Color = Colors.Black };
            _rootBorder = root;

            StackPanel sp = new StackPanel();
            sp.Children.Add(CreateItem("\uE7F4", Loc.T("TrayOpenMain"), null, delegate { this.Hide(); _controller.ShowMainWindow(); }));
            sp.Children.Add(CreateItem("\uE945", Loc.T("TrayOneClick"), "DangerBrush", delegate { this.Hide(); _controller.PerformOneClickClean(true, false); }));
            sp.Children.Add(CreateItem("\uE74D", Loc.T("TrayDeepClean"), "DangerBrush", delegate { this.Hide(); _controller.ShowMainWindow(); _controller.PerformDeepCleanInteractive(); }));
            sp.Children.Add(CreateItem("\uE7E8", Loc.T("TrayCleanShutdown"), null, delegate { this.Hide(); _controller.ExecuteSystemPowerAction(false, true); }));
            sp.Children.Add(CreateItem("\uE777", Loc.T("TrayCleanReboot"), null, delegate { this.Hide(); _controller.ExecuteSystemPowerAction(true, true); }));
            sp.Children.Add(CreateItem("\uE895", Loc.T("TrayRestore"), "SuccessBrush", delegate { this.Hide(); _controller.PerformRestoreInteractive(); }));
            sp.Children.Add(CreateSeparator());
            sp.Children.Add(CreateItem("\uE9E9", Loc.T("TrayStrategy"), null, delegate { this.Hide(); _controller.ShowMainWindow(); _controller.SwitchToStrategyPage("oneclick"); }));
            sp.Children.Add(CreateItem("\uE83D", Loc.T("TrayWhitelist"), null, delegate { this.Hide(); _controller.ShowMainWindow(); _controller.SwitchToWhitelistPage(); }));
            sp.Children.Add(CreateItem("\uE706", Loc.T("TrayToggleTheme"), null, delegate { this.Hide(); _controller.ToggleTheme(); }));
            sp.Children.Add(CreateSeparator());
            sp.Children.Add(CreateItem("\uE711", UiText.TrayMenuExit, "DangerBrush", delegate { this.Hide(); _controller.ForceExitApplication(); }));

            root.Child = sp;
            this.Content = root;

            this.Deactivated += delegate { this.Hide(); };
            this.PreviewKeyDown += delegate(object s, KeyEventArgs e) { if (e.Key == Key.Escape) this.Hide(); };
        }

        private Button CreateItem(string glyph, string text, string fgResourceKey, Action onClick)
        {
            Button btn = new Button();
            btn.Style = (Style)Application.Current.FindResource("TrayMenuItemBtn");

            Grid grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(22) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            TextBlock icon = new TextBlock();
            icon.FontFamily = (FontFamily)Application.Current.FindResource("IconFont");
            icon.Text = glyph;
            icon.FontSize = 13.5;
            icon.VerticalAlignment = VerticalAlignment.Center;
            icon.SetResourceReference(TextBlock.ForegroundProperty, string.IsNullOrEmpty(fgResourceKey) ? "SubTextBrush" : fgResourceKey);
            Grid.SetColumn(icon, 0);
            grid.Children.Add(icon);

            TextBlock lbl = new TextBlock();
            lbl.Text = text;
            lbl.FontSize = 12.5;
            lbl.VerticalAlignment = VerticalAlignment.Center;
            lbl.Margin = new Thickness(6, 0, 6, 0);
            lbl.TextTrimming = TextTrimming.CharacterEllipsis;
            lbl.SetResourceReference(TextBlock.ForegroundProperty, "TextBrush");
            Grid.SetColumn(lbl, 1);
            grid.Children.Add(lbl);

            btn.Content = grid;
            btn.Click += delegate { onClick(); };
            return btn;
        }

        private Border CreateSeparator()
        {
            Border b = new Border();
            b.Height = 1;
            b.SetResourceReference(Border.BackgroundProperty, "LineSubtleBrush");
            b.Margin = new Thickness(6, 4, 6, 4);
            return b;
        }

        public void ShowAtCursor()
        {
            IntPtr hwnd = new WindowInteropHelper(this).EnsureHandle();
            double dpiX = 1.0, dpiY = 1.0;
            HwndSource hwndSrc = HwndSource.FromHwnd(hwnd);
            if (hwndSrc != null && hwndSrc.CompositionTarget != null)
            {
                dpiX = hwndSrc.CompositionTarget.TransformToDevice.M11;
                dpiY = hwndSrc.CompositionTarget.TransformToDevice.M22;
            }
            if (dpiX <= 0.05) dpiX = 1.0;
            if (dpiY <= 0.05) dpiY = 1.0;

            NativeMethods.POINT pt;
            if (!NativeMethods.GetCursorPos(out pt))
            {
                System.Drawing.Point pForms = System.Windows.Forms.Cursor.Position;
                pt = new NativeMethods.POINT { X = pForms.X, Y = pForms.Y };
            }

            IntPtr hMon = NativeMethods.MonitorFromPoint(pt, 2);
            NativeMethods.MONITORINFO mi = new NativeMethods.MONITORINFO();
            NativeMethods.GetMonitorInfo(hMon, mi);

            double cursorXDip = pt.X / dpiX;
            double cursorYDip = pt.Y / dpiY;
            double workLeftDip = mi.rcWork.Left / dpiX;
            double workTopDip = mi.rcWork.Top / dpiY;
            double workRightDip = mi.rcWork.Right / dpiX;
            double workBottomDip = mi.rcWork.Bottom / dpiY;

            this.Measure(new Size(this.MaxWidth, double.PositiveInfinity));
            double menuW = this.DesiredSize.Width > 100 ? this.DesiredSize.Width : 280.0;
            double menuH = this.DesiredSize.Height > 100 ? this.DesiredSize.Height : 380.0;

            double targetX = cursorXDip - (menuW / 2.0);
            double targetY = cursorYDip - menuH - 8.0;
            bool openUpward = true;

            const double safeMargin = 12.0;
            if (targetX + menuW > workRightDip - safeMargin) targetX = workRightDip - menuW - safeMargin;
            if (targetX < workLeftDip + safeMargin) targetX = workLeftDip + safeMargin;
            if (targetY < workTopDip + safeMargin) { targetY = cursorYDip + 8.0; openUpward = false; }
            if (targetY + menuH > workBottomDip - safeMargin) targetY = workBottomDip - menuH - safeMargin;

            this.Left = targetX;
            this.Top = targetY;
            this.Show();
            Motion.AnimatePopoverEnter(_rootBorder, openUpward);
            this.Activate();
            NativeMethods.SetForegroundWindow(hwnd);
        }
    }
}
