$ErrorActionPreference = "Stop"

$srcDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$pngOut = Join-Path $srcDir "app_logo.png"
$icoOut = Join-Path $srcDir "app.ico"
$previewOut = Join-Path $srcDir "logo_preview.png"

$code = @"
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

public static class ModernLogoRenderer
{
    private static GraphicsPath CreateSquircle(RectangleF rect, float radius)
    {
        GraphicsPath path = new GraphicsPath();
        float x = rect.X, y = rect.Y, w = rect.Width, h = rect.Height;
        float r = Math.Min(radius, Math.Min(w, h) * 0.45f);
        float c = r * 0.55228475f;
        float k = r * 1.16f;

        path.StartFigure();
        path.AddLine(x + k, y, x + w - k, y);
        path.AddBezier(x + w - k, y, x + w - k + (k - c), y, x + w, y + k - (k - c), x + w, y + k);
        path.AddLine(x + w, y + k, x + w, y + h - k);
        path.AddBezier(x + w, y + h - k, x + w, y + h - k + (k - c), x + w - k + (k - c), y + h, x + w - k, y + h);
        path.AddLine(x + w - k, y + h, x + k, y + h);
        path.AddBezier(x + k, y + h, x + k - (k - c), y + h, x, y + h - k + (k - c), x, y + h - k);
        path.AddLine(x, y + h - k, x, y + k);
        path.AddBezier(x, y + k, x, y + k - (k - c), x + k - (k - c), y, x + k, y);
        path.CloseFigure();
        return path;
    }

    public static Bitmap Render(int targetSize)
    {
        int ss = targetSize <= 64 ? 8 : (targetSize <= 128 ? 4 : 2);
        int size = targetSize * ss;
        bool isSmall = targetSize <= 32;

        using (Bitmap hi = new Bitmap(size, size, PixelFormat.Format32bppArgb))
        {
            using (Graphics g = Graphics.FromImage(hi))
            {
                g.SmoothingMode = SmoothingMode.HighQuality;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.CompositingQuality = CompositingQuality.HighQuality;
                g.Clear(Color.Transparent);

                float pad = isSmall ? size * 0.04f : size * 0.055f;
                RectangleF card = new RectangleF(pad, pad, size - pad * 2f, size - pad * 2f);
                float radius = card.Width * 0.24f;

                using (GraphicsPath squircle = CreateSquircle(card, radius))
                {
                    // 1. Deep Obsidian Satin Base
                    using (LinearGradientBrush bgBrush = new LinearGradientBrush(
                        new PointF(card.Left, card.Top),
                        new PointF(card.Right, card.Bottom),
                        Color.FromArgb(255, 29, 35, 52),
                        Color.FromArgb(255, 11, 13, 21)))
                    {
                        ColorBlend cb = new ColorBlend(3);
                        cb.Colors = new Color[] {
                            Color.FromArgb(255, 32, 39, 58),
                            Color.FromArgb(255, 17, 20, 32),
                            Color.FromArgb(255, 10, 12, 19)
                        };
                        cb.Positions = new float[] { 0f, 0.52f, 1f };
                        bgBrush.InterpolationColors = cb;
                        g.FillPath(bgBrush, squircle);
                    }

                    g.SetClip(squircle);

                    // 2. Seamless full-bleed ambient light washes (oversized so zero hard ellipse seam)
                    RectangleF glowTL = new RectangleF(card.X - card.Width * 0.55f, card.Y - card.Height * 0.55f, card.Width * 1.65f, card.Height * 1.65f);
                    using (GraphicsPath gpTL = new GraphicsPath())
                    {
                        gpTL.AddEllipse(glowTL);
                        using (PathGradientBrush pgb = new PathGradientBrush(gpTL))
                        {
                            pgb.CenterColor = Color.FromArgb(62, 56, 189, 248);
                            pgb.SurroundColors = new Color[] { Color.FromArgb(0, 56, 189, 248) };
                            g.FillPath(pgb, gpTL);
                        }
                    }

                    RectangleF glowBR = new RectangleF(card.X - card.Width * 0.05f, card.Y - card.Height * 0.05f, card.Width * 1.65f, card.Height * 1.65f);
                    using (GraphicsPath gpBR = new GraphicsPath())
                    {
                        gpBR.AddEllipse(glowBR);
                        using (PathGradientBrush pgb = new PathGradientBrush(gpBR))
                        {
                            pgb.CenterColor = Color.FromArgb(58, 244, 63, 94);
                            pgb.SurroundColors = new Color[] { Color.FromArgb(0, 244, 63, 94) };
                            g.FillPath(pgb, gpBR);
                        }
                    }

                    // 3. Subtle top ceramic light sheen (oversized soft ellipse, zero horizontal seam)
                    RectangleF topSheen = new RectangleF(card.X - card.Width * 0.25f, card.Y - card.Height * 0.55f, card.Width * 1.5f, card.Height * 1.15f);
                    using (GraphicsPath sheenPath = new GraphicsPath())
                    {
                        sheenPath.AddEllipse(topSheen);
                        using (PathGradientBrush sheenBrush = new PathGradientBrush(sheenPath))
                        {
                            sheenBrush.CenterColor = Color.FromArgb(30, 255, 255, 255);
                            sheenBrush.SurroundColors = new Color[] { Color.FromArgb(0, 255, 255, 255) };
                            g.FillPath(sheenBrush, sheenPath);
                        }
                    }

                    // 4. Core Precision Power Glyph (clean, crisp, no hard double-outline)
                    float cx = card.X + card.Width * 0.5f;
                    float cy = card.Y + card.Height * 0.535f;
                    float arcRadius = card.Width * (isSmall ? 0.275f : 0.255f);
                    float stroke = card.Width * (isSmall ? 0.118f : 0.092f);
                    RectangleF arcRect = new RectangleF(cx - arcRadius, cy - arcRadius, arcRadius * 2f, arcRadius * 2f);

                    // Soft radial center glow behind the glyph (truly soft, no hard outline!)
                    RectangleF centerGlow = new RectangleF(cx - arcRadius * 1.55f, cy - arcRadius * 1.55f, arcRadius * 3.1f, arcRadius * 3.1f);
                    using (GraphicsPath cgp = new GraphicsPath())
                    {
                        cgp.AddEllipse(centerGlow);
                        using (PathGradientBrush cpb = new PathGradientBrush(cgp))
                        {
                            cpb.CenterColor = Color.FromArgb(46, 99, 102, 241);
                            cpb.SurroundColors = new Color[] { Color.FromArgb(0, 99, 102, 241) };
                            g.FillPath(cpb, cgp);
                        }
                    }

                    // Subtle dark drop-depth directly beneath arc for crisp elevation
                    if (!isSmall)
                    {
                        float dOff = size * 0.015f;
                        RectangleF shadowArcRect = new RectangleF(arcRect.X, arcRect.Y + dOff, arcRect.Width, arcRect.Height);
                        using (Pen sPen = new Pen(Color.FromArgb(85, 4, 6, 12), stroke * 1.04f))
                        {
                            sPen.StartCap = LineCap.Round;
                            sPen.EndCap = LineCap.Round;
                            g.DrawArc(sPen, shadowArcRect, -42f, 264f);
                        }
                    }

                    // Crisp Gradient Power Arc (Sky Cyan -> Electric Indigo -> Vibrant Coral)
                    using (LinearGradientBrush arcBrush = new LinearGradientBrush(
                        new PointF(arcRect.Left - stroke * 0.5f, arcRect.Top),
                        new PointF(arcRect.Right + stroke * 0.5f, arcRect.Bottom),
                        Color.FromArgb(255, 56, 189, 248),
                        Color.FromArgb(255, 244, 63, 94)))
                    {
                        ColorBlend acb = new ColorBlend(3);
                        acb.Colors = new Color[] {
                            Color.FromArgb(255, 56, 189, 248),  // #38BDF8
                            Color.FromArgb(255, 108, 99, 255),  // #6C63FF
                            Color.FromArgb(255, 251, 79, 104)   // #FB4F68
                        };
                        acb.Positions = new float[] { 0f, 0.48f, 1f };
                        arcBrush.InterpolationColors = acb;

                        using (Pen arcPen = new Pen(arcBrush, stroke))
                        {
                            arcPen.StartCap = LineCap.Round;
                            arcPen.EndCap = LineCap.Round;
                            g.DrawArc(arcPen, arcRect, -42f, 264f);
                        }
                    }

                    // Crisp Vertical Power Stem (pure luminous white-silver)
                    float barTop = cy - arcRadius * 1.18f;
                    float barBottom = cy - arcRadius * 0.08f;

                    if (!isSmall)
                    {
                        float dOff = size * 0.015f;
                        using (Pen sStem = new Pen(Color.FromArgb(95, 4, 6, 12), stroke * 1.04f))
                        {
                            sStem.StartCap = LineCap.Round;
                            sStem.EndCap = LineCap.Round;
                            g.DrawLine(sStem, cx, barTop + dOff, cx, barBottom + dOff);
                        }
                    }

                    using (LinearGradientBrush stemBrush = new LinearGradientBrush(
                        new PointF(cx, barTop - stroke),
                        new PointF(cx, barBottom + stroke),
                        Color.FromArgb(255, 255, 255, 255),
                        Color.FromArgb(255, 214, 224, 238)))
                    using (Pen stemPen = new Pen(stemBrush, stroke))
                    {
                        stemPen.StartCap = LineCap.Round;
                        stemPen.EndCap = LineCap.Round;
                        g.DrawLine(stemPen, cx, barTop, cx, barBottom);
                    }

                    // 5. Hairline machined glass bevel border (inside clip for razor clean outer silhouette)
                    float rimW = Math.Max(1.0f * ss, size * 0.014f);
                    RectangleF rimRect = new RectangleF(card.X + rimW * 0.5f, card.Y + rimW * 0.5f, card.Width - rimW, card.Height - rimW);
                    using (GraphicsPath rimPath = CreateSquircle(rimRect, radius - rimW * 0.5f))
                    using (LinearGradientBrush rimBrush = new LinearGradientBrush(
                        new PointF(card.Left, card.Top),
                        new PointF(card.Left, card.Bottom),
                        Color.FromArgb(95, 255, 255, 255),
                        Color.FromArgb(14, 255, 255, 255)))
                    {
                        ColorBlend rcb = new ColorBlend(3);
                        rcb.Colors = new Color[] {
                            Color.FromArgb(92, 255, 255, 255),
                            Color.FromArgb(22, 255, 255, 255),
                            Color.FromArgb(12, 255, 255, 255)
                        };
                        rcb.Positions = new float[] { 0f, 0.32f, 1f };
                        rimBrush.InterpolationColors = rcb;
                        using (Pen rimPen = new Pen(rimBrush, rimW))
                        {
                            g.DrawPath(rimPen, rimPath);
                        }
                    }
                    g.ResetClip();
                }
            }

            Bitmap finalBmp = new Bitmap(targetSize, targetSize, PixelFormat.Format32bppArgb);
            using (Graphics fg = Graphics.FromImage(finalBmp))
            {
                fg.SmoothingMode = SmoothingMode.HighQuality;
                fg.InterpolationMode = InterpolationMode.HighQualityBicubic;
                fg.PixelOffsetMode = PixelOffsetMode.HighQuality;
                fg.CompositingQuality = CompositingQuality.HighQuality;
                fg.Clear(Color.Transparent);
                fg.DrawImage(hi, new Rectangle(0, 0, targetSize, targetSize), new Rectangle(0, 0, size, size), GraphicsUnit.Pixel);
            }
            return finalBmp;
        }
    }

    public static void SaveAll(string pngPath, string icoPath, string previewPath)
    {
        using (Bitmap png512 = Render(512))
        {
            png512.Save(pngPath, ImageFormat.Png);
        }

        int[] sizes = new int[] { 16, 20, 24, 32, 48, 64, 128, 256 };
        List<byte[]> pngs = new List<byte[]>();
        foreach (int sz in sizes)
        {
            using (Bitmap b = Render(sz))
            using (MemoryStream ms = new MemoryStream())
            {
                b.Save(ms, ImageFormat.Png);
                pngs.Add(ms.ToArray());
            }
        }

        using (FileStream fs = File.Create(icoPath))
        using (BinaryWriter bw = new BinaryWriter(fs))
        {
            bw.Write((ushort)0);
            bw.Write((ushort)1);
            bw.Write((ushort)pngs.Count);

            int offset = 6 + pngs.Count * 16;
            for (int i = 0; i < pngs.Count; i++)
            {
                int sz = sizes[i];
                bw.Write((byte)(sz >= 256 ? 0 : sz));
                bw.Write((byte)(sz >= 256 ? 0 : sz));
                bw.Write((byte)0);
                bw.Write((byte)0);
                bw.Write((ushort)1);
                bw.Write((ushort)32);
                bw.Write((uint)pngs[i].Length);
                bw.Write((uint)offset);
                offset += pngs[i].Length;
            }
            foreach (byte[] data in pngs) bw.Write(data);
            bw.Flush();
        }

        using (Bitmap sheet = new Bitmap(920, 400, PixelFormat.Format32bppArgb))
        using (Graphics g = Graphics.FromImage(sheet))
        {
            g.SmoothingMode = SmoothingMode.HighQuality;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            using (SolidBrush bDark = new SolidBrush(Color.FromArgb(255, 13, 16, 23)))
                g.FillRectangle(bDark, 0, 0, 460, 400);
            using (SolidBrush bLight = new SolidBrush(Color.FromArgb(255, 244, 247, 251)))
                g.FillRectangle(bLight, 460, 0, 460, 400);

            using (Bitmap b256 = Render(220))
            using (Bitmap b64 = Render(64))
            using (Bitmap b32 = Render(32))
            using (Bitmap b16 = Render(16))
            {
                g.DrawImage(b256, 46, 90);
                g.DrawImage(b64, 305, 100);
                g.DrawImage(b32, 321, 195);
                g.DrawImage(b16, 329, 255);

                g.DrawImage(b256, 506, 90);
                g.DrawImage(b64, 765, 100);
                g.DrawImage(b32, 781, 195);
                g.DrawImage(b16, 789, 255);
            }
            sheet.Save(previewPath, ImageFormat.Png);
        }
    }
}
"@

Add-Type -TypeDefinition $code -ReferencedAssemblies "System.Drawing"
[ModernLogoRenderer]::SaveAll($pngOut, $icoOut, $previewOut)
Write-Host "Generated refined logo PNG, ICO, and preview successfully."
