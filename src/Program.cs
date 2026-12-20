using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Croocial
{
    public static class Program
    {
        [STAThread]
        public static int Main(string[] args)
        {
            if (args != null && args.Length >= 1 && args[0] == "--self-test")
            {
                string outDir = args.Length >= 2 ? args[1] : "self-test-output";
                return RunSelfTest(outDir);
            }

            Application app = new Application();
            MainWindow window = new MainWindow();
            app.Run(window);
            return 0;
        }

        private static int RunSelfTest(string outDir)
        {
            try
            {
                if (!Directory.Exists(outDir))
                {
                    Directory.CreateDirectory(outDir);
                }

                List<AppItem> apps = AppCatalog.GetAll();
                if (apps.Count < 50)
                {
                    throw new InvalidOperationException("Expected at least 50 apps, got " + apps.Count);
                }

                HashSet<string> seenIds = new HashSet<string>();
                for (int i = 0; i < apps.Count; i++)
                {
                    AppItem a = apps[i];
                    if (string.IsNullOrWhiteSpace(a.Id) || !seenIds.Add(a.Id))
                        throw new InvalidOperationException("Duplicate or empty app Id: " + a.Id);
                    if (string.IsNullOrWhiteSpace(a.Name))
                        throw new InvalidOperationException("Empty Name for app: " + a.Id);
                    if (string.IsNullOrWhiteSpace(a.CaptionEn))
                        throw new InvalidOperationException("Empty CaptionEn for app: " + a.Id);
                    if (string.IsNullOrWhiteSpace(a.CaptionVi))
                        throw new InvalidOperationException("Empty CaptionVi for app: " + a.Id);
                    if (string.IsNullOrWhiteSpace(a.DisplayDomain))
                        throw new InvalidOperationException("Empty DisplayDomain for app: " + a.Id);

                    Uri uri;
                    if (!Uri.TryCreate(a.OfficialUrl, UriKind.Absolute, out uri) || uri.Scheme != Uri.UriSchemeHttps)
                        throw new InvalidOperationException("Invalid HTTPS OfficialUrl for app " + a.Id + ": " + a.OfficialUrl);
                }

                // Verify all 4 main categories have apps
                if (apps.Count(a => a.Category == AppCategory.Basic) < 10) throw new InvalidOperationException("Too few Basic apps");
                if (apps.Count(a => a.Category == AppCategory.Advanced) < 10) throw new InvalidOperationException("Too few Advanced apps");
                if (apps.Count(a => a.Category == AppCategory.Student) < 8) throw new InvalidOperationException("Too few Student apps");
                if (apps.Count(a => a.Category == AppCategory.Work) < 12) throw new InvalidOperationException("Too few Work apps");

                // Verify all role filters have matching apps
                RoleFilter[] roles = new RoleFilter[]
                {
                    RoleFilter.Starter,
                    RoleFilter.Office,
                    RoleFilter.Finance,
                    RoleFilter.DevIT,
                    RoleFilter.Creative,
                    RoleFilter.Engineering,
                    RoleFilter.Academic
                };
                for (int i = 0; i < roles.Length; i++)
                {
                    if (!apps.Any(a => a.Role == roles[i]))
                        throw new InvalidOperationException("Missing apps for RoleFilter: " + roles[i]);
                }

                MainWindow win = new MainWindow();
                if (win.IsVietnamese)
                    throw new InvalidOperationException("Default language MUST be English!");
                if (win.IsDarkTheme)
                    throw new InvalidOperationException("Default theme MUST be Light!");

                // 1. Default: English + Light
                RenderElementToPng(win.RootContainer, 1240, 820, Path.Combine(outDir, "1_en_light.png"));

                // 2. English + Dark
                win.SetTheme(true);
                RenderElementToPng(win.RootContainer, 1240, 820, Path.Combine(outDir, "2_en_dark.png"));

                // 3. Vietnamese + Dark
                win.SetLanguage(true);
                RenderElementToPng(win.RootContainer, 1240, 820, Path.Combine(outDir, "3_vi_dark.png"));

                // 4. Vietnamese + Light + Work & Professions tab
                win.SetTheme(false);
                win.SetCategory(AppCategory.Work);
                RenderElementToPng(win.RootContainer, 1240, 820, Path.Combine(outDir, "4_vi_light_work.png"));

                Console.WriteLine("SELF_TEST_PASSED (Apps=" + apps.Count + ", Output=" + outDir + ")");
                return 0;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("SELF_TEST_FAILED: " + ex.ToString());
                return 1;
            }
        }

        private static void RenderElementToPng(FrameworkElement element, int width, int height, string filePath)
        {
            Size size = new Size(width, height);
            element.Measure(size);
            element.Arrange(new Rect(new Point(0, 0), size));
            element.UpdateLayout();

            RenderTargetBitmap rtb = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
            rtb.Render(element);

            PngBitmapEncoder encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(rtb));
            using (FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write))
            {
                encoder.Save(fs);
            }
        }
    }
}
