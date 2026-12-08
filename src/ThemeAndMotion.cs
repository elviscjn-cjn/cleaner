using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace Cleaner
{
    public static class ThemeManager
    {
        public static bool IsSystemDark()
        {
            try
            {
                using (Microsoft.Win32.RegistryKey key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
                {
                    if (key != null)
                    {
                        object val = key.GetValue("AppsUseLightTheme");
                        if (val is int) return ((int)val) == 0;
                    }
                }
            }
            catch { }
            return true;
        }

        // Precision Obsidian（精校曜石深色主题）
        private static readonly Dictionary<string, string> DarkPalette = new Dictionary<string, string>
        {
            { "BgBrush", "#D60C0F16" },
            { "SidebarBrush", "#E4080A10" },
            { "TitleBarBrush", "#00000000" },
            { "SurfaceBrush", "#96141925" },
            { "CardBrush", "#BC121722" },
            { "CardHoverBrush", "#D4181F2E" },
            { "InputBgBrush", "#A60F141F" },
            { "SearchBgBrush", "#8C141A28" },
            { "LineBrush", "#26FFFFFF" },
            { "LineSubtleBrush", "#15FFFFFF" },
            { "LineStrongBrush", "#42FFFFFF" },
            { "TextBrush", "#F4F6FA" },
            { "SubTextBrush", "#A3AEBF" },
            { "MutedBrush", "#717D92" },
            { "AccentBrush", "#4F8BFF" },
            { "AccentBorderBrush", "#6B4F8BFF" },
            { "DangerBrush", "#E5484D" },
            { "DangerBorderBrush", "#FF5C61" },
            { "SuccessBrush", "#22C55E" },
            { "WarningBrush", "#F59E0B" },
            { "NavActiveBrush", "#22FFFFFF" },
            { "NavBadgeBg", "#1CFFFFFF" },
            { "RowHoverBrush", "#18FFFFFF" },
            { "RowSelectBrush", "#304F8BFF" },
            { "RowSelectLineBrush", "#6B4F8BFF" },
            { "ChipKillBg", "#2BE5484D" },
            { "ChipKillBorder", "#52E5484D" },
            { "ChipKillFg", "#FB7185" },
            { "ChipWhiteBg", "#2622C55E" },
            { "ChipWhiteBorder", "#4A22C55E" },
            { "ChipWhiteFg", "#4ADE80" },
            { "ChipSysBg", "#2294A3B8" },
            { "ChipSysFg", "#A4B2C4" },
            { "SegBgBrush", "#800B0E16" },
            { "ToastBgBrush", "#F2151924" },
            { "ToastFgBrush", "#F8FAFC" },
            { "HoverOverlayBrush", "#16FFFFFF" },
            { "ScrollThumbBrush", "#3CFFFFFF" },
            { "ModalBgBrush", "#F8131722" }
        };

        // Ceramic Mica（精校云母浅色主题，强化文字与禁用态对比度）
        private static readonly Dictionary<string, string> LightPalette = new Dictionary<string, string>
        {
            { "BgBrush", "#E4F3F6FB" },
            { "SidebarBrush", "#ECEAF0F8" },
            { "TitleBarBrush", "#00FFFFFF" },
            { "SurfaceBrush", "#D8EFF3F9" },
            { "CardBrush", "#F7FFFFFF" },
            { "CardHoverBrush", "#FFFFFFFF" },
            { "InputBgBrush", "#F7FFFFFF" },
            { "SearchBgBrush", "#E6FFFFFF" },
            { "LineBrush", "#240F172A" },
            { "LineSubtleBrush", "#150F172A" },
            { "LineStrongBrush", "#3B0F172A" },
            { "TextBrush", "#0F172A" },
            { "SubTextBrush", "#3F4E63" },
            { "MutedBrush", "#64748B" },
            { "AccentBrush", "#2563EB" },
            { "AccentBorderBrush", "#5E2563EB" },
            { "DangerBrush", "#DC2626" },
            { "DangerBorderBrush", "#EF4444" },
            { "SuccessBrush", "#059669" },
            { "WarningBrush", "#D97706" },
            { "NavActiveBrush", "#F0FFFFFF" },
            { "NavBadgeBg", "#140F172A" },
            { "RowHoverBrush", "#0F0F172A" },
            { "RowSelectBrush", "#262563EB" },
            { "RowSelectLineBrush", "#6B2563EB" },
            { "ChipKillBg", "#22DC2626" },
            { "ChipKillBorder", "#4DDC2626" },
            { "ChipKillFg", "#C81E1E" },
            { "ChipWhiteBg", "#22059669" },
            { "ChipWhiteBorder", "#4D059669" },
            { "ChipWhiteFg", "#047857" },
            { "ChipSysBg", "#1A0F172A" },
            { "ChipSysFg", "#3F4E63" },
            { "SegBgBrush", "#C2E2E8F0" },
            { "ToastBgBrush", "#FAFFFFFF" },
            { "ToastFgBrush", "#0F172A" },
            { "HoverOverlayBrush", "#0F0F172A" },
            { "ScrollThumbBrush", "#3D0F172A" },
            { "ModalBgBrush", "#FCFFFFFF" }
        };

        public static void Apply(bool isDark)
        {
            Dictionary<string, string> map = isDark ? DarkPalette : LightPalette;
            ResourceDictionary res = Application.Current.Resources;
            foreach (KeyValuePair<string, string> kv in map)
            {
                Color c = (Color)ColorConverter.ConvertFromString(kv.Value);
                SolidColorBrush b = new SolidColorBrush(c);
                b.Freeze();
                res[kv.Key] = b;
            }
        }

        public static void ApplyWindowChrome(IntPtr hwnd, bool isDark)
        {
            if (hwnd == IntPtr.Zero) return;
            try
            {
                NativeMethods.MARGINS margins = new NativeMethods.MARGINS { cxLeftWidth = -1, cxRightWidth = -1, cyTopHeight = -1, cyBottomHeight = -1 };
                NativeMethods.DwmExtendFrameIntoClientArea(hwnd, ref margins);

                int darkVal = isDark ? 1 : 0;
                NativeMethods.DwmSetWindowAttribute(hwnd, 20, ref darkVal, sizeof(int));

                int cornerPref = 2; // DWMWCP_ROUND
                NativeMethods.DwmSetWindowAttribute(hwnd, 33, ref cornerPref, sizeof(int));

                int backdrop = 3; // DWMSBT_TRANSIENTWINDOW (Acrylic)
                int hr = NativeMethods.DwmSetWindowAttribute(hwnd, 38, ref backdrop, sizeof(int));
                if (hr != 0)
                {
                    backdrop = 2; // Mica fallback
                    NativeMethods.DwmSetWindowAttribute(hwnd, 38, ref backdrop, sizeof(int));
                }
            }
            catch { }
        }
    }

    /// <summary>
    /// 统一硬件加速动效工具（全部采用 RenderTransform + Opacity，140-260ms，EaseOut，窗口隐藏时可一键停止）。
    /// </summary>
    public static class Motion
    {
        private static readonly CubicEase EaseOutCubic = CreateCubicEase();
        private static readonly QuinticEase EaseOutQuint = CreateQuintEase();

        private static CubicEase CreateCubicEase()
        {
            CubicEase e = new CubicEase { EasingMode = EasingMode.EaseOut };
            e.Freeze();
            return e;
        }

        private static QuinticEase CreateQuintEase()
        {
            QuinticEase e = new QuinticEase { EasingMode = EasingMode.EaseOut };
            e.Freeze();
            return e;
        }

        public static void AnimateWindowEnter(FrameworkElement root)
        {
            if (root == null) return;
            EnsureScaleTransform(root);
            ScaleTransform st = root.RenderTransform as ScaleTransform;
            root.Opacity = 0;
            root.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(200)) { EasingFunction = EaseOutCubic });
            if (st != null)
            {
                st.BeginAnimation(ScaleTransform.ScaleXProperty, new DoubleAnimation(0.985, 1.0, TimeSpan.FromMilliseconds(220)) { EasingFunction = EaseOutQuint });
                st.BeginAnimation(ScaleTransform.ScaleYProperty, new DoubleAnimation(0.985, 1.0, TimeSpan.FromMilliseconds(220)) { EasingFunction = EaseOutQuint });
            }
        }

        public static void AnimateWindowHide(FrameworkElement root, Action onCompleted)
        {
            if (root == null) { if (onCompleted != null) onCompleted(); return; }
            DoubleAnimation fade = new DoubleAnimation(root.Opacity, 0, TimeSpan.FromMilliseconds(130)) { EasingFunction = EaseOutCubic };
            fade.Completed += delegate
            {
                root.BeginAnimation(UIElement.OpacityProperty, null);
                root.Opacity = 1;
                if (onCompleted != null) onCompleted();
            };
            root.BeginAnimation(UIElement.OpacityProperty, fade);
        }

        public static void AnimatePageEnter(FrameworkElement el)
        {
            if (el == null) return;
            el.Opacity = 0;
            el.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(190)) { EasingFunction = EaseOutCubic });
            TranslateTransform tt = el.RenderTransform as TranslateTransform;
            if (tt != null)
            {
                tt.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(8, 0, TimeSpan.FromMilliseconds(210)) { EasingFunction = EaseOutQuint });
            }
        }

        public static void AnimateThemeCrossfade(FrameworkElement rootGrid, Image overlayImage, Action applyNewTheme)
        {
            if (rootGrid == null || overlayImage == null || rootGrid.ActualWidth < 50 || rootGrid.ActualHeight < 50)
            {
                if (applyNewTheme != null) applyNewTheme();
                return;
            }
            try
            {
                int w = (int)Math.Ceiling(rootGrid.ActualWidth);
                int h = (int)Math.Ceiling(rootGrid.ActualHeight);
                RenderTargetBitmap snap = new RenderTargetBitmap(w, h, 96, 96, PixelFormats.Pbgra32);
                snap.Render(rootGrid);
                snap.Freeze();

                overlayImage.Source = snap;
                overlayImage.Opacity = 1;
                overlayImage.Visibility = Visibility.Visible;

                if (applyNewTheme != null) applyNewTheme();

                DoubleAnimation fade = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(220)) { EasingFunction = EaseOutCubic };
                fade.Completed += delegate
                {
                    overlayImage.BeginAnimation(UIElement.OpacityProperty, null);
                    overlayImage.Visibility = Visibility.Collapsed;
                    overlayImage.Source = null;
                };
                overlayImage.BeginAnimation(UIElement.OpacityProperty, fade);
            }
            catch
            {
                if (applyNewTheme != null) applyNewTheme();
            }
        }

        public static void AnimateRowsFadeOut(DataGrid grid, IList<object> items, Action onCompleted)
        {
            if (grid == null || items == null || items.Count == 0)
            {
                if (onCompleted != null) onCompleted();
                return;
            }

            List<DataGridRow> rows = new List<DataGridRow>();
            for (int i = 0; i < items.Count; i++)
            {
                DataGridRow row = grid.ItemContainerGenerator.ContainerFromItem(items[i]) as DataGridRow;
                if (row != null && row.IsVisible) rows.Add(row);
            }

            if (rows.Count == 0)
            {
                if (onCompleted != null) onCompleted();
                return;
            }

            int completed = 0;
            bool fired = false;
            for (int i = 0; i < rows.Count; i++)
            {
                DataGridRow r = rows[i];
                TranslateTransform tt = new TranslateTransform(0, 0);
                r.RenderTransform = tt;
                DoubleAnimation fade = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(170)) { EasingFunction = EaseOutCubic };
                DoubleAnimation slide = new DoubleAnimation(0, 18, TimeSpan.FromMilliseconds(170)) { EasingFunction = EaseOutCubic };
                fade.Completed += delegate
                {
                    completed++;
                    if (!fired && completed >= rows.Count)
                    {
                        fired = true;
                        for (int k = 0; k < rows.Count; k++)
                        {
                            rows[k].BeginAnimation(UIElement.OpacityProperty, null);
                            rows[k].Opacity = 1;
                            rows[k].RenderTransform = Transform.Identity;
                        }
                        if (onCompleted != null) onCompleted();
                    }
                };
                r.BeginAnimation(UIElement.OpacityProperty, fade);
                tt.BeginAnimation(TranslateTransform.XProperty, slide);
            }
        }

        public static DispatcherTimer AnimateIntRoll(TextBlock target, int fromVal, int toVal, int durationMs, DispatcherTimer existingTimer)
        {
            if (existingTimer != null) existingTimer.Stop();
            if (target == null) return null;
            if (fromVal == toVal || durationMs <= 0)
            {
                target.Text = toVal.ToString();
                return null;
            }
            Stopwatch sw = Stopwatch.StartNew();
            DispatcherTimer timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) };
            timer.Tick += delegate
            {
                double t = Math.Min(1.0, (double)sw.ElapsedMilliseconds / durationMs);
                double eased = 1.0 - Math.Pow(1.0 - t, 3.0);
                int curr = (int)Math.Round(fromVal + (toVal - fromVal) * eased);
                target.Text = curr.ToString();
                if (t >= 1.0)
                {
                    target.Text = toVal.ToString();
                    timer.Stop();
                }
            };
            timer.Start();
            return timer;
        }

        public static DispatcherTimer AnimateBytesRoll(TextBlock target, long fromBytes, long toBytes, int durationMs, DispatcherTimer existingTimer)
        {
            if (existingTimer != null) existingTimer.Stop();
            if (target == null) return null;
            if (fromBytes == toBytes || durationMs <= 0)
            {
                target.Text = Fmt.Bytes(toBytes);
                return null;
            }
            Stopwatch sw = Stopwatch.StartNew();
            DispatcherTimer timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) };
            timer.Tick += delegate
            {
                double t = Math.Min(1.0, (double)sw.ElapsedMilliseconds / durationMs);
                double eased = 1.0 - Math.Pow(1.0 - t, 3.0);
                long curr = (long)Math.Round(fromBytes + (toBytes - fromBytes) * eased);
                target.Text = Fmt.Bytes(curr);
                if (t >= 1.0)
                {
                    target.Text = Fmt.Bytes(toBytes);
                    timer.Stop();
                }
            };
            timer.Start();
            return timer;
        }

        public static void AnimatePopoverEnter(FrameworkElement root, bool openUpward)
        {
            if (root == null) return;
            root.RenderTransformOrigin = openUpward ? new Point(0.5, 1.0) : new Point(0.5, 0.0);
            TransformGroup tg = new TransformGroup();
            ScaleTransform st = new ScaleTransform(0.95, 0.95);
            TranslateTransform tt = new TranslateTransform(0, openUpward ? 6 : -6);
            tg.Children.Add(st);
            tg.Children.Add(tt);
            root.RenderTransform = tg;

            root.Opacity = 0;
            root.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(150)) { EasingFunction = EaseOutCubic });
            st.BeginAnimation(ScaleTransform.ScaleXProperty, new DoubleAnimation(0.95, 1.0, TimeSpan.FromMilliseconds(170)) { EasingFunction = EaseOutQuint });
            st.BeginAnimation(ScaleTransform.ScaleYProperty, new DoubleAnimation(0.95, 1.0, TimeSpan.FromMilliseconds(170)) { EasingFunction = EaseOutQuint });
            tt.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(openUpward ? 6 : -6, 0, TimeSpan.FromMilliseconds(170)) { EasingFunction = EaseOutQuint });
        }

        public static void AttachDialogAnimations(Window dlg)
        {
            dlg.Loaded += delegate
            {
                Border root = dlg.FindName("DlgRoot") as Border;
                ScaleTransform st = dlg.FindName("DlgScale") as ScaleTransform;
                if (root == null) return;

                root.Opacity = 0;
                root.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(180)) { EasingFunction = EaseOutCubic });
                if (st != null)
                {
                    st.BeginAnimation(ScaleTransform.ScaleXProperty, new DoubleAnimation(0.96, 1.0, TimeSpan.FromMilliseconds(200)) { EasingFunction = EaseOutQuint });
                    st.BeginAnimation(ScaleTransform.ScaleYProperty, new DoubleAnimation(0.96, 1.0, TimeSpan.FromMilliseconds(200)) { EasingFunction = EaseOutQuint });
                }
            };
        }

        public static void CloseDialogAnimated(Window dlg)
        {
            Border root = dlg.FindName("DlgRoot") as Border;
            ScaleTransform st = dlg.FindName("DlgScale") as ScaleTransform;
            if (root == null) { dlg.Close(); return; }

            DoubleAnimation fade = new DoubleAnimation(root.Opacity, 0, TimeSpan.FromMilliseconds(125)) { EasingFunction = EaseOutCubic };
            fade.Completed += delegate
            {
                try { dlg.Close(); } catch { }
            };
            root.BeginAnimation(UIElement.OpacityProperty, fade);
            if (st != null)
            {
                st.BeginAnimation(ScaleTransform.ScaleXProperty, new DoubleAnimation(1.0, 0.97, TimeSpan.FromMilliseconds(125)) { EasingFunction = EaseOutCubic });
                st.BeginAnimation(ScaleTransform.ScaleYProperty, new DoubleAnimation(1.0, 0.97, TimeSpan.FromMilliseconds(125)) { EasingFunction = EaseOutCubic });
            }
        }

        private static void EnsureScaleTransform(FrameworkElement el)
        {
            if (!(el.RenderTransform is ScaleTransform))
            {
                el.RenderTransformOrigin = new Point(0.5, 0.5);
                el.RenderTransform = new ScaleTransform(1.0, 1.0);
            }
        }

        public static bool IsDescendantOfButton(DependencyObject child)
        {
            DependencyObject curr = child;
            while (curr != null)
            {
                if (curr is ButtonBase || curr is TextBox) return true;
                curr = VisualTreeHelper.GetParent(curr);
            }
            return false;
        }
    }
}
