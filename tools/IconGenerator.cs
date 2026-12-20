using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

namespace CroocialIconTool
{
    class Program
    {
        static int Main(string[] args)
        {
            string outDir = args.Length > 0 ? args[0] : "assets";
            if (!Directory.Exists(outDir))
            {
                Directory.CreateDirectory(outDir);
            }

            int[] sizes = new int[] { 16, 32, 48, 64, 256 };
            List<byte[]> pngFrames = new List<byte[]>();

            using (Bitmap master = RenderLogo(512))
            {
                for (int i = 0; i < sizes.Length; i++)
                {
                    int sz = sizes[i];
                    using (Bitmap resized = ResizeBitmap(master, sz))
                    {
                        using (MemoryStream ms = new MemoryStream())
                        {
                            resized.Save(ms, ImageFormat.Png);
                            byte[] data = ms.ToArray();
                            pngFrames.Add(data);
                            if (sz == 256)
                            {
                                string pngPath = Path.Combine(outDir, "croocial-logo.png");
                                File.WriteAllBytes(pngPath, data);
                            }
                        }
                    }
                }
            }

            string icoPath = Path.Combine(outDir, "croocial.ico");
            WriteIconFile(icoPath, sizes, pngFrames);
            Console.WriteLine("Generated " + icoPath + " and " + Path.Combine(outDir, "croocial-logo.png"));
            return 0;
        }

        static GraphicsPath CreateRoundedRect(RectangleF bounds, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            float d = radius * 2f;
            RectangleF arc = new RectangleF(bounds.X, bounds.Y, d, d);

            path.AddArc(arc, 180f, 90f);
            arc.X = bounds.Right - d;
            path.AddArc(arc, 270f, 90f);
            arc.Y = bounds.Bottom - d;
            path.AddArc(arc, 0f, 90f);
            arc.X = bounds.Left;
            path.AddArc(arc, 90f, 90f);
            path.CloseFigure();
            return path;
        }

        static Bitmap RenderLogo(int size)
        {
            Bitmap bmp = new Bitmap(size, size, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.HighQuality;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.CompositingQuality = CompositingQuality.HighQuality;
                g.Clear(Color.Transparent);

                float pad = size * 0.047f;
                RectangleF rect = new RectangleF(pad, pad, size - pad * 2f, size - pad * 2f);
                float radius = size * 0.226f;

                using (GraphicsPath bgPath = CreateRoundedRect(rect, radius))
                {
                    using (LinearGradientBrush bgBrush = new LinearGradientBrush(
                        new PointF(rect.Left, rect.Top),
                        new PointF(rect.Right, rect.Bottom),
                        Color.FromArgb(255, 30, 64, 175),
                        Color.FromArgb(255, 6, 182, 212)))
                    {
                        ColorBlend blend = new ColorBlend();
                        blend.Colors = new Color[]
                        {
                            Color.FromArgb(255, 30, 64, 175),   // #1E40AF royal cobalt
                            Color.FromArgb(255, 37, 99, 235),   // #2563EB vibrant indigo-blue
                            Color.FromArgb(255, 6, 182, 212)    // #06B6D4 electric cyan
                        };
                        blend.Positions = new float[] { 0.0f, 0.52f, 1.0f };
                        bgBrush.InterpolationColors = blend;
                        g.FillPath(bgBrush, bgPath);
                    }

                    // Soft top-left ambient sheen inside squircle
                    g.SetClip(bgPath);
                    using (GraphicsPath glowPath = new GraphicsPath())
                    {
                        glowPath.AddEllipse(-size * 0.1f, -size * 0.18f, size * 0.95f, size * 0.85f);
                        using (PathGradientBrush pgb = new PathGradientBrush(glowPath))
                        {
                            pgb.CenterColor = Color.FromArgb(62, 255, 255, 255);
                            pgb.SurroundColors = new Color[] { Color.FromArgb(0, 255, 255, 255) };
                            g.FillPath(pgb, glowPath);
                        }
                    }
                    g.ResetClip();

                    // Subtle translucent white inner border for depth
                    RectangleF innerRect = new RectangleF(rect.X + 1.5f, rect.Y + 1.5f, rect.Width - 3f, rect.Height - 3f);
                    using (GraphicsPath innerPath = CreateRoundedRect(innerRect, radius - 1.5f))
                    using (Pen borderPen = new Pen(Color.FromArgb(72, 255, 255, 255), size * 0.004f > 1.5f ? size * 0.004f : 1.5f))
                    {
                        g.DrawPath(borderPen, innerPath);
                    }
                }

                // Soft shadow beneath the C arc for crisp depth
                RectangleF arcBox = new RectangleF(size * 0.25f, size * 0.25f, size * 0.50f, size * 0.50f);
                RectangleF shadowBox = new RectangleF(arcBox.X, arcBox.Y + size * 0.016f, arcBox.Width, arcBox.Height);
                float stroke = size * 0.132f;

                using (Pen shadowPen = new Pen(Color.FromArgb(46, 15, 23, 42), stroke))
                {
                    shadowPen.StartCap = LineCap.Round;
                    shadowPen.EndCap = LineCap.Round;
                    shadowPen.LineJoin = LineJoin.Round;
                    g.DrawArc(shadowPen, shadowBox, 42f, 276f);
                }

                // Main geometric bold "C" emblem
                using (Pen cPen = new Pen(Color.White, stroke))
                {
                    cPen.StartCap = LineCap.Round;
                    cPen.EndCap = LineCap.Round;
                    cPen.LineJoin = LineJoin.Round;
                    g.DrawArc(cPen, arcBox, 42f, 276f);
                }

                // Focal glowing cyan-white spark dot inside the C opening
                float dotCx = size * 0.625f;
                float dotCy = size * 0.50f;
                float haloRadius = size * 0.105f;
                using (GraphicsPath haloPath = new GraphicsPath())
                {
                    haloPath.AddEllipse(dotCx - haloRadius, dotCy - haloRadius, haloRadius * 2f, haloRadius * 2f);
                    using (PathGradientBrush haloBrush = new PathGradientBrush(haloPath))
                    {
                        haloBrush.CenterColor = Color.FromArgb(200, 103, 232, 249);
                        haloBrush.SurroundColors = new Color[] { Color.FromArgb(0, 103, 232, 249) };
                        g.FillPath(haloBrush, haloPath);
                    }
                }

                float outerDotR = size * 0.056f;
                using (SolidBrush cyanBrush = new SolidBrush(Color.FromArgb(255, 103, 232, 249)))
                {
                    g.FillEllipse(cyanBrush, dotCx - outerDotR, dotCy - outerDotR, outerDotR * 2f, outerDotR * 2f);
                }

                float coreDotR = size * 0.037f;
                using (SolidBrush coreBrush = new SolidBrush(Color.White))
                {
                    g.FillEllipse(coreBrush, dotCx - coreDotR, dotCy - coreDotR, coreDotR * 2f, coreDotR * 2f);
                }
            }
            return bmp;
        }

        static Bitmap ResizeBitmap(Bitmap source, int size)
        {
            Bitmap target = new Bitmap(size, size, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(target))
            {
                g.SmoothingMode = SmoothingMode.HighQuality;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.CompositingQuality = CompositingQuality.HighQuality;
                g.Clear(Color.Transparent);
                g.DrawImage(source, new Rectangle(0, 0, size, size), new Rectangle(0, 0, source.Width, source.Height), GraphicsUnit.Pixel);
            }
            return target;
        }

        static void WriteIconFile(string path, int[] sizes, List<byte[]> pngFrames)
        {
            using (FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write))
            using (BinaryWriter bw = new BinaryWriter(fs))
            {
                // ICONDIR header
                bw.Write((ushort)0); // reserved
                bw.Write((ushort)1); // type: 1 = icon
                bw.Write((ushort)sizes.Length); // image count

                int offset = 6 + (16 * sizes.Length);
                for (int i = 0; i < sizes.Length; i++)
                {
                    int sz = sizes[i];
                    byte dim = sz >= 256 ? (byte)0 : (byte)sz;
                    byte[] frame = pngFrames[i];

                    bw.Write(dim);              // width
                    bw.Write(dim);              // height
                    bw.Write((byte)0);          // color count
                    bw.Write((byte)0);          // reserved
                    bw.Write((ushort)1);        // planes
                    bw.Write((ushort)32);       // bits per pixel
                    bw.Write((uint)frame.Length); // image byte size
                    bw.Write((uint)offset);     // offset from start of file
                    offset += frame.Length;
                }

                for (int i = 0; i < pngFrames.Count; i++)
                {
                    bw.Write(pngFrames[i]);
                }
            }
        }
    }
}
