using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using System.Xml;
using Microsoft.Win32;

namespace RetroThemeCenter
{
    public static class Native
    {
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern int SystemParametersInfo(int uAction, int uParam, string lpvParam, int fuWinIni);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern IntPtr FindWindow(string cls, string title);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern IntPtr FindWindowEx(IntPtr parent, IntPtr childAfter, string cls, string title);

        [DllImport("user32.dll")]
        public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll")]
        public static extern IntPtr SendMessage(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern bool PostMessage(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT { public int Left; public int Top; public int Right; public int Bottom; }

        [DllImport("user32.dll")]
        public static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        [DllImport("user32.dll")]
        public static extern IntPtr GetDC(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);

        [DllImport("gdi32.dll")]
        public static extern int GetDeviceCaps(IntPtr hdc, int nIndex);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern uint GetShortPathName(string lpszLongPath, StringBuilder lpszShortPath, uint cchBuffer);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern bool DeleteFile(string lpFileName);
    }

    public class ThemePreset
    {
        public string Key;
        public string DisplayName;
        public string Subtitle;
        public string IconKind;
        public string BaseRetroBarTheme;
        public bool BlurBehind;
        public bool Thumbnails;
        public bool ShowDesktopBtn;
        public string MenuStyle;
        public string SkinC1;
        public string SkinVariationC1;
        public string SkinC2;
        public string SkinVariationC2;
        public string SkinW7;
        public string SkinVariationW7;
        public string[] SkinOptions;
        public string MenuCaption;
        public int GlassOverride;
        public int GlassOpacity;
        public int GlassColor;
        public string WallpaperRelPath;
    }

    public class OnlineReleaseInfo
    {
        public string Tag = "";
        public string DownloadUrl = "";
        public string Error = "";
    }

    public class Program
    {
        static readonly string LocalApp = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        static readonly string ProgData = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
        static readonly string ProgFiles = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
        static readonly string Sys32Dir = Environment.GetFolderPath(Environment.SpecialFolder.System);

        static readonly string AppRoot = System.IO.Path.Combine(LocalApp, "RetroThemeCenter");
        static readonly string RetroBarDir = System.IO.Path.Combine(AppRoot, "RetroBar");
        static readonly string RetroBarExe = System.IO.Path.Combine(RetroBarDir, "RetroBar.exe");
        static readonly string RetroBarData = System.IO.Path.Combine(LocalApp, "RetroBar");
        static readonly string RetroBarThemesDir = System.IO.Path.Combine(RetroBarData, "Themes");
        static readonly string WallpapersDir = System.IO.Path.Combine(AppRoot, "Wallpapers");
        static readonly string OpenShellAppDir = System.IO.Path.Combine(AppRoot, "OpenShell");
        static readonly string OpenShellBundledLangDir = System.IO.Path.Combine(AppRoot, "OpenShell", "Languages");
        static readonly string OpenShellInstallDir = System.IO.Path.Combine(ProgFiles, "Open-Shell");
        static readonly string OpenShellExe = System.IO.Path.Combine(OpenShellInstallDir, "StartMenu.exe");
        static readonly string OpenShellProgDataLangDir = System.IO.Path.Combine(ProgData, "OpenShell", "Languages");
        static readonly string DwmDir = System.IO.Path.Combine(ProgData, "DWMBlurGlass", "Release");
        static readonly string DwmHostExe = System.IO.Path.Combine(DwmDir, "DWMBlurGlassHost.dll");
        static readonly string DwmGuiExe = System.IO.Path.Combine(DwmDir, "DWMBlurGlassGUI.exe");
        static readonly string DwmLangDir = System.IO.Path.Combine(DwmDir, "data", "lang");
        static readonly string DwmLangTemplatesDir = System.IO.Path.Combine(DwmLangDir, "_templates");
        static readonly string UserDwmLangTemplatesDir = System.IO.Path.Combine(AppRoot, "DwmLangTemplates");
#if NO_WALLPAPERS
        static readonly bool BundleWallpapers = false;
        static readonly string PayloadMarker = System.IO.Path.Combine(AppRoot, "payload_nowp_v14.txt");
#else
        static readonly bool BundleWallpapers = true;
        static readonly string PayloadMarker = System.IO.Path.Combine(AppRoot, "payload_clean_v14.txt");
#endif
        static readonly string OrigWallpaperPrefFile = System.IO.Path.Combine(AppRoot, "native_wallpaper.txt");

        static readonly string ScalePrefFile = System.IO.Path.Combine(AppRoot, "taskbar_scale.txt");
        static readonly string BtnStylePrefFile = System.IO.Path.Combine(AppRoot, "taskbar_btn_style.txt");
        static readonly string MultiMonPrefFile = System.IO.Path.Combine(AppRoot, "taskbar_multimon.txt");
        static readonly string GlassStrengthPrefFile = System.IO.Path.Combine(AppRoot, "glass_strength.txt");
        static readonly string LastNonZeroGlassPrefFile = System.IO.Path.Combine(AppRoot, "glass_last_nonzero.txt");
        static readonly string LastPresetPrefFile = System.IO.Path.Combine(AppRoot, "last_preset.txt");
        static readonly string LangPrefFile = System.IO.Path.Combine(AppRoot, "app_lang_pref.txt");
        static readonly string LiveProgressFile = System.IO.Path.Combine(AppRoot, "live_progress.txt");
        static readonly string StagingUpdatesDir = System.IO.Path.Combine(AppRoot, "UpdatesStaging");

        const string CurrentAppReleaseTag = "1.0.0";
        const string ProjectGitHubRepo = "nomooner/Windows-Classic-Theme-Center";
        const string ProjectRepoUrl = "https://github.com/nomooner/Windows-Classic-Theme-Center";
        const string ProjectReleasesUrl = "https://github.com/nomooner/Windows-Classic-Theme-Center/releases";
        const string RetroBarRepoUrl = "https://github.com/dremin/RetroBar";
        const string OpenShellRepoUrl = "https://github.com/Open-Shell/Open-Shell-Menu";
        const string DwmBlurGlassRepoUrl = "https://github.com/Maplespe/DWMBlurGlass";

        static UiText T()
        {
            return L10n.Get(GetSavedLangPref());
        }

        static void WriteLiveProgress(string msg)
        {
            try
            {
                Directory.CreateDirectory(AppRoot);
                File.WriteAllText(LiveProgressFile, msg ?? "", new UTF8Encoding(false));
            }
            catch { }
        }

        [STAThread]
        public static int Main(string[] args)
        {
            try
            {
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072; // TLS 1.2

                if (args != null && args.Length > 0)
                {
                    string cmd = args[0].ToLowerInvariant();
                    if (cmd == "--dwm-on") { ToggleDwmGlass(true); return 0; }
                    if (cmd == "--dwm-off") { ToggleDwmGlass(false); return 0; }
                    if (cmd == "--bootstrap-env")
                    {
                        bool upgradeLatest = args.Length > 1 && args[1] == "upgrade";
                        bool sysOpt = args.Length <= 2 || args[2] == "1";
                        BootstrapEnvironment(upgradeLatest, sysOpt);
                        return 0;
                    }
                    if (cmd == "--sync-symbols")
                    {
                        EnsureDwmDirectoryPermissions();
                        DownloadCurrentOsDwmSymbols();
                        AdaptDwmConfigForCurrentOs();
                        return 0;
                    }
                    if (cmd == "--install-dotnet9")
                    {
                        InstallOrUpgradeDotNetRuntime(9, false);
                        return 0;
                    }
                    if (cmd == "--apply-lang" && args.Length >= 2)
                    {
                        ApplyUnifiedPluginLanguageElevated(args[1]);
                        return 0;
                    }
                    if (cmd == "--set-autostart" && args.Length >= 4)
                    {
                        ApplyAutoStartElevated(args[1] == "1", args[2] == "1", args[3] == "1");
                        return 0;
                    }
                    if (cmd == "--apply-staged-updates")
                    {
                        ApplyStagedAdminUpdates();
                        return 0;
                    }
                    if (cmd == "--install-bundled-openshell")
                    {
                        InstallBundledOpenShellSilent(true);
                        return 0;
                    }
                    if (cmd == "--self-test")
                    {
                        return RunHeadlessSelfTest();
                    }
                }

                EnsurePayloadExtracted();
                var app = new Application();
                var win = BuildMainWindow();
                app.Run(win);
                return 0;
            }
            catch (Exception ex)
            {
                UiText t = T();
                MessageBox.Show(t.StartupErrPrefix + ex.Message, t.AppTitle, MessageBoxButton.OK, MessageBoxImage.Error);
                return 1;
            }
        }

        static int RunHeadlessSelfTest()
        {
            try
            {
                // 1. Validate all 10 UI localizations and all 15 theme presets
                foreach (var opt in L10n.SupportedLanguages)
                {
                    var lt = L10n.Get(opt.Code);
                    if (lt == null || string.IsNullOrEmpty(lt.AppTitle) || string.IsNullOrEmpty(lt.BundledOfflineBanner))
                        throw new Exception("Missing localization fields for " + opt.Code);
                    var presets = GetPresetList(lt);
                    if (presets == null || presets.Count < 15)
                        throw new Exception("Unexpected preset count for " + opt.Code);
                }

                // 2. Validate embedded RetroPayload.zip integrity (all 3 plugins + 9 Open-Shell language DLLs)
                var asm = Assembly.GetExecutingAssembly();
                using (var stream = asm.GetManifestResourceStream("RetroPayload.zip"))
                {
                    if (stream == null) throw new Exception("Embedded RetroPayload.zip resource is missing.");
                    using (var archive = new ZipArchive(stream, ZipArchiveMode.Read))
                    {
                        bool hasRb = false, hasOs = false, hasDwmGui = false, hasDwmHost = false, hasDwmExt = false, hasDwmIni = false;
                        int osLangDlls = 0, wpCount = 0;
                        foreach (var e in archive.Entries)
                        {
                            string fn = e.FullName.Replace('\\', '/');
                            if (fn.Equals("RetroBar/App/RetroBar.exe", StringComparison.OrdinalIgnoreCase) && e.Length > 1024 * 1024) hasRb = true;
                            if ((fn.StartsWith("OpenShell/OpenShellSetup64", StringComparison.OrdinalIgnoreCase) && fn.EndsWith(".msi", StringComparison.OrdinalIgnoreCase) && e.Length > 1024 * 1024) ||
                                (fn.StartsWith("OpenShell/OpenShellSetup", StringComparison.OrdinalIgnoreCase) && fn.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) && e.Length > 1024 * 1024))
                                hasOs = true;
                            if (fn.StartsWith("OpenShell/Languages/", StringComparison.OrdinalIgnoreCase) && fn.EndsWith(".dll", StringComparison.OrdinalIgnoreCase) && e.Length > 10240)
                                osLangDlls++;
                            if (fn.Equals("DWMBlurGlass/DWMBlurGlassGUI.exe", StringComparison.OrdinalIgnoreCase) && e.Length > 50000) hasDwmGui = true;
                            if (fn.Equals("DWMBlurGlass/DWMBlurGlassHost.dll", StringComparison.OrdinalIgnoreCase) && e.Length > 50000) hasDwmHost = true;
                            if (fn.Equals("DWMBlurGlass/DWMBlurGlassExt.dll", StringComparison.OrdinalIgnoreCase) && e.Length > 50000) hasDwmExt = true;
                            if (fn.Equals("DWMBlurGlass/data/Vista_Aero_Stable.ini", StringComparison.OrdinalIgnoreCase) && e.Length > 50) hasDwmIni = true;
                            if (fn.StartsWith("Wallpapers/", StringComparison.OrdinalIgnoreCase) && e.Length > 10240) wpCount++;
                        }
                        if (!hasRb) throw new Exception("Self-test failed: RetroBar.exe missing or corrupted in payload.");
                        if (!hasOs) throw new Exception("Self-test failed: Open-Shell MSI/EXE installer missing in payload.");
                        if (osLangDlls < 9) throw new Exception("Self-test failed: Expected >= 9 Open-Shell language DLLs, found " + osLangDlls);
                        if (!hasDwmGui || !hasDwmHost || !hasDwmExt || !hasDwmIni)
                            throw new Exception("Self-test failed: DWMBlurGlass core binaries or tuned config missing in payload.");
                        if (BundleWallpapers && wpCount < 24)
                            throw new Exception("Self-test failed: Expected >= 24 Windows wallpapers in Full edition, found " + wpCount);

                        string parsedMsiVer = GetBundledInstallerVersion(@"C:\OpenShellSetup64_4_4_198.msi", T());
                        if (parsedMsiVer != "4.4.198" || CompareVersions("v4.4.198", parsedMsiVer) != 0)
                            throw new Exception("Self-test failed: OpenShellSetup64 version parser returned '" + parsedMsiVer + "' instead of '4.4.198'.");

                        // 3. Validate 3-way Aero Glass sync invariants across all 4 glass themes (Vista, Win7, Longhorn, Win81) at 0% / 65% / 100%
                        var testPresets = GetPresetList(T());
                        string[] glassKeys = new[] { "Vista", "Win7", "Longhorn", "Win81" };
                        foreach (string gk in glassKeys)
                        {
                            ThemePreset gp = testPresets.FirstOrDefault(p => p.Key == gk);
                            if (gp == null || !gp.BlurBehind)
                                throw new Exception("Self-test failed: Expected BlurBehind=true for glass preset " + gk);

                            int eg0, go0, gop0, eg65, go65, gop65, eg100, go100, gop100;
                            string sk0, sk65, sk100;
                            string[] so0, so65, so100;
                            ResolveOpenShellEffectiveGlass(gp, 0, out eg0, out go0, out gop0, out sk0, out so0);
                            ResolveOpenShellEffectiveGlass(gp, 65, out eg65, out go65, out gop65, out sk65, out so65);
                            ResolveOpenShellEffectiveGlass(gp, 100, out eg100, out go100, out gop100, out sk100, out so100);

                            if (eg0 != 0 || gop0 != 100 || !so0.Contains("OPAQUE=1"))
                                throw new Exception("Self-test failed: 0% Open-Shell glass OFF invariant broken for " + gk);
                            if (eg65 != 1 || eg100 != 1 || !(gop0 > gop65 && gop65 > gop100) || gop100 != 0)
                                throw new Exception("Self-test failed: Open-Shell 0%->65%->100% monotonic glass curve broken for " + gk);
                            if (!so65.Contains("DISABLE_MASK=1") || !so100.Contains("DISABLE_MASK=1") || !so100.Contains("OPAQUE=0"))
                                throw new Exception("Self-test failed: Open-Shell DISABLE_MASK=1 / OPAQUE=0 missing for " + gk);

                            if (gp.BaseRetroBarTheme != "Windows 7 Aero")
                            {
                                string bx0 = BuildGlassTaskbarBrushesXaml(gp.BaseRetroBarTheme, 0);
                                string bx100 = BuildGlassTaskbarBrushesXaml(gp.BaseRetroBarTheme, 100);
                                if (string.IsNullOrEmpty(bx0) || string.IsNullOrEmpty(bx100) || bx0 == bx100)
                                    throw new Exception("Self-test failed: RetroBar taskbar brush XAML did not scale across 0%..100% for " + gk);
                            }
                        }
                    }
                }
                return 0;
            }
            catch (Exception ex)
            {
                try { Console.Error.WriteLine("SELF_TEST_FAILED: " + ex.Message); } catch { }
                return 2;
            }
        }

        // ======================== PAYLOAD EXTRACTION & UNBLOCK ========================

        static void UnblockFile(string path)
        {
            if (string.IsNullOrEmpty(path)) return;
            try { Native.DeleteFile(path + ":Zone.Identifier"); } catch { }
        }

        static void EnsurePayloadExtracted()
        {
            bool needExtract = !File.Exists(PayloadMarker) || !File.Exists(RetroBarExe) || (BundleWallpapers && !Directory.Exists(WallpapersDir));
            bool needDwm = !File.Exists(DwmGuiExe);

            if (needExtract || needDwm)
            {
                if (needExtract)
                {
                    try
                    {
                        if (Directory.Exists(RetroBarThemesDir))
                        {
                            foreach (var oldCustom in Directory.GetFiles(RetroBarThemesDir, "Custom *.xaml"))
                            {
                                try
                                {
                                    string cTxt = File.ReadAllText(oldCustom, Encoding.UTF8);
                                    if (cTxt.IndexOf("pack://application:", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                        cTxt.IndexOf("Windows 8.1 Metro", StringComparison.OrdinalIgnoreCase) >= 0)
                                    {
                                        File.Delete(oldCustom);
                                    }
                                }
                                catch { }
                            }
                            string oldW81Theme = System.IO.Path.Combine(RetroBarThemesDir, "Windows 8.1 Metro.xaml");
                            if (File.Exists(oldW81Theme)) File.Delete(oldW81Theme);
                        }
                        string oldW81Base = System.IO.Path.Combine(RetroBarData, @"BaseThemes\Windows 8.1 Metro.xaml");
                        if (File.Exists(oldW81Base)) File.Delete(oldW81Base);

                        foreach (string deprecatedWpDir in new[] { "Linux-CLI", "Ubuntu", "macOS" })
                        {
                            string oldDir = System.IO.Path.Combine(WallpapersDir, deprecatedWpDir);
                            if (Directory.Exists(oldDir))
                            {
                                try { Directory.Delete(oldDir, true); } catch { }
                            }
                        }

                        if (Directory.Exists(OpenShellAppDir))
                        {
                            foreach (var oldSetup in Directory.GetFiles(OpenShellAppDir, "OpenShellSetup*.*"))
                            {
                                try { File.Delete(oldSetup); } catch { }
                            }
                        }
                    }
                    catch { }
                }

                var asm = Assembly.GetExecutingAssembly();
                using (var stream = asm.GetManifestResourceStream("RetroPayload.zip"))
                {
                    if (stream == null) throw new Exception(T().MissingPayloadErr);
                    using (var archive = new ZipArchive(stream, ZipArchiveMode.Read))
                    {
                        foreach (var entry in archive.Entries)
                        {
                            if (string.IsNullOrEmpty(entry.Name)) continue;
                            string rel = entry.FullName.Replace('/', '\\');
                            string target = null;

                            if (rel.StartsWith(@"RetroBar\App\", StringComparison.OrdinalIgnoreCase))
                                target = System.IO.Path.Combine(RetroBarDir, rel.Substring(@"RetroBar\App\".Length));
                            else if (rel.StartsWith(@"RetroBar\Data\", StringComparison.OrdinalIgnoreCase))
                                target = System.IO.Path.Combine(RetroBarData, rel.Substring(@"RetroBar\Data\".Length));
                            else if (rel.StartsWith(@"Wallpapers\", StringComparison.OrdinalIgnoreCase))
                                target = System.IO.Path.Combine(WallpapersDir, rel.Substring(@"Wallpapers\".Length));
                            else if (rel.StartsWith(@"OpenShell\", StringComparison.OrdinalIgnoreCase))
                                target = System.IO.Path.Combine(AppRoot, "OpenShell", rel.Substring(@"OpenShell\".Length));
                            else if (rel.StartsWith(@"DWMBlurGlass\", StringComparison.OrdinalIgnoreCase))
                            {
                                string sub = rel.Substring(@"DWMBlurGlass\".Length);
                                target = System.IO.Path.Combine(DwmDir, sub);

                                // Also mirror clean DWMBlurGlass XML language templates into user-writable AppRoot
                                if (sub.StartsWith(@"data\lang\", StringComparison.OrdinalIgnoreCase) && sub.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
                                {
                                    try
                                    {
                                        Directory.CreateDirectory(UserDwmLangTemplatesDir);
                                        string userTpl = System.IO.Path.Combine(UserDwmLangTemplatesDir, System.IO.Path.GetFileName(sub));
                                        entry.ExtractToFile(userTpl, true);
                                        UnblockFile(userTpl);
                                    }
                                    catch { }
                                }

                                if (File.Exists(target) && sub.Equals(@"data\config.ini", StringComparison.OrdinalIgnoreCase))
                                    continue;
                            }

                            if (string.IsNullOrEmpty(target)) continue;
                            try
                            {
                                string dir = System.IO.Path.GetDirectoryName(target);
                                if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
                                if (!needExtract && File.Exists(target))
                                {
                                    var fi = new FileInfo(target);
                                    if (fi.Length == entry.Length) continue;
                                }
                                entry.ExtractToFile(target, true);
                                UnblockFile(target);
                            }
                            catch { }
                        }
                    }
                }

                AdaptDwmConfigForCurrentOs();
                TrySyncDwmLangTemplates();
                TryCopyBundledOpenShellDllsToProgData();
                TryApplyDwmLocalizedXml(GetSavedLangPref());

                try
                {
                    Directory.CreateDirectory(AppRoot);
                    File.WriteAllText(PayloadMarker, DateTime.Now.ToString("s"));
                }
                catch { }
            }
            else
            {
                TryCopyBundledOpenShellDllsToProgData();
            }
        }

        // ======================== CROSS-WIN10/11 OS & PDB SYMBOL HELPERS ========================

        static bool IsWindows11OrNewer()
        {
            try
            {
                using (var k = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion", false))
                {
                    if (k != null)
                    {
                        object cb = k.GetValue("CurrentBuildNumber") ?? k.GetValue("CurrentBuild");
                        int build;
                        if (cb != null && int.TryParse(cb.ToString(), out build))
                            return build >= 22000;
                    }
                }
            }
            catch { }
            return Environment.OSVersion.Version.Build >= 22000;
        }

        static int PeRvaToOffset(byte[] data, int peOffset, uint rva)
        {
            ushort numSections = BitConverter.ToUInt16(data, peOffset + 6);
            ushort optHeaderSize = BitConverter.ToUInt16(data, peOffset + 20);
            int secTable = peOffset + 24 + optHeaderSize;
            for (int i = 0; i < numSections; i++)
            {
                int s = secTable + i * 40;
                if (s + 24 > data.Length) break;
                uint virtSize = BitConverter.ToUInt32(data, s + 8);
                uint virtAddr = BitConverter.ToUInt32(data, s + 12);
                uint rawSize = BitConverter.ToUInt32(data, s + 16);
                uint rawPtr = BitConverter.ToUInt32(data, s + 20);
                uint span = Math.Max(virtSize, rawSize);
                if (rva >= virtAddr && rva < virtAddr + span)
                    return (int)(rawPtr + (rva - virtAddr));
            }
            return -1;
        }

        static string GetSystemDllPdbRelativePath(string dllPath, out string downloadUrl)
        {
            downloadUrl = null;
            if (!File.Exists(dllPath)) return null;
            try
            {
                byte[] data = File.ReadAllBytes(dllPath);
                if (data.Length < 0x100) return null;
                int pe = BitConverter.ToInt32(data, 0x3C);
                if (pe <= 0 || pe + 180 >= data.Length) return null;
                ushort magic = BitConverter.ToUInt16(data, pe + 24);
                int dataDirOffset = pe + 24 + (magic == 0x20B ? 112 : 96);
                uint debugRva = BitConverter.ToUInt32(data, dataDirOffset + 48);
                uint debugSize = BitConverter.ToUInt32(data, dataDirOffset + 52);
                if (debugRva == 0 || debugSize < 28) return null;
                int debugOff = PeRvaToOffset(data, pe, debugRva);
                if (debugOff < 0) return null;
                int count = (int)(debugSize / 28);
                for (int i = 0; i < count; i++)
                {
                    int entry = debugOff + i * 28;
                    if (entry + 28 > data.Length) break;
                    uint type = BitConverter.ToUInt32(data, entry + 12);
                    if (type == 2)
                    {
                        uint cvPtr = BitConverter.ToUInt32(data, entry + 24);
                        if (cvPtr > 0 && cvPtr + 25 < data.Length)
                        {
                            string sig = Encoding.ASCII.GetString(data, (int)cvPtr, 4);
                            if (sig == "RSDS")
                            {
                                byte[] gBytes = new byte[16];
                                Array.Copy(data, (int)cvPtr + 4, gBytes, 0, 16);
                                Guid g = new Guid(gBytes);
                                uint age = BitConverter.ToUInt32(data, (int)cvPtr + 20);
                                int nameStart = (int)cvPtr + 24;
                                int nameEnd = nameStart;
                                while (nameEnd < data.Length && data[nameEnd] != 0) nameEnd++;
                                string pdbName = System.IO.Path.GetFileName(Encoding.UTF8.GetString(data, nameStart, nameEnd - nameStart));
                                string hash = g.ToString("N").ToUpperInvariant() + age.ToString(CultureInfo.InvariantCulture);
                                downloadUrl = "https://msdl.microsoft.com/download/symbols/" + pdbName + "/" + hash + "/" + pdbName;
                                return pdbName + "\\" + hash + "\\" + pdbName;
                            }
                        }
                    }
                }
            }
            catch { }
            return null;
        }

        static bool AreCurrentOsDwmSymbolsReady()
        {
            string symRoot = System.IO.Path.Combine(DwmDir, "data", "symbols");
            if (!Directory.Exists(symRoot)) return false;

            string u1, u2;
            string p1 = GetSystemDllPdbRelativePath(System.IO.Path.Combine(Sys32Dir, "dwmcore.dll"), out u1);
            string p2 = GetSystemDllPdbRelativePath(System.IO.Path.Combine(Sys32Dir, "uDWM.dll"), out u2);
            if (string.IsNullOrEmpty(p1) || string.IsNullOrEmpty(p2))
            {
                return Directory.GetFiles(symRoot, "*.pdb", SearchOption.AllDirectories).Length >= 2;
            }

            string f1 = System.IO.Path.Combine(symRoot, p1);
            string f2 = System.IO.Path.Combine(symRoot, p2);
            return File.Exists(f1) && new FileInfo(f1).Length > 10240
                && File.Exists(f2) && new FileInfo(f2).Length > 10240;
        }

        static void EnsureDwmDirectoryPermissions()
        {
            try
            {
                string dwmRoot = System.IO.Path.Combine(ProgData, "DWMBlurGlass");
                if (Directory.Exists(dwmRoot))
                {
                    RunHiddenCode("icacls.exe", "\"" + dwmRoot + "\" /grant \"*S-1-5-32-545:(OI)(CI)RX\" \"*S-1-15-2-1:(OI)(CI)RX\" /T /Q");
                }
            }
            catch { }
        }

        static bool DownloadCurrentOsDwmSymbols()
        {
            try
            {
                UiText t = T();
                string symRoot = System.IO.Path.Combine(DwmDir, "data", "symbols");
                Directory.CreateDirectory(symRoot);

                foreach (string dllName in new[] { "dwmcore.dll", "uDWM.dll" })
                {
                    string url;
                    string rel = GetSystemDllPdbRelativePath(System.IO.Path.Combine(Sys32Dir, dllName), out url);
                    if (string.IsNullOrEmpty(rel) || string.IsNullOrEmpty(url)) continue;

                    string dst = System.IO.Path.Combine(symRoot, rel);
                    if (File.Exists(dst) && new FileInfo(dst).Length > 10240) continue;

                    string pdbShort = System.IO.Path.GetFileName(dst);
                    string tmp = dst + ".downloading";
                    DownloadFileWithTls(url, tmp, string.Format(t.ProgMatchingPdbFmt, pdbShort));
                    if (File.Exists(tmp) && new FileInfo(tmp).Length > 10240)
                    {
                        if (File.Exists(dst)) File.Delete(dst);
                        File.Move(tmp, dst);
                        UnblockFile(dst);
                    }
                }
                return AreCurrentOsDwmSymbolsReady();
            }
            catch
            {
                return false;
            }
        }

        static void AdaptDwmConfigForCurrentOs()
        {
            try
            {
                string cfg = System.IO.Path.Combine(DwmDir, "data", "config.ini");
                string vistaCfg = System.IO.Path.Combine(DwmDir, "data", "Vista_Aero_Stable.ini");
                if (!File.Exists(cfg) && File.Exists(vistaCfg))
                    File.Copy(vistaCfg, cfg, true);
                if (!File.Exists(cfg)) return;

                bool isWin11 = IsWindows11OrNewer();
                string text = File.ReadAllText(cfg, Encoding.UTF8);
                string wantExtend = isWin11 ? "extendBorder=false" : "extendBorder=true";
                string updated = Regex.Replace(text, @"extendBorder\s*=\s*(true|false)", wantExtend, RegexOptions.IgnoreCase);
                updated = Regex.Replace(updated, @"overrideAccent\s*=\s*(true|false)", "overrideAccent=true", RegexOptions.IgnoreCase);
                if (updated != text)
                    File.WriteAllText(cfg, updated, new UTF8Encoding(false));
                UpdateDwmConfigForGlassStrength(GetSavedGlassStrength(), false);
            }
            catch { }
        }

        static void ApplyCrossPcSystemVisualOptimizations(bool needBlur)
        {
            if (needBlur)
            {
                try
                {
                    using (var k = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
                    {
                        if (k != null)
                        {
                            object cur = k.GetValue("EnableTransparency");
                            if (cur == null || Convert.ToInt32(cur) == 0)
                                k.SetValue("EnableTransparency", 1, RegistryValueKind.DWord);
                        }
                    }
                }
                catch { }
            }

            try
            {
                using (var sm = Registry.CurrentUser.CreateSubKey(@"Software\OpenShell\StartMenu\Settings"))
                {
                    if (sm != null)
                    {
                        sm.SetValue("OpenWindowsMenu", 0, RegistryValueKind.DWord);
                    }
                }
            }
            catch { }
        }

        // ======================== UNIFIED MULTI-LANGUAGE LOCALIZATION (APP + 3 PLUGINS) ========================

        static string GetSavedLangPref()
        {
            try
            {
                if (File.Exists(LangPrefFile))
                {
                    string v = File.ReadAllText(LangPrefFile, Encoding.UTF8).Trim();
                    if (!string.IsNullOrEmpty(v)) return v;
                }
            }
            catch { }
            return "Auto";
        }

        static void SaveLangPref(string pref)
        {
            try
            {
                Directory.CreateDirectory(AppRoot);
                File.WriteAllText(LangPrefFile, string.IsNullOrEmpty(pref) ? "Auto" : pref, new UTF8Encoding(false));
            }
            catch { }
        }

        static string GetDwmTemplatesSourceDir()
        {
            if (Directory.Exists(UserDwmLangTemplatesDir) && Directory.GetFiles(UserDwmLangTemplatesDir, "*.xml").Length >= 5)
                return UserDwmLangTemplatesDir;
            if (Directory.Exists(DwmLangTemplatesDir) && Directory.GetFiles(DwmLangTemplatesDir, "*.xml").Length >= 5)
                return DwmLangTemplatesDir;
            return DwmLangDir;
        }

        static void TrySyncDwmLangTemplates()
        {
            try
            {
                if (!Directory.Exists(DwmLangDir)) return;
                Directory.CreateDirectory(DwmLangTemplatesDir);

                if (Directory.Exists(UserDwmLangTemplatesDir))
                {
                    foreach (var f in Directory.GetFiles(UserDwmLangTemplatesDir, "*.xml"))
                    {
                        string dst = System.IO.Path.Combine(DwmLangTemplatesDir, System.IO.Path.GetFileName(f));
                        File.Copy(f, dst, true);
                        UnblockFile(dst);
                    }
                }
                else
                {
                    foreach (var f in Directory.GetFiles(DwmLangDir, "*.xml"))
                    {
                        string dst = System.IO.Path.Combine(DwmLangTemplatesDir, System.IO.Path.GetFileName(f));
                        if (!File.Exists(dst))
                        {
                            File.Copy(f, dst, false);
                            UnblockFile(dst);
                        }
                    }
                }

                // Clean legacy .orig.bak files from older versions
                foreach (var bak in Directory.GetFiles(DwmLangDir, "*.orig.bak"))
                {
                    try { File.Delete(bak); } catch { }
                }
            }
            catch { }
        }

        static void TryCopyBundledOpenShellDllsToProgData()
        {
            try
            {
                if (!Directory.Exists(OpenShellBundledLangDir)) return;
                Directory.CreateDirectory(OpenShellProgDataLangDir);
                foreach (var dll in Directory.GetFiles(OpenShellBundledLangDir, "*.dll"))
                {
                    string dst = System.IO.Path.Combine(OpenShellProgDataLangDir, System.IO.Path.GetFileName(dll));
                    if (!File.Exists(dst) || new FileInfo(dst).Length != new FileInfo(dll).Length)
                    {
                        File.Copy(dll, dst, true);
                        UnblockFile(dst);
                    }
                }
            }
            catch { }
        }

        static bool TryApplyDwmLocalizedXml(string pref)
        {
            try
            {
                if (!Directory.Exists(DwmLangDir)) return true;
                TrySyncDwmLangTemplates();
                string tplDir = GetDwmTemplatesSourceDir();
                if (!Directory.Exists(tplDir)) return false;

                // 1. Restore all clean XML language files from templates
                foreach (var tpl in Directory.GetFiles(tplDir, "*.xml"))
                {
                    string dst = System.IO.Path.Combine(DwmLangDir, System.IO.Path.GetFileName(tpl));
                    File.Copy(tpl, dst, true);
                    UnblockFile(dst);
                }

                // 2. Resolve target DWM XML (automatically defaults to en-US.xml if DWM lacks target language!)
                string targetCulture = L10n.ResolveTargetPluginCulture(pref);
                bool fbDwm;
                string chosenXmlName = L10n.ResolveDwmXmlFileName(targetCulture, tplDir, out fbDwm);
                string chosenXmlSrc = System.IO.Path.Combine(tplDir, chosenXmlName);
                if (!File.Exists(chosenXmlSrc)) return false;

                // 3. Ensure DWMBlurGlassGUI loads chosenXmlSrc even when OS UI language differs or lacks native pack
                string osCulture = L10n.GetOsCulture().Name;
                if (!string.IsNullOrEmpty(osCulture))
                {
                    string osBase = osCulture.Split('-')[0];
                    string osExactDst = System.IO.Path.Combine(DwmLangDir, osCulture + ".xml");
                    File.Copy(chosenXmlSrc, osExactDst, true);
                    UnblockFile(osExactDst);

                    if (!osBase.Equals("en", StringComparison.OrdinalIgnoreCase))
                    {
                        foreach (var m in Directory.GetFiles(DwmLangDir, osBase + "*.xml"))
                        {
                            File.Copy(chosenXmlSrc, m, true);
                            UnblockFile(m);
                        }
                    }
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        static void ResolveAllThreePluginLanguages(string pref, out string targetCulture, out string rbLang, out string osLang, out string dwmXml, out bool anyFallbackToEnglish)
        {
            targetCulture = L10n.ResolveTargetPluginCulture(pref);
            bool fbRb, fbOs, fbDwm;
            rbLang = L10n.ResolveRetroBarLanguage(targetCulture, out fbRb);
            osLang = L10n.ResolveOpenShellLanguage(targetCulture, OpenShellBundledLangDir, OpenShellProgDataLangDir, OpenShellInstallDir, out fbOs);
            dwmXml = L10n.ResolveDwmXmlFileName(targetCulture, GetDwmTemplatesSourceDir(), out fbDwm);
            anyFallbackToEnglish = fbRb || fbOs || fbDwm;
        }

        static string ReadXmlLocalAttr(string xmlPath)
        {
            if (!File.Exists(xmlPath)) return null;
            try
            {
                string head = File.ReadAllText(xmlPath, Encoding.UTF8);
                var m = Regex.Match(head, "local\\s*=\\s*\"([^\"]+)\"", RegexOptions.IgnoreCase);
                return m.Success ? m.Groups[1].Value : null;
            }
            catch { return null; }
        }

        static bool IsPluginLocalizationActive(string pref, out string displayTargetName, out bool anyFallback)
        {
            string targetCulture, rbLang, osLang, dwmXml;
            ResolveAllThreePluginLanguages(pref, out targetCulture, out rbLang, out osLang, out dwmXml, out anyFallback);
            displayTargetName = L10n.GetLanguageNativeShortName(targetCulture);

            // 1. Check Open-Shell DLL & HKCU Language setting
            bool osDllOk = string.Equals(osLang, "en-US", StringComparison.OrdinalIgnoreCase)
                        || !File.Exists(OpenShellExe)
                        || File.Exists(System.IO.Path.Combine(OpenShellProgDataLangDir, osLang + ".dll"))
                        || File.Exists(System.IO.Path.Combine(OpenShellInstallDir, osLang + ".dll"));
            bool osRegOk = false;
            try
            {
                using (var k = Registry.CurrentUser.OpenSubKey(@"Software\OpenShell\OpenShell\Settings", false))
                {
                    if (k != null && string.Equals(Convert.ToString(k.GetValue("Language")), osLang, StringComparison.OrdinalIgnoreCase))
                        osRegOk = true;
                }
            }
            catch { }

            // 2. Check RetroBar settings.json Language
            bool rbOk = true;
            string rbCfg = System.IO.Path.Combine(RetroBarData, "settings.json");
            if (File.Exists(rbCfg))
            {
                try
                {
                    string txt = File.ReadAllText(rbCfg, Encoding.UTF8);
                    var m = Regex.Match(txt, "\"Language\"\\s*:\\s*\"([^\"]*)\"");
                    rbOk = m.Success && string.Equals(m.Groups[1].Value, rbLang, StringComparison.OrdinalIgnoreCase);
                }
                catch { }
            }

            // 3. Check DWMBlurGlass active XML
            bool dwmOk = true;
            if (Directory.Exists(DwmLangDir))
            {
                string tplPath = System.IO.Path.Combine(GetDwmTemplatesSourceDir(), dwmXml);
                string expectedLocal = ReadXmlLocalAttr(tplPath);
                string osCulture = L10n.GetOsCulture().Name;
                string activePath = System.IO.Path.Combine(DwmLangDir, osCulture + ".xml");
                if (!File.Exists(activePath))
                    activePath = System.IO.Path.Combine(DwmLangDir, "en-US.xml");
                string actualLocal = ReadXmlLocalAttr(activePath);
                if (!string.IsNullOrEmpty(expectedLocal) && !string.IsNullOrEmpty(actualLocal))
                    dwmOk = string.Equals(expectedLocal, actualLocal, StringComparison.OrdinalIgnoreCase);
            }

            return osDllOk && osRegOk && rbOk && dwmOk;
        }

        static bool ApplyUnifiedPluginLanguageUser(string pref, out bool needElevation)
        {
            SaveLangPref(pref);

            string targetCulture, rbLang, osLang, dwmXml;
            bool anyFallback;
            ResolveAllThreePluginLanguages(pref, out targetCulture, out rbLang, out osLang, out dwmXml, out anyFallback);

            // 1. RetroBar settings.json (with English fallback when unsupported)
            string rbCfg = System.IO.Path.Combine(RetroBarData, "settings.json");
            if (File.Exists(rbCfg))
            {
                try
                {
                    string txt = File.ReadAllText(rbCfg, Encoding.UTF8);
                    string replaced = Regex.Replace(txt, "\"Language\"\\s*:\\s*\"[^\"]*\"", "\"Language\": \"" + rbLang + "\"");
                    File.WriteAllText(rbCfg, replaced, new UTF8Encoding(false));
                }
                catch { }
            }

            // 2. Open-Shell HKCU registry (with en-US fallback when DLL unavailable)
            try
            {
                using (var shared = Registry.CurrentUser.CreateSubKey(@"Software\OpenShell\OpenShell\Settings"))
                {
                    shared.SetValue("Language", osLang, RegistryValueKind.String);
                }
                using (var sm = Registry.CurrentUser.CreateSubKey(@"Software\OpenShell\StartMenu\Settings"))
                {
                    sm.SetValue("Language", osLang, RegistryValueKind.String);
                }
            }
            catch { }

            // 3. Attempt non-elevated ProgramData language sync first
            TryCopyBundledOpenShellDllsToProgData();
            bool osDllReady = string.Equals(osLang, "en-US", StringComparison.OrdinalIgnoreCase)
                           || File.Exists(System.IO.Path.Combine(OpenShellProgDataLangDir, osLang + ".dll"))
                           || File.Exists(System.IO.Path.Combine(OpenShellInstallDir, osLang + ".dll"));
            bool dwmXmlApplied = TryApplyDwmLocalizedXml(pref);
            needElevation = !osDllReady || !dwmXmlApplied;

            // 4. Reload live running plugins if active (and if no elevation step is pending to reload Open-Shell after DLL copy)
            if (Process.GetProcessesByName("RetroBar").Length > 0 && File.Exists(RetroBarExe))
            {
                GracefulStopRetroBar(false);
                Process.Start(new ProcessStartInfo { FileName = RetroBarExe, UseShellExecute = true });
            }
            if (!needElevation && Process.GetProcessesByName("StartMenu").Length > 0 && File.Exists(OpenShellExe))
            {
                try
                {
                    RunHiddenCode(OpenShellExe, "-exit");
                    Thread.Sleep(400);
                    Process.Start(new ProcessStartInfo { FileName = OpenShellExe, UseShellExecute = true });
                }
                catch { }
            }

            return anyFallback;
        }

        static void ApplyUnifiedPluginLanguageElevated(string pref)
        {
            bool needElev;
            ApplyUnifiedPluginLanguageUser(pref, out needElev);
            TryCopyBundledOpenShellDllsToProgData();
            TryApplyDwmLocalizedXml(pref);

            if (Process.GetProcessesByName("StartMenu").Length > 0 && File.Exists(OpenShellExe))
            {
                try
                {
                    RunHiddenCode(OpenShellExe, "-exit");
                    Thread.Sleep(400);
                    Process.Start(new ProcessStartInfo { FileName = OpenShellExe, UseShellExecute = true });
                }
                catch { }
            }
        }

        // ======================== ENVIRONMENT & VERSIONS ========================

        static string GetDotNetDesktopVersion(int major)
        {
            string dir = System.IO.Path.Combine(ProgFiles, "dotnet", "shared", "Microsoft.WindowsDesktop.App");
            if (!Directory.Exists(dir)) return null;
            string prefix = major + ".";
            var matches = Directory.GetDirectories(dir)
                                   .Select(d => System.IO.Path.GetFileName(d))
                                   .Where(n => n.StartsWith(prefix))
                                   .OrderByDescending(n =>
                                   {
                                       Version v;
                                       return Version.TryParse(NormalizeVer(n), out v) ? v : new Version(0, 0);
                                   })
                                   .ToList();
            return matches.Count > 0 ? matches[0] : null;
        }

        static bool HasDotNetDesktopRuntime(int major)
        {
            return !string.IsNullOrEmpty(GetDotNetDesktopVersion(major));
        }

        static bool InstallOrUpgradeDotNetRuntime(int major, bool forceUpgrade)
        {
            if (!forceUpgrade && HasDotNetDesktopRuntime(major)) return true;

            UiText t = T();
            try
            {
                string url = "https://aka.ms/dotnet/" + major + ".0/windowsdesktop-runtime-win-x64.exe";
                string installer = System.IO.Path.Combine(StagingUpdatesDir, "windowsdesktop-runtime-" + major + "-x64.exe");
                DownloadFileWithTls(url, installer, string.Format(t.ProgDownloadingDotNetFmt, major));
                UnblockFile(installer);
                if (File.Exists(installer) && new FileInfo(installer).Length > 1024 * 1024)
                {
                    WriteLiveProgress(string.Format(t.ProgInstallingDotNetFmt, major));
                    int code = RunHiddenCode(installer, "/install /quiet /norestart");
                    try { File.Delete(installer); } catch { }
                    if (code == 0 || code == 3010 || code == 1638 || HasDotNetDesktopRuntime(major))
                        return true;
                }
            }
            catch { }

            WriteLiveProgress(string.Format(t.ProgWingetDotNetFmt, major));
            RunHiddenCode("winget.exe", "install --id Microsoft.DotNet.DesktopRuntime." + major + " --exact --silent --accept-package-agreements --accept-source-agreements");
            if (forceUpgrade)
                RunHiddenCode("winget.exe", "upgrade --id Microsoft.DotNet.DesktopRuntime." + major + " --exact --silent --accept-package-agreements --accept-source-agreements");

            return HasDotNetDesktopRuntime(major);
        }

        static string GetCleanExeVersion(string path, UiText t)
        {
            if (!File.Exists(path)) return t.VerNotInstalled;
            try
            {
                var vi = FileVersionInfo.GetVersionInfo(path);
                string raw = !string.IsNullOrEmpty(vi.ProductVersion) ? vi.ProductVersion : vi.FileVersion;
                if (string.IsNullOrEmpty(raw)) return t.VerInstalled;
                int plus = raw.IndexOf('+');
                if (plus > 0) raw = raw.Substring(0, plus);
                raw = raw.Trim();
                var parts = raw.Split('.');
                if (parts.Length == 4 && parts[3] == "0")
                    raw = parts[0] + "." + parts[1] + "." + parts[2];
                return "v" + raw.TrimStart('v', 'V');
            }
            catch
            {
                return t.VerInstalled;
            }
        }

        static string NormalizeVer(string v)
        {
            if (string.IsNullOrEmpty(v)) return "";
            v = v.Trim().TrimStart('v', 'V');
            var m = Regex.Match(v, @"^\d+(\.\d+)+");
            return m.Success ? m.Value : v;
        }

        static int CompareVersions(string localVer, string remoteTag)
        {
            string l = NormalizeVer(localVer);
            string r = NormalizeVer(remoteTag);
            Version vl, vr;
            if (Version.TryParse(l, out vl) && Version.TryParse(r, out vr))
                return vl.CompareTo(vr);
            return string.Compare(l, r, StringComparison.OrdinalIgnoreCase);
        }

        // ======================== AUTO-START MANAGEMENT ========================

        const string RetroBarTaskName = @"\RetroThemeCenter_RetroBar";

        static bool IsStartupApprovedDisabled(string valueName)
        {
            try
            {
                using (var k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run", false))
                {
                    if (k == null) return false;
                    var raw = k.GetValue(valueName) as byte[];
                    // Windows StartupApproved: first byte even (0x02/0x06) = enabled, odd (0x03/0x07) = disabled by user/Task Manager
                    return raw != null && raw.Length > 0 && (raw[0] & 1) == 1;
                }
            }
            catch { return false; }
        }

        static void ClearStartupApprovedFlag(string valueName)
        {
            try
            {
                using (var k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run", true))
                {
                    if (k != null) k.DeleteValue(valueName, false);
                }
            }
            catch { }
        }

        static bool IsRetroBarTaskAutoStart()
        {
            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = "schtasks.exe",
                    Arguments = "/Query /TN \"" + RetroBarTaskName + "\" /XML",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };
                using (var p = Process.Start(psi))
                {
                    string xml = p.StandardOutput.ReadToEnd();
                    p.WaitForExit(3000);
                    if (p.ExitCode != 0) return false;
                    return xml.IndexOf("<Enabled>false</Enabled>", StringComparison.OrdinalIgnoreCase) < 0;
                }
            }
            catch { return false; }
        }

        static void SetRetroBarScheduledTask(bool enable)
        {
            try
            {
                if (!enable)
                {
                    RunHiddenCode("schtasks.exe", "/Delete /TN \"" + RetroBarTaskName + "\" /F");
                    return;
                }

                if (!File.Exists(RetroBarExe)) return;
                string sid = WindowsIdentity.GetCurrent().User.Value;
                Func<string, string> esc = s => SecurityElement.Escape(s ?? "");

                // Instant interactive logon task (2s grace delay for Explorer Shell_TrayWnd, normal GUI priority, battery-safe, unlimited runtime)
                // Works without UAC elevation for the current user and bypasses Windows 11 HKCU\Run 30-60s StartupDelay throttling.
                string xml =
                    "<?xml version=\"1.0\" encoding=\"UTF-16\"?>\r\n" +
                    "<Task version=\"1.2\" xmlns=\"http://schemas.microsoft.com/windows/2004/02/mit/task\">\r\n" +
                    "  <RegistrationInfo>\r\n" +
                    "    <Description>Auto-start RetroBar classic taskbar at user logon (Windows Classic Theme Center)</Description>\r\n" +
                    "  </RegistrationInfo>\r\n" +
                    "  <Triggers>\r\n" +
                    "    <LogonTrigger>\r\n" +
                    "      <Enabled>true</Enabled>\r\n" +
                    "      <UserId>" + esc(sid) + "</UserId>\r\n" +
                    "      <Delay>PT2S</Delay>\r\n" +
                    "    </LogonTrigger>\r\n" +
                    "  </Triggers>\r\n" +
                    "  <Principals>\r\n" +
                    "    <Principal id=\"Author\">\r\n" +
                    "      <UserId>" + esc(sid) + "</UserId>\r\n" +
                    "      <LogonType>InteractiveToken</LogonType>\r\n" +
                    "      <RunLevel>LeastPrivilege</RunLevel>\r\n" +
                    "    </Principal>\r\n" +
                    "  </Principals>\r\n" +
                    "  <Settings>\r\n" +
                    "    <MultipleInstancesPolicy>IgnoreNew</MultipleInstancesPolicy>\r\n" +
                    "    <DisallowStartIfOnBatteries>false</DisallowStartIfOnBatteries>\r\n" +
                    "    <StopIfGoingOnBatteries>false</StopIfGoingOnBatteries>\r\n" +
                    "    <AllowHardTerminate>false</AllowHardTerminate>\r\n" +
                    "    <StartWhenAvailable>true</StartWhenAvailable>\r\n" +
                    "    <RunOnlyIfNetworkAvailable>false</RunOnlyIfNetworkAvailable>\r\n" +
                    "    <IdleSettings>\r\n" +
                    "      <StopOnIdleEnd>false</StopOnIdleEnd>\r\n" +
                    "      <RestartOnIdle>false</RestartOnIdle>\r\n" +
                    "    </IdleSettings>\r\n" +
                    "    <AllowStartOnDemand>true</AllowStartOnDemand>\r\n" +
                    "    <Enabled>true</Enabled>\r\n" +
                    "    <Hidden>false</Hidden>\r\n" +
                    "    <RunOnlyIfIdle>false</RunOnlyIfIdle>\r\n" +
                    "    <WakeToRun>false</WakeToRun>\r\n" +
                    "    <ExecutionTimeLimit>PT0S</ExecutionTimeLimit>\r\n" +
                    "    <Priority>4</Priority>\r\n" +
                    "  </Settings>\r\n" +
                    "  <Actions Context=\"Author\">\r\n" +
                    "    <Exec>\r\n" +
                    "      <Command>" + esc(RetroBarExe) + "</Command>\r\n" +
                    "      <WorkingDirectory>" + esc(RetroBarDir) + "</WorkingDirectory>\r\n" +
                    "    </Exec>\r\n" +
                    "  </Actions>\r\n" +
                    "</Task>\r\n";

                string tmpXml = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "rtc_retrobar_task.xml");
                File.WriteAllText(tmpXml, xml, Encoding.Unicode);
                try
                {
                    RunHiddenCode("schtasks.exe", "/Create /TN \"" + RetroBarTaskName + "\" /XML \"" + tmpXml + "\" /F");
                }
                finally
                {
                    try { File.Delete(tmpXml); } catch { }
                }
            }
            catch { }
        }

        static bool IsRetroBarAutoStart()
        {
            if (IsRetroBarTaskAutoStart()) return true;
            try
            {
                using (var k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", false))
                {
                    if (k != null && k.GetValue("RetroBar") != null && !IsStartupApprovedDisabled("RetroBar"))
                        return true;
                }
            }
            catch { }
            return false;
        }

        static bool IsOpenShellAutoStart()
        {
            try
            {
                using (var k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", false))
                {
                    if (k != null && k.GetValue("Open-Shell Start Menu") != null && !IsStartupApprovedDisabled("Open-Shell Start Menu"))
                        return true;
                }
                using (var k = Registry.LocalMachine.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", false))
                {
                    if (k != null && k.GetValue("Open-Shell Start Menu") != null) return true;
                }
            }
            catch { }
            return false;
        }

        static bool IsOpenShellHklmSet()
        {
            try
            {
                using (var k = Registry.LocalMachine.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", false))
                {
                    return k != null && k.GetValue("Open-Shell Start Menu") != null;
                }
            }
            catch { return false; }
        }

        static bool IsDwmAutoStart()
        {
            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = "schtasks.exe",
                    Arguments = "/Query /TN \"\\DWMBlurGlass_Extend\" /XML",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };
                using (var p = Process.Start(psi))
                {
                    string xml = p.StandardOutput.ReadToEnd();
                    p.WaitForExit(3000);
                    if (p.ExitCode != 0 || string.IsNullOrWhiteSpace(xml)) return false;

                    // Windows Task Scheduler omits <Enabled>true</Enabled> by default and only emits <Enabled>false</Enabled> when disabled.
                    try
                    {
                        var doc = new System.Xml.XmlDocument();
                        doc.LoadXml(xml);
                        var nsm = new System.Xml.XmlNamespaceManager(doc.NameTable);
                        string ns = doc.DocumentElement != null ? doc.DocumentElement.NamespaceURI : "";
                        if (!string.IsNullOrEmpty(ns)) nsm.AddNamespace("t", ns);
                        string prefix = string.IsNullOrEmpty(ns) ? "" : "t:";

                        var settingsEnabled = doc.SelectSingleNode("//" + prefix + "Settings/" + prefix + "Enabled", nsm);
                        if (settingsEnabled != null && settingsEnabled.InnerText.Trim().Equals("false", StringComparison.OrdinalIgnoreCase))
                            return false;

                        var triggers = doc.SelectNodes("//" + prefix + "Triggers/*", nsm);
                        if (triggers != null && triggers.Count > 0)
                        {
                            bool anyTriggerEnabled = false;
                            foreach (System.Xml.XmlNode tr in triggers)
                            {
                                var trEn = tr.SelectSingleNode(prefix + "Enabled", nsm);
                                if (trEn == null || !trEn.InnerText.Trim().Equals("false", StringComparison.OrdinalIgnoreCase))
                                {
                                    anyTriggerEnabled = true;
                                    break;
                                }
                            }
                            if (!anyTriggerEnabled) return false;
                        }
                        return true;
                    }
                    catch
                    {
                        return xml.IndexOf("<Enabled>false</Enabled>", StringComparison.OrdinalIgnoreCase) < 0;
                    }
                }
            }
            catch { return false; }
        }

        static void ApplyUserAutoStart(bool rb, bool os)
        {
            SetRetroBarScheduledTask(rb);

            using (var k = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run"))
            {
                if (rb && File.Exists(RetroBarExe))
                {
                    k.SetValue("RetroBar", "\"" + RetroBarExe + "\"", RegistryValueKind.String);
                    ClearStartupApprovedFlag("RetroBar");
                }
                else
                {
                    k.DeleteValue("RetroBar", false);
                    try
                    {
                        string startupLnk = System.IO.Path.Combine(
                            Environment.GetFolderPath(Environment.SpecialFolder.Startup), "RetroBar.lnk");
                        if (File.Exists(startupLnk)) File.Delete(startupLnk);
                    }
                    catch { }
                }

                if (os && File.Exists(OpenShellExe))
                {
                    k.SetValue("Open-Shell Start Menu", "\"" + OpenShellExe + "\" -autorun", RegistryValueKind.String);
                    ClearStartupApprovedFlag("Open-Shell Start Menu");
                }
                else
                {
                    k.DeleteValue("Open-Shell Start Menu", false);
                }
            }
        }

        static void ApplyAutoStartElevated(bool rb, bool os, bool dwm)
        {
            // User-level RetroBar task & HKCU Run keys are already applied under the interactive user's token
            // before elevation; only touch HKLM and system-level DWM scheduled task here.
            try
            {
                using (var k = Registry.LocalMachine.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", true))
                {
                    if (k != null && !os)
                        k.DeleteValue("Open-Shell Start Menu", false);
                }
            }
            catch { }

            if (dwm)
            {
                int code = RunHiddenCode("schtasks.exe", "/Change /TN \"\\DWMBlurGlass_Extend\" /ENABLE");
                if (code != 0 && File.Exists(DwmHostExe))
                {
                    string tr = "\\\"" + DwmHostExe + "\\\" runhost";
                    RunHiddenCode("schtasks.exe", "/Create /TN \"\\DWMBlurGlass_Extend\" /TR \"" + tr + "\" /SC ONLOGON /RL HIGHEST /F");
                }
            }
            else
            {
                RunHiddenCode("schtasks.exe", "/Change /TN \"\\DWMBlurGlass_Extend\" /DISABLE");
            }
        }

        // ======================== ONLINE UPDATE & DEPLOY ========================

        static OnlineReleaseInfo FetchLatestGitHubRelease(string repo, string assetRegex, bool allowPrerelease)
        {
            var info = new OnlineReleaseInfo();
            try
            {
                string url = allowPrerelease
                    ? "https://api.github.com/repos/" + repo + "/releases?per_page=4"
                    : "https://api.github.com/repos/" + repo + "/releases/latest";

                var req = (HttpWebRequest)WebRequest.Create(url);
                req.UserAgent = "RetroThemeCenter";
                req.Timeout = 15000;
                req.ReadWriteTimeout = 15000;

                string body;
                using (var resp = req.GetResponse())
                using (var sr = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
                {
                    body = sr.ReadToEnd();
                }

                var jss = new JavaScriptSerializer { MaxJsonLength = 10 * 1024 * 1024 };
                Dictionary<string, object> relObj = null;

                if (allowPrerelease)
                {
                    var list = jss.Deserialize<ArrayList>(body);
                    if (list != null && list.Count > 0)
                        relObj = list[0] as Dictionary<string, object>;
                }
                else
                {
                    relObj = jss.Deserialize<Dictionary<string, object>>(body);
                }

                if (relObj == null) { info.Error = T().VerNoReleaseInfo; return info; }
                info.Tag = relObj.ContainsKey("tag_name") && relObj["tag_name"] != null ? relObj["tag_name"].ToString() : "";

                if (relObj.ContainsKey("assets") && relObj["assets"] is ArrayList)
                {
                    foreach (var item in (ArrayList)relObj["assets"])
                    {
                        var a = item as Dictionary<string, object>;
                        if (a == null) continue;
                        string name = a.ContainsKey("name") && a["name"] != null ? a["name"].ToString() : "";
                        string dl = a.ContainsKey("browser_download_url") && a["browser_download_url"] != null ? a["browser_download_url"].ToString() : "";
                        if (Regex.IsMatch(name, assetRegex, RegexOptions.IgnoreCase))
                        {
                            info.DownloadUrl = dl;
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                info.Error = ex.Message;
            }
            return info;
        }

        static OnlineReleaseInfo FetchLatestSelfRelease()
        {
            var info = new OnlineReleaseInfo();
            try
            {
                string url = "https://api.github.com/repos/" + ProjectGitHubRepo + "/releases/latest";
                var req = (HttpWebRequest)WebRequest.Create(url);
                req.UserAgent = "RetroThemeCenter";
                req.Timeout = 15000;
                req.ReadWriteTimeout = 15000;

                string body;
                using (var resp = req.GetResponse())
                using (var sr = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
                {
                    body = sr.ReadToEnd();
                }

                var jss = new JavaScriptSerializer { MaxJsonLength = 10 * 1024 * 1024 };
                var relObj = jss.Deserialize<Dictionary<string, object>>(body);
                if (relObj == null) { info.Error = T().VerNoReleaseInfo; return info; }
                info.Tag = relObj.ContainsKey("tag_name") && relObj["tag_name"] != null ? relObj["tag_name"].ToString() : "";

                if (relObj.ContainsKey("assets") && relObj["assets"] is ArrayList)
                {
                    string fallbackExeUrl = "";
                    foreach (var item in (ArrayList)relObj["assets"])
                    {
                        var a = item as Dictionary<string, object>;
                        if (a == null) continue;
                        string name = a.ContainsKey("name") && a["name"] != null ? a["name"].ToString() : "";
                        string dl = a.ContainsKey("browser_download_url") && a["browser_download_url"] != null ? a["browser_download_url"].ToString() : "";
                        if (!name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) continue;

                        if (string.IsNullOrEmpty(fallbackExeUrl))
                            fallbackExeUrl = dl;

                        bool isLiteAsset = Regex.IsMatch(name, @"(Lite|NoWallpaper|NoWp|无壁纸|精简)", RegexOptions.IgnoreCase);
                        if (BundleWallpapers && !isLiteAsset)
                        {
                            info.DownloadUrl = dl;
                            break;
                        }
                        if (!BundleWallpapers && isLiteAsset)
                        {
                            info.DownloadUrl = dl;
                            break;
                        }
                    }
                    if (string.IsNullOrEmpty(info.DownloadUrl) && !string.IsNullOrEmpty(fallbackExeUrl))
                        info.DownloadUrl = fallbackExeUrl;
                }
            }
            catch (Exception ex)
            {
                info.Error = ex.Message;
            }
            return info;
        }

        static void OpenUrlSafe(string url)
        {
            if (string.IsNullOrEmpty(url)) return;
            try
            {
                Process.Start(new ProcessStartInfo { FileName = url, UseShellExecute = true });
            }
            catch { }
        }

        static string FormatDownloadSpeed(double bytesPerSec)
        {
            if (bytesPerSec >= 1024.0 * 1024.0)
                return string.Format(CultureInfo.InvariantCulture, "{0:0.00} MB/s", bytesPerSec / (1024.0 * 1024.0));
            if (bytesPerSec >= 1024.0)
                return string.Format(CultureInfo.InvariantCulture, "{0:0} KB/s", bytesPerSec / 1024.0);
            return string.Format(CultureInfo.InvariantCulture, "{0:0} B/s", Math.Max(0, bytesPerSec));
        }

        static void ParseLiveProgress(string raw, out int pct, out string cleanMsg)
        {
            pct = -1;
            cleanMsg = raw ?? "";
            if (cleanMsg.StartsWith("[PCT:", StringComparison.Ordinal))
            {
                int close = cleanMsg.IndexOf(']');
                if (close > 5)
                {
                    int parsed;
                    if (int.TryParse(cleanMsg.Substring(5, close - 5), out parsed))
                        pct = parsed;
                    cleanMsg = cleanMsg.Substring(close + 1);
                }
            }
        }

        static void DownloadFileWithTls(string url, string dest, string progressTitle = null, Action<int, string> onProgress = null)
        {
            string dir = System.IO.Path.GetDirectoryName(dest);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            try { ServicePointManager.DefaultConnectionLimit = 16; } catch { }

            string label = string.IsNullOrEmpty(progressTitle) ? System.IO.Path.GetFileName(dest) : progressTitle;

            // Try 6-thread HTTP Range parallel chunked download for files >= 2 MB (significantly accelerates slow Microsoft CDN / GitHub downloads)
            try
            {
                long totalLen = -1;
                bool supportsRanges = false;
                string finalUrl = url;
                var headReq = (HttpWebRequest)WebRequest.Create(url);
                headReq.Method = "HEAD";
                headReq.UserAgent = "RetroThemeCenter";
                headReq.AllowAutoRedirect = true;
                headReq.Timeout = 15000;
                using (var headResp = (HttpWebResponse)headReq.GetResponse())
                {
                    totalLen = headResp.ContentLength;
                    finalUrl = headResp.ResponseUri != null ? headResp.ResponseUri.AbsoluteUri : url;
                    string ar = headResp.Headers["Accept-Ranges"] ?? "";
                    supportsRanges = ar.IndexOf("bytes", StringComparison.OrdinalIgnoreCase) >= 0;
                }

                if (supportsRanges && totalLen >= 2 * 1024 * 1024)
                {
                    int threads = 6;
                    long chunkSize = (totalLen + threads - 1) / threads;
                    using (var initFs = new FileStream(dest, FileMode.Create, FileAccess.Write, FileShare.ReadWrite))
                    {
                        initFs.SetLength(totalLen);
                    }

                    long received = 0;
                    var sw = Stopwatch.StartNew();
                    var reportLock = new object();
                    long lastReportMs = -500;
                    long speedWinStartMs = 0;
                    long speedWinStartBytes = 0;
                    double smoothedBps = 0;
                    Exception workerErr = null;
                    int activeWorkers = threads;
                    var allDone = new ManualResetEvent(false);

                    Action<bool> emitProgress = force =>
                    {
                        if (string.IsNullOrEmpty(progressTitle) && onProgress == null) return;
                        long nowMs = sw.ElapsedMilliseconds;
                        long curRec = Interlocked.Read(ref received);
                        if (!force && nowMs - lastReportMs < 180) return;
                        lock (reportLock)
                        {
                            nowMs = sw.ElapsedMilliseconds;
                            curRec = Interlocked.Read(ref received);
                            if (!force && nowMs - lastReportMs < 180) return;
                            long winMs = nowMs - speedWinStartMs;
                            double instBps = winMs >= 120
                                ? (curRec - speedWinStartBytes) * 1000.0 / winMs
                                : (nowMs > 0 ? curRec * 1000.0 / nowMs : 0);
                            if (smoothedBps <= 0) smoothedBps = instBps;
                            else smoothedBps = smoothedBps * 0.55 + instBps * 0.45;
                            if (winMs >= 650)
                            {
                                speedWinStartMs = nowMs;
                                speedWinStartBytes = curRec;
                            }
                            lastReportMs = nowMs;
                            double mbRec = curRec / (1024.0 * 1024.0);
                            double mbTot = totalLen / (1024.0 * 1024.0);
                            int pct = (int)Math.Min(100, Math.Round(curRec * 100.0 / totalLen));
                            string spd = FormatDownloadSpeed(smoothedBps);
                            string msg = string.Format(CultureInfo.InvariantCulture, "{0} · {1:0.00} / {2:0.00} MB ({3}% · {4})", label, mbRec, mbTot, pct, spd);
                            if (!string.IsNullOrEmpty(progressTitle))
                                WriteLiveProgress("[PCT:" + pct + "]" + msg);
                            if (onProgress != null)
                                onProgress(pct, msg);
                        }
                    };

                    for (int i = 0; i < threads; i++)
                    {
                        long rangeStart = i * chunkSize;
                        long rangeEnd = Math.Min(totalLen - 1, rangeStart + chunkSize - 1);
                        if (rangeStart > rangeEnd)
                        {
                            if (Interlocked.Decrement(ref activeWorkers) == 0) allDone.Set();
                            continue;
                        }
                        ThreadPool.QueueUserWorkItem(_ =>
                        {
                            try
                            {
                                var req = (HttpWebRequest)WebRequest.Create(finalUrl);
                                req.UserAgent = "RetroThemeCenter";
                                req.AllowAutoRedirect = true;
                                req.Timeout = 120000;
                                req.ReadWriteTimeout = 120000;
                                req.AddRange(rangeStart, rangeEnd);
                                using (var resp = (HttpWebResponse)req.GetResponse())
                                using (var rs = resp.GetResponseStream())
                                using (var fs = new FileStream(dest, FileMode.Open, FileAccess.Write, FileShare.ReadWrite))
                                {
                                    if (resp.StatusCode != HttpStatusCode.PartialContent)
                                        throw new Exception("Server did not return 206 Partial Content");
                                    fs.Seek(rangeStart, SeekOrigin.Begin);
                                    byte[] buf = new byte[32768];
                                    int n;
                                    while ((n = rs.Read(buf, 0, buf.Length)) > 0)
                                    {
                                        if (workerErr != null) break;
                                        fs.Write(buf, 0, n);
                                        Interlocked.Add(ref received, n);
                                        emitProgress(false);
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                Interlocked.CompareExchange(ref workerErr, ex, null);
                            }
                            finally
                            {
                                if (Interlocked.Decrement(ref activeWorkers) == 0)
                                    allDone.Set();
                            }
                        });
                    }

                    allDone.WaitOne();
                    allDone.Dispose();

                    if (workerErr == null && Interlocked.Read(ref received) >= totalLen)
                    {
                        emitProgress(true);
                        UnblockFile(dest);
                        return;
                    }
                }
            }
            catch { }

            // Single-stream fallback (guaranteed compatible with any server)
            var sReq = (HttpWebRequest)WebRequest.Create(url);
            sReq.UserAgent = "RetroThemeCenter";
            sReq.AllowAutoRedirect = true;
            sReq.Timeout = 120000;
            sReq.ReadWriteTimeout = 120000;
            using (var resp = sReq.GetResponse())
            using (var rs = resp.GetResponseStream())
            using (var fs = File.Create(dest))
            {
                long total = resp.ContentLength;
                byte[] buf = new byte[32768];
                long received = 0;
                var sw = Stopwatch.StartNew();
                long lastReportMs = -500;
                long speedWinStartMs = 0;
                long speedWinStartBytes = 0;
                double smoothedBps = 0;
                int n;
                while ((n = rs.Read(buf, 0, buf.Length)) > 0)
                {
                    fs.Write(buf, 0, n);
                    received += n;
                    if (!string.IsNullOrEmpty(progressTitle) || onProgress != null)
                    {
                        long nowMs = sw.ElapsedMilliseconds;
                        bool done = (total > 0 && received >= total);
                        if (nowMs - lastReportMs >= 180 || done)
                        {
                            long winMs = nowMs - speedWinStartMs;
                            double instBps = winMs >= 120
                                ? (received - speedWinStartBytes) * 1000.0 / winMs
                                : (nowMs > 0 ? received * 1000.0 / nowMs : 0);
                            if (smoothedBps <= 0) smoothedBps = instBps;
                            else smoothedBps = smoothedBps * 0.55 + instBps * 0.45;

                            if (winMs >= 650)
                            {
                                speedWinStartMs = nowMs;
                                speedWinStartBytes = received;
                            }

                            lastReportMs = nowMs;
                            double mbRec = received / (1024.0 * 1024.0);
                            string spd = FormatDownloadSpeed(smoothedBps);
                            int pct;
                            string msg;
                            if (total > 0)
                            {
                                double mbTot = total / (1024.0 * 1024.0);
                                pct = (int)Math.Min(100, Math.Round(received * 100.0 / total));
                                msg = string.Format(CultureInfo.InvariantCulture, "{0} · {1:0.00} / {2:0.00} MB ({3}% · {4})", label, mbRec, mbTot, pct, spd);
                            }
                            else
                            {
                                pct = -1;
                                msg = string.Format(CultureInfo.InvariantCulture, "{0} · {1:0.00} MB ({2})", label, mbRec, spd);
                            }

                            if (!string.IsNullOrEmpty(progressTitle))
                                WriteLiveProgress("[PCT:" + pct + "]" + msg);
                            if (onProgress != null)
                                onProgress(pct, msg);
                        }
                    }
                }
            }
            UnblockFile(dest);
        }

        static void ShowDotNetManualDownloadDialog(Window owner, Action onRecheck, TextBlock mainStatus)
        {
            UiText t = T();
            const string url10 = "https://aka.ms/dotnet/10.0/windowsdesktop-runtime-win-x64.exe";
            const string url9  = "https://aka.ms/dotnet/9.0/windowsdesktop-runtime-win-x64.exe";
            const string urlPortal = "https://dotnet.microsoft.com/download/dotnet";

            string dn10 = GetDotNetDesktopVersion(10);
            string dn9  = GetDotNetDesktopVersion(9);
            Func<string, string> E = s => SecurityElement.Escape(s ?? "");

            string dlgXaml = @"
<Window xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
        xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'
        Title='" + E(t.DnDlgTitle) + @"'
        Width='640' SizeToContent='Height'
        WindowStartupLocation='CenterOwner'
        ResizeMode='NoResize'
        Background='#F8FAFC'
        UseLayoutRounding='True'>
    <StackPanel Margin='18,16'>
        <TextBlock Text='" + E(t.DnDlgTitle) + @"' FontSize='15.5' FontWeight='Bold' Foreground='#0F172A' Margin='0,0,0,6'/>
        <TextBlock Text='" + E(t.DnDlgIntro) + @"' FontSize='12' Foreground='#475569' TextWrapping='Wrap' Margin='0,0,0,12'/>

        <Border Background='#FFFFFF' BorderBrush='#DCE4EE' BorderThickness='1' CornerRadius='9' Padding='13,10' Margin='0,0,0,9'>
            <Grid>
                <Grid.ColumnDefinitions>
                    <ColumnDefinition Width='*'/>
                    <ColumnDefinition Width='Auto'/>
                </Grid.ColumnDefinitions>
                <StackPanel Grid.Column='0' Margin='0,0,10,0'>
                    <StackPanel Orientation='Horizontal'>
                        <TextBlock Text='.NET 10 Desktop Runtime (x64)' FontSize='13' FontWeight='Bold' Foreground='#0F172A'/>
                        <TextBlock x:Name='TxtDlgSt10' Text='' FontSize='11.8' FontWeight='SemiBold' Margin='10,0,0,0' VerticalAlignment='Center'/>
                    </StackPanel>
                    <TextBlock Text='" + url10 + @"' FontSize='11.2' Foreground='#0F6CBD' Margin='0,3,0,0' TextTrimming='CharacterEllipsis'/>
                </StackPanel>
                <StackPanel Grid.Column='1' Orientation='Horizontal' VerticalAlignment='Center'>
                    <Button x:Name='BtnCopy10' Content='" + E(t.DnDlgCopyUrl) + @"' Height='29' Padding='11,0' Margin='0,0,6,0' Cursor='Hand'/>
                    <Button x:Name='BtnOpen10' Content='" + E(t.DnDlgOpenBrowser) + @"' Height='29' Padding='11,0' Background='#0F6CBD' Foreground='#FFFFFF' BorderThickness='0' Cursor='Hand'/>
                </StackPanel>
            </Grid>
        </Border>

        <Border Background='#FFFFFF' BorderBrush='#DCE4EE' BorderThickness='1' CornerRadius='9' Padding='13,10' Margin='0,0,0,10'>
            <Grid>
                <Grid.ColumnDefinitions>
                    <ColumnDefinition Width='*'/>
                    <ColumnDefinition Width='Auto'/>
                </Grid.ColumnDefinitions>
                <StackPanel Grid.Column='0' Margin='0,0,10,0'>
                    <StackPanel Orientation='Horizontal'>
                        <TextBlock Text='.NET 9 Desktop Runtime (x64)' FontSize='13' FontWeight='Bold' Foreground='#0F172A'/>
                        <TextBlock x:Name='TxtDlgSt9' Text='' FontSize='11.8' FontWeight='SemiBold' Margin='10,0,0,0' VerticalAlignment='Center'/>
                    </StackPanel>
                    <TextBlock Text='" + url9 + @"' FontSize='11.2' Foreground='#0F6CBD' Margin='0,3,0,0' TextTrimming='CharacterEllipsis'/>
                </StackPanel>
                <StackPanel Grid.Column='1' Orientation='Horizontal' VerticalAlignment='Center'>
                    <Button x:Name='BtnCopy9' Content='" + E(t.DnDlgCopyUrl) + @"' Height='29' Padding='11,0' Margin='0,0,6,0' Cursor='Hand'/>
                    <Button x:Name='BtnOpen9' Content='" + E(t.DnDlgOpenBrowser) + @"' Height='29' Padding='11,0' Background='#0F6CBD' Foreground='#FFFFFF' BorderThickness='0' Cursor='Hand'/>
                </StackPanel>
            </Grid>
        </Border>

        <Border Background='#EFF6FF' BorderBrush='#BFDBFE' BorderThickness='1' CornerRadius='7' Padding='10,7' Margin='0,0,0,12'>
            <TextBlock x:Name='TxtDlgTip' Text='" + E(t.DnDlgAltTip) + @"' FontSize='11.4' Foreground='#1E40AF' TextWrapping='Wrap'/>
        </Border>

        <Grid>
            <Button x:Name='BtnOpenPortal' Content='" + E(t.DnDlgOpenPortal) + @"' Height='31' Padding='13,0' HorizontalAlignment='Left' Cursor='Hand'/>
            <Button x:Name='BtnRecheck' Content='" + E(t.DnDlgRecheck) + @"' Height='31' Padding='15,0' HorizontalAlignment='Right' Background='#0F6CBD' Foreground='#FFFFFF' FontWeight='SemiBold' BorderThickness='0' Cursor='Hand'/>
        </Grid>
    </StackPanel>
</Window>";

            Window dlg;
            using (var sr = new StringReader(dlgXaml))
            using (var xr = XmlReader.Create(sr))
            {
                dlg = (Window)XamlReader.Load(xr);
            }
            dlg.Owner = owner;
            dlg.FontFamily = new FontFamily(t.FontFamily);

            var bc = new BrushConverter();
            Func<string, Brush> br = hex => (Brush)bc.ConvertFromString(hex);
            var txtSt10 = (TextBlock)dlg.FindName("TxtDlgSt10");
            var txtSt9  = (TextBlock)dlg.FindName("TxtDlgSt9");
            var txtTip  = (TextBlock)dlg.FindName("TxtDlgTip");

            Action updateDlgStates = () =>
            {
                string d10 = GetDotNetDesktopVersion(10);
                string d9  = GetDotNetDesktopVersion(9);
                txtSt10.Text = d10 != null ? string.Format(t.EnvReadyVerFmt, d10) : t.VerNotInstalled;
                txtSt10.Foreground = d10 != null ? br("#15803D") : br("#D97706");
                txtSt9.Text  = d9  != null ? string.Format(t.EnvReadyVerFmt, d9)  : t.VerNotInstalled;
                txtSt9.Foreground  = d9  != null ? br("#15803D") : br("#D97706");
            };
            updateDlgStates();

            ((Button)dlg.FindName("BtnCopy10")).Click += (s, e) =>
            {
                try { Clipboard.SetText(url10); } catch { }
                string m = string.Format(t.DnDlgCopiedFmt, 10);
                txtTip.Text = m;
                if (mainStatus != null) mainStatus.Text = m;
            };
            ((Button)dlg.FindName("BtnOpen10")).Click += (s, e) => OpenUrlSafe(url10);
            ((Button)dlg.FindName("BtnCopy9")).Click += (s, e) =>
            {
                try { Clipboard.SetText(url9); } catch { }
                string m = string.Format(t.DnDlgCopiedFmt, 9);
                txtTip.Text = m;
                if (mainStatus != null) mainStatus.Text = m;
            };
            ((Button)dlg.FindName("BtnOpen9")).Click += (s, e) => OpenUrlSafe(url9);
            ((Button)dlg.FindName("BtnOpenPortal")).Click += (s, e) => OpenUrlSafe(urlPortal);
            ((Button)dlg.FindName("BtnRecheck")).Click += (s, e) =>
            {
                updateDlgStates();
                if (onRecheck != null) onRecheck();
            };

            dlg.ShowDialog();
        }

        static void UpdateRetroBarFromZip(string zipFile)
        {
            bool wasRunning = Process.GetProcessesByName("RetroBar").Length > 0;
            GracefulStopRetroBar(true);

            string tmp = System.IO.Path.Combine(StagingUpdatesDir, "rb_extract");
            if (Directory.Exists(tmp)) Directory.Delete(tmp, true);
            ZipFile.ExtractToDirectory(zipFile, tmp);

            string src64 = System.IO.Path.Combine(tmp, "64-bit");
            if (!Directory.Exists(src64)) src64 = tmp;
            Directory.CreateDirectory(RetroBarDir);
            foreach (var f in Directory.GetFiles(src64, "*.*", SearchOption.AllDirectories))
            {
                string rel = f.Substring(src64.Length).TrimStart('\\', '/');
                string dst = System.IO.Path.Combine(RetroBarDir, rel);
                Directory.CreateDirectory(System.IO.Path.GetDirectoryName(dst));
                File.Copy(f, dst, true);
                UnblockFile(dst);
            }
            try { Directory.Delete(tmp, true); } catch { }

            if (wasRunning && File.Exists(RetroBarExe))
                Process.Start(new ProcessStartInfo { FileName = RetroBarExe, UseShellExecute = true });
        }

        static void ApplyStagedAdminUpdates()
        {
            string osSetup = System.IO.Path.Combine(StagingUpdatesDir, "OpenShellSetup.exe");
            string dwmZip = System.IO.Path.Combine(StagingUpdatesDir, "DWMBlurGlass_x64.zip");

            if (File.Exists(osSetup))
            {
                bool keepAuto = IsOpenShellAutoStart();
                if (File.Exists(OpenShellExe))
                    RunHiddenCode(OpenShellExe, "-exit");
                Thread.Sleep(400);
                UnblockFile(osSetup);
                RunHiddenCode(osSetup, "/qn ADDLOCAL=StartMenu");

                ApplyUnifiedPluginLanguageElevated(GetSavedLangPref());

                if (!keepAuto)
                {
                    try
                    {
                        using (var rk = Registry.LocalMachine.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", true))
                        {
                            if (rk != null) rk.DeleteValue("Open-Shell Start Menu", false);
                        }
                    }
                    catch { }
                }
                try { File.Delete(osSetup); } catch { }
            }

            if (File.Exists(dwmZip))
            {
                bool wasOn = IsDwmGlassRunning();
                if (wasOn) ToggleDwmGlass(false);
                foreach (var p in Process.GetProcessesByName("DWMBlurGlassGUI"))
                {
                    try { p.Kill(); p.WaitForExit(1500); } catch { }
                }
                Thread.Sleep(300);

                string tmp = System.IO.Path.Combine(StagingUpdatesDir, "dwm_extract");
                if (Directory.Exists(tmp)) Directory.Delete(tmp, true);
                ZipFile.ExtractToDirectory(dwmZip, tmp);

                string srcRel = System.IO.Path.Combine(tmp, "Release");
                if (!Directory.Exists(srcRel)) srcRel = tmp;

                Directory.CreateDirectory(DwmDir);
                foreach (var f in Directory.GetFiles(srcRel, "*.*", SearchOption.AllDirectories))
                {
                    string rel = f.Substring(srcRel.Length).TrimStart('\\', '/');
                    if (rel.Equals(@"data\config.ini", StringComparison.OrdinalIgnoreCase) && File.Exists(System.IO.Path.Combine(DwmDir, rel)))
                        continue;
                    if (rel.StartsWith(@"data\symbols\", StringComparison.OrdinalIgnoreCase))
                        continue;

                    string dst = System.IO.Path.Combine(DwmDir, rel);
                    Directory.CreateDirectory(System.IO.Path.GetDirectoryName(dst));
                    File.Copy(f, dst, true);
                    UnblockFile(dst);

                    // Update user & ProgramData clean XML templates with newly updated DWM language files
                    if (rel.StartsWith(@"data\lang\", StringComparison.OrdinalIgnoreCase) && rel.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
                    {
                        try
                        {
                            Directory.CreateDirectory(UserDwmLangTemplatesDir);
                            File.Copy(f, System.IO.Path.Combine(UserDwmLangTemplatesDir, System.IO.Path.GetFileName(f)), true);
                        }
                        catch { }
                    }
                }

                string esXml = System.IO.Path.Combine(UserDwmLangTemplatesDir, "es.xml");
                string esEsXml = System.IO.Path.Combine(UserDwmLangTemplatesDir, "es-ES.xml");
                if (File.Exists(esXml) && !File.Exists(esEsXml))
                {
                    try { File.Copy(esXml, esEsXml, true); } catch { }
                }

                AdaptDwmConfigForCurrentOs();
                ApplyUnifiedPluginLanguageElevated(GetSavedLangPref());

                try { Directory.Delete(tmp, true); File.Delete(dwmZip); } catch { }
                if (wasOn) ToggleDwmGlass(true);
            }
        }

        static string GetBundledOpenShellInstaller()
        {
            try
            {
                if (!Directory.Exists(OpenShellAppDir)) return null;
                var msis = Directory.GetFiles(OpenShellAppDir, "OpenShellSetup64*.msi")
                                    .OrderByDescending(f => f, StringComparer.OrdinalIgnoreCase)
                                    .ToList();
                if (msis.Count > 0) return msis[0];

                var exes = Directory.GetFiles(OpenShellAppDir, "OpenShellSetup*.exe")
                                    .OrderByDescending(f => f, StringComparer.OrdinalIgnoreCase)
                                    .ToList();
                return exes.Count > 0 ? exes[0] : null;
            }
            catch { return null; }
        }

        static string GetBundledInstallerVersion(string installerPath, UiText t)
        {
            if (string.IsNullOrEmpty(installerPath)) return "";
            string fn = System.IO.Path.GetFileNameWithoutExtension(installerPath);
            // Strip architecture suffix such as "OpenShellSetup64_" / "OpenShellSetup32_" so "64_4_4_198" is never misread as "64.4.4"
            fn = Regex.Replace(fn, @"^OpenShellSetup(?:32|64)?[._-]?", "", RegexOptions.IgnoreCase);
            var m = Regex.Match(fn, @"(\d+)[._](\d+)[._](\d+)(?:[._](\d+))?");
            if (m.Success)
            {
                string ver = m.Groups[1].Value + "." + m.Groups[2].Value + "." + m.Groups[3].Value;
                if (m.Groups[4].Success && !string.IsNullOrEmpty(m.Groups[4].Value))
                    ver += "." + m.Groups[4].Value;
                return ver;
            }
            return GetCleanExeVersion(installerPath, t);
        }

        static bool IsBundledOpenShellNewer()
        {
            try
            {
                if (!File.Exists(OpenShellExe)) return true;
                string bundled = GetBundledOpenShellInstaller();
                if (string.IsNullOrEmpty(bundled) || !File.Exists(bundled)) return false;
                UiText t = T();
                string instVer = GetCleanExeVersion(OpenShellExe, t);
                string bundVer = GetBundledInstallerVersion(bundled, t);
                return !string.IsNullOrEmpty(bundVer) && CompareVersions(instVer, bundVer) < 0;
            }
            catch { return false; }
        }

        static void InstallBundledOpenShellSilent(bool allowUpgradeIfOlder)
        {
            UiText t = T();
            EnsurePayloadExtracted();

            string bundledOsSetup = GetBundledOpenShellInstaller();
            bool needInstall = false;
            if (!string.IsNullOrEmpty(bundledOsSetup) && File.Exists(bundledOsSetup))
            {
                if (!File.Exists(OpenShellExe))
                    needInstall = true;
                else if (allowUpgradeIfOlder)
                {
                    string instVer = GetCleanExeVersion(OpenShellExe, t);
                    string bundVer = GetBundledInstallerVersion(bundledOsSetup, t);
                    if (!string.IsNullOrEmpty(bundVer) && CompareVersions(instVer, bundVer) < 0)
                        needInstall = true;
                }
            }

            if (needInstall)
            {
                WriteLiveProgress("[PCT:-1]" + t.ProgInstallingOpenShell);
                bool keepAuto = IsOpenShellAutoStart();
                if (File.Exists(OpenShellExe))
                {
                    RunHiddenCode(OpenShellExe, "-exit");
                    Thread.Sleep(350);
                }
                UnblockFile(bundledOsSetup);

                if (bundledOsSetup.EndsWith(".msi", StringComparison.OrdinalIgnoreCase))
                {
                    RunHiddenCode("msiexec.exe", "/i \"" + bundledOsSetup + "\" /qn ADDLOCAL=StartMenu REBOOT=ReallySuppress");
                }
                else
                {
                    RunHiddenCode(bundledOsSetup, "/qn ADDLOCAL=StartMenu REBOOT=ReallySuppress");

                    // Fallback: extract embedded 64-bit MSI directly and install via msiexec if bootstrapper failed
                    if (!File.Exists(OpenShellExe))
                    {
                        string tmpMsiDir = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "rtc_os_msi_" + Guid.NewGuid().ToString("N"));
                        try
                        {
                            Directory.CreateDirectory(tmpMsiDir);
                            var psi = new ProcessStartInfo
                            {
                                FileName = bundledOsSetup,
                                Arguments = "extract64",
                                WorkingDirectory = tmpMsiDir,
                                UseShellExecute = false,
                                CreateNoWindow = true
                            };
                            using (var p = Process.Start(psi))
                            {
                                if (p != null) p.WaitForExit(30000);
                            }
                            string[] msis = Directory.GetFiles(tmpMsiDir, "OpenShellSetup64*.msi");
                            if (msis.Length > 0)
                                RunHiddenCode("msiexec.exe", "/i \"" + msis[0] + "\" /qn ADDLOCAL=StartMenu REBOOT=ReallySuppress");
                        }
                        catch { }
                        finally
                        {
                            try { Directory.Delete(tmpMsiDir, true); } catch { }
                        }
                    }
                }

                if (!keepAuto)
                {
                    try
                    {
                        using (var rk = Registry.LocalMachine.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", true))
                        {
                            if (rk != null) rk.DeleteValue("Open-Shell Start Menu", false);
                        }
                    }
                    catch { }
                }
            }

            ApplyUnifiedPluginLanguageElevated(GetSavedLangPref());
        }

        static void BootstrapEnvironment(bool upgradeLatest, bool applySysOpt)
        {
            UiText t = T();
            WriteLiveProgress("[PCT:5]" + t.ProgExtractingCore);
            EnsurePayloadExtracted();
            EnsureDwmDirectoryPermissions();

            InstallBundledOpenShellSilent(true);

            WriteLiveProgress("[PCT:30]" + t.ProgApplyingLocalLang);
            AdaptDwmConfigForCurrentOs();
            ApplyUnifiedPluginLanguageElevated(GetSavedLangPref());
            if (applySysOpt)
                ApplyCrossPcSystemVisualOptimizations(true);

            WriteLiveProgress("[PCT:45]" + t.ProgCheckingDn10);
            InstallOrUpgradeDotNetRuntime(10, upgradeLatest);

            WriteLiveProgress("[PCT:70]" + t.ProgCheckingDn9);
            InstallOrUpgradeDotNetRuntime(9, upgradeLatest);

            WriteLiveProgress("[PCT:85]" + t.ProgMatchingDwmSym);
            DownloadCurrentOsDwmSymbols();
            WriteLiveProgress("[PCT:100]" + t.ProgBootstrapAllDone);
        }

        // ======================== NATIVE TASKBAR, DWM & WALLPAPER HELPERS ========================

        static void EnsureNativeWindowsTaskbarVisible()
        {
            try
            {
                IntPtr primary = Native.FindWindow("Shell_TrayWnd", null);
                if (primary != IntPtr.Zero)
                    Native.ShowWindow(primary, 5);

                IntPtr sec = IntPtr.Zero;
                while (true)
                {
                    sec = Native.FindWindowEx(IntPtr.Zero, sec, "Shell_SecondaryTrayWnd", null);
                    if (sec == IntPtr.Zero) break;
                    Native.ShowWindow(sec, 5);
                }
            }
            catch { }
        }

        static void GracefulStopRetroBar(bool restoreNativeTray)
        {
            foreach (var p in Process.GetProcessesByName("RetroBar"))
            {
                try
                {
                    if (p.MainWindowHandle != IntPtr.Zero)
                        p.CloseMainWindow();
                    if (!p.WaitForExit(1400))
                        p.Kill();
                }
                catch
                {
                    try { p.Kill(); } catch { }
                }
            }
            Thread.Sleep(200);
            if (restoreNativeTray)
                EnsureNativeWindowsTaskbarVisible();
        }

        static bool IsDwmGlassRunning()
        {
            return Process.GetProcessesByName("DWMBlurGlassHost.dll").Length > 0;
        }

        static void ToggleDwmGlass(bool enable)
        {
            if (enable)
            {
                if (!IsDwmGlassRunning() && File.Exists(DwmHostExe))
                {
                    EnsureDwmDirectoryPermissions();
                    AdaptDwmConfigForCurrentOs();
                    if (!AreCurrentOsDwmSymbolsReady())
                        DownloadCurrentOsDwmSymbols();

                    WriteLiveProgress(T().ProgStartingDwmEngine);
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = DwmHostExe,
                        Arguments = "runhost",
                        WorkingDirectory = DwmDir,
                        WindowStyle = ProcessWindowStyle.Hidden,
                        UseShellExecute = false
                    });
                    Thread.Sleep(900);
                }
            }
            else
            {
                foreach (string cls in new[] { "MDWMBlurGlassHostNotify", "DWMBlurGlassHostNotify" })
                {
                    IntPtr hHost = Native.FindWindowEx(new IntPtr(-3), IntPtr.Zero, cls, null);
                    if (hHost != IntPtr.Zero)
                    {
                        Native.SendMessage(hHost, 0x8014, new IntPtr(1), IntPtr.Zero);
                        Native.PostMessage(hHost, 0x0012, IntPtr.Zero, IntPtr.Zero);
                        Thread.Sleep(450);
                    }
                }
                foreach (var p in Process.GetProcessesByName("DWMBlurGlassHost.dll"))
                {
                    try { p.Kill(); } catch { }
                }
                Native.PostMessage(new IntPtr(0xFFFF), 0x031A, IntPtr.Zero, IntPtr.Zero);
            }
        }

        static int RunHiddenCode(string exe, string args)
        {
            try
            {
                var p = Process.Start(new ProcessStartInfo
                {
                    FileName = exe,
                    Arguments = args,
                    UseShellExecute = false,
                    CreateNoWindow = true
                });
                if (p == null) return -1;
                p.WaitForExit();
                return p.ExitCode;
            }
            catch { return -1; }
        }

        static bool RunSelfElevated(string args)
        {
            try
            {
                string self = Assembly.GetExecutingAssembly().Location;
                var p = Process.Start(new ProcessStartInfo
                {
                    FileName = self,
                    Arguments = args,
                    Verb = "runas",
                    UseShellExecute = true
                });
                if (p != null) p.WaitForExit();
                return true;
            }
            catch { return false; }
        }

        static void RunSelfElevatedAsync(Window window, TextBlock txtStatus, Action refreshStates, string initialMsg, string args, Action<bool> onDone, Action<int, string> onProgress = null)
        {
            WriteLiveProgress("[PCT:-1]" + initialMsg);
            txtStatus.Text = initialMsg;
            if (onProgress != null) onProgress(-1, initialMsg);

            var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(180) };
            string lastSeen = "";
            int tickCount = 0;
            timer.Tick += (s, e) =>
            {
                tickCount++;
                try
                {
                    if (File.Exists(LiveProgressFile))
                    {
                        string raw = File.ReadAllText(LiveProgressFile, Encoding.UTF8).Trim();
                        if (!string.IsNullOrEmpty(raw) && raw != lastSeen)
                        {
                            lastSeen = raw;
                            int pct;
                            string cleanMsg;
                            ParseLiveProgress(raw, out pct, out cleanMsg);
                            txtStatus.Text = cleanMsg;
                            if (onProgress != null) onProgress(pct, cleanMsg);
                        }
                    }
                    if (tickCount % 8 == 0 && refreshStates != null)
                        refreshStates();
                }
                catch { }
            };
            timer.Start();

            ThreadPool.QueueUserWorkItem(_ =>
            {
                bool ok = RunSelfElevated(args);
                window.Dispatcher.BeginInvoke(new Action(() =>
                {
                    timer.Stop();
                    if (refreshStates != null) refreshStates();
                    if (onDone != null) onDone(ok);
                }));
            });
        }

        static void BackupOriginalNativeWallpaperIfNeeded()
        {
            try
            {
                if (File.Exists(OrigWallpaperPrefFile)) return;
                using (var k = Registry.CurrentUser.OpenSubKey(@"Control Panel\Desktop", false))
                {
                    if (k != null)
                    {
                        string cur = Convert.ToString(k.GetValue("WallPaper"));
                        if (!string.IsNullOrEmpty(cur) && File.Exists(cur) &&
                            !cur.StartsWith(WallpapersDir, StringComparison.OrdinalIgnoreCase))
                        {
                            Directory.CreateDirectory(AppRoot);
                            File.WriteAllText(OrigWallpaperPrefFile, cur, new UTF8Encoding(false));
                        }
                    }
                }
            }
            catch { }
        }

        static void RestoreNativeSystemWallpaper()
        {
            try
            {
                if (File.Exists(OrigWallpaperPrefFile))
                {
                    string saved = File.ReadAllText(OrigWallpaperPrefFile, Encoding.UTF8).Trim();
                    if (!string.IsNullOrEmpty(saved) && File.Exists(saved))
                    {
                        SetWallpaper(saved);
                        return;
                    }
                }
                string sysDefault = @"C:\Windows\Web\Wallpaper\Windows\img0.jpg";
                if (File.Exists(sysDefault))
                {
                    SetWallpaper(sysDefault);
                    return;
                }
                string fallback = IsWindows11OrNewer()
                    ? System.IO.Path.Combine(WallpapersDir, @"Win10_11\Win11_Bloom_Default_2K.jpg")
                    : System.IO.Path.Combine(WallpapersDir, @"Win10_11\Win10_Hero_Default_2K.jpg");
                if (File.Exists(fallback))
                    SetWallpaper(fallback);
            }
            catch { }
        }

        static void SetWallpaper(string fullPath)
        {
            if (string.IsNullOrEmpty(fullPath) || !File.Exists(fullPath)) return;
            try
            {
                using (var k = Registry.CurrentUser.OpenSubKey(@"Control Panel\Desktop", true))
                {
                    if (k != null)
                    {
                        k.SetValue("WallpaperStyle", "10");
                        k.SetValue("TileWallpaper", "0");
                    }
                }
            }
            catch { }
            Native.SystemParametersInfo(20, 0, fullPath, 3);
        }

        // ======================== TASKBAR PREFERENCES & DYNAMIC XAML BUILDER ========================

        static double ResolveAutoScale()
        {
            double dipW = SystemParameters.PrimaryScreenWidth;
            if (dipW >= 3200) return 1.5;
            if (dipW >= 2400) return 1.2;
            return 1.0;
        }

        static string GetSavedScaleTag()
        {
            try
            {
                if (File.Exists(ScalePrefFile))
                {
                    string s = File.ReadAllText(ScalePrefFile).Trim();
                    if (!string.IsNullOrEmpty(s)) return s;
                }
            }
            catch { }
            return "1.2";
        }

        static void SaveScaleTag(string tag)
        {
            try
            {
                Directory.CreateDirectory(AppRoot);
                File.WriteAllText(ScalePrefFile, tag);
            }
            catch { }
        }

        static double ParseScaleTag(string tag)
        {
            if (string.Equals(tag, "Auto", StringComparison.OrdinalIgnoreCase))
                return ResolveAutoScale();
            double v;
            if (double.TryParse(tag, NumberStyles.Float, CultureInfo.InvariantCulture, out v) && v >= 0.8 && v <= 2.5)
                return v;
            return 1.2;
        }

        static string GetSavedButtonStyle()
        {
            try
            {
                if (File.Exists(BtnStylePrefFile))
                {
                    string s = File.ReadAllText(BtnStylePrefFile).Trim();
                    if (s == "IconOnly" || s == "CompactText" || s == "ClassicText") return s;
                }
            }
            catch { }
            return "IconOnly";
        }

        static void SaveButtonStyle(string style)
        {
            try
            {
                Directory.CreateDirectory(AppRoot);
                File.WriteAllText(BtnStylePrefFile, style);
            }
            catch { }
        }

        static bool GetSavedMultiMon()
        {
            try
            {
                if (File.Exists(MultiMonPrefFile))
                    return File.ReadAllText(MultiMonPrefFile).Trim() != "0";
            }
            catch { }
            return true;
        }

        static void SaveMultiMon(bool enabled)
        {
            try
            {
                Directory.CreateDirectory(AppRoot);
                File.WriteAllText(MultiMonPrefFile, enabled ? "1" : "0");
            }
            catch { }
        }

        static string GetSavedLastPresetKey()
        {
            try
            {
                if (File.Exists(LastPresetPrefFile))
                {
                    string s = File.ReadAllText(LastPresetPrefFile).Trim();
                    if (!string.IsNullOrEmpty(s)) return s;
                }
            }
            catch { }
            return "Vista";
        }

        static void SaveLastPresetKey(string key)
        {
            try
            {
                Directory.CreateDirectory(AppRoot);
                File.WriteAllText(LastPresetPrefFile, key);
            }
            catch { }
        }

        static int GetSavedGlassStrength()
        {
            try
            {
                if (File.Exists(GlassStrengthPrefFile))
                {
                    int v;
                    if (int.TryParse(File.ReadAllText(GlassStrengthPrefFile).Trim(), out v))
                        return Math.Max(0, Math.Min(100, v));
                }
            }
            catch { }
            return 65;
        }

        static void SaveGlassStrength(int pct)
        {
            try
            {
                pct = Math.Max(0, Math.Min(100, pct));
                Directory.CreateDirectory(AppRoot);
                File.WriteAllText(GlassStrengthPrefFile, pct.ToString(CultureInfo.InvariantCulture));
                if (pct > 0)
                    File.WriteAllText(LastNonZeroGlassPrefFile, pct.ToString(CultureInfo.InvariantCulture));
            }
            catch { }
        }

        static int GetSavedLastNonZeroGlass()
        {
            try
            {
                if (File.Exists(LastNonZeroGlassPrefFile))
                {
                    int v;
                    if (int.TryParse(File.ReadAllText(LastNonZeroGlassPrefFile).Trim(), out v) && v > 0)
                        return Math.Min(100, v);
                }
            }
            catch { }
            int cur = GetSavedGlassStrength();
            return cur > 0 ? cur : 65;
        }

        static double GetPrimaryScreenDpiScale()
        {
            try
            {
                IntPtr hdc = Native.GetDC(IntPtr.Zero);
                if (hdc != IntPtr.Zero)
                {
                    int dpiY = Native.GetDeviceCaps(hdc, 90); // LOGPIXELSY
                    Native.ReleaseDC(IntPtr.Zero, hdc);
                    if (dpiY > 0) return dpiY / 96.0;
                }
            }
            catch { }
            return 1.0;
        }

        static int ComputeOpenShellVerticalOffset(ThemePreset cfg, double taskbarScale)
        {
            try
            {
                double dpiScale = GetPrimaryScreenDpiScale();
                int nativeTrayPx = (int)Math.Round((IsWindows11OrNewer() ? 48.0 : 40.0) * dpiScale);
                IntPtr hTray = Native.FindWindow("Shell_TrayWnd", null);
                if (hTray != IntPtr.Zero)
                {
                    Native.RECT r;
                    if (Native.GetWindowRect(hTray, out r))
                    {
                        int h = r.Bottom - r.Top;
                        if (h >= 24 && h <= 160) nativeTrayPx = h;
                    }
                }

                double baseBarDip = (cfg != null && (cfg.Key == "Win7" || cfg.Key == "Win81")) ? 40.0 : 30.0;
                int retroBarPx = (int)Math.Round(baseBarDip * taskbarScale * dpiScale);
                return nativeTrayPx - retroBarPx;
            }
            catch { return 0; }
        }

        static void FlushOpenShellCachedMenuWindow()
        {
            try
            {
                for (int i = 0; i < 4; i++)
                {
                    IntPtr hMenu = Native.FindWindow("OpenShell.CMenuContainer", null);
                    if (hMenu == IntPtr.Zero) hMenu = Native.FindWindow("ClassicShell.CMenuContainer", null);
                    if (hMenu == IntPtr.Zero) break;
                    Native.SendMessage(hMenu, 0x0010, IntPtr.Zero, IntPtr.Zero); // WM_CLOSE destroys cached s_FirstMenu inside explorer.exe
                }
            }
            catch { }
        }

        static void RunOpenShellXmlImportSafe(string xmlPath)
        {
            if (string.IsNullOrEmpty(xmlPath) || !File.Exists(xmlPath) || !File.Exists(OpenShellExe)) return;
            try
            {
                // Open-Shell's StartMenu.cpp -xml parser splits on spaces without stripping quotes.
                // Ensure we pass an unquoted space-free path (via 8.3 short path or ProgramData staging).
                string argPath = xmlPath;
                if (argPath.IndexOf(' ') >= 0)
                {
                    var sbShort = new StringBuilder(512);
                    uint len = Native.GetShortPathName(xmlPath, sbShort, (uint)sbShort.Capacity);
                    if (len > 0 && sbShort.ToString().IndexOf(' ') < 0)
                    {
                        argPath = sbShort.ToString();
                    }
                    else
                    {
                        string noSpaceCopy = System.IO.Path.Combine(ProgData, "DWMBlurGlass", "rtc_openshell_sync.xml");
                        try
                        {
                            Directory.CreateDirectory(System.IO.Path.GetDirectoryName(noSpaceCopy));
                            File.Copy(xmlPath, noSpaceCopy, true);
                            if (noSpaceCopy.IndexOf(' ') < 0) argPath = noSpaceCopy;
                        }
                        catch { }
                    }
                }

                if (Process.GetProcessesByName("StartMenu").Length > 0)
                {
                    RunHiddenCode(OpenShellExe, "-exit");
                    Thread.Sleep(320);
                }

                RunHiddenCode(OpenShellExe, argPath.IndexOf(' ') >= 0 ? ("-xml \"" + argPath + "\"") : ("-xml " + argPath));
                Thread.Sleep(220);

                if (Process.GetProcessesByName("StartMenu").Length == 0)
                {
                    Process.Start(new ProcessStartInfo { FileName = OpenShellExe, Arguments = "-autorun", WindowStyle = ProcessWindowStyle.Hidden, UseShellExecute = true });
                    Thread.Sleep(450);
                }
                RunHiddenCode(OpenShellExe, "-reloadsettings");
                Thread.Sleep(150);
                FlushOpenShellCachedMenuWindow();
            }
            catch { }
        }

        static void UpdateDwmConfigForGlassStrength(int glassPct, bool notifyLive, string themeKey = null)
        {
            try
            {
                string cfg = System.IO.Path.Combine(DwmDir, "data", "config.ini");
                if (!File.Exists(cfg)) return;

                if (string.IsNullOrEmpty(themeKey)) themeKey = GetSavedLastPresetKey();

                int g = Math.Max(0, Math.Min(100, glassPct));
                double t = g / 100.0;
                int blurAmt = (g == 0) ? 0 : (int)Math.Round(7 + 15 * t);
                double lumOp = (g == 0) ? 0.98 : Math.Max(0.18, 0.88 - 0.68 * t);
                double glassInt = (g == 0) ? 0.98 : Math.Max(0.20, 0.90 - 0.68 * t);
                uint alphaAct = (g == 0) ? 248U : (uint)Math.Round(226 - 188 * t);
                uint alphaInact = (g == 0) ? 245U : (uint)Math.Round(210 - 178 * t);

                // Era-matched BGR (0x00BBGGRR) titlebar glass tint across Vista / Win7 / Longhorn / Win8.1
                uint rgbLightAct = 2026739270U & 0x00FFFFFFU;
                uint rgbLightInact = 1608961450U & 0x00FFFFFFU;
                uint rgbDarkAct = 2438478354U & 0x00FFFFFFU;
                uint rgbDarkInact = 1765551132U & 0x00FFFFFFU;
                if (string.Equals(themeKey, "Win7", StringComparison.OrdinalIgnoreCase))
                {
                    rgbLightAct   = 0x00E6A45AU; rgbLightInact = 0x00D89C5CU;
                    rgbDarkAct    = 0x00A46628U; rgbDarkInact  = 0x007A4E22U;
                }
                else if (string.Equals(themeKey, "Longhorn", StringComparison.OrdinalIgnoreCase))
                {
                    rgbLightAct   = 0x00584638U; rgbLightInact = 0x004A3D32U;
                    rgbDarkAct    = 0x003A2D22U; rgbDarkInact  = 0x002C221AU;
                }
                else if (string.Equals(themeKey, "Win81", StringComparison.OrdinalIgnoreCase))
                {
                    rgbLightAct   = 0x00C86E1CU; rgbLightInact = 0x00A86224U;
                    rgbDarkAct    = 0x00995214U; rgbDarkInact  = 0x006E3C10U;
                }

                uint actLight = (alphaAct << 24) | rgbLightAct;
                uint inactLight = (alphaInact << 24) | rgbLightInact;
                uint actDark = (alphaAct << 24) | rgbDarkAct;
                uint inactDark = (alphaInact << 24) | rgbDarkInact;

                string txt = File.ReadAllText(cfg, Encoding.UTF8);
                Func<string, string, string, string> setKey = (src, k, val) =>
                    Regex.IsMatch(src, @"(?m)^" + k + @"\s*=")
                        ? Regex.Replace(src, @"(?m)^" + k + @"\s*=.*$", k + "=" + val)
                        : (src.TrimEnd() + "\r\n" + k + "=" + val + "\r\n");

                txt = setKey(txt, "overrideAccent", "true");
                txt = setKey(txt, "blurAmount", blurAmt.ToString(CultureInfo.InvariantCulture));
                txt = setKey(txt, "customBlurAmount", blurAmt.ToString(CultureInfo.InvariantCulture));
                txt = setKey(txt, "luminosityOpacity", lumOp.ToString("0.00", CultureInfo.InvariantCulture));
                txt = setKey(txt, "glassIntensity", glassInt.ToString("0.00", CultureInfo.InvariantCulture));
                txt = setKey(txt, "activeBlendColor", actLight.ToString(CultureInfo.InvariantCulture));
                txt = setKey(txt, "inactiveBlendColor", inactLight.ToString(CultureInfo.InvariantCulture));
                txt = setKey(txt, "activeBlendColorDark", actDark.ToString(CultureInfo.InvariantCulture));
                txt = setKey(txt, "inactiveBlendColorDark", inactDark.ToString(CultureInfo.InvariantCulture));

                File.WriteAllText(cfg, txt, new UTF8Encoding(false));

                if (notifyLive && IsDwmGlassRunning())
                {
                    // Notify MDWMBlurGlassExtNotify inside dwm.exe directly (MHostNotifyType::Refresh = 0, allowed across UIPI!)
                    foreach (string cls in new[] { "MDWMBlurGlassExtNotify", "DWMBlurGlassExtNotify" })
                    {
                        IntPtr hExt = IntPtr.Zero;
                        while ((hExt = Native.FindWindowEx(new IntPtr(-3), hExt, cls, null)) != IntPtr.Zero)
                        {
                            Native.PostMessage(hExt, 0x8014, IntPtr.Zero, IntPtr.Zero);
                        }
                    }
                    Native.PostMessage(new IntPtr(0xFFFF), 0x031A, IntPtr.Zero, IntPtr.Zero);
                }
            }
            catch { }
        }

        static string BuildGlassTaskbarBrushesXaml(string baseTheme, int glassPct)
        {
            int g = Math.Max(0, Math.Min(100, glassPct));
            double t = g / 100.0;
            string opStr = (g == 0 ? 1.0 : Math.Max(0.12, 0.96 - 0.82 * t)).ToString("0.##", CultureInfo.InvariantCulture);

            if (baseTheme == "Windows Vista Aero")
            {
                string c0 = g == 0 ? "#FF7A8086" : "#cc939393";
                string c1 = g == 0 ? "#FF3F454C" : "#b5454545";
                string c2 = g == 0 ? "#FF12161B" : "#97000000";
                string c3 = g == 0 ? "#FF0B0E12" : "#a2000000";
                string hStops =
                    "        <GradientStop Color=\"" + c0 + "\" Offset=\"0.0\" />\r\n" +
                    "        <GradientStop Color=\"" + c1 + "\" Offset=\"0.5\" />\r\n" +
                    "        <GradientStop Color=\"" + c2 + "\" Offset=\"0.5\" />\r\n" +
                    "        <GradientStop Color=\"" + c3 + "\" Offset=\"1.0\" />\r\n";
                string vStops =
                    "        <GradientStop Color=\"" + c0 + "\" Offset=\"0.0\" />\r\n" +
                    "        <GradientStop Color=\"" + c1 + "\" Offset=\"0.25\" />\r\n" +
                    "        <GradientStop Color=\"" + c2 + "\" Offset=\"0.25\" />\r\n" +
                    "        <GradientStop Color=\"" + c3 + "\" Offset=\"1.0\" />\r\n";
                return
                    "    <LinearGradientBrush x:Key=\"TaskbarBackground\" Opacity=\"" + opStr + "\" MappingMode=\"Absolute\" StartPoint=\"0,0\" EndPoint=\"0,26\">\r\n" + hStops + "    </LinearGradientBrush>\r\n" +
                    "    <LinearGradientBrush x:Key=\"TaskbarMaximizedBackground\" Opacity=\"" + opStr + "\" MappingMode=\"Absolute\" StartPoint=\"0,0\" EndPoint=\"0,26\">\r\n" + hStops + "    </LinearGradientBrush>\r\n" +
                    "    <LinearGradientBrush x:Key=\"TaskbarVerticalBackground\" Opacity=\"" + opStr + "\" StartPoint=\"0,0\" EndPoint=\"1,0\">\r\n" + vStops + "    </LinearGradientBrush>\r\n" +
                    "    <LinearGradientBrush x:Key=\"TaskbarMaximizedVerticalBackground\" Opacity=\"" + opStr + "\" StartPoint=\"0,0\" EndPoint=\"1,0\">\r\n" + vStops + "    </LinearGradientBrush>\r\n";
            }
            if (baseTheme == "Windows Longhorn Aero")
            {
                string c0 = g == 0 ? "#FF4A5564" : "#CC4A5564";
                string c1 = g == 0 ? "#FF343D49" : "#CC343D49";
                string c2 = g == 0 ? "#FF1A2028" : "#DC1A2028";
                string c3 = g == 0 ? "#FF12161D" : "#E612161D";
                return
                    "    <LinearGradientBrush x:Key=\"TaskbarBackground\" Opacity=\"" + opStr + "\" StartPoint=\"0,0\" EndPoint=\"0,1\">\r\n" +
                    "        <GradientStop Color=\"" + c0 + "\" Offset=\"0.0\" />\r\n" +
                    "        <GradientStop Color=\"" + c1 + "\" Offset=\"0.48\" />\r\n" +
                    "        <GradientStop Color=\"" + c2 + "\" Offset=\"0.50\" />\r\n" +
                    "        <GradientStop Color=\"" + c3 + "\" Offset=\"1.0\" />\r\n" +
                    "    </LinearGradientBrush>\r\n" +
                    "    <LinearGradientBrush x:Key=\"TaskbarVerticalBackground\" Opacity=\"" + opStr + "\" StartPoint=\"0,0\" EndPoint=\"1,0\">\r\n" +
                    "        <GradientStop Color=\"" + c0 + "\" Offset=\"0.0\" />\r\n" +
                    "        <GradientStop Color=\"" + c1 + "\" Offset=\"0.48\" />\r\n" +
                    "        <GradientStop Color=\"" + c2 + "\" Offset=\"0.50\" />\r\n" +
                    "        <GradientStop Color=\"" + c3 + "\" Offset=\"1.0\" />\r\n" +
                    "    </LinearGradientBrush>\r\n";
            }
            if (baseTheme == "Windows 8 Metro")
            {
                int a = (g == 0) ? 255 : Math.Max(22, Math.Min(245, (int)Math.Round(235 * (1.0 - t * 0.89))));
                string col = "#" + a.ToString("X2") + "141922";
                return
                    "    <SolidColorBrush x:Key=\"TaskbarBackground\" Color=\"" + col + "\" />\r\n" +
                    "    <SolidColorBrush x:Key=\"TaskbarMaximizedBackground\" Color=\"" + col + "\" />\r\n" +
                    "    <SolidColorBrush x:Key=\"TaskbarVerticalBackground\" Color=\"" + col + "\" />\r\n" +
                    "    <SolidColorBrush x:Key=\"TaskbarMaximizedVerticalBackground\" Color=\"" + col + "\" />\r\n";
            }
            return "";
        }

        static string ResolveRetroBarThemeName(string baseTheme, string btnStyle, int glassPct = -1)
        {
            Directory.CreateDirectory(RetroBarThemesDir);
            if (glassPct < 0) glassPct = GetSavedGlassStrength();
            int g = Math.Max(0, Math.Min(100, glassPct));
            double t = g / 100.0;

            if (baseTheme == "Windows 7 Aero")
            {
                string srcFile = (btnStyle == "IconOnly")
                    ? System.IO.Path.Combine(RetroBarThemesDir, "Windows 7 Aero - Hidden Labels.xaml")
                    : System.IO.Path.Combine(RetroBarThemesDir, "Windows 7 Aero - Shown Labels.xaml");

                if (File.Exists(srcFile))
                {
                    string raw = File.ReadAllText(srcFile, Encoding.UTF8);
                    int tintAlpha = (g == 0) ? 255 : Math.Max(14, Math.Min(230, (int)Math.Round(205 * (1.0 - t * 0.91))));
                    string rgbHex = (btnStyle == "IconOnly") ? "3c7eb1" : "4ea6e9";
                    string tintHex = "#" + tintAlpha.ToString("X2") + rgbHex;
                    string imgOp = (g == 0 ? 1.0 : Math.Max(0.18, 0.92 - 0.72 * t)).ToString("0.##", CultureInfo.InvariantCulture);

                    raw = Regex.Replace(raw, @"(<SolidColorBrush\s+x:Key=""TaskbarTintColor""\s+Color="")#[0-9A-Fa-f]+(""\s*/>)", "${1}" + tintHex + "${2}");
                    raw = Regex.Replace(raw, @"(<ImageBrush\s+x:Key=""Taskbar(?:Vertical)?Background""[\s\S]*?Opacity="")[^""]+("")", "${1}" + imgOp + "${2}");

                    if (btnStyle == "CompactText" && raw.IndexOf("TaskButtonWidth", StringComparison.Ordinal) < 0)
                    {
                        int gt = raw.IndexOf('>');
                        if (gt > 0)
                        {
                            string inject = "\r\n    <system:Double x:Key=\"TaskButtonWidth\">112</system:Double>\r\n    <system:Double x:Key=\"TaskButtonMinWidth\">52</system:Double>";
                            raw = raw.Substring(0, gt + 1) + inject + raw.Substring(gt + 1);
                        }
                    }

                    string dstWin7Name = "Custom Glass - Windows 7 Aero (" + btnStyle + ")";
                    File.WriteAllText(System.IO.Path.Combine(RetroBarThemesDir, dstWin7Name + ".xaml"), raw, new UTF8Encoding(false));
                    return dstWin7Name;
                }

                if (btnStyle == "IconOnly") return "Windows 7 Aero - Hidden Labels";
                if (btnStyle == "CompactText") return "Windows 7 Aero - Shown Labels Small Spacing";
                return "Windows 7 Aero - Shown Labels";
            }

            string glassOverrideXaml = BuildGlassTaskbarBrushesXaml(baseTheme, g);

            if (btnStyle == "IconOnly")
            {
                bool isVista = (baseTheme == "Windows Vista Aero");
                bool isW8 = (baseTheme == "Windows 8 Metro");
                string btnW = isW8 ? "48" : (isVista ? "42" : "36");
                string iconSz = isW8 ? "22" : (isVista ? "20" : "16");
                string centerStyles = (isW8 || isVista)
                    ? "    <Style TargetType=\"Button\" x:Key=\"TaskButton\" BasedOn=\"{StaticResource TaskButton}\">\r\n" +
                      "        <Setter Property=\"HorizontalContentAlignment\" Value=\"Center\" />\r\n" +
                      "    </Style>\r\n" +
                      "    <Style TargetType=\"Button\" x:Key=\"TaskButtonActive\" BasedOn=\"{StaticResource TaskButtonActive}\">\r\n" +
                      "        <Setter Property=\"HorizontalContentAlignment\" Value=\"Center\" />\r\n" +
                      "    </Style>\r\n" +
                      "    <Style TargetType=\"Button\" x:Key=\"TaskButtonFlashing\" BasedOn=\"{StaticResource TaskButtonFlashing}\">\r\n" +
                      "        <Setter Property=\"HorizontalContentAlignment\" Value=\"Center\" />\r\n" +
                      "    </Style>\r\n"
                    : "";

                string mergeSrc = (isVista && File.Exists(System.IO.Path.Combine(RetroBarThemesDir, "Windows Vista Aero - Hidden Labels.xaml")))
                    ? "Windows Vista Aero - Hidden Labels.xaml"
                    : ("../BaseThemes/" + baseTheme + ".xaml");

                string customName = "Custom IconOnly - " + baseTheme;
                string customPath = System.IO.Path.Combine(RetroBarThemesDir, customName + ".xaml");
                string xaml =
                    "<ResourceDictionary xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\"\r\n" +
                    "                    xmlns:x=\"http://schemas.microsoft.com/winfx/2006/xaml\"\r\n" +
                    "                    xmlns:system=\"clr-namespace:System;assembly=mscorlib\">\r\n" +
                    "    <ResourceDictionary.MergedDictionaries>\r\n" +
                    "        <ResourceDictionary Source=\"" + mergeSrc + "\" />\r\n" +
                    "    </ResourceDictionary.MergedDictionaries>\r\n" +
                    "    <system:Double x:Key=\"TaskButtonWidth\">" + btnW + "</system:Double>\r\n" +
                    "    <system:Double x:Key=\"TaskButtonMinWidth\">" + btnW + "</system:Double>\r\n" +
                    glassOverrideXaml +
                    centerStyles +
                    "    <Style TargetType=\"Image\" x:Key=\"TaskIcon\">\r\n" +
                    "        <Setter Property=\"Width\" Value=\"" + iconSz + "\" />\r\n" +
                    "        <Setter Property=\"Height\" Value=\"" + iconSz + "\" />\r\n" +
                    "        <Setter Property=\"Margin\" Value=\"0\" />\r\n" +
                    "        <Setter Property=\"HorizontalAlignment\" Value=\"Center\" />\r\n" +
                    "        <Setter Property=\"VerticalAlignment\" Value=\"Center\" />\r\n" +
                    "    </Style>\r\n" +
                    "    <Style TargetType=\"TextBlock\" x:Key=\"TaskLabel\">\r\n" +
                    "        <Setter Property=\"Margin\" Value=\"0\" />\r\n" +
                    "        <Setter Property=\"Width\" Value=\"0\" />\r\n" +
                    "        <Setter Property=\"Height\" Value=\"0\" />\r\n" +
                    "        <Setter Property=\"Visibility\" Value=\"Collapsed\" />\r\n" +
                    "    </Style>\r\n" +
                    "</ResourceDictionary>\r\n";
                File.WriteAllText(customPath, xaml, new UTF8Encoding(false));
                return customName;
            }

            if (btnStyle == "CompactText")
            {
                bool isW8 = (baseTheme == "Windows 8 Metro");
                string maxW = isW8 ? "124" : "112";
                string minW = isW8 ? "56" : "52";
                string customName = "Custom Compact - " + baseTheme;
                string customPath = System.IO.Path.Combine(RetroBarThemesDir, customName + ".xaml");
                string xaml =
                    "<ResourceDictionary xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\"\r\n" +
                    "                    xmlns:x=\"http://schemas.microsoft.com/winfx/2006/xaml\"\r\n" +
                    "                    xmlns:system=\"clr-namespace:System;assembly=mscorlib\">\r\n" +
                    "    <ResourceDictionary.MergedDictionaries>\r\n" +
                    "        <ResourceDictionary Source=\"../BaseThemes/" + baseTheme + ".xaml\" />\r\n" +
                    "    </ResourceDictionary.MergedDictionaries>\r\n" +
                    "    <system:Double x:Key=\"TaskButtonWidth\">" + maxW + "</system:Double>\r\n" +
                    "    <system:Double x:Key=\"TaskButtonMinWidth\">" + minW + "</system:Double>\r\n" +
                    glassOverrideXaml +
                    "</ResourceDictionary>\r\n";
                File.WriteAllText(customPath, xaml, new UTF8Encoding(false));
                return customName;
            }

            {
                string customName = "Custom Classic - " + baseTheme;
                string customPath = System.IO.Path.Combine(RetroBarThemesDir, customName + ".xaml");
                string xaml =
                    "<ResourceDictionary xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\"\r\n" +
                    "                    xmlns:x=\"http://schemas.microsoft.com/winfx/2006/xaml\">\r\n" +
                    "    <ResourceDictionary.MergedDictionaries>\r\n" +
                    "        <ResourceDictionary Source=\"../BaseThemes/" + baseTheme + ".xaml\" />\r\n" +
                    "    </ResourceDictionary.MergedDictionaries>\r\n" +
                    glassOverrideXaml +
                    "</ResourceDictionary>\r\n";
                File.WriteAllText(customPath, xaml, new UTF8Encoding(false));
                return customName;
            }
        }

        // ======================== 15 DISTINCT CLASSIC WINDOWS THEMES ========================

        static string FormatCardSubtitle(string fullSubtitle)
        {
            if (BundleWallpapers || string.IsNullOrEmpty(fullSubtitle)) return fullSubtitle;
            int idx = fullSubtitle.LastIndexOf(" · ", StringComparison.Ordinal);
            return idx > 0 ? fullSubtitle.Substring(0, idx) : fullSubtitle;
        }

        static List<ThemePreset> GetPresetList(UiText t)
        {
            var w7Opts = new[] { "USER_IMAGE=1", "SMALL_ICONS=0", "LARGE_FONT=0", "DISABLE_MASK=0", "WHITE_SUBMENUS=1" };
            var lhOpts = new[] { "USER_IMAGE=1", "SMALL_ICONS=0", "LARGE_FONT=0", "DISABLE_MASK=0", "TRANSPARENT_LESS=1" };
            var vistaBasicOpts = new[] { "USER_IMAGE=1", "USER_NAME=0", "SMALL_ICONS=0", "LARGE_FONT=0", "NO_ICONS=0", "WHITE_SUBMENUS=1" };
            var xpOpts = new[] { "USER_IMAGE=1", "USER_NAME=1", "SMALL_ICONS=0", "LARGE_FONT=0", "NO_ICONS=0", "CENTER_NAME=0" };
            var c1Win2kMe = new[] { "CAPTION=1", "USER_IMAGE=0", "USER_NAME=0", "NO_ICONS=0", "SMALL_ICONS=0", "THICK_BORDER=1", "SOLID_SELECTION=0" };
            var c1Win9x   = new[] { "CAPTION=1", "USER_IMAGE=0", "USER_NAME=0", "NO_ICONS=0", "SMALL_ICONS=0", "THICK_BORDER=1", "SOLID_SELECTION=1" };

            Func<string, string> nm = k => (t.ThemeNames != null && t.ThemeNames.ContainsKey(k)) ? t.ThemeNames[k] : k;
            Func<string, string> sb = k => (t.ThemeSubtitles != null && t.ThemeSubtitles.ContainsKey(k)) ? t.ThemeSubtitles[k] : "";

            return new List<ThemePreset>
            {
                new ThemePreset {
                    Key="Vista", DisplayName=nm("Vista"), Subtitle=sb("Vista"), IconKind="Vista",
                    BaseRetroBarTheme="Windows Vista Aero", BlurBehind=true, Thumbnails=true, ShowDesktopBtn=false,
                    MenuStyle="Win7", SkinC1="Windows Aero", SkinC2="Windows Aero", SkinW7="Windows Aero", SkinOptions=w7Opts,
                    MenuCaption="Windows Vista", GlassOverride=1, GlassOpacity=68, GlassColor=0x00583A12, WallpaperRelPath=@"Vista\Vista_Aurora_2K.jpg"
                },
                new ThemePreset {
                    Key="Win7", DisplayName=nm("Win7"), Subtitle=sb("Win7"), IconKind="Win7",
                    BaseRetroBarTheme="Windows 7 Aero", BlurBehind=true, Thumbnails=true, ShowDesktopBtn=true,
                    MenuStyle="Win7", SkinC1="Windows Aero", SkinC2="Windows Aero", SkinW7="Windows Aero", SkinOptions=w7Opts,
                    MenuCaption="Windows 7", GlassOverride=1, GlassOpacity=55, GlassColor=0x00C8964A, WallpaperRelPath=@"Win7\Win7_Harmony_2K.jpg"
                },
                new ThemePreset {
                    Key="VistaBasic", DisplayName=nm("VistaBasic"), Subtitle=sb("VistaBasic"), IconKind="VistaBasic",
                    BaseRetroBarTheme="Windows Vista Basic", BlurBehind=false, Thumbnails=false, ShowDesktopBtn=false,
                    MenuStyle="Classic2", SkinC1="Windows Basic", SkinC2="Windows Basic", SkinW7="Windows Aero", SkinOptions=vistaBasicOpts,
                    MenuCaption="Windows Vista", GlassOverride=0, GlassOpacity=100, GlassColor=0x008A5C1A, WallpaperRelPath=@"Vista\Vista_Basic_Default_2K.jpg"
                },
                new ThemePreset {
                    Key="Longhorn", DisplayName=nm("Longhorn"), Subtitle=sb("Longhorn"), IconKind="Longhorn",
                    BaseRetroBarTheme="Windows Longhorn Aero", BlurBehind=true, Thumbnails=true, ShowDesktopBtn=false,
                    MenuStyle="Win7", SkinC1="Smoked Glass", SkinC2="Smoked Glass", SkinW7="Midnight", SkinOptions=lhOpts,
                    MenuCaption="Longhorn", GlassOverride=1, GlassOpacity=75, GlassColor=0x0038281B, WallpaperRelPath=@"Longhorn_Win8\Longhorn_Default_Field_2K.jpg"
                },
                new ThemePreset {
                    Key="Win81", DisplayName=nm("Win81"), Subtitle=sb("Win81"), IconKind="Win8",
                    BaseRetroBarTheme="Windows 8 Metro", BlurBehind=true, Thumbnails=true, ShowDesktopBtn=true,
                    MenuStyle="Win7", SkinC1="Windows 8", SkinC2="Windows 8", SkinW7="Windows 8", SkinOptions=w7Opts,
                    MenuCaption="Windows 8.1", GlassOverride=1, GlassOpacity=82, GlassColor=0x00B55214, WallpaperRelPath=@"Longhorn_Win8\Win81_Default_Harmony_2K.jpg"
                },
                new ThemePreset {
                    Key="WinXP", DisplayName=nm("WinXP"), Subtitle=sb("WinXP"), IconKind="XPBlue",
                    BaseRetroBarTheme="Windows XP Blue", BlurBehind=false, Thumbnails=false, ShowDesktopBtn=false,
                    MenuStyle="Classic2", SkinC1="Windows XP Luna", SkinC2="Windows XP Luna", SkinVariationC2="Blue", SkinW7="Windows Aero", SkinOptions=xpOpts,
                    MenuCaption="Windows XP", GlassOverride=0, GlassOpacity=100, GlassColor=0x00D87424, WallpaperRelPath=@"WinXP\WinXP_Bliss_2K.jpg"
                },
                new ThemePreset {
                    Key="WinXPOlive", DisplayName=nm("WinXPOlive"), Subtitle=sb("WinXPOlive"), IconKind="XPOlive",
                    BaseRetroBarTheme="Windows XP Olive Green", BlurBehind=false, Thumbnails=false, ShowDesktopBtn=false,
                    MenuStyle="Classic2", SkinC1="Windows XP Luna", SkinC2="Windows XP Luna", SkinVariationC2="Olive green", SkinW7="Windows Aero", SkinOptions=xpOpts,
                    MenuCaption="Windows XP", GlassOverride=0, GlassOpacity=100, GlassColor=0x0046826A, WallpaperRelPath=@"WinXP\WinXP_Autumn_2K.jpg"
                },
                new ThemePreset {
                    Key="WinXPSilver", DisplayName=nm("WinXPSilver"), Subtitle=sb("WinXPSilver"), IconKind="XPSilver",
                    BaseRetroBarTheme="Windows XP Silver", BlurBehind=false, Thumbnails=false, ShowDesktopBtn=false,
                    MenuStyle="Classic2", SkinC1="Windows XP Luna", SkinC2="Windows XP Luna", SkinVariationC2="Silver", SkinW7="Windows Aero", SkinOptions=xpOpts,
                    MenuCaption="Windows XP", GlassOverride=0, GlassOpacity=100, GlassColor=0x00B8B4B0, WallpaperRelPath=@"WinXP\WinXP_Ascent_2K.jpg"
                },
                new ThemePreset {
                    Key="WinXPRoyale", DisplayName=nm("WinXPRoyale"), Subtitle=sb("WinXPRoyale"), IconKind="XPRoyale",
                    BaseRetroBarTheme="Windows XP Royale", BlurBehind=false, Thumbnails=false, ShowDesktopBtn=false,
                    MenuStyle="Classic2", SkinC1="Windows XP Luna", SkinC2="Windows XP Luna", SkinVariationC2="Blue", SkinW7="Windows Aero", SkinOptions=xpOpts,
                    MenuCaption="Windows XP", GlassOverride=0, GlassOpacity=100, GlassColor=0x00C4661F, WallpaperRelPath=@"WinXP\WinXP_Royale_EnergyBliss_2K.jpg"
                },
                new ThemePreset {
                    Key="WinXPZune", DisplayName=nm("WinXPZune"), Subtitle=sb("WinXPZune"), IconKind="XPZune",
                    BaseRetroBarTheme="Windows XP Zune Style", BlurBehind=false, Thumbnails=false, ShowDesktopBtn=false,
                    MenuStyle="Classic2", SkinC1="Smoked Glass", SkinC2="Smoked Glass", SkinW7="Midnight", SkinOptions=xpOpts,
                    MenuCaption="Windows XP", GlassOverride=0, GlassOpacity=100, GlassColor=0x00242424, WallpaperRelPath=@"WinXP\WinXP_VortecDark_2K.jpg"
                },
                new ThemePreset {
                    Key="Win2003", DisplayName=nm("Win2003"), Subtitle=sb("Win2003"), IconKind="Win2003",
                    BaseRetroBarTheme="Windows Server 2003 Silver", BlurBehind=false, Thumbnails=false, ShowDesktopBtn=false,
                    MenuStyle="Classic2", SkinC1="Classic Skin", SkinC2="Windows XP Luna", SkinVariationC2="Silver", SkinW7="Metallic", SkinOptions=xpOpts,
                    MenuCaption="Windows Server 2003", GlassOverride=0, GlassOpacity=100, GlassColor=0x00B8B4B0, WallpaperRelPath=@"Win2003\Win2003_Server_Silver_2K.jpg"
                },
                new ThemePreset {
                    Key="Win2000", DisplayName=nm("Win2000"), Subtitle=sb("Win2000"), IconKind="Win2000",
                    BaseRetroBarTheme="Windows 2000", BlurBehind=false, Thumbnails=false, ShowDesktopBtn=false,
                    MenuStyle="Classic1", SkinC1="Classic Skin", SkinC2="Classic Skin", SkinW7="Classic Skin", SkinOptions=c1Win2kMe,
                    MenuCaption="Windows 2000", GlassOverride=0, GlassOpacity=100, GlassColor=0x00A56E3A, WallpaperRelPath=@"Win2000\Win2000_Pro_Default_2K.jpg"
                },
                new ThemePreset {
                    Key="WinMe", DisplayName=nm("WinMe"), Subtitle=sb("WinMe"), IconKind="WinMe",
                    BaseRetroBarTheme="Windows Me", BlurBehind=false, Thumbnails=false, ShowDesktopBtn=false,
                    MenuStyle="Classic1", SkinC1="Classic Skin", SkinC2="Classic Skin", SkinW7="Classic Skin", SkinOptions=c1Win2kMe,
                    MenuCaption="Windows Millennium", GlassOverride=0, GlassOpacity=100, GlassColor=0x00B57A4E, WallpaperRelPath=@"Win95_Me\WinMe_Default_2K.jpg"
                },
                new ThemePreset {
                    Key="Win98", DisplayName=nm("Win98"), Subtitle=sb("Win98"), IconKind="Win98",
                    BaseRetroBarTheme="Windows 95-98", BlurBehind=false, Thumbnails=false, ShowDesktopBtn=false,
                    MenuStyle="Classic1", SkinC1="Classic Skin", SkinC2="Classic Skin", SkinW7="Classic Skin", SkinOptions=c1Win9x,
                    MenuCaption="Windows 98", GlassOverride=0, GlassOpacity=100, GlassColor=0x00808000, WallpaperRelPath=@"Win98\Win98_Default_Flag_2K.jpg"
                },
                new ThemePreset {
                    Key="Win95", DisplayName=nm("Win95"), Subtitle=sb("Win95"), IconKind="Win95",
                    BaseRetroBarTheme="Windows 95", BlurBehind=false, Thumbnails=false, ShowDesktopBtn=false,
                    MenuStyle="Classic1", SkinC1="Classic Skin", SkinC2="Classic Skin", SkinW7="Classic Skin", SkinOptions=c1Win9x,
                    MenuCaption="Windows 95", GlassOverride=0, GlassOpacity=100, GlassColor=0x00808000, WallpaperRelPath=@"Win95_Me\Win95_Default_Clouds_2K.jpg"
                }
            };
        }

        static void WriteRetroBarSettings(ThemePreset cfg, double scale, string btnStyle, bool multiMon, int glassPct = -1)
        {
            Directory.CreateDirectory(RetroBarData);
            if (glassPct < 0) glassPct = GetSavedGlassStrength();
            string resolvedTheme = ResolveRetroBarThemeName(cfg.BaseRetroBarTheme, btnStyle, glassPct);
            Func<bool, string> b = v => v ? "true" : "false";
            bool showQl = cfg.Key != "Win95" && cfg.Key != "Win7" && cfg.Key != "Win81";
            bool effectiveBlur = cfg.BlurBehind && (glassPct > 0);
            string scaleStr = scale.ToString("0.##", CultureInfo.InvariantCulture);

            string targetCulture, rbLang, osLang, dwmXml;
            bool anyFb;
            ResolveAllThreePluginLanguages(GetSavedLangPref(), out targetCulture, out rbLang, out osLang, out dwmXml, out anyFb);

            string json = "{\r\n" +
                "  \"Theme\": \"" + resolvedTheme + "\",\r\n" +
                "  \"Language\": \"" + rbLang + "\",\r\n" +
                "  \"ShowClock\": true,\r\n" +
                "  \"ShowInputLanguage\": true,\r\n" +
                "  \"ShowQuickLaunch\": " + b(showQl) + ",\r\n" +
                "  \"ShowDesktopButton\": " + b(cfg.ShowDesktopBtn) + ",\r\n" +
                "  \"ShowMultiMon\": " + b(multiMon) + ",\r\n" +
                "  \"PeekAtDesktop\": " + b(cfg.BlurBehind) + ",\r\n" +
                "  \"ShowTaskThumbnails\": " + b(cfg.Thumbnails) + ",\r\n" +
                "  \"AllowBlurBehind\": " + b(effectiveBlur) + ",\r\n" +
                "  \"AllowAlternateMaximizedAppearance\": false,\r\n" +
                "  \"AllowFontSmoothing\": true,\r\n" +
                "  \"AllowFontSmoothingMenu\": true,\r\n" +
                "  \"CollapseNotifyIcons\": true,\r\n" +
                "  \"LockTaskbar\": true,\r\n" +
                "  \"AutoHide\": false,\r\n" +
                "  \"ShowTaskBadges\": true,\r\n" +
                "  \"Edge\": 3,\r\n" +
                "  \"RowCount\": 1,\r\n" +
                "  \"TaskbarScale\": " + scaleStr + ",\r\n" +
                "  \"CheckForUpdates\": false\r\n" +
                "}\r\n";
            File.WriteAllText(System.IO.Path.Combine(RetroBarData, "settings.json"), json, new UTF8Encoding(false));
        }

        static void ResolveOpenShellEffectiveGlass(ThemePreset cfg, int glassPct, out int enableGlass, out int glassOverride, out int glassOpacity, out string skinW7, out string[] skinOpts)
        {
            if (!cfg.BlurBehind)
            {
                enableGlass = 0;
                glassOverride = cfg.GlassOverride;
                glassOpacity = cfg.GlassOpacity;
                skinW7 = cfg.SkinW7 ?? "Windows Aero";
                skinOpts = cfg.SkinOptions;
                return;
            }

            int g = Math.Max(0, Math.Min(100, glassPct));
            if (g == 0)
            {
                enableGlass = 0;
                glassOverride = 1;
                glassOpacity = 100;
                if (cfg.Key == "Longhorn")
                {
                    skinW7 = "Midnight";
                    skinOpts = new[] { "USER_IMAGE=1", "SMALL_ICONS=0", "LARGE_FONT=0", "DISABLE_MASK=0", "OPAQUE=1", "TRANSPARENT_LESS=0", "TRANSPARENT_MORE=0" };
                }
                else
                {
                    skinW7 = "Windows 8";
                    skinOpts = new[] { "USER_IMAGE=1", "SMALL_ICONS=0", "LARGE_FONT=0", "DISABLE_MASK=0", "OPAQUE=1", "GLASS_SHADOW=0", "WHITE_SUBMENUS=1" };
                }
                return;
            }

            enableGlass = 1;
            glassOverride = 1;
            // g=100% -> 0% solid overlay (max translucency); g=65% -> 28%; g=1% -> 84%
            glassOpacity = Math.Max(0, Math.Min(92, (int)Math.Round((100 - g) * 0.82)));
            if (cfg.Key == "Longhorn")
            {
                skinW7 = "Midnight";
                skinOpts = new[] { "USER_IMAGE=1", "SMALL_ICONS=0", "LARGE_FONT=0", "DISABLE_MASK=1", "OPAQUE=0", "TRANSPARENT_LESS=0", "TRANSPARENT_MORE=1", "WHITE_SUBMENUS2=1" };
            }
            else
            {
                // Windows 8.skin7 in Win7 two-column layout provides low-alpha real frosted glass with crisp white left column & zero bottom shadow gap
                skinW7 = "Windows 8";
                skinOpts = new[] { "USER_IMAGE=1", "SMALL_ICONS=0", "LARGE_FONT=0", "DISABLE_MASK=1", "OPAQUE=0", "GLASS_SHADOW=0", "WHITE_SUBMENUS=1" };
            }
        }

        static string WriteOpenShellImportXml(ThemePreset cfg, string osLang, double taskbarScale, int glassPct)
        {
            Directory.CreateDirectory(AppRoot);
            string xmlPath = System.IO.Path.Combine(AppRoot, "open_shell_active.xml");
            Func<string, string> esc = s => SecurityElement.Escape(s ?? "");

            string optTag = cfg.MenuStyle == "Classic1" ? "SkinOptionsC1"
                          : cfg.MenuStyle == "Classic2" ? "SkinOptionsC2" : "SkinOptionsW7";

            int enableGlass, glassOverride, glassOpacity;
            string effSkinW7;
            string[] effOpts;
            ResolveOpenShellEffectiveGlass(cfg, glassPct, out enableGlass, out glassOverride, out glassOpacity, out effSkinW7, out effOpts);
            int vertOffset = ComputeOpenShellVerticalOffset(cfg, taskbarScale);

            string osVer = "4.4.198";
            try
            {
                if (File.Exists(OpenShellExe))
                {
                    string v = NormalizeVer(FileVersionInfo.GetVersionInfo(OpenShellExe).ProductVersion);
                    if (!string.IsNullOrEmpty(v)) osVer = v;
                }
            }
            catch { }

            var sb = new StringBuilder();
            sb.AppendLine("<?xml version=\"1.0\"?>");
            sb.AppendLine("<Settings component=\"StartMenu\" version=\"" + esc(osVer) + "\">");
            sb.AppendLine("\t<Language value=\"" + esc(osLang) + "\"/>");
            sb.AppendLine("\t<MenuStyle value=\"" + esc(cfg.MenuStyle) + "\"/>");
            sb.AppendLine("\t<SkinC1 value=\"" + esc(cfg.SkinC1 ?? "Classic Skin") + "\"/>");
            sb.AppendLine("\t<SkinVariationC1 value=\"" + esc(cfg.SkinVariationC1 ?? "") + "\"/>");
            sb.AppendLine("\t<SkinC2 value=\"" + esc(cfg.SkinC2 ?? "Windows XP Luna") + "\"/>");
            sb.AppendLine("\t<SkinVariationC2 value=\"" + esc(cfg.SkinVariationC2 ?? "") + "\"/>");
            sb.AppendLine("\t<SkinW7 value=\"" + esc(effSkinW7) + "\"/>");
            sb.AppendLine("\t<SkinVariationW7 value=\"" + esc(cfg.SkinVariationW7 ?? "") + "\"/>");
            if (effOpts != null && effOpts.Length > 0)
            {
                sb.AppendLine("\t<" + optTag + ">");
                foreach (var opt in effOpts)
                    sb.AppendLine("\t\t<Line>" + esc(opt) + "</Line>");
                sb.AppendLine("\t</" + optTag + ">");
            }
            sb.AppendLine("\t<MenuCaption value=\"" + esc(cfg.MenuCaption ?? "Windows") + "\"/>");
            sb.AppendLine("\t<EnableGlass value=\"" + enableGlass + "\"/>");
            sb.AppendLine("\t<GlassOverride value=\"" + glassOverride + "\"/>");
            sb.AppendLine("\t<GlassOpacity value=\"" + glassOpacity + "\"/>");
            sb.AppendLine("\t<GlassColor value=\"" + cfg.GlassColor + "\"/>");
            sb.AppendLine("\t<VerticalMenuOffset value=\"" + vertOffset + "\"/>");
            sb.AppendLine("\t<EnableStartButton value=\"0\"/>");
            sb.AppendLine("\t<CustomTaskbar value=\"0\"/>");
            sb.AppendLine("\t<SkipMetro value=\"1\"/>");
            sb.AppendLine("\t<OpenWindowsMenu value=\"0\"/>");
            sb.AppendLine("</Settings>");

            File.WriteAllText(xmlPath, sb.ToString(), new UTF8Encoding(false));
            return xmlPath;
        }

        static void SyncOpenShellSettingsAndReload(ThemePreset cfg, string osLang, double scale, int glassPct, bool reloadProcess = true)
        {
            TryCopyBundledOpenShellDllsToProgData();

            int enableGlass, glassOverride, glassOpacity;
            string effSkinW7;
            string[] effOpts;
            ResolveOpenShellEffectiveGlass(cfg, glassPct, out enableGlass, out glassOverride, out glassOpacity, out effSkinW7, out effOpts);
            int vertOffset = ComputeOpenShellVerticalOffset(cfg, scale);

            using (var shared = Registry.CurrentUser.CreateSubKey(@"Software\OpenShell\OpenShell\Settings"))
            {
                shared.SetValue("Language", osLang, RegistryValueKind.String);
            }
            using (var sm = Registry.CurrentUser.CreateSubKey(@"Software\OpenShell\StartMenu\Settings"))
            {
                sm.SetValue("MenuStyle", cfg.MenuStyle, RegistryValueKind.String);
                sm.SetValue("SkinC1", cfg.SkinC1 ?? "Classic Skin", RegistryValueKind.String);
                sm.SetValue("SkinVariationC1", cfg.SkinVariationC1 ?? "", RegistryValueKind.String);
                sm.SetValue("SkinC2", cfg.SkinC2 ?? "Windows XP Luna", RegistryValueKind.String);
                sm.SetValue("SkinVariationC2", cfg.SkinVariationC2 ?? "", RegistryValueKind.String);
                sm.SetValue("SkinW7", effSkinW7, RegistryValueKind.String);
                sm.SetValue("SkinVariationW7", cfg.SkinVariationW7 ?? "", RegistryValueKind.String);
                sm.SetValue("MenuCaption", cfg.MenuCaption ?? "Windows", RegistryValueKind.String);
                sm.SetValue("EnableGlass", enableGlass, RegistryValueKind.DWord);
                sm.SetValue("GlassOverride", glassOverride, RegistryValueKind.DWord);
                sm.SetValue("GlassOpacity", glassOpacity, RegistryValueKind.DWord);
                sm.SetValue("GlassColor", cfg.GlassColor, RegistryValueKind.DWord);
                sm.SetValue("VerticalMenuOffset", vertOffset, RegistryValueKind.DWord);
                sm.SetValue("EnableStartButton", 0, RegistryValueKind.DWord);
                sm.SetValue("CustomTaskbar", 0, RegistryValueKind.DWord);
                sm.SetValue("SkipMetro", 1, RegistryValueKind.DWord);
                sm.SetValue("OpenWindowsMenu", 0, RegistryValueKind.DWord);
                sm.SetValue("Language", osLang, RegistryValueKind.String);

                string optKey = cfg.MenuStyle == "Classic1" ? "SkinOptionsC1"
                              : cfg.MenuStyle == "Classic2" ? "SkinOptionsC2" : "SkinOptionsW7";
                if (effOpts != null)
                    sm.SetValue(optKey, effOpts, RegistryValueKind.MultiString);
            }

            string osXmlPath = WriteOpenShellImportXml(cfg, osLang, scale, glassPct);
            if (reloadProcess)
                RunOpenShellXmlImportSafe(osXmlPath);
        }

        static string ApplyPreset(ThemePreset cfg, double scale, string btnStyle, bool multiMon, bool applyWallpaperAndMenu)
        {
            UiText t = T();
            int glassPct = GetSavedGlassStrength();
            SaveLastPresetKey(cfg.Key);
            ApplyCrossPcSystemVisualOptimizations(cfg.BlurBehind && glassPct > 0);
            if (cfg.BlurBehind)
                UpdateDwmConfigForGlassStrength(glassPct, true, cfg.Key);

            GracefulStopRetroBar(false);
            WriteRetroBarSettings(cfg, scale, btnStyle, multiMon, glassPct);

            string targetCulture, rbLang, osLang, dwmXml;
            bool anyFb;
            ResolveAllThreePluginLanguages(GetSavedLangPref(), out targetCulture, out rbLang, out osLang, out dwmXml, out anyFb);

            if (applyWallpaperAndMenu)
            {
                if (BundleWallpapers)
                {
                    BackupOriginalNativeWallpaperIfNeeded();
                    string wpPath = System.IO.Path.Combine(WallpapersDir, cfg.WallpaperRelPath);
                    SetWallpaper(wpPath);
                }
            }

            if (File.Exists(RetroBarExe))
                Process.Start(new ProcessStartInfo { FileName = RetroBarExe, UseShellExecute = true });

            if (File.Exists(OpenShellExe))
            {
                if (applyWallpaperAndMenu || Process.GetProcessesByName("StartMenu").Length > 0)
                    SyncOpenShellSettingsAndReload(cfg, osLang, scale, glassPct);
            }

            string styleText = btnStyle == "IconOnly" ? t.StyleShortIconOnly : (btnStyle == "CompactText" ? t.StyleShortCompact : t.StyleShortClassic);
            return string.Format(t.StatusAppliedPresetFmt, cfg.DisplayName, styleText, (int)Math.Round(scale * 100), DateTime.Now.ToString("HH:mm:ss"));
        }

        // ======================== VECTOR OS ICON BUILDER ========================

        static FrameworkElement BuildOsIcon(string kind)
        {
            string xamlIcon;
            if (kind == "Vista" || kind == "Win7" || kind == "Longhorn")
            {
                string c0 = kind == "Win7" ? "#A6F6FF" : (kind == "Longhorn" ? "#CBD5E1" : "#62F4FF");
                string c1 = kind == "Win7" ? "#1E92D6" : (kind == "Longhorn" ? "#475569" : "#0A6494");
                string c2 = kind == "Win7" ? "#08294D" : (kind == "Longhorn" ? "#0F172A" : "#031322");
                string stroke = kind == "Win7" ? "#9BD9FF" : (kind == "Longhorn" ? "#94A3B8" : "#68BBE8");
                xamlIcon = @"
<Grid xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' Width='36' Height='36' HorizontalAlignment='Left' UseLayoutRounding='True' SnapsToDevicePixels='True'>
    <Ellipse Stroke='#182636' StrokeThickness='1.2' Fill='#061626'/>
    <Ellipse Margin='1.1' Stroke='" + stroke + @"' StrokeThickness='1.1'>
        <Ellipse.Fill>
            <RadialGradientBrush Center='0.5,0.82' GradientOrigin='0.5,0.84' RadiusX='0.76' RadiusY='0.76'>
                <GradientStop Color='" + c0 + @"' Offset='0'/>
                <GradientStop Color='" + c1 + @"' Offset='0.52'/>
                <GradientStop Color='" + c2 + @"' Offset='1'/>
            </RadialGradientBrush>
        </Ellipse.Fill>
    </Ellipse>
    <Ellipse Width='25' Height='14' VerticalAlignment='Top' Margin='0,2.4,0,0'>
        <Ellipse.Fill>
            <LinearGradientBrush StartPoint='0.5,0' EndPoint='0.5,1'>
                <GradientStop Color='#B8FFFFFF' Offset='0'/>
                <GradientStop Color='#08FFFFFF' Offset='1'/>
            </LinearGradientBrush>
        </Ellipse.Fill>
    </Ellipse>
    <Viewbox Width='19' Height='19' HorizontalAlignment='Center' VerticalAlignment='Center'>
        <Canvas Width='24' Height='24'>
            <Path Data='M 2.3,4.2 C 5.8,2.3 8.9,2.7 11.4,4.4 L 9.9,11.1 C 7.4,9.4 4.4,9.0 0.9,10.9 Z' Fill='#F25022'/>
            <Path Data='M 12.7,5.1 C 15.6,6.8 18.7,7.1 22.3,5.2 L 20.8,11.9 C 17.2,13.8 14.2,13.5 11.3,11.8 Z' Fill='#7FBA00'/>
            <Path Data='M 0.7,12.4 C 4.2,10.6 7.3,10.9 9.7,12.6 L 8.2,19.4 C 5.7,17.7 2.7,17.3 -0.7,19.1 Z' Fill='#00A4EF'/>
            <Path Data='M 11.0,13.3 C 14.0,15.0 17.0,15.3 20.6,13.5 L 19.1,20.3 C 15.5,22.1 12.5,21.8 9.6,20.1 Z' Fill='#FFB900'/>
        </Canvas>
    </Viewbox>
</Grid>";
            }
            else if (kind == "Win8")
            {
                xamlIcon = @"
<Border xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' Width='36' Height='36' CornerRadius='8' Background='#0078D7' HorizontalAlignment='Left' UseLayoutRounding='True' SnapsToDevicePixels='True'>
    <Viewbox Width='19' Height='19'>
        <Canvas Width='24' Height='24'>
            <Path Data='M 2,4.7 L 10.2,3.5 L 10.2,11.35 L 2,11.35 Z' Fill='#FFFFFF'/>
            <Path Data='M 11.65,3.3 L 22,1.8 L 22,11.35 L 11.65,11.35 Z' Fill='#FFFFFF'/>
            <Path Data='M 2,12.65 L 10.2,12.65 L 10.2,20.5 L 2,19.3 Z' Fill='#FFFFFF'/>
            <Path Data='M 11.65,12.65 L 22,12.65 L 22,22.2 L 11.65,20.7 Z' Fill='#FFFFFF'/>
        </Canvas>
    </Viewbox>
</Border>";
            }
            else if (kind.StartsWith("XP") || kind == "VistaBasic" || kind == "Win2003")
            {
                string g0 = "#4790F2", g1 = "#1F5CC4";
                if (kind == "XPOlive") { g0 = "#9AB86C"; g1 = "#5E7B37"; }
                else if (kind == "XPSilver") { g0 = "#CBD5E1"; g1 = "#64748B"; }
                else if (kind == "Win2003") { g0 = "#E2E8F0"; g1 = "#5A6B82"; }
                else if (kind == "XPRoyale") { g0 = "#38BDF8"; g1 = "#0369A1"; }
                else if (kind == "XPZune") { g0 = "#334155"; g1 = "#0F172A"; }
                else if (kind == "VistaBasic") { g0 = "#3898C8"; g1 = "#1B5E85"; }

                string borderStroke = kind == "XPZune" ? " BorderBrush='#F97316' BorderThickness='1.6'"
                                    : (kind == "Win2003" ? " BorderBrush='#94A3B8' BorderThickness='1.5'" : "");
                xamlIcon = @"
<Border xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' Width='36' Height='36' CornerRadius='8' HorizontalAlignment='Left' UseLayoutRounding='True' SnapsToDevicePixels='True'" + borderStroke + @">
    <Border.Background>
        <LinearGradientBrush StartPoint='0,0' EndPoint='0,1'>
            <GradientStop Color='" + g0 + @"' Offset='0'/>
            <GradientStop Color='" + g1 + @"' Offset='1'/>
        </LinearGradientBrush>
    </Border.Background>
    <Viewbox Width='20' Height='20'>
        <Canvas Width='24' Height='24'>
            <Path Data='M 2.3,4.2 C 5.8,2.3 8.9,2.7 11.4,4.4 L 9.9,11.1 C 7.4,9.4 4.4,9.0 0.9,10.9 Z' Fill='#F25022'/>
            <Path Data='M 12.7,5.1 C 15.6,6.8 18.7,7.1 22.3,5.2 L 20.8,11.9 C 17.2,13.8 14.2,13.5 11.3,11.8 Z' Fill='#7FBA00'/>
            <Path Data='M 0.7,12.4 C 4.2,10.6 7.3,10.9 9.7,12.6 L 8.2,19.4 C 5.7,17.7 2.7,17.3 -0.7,19.1 Z' Fill='#00A4EF'/>
            <Path Data='M 11.0,13.3 C 14.0,15.0 17.0,15.3 20.6,13.5 L 19.1,20.3 C 15.5,22.1 12.5,21.8 9.6,20.1 Z' Fill='#FFB900'/>
        </Canvas>
    </Viewbox>
</Border>";
            }
            else
            {
                string bg = "#008080";
                if (kind == "Win2000") bg = "#3A6EA5";
                else if (kind == "WinMe") bg = "#4B82BE";
                else if (kind == "Win95") bg = "#527A7A";

                xamlIcon = @"
<Border xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' Width='36' Height='36' CornerRadius='6' Background='" + bg + @"' BorderBrush='#CBD5E1' BorderThickness='1.2' HorizontalAlignment='Left' UseLayoutRounding='True' SnapsToDevicePixels='True'>
    <Viewbox Width='22' Height='22'>
        <Canvas Width='24' Height='24'>
            <Rectangle Canvas.Left='1.0' Canvas.Top='5.2' Width='2.2' Height='2.2' Fill='#FF3B20'/>
            <Rectangle Canvas.Left='4.0' Canvas.Top='4.8' Width='1.8' Height='2.2' Fill='#111827'/>
            <Rectangle Canvas.Left='6.6' Canvas.Top='5.0' Width='2.4' Height='2.4' Fill='#FF3B20'/>
            <Rectangle Canvas.Left='1.0' Canvas.Top='9.6' Width='2.2' Height='2.2' Fill='#FF3B20'/>
            <Rectangle Canvas.Left='4.0' Canvas.Top='9.2' Width='1.8' Height='2.2' Fill='#111827'/>
            <Rectangle Canvas.Left='6.6' Canvas.Top='9.4' Width='2.4' Height='2.4' Fill='#FF3B20'/>
            <Rectangle Canvas.Left='1.0' Canvas.Top='14.0' Width='2.2' Height='2.2' Fill='#1E88E5'/>
            <Rectangle Canvas.Left='4.0' Canvas.Top='13.6' Width='1.8' Height='2.2' Fill='#111827'/>
            <Rectangle Canvas.Left='6.6' Canvas.Top='13.8' Width='2.4' Height='2.4' Fill='#1E88E5'/>
            <Rectangle Canvas.Left='1.0' Canvas.Top='18.2' Width='2.2' Height='2.2' Fill='#1E88E5'/>
            <Rectangle Canvas.Left='4.0' Canvas.Top='17.8' Width='1.8' Height='2.2' Fill='#111827'/>
            <Rectangle Canvas.Left='6.6' Canvas.Top='18.0' Width='2.4' Height='2.4' Fill='#1E88E5'/>
            <Path Data='M 9.8,3.2 C 13.8,1.5 18.5,2.2 22.8,4.4 L 20.2,21.0 C 15.8,18.8 11.2,18.1 7.4,19.8 Z' Fill='#111827'/>
            <Path Data='M 11.0,4.8 C 13.0,4.0 14.9,4.0 16.4,4.5 L 15.5,10.6 C 13.9,10.1 12.1,10.1 10.1,10.9 Z' Fill='#FF3B20'/>
            <Path Data='M 17.6,4.9 C 19.2,5.4 20.4,6.0 21.5,6.6 L 20.4,12.6 C 19.2,11.9 18.0,11.4 16.6,11.0 Z' Fill='#4CD934'/>
            <Path Data='M 9.8,12.4 C 11.7,11.6 13.6,11.6 15.2,12.1 L 14.3,18.0 C 12.7,17.5 10.9,17.5 8.9,18.3 Z' Fill='#0A7CFF'/>
            <Path Data='M 16.4,12.5 C 17.9,12.9 19.2,13.5 20.2,14.2 L 19.2,19.8 C 18.0,19.1 16.8,18.6 15.4,18.2 Z' Fill='#FFD60A'/>
        </Canvas>
    </Viewbox>
</Border>";
            }

            using (var sr = new StringReader(xamlIcon))
            using (var xr = XmlReader.Create(sr))
            {
                return (FrameworkElement)XamlReader.Load(xr);
            }
        }

        // ======================== MAIN TABBED WPF WINDOW (LIVE MULTI-LANGUAGE SUPPORT) ========================

        static Window BuildMainWindow()
        {
            UiText t = T();
            string shellXaml = @"
<Window xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
        xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'
        Width='900' Height='780'
        MinWidth='760' MinHeight='540'
        WindowStartupLocation='CenterScreen'
        ResizeMode='CanResize'
        Background='#F1F5F9'
        UseLayoutRounding='True'
        SnapsToDevicePixels='True'>
    <Window.Resources>
        <Style x:Key='ThemeCardBtn' TargetType='Button'>
            <Setter Property='Background' Value='#FFFFFF'/>
            <Setter Property='BorderBrush' Value='#DCE4EE'/>
            <Setter Property='BorderThickness' Value='1'/>
            <Setter Property='Padding' Value='11,9'/>
            <Setter Property='Cursor' Value='Hand'/>
            <Setter Property='HorizontalContentAlignment' Value='Stretch'/>
            <Setter Property='Template'>
                <Setter.Value>
                    <ControlTemplate TargetType='Button'>
                        <Border x:Name='Bd' Background='{TemplateBinding Background}' BorderBrush='{TemplateBinding BorderBrush}' BorderThickness='{TemplateBinding BorderThickness}' CornerRadius='10' Padding='{TemplateBinding Padding}'>
                            <ContentPresenter HorizontalAlignment='Stretch' VerticalAlignment='Center'/>
                        </Border>
                        <ControlTemplate.Triggers>
                            <Trigger Property='IsMouseOver' Value='True'>
                                <Setter TargetName='Bd' Property='Background' Value='#EFF8FF'/>
                                <Setter TargetName='Bd' Property='BorderBrush' Value='#2E90FA'/>
                            </Trigger>
                            <Trigger Property='IsPressed' Value='True'>
                                <Setter TargetName='Bd' Property='Background' Value='#E0F2FE'/>
                                <Setter TargetName='Bd' Property='BorderBrush' Value='#026AA2'/>
                            </Trigger>
                        </ControlTemplate.Triggers>
                    </ControlTemplate>
                </Setter.Value>
            </Setter>
        </Style>

        <Style x:Key='ActionBtn' TargetType='Button'>
            <Setter Property='Background' Value='#0F6CBD'/>
            <Setter Property='Foreground' Value='#FFFFFF'/>
            <Setter Property='FontWeight' Value='SemiBold'/>
            <Setter Property='FontSize' Value='12.5'/>
            <Setter Property='Padding' Value='14,0'/>
            <Setter Property='Height' Value='33'/>
            <Setter Property='Cursor' Value='Hand'/>
            <Setter Property='Template'>
                <Setter.Value>
                    <ControlTemplate TargetType='Button'>
                        <Border x:Name='Bd' Background='{TemplateBinding Background}' CornerRadius='8' Padding='{TemplateBinding Padding}'>
                            <ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center'/>
                        </Border>
                        <ControlTemplate.Triggers>
                            <Trigger Property='IsMouseOver' Value='True'>
                                <Setter TargetName='Bd' Property='Opacity' Value='0.9'/>
                            </Trigger>
                            <Trigger Property='IsPressed' Value='True'>
                                <Setter TargetName='Bd' Property='Opacity' Value='0.78'/>
                            </Trigger>
                            <Trigger Property='IsEnabled' Value='False'>
                                <Setter TargetName='Bd' Property='Opacity' Value='0.45'/>
                            </Trigger>
                        </ControlTemplate.Triggers>
                    </ControlTemplate>
                </Setter.Value>
            </Setter>
        </Style>

        <Style x:Key='SecondaryBtn' TargetType='Button' BasedOn='{StaticResource ActionBtn}'>
            <Setter Property='Background' Value='#FFFFFF'/>
            <Setter Property='Foreground' Value='#1E293B'/>
            <Setter Property='Template'>
                <Setter.Value>
                    <ControlTemplate TargetType='Button'>
                        <Border x:Name='Bd' Background='{TemplateBinding Background}' BorderBrush='#CBD5E1' BorderThickness='1' CornerRadius='8' Padding='{TemplateBinding Padding}'>
                            <ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center'/>
                        </Border>
                        <ControlTemplate.Triggers>
                            <Trigger Property='IsMouseOver' Value='True'>
                                <Setter TargetName='Bd' Property='Background' Value='#F8FAFC'/>
                                <Setter TargetName='Bd' Property='BorderBrush' Value='#64748B'/>
                            </Trigger>
                            <Trigger Property='IsPressed' Value='True'>
                                <Setter TargetName='Bd' Property='Background' Value='#E2E8F0'/>
                            </Trigger>
                            <Trigger Property='IsEnabled' Value='False'>
                                <Setter TargetName='Bd' Property='Opacity' Value='0.45'/>
                            </Trigger>
                        </ControlTemplate.Triggers>
                    </ControlTemplate>
                </Setter.Value>
            </Setter>
        </Style>

        <Style TargetType='TabItem'>
            <Setter Property='FontSize' Value='12.5'/>
            <Setter Property='FontWeight' Value='SemiBold'/>
            <Setter Property='Padding' Value='13,8'/>
            <Setter Property='Cursor' Value='Hand'/>
        </Style>
    </Window.Resources>
</Window>";

            Window window;
            using (var sr = new StringReader(shellXaml))
            using (var xr = XmlReader.Create(sr))
            {
                window = (Window)XamlReader.Load(xr);
            }

            Rect wa = SystemParameters.WorkArea;
            if (window.Width > wa.Width - 28) window.Width = Math.Max(window.MinWidth, wa.Width - 28);
            if (window.Height > wa.Height - 28) window.Height = Math.Max(window.MinHeight, wa.Height - 28);

            RebuildWindowUi(window, 0, null);
            return window;
        }

        static void RebuildWindowUi(Window window, int selectedTabIndex, string overrideStatusMsg)
        {
            UiText t = T();
            window.Title = t.AppTitle;
            window.FontFamily = new FontFamily(t.FontFamily);

            Func<string, string> E = s => SecurityElement.Escape(s ?? "");

            string contentXaml = @"
<Grid xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
      xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'>
    <Grid.RowDefinitions>
        <RowDefinition Height='Auto'/>
        <RowDefinition Height='*'/>
        <RowDefinition Height='Auto'/>
    </Grid.RowDefinitions>

    <!-- Header Banner (No subtitle, No software version numbers) -->
    <Border Grid.Row='0' Padding='22,14'>
        <Border.Background>
            <LinearGradientBrush StartPoint='0,0' EndPoint='1,1'>
                <GradientStop Color='#0D253F' Offset='0.0'/>
                <GradientStop Color='#124E78' Offset='0.55'/>
                <GradientStop Color='#1B7A9E' Offset='1.0'/>
            </LinearGradientBrush>
        </Border.Background>
        <Grid>
            <Grid.ColumnDefinitions>
                <ColumnDefinition Width='Auto'/>
                <ColumnDefinition Width='*'/>
                <ColumnDefinition Width='Auto'/>
            </Grid.ColumnDefinitions>
            <Grid Width='38' Height='38' Margin='0,0,13,0' VerticalAlignment='Center'>
                <Ellipse Width='38' Height='38' Stroke='#A8E8FF' StrokeThickness='1.3'>
                    <Ellipse.Fill>
                        <RadialGradientBrush Center='0.5,0.84' GradientOrigin='0.5,0.86' RadiusX='0.72' RadiusY='0.72'>
                            <GradientStop Color='#8CF6FF' Offset='0'/>
                            <GradientStop Color='#1A88C9' Offset='0.48'/>
                            <GradientStop Color='#0B4678' Offset='0.8'/>
                            <GradientStop Color='#051D36' Offset='1'/>
                        </RadialGradientBrush>
                    </Ellipse.Fill>
                </Ellipse>
                <Viewbox Width='20' Height='20' HorizontalAlignment='Center' VerticalAlignment='Center'>
                    <Canvas Width='24' Height='24'>
                        <Path Data='M 2,4 C 6,2 9,2.5 11.5,4.2 L 10,11.2 C 7.5,9.5 4.5,9.2 1,11 Z' Fill='#F25022'/>
                        <Path Data='M 13,5 C 16,6.8 19,7 22.5,5.2 L 21,12.2 C 17.5,14 14.5,13.8 11.5,12 Z' Fill='#7FBA00'/>
                        <Path Data='M 1,13 C 4.5,11.2 7.5,11.5 10,13.2 L 8.5,20.2 C 6,18.5 3,18.2 0,20 Z' Fill='#00A4EF'/>
                        <Path Data='M 11.5,14 C 14.5,15.8 17.5,16 21,14.2 L 19.5,21.2 C 16,23 13,22.8 10,21 Z' Fill='#FFB900'/>
                    </Canvas>
                </Viewbox>
                <Ellipse Width='28' Height='14' VerticalAlignment='Top' Margin='0,3,0,0'>
                    <Ellipse.Fill>
                        <LinearGradientBrush StartPoint='0,0' EndPoint='0,1'>
                            <GradientStop Color='#A8FFFFFF' Offset='0'/>
                            <GradientStop Color='#00FFFFFF' Offset='1'/>
                        </LinearGradientBrush>
                    </Ellipse.Fill>
                </Ellipse>
            </Grid>
            <TextBlock Grid.Column='1' Text='" + E(t.AppTitle) + @"' Foreground='#FFFFFF' FontSize='19' FontWeight='Bold' VerticalAlignment='Center' TextTrimming='CharacterEllipsis' Margin='0,0,12,0'/>
            <Border x:Name='GlassBadge' Grid.Column='2' CornerRadius='14' Padding='11,5' VerticalAlignment='Center' Background='#33FFFFFF' BorderBrush='#66FFFFFF' BorderThickness='1' Cursor='Hand' ToolTip='" + E(t.GlassBadgeClickTip) + @"'>
                <StackPanel Orientation='Horizontal'>
                    <Ellipse x:Name='GlassDot' Width='8' Height='8' Fill='#4ADE80' Margin='0,0,7,0' VerticalAlignment='Center'/>
                    <TextBlock x:Name='GlassBadgeText' Text='" + E(t.GlassBadgeChecking) + @"' Foreground='#FFFFFF' FontSize='12' FontWeight='SemiBold'/>
                </StackPanel>
            </Border>
        </Grid>
    </Border>

    <!-- Main TabControl -->
    <TabControl x:Name='MainTabs' Grid.Row='1' Margin='14,10,14,6' Background='Transparent' BorderThickness='0'>

        <!-- TAB 1: Classic Themes & Taskbar Settings -->
        <TabItem Header='" + E((t.Tab1Header ?? "").Trim()) + @"'>
            <Grid Margin='4,10,4,2'>
                <Grid.RowDefinitions>
                    <RowDefinition Height='Auto'/>
                    <RowDefinition Height='*'/>
                </Grid.RowDefinitions>

                <Border Grid.Row='0' Background='#FFFFFF' BorderBrush='#DCE4EE' BorderThickness='1' CornerRadius='10' Padding='12,8' Margin='0,0,0,9'>
                    <StackPanel>
                        <Grid>
                            <Grid.ColumnDefinitions>
                                <ColumnDefinition Width='Auto'/>
                                <ColumnDefinition Width='166'/>
                                <ColumnDefinition Width='Auto'/>
                                <ColumnDefinition Width='146'/>
                                <ColumnDefinition Width='Auto'/>
                                <ColumnDefinition Width='*'/>
                                <ColumnDefinition Width='Auto'/>
                            </Grid.ColumnDefinitions>

                            <TextBlock Grid.Column='0' Text='" + E(t.LblTaskbarStyle) + @"' VerticalAlignment='Center' Foreground='#334155' FontWeight='SemiBold' FontSize='12.3' Margin='0,0,6,0'/>
                            <ComboBox x:Name='CmbBtnStyle' Grid.Column='1' Height='30' VerticalContentAlignment='Center' FontSize='12.2'>
                                <ComboBoxItem Content='" + E(t.StyleIconOnly) + @"' Tag='IconOnly' IsSelected='True'/>
                                <ComboBoxItem Content='" + E(t.StyleCompactText) + @"' Tag='CompactText'/>
                                <ComboBoxItem Content='" + E(t.StyleClassicText) + @"' Tag='ClassicText'/>
                            </ComboBox>

                            <TextBlock Grid.Column='2' Text='" + E(t.LblScale) + @"' VerticalAlignment='Center' Foreground='#334155' FontWeight='SemiBold' FontSize='12.3' Margin='12,0,6,0'/>
                            <ComboBox x:Name='CmbScale' Grid.Column='3' Height='30' VerticalContentAlignment='Center' FontSize='12.2'>
                                <ComboBoxItem Content='" + E(t.ScaleAuto) + @"' Tag='Auto'/>
                                <ComboBoxItem Content='" + E(t.Scale100) + @"' Tag='1.0'/>
                                <ComboBoxItem Content='" + E(t.Scale120) + @"' Tag='1.2' IsSelected='True'/>
                                <ComboBoxItem Content='" + E(t.Scale125) + @"' Tag='1.25'/>
                                <ComboBoxItem Content='" + E(t.Scale150) + @"' Tag='1.5'/>
                            </ComboBox>

                            <CheckBox x:Name='ChkMultiMon' Grid.Column='4' Content='" + E(t.ChkMultiMon) + @"' IsChecked='True' VerticalAlignment='Center' VerticalContentAlignment='Center' FontSize='12' Foreground='#334155' FontWeight='SemiBold' Margin='12,0,8,0' ToolTip='" + E(t.ChkMultiMonTip) + @"'/>

                            <Button x:Name='BtnWin11Top' Grid.Column='6' Height='30' Padding='12,0' ToolTip='" + E(t.BtnRestoreNativeTip) + @"'>
                                <StackPanel Orientation='Horizontal'>
                                    <Canvas Width='14' Height='14' Margin='0,0,6,0' VerticalAlignment='Center'>
                                        <Rectangle Canvas.Left='0' Canvas.Top='0' Width='6' Height='6' Fill='#0078D4'/>
                                        <Rectangle Canvas.Left='7.5' Canvas.Top='0' Width='6' Height='6' Fill='#2899F5'/>
                                        <Rectangle Canvas.Left='0' Canvas.Top='7.5' Width='6' Height='6' Fill='#0066B8'/>
                                        <Rectangle Canvas.Left='7.5' Canvas.Top='7.5' Width='6' Height='6' Fill='#1A86E0'/>
                                    </Canvas>
                                    <TextBlock Text='" + E(t.BtnRestoreNative) + @"' FontSize='12'/>
                                </StackPanel>
                            </Button>
                        </Grid>

                        <Border BorderBrush='#EEF2F6' BorderThickness='0,1,0,0' Margin='0,7,0,0' Padding='0,6,0,0'>
                            <Grid>
                                <Grid.ColumnDefinitions>
                                    <ColumnDefinition Width='Auto'/>
                                    <ColumnDefinition Width='*'/>
                                    <ColumnDefinition Width='46'/>
                                    <ColumnDefinition Width='Auto'/>
                                </Grid.ColumnDefinitions>
                                <TextBlock Grid.Column='0' Text='" + E(t.LblUnifiedGlass) + @"' VerticalAlignment='Center' Foreground='#334155' FontWeight='SemiBold' FontSize='12.1' Margin='0,0,8,0'/>
                                <Slider x:Name='SldGlassTab1' Grid.Column='1' Minimum='0' Maximum='100' Value='65' TickFrequency='5' IsMoveToPointEnabled='True' VerticalAlignment='Center' Margin='0,0,6,0' Cursor='Hand'/>
                                <TextBlock x:Name='TxtGlassPctTab1' Grid.Column='2' Text='65%' VerticalAlignment='Center' HorizontalAlignment='Center' FontWeight='Bold' FontSize='12.3' Foreground='#0F6CBD'/>
                                <StackPanel Grid.Column='3' Orientation='Horizontal' VerticalAlignment='Center' Margin='4,0,0,0'>
                                    <Button x:Name='BtnGlass0Tab1' Content='" + E(t.GlassPresetOff) + @"' Height='24' Padding='8,0' FontSize='11.2' Margin='0,0,5,0'/>
                                    <Button x:Name='BtnGlass65Tab1' Content='" + E(t.GlassPresetClassic) + @"' Height='24' Padding='8,0' FontSize='11.2' Margin='0,0,5,0'/>
                                    <Button x:Name='BtnGlass100Tab1' Content='" + E(t.GlassPresetFull) + @"' Height='24' Padding='8,0' FontSize='11.2'/>
                                </StackPanel>
                            </Grid>
                        </Border>
                    </StackPanel>
                </Border>

                <ScrollViewer Grid.Row='1' VerticalScrollBarVisibility='Auto' Padding='0,0,4,0'>
                    <UniformGrid x:Name='ThemesGrid' Columns='2'/>
                </ScrollViewer>
            </Grid>
        </TabItem>

        <!-- TAB 2: Wallpapers & Aero Glass -->
        <TabItem x:Name='TabWpGlass' Header='" + E(((BundleWallpapers ? t.Tab2HeaderFull : t.Tab2HeaderNoWp) ?? "").Trim()) + @"'>
            <ScrollViewer VerticalScrollBarVisibility='Auto' Padding='0,0,4,0'>
                <StackPanel Margin='4,12,4,4'>
                    <TextBlock x:Name='TxtWpHeader' Text='' Foreground='#334155' FontSize='13.5' FontWeight='Bold' Margin='2,0,0,8'/>
                    <Border x:Name='BdWpCard' Background='#FFFFFF' BorderBrush='#DCE4EE' BorderThickness='1' CornerRadius='12' Padding='14' Margin='0,0,0,16'>
                        <StackPanel>
                            <Grid Margin='0,0,0,10'>
                                <Grid.ColumnDefinitions>
                                    <ColumnDefinition Width='*'/>
                                    <ColumnDefinition Width='Auto'/>
                                </Grid.ColumnDefinitions>
                                <WrapPanel x:Name='WpCatPanel' Grid.Column='0' VerticalAlignment='Center'/>
                                <StackPanel Grid.Column='1' Orientation='Horizontal' VerticalAlignment='Center'>
                                    <Button x:Name='BtnRestoreOrigWp' Content='" + E(t.BtnRestoreOrigWp) + @"' Height='28' Padding='10,0' Margin='6,0,6,0' FontSize='11.8'/>
                                    <Button x:Name='BtnOpenWpDir' Content='" + E(t.BtnOpenWpDir) + @"' Height='28' Padding='10,0' FontSize='11.8'/>
                                </StackPanel>
                            </Grid>

                            <Grid>
                                <Grid.ColumnDefinitions>
                                    <ColumnDefinition Width='252'/>
                                    <ColumnDefinition Width='*'/>
                                </Grid.ColumnDefinitions>

                                <StackPanel Grid.Column='0' Margin='0,0,14,0'>
                                    <Border Width='238' Height='134' CornerRadius='8' Background='#0F172A' BorderBrush='#CBD5E1' BorderThickness='1' ClipToBounds='True' HorizontalAlignment='Left'>
                                        <Image x:Name='ImgPreview' Stretch='UniformToFill'/>
                                    </Border>
                                    <TextBlock x:Name='TxtWpSelectedName' Text='' FontSize='11.8' FontWeight='SemiBold' Foreground='#0F172A' Margin='0,7,0,6' TextTrimming='CharacterEllipsis'/>
                                    <Grid Margin='0,0,0,7'>
                                        <Grid.ColumnDefinitions>
                                            <ColumnDefinition Width='*'/>
                                            <ColumnDefinition Width='8'/>
                                            <ColumnDefinition Width='*'/>
                                        </Grid.ColumnDefinitions>
                                        <Button x:Name='BtnPrevWp' Grid.Column='0' Content='" + E(t.BtnPrevWp) + @"' Height='28' Padding='6,0' FontSize='11.8'/>
                                        <Button x:Name='BtnNextWp' Grid.Column='2' Content='" + E(t.BtnNextWp) + @"' Height='28' Padding='6,0' FontSize='11.8'/>
                                    </Grid>
                                    <Button x:Name='BtnApplyWp' Content='" + E(t.BtnApplyWp) + @"' Height='32' HorizontalAlignment='Stretch'/>
                                    <TextBlock Text='" + E(t.WpDoubleClickHint) + @"' FontSize='10.8' Foreground='#64748B' Margin='0,6,0,0' TextWrapping='Wrap'/>
                                </StackPanel>

                                <Border Grid.Column='1' Background='#F8FAFC' BorderBrush='#E2E8F0' BorderThickness='1' CornerRadius='8' Padding='6'>
                                    <ScrollViewer VerticalScrollBarVisibility='Auto' Height='242'>
                                        <WrapPanel x:Name='WpThumbPanel'/>
                                    </ScrollViewer>
                                </Border>
                            </Grid>
                        </StackPanel>
                    </Border>

                    <TextBlock x:Name='TxtDwmHeader' Text='" + E(BundleWallpapers ? t.DwmHeaderFull : t.DwmHeaderNoWp) + @"' Foreground='#334155' FontSize='13.5' FontWeight='Bold' Margin='2,0,0,8'/>
                    <Border Background='#FFFFFF' BorderBrush='#DCE4EE' BorderThickness='1' CornerRadius='12' Padding='18,14'>
                        <StackPanel>
                            <Grid>
                                <Grid.ColumnDefinitions>
                                    <ColumnDefinition Width='*'/>
                                    <ColumnDefinition Width='Auto'/>
                                    <ColumnDefinition Width='Auto'/>
                                </Grid.ColumnDefinitions>
                                <StackPanel Grid.Column='0' VerticalAlignment='Center'>
                                    <TextBlock x:Name='TxtGlassState' Text='" + E(t.DwmStateChecking) + @"' FontSize='14.5' FontWeight='Bold' Foreground='#0F172A'/>
                                    <TextBlock Text='" + E(t.DwmDesc) + @"' TextWrapping='Wrap' FontSize='11.5' Foreground='#64748B' Margin='0,4,14,0'/>
                                </StackPanel>
                                <Button x:Name='BtnToggleGlass' Grid.Column='1' Content='" + E(t.BtnEnableGlass) + @"' MinWidth='126' Padding='16,0' Height='36' Margin='0,0,10,0'/>
                                <Button x:Name='BtnOpenDwmGui' Grid.Column='2' Content='" + E(t.BtnOpenDwmGui) + @"' Height='36' Padding='14,0'/>
                            </Grid>

                            <Border BorderBrush='#EEF2F6' BorderThickness='0,1,0,0' Margin='0,11,0,0' Padding='0,10,0,0'>
                                <Grid>
                                    <Grid.ColumnDefinitions>
                                        <ColumnDefinition Width='Auto'/>
                                        <ColumnDefinition Width='*'/>
                                        <ColumnDefinition Width='48'/>
                                        <ColumnDefinition Width='Auto'/>
                                    </Grid.ColumnDefinitions>
                                    <TextBlock Grid.Column='0' Text='" + E(t.LblUnifiedGlass) + @"' VerticalAlignment='Center' Foreground='#334155' FontWeight='SemiBold' FontSize='12.3' Margin='0,0,10,0'/>
                                    <Slider x:Name='SldGlassTab2' Grid.Column='1' Minimum='0' Maximum='100' Value='65' TickFrequency='5' IsMoveToPointEnabled='True' VerticalAlignment='Center' Margin='0,0,8,0' Cursor='Hand'/>
                                    <TextBlock x:Name='TxtGlassPctTab2' Grid.Column='2' Text='65%' VerticalAlignment='Center' HorizontalAlignment='Center' FontWeight='Bold' FontSize='12.8' Foreground='#0F6CBD'/>
                                    <StackPanel Grid.Column='3' Orientation='Horizontal' VerticalAlignment='Center' Margin='6,0,0,0'>
                                        <Button x:Name='BtnGlass0Tab2' Content='" + E(t.GlassPresetOff) + @"' Height='26' Padding='10,0' FontSize='11.5' Margin='0,0,6,0'/>
                                        <Button x:Name='BtnGlass65Tab2' Content='" + E(t.GlassPresetClassic) + @"' Height='26' Padding='10,0' FontSize='11.5' Margin='0,0,6,0'/>
                                        <Button x:Name='BtnGlass100Tab2' Content='" + E(t.GlassPresetFull) + @"' Height='26' Padding='10,0' FontSize='11.5'/>
                                    </StackPanel>
                                </Grid>
                            </Border>
                        </StackPanel>
                    </Border>
                </StackPanel>
            </ScrollViewer>
        </TabItem>

        <!-- TAB 3: Streamlined Environment Ready -> Instant Auto-Start & Language -> Optional Plugin Updates -->
        <TabItem Header='" + E((t.Tab3Header ?? "").Trim()) + @"'>
            <ScrollViewer VerticalScrollBarVisibility='Auto' Padding='0,0,4,0'>
                <StackPanel Margin='4,8,4,4'>

                    <!-- 1. Cross-Win10/11 Environment Ready & Manual .NET High-Speed Download -->
                    <TextBlock Text='" + E(t.Sec3Title) + @"' Foreground='#334155' FontSize='13' FontWeight='Bold' Margin='2,0,0,5'/>
                    <Border Background='#FFFFFF' BorderBrush='#DCE4EE' BorderThickness='1' CornerRadius='10' Padding='14,10' Margin='0,0,0,10'>
                        <StackPanel>
                            <UniformGrid Columns='4' Margin='0,0,0,9'>
                                <Border x:Name='BadgeDn10' Background='#F8FAFC' BorderBrush='#E2E8F0' BorderThickness='1' CornerRadius='8' Padding='10,7' Margin='0,0,6,0' Cursor='Hand' ToolTip='" + E(t.DnBadgeClickTip) + @"'>
                                    <StackPanel>
                                        <TextBlock Text='" + E(t.BadgeDn10Title) + @"' FontSize='11' Foreground='#64748B' TextTrimming='CharacterEllipsis'/>
                                        <TextBlock x:Name='TxtEnvDn10' Text='" + E(t.VerChecking) + @"' FontSize='12.3' FontWeight='Bold' Foreground='#0F172A' Margin='0,2,0,0' TextTrimming='CharacterEllipsis'/>
                                    </StackPanel>
                                </Border>
                                <Border x:Name='BadgeDn9' Background='#F8FAFC' BorderBrush='#E2E8F0' BorderThickness='1' CornerRadius='8' Padding='10,7' Margin='3,0,3,0' Cursor='Hand' ToolTip='" + E(t.DnBadgeClickTip) + @"'>
                                    <StackPanel>
                                        <TextBlock Text='" + E(t.BadgeDn9Title) + @"' FontSize='11' Foreground='#64748B' TextTrimming='CharacterEllipsis'/>
                                        <TextBlock x:Name='TxtEnvDn9' Text='" + E(t.VerChecking) + @"' FontSize='12.3' FontWeight='Bold' Foreground='#0F172A' Margin='0,2,0,0' TextTrimming='CharacterEllipsis'/>
                                    </StackPanel>
                                </Border>
                                <Border x:Name='BadgeCore' Background='#F8FAFC' BorderBrush='#E2E8F0' BorderThickness='1' CornerRadius='8' Padding='10,7' Margin='3,0,3,0'>
                                    <StackPanel>
                                        <TextBlock Text='" + E(t.BadgeCoreTitle) + @"' FontSize='11' Foreground='#64748B' TextTrimming='CharacterEllipsis'/>
                                        <TextBlock x:Name='TxtEnvCore' Text='" + E(t.VerChecking) + @"' FontSize='12.3' FontWeight='Bold' Foreground='#0F172A' Margin='0,2,0,0' TextTrimming='CharacterEllipsis'/>
                                    </StackPanel>
                                </Border>
                                <Border x:Name='BadgeSym' Background='#F8FAFC' BorderBrush='#E2E8F0' BorderThickness='1' CornerRadius='8' Padding='10,7' Margin='6,0,0,0'>
                                    <StackPanel>
                                        <TextBlock Text='" + E(t.BadgeSymTitle) + @"' FontSize='11' Foreground='#64748B' TextTrimming='CharacterEllipsis'/>
                                        <TextBlock x:Name='TxtEnvSym' Text='" + E(t.VerChecking) + @"' FontSize='12.3' FontWeight='Bold' Foreground='#0F172A' Margin='0,2,0,0' TextTrimming='CharacterEllipsis'/>
                                    </StackPanel>
                                </Border>
                            </UniformGrid>

                            <Grid>
                                <Grid.ColumnDefinitions>
                                    <ColumnDefinition Width='*'/>
                                    <ColumnDefinition Width='Auto'/>
                                </Grid.ColumnDefinitions>
                                <TextBlock x:Name='TxtOsArchInfo' Grid.Column='0' Text='" + E(t.OsArchDesc) + @"' FontSize='11.2' Foreground='#64748B' VerticalAlignment='Center' TextWrapping='Wrap' Margin='0,0,12,0'/>
                                <StackPanel Grid.Column='1' Orientation='Horizontal'>
                                    <Button x:Name='BtnManualDotNet' Content='" + E(t.BtnManualDotNet) + @"' Height='31' Padding='12,0' Margin='0,0,8,0' ToolTip='" + E(t.DnBadgeClickTip) + @"'/>
                                    <Button x:Name='BtnAutoFixEnv' Content='" + E(t.BtnAutoFixEnv) + @"' Height='31' Padding='15,0'/>
                                </StackPanel>
                            </Grid>

                            <Border x:Name='PanelTab3Progress' Visibility='Collapsed' Background='#F0F7FF' BorderBrush='#BFDBFE' BorderThickness='1' CornerRadius='8' Padding='11,8' Margin='0,9,0,0'>
                                <StackPanel>
                                    <Grid Margin='0,0,0,5'>
                                        <Grid.ColumnDefinitions>
                                            <ColumnDefinition Width='*'/>
                                            <ColumnDefinition Width='Auto'/>
                                        </Grid.ColumnDefinitions>
                                        <TextBlock x:Name='TxtTab3ProgTitle' Text='' FontSize='11.8' FontWeight='SemiBold' Foreground='#0F172A' TextTrimming='CharacterEllipsis' Margin='0,0,10,0'/>
                                        <TextBlock x:Name='TxtTab3ProgPct' Grid.Column='1' Text='' FontSize='11.8' FontWeight='Bold' Foreground='#0F6CBD'/>
                                    </Grid>
                                    <ProgressBar x:Name='PbTab3Progress' Height='7' Minimum='0' Maximum='100' Value='0' Foreground='#0F6CBD' Background='#DCE8F7' BorderThickness='0'/>
                                </StackPanel>
                            </Border>
                        </StackPanel>
                    </Border>

                    <!-- 2. Instant Auto-Start & Unified Language (Apply Immediately on Click/Change) -->
                    <TextBlock Text='" + E(t.Sec1Title) + @"' Foreground='#334155' FontSize='13' FontWeight='Bold' Margin='2,0,0,5'/>
                    <Border Background='#FFFFFF' BorderBrush='#DCE4EE' BorderThickness='1' CornerRadius='10' Padding='14,10' Margin='0,0,0,10'>
                        <StackPanel Grid.IsSharedSizeScope='True'>
                            <Grid Margin='0,0,0,8'>
                                <Grid.ColumnDefinitions>
                                    <ColumnDefinition Width='Auto' MinWidth='96' SharedSizeGroup='Sec1Lbl'/>
                                    <ColumnDefinition Width='*'/>
                                    <ColumnDefinition Width='Auto'/>
                                </Grid.ColumnDefinitions>
                                <TextBlock Text='" + E(t.LblAutoStart) + @"' VerticalAlignment='Center' FontSize='12.3' FontWeight='Bold' Foreground='#1E293B' Margin='0,0,10,0'/>
                                <StackPanel Grid.Column='1' Orientation='Horizontal' VerticalAlignment='Center'>
                                    <CheckBox x:Name='ChkAutoRb' Content='" + E(t.ChkAutoRb) + @"' FontSize='12.2' FontWeight='SemiBold' Margin='0,0,16,0' VerticalContentAlignment='Center' Cursor='Hand'/>
                                    <CheckBox x:Name='ChkAutoOs' Content='" + E(t.ChkAutoOs) + @"' FontSize='12.2' FontWeight='SemiBold' Margin='0,0,16,0' VerticalContentAlignment='Center' Cursor='Hand'/>
                                    <CheckBox x:Name='ChkAutoDwm' Content='" + E(t.ChkAutoDwm) + @"' FontSize='12.2' FontWeight='SemiBold' VerticalContentAlignment='Center' Cursor='Hand'/>
                                </StackPanel>
                                <Button x:Name='BtnAutoOffAll' Grid.Column='2' Content='" + E(t.BtnAutoOffAll) + @"' Height='28' Padding='12,0'/>
                            </Grid>

                            <Separator Background='#E2E8F0' Margin='0,0,0,8'/>

                            <Grid>
                                <Grid.ColumnDefinitions>
                                    <ColumnDefinition Width='Auto' MinWidth='96' SharedSizeGroup='Sec1Lbl'/>
                                    <ColumnDefinition Width='225'/>
                                    <ColumnDefinition Width='*'/>
                                </Grid.ColumnDefinitions>
                                <TextBlock Text='" + E(t.LblLocalLang) + @"' VerticalAlignment='Center' FontSize='12.3' FontWeight='Bold' Foreground='#1E293B' Margin='0,0,10,0'/>
                                <ComboBox x:Name='CmbPluginLang' Grid.Column='1' Height='29' VerticalContentAlignment='Center' FontSize='12.2'/>
                                <TextBlock x:Name='TxtLangState' Grid.Column='2' Text='" + E(t.VerChecking) + @"' VerticalAlignment='Center' FontSize='12' Foreground='#0F5132' Margin='12,0,0,0' TextTrimming='CharacterEllipsis'/>
                            </Grid>
                        </StackPanel>
                    </Border>

                    <!-- 3. Plugin Versions & Optional Online Updater -->
                    <TextBlock Text='" + E(t.Sec2Title) + @"' Foreground='#334155' FontSize='13' FontWeight='Bold' Margin='2,0,0,5'/>
                    <Border Background='#FFFFFF' BorderBrush='#DCE4EE' BorderThickness='1' CornerRadius='10' Padding='14,10'>
                        <StackPanel>
                            <Border Background='#F0FDF4' BorderBrush='#BBF7D0' BorderThickness='1' CornerRadius='7' Padding='10,6' Margin='0,0,0,8'>
                                <TextBlock Text='" + E(t.BundledOfflineBanner) + @"' FontSize='11.4' Foreground='#166534' FontWeight='SemiBold' TextWrapping='Wrap'/>
                            </Border>
                            <Grid Margin='0,0,0,5'>
                                <Grid.ColumnDefinitions>
                                    <ColumnDefinition Width='230'/>
                                    <ColumnDefinition Width='125'/>
                                    <ColumnDefinition Width='135'/>
                                    <ColumnDefinition Width='*'/>
                                </Grid.ColumnDefinitions>
                                <TextBlock Text='" + E(t.ColComponent) + @"' FontSize='11.5' Foreground='#64748B' FontWeight='SemiBold'/>
                                <TextBlock Grid.Column='1' Text='" + E(t.ColInstalledVer) + @"' FontSize='11.5' Foreground='#64748B' FontWeight='SemiBold'/>
                                <TextBlock Grid.Column='2' Text='" + E(t.ColLatestVer) + @"' FontSize='11.5' Foreground='#64748B' FontWeight='SemiBold'/>
                                <TextBlock Grid.Column='3' Text='" + E(t.ColStatusNote) + @"' FontSize='11.5' Foreground='#64748B' FontWeight='SemiBold'/>
                            </Grid>
                            <Separator Background='#E2E8F0' Margin='0,0,0,7'/>

                            <Grid Margin='0,0,0,7'>
                                <Grid.ColumnDefinitions>
                                    <ColumnDefinition Width='230'/>
                                    <ColumnDefinition Width='125'/>
                                    <ColumnDefinition Width='135'/>
                                    <ColumnDefinition Width='*'/>
                                </Grid.ColumnDefinitions>
                                <CheckBox x:Name='ChkUpdRb' Content='" + E(t.ChkUpdRb) + @"' FontSize='12.2' FontWeight='SemiBold' VerticalContentAlignment='Center'/>
                                <TextBlock x:Name='TxtVerRbCur' Grid.Column='1' Text='" + E(t.VerChecking) + @"' FontSize='12.2' Foreground='#0F172A' VerticalAlignment='Center'/>
                                <TextBlock x:Name='TxtVerRbNew' Grid.Column='2' Text='" + E(t.VerUnchecked) + @"' FontSize='12.2' Foreground='#64748B' VerticalAlignment='Center'/>
                                <TextBlock x:Name='TxtVerRbNote' Grid.Column='3' Text='dremin/RetroBar' FontSize='11.5' Foreground='#64748B' VerticalAlignment='Center' TextTrimming='CharacterEllipsis'/>
                            </Grid>

                            <Grid Margin='0,0,0,7'>
                                <Grid.ColumnDefinitions>
                                    <ColumnDefinition Width='230'/>
                                    <ColumnDefinition Width='125'/>
                                    <ColumnDefinition Width='135'/>
                                    <ColumnDefinition Width='*'/>
                                </Grid.ColumnDefinitions>
                                <CheckBox x:Name='ChkUpdOs' Content='" + E(t.ChkUpdOs) + @"' FontSize='12.2' FontWeight='SemiBold' VerticalContentAlignment='Center'/>
                                <TextBlock x:Name='TxtVerOsCur' Grid.Column='1' Text='" + E(t.VerChecking) + @"' FontSize='12.2' Foreground='#0F172A' VerticalAlignment='Center'/>
                                <TextBlock x:Name='TxtVerOsNew' Grid.Column='2' Text='" + E(t.VerUnchecked) + @"' FontSize='12.2' Foreground='#64748B' VerticalAlignment='Center'/>
                                <TextBlock x:Name='TxtVerOsNote' Grid.Column='3' Text='Open-Shell/Open-Shell-Menu' FontSize='11.5' Foreground='#64748B' VerticalAlignment='Center' TextTrimming='CharacterEllipsis'/>
                            </Grid>

                            <Grid Margin='0,0,0,9'>
                                <Grid.ColumnDefinitions>
                                    <ColumnDefinition Width='230'/>
                                    <ColumnDefinition Width='125'/>
                                    <ColumnDefinition Width='135'/>
                                    <ColumnDefinition Width='*'/>
                                </Grid.ColumnDefinitions>
                                <CheckBox x:Name='ChkUpdDwm' Content='" + E(t.ChkUpdDwm) + @"' FontSize='12.2' FontWeight='SemiBold' VerticalContentAlignment='Center'/>
                                <TextBlock x:Name='TxtVerDwmCur' Grid.Column='1' Text='" + E(t.VerChecking) + @"' FontSize='12.2' Foreground='#0F172A' VerticalAlignment='Center'/>
                                <TextBlock x:Name='TxtVerDwmNew' Grid.Column='2' Text='" + E(t.VerUnchecked) + @"' FontSize='12.2' Foreground='#64748B' VerticalAlignment='Center'/>
                                <TextBlock x:Name='TxtVerDwmNote' Grid.Column='3' Text='Maplespe/DWMBlurGlass' FontSize='11.5' Foreground='#64748B' VerticalAlignment='Center' TextTrimming='CharacterEllipsis'/>
                            </Grid>

                            <StackPanel Orientation='Horizontal'>
                                <Button x:Name='BtnCheckUpdates' Content='" + E(t.BtnCheckUpdates) + @"' Height='30' Padding='14,0' Margin='0,0,10,0'/>
                                <Button x:Name='BtnRunUpdates' Content='" + E(t.BtnRunUpdates) + @"' Height='30' Padding='15,0'/>
                            </StackPanel>
                        </StackPanel>
                    </Border>

                </StackPanel>
            </ScrollViewer>
        </TabItem>

        <!-- TAB 4: About Project, Open-Source Plugin Origins & App Self-Updater -->
        <TabItem Header='" + E((t.Tab4Header ?? "").Trim()) + @"'>
            <ScrollViewer VerticalScrollBarVisibility='Auto' Padding='0,0,4,0'>
                <StackPanel Margin='4,10,4,6'>

                    <!-- 1. Project GitHub Releases & App Auto-Updater -->
                    <TextBlock Text='" + E(t.AboutProjSecTitle) + @"' Foreground='#334155' FontSize='13' FontWeight='Bold' Margin='2,0,0,6'/>
                    <Border Background='#FFFFFF' BorderBrush='#DCE4EE' BorderThickness='1' CornerRadius='10' Padding='16,13' Margin='0,0,0,12'>
                        <StackPanel>
                            <TextBlock Text='" + E(t.AppTitle) + @"' FontSize='15' FontWeight='Bold' Foreground='#0F172A'/>
                            <TextBlock Text='" + E(string.Format(t.AboutMetaFmt, BundleWallpapers ? t.AboutEditionFull : t.AboutEditionLite)) + @"' FontSize='12' FontWeight='SemiBold' Foreground='#0F6CBD' Margin='0,3,0,5'/>
                            <TextBlock Text='" + E(t.AboutProjDesc) + @"' FontSize='12' Foreground='#475569' TextWrapping='Wrap' Margin='0,0,0,8'/>

                            <Border Background='#F8FAFC' BorderBrush='#E2E8F0' BorderThickness='1' CornerRadius='8' Padding='11,8' Margin='0,0,0,10'>
                                <StackPanel>
                                    <StackPanel Orientation='Horizontal' Margin='0,0,0,4'>
                                        <TextBlock Text='" + E(t.AboutLblReleases) + @"' FontSize='12' FontWeight='SemiBold' Foreground='#334155' Margin='0,0,6,0'/>
                                        <TextBlock Text='" + E(ProjectReleasesUrl) + @"' FontSize='12' Foreground='#0F6CBD' FontWeight='SemiBold' TextTrimming='CharacterEllipsis'/>
                                    </StackPanel>
                                    <TextBlock x:Name='TxtSelfUpdateState' Text='" + E(t.AboutSelfStateIdle) + @"' FontSize='12' Foreground='#334155' TextWrapping='Wrap'/>
                                </StackPanel>
                            </Border>

                            <StackPanel Orientation='Horizontal'>
                                <Button x:Name='BtnOpenProjRepo' Content='" + E(t.BtnOpenProjRepo) + @"' Height='31' Padding='13,0' Margin='0,0,8,0' ToolTip='" + E(ProjectRepoUrl) + @"'/>
                                <Button x:Name='BtnOpenProjReleases' Content='" + E(t.BtnOpenProjReleases) + @"' Height='31' Padding='13,0' Margin='0,0,8,0' ToolTip='" + E(ProjectReleasesUrl) + @"'/>
                                <Button x:Name='BtnSmartSelfUpdate' Content='" + E(t.BtnCheckSelfUpdate) + @"' Height='31' Padding='16,0'/>
                            </StackPanel>

                            <Border x:Name='PanelTab4Progress' Visibility='Collapsed' Background='#F0F7FF' BorderBrush='#BFDBFE' BorderThickness='1' CornerRadius='8' Padding='11,8' Margin='0,9,0,0'>
                                <StackPanel>
                                    <Grid Margin='0,0,0,5'>
                                        <Grid.ColumnDefinitions>
                                            <ColumnDefinition Width='*'/>
                                            <ColumnDefinition Width='Auto'/>
                                        </Grid.ColumnDefinitions>
                                        <TextBlock x:Name='TxtTab4ProgTitle' Text='' FontSize='11.8' FontWeight='SemiBold' Foreground='#0F172A' TextTrimming='CharacterEllipsis' Margin='0,0,10,0'/>
                                        <TextBlock x:Name='TxtTab4ProgPct' Grid.Column='1' Text='' FontSize='11.8' FontWeight='Bold' Foreground='#0F6CBD'/>
                                    </Grid>
                                    <ProgressBar x:Name='PbTab4Progress' Height='7' Minimum='0' Maximum='100' Value='0' Foreground='#0F6CBD' Background='#DCE8F7' BorderThickness='0'/>
                                </StackPanel>
                            </Border>
                        </StackPanel>
                    </Border>

                    <!-- 2. Three Bundled Open-Source Plugins: Origin, License & GitHub Repositories -->
                    <TextBlock Text='" + E(t.AboutPluginsSecTitle) + @"' Foreground='#334155' FontSize='13' FontWeight='Bold' Margin='2,0,0,6'/>
                    <Border Background='#FFFFFF' BorderBrush='#DCE4EE' BorderThickness='1' CornerRadius='10' Padding='16,12'>
                        <StackPanel>
                            <!-- Plugin 1: RetroBar -->
                            <Grid Margin='0,0,0,9'>
                                <Grid.ColumnDefinitions>
                                    <ColumnDefinition Width='*'/>
                                    <ColumnDefinition Width='Auto'/>
                                </Grid.ColumnDefinitions>
                                <StackPanel Grid.Column='0' Margin='0,0,12,0'>
                                    <StackPanel Orientation='Horizontal'>
                                        <TextBlock Text='RetroBar' FontSize='13.5' FontWeight='Bold' Foreground='#0F172A' Margin='0,0,10,0'/>
                                        <TextBlock Text='" + E(t.AboutRbMeta) + @"' FontSize='11.5' Foreground='#0F6CBD' FontWeight='SemiBold' VerticalAlignment='Center'/>
                                    </StackPanel>
                                    <TextBlock Text='" + E(t.AboutRbDesc) + @"' FontSize='11.8' Foreground='#475569' TextWrapping='Wrap' Margin='0,2,0,2'/>
                                    <TextBlock Text='" + E(RetroBarRepoUrl) + @"' FontSize='11.2' Foreground='#64748B'/>
                                </StackPanel>
                                <Button x:Name='BtnVisitRb' Grid.Column='1' Content='" + E(t.BtnVisitRepo) + @"' Height='30' Padding='13,0' VerticalAlignment='Center' ToolTip='" + E(RetroBarRepoUrl) + @"'/>
                            </Grid>

                            <Separator Background='#E2E8F0' Margin='0,0,0,9'/>

                            <!-- Plugin 2: Open-Shell -->
                            <Grid Margin='0,0,0,9'>
                                <Grid.ColumnDefinitions>
                                    <ColumnDefinition Width='*'/>
                                    <ColumnDefinition Width='Auto'/>
                                </Grid.ColumnDefinitions>
                                <StackPanel Grid.Column='0' Margin='0,0,12,0'>
                                    <StackPanel Orientation='Horizontal'>
                                        <TextBlock Text='Open-Shell (Open-Shell-Menu)' FontSize='13.5' FontWeight='Bold' Foreground='#0F172A' Margin='0,0,10,0'/>
                                        <TextBlock Text='" + E(t.AboutOsMeta) + @"' FontSize='11.5' Foreground='#0F6CBD' FontWeight='SemiBold' VerticalAlignment='Center'/>
                                    </StackPanel>
                                    <TextBlock Text='" + E(t.AboutOsDesc) + @"' FontSize='11.8' Foreground='#475569' TextWrapping='Wrap' Margin='0,2,0,2'/>
                                    <TextBlock Text='" + E(OpenShellRepoUrl) + @"' FontSize='11.2' Foreground='#64748B'/>
                                </StackPanel>
                                <Button x:Name='BtnVisitOs' Grid.Column='1' Content='" + E(t.BtnVisitRepo) + @"' Height='30' Padding='13,0' VerticalAlignment='Center' ToolTip='" + E(OpenShellRepoUrl) + @"'/>
                            </Grid>

                            <Separator Background='#E2E8F0' Margin='0,0,0,9'/>

                            <!-- Plugin 3: DWMBlurGlass -->
                            <Grid Margin='0,0,0,10'>
                                <Grid.ColumnDefinitions>
                                    <ColumnDefinition Width='*'/>
                                    <ColumnDefinition Width='Auto'/>
                                </Grid.ColumnDefinitions>
                                <StackPanel Grid.Column='0' Margin='0,0,12,0'>
                                    <StackPanel Orientation='Horizontal'>
                                        <TextBlock Text='DWMBlurGlass' FontSize='13.5' FontWeight='Bold' Foreground='#0F172A' Margin='0,0,10,0'/>
                                        <TextBlock Text='" + E(t.AboutDwmMeta) + @"' FontSize='11.5' Foreground='#0F6CBD' FontWeight='SemiBold' VerticalAlignment='Center'/>
                                    </StackPanel>
                                    <TextBlock Text='" + E(t.AboutDwmDesc) + @"' FontSize='11.8' Foreground='#475569' TextWrapping='Wrap' Margin='0,2,0,2'/>
                                    <TextBlock Text='" + E(DwmBlurGlassRepoUrl) + @"' FontSize='11.2' Foreground='#64748B'/>
                                </StackPanel>
                                <Button x:Name='BtnVisitDwm' Grid.Column='1' Content='" + E(t.BtnVisitRepo) + @"' Height='30' Padding='13,0' VerticalAlignment='Center' ToolTip='" + E(DwmBlurGlassRepoUrl) + @"'/>
                            </Grid>

                            <Border Background='#F8FAFC' BorderBrush='#E2E8F0' BorderThickness='1' CornerRadius='7' Padding='10,7'>
                                <StackPanel>
                                    <TextBlock Text='" + E(t.AboutLicenseNote) + @"' FontSize='11.1' Foreground='#64748B' TextWrapping='Wrap'/>
                                    <TextBlock Text='" + E(t.AboutWallpaperNote) + @"' FontSize='11.1' Foreground='#64748B' TextWrapping='Wrap' Margin='0,4,0,0'/>
                                </StackPanel>
                            </Border>
                        </StackPanel>
                    </Border>

                </StackPanel>
            </ScrollViewer>
        </TabItem>
    </TabControl>

    <!-- Footer (No software version numbers displayed; Author KKpoler preserved) -->
    <Border Grid.Row='2' Background='#E2E8F0' BorderBrush='#CBD5E1' BorderThickness='0,1,0,0' Padding='18,9'>
        <Grid>
            <Grid.ColumnDefinitions>
                <ColumnDefinition Width='*'/>
                <ColumnDefinition Width='Auto'/>
            </Grid.ColumnDefinitions>
            <TextBlock x:Name='TxtStatus' Text='" + E(overrideStatusMsg ?? t.StatusReady) + @"' Foreground='#0F5132' FontSize='12' VerticalAlignment='Center' TextTrimming='CharacterEllipsis' Margin='0,0,14,0'/>
            <TextBlock Text='" + E(t.AuthorCredit) + @"' Foreground='#334155' FontSize='12' FontWeight='SemiBold' VerticalAlignment='Center' Grid.Column='1'/>
        </Grid>
    </Border>
</Grid>";

            Grid rootGrid;
            using (var sr = new StringReader(contentXaml))
            using (var xr = XmlReader.Create(sr))
            {
                rootGrid = (Grid)XamlReader.Load(xr);
            }
            window.Content = rootGrid;

            var styleAction    = (Style)window.FindResource("ActionBtn");
            var styleSecondary = (Style)window.FindResource("SecondaryBtn");
            var cardStyle      = (Style)window.FindResource("ThemeCardBtn");

            var mainTabs        = (TabControl)rootGrid.FindName("MainTabs");
            if (mainTabs != null && selectedTabIndex >= 0 && selectedTabIndex < mainTabs.Items.Count)
                mainTabs.SelectedIndex = selectedTabIndex;

            var txtStatus       = (TextBlock)rootGrid.FindName("TxtStatus");
            var glassBadge      = (Border)rootGrid.FindName("GlassBadge");
            var glassDot        = (Ellipse)rootGrid.FindName("GlassDot");
            var glassBadgeText  = (TextBlock)rootGrid.FindName("GlassBadgeText");
            var txtGlassState   = (TextBlock)rootGrid.FindName("TxtGlassState");
            var btnToggleGlass  = (Button)rootGrid.FindName("BtnToggleGlass");
            var btnOpenDwmGui   = (Button)rootGrid.FindName("BtnOpenDwmGui");

            var cmbBtnStyle     = (ComboBox)rootGrid.FindName("CmbBtnStyle");
            var cmbScale        = (ComboBox)rootGrid.FindName("CmbScale");
            var chkMultiMon     = (CheckBox)rootGrid.FindName("ChkMultiMon");
            var btnWin11Top     = (Button)rootGrid.FindName("BtnWin11Top");
            var themesGrid      = (System.Windows.Controls.Primitives.UniformGrid)rootGrid.FindName("ThemesGrid");

            var wpCatPanel        = (WrapPanel)rootGrid.FindName("WpCatPanel");
            var wpThumbPanel      = (WrapPanel)rootGrid.FindName("WpThumbPanel");
            var txtWpSelectedName = (TextBlock)rootGrid.FindName("TxtWpSelectedName");
            var imgPreview        = (Image)rootGrid.FindName("ImgPreview");
            var btnPrevWp         = (Button)rootGrid.FindName("BtnPrevWp");
            var btnNextWp         = (Button)rootGrid.FindName("BtnNextWp");
            var btnApplyWp        = (Button)rootGrid.FindName("BtnApplyWp");
            var btnRestoreOrigWp  = (Button)rootGrid.FindName("BtnRestoreOrigWp");
            var btnOpenWpDir      = (Button)rootGrid.FindName("BtnOpenWpDir");

            var chkAutoRb       = (CheckBox)rootGrid.FindName("ChkAutoRb");
            var chkAutoOs       = (CheckBox)rootGrid.FindName("ChkAutoOs");
            var chkAutoDwm      = (CheckBox)rootGrid.FindName("ChkAutoDwm");
            var btnAutoOffAll   = (Button)rootGrid.FindName("BtnAutoOffAll");

            var cmbPluginLang   = (ComboBox)rootGrid.FindName("CmbPluginLang");
            var txtLangState    = (TextBlock)rootGrid.FindName("TxtLangState");

            var chkUpdRb        = (CheckBox)rootGrid.FindName("ChkUpdRb");
            var chkUpdOs        = (CheckBox)rootGrid.FindName("ChkUpdOs");
            var chkUpdDwm       = (CheckBox)rootGrid.FindName("ChkUpdDwm");
            var txtVerRbCur     = (TextBlock)rootGrid.FindName("TxtVerRbCur");
            var txtVerOsCur     = (TextBlock)rootGrid.FindName("TxtVerOsCur");
            var txtVerDwmCur    = (TextBlock)rootGrid.FindName("TxtVerDwmCur");
            var txtVerRbNew     = (TextBlock)rootGrid.FindName("TxtVerRbNew");
            var txtVerOsNew     = (TextBlock)rootGrid.FindName("TxtVerOsNew");
            var txtVerDwmNew    = (TextBlock)rootGrid.FindName("TxtVerDwmNew");
            var txtVerRbNote    = (TextBlock)rootGrid.FindName("TxtVerRbNote");
            var txtVerOsNote    = (TextBlock)rootGrid.FindName("TxtVerOsNote");
            var txtVerDwmNote   = (TextBlock)rootGrid.FindName("TxtVerDwmNote");
            var btnCheckUpdates = (Button)rootGrid.FindName("BtnCheckUpdates");
            var btnRunUpdates   = (Button)rootGrid.FindName("BtnRunUpdates");
            var panelTab3Prog   = (Border)rootGrid.FindName("PanelTab3Progress");
            var txtTab3Prog     = (TextBlock)rootGrid.FindName("TxtTab3ProgTitle");
            var txtTab3ProgPct  = (TextBlock)rootGrid.FindName("TxtTab3ProgPct");
            var pbTab3Prog      = (ProgressBar)rootGrid.FindName("PbTab3Progress");

            Action<int, string> updateTab3Progress = (pct, msg) =>
            {
                if (panelTab3Prog == null) return;
                panelTab3Prog.Visibility = Visibility.Visible;
                if (txtTab3Prog != null) txtTab3Prog.Text = msg ?? "";
                if (pbTab3Prog != null)
                {
                    if (pct >= 0 && pct <= 100)
                    {
                        pbTab3Prog.IsIndeterminate = false;
                        pbTab3Prog.Value = pct;
                        if (txtTab3ProgPct != null) txtTab3ProgPct.Text = pct + "%";
                    }
                    else
                    {
                        pbTab3Prog.IsIndeterminate = true;
                        if (txtTab3ProgPct != null) txtTab3ProgPct.Text = "...";
                    }
                }
            };

            Action hideTab3Progress = () =>
            {
                if (panelTab3Prog == null) return;
                if (pbTab3Prog != null)
                {
                    pbTab3Prog.IsIndeterminate = false;
                    pbTab3Prog.Value = 0;
                }
                panelTab3Prog.Visibility = Visibility.Collapsed;
            };

            var badgeDn10       = (Border)rootGrid.FindName("BadgeDn10");
            var badgeDn9        = (Border)rootGrid.FindName("BadgeDn9");
            var badgeCore       = (Border)rootGrid.FindName("BadgeCore");
            var badgeSym        = (Border)rootGrid.FindName("BadgeSym");
            var txtEnvDn10      = (TextBlock)rootGrid.FindName("TxtEnvDn10");
            var txtEnvDn9       = (TextBlock)rootGrid.FindName("TxtEnvDn9");
            var txtEnvCore      = (TextBlock)rootGrid.FindName("TxtEnvCore");
            var txtEnvSym       = (TextBlock)rootGrid.FindName("TxtEnvSym");
            var btnManualDotNet = (Button)rootGrid.FindName("BtnManualDotNet");
            var btnAutoFixEnv   = (Button)rootGrid.FindName("BtnAutoFixEnv");

            // Assign button styles programmatically from Window.Resources
            btnWin11Top.Style      = styleSecondary;
            btnPrevWp.Style        = styleSecondary;
            btnNextWp.Style        = styleSecondary;
            btnApplyWp.Style       = styleAction;
            btnRestoreOrigWp.Style = styleSecondary;
            btnOpenWpDir.Style     = styleSecondary;
            btnToggleGlass.Style   = styleAction;
            btnOpenDwmGui.Style    = styleSecondary;
            btnAutoOffAll.Style    = styleSecondary;
            btnCheckUpdates.Style  = styleSecondary;
            btnRunUpdates.Style    = styleAction;
            btnManualDotNet.Style  = styleSecondary;
            btnAutoFixEnv.Style    = styleAction;

            var txtSelfUpdateState  = (TextBlock)rootGrid.FindName("TxtSelfUpdateState");
            var btnOpenProjRepo     = (Button)rootGrid.FindName("BtnOpenProjRepo");
            var btnOpenProjReleases = (Button)rootGrid.FindName("BtnOpenProjReleases");
            var btnSmartSelfUpdate  = (Button)rootGrid.FindName("BtnSmartSelfUpdate");
            var panelTab4Prog       = (Border)rootGrid.FindName("PanelTab4Progress");
            var txtTab4Prog         = (TextBlock)rootGrid.FindName("TxtTab4ProgTitle");
            var txtTab4ProgPct      = (TextBlock)rootGrid.FindName("TxtTab4ProgPct");
            var pbTab4Prog          = (ProgressBar)rootGrid.FindName("PbTab4Progress");
            var btnVisitRb          = (Button)rootGrid.FindName("BtnVisitRb");
            var btnVisitOs          = (Button)rootGrid.FindName("BtnVisitOs");
            var btnVisitDwm         = (Button)rootGrid.FindName("BtnVisitDwm");

            var sldGlassTab1        = (Slider)rootGrid.FindName("SldGlassTab1");
            var sldGlassTab2        = (Slider)rootGrid.FindName("SldGlassTab2");
            var txtGlassPctTab1     = (TextBlock)rootGrid.FindName("TxtGlassPctTab1");
            var txtGlassPctTab2     = (TextBlock)rootGrid.FindName("TxtGlassPctTab2");
            var btnGlass0Tab1       = (Button)rootGrid.FindName("BtnGlass0Tab1");
            var btnGlass65Tab1      = (Button)rootGrid.FindName("BtnGlass65Tab1");
            var btnGlass100Tab1     = (Button)rootGrid.FindName("BtnGlass100Tab1");
            var btnGlass0Tab2       = (Button)rootGrid.FindName("BtnGlass0Tab2");
            var btnGlass65Tab2      = (Button)rootGrid.FindName("BtnGlass65Tab2");
            var btnGlass100Tab2     = (Button)rootGrid.FindName("BtnGlass100Tab2");

            foreach (var gb in new[] { btnGlass0Tab1, btnGlass65Tab1, btnGlass100Tab1, btnGlass0Tab2, btnGlass65Tab2, btnGlass100Tab2 })
            {
                if (gb != null) gb.Style = styleSecondary;
            }

            btnOpenProjRepo.Style     = styleSecondary;
            btnOpenProjReleases.Style = styleSecondary;
            btnSmartSelfUpdate.Style  = styleSecondary;
            btnVisitRb.Style          = styleSecondary;
            btnVisitOs.Style          = styleSecondary;
            btnVisitDwm.Style         = styleSecondary;

            var bc = new BrushConverter();
            Func<string, Brush> br = hex => (Brush)bc.ConvertFromString(hex);

            // Populate language ComboBox (Auto + 10 selected common languages)
            string osShortName = L10n.GetLanguageNativeShortName(L10n.GetOsCulture().Name);
            cmbPluginLang.Items.Add(new ComboBoxItem
            {
                Content = string.Format(t.LangAutoOptionFmt, osShortName),
                Tag = "Auto"
            });
            foreach (var opt in L10n.SupportedLanguages)
            {
                cmbPluginLang.Items.Add(new ComboBoxItem
                {
                    Content = opt.NativeLabel,
                    Tag = opt.Code
                });
            }

            var presetList = GetPresetList(t);

            bool suppressLiveTaskbarReload = true;

            string initBtnStyle = GetSavedButtonStyle();
            foreach (ComboBoxItem ci in cmbBtnStyle.Items)
            {
                if (ci.Tag != null && ci.Tag.ToString() == initBtnStyle) { ci.IsSelected = true; break; }
            }

            string initScaleTag = GetSavedScaleTag();
            foreach (ComboBoxItem ci in cmbScale.Items)
            {
                if (ci.Tag != null && string.Equals(ci.Tag.ToString(), initScaleTag, StringComparison.OrdinalIgnoreCase))
                { ci.IsSelected = true; break; }
            }

            chkMultiMon.IsChecked = GetSavedMultiMon();

            string initLangPref = GetSavedLangPref();
            bool matchedLangItem = false;
            foreach (ComboBoxItem ci in cmbPluginLang.Items)
            {
                if (ci.Tag != null && string.Equals(ci.Tag.ToString(), initLangPref, StringComparison.OrdinalIgnoreCase))
                {
                    ci.IsSelected = true;
                    matchedLangItem = true;
                    break;
                }
            }
            if (!matchedLangItem && cmbPluginLang.Items.Count > 0)
                cmbPluginLang.SelectedIndex = 0;

            Func<string> getSelectedBtnStyle = () =>
            {
                var item = cmbBtnStyle.SelectedItem as ComboBoxItem;
                return (item != null && item.Tag != null) ? item.Tag.ToString() : "IconOnly";
            };

            Func<string> getSelectedScaleTag = () =>
            {
                var item = cmbScale.SelectedItem as ComboBoxItem;
                return (item != null && item.Tag != null) ? item.Tag.ToString() : "1.2";
            };

            Action liveUpdateRunningTaskbar = () =>
            {
                string st = getSelectedBtnStyle();
                string scTag = getSelectedScaleTag();
                bool mm = chkMultiMon.IsChecked == true;
                SaveButtonStyle(st);
                SaveScaleTag(scTag);
                SaveMultiMon(mm);

                if (suppressLiveTaskbarReload) return;

                string lastKey = GetSavedLastPresetKey();
                ThemePreset activeCfg = presetList.FirstOrDefault(x => x.Key == lastKey) ?? presetList[0];
                double sc = ParseScaleTag(scTag);

                if (Process.GetProcessesByName("RetroBar").Length > 0)
                {
                    txtStatus.Text = ApplyPreset(activeCfg, sc, st, mm, false);
                }
                else
                {
                    WriteRetroBarSettings(activeCfg, sc, st, mm);
                    string styleName = st == "IconOnly" ? t.StyleShortIconOnly : (st == "CompactText" ? t.StyleShortCompact : t.StyleShortClassic);
                    txtStatus.Text = string.Format(t.StatusSavedTaskbarFmt, styleName, (int)Math.Round(sc * 100));
                }
            };

            cmbBtnStyle.SelectionChanged += (s, e) => liveUpdateRunningTaskbar();
            cmbScale.SelectionChanged += (s, e) => liveUpdateRunningTaskbar();
            chkMultiMon.Click += (s, e) => liveUpdateRunningTaskbar();

            suppressLiveTaskbarReload = false;

            // Populate 15 Classic Theme Cards with active-theme highlight & green badge
            var themeCardBtns = new Dictionary<string, Button>(StringComparer.OrdinalIgnoreCase);
            var themeActiveBadges = new Dictionary<string, Border>(StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < presetList.Count; i++)
            {
                var p = presetList[i];
                string subFormatted = FormatCardSubtitle(p.Subtitle);
                var btn = new Button
                {
                    Style = cardStyle,
                    Tag = p,
                    ToolTip = p.DisplayName + "\n" + subFormatted,
                    Margin = (i % 2 == 0) ? new Thickness(0, 0, 5, 8) : new Thickness(5, 0, 0, 8)
                };

                var g = new Grid();
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(42) });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                var iconEl = BuildOsIcon(p.IconKind);
                Grid.SetColumn(iconEl, 0);
                g.Children.Add(iconEl);

                var sp = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
                sp.Children.Add(new TextBlock
                {
                    Text = p.DisplayName,
                    FontWeight = FontWeights.Bold,
                    FontSize = 12.8,
                    Foreground = br("#0F172A"),
                    TextTrimming = TextTrimming.CharacterEllipsis
                });
                sp.Children.Add(new TextBlock
                {
                    Text = subFormatted,
                    FontSize = 11,
                    Foreground = br("#64748B"),
                    Margin = new Thickness(0, 2, 0, 0),
                    TextTrimming = TextTrimming.CharacterEllipsis
                });
                Grid.SetColumn(sp, 1);
                g.Children.Add(sp);

                var activeBadge = new Border
                {
                    Background = br("#DCFCE7"),
                    BorderBrush = br("#86EFAC"),
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(9),
                    Padding = new Thickness(7, 2, 7, 2),
                    Margin = new Thickness(6, 0, 0, 0),
                    VerticalAlignment = VerticalAlignment.Center,
                    Visibility = Visibility.Collapsed,
                    Child = new TextBlock
                    {
                        Text = t.BadgeActiveTheme,
                        FontSize = 10.5,
                        FontWeight = FontWeights.Bold,
                        Foreground = br("#15803D")
                    }
                };
                Grid.SetColumn(activeBadge, 2);
                g.Children.Add(activeBadge);

                btn.Content = g;
                themesGrid.Children.Add(btn);
                themeCardBtns[p.Key] = btn;
                themeActiveBadges[p.Key] = activeBadge;
            }

            Action<string> updateActiveThemeCard = activeKey =>
            {
                foreach (var kv in themeCardBtns)
                {
                    bool isAct = !string.IsNullOrEmpty(activeKey) && string.Equals(kv.Key, activeKey, StringComparison.OrdinalIgnoreCase);
                    kv.Value.Background = isAct ? br("#EFF6FF") : br("#FFFFFF");
                    kv.Value.BorderBrush = isAct ? br("#2563EB") : br("#DCE4EE");
                    kv.Value.BorderThickness = isAct ? new Thickness(1.6) : new Thickness(1);
                    Border bdg;
                    if (themeActiveBadges.TryGetValue(kv.Key, out bdg))
                        bdg.Visibility = isAct ? Visibility.Visible : Visibility.Collapsed;
                }
            };
            if (Process.GetProcessesByName("RetroBar").Length > 0)
                updateActiveThemeCard(GetSavedLastPresetKey());

            Action refreshAllStates = null;

            // Restore Native Windows 10/11 Desktop (cleanly restores all 3 ends: Taskbar + Start Menu + Window Titlebars)
            btnWin11Top.Click += (s, e) =>
            {
                GracefulStopRetroBar(true);
                if (File.Exists(OpenShellExe))
                {
                    try
                    {
                        var p = Process.Start(new ProcessStartInfo { FileName = OpenShellExe, Arguments = "-exit", UseShellExecute = true });
                        if (p != null) p.WaitForExit(2000);
                    }
                    catch { }
                }
                foreach (var p in Process.GetProcessesByName("StartMenu")) { try { p.Kill(); } catch { } }
                EnsureNativeWindowsTaskbarVisible();
                updateActiveThemeCard(null);
                string ts = DateTime.Now.ToString("HH:mm:ss");
                string doneMsg;
                if (BundleWallpapers)
                {
                    RestoreNativeSystemWallpaper();
                    doneMsg = string.Format(t.StatusRestoredNativeFullFmt, ts);
                }
                else
                {
                    doneMsg = string.Format(t.StatusRestoredNativeNoWpFmt, ts);
                }

                if (IsDwmGlassRunning())
                {
                    RunSelfElevatedAsync(window, txtStatus, refreshAllStates, t.StatusDwmTurningOff, "--dwm-off", ok =>
                    {
                        Thread.Sleep(180);
                        if (refreshAllStates != null) refreshAllStates();
                        txtStatus.Text = doneMsg;
                    });
                }
                else
                {
                    if (refreshAllStates != null) refreshAllStates();
                    txtStatus.Text = doneMsg;
                }
            };

            Action<Border, TextBlock, bool, string> setEnvBadge = (bd, tb, ok, label) =>
            {
                tb.Text = label;
                tb.ToolTip = label;
                tb.Foreground = ok ? br("#15803D") : br("#D97706");
                bd.Background = ok ? br("#F0FDF4") : br("#FFFBEB");
                bd.BorderBrush = ok ? br("#BBF7D0") : br("#FDE68A");
            };

            refreshAllStates = () =>
            {
                int curGlassPct = GetSavedGlassStrength();
                bool isOn = IsDwmGlassRunning() && curGlassPct > 0;
                glassBadgeText.Text = isOn ? (t.GlassBadgeOn + " (" + curGlassPct + "%)") : t.GlassBadgeOff;
                glassDot.Fill = isOn ? Brushes.LimeGreen : Brushes.LightGray;
                txtGlassState.Text = isOn ? (t.DwmStateOn + " (" + curGlassPct + "%)") : t.DwmStateOff;
                btnToggleGlass.Content = isOn ? t.BtnDisableGlass : t.BtnEnableGlass;
                btnToggleGlass.Background = isOn ? br("#DC2626") : br("#0F6CBD");

                chkAutoRb.IsChecked = IsRetroBarAutoStart();
                chkAutoOs.IsChecked = IsOpenShellAutoStart();
                chkAutoDwm.IsChecked = IsDwmAutoStart();

                string curPref = GetSavedLangPref();
                string targetLabel;
                bool anyFb;
                bool langSynced = IsPluginLocalizationActive(curPref, out targetLabel, out anyFb);
                if (langSynced)
                {
                    txtLangState.Text = string.Format(anyFb ? t.LangStateFallbackFmt : t.LangStateReadyFmt, targetLabel);
                    txtLangState.Foreground = br("#15803D");
                }
                else
                {
                    txtLangState.Text = string.Format(t.LangStatePendingFmt, targetLabel);
                    txtLangState.Foreground = br("#D97706");
                }
                txtLangState.ToolTip = txtLangState.Text;

                txtVerRbCur.Text = GetCleanExeVersion(RetroBarExe, t);
                txtVerOsCur.Text = GetCleanExeVersion(OpenShellExe, t);
                txtVerDwmCur.Text = GetCleanExeVersion(DwmGuiExe, t);

                if (txtVerRbCur.Text == t.VerNotInstalled)
                {
                    txtVerRbNote.Text = t.NoteNotInstalled;
                    txtVerRbNote.Foreground = br("#0F766E");
                    txtVerRbNote.ToolTip = t.NoteNotInstalled;
                }
                if (txtVerOsCur.Text == t.VerNotInstalled)
                {
                    txtVerOsNote.Text = t.NoteNotInstalled;
                    txtVerOsNote.Foreground = br("#0F766E");
                    txtVerOsNote.ToolTip = t.NoteNotInstalled;
                }
                if (txtVerDwmCur.Text == t.VerNotInstalled)
                {
                    txtVerDwmNote.Text = t.NoteNotInstalled;
                    txtVerDwmNote.Foreground = br("#0F766E");
                    txtVerDwmNote.ToolTip = t.NoteNotInstalled;
                }

                string dn10 = GetDotNetDesktopVersion(10);
                string dn9 = GetDotNetDesktopVersion(9);
                bool coreOk = File.Exists(RetroBarExe) && File.Exists(OpenShellExe) && File.Exists(DwmHostExe);
                bool symOk = AreCurrentOsDwmSymbolsReady();

                setEnvBadge(badgeDn10, txtEnvDn10, dn10 != null, dn10 != null ? string.Format(t.EnvReadyVerFmt, dn10) : t.VerNotInstalled);
                setEnvBadge(badgeDn9,  txtEnvDn9,  dn9 != null,  dn9 != null  ? string.Format(t.EnvReadyVerFmt, dn9)  : t.VerNotInstalled);
                setEnvBadge(badgeCore, txtEnvCore, coreOk,       coreOk       ? t.EnvCoreReady : t.EnvCorePending);
                setEnvBadge(badgeSym,  txtEnvSym,  symOk,        symOk        ? t.EnvSymReady  : t.EnvSymPending);
            };

            // Wallpapers Tab — Category Filter Pills + Visual Thumbnail Gallery + Restore Original Wallpaper
            var wpItems = new List<Tuple<string, string, string>>();
            var wpCats = new List<string> { "ALL" };
            if (Directory.Exists(WallpapersDir))
            {
                var exts = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { ".jpg", ".jpeg", ".png", ".bmp" };
                var files = Directory.GetFiles(WallpapersDir, "*.*", SearchOption.AllDirectories)
                                     .Where(f => exts.Contains(System.IO.Path.GetExtension(f)))
                                     .OrderBy(f => f);
                foreach (var f in files)
                {
                    string parent = new DirectoryInfo(System.IO.Path.GetDirectoryName(f)).Name;
                    string baseName = System.IO.Path.GetFileNameWithoutExtension(f);
                    string friendly = baseName.Replace('_', ' ');
                    string label = parent + " / " + friendly;
                    wpItems.Add(Tuple.Create(parent, label, f));
                    if (!wpCats.Contains(parent)) wpCats.Add(parent);
                }
            }

            var bdWpCard    = (Border)rootGrid.FindName("BdWpCard");
            var txtWpHeader = (TextBlock)rootGrid.FindName("TxtWpHeader");

            if (!BundleWallpapers)
            {
                if (txtWpHeader != null) txtWpHeader.Visibility = Visibility.Collapsed;
                if (bdWpCard != null) bdWpCard.Visibility = Visibility.Collapsed;
            }
            else if (txtWpHeader != null)
            {
                txtWpHeader.Text = string.Format(t.WpHeaderFmt, wpItems.Count);
            }

            var filteredWp = new List<Tuple<string, string, string>>();
            int selectedWpIdx = -1;
            var thumbBorders = new List<Border>();
            var catButtons = new Dictionary<string, Button>(StringComparer.OrdinalIgnoreCase);

            Action<int> selectWpIndex = null;
            selectWpIndex = idx =>
            {
                if (filteredWp.Count == 0) return;
                if (idx < 0) idx = filteredWp.Count - 1;
                if (idx >= filteredWp.Count) idx = 0;
                selectedWpIdx = idx;

                var item = filteredWp[idx];
                txtWpSelectedName.Text = item.Item2;
                txtWpSelectedName.ToolTip = item.Item2;
                try
                {
                    if (File.Exists(item.Item3))
                    {
                        var bi = new BitmapImage();
                        bi.BeginInit();
                        bi.CacheOption = BitmapCacheOption.OnLoad;
                        bi.DecodePixelWidth = 380;
                        bi.UriSource = new Uri(item.Item3);
                        bi.EndInit();
                        imgPreview.Source = bi;
                    }
                }
                catch { }

                for (int i = 0; i < thumbBorders.Count; i++)
                {
                    bool sel = (i == idx);
                    thumbBorders[i].BorderBrush = sel ? br("#0F6CBD") : br("#CBD5E1");
                    thumbBorders[i].BorderThickness = sel ? new Thickness(2.2) : new Thickness(1);
                    thumbBorders[i].Background = sel ? br("#EFF6FF") : br("#FFFFFF");
                }
            };

            Action<string> rebuildWpGallery = cat =>
            {
                foreach (var kv in catButtons)
                {
                    bool active = string.Equals(kv.Key, cat, StringComparison.OrdinalIgnoreCase);
                    kv.Value.Background = active ? br("#0F6CBD") : br("#F1F5F9");
                    kv.Value.Foreground = active ? br("#FFFFFF") : br("#334155");
                }

                filteredWp.Clear();
                foreach (var it in wpItems)
                {
                    if (cat == "ALL" || string.Equals(it.Item1, cat, StringComparison.OrdinalIgnoreCase))
                        filteredWp.Add(it);
                }

                wpThumbPanel.Children.Clear();
                thumbBorders.Clear();
                for (int i = 0; i < filteredWp.Count; i++)
                {
                    int localIdx = i;
                    var it = filteredWp[i];
                    var img = new Image { Width = 104, Height = 59, Stretch = Stretch.UniformToFill };
                    try
                    {
                        var bi = new BitmapImage();
                        bi.BeginInit();
                        bi.CacheOption = BitmapCacheOption.OnLoad;
                        bi.DecodePixelWidth = 150;
                        bi.UriSource = new Uri(it.Item3);
                        bi.EndInit();
                        img.Source = bi;
                    }
                    catch { }

                    var bdr = new Border
                    {
                        CornerRadius = new CornerRadius(6),
                        BorderBrush = br("#CBD5E1"),
                        BorderThickness = new Thickness(1),
                        Background = br("#FFFFFF"),
                        Padding = new Thickness(2),
                        Margin = new Thickness(4),
                        Cursor = System.Windows.Input.Cursors.Hand,
                        ToolTip = it.Item2 + "\n" + t.WpDoubleClickHint,
                        Child = new Border
                        {
                            CornerRadius = new CornerRadius(4),
                            ClipToBounds = true,
                            Child = img
                        }
                    };
                    bdr.MouseLeftButtonDown += (ms, me) =>
                    {
                        selectWpIndex(localIdx);
                        if (me.ClickCount >= 2)
                        {
                            BackupOriginalNativeWallpaperIfNeeded();
                            SetWallpaper(it.Item3);
                            txtStatus.Text = string.Format(t.StatusAppliedWpFmt, it.Item2, DateTime.Now.ToString("HH:mm:ss"));
                        }
                    };
                    thumbBorders.Add(bdr);
                    wpThumbPanel.Children.Add(bdr);
                }

                int initIdx = 0;
                for (int i = 0; i < filteredWp.Count; i++)
                {
                    if (filteredWp[i].Item2.IndexOf("Vista Aurora 2K", StringComparison.OrdinalIgnoreCase) >= 0)
                    { initIdx = i; break; }
                }
                if (filteredWp.Count > 0) selectWpIndex(initIdx);
            };

            if (BundleWallpapers && wpCatPanel != null)
            {
                foreach (var c in wpCats)
                {
                    string catKey = c;
                    string label = c == "ALL" ? t.WpCatAll : c.Replace('_', '/');
                    var cb = new Button
                    {
                        Content = label,
                        Height = 26,
                        Padding = new Thickness(9, 0, 9, 0),
                        Margin = new Thickness(0, 2, 5, 2),
                        FontSize = 11.4,
                        FontWeight = FontWeights.SemiBold,
                        BorderThickness = new Thickness(0),
                        Cursor = System.Windows.Input.Cursors.Hand
                    };
                    cb.Click += (cs, ce) => rebuildWpGallery(catKey);
                    catButtons[catKey] = cb;
                    wpCatPanel.Children.Add(cb);
                }
                rebuildWpGallery("ALL");
            }

            btnPrevWp.Click += (s, e) => selectWpIndex(selectedWpIdx - 1);
            btnNextWp.Click += (s, e) => selectWpIndex(selectedWpIdx + 1);

            btnApplyWp.Click += (s, e) =>
            {
                if (selectedWpIdx < 0 || selectedWpIdx >= filteredWp.Count) return;
                var item = filteredWp[selectedWpIdx];
                BackupOriginalNativeWallpaperIfNeeded();
                SetWallpaper(item.Item3);
                txtStatus.Text = string.Format(t.StatusAppliedWpFmt, item.Item2, DateTime.Now.ToString("HH:mm:ss"));
            };

            btnRestoreOrigWp.Click += (s, e) =>
            {
                RestoreNativeSystemWallpaper();
                txtStatus.Text = string.Format(t.StatusRestoredWpOnlyFmt, DateTime.Now.ToString("HH:mm:ss"));
            };

            btnOpenWpDir.Click += (s, e) =>
            {
                if (Directory.Exists(WallpapersDir))
                    Process.Start(new ProcessStartInfo { FileName = "explorer.exe", Arguments = "\"" + WallpapersDir + "\"", UseShellExecute = true });
            };

            Action<bool> setDeployButtonsEnabled = enabled =>
            {
                btnAutoFixEnv.IsEnabled = enabled;
                btnManualDotNet.IsEnabled = enabled;
                btnToggleGlass.IsEnabled = enabled;
            };

            Action<ThemePreset, string> syncDwmEngineWithTheme = (cfg, finalStatusMsg) =>
            {
                bool wantDwmOn = cfg.BlurBehind && GetSavedGlassStrength() > 0;
                bool dwmRunning = IsDwmGlassRunning();
                if (wantDwmOn && !dwmRunning && File.Exists(DwmHostExe))
                {
                    string initMsg = AreCurrentOsDwmSymbolsReady() ? t.StatusDwmTurningOn : t.StatusDwmFirstSymOn;
                    setDeployButtonsEnabled(false);
                    RunSelfElevatedAsync(window, txtStatus, refreshAllStates, initMsg, "--dwm-on", ok =>
                    {
                        hideTab3Progress();
                        Thread.Sleep(220);
                        setDeployButtonsEnabled(true);
                        refreshAllStates();
                        txtStatus.Text = finalStatusMsg;
                    }, updateTab3Progress);
                    return;
                }
                if (!wantDwmOn && dwmRunning)
                {
                    setDeployButtonsEnabled(false);
                    RunSelfElevatedAsync(window, txtStatus, refreshAllStates, t.StatusDwmTurningOff, "--dwm-off", ok =>
                    {
                        hideTab3Progress();
                        Thread.Sleep(200);
                        setDeployButtonsEnabled(true);
                        refreshAllStates();
                        txtStatus.Text = finalStatusMsg;
                    }, updateTab3Progress);
                    return;
                }
                refreshAllStates();
                txtStatus.Text = finalStatusMsg;
            };

            // Theme Card Clicks
            foreach (UIElement el in themesGrid.Children)
            {
                var cardBtn = el as Button;
                if (cardBtn == null) continue;
                cardBtn.Click += (sender, ev) =>
                {
                    var cfg = (ThemePreset)((Button)sender).Tag;
                    string st = getSelectedBtnStyle();
                    string scTag = getSelectedScaleTag();
                    double sc = ParseScaleTag(scTag);
                    bool mm = chkMultiMon.IsChecked == true;
                    SaveButtonStyle(st);
                    SaveScaleTag(scTag);
                    SaveMultiMon(mm);

                    if (!HasDotNetDesktopRuntime(10))
                    {
                        var r = MessageBox.Show(
                            string.Format(t.DlgBootstrapBodyFmt, cfg.DisplayName),
                            t.DlgBootstrapTitle,
                            MessageBoxButton.YesNo,
                            MessageBoxImage.Information);
                        if (r == MessageBoxResult.Yes)
                        {
                            setDeployButtonsEnabled(false);
                            themesGrid.IsEnabled = false;
                            RunSelfElevatedAsync(window, txtStatus, refreshAllStates,
                                t.StatusBootstrapInit,
                                "--bootstrap-env standard 1",
                                ok =>
                                {
                                    hideTab3Progress();
                                    themesGrid.IsEnabled = true;
                                    setDeployButtonsEnabled(true);
                                    if (!ok)
                                    {
                                        txtStatus.Text = t.StatusBootstrapCancelled;
                                        return;
                                    }
                                    string appliedMsg = ApplyPreset(cfg, sc, st, mm, true);
                                    updateActiveThemeCard(cfg.Key);
                                    syncDwmEngineWithTheme(cfg, appliedMsg);
                                    if (!HasDotNetDesktopRuntime(10))
                                        ShowDotNetManualDownloadDialog(window, refreshAllStates, txtStatus);
                                }, updateTab3Progress);
                            return;
                        }
                        else
                        {
                            ShowDotNetManualDownloadDialog(window, refreshAllStates, txtStatus);
                            return;
                        }
                    }
                    else if (!File.Exists(OpenShellExe) || IsBundledOpenShellNewer())
                    {
                        // Seamless first-use installation or silent upgrade of bundled slim x64 Open-Shell MSI
                        setDeployButtonsEnabled(false);
                        themesGrid.IsEnabled = false;
                        RunSelfElevatedAsync(window, txtStatus, refreshAllStates,
                            t.ProgInstallingOpenShell,
                            "--install-bundled-openshell",
                            ok =>
                            {
                                hideTab3Progress();
                                themesGrid.IsEnabled = true;
                                setDeployButtonsEnabled(true);
                                string appliedMsg = ApplyPreset(cfg, sc, st, mm, true);
                                updateActiveThemeCard(cfg.Key);
                                syncDwmEngineWithTheme(cfg, appliedMsg);
                            }, updateTab3Progress);
                        return;
                    }

                    txtStatus.Text = string.Format(t.StatusSwitchingToFmt, cfg.DisplayName);
                    window.Dispatcher.Invoke(new Action(() => { }), DispatcherPriority.Background);
                    string donePresetMsg = ApplyPreset(cfg, sc, st, mm, true);
                    updateActiveThemeCard(cfg.Key);
                    syncDwmEngineWithTheme(cfg, donePresetMsg);
                };
            }

            // Synchronized 0%-100% 3-Way Unified Aero Glass Controls & Unified ON/OFF Toggle
            // (Tab 1 slider/pills + Tab 2 slider/pills/button + Top-Right Header Pill -> RetroBar + Open-Shell + DWMBlurGlass)
            bool syncingGlassUi = true;
            int initGlassPct = GetSavedGlassStrength();
            int lastAppliedGlassPct = initGlassPct;
            if (sldGlassTab1 != null) sldGlassTab1.Value = initGlassPct;
            if (sldGlassTab2 != null) sldGlassTab2.Value = initGlassPct;
            if (txtGlassPctTab1 != null) txtGlassPctTab1.Text = initGlassPct + "%";
            if (txtGlassPctTab2 != null) txtGlassPctTab2.Text = initGlassPct + "%";
            syncingGlassUi = false;

            Action<int> syncGlassUiOnly = pct =>
            {
                if (syncingGlassUi) return;
                syncingGlassUi = true;
                pct = Math.Max(0, Math.Min(100, pct));
                if (sldGlassTab1 != null && (int)Math.Round(sldGlassTab1.Value) != pct) sldGlassTab1.Value = pct;
                if (sldGlassTab2 != null && (int)Math.Round(sldGlassTab2.Value) != pct) sldGlassTab2.Value = pct;
                if (txtGlassPctTab1 != null) txtGlassPctTab1.Text = pct + "%";
                if (txtGlassPctTab2 != null) txtGlassPctTab2.Text = pct + "%";
                syncingGlassUi = false;
            };

            Action<int, bool, bool> applyUnifiedGlassStrength = (pct, forceApply, forceStartDwmEvenIfClassic) =>
            {
                pct = Math.Max(0, Math.Min(100, pct));
                syncGlassUiOnly(pct);
                if (!forceApply && pct == lastAppliedGlassPct) return;
                lastAppliedGlassPct = pct;
                SaveGlassStrength(pct);

                string lastKey = GetSavedLastPresetKey();
                ThemePreset activeCfg = presetList.FirstOrDefault(x => x.Key == lastKey) ?? presetList[0];
                string st = getSelectedBtnStyle();
                double sc = ParseScaleTag(getSelectedScaleTag());
                bool mm = chkMultiMon.IsChecked == true;

                ApplyCrossPcSystemVisualOptimizations(pct > 0 && (activeCfg.BlurBehind || forceStartDwmEvenIfClassic));

                // 1. Update DWMBlurGlass config.ini blend alpha, era tint, blur radius & overrideAccent=true (notifies MDWMBlurGlassExtNotify live!)
                UpdateDwmConfigForGlassStrength(pct, true, activeCfg.Key);

                // 2. Update RetroBar taskbar XAML brush opacity & AllowBlurBehind
                bool rbRunning = Process.GetProcessesByName("RetroBar").Length > 0;
                if (rbRunning && activeCfg.BlurBehind)
                {
                    GracefulStopRetroBar(false);
                    WriteRetroBarSettings(activeCfg, sc, st, mm, pct);
                    if (File.Exists(RetroBarExe))
                        Process.Start(new ProcessStartInfo { FileName = RetroBarExe, UseShellExecute = true });
                }
                else
                {
                    WriteRetroBarSettings(activeCfg, sc, st, mm, pct);
                }

                // 3. Update Open-Shell Start Menu glass opacity, DISABLE_MASK & flush VerticalMenuOffset
                if (activeCfg.BlurBehind)
                {
                    string targetCulture, rbLang, osLang, dwmXml;
                    bool anyFb;
                    ResolveAllThreePluginLanguages(GetSavedLangPref(), out targetCulture, out rbLang, out osLang, out dwmXml, out anyFb);
                    bool shouldReloadLiveMenu = File.Exists(OpenShellExe) &&
                        (rbRunning ||
                         Process.GetProcessesByName("StartMenu").Length > 0 ||
                         Native.FindWindow("OpenShell.CMenuContainer", null) != IntPtr.Zero ||
                         Native.FindWindow("ClassicShell.CMenuContainer", null) != IntPtr.Zero);
                    SyncOpenShellSettingsAndReload(activeCfg, osLang, sc, pct, shouldReloadLiveMenu);
                }

                // 4. Synchronize DWMBlurGlass engine ON/OFF across 0% <-> >0% boundary
                bool dwmRunning = IsDwmGlassRunning();
                if (pct == 0 && dwmRunning)
                {
                    setDeployButtonsEnabled(false);
                    RunSelfElevatedAsync(window, txtStatus, refreshAllStates, t.StatusDwmTurningOff, "--dwm-off", ok =>
                    {
                        hideTab3Progress();
                        Thread.Sleep(200);
                        setDeployButtonsEnabled(true);
                        refreshAllStates();
                        txtStatus.Text = ok
                            ? string.Format(t.StatusAppliedGlassPctFmt, pct, DateTime.Now.ToString("HH:mm:ss"))
                            : t.StatusAdminCancelled;
                    }, updateTab3Progress);
                    return;
                }
                else if (pct > 0 && (activeCfg.BlurBehind || forceStartDwmEvenIfClassic) && !dwmRunning && File.Exists(DwmHostExe))
                {
                    string initMsg = AreCurrentOsDwmSymbolsReady() ? t.StatusDwmTurningOn : t.StatusDwmFirstSymOn;
                    setDeployButtonsEnabled(false);
                    RunSelfElevatedAsync(window, txtStatus, refreshAllStates, initMsg, "--dwm-on", ok =>
                    {
                        hideTab3Progress();
                        Thread.Sleep(250);
                        setDeployButtonsEnabled(true);
                        refreshAllStates();
                        txtStatus.Text = ok
                            ? string.Format(t.StatusAppliedGlassPctFmt, pct, DateTime.Now.ToString("HH:mm:ss"))
                            : t.StatusAdminCancelled;
                    }, updateTab3Progress);
                    return;
                }

                refreshAllStates();
                txtStatus.Text = string.Format(t.StatusAppliedGlassPctFmt, pct, DateTime.Now.ToString("HH:mm:ss"));
            };

            // Unified 3-Way Toggle (shared by Tab 2 "Enable/Disable Aero Glass" button AND clickable top-right Header pill!)
            Action toggleDwmGlass = () =>
            {
                if (!btnToggleGlass.IsEnabled) return;
                bool isCurrentlyOn = IsDwmGlassRunning() && GetSavedGlassStrength() > 0;
                if (isCurrentlyOn)
                {
                    // Turn ALL 3 ends OFF (Taskbar 0% opaque + Start Menu 0% opaque + DWMBlurGlass OFF + Sliders 0%)
                    applyUnifiedGlassStrength(0, true, false);
                }
                else
                {
                    // Turn ALL 3 ends ON at the user's last non-zero glass percentage (default 65%)
                    int restorePct = GetSavedLastNonZeroGlass();
                    applyUnifiedGlassStrength(restorePct, true, true);
                }
            };
            btnToggleGlass.Click += (s, e) => toggleDwmGlass();
            if (glassBadge != null)
                glassBadge.MouseLeftButtonUp += (s, e) => toggleDwmGlass();

            if (sldGlassTab1 != null)
            {
                sldGlassTab1.ValueChanged += (s, e) => syncGlassUiOnly((int)Math.Round(sldGlassTab1.Value));
                sldGlassTab1.PreviewMouseLeftButtonUp += (s, e) => applyUnifiedGlassStrength((int)Math.Round(sldGlassTab1.Value), false, false);
                sldGlassTab1.KeyUp += (s, e) => applyUnifiedGlassStrength((int)Math.Round(sldGlassTab1.Value), false, false);
            }
            if (sldGlassTab2 != null)
            {
                sldGlassTab2.ValueChanged += (s, e) => syncGlassUiOnly((int)Math.Round(sldGlassTab2.Value));
                sldGlassTab2.PreviewMouseLeftButtonUp += (s, e) => applyUnifiedGlassStrength((int)Math.Round(sldGlassTab2.Value), false, false);
                sldGlassTab2.KeyUp += (s, e) => applyUnifiedGlassStrength((int)Math.Round(sldGlassTab2.Value), false, false);
            }
            if (btnGlass0Tab1 != null)   btnGlass0Tab1.Click   += (s, e) => applyUnifiedGlassStrength(0, true, false);
            if (btnGlass65Tab1 != null)  btnGlass65Tab1.Click  += (s, e) => applyUnifiedGlassStrength(65, true, false);
            if (btnGlass100Tab1 != null) btnGlass100Tab1.Click += (s, e) => applyUnifiedGlassStrength(100, true, false);
            if (btnGlass0Tab2 != null)   btnGlass0Tab2.Click   += (s, e) => applyUnifiedGlassStrength(0, true, false);
            if (btnGlass65Tab2 != null)  btnGlass65Tab2.Click  += (s, e) => applyUnifiedGlassStrength(65, true, false);
            if (btnGlass100Tab2 != null) btnGlass100Tab2.Click += (s, e) => applyUnifiedGlassStrength(100, true, false);

            btnOpenDwmGui.Click += (s, e) =>
            {
                if (!File.Exists(DwmGuiExe)) return;
                if (!HasDotNetDesktopRuntime(9))
                {
                    var r = MessageBox.Show(
                        t.DlgNeedDn9Body,
                        t.DlgNeedDn9Title,
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Information);
                    if (r != MessageBoxResult.Yes)
                    {
                        ShowDotNetManualDownloadDialog(window, refreshAllStates, txtStatus);
                        return;
                    }

                    setDeployButtonsEnabled(false);
                    RunSelfElevatedAsync(window, txtStatus, refreshAllStates,
                        t.StatusDn9Installing,
                        "--install-dotnet9",
                        ok =>
                        {
                            hideTab3Progress();
                            setDeployButtonsEnabled(true);
                            refreshAllStates();
                            if (ok && HasDotNetDesktopRuntime(9))
                            {
                                Process.Start(new ProcessStartInfo { FileName = DwmGuiExe, WorkingDirectory = DwmDir, UseShellExecute = true });
                                txtStatus.Text = t.StatusDn9OpenedGui;
                            }
                            else
                            {
                                txtStatus.Text = t.StatusDn9Failed;
                                ShowDotNetManualDownloadDialog(window, refreshAllStates, txtStatus);
                            }
                        }, updateTab3Progress);
                    return;
                }
                Process.Start(new ProcessStartInfo { FileName = DwmGuiExe, WorkingDirectory = DwmDir, UseShellExecute = true });
                txtStatus.Text = t.StatusOpenedDwmGui;
            };

            // Instant Auto-Start Save (takes effect immediately on checkbox click!) & Disable All
            Action<bool, bool, bool> saveAutoStart = (rb, os, dwm) =>
            {
                bool curDwm = IsDwmAutoStart();
                bool needAdmin = (dwm != curDwm) || (!os && IsOpenShellHklmSet());

                ApplyUserAutoStart(rb, os);
                string ts = DateTime.Now.ToString("HH:mm:ss");
                if (!needAdmin)
                {
                    refreshAllStates();
                    txtStatus.Text = string.Format(t.StatusAutoSavedFmt, ts);
                }
                else
                {
                    string args = string.Format("--set-autostart {0} {1} {2}", rb ? "1" : "0", os ? "1" : "0", dwm ? "1" : "0");
                    if (RunSelfElevated(args))
                    {
                        refreshAllStates();
                        txtStatus.Text = string.Format(t.StatusAutoSavedFmt, ts);
                    }
                    else
                    {
                        refreshAllStates();
                        txtStatus.Text = t.StatusAutoSavedPartial;
                    }
                }
            };

            chkAutoRb.Click  += (s, e) => saveAutoStart(chkAutoRb.IsChecked == true, chkAutoOs.IsChecked == true, chkAutoDwm.IsChecked == true);
            chkAutoOs.Click  += (s, e) => saveAutoStart(chkAutoRb.IsChecked == true, chkAutoOs.IsChecked == true, chkAutoDwm.IsChecked == true);
            chkAutoDwm.Click += (s, e) => saveAutoStart(chkAutoRb.IsChecked == true, chkAutoOs.IsChecked == true, chkAutoDwm.IsChecked == true);

            btnAutoOffAll.Click += (s, e) =>
            {
                chkAutoRb.IsChecked = false;
                chkAutoOs.IsChecked = false;
                chkAutoDwm.IsChecked = false;
                saveAutoStart(false, false, false);
            };

            // Instant Unified UI & 3-Plugin Localization (applies immediately on dropdown change!)
            cmbPluginLang.SelectionChanged += (s, e) =>
            {
                if (suppressLiveTaskbarReload) return;
                var item = cmbPluginLang.SelectedItem as ComboBoxItem;
                string selectedPref = (item != null && item.Tag != null) ? item.Tag.ToString() : "Auto";

                bool needElev;
                bool anyFallback = ApplyUnifiedPluginLanguageUser(selectedPref, out needElev);
                if (needElev)
                    RunSelfElevated("--apply-lang " + selectedPref);

                UiText newT = L10n.Get(selectedPref);
                string resolvedPluginCulture = L10n.ResolveTargetPluginCulture(selectedPref);
                string langDisplay = L10n.GetLanguageNativeShortName(resolvedPluginCulture);
                string ts = DateTime.Now.ToString("HH:mm:ss");
                string doneMsg = string.Format(anyFallback ? newT.StatusAppliedLangFallbackFmt : newT.StatusAppliedLangFmt, langDisplay, ts);

                RebuildWindowUi(window, 2, doneMsg);
            };

            // Online Version Check & Selective Update
            OnlineReleaseInfo latestRb = null, latestOs = null, latestDwm = null;

            Action<Action> checkOnlineAsync = (onDone) =>
            {
                btnCheckUpdates.IsEnabled = false;
                btnRunUpdates.IsEnabled = false;
                txtStatus.Text = t.StatusCheckingGitHub;

                ThreadPool.QueueUserWorkItem(_ =>
                {
                    var rRb  = FetchLatestGitHubRelease("dremin/RetroBar", @"RetroBar\.Portable\.zip$", false);
                    var rOs  = FetchLatestGitHubRelease("Open-Shell/Open-Shell-Menu", @"OpenShellSetup.*\.exe$", false);
                    var rDwm = FetchLatestGitHubRelease("Maplespe/DWMBlurGlass", @"x64\.zip$", true);

                    window.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        latestRb = rRb; latestOs = rOs; latestDwm = rDwm;

                        Action<OnlineReleaseInfo, TextBlock, TextBlock, TextBlock, CheckBox> bindRow = (rel, curTb, newTb, noteTb, chk) =>
                        {
                            if (!string.IsNullOrEmpty(rel.Error) || string.IsNullOrEmpty(rel.Tag))
                            {
                                newTb.Text = t.VerQueryFailed;
                                newTb.Foreground = br("#DC2626");
                                noteTb.Text = string.IsNullOrEmpty(rel.Error) ? t.VerNetTimeout : rel.Error;
                                noteTb.ToolTip = noteTb.Text;
                                return;
                            }
                            newTb.Text = rel.Tag.StartsWith("v", StringComparison.OrdinalIgnoreCase) ? rel.Tag : ("v" + rel.Tag);
                            if (curTb.Text == t.VerNotInstalled)
                            {
                                newTb.Foreground = br("#0F766E");
                                noteTb.Foreground = br("#0F766E");
                                noteTb.Text = t.NoteNotInstalled;
                                chk.IsChecked = false;
                            }
                            else
                            {
                                int cmp = CompareVersions(curTb.Text, rel.Tag);
                                if (cmp < 0)
                                {
                                    newTb.Foreground = br("#D97706");
                                    noteTb.Text = t.NoteNewVersion;
                                    chk.IsChecked = true;
                                }
                                else
                                {
                                    newTb.Foreground = br("#15803D");
                                    noteTb.Text = t.NoteUpToDate;
                                }
                            }
                            noteTb.ToolTip = noteTb.Text;
                        };

                        refreshAllStates();
                        bindRow(rRb, txtVerRbCur, txtVerRbNew, txtVerRbNote, chkUpdRb);
                        bindRow(rOs, txtVerOsCur, txtVerOsNew, txtVerOsNote, chkUpdOs);
                        bindRow(rDwm, txtVerDwmCur, txtVerDwmNew, txtVerDwmNote, chkUpdDwm);

                        btnCheckUpdates.IsEnabled = true;
                        btnRunUpdates.IsEnabled = true;
                        txtStatus.Text = string.Format(t.StatusCheckDoneFmt, DateTime.Now.ToString("HH:mm:ss"));
                        if (onDone != null) onDone();
                    }));
                });
            };

            btnCheckUpdates.Click += (s, e) => checkOnlineAsync(null);

            Action runSelectedUpdates = () =>
            {
                bool doRb = chkUpdRb.IsChecked == true;
                bool doOs = chkUpdOs.IsChecked == true;
                bool doDwm = chkUpdDwm.IsChecked == true;

                if (!doRb && !doOs && !doDwm)
                {
                    MessageBox.Show(t.DlgSelectPluginBody, t.DlgTipTitle, MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                Action startDownloadFlow = () =>
                {
                    btnCheckUpdates.IsEnabled = false;
                    btnRunUpdates.IsEnabled = false;
                    txtStatus.Text = t.StatusDownloadingUpdates;
                    updateTab3Progress(-1, t.StatusDownloadingUpdates);

                    ThreadPool.QueueUserWorkItem(_ =>
                    {
                        string errMsg = null;
                        bool needAdminApply = false;
                        try
                        {
                            if (Directory.Exists(StagingUpdatesDir)) Directory.Delete(StagingUpdatesDir, true);
                            Directory.CreateDirectory(StagingUpdatesDir);

                            if (doRb && latestRb != null && !string.IsNullOrEmpty(latestRb.DownloadUrl))
                            {
                                string rbTitle = string.Format(t.StatusDownloadingPluginFmt, "RetroBar", latestRb.Tag);
                                window.Dispatcher.BeginInvoke(new Action(() =>
                                {
                                    txtStatus.Text = rbTitle;
                                    txtVerRbNote.Foreground = br("#0F6CBD");
                                    txtVerRbNote.Text = rbTitle;
                                    updateTab3Progress(0, rbTitle);
                                }));
                                string rbZip = System.IO.Path.Combine(StagingUpdatesDir, "RetroBar.Portable.zip");
                                DownloadFileWithTls(latestRb.DownloadUrl, rbZip, rbTitle, (pct, msg) =>
                                {
                                    window.Dispatcher.BeginInvoke(new Action(() =>
                                    {
                                        txtStatus.Text = msg;
                                        txtVerRbNote.Text = msg;
                                        txtVerRbNote.ToolTip = msg;
                                        updateTab3Progress(pct, msg);
                                    }));
                                });
                                window.Dispatcher.BeginInvoke(new Action(() => updateTab3Progress(-1, "RetroBar " + latestRb.Tag + " · " + t.StatusApplyingAdminUpdates)));
                                UpdateRetroBarFromZip(rbZip);
                                window.Dispatcher.BeginInvoke(new Action(() =>
                                {
                                    txtVerRbNote.Foreground = br("#15803D");
                                    txtVerRbNote.Text = t.NoteUpToDate;
                                }));
                            }

                            if (doOs && latestOs != null && !string.IsNullOrEmpty(latestOs.DownloadUrl))
                            {
                                string osTitle = string.Format(t.StatusDownloadingPluginFmt, "Open-Shell", latestOs.Tag);
                                window.Dispatcher.BeginInvoke(new Action(() =>
                                {
                                    txtStatus.Text = osTitle;
                                    txtVerOsNote.Foreground = br("#0F6CBD");
                                    txtVerOsNote.Text = osTitle;
                                    updateTab3Progress(0, osTitle);
                                }));
                                string osExe = System.IO.Path.Combine(StagingUpdatesDir, "OpenShellSetup.exe");
                                DownloadFileWithTls(latestOs.DownloadUrl, osExe, osTitle, (pct, msg) =>
                                {
                                    window.Dispatcher.BeginInvoke(new Action(() =>
                                    {
                                        txtStatus.Text = msg;
                                        txtVerOsNote.Text = msg;
                                        txtVerOsNote.ToolTip = msg;
                                        updateTab3Progress(pct, msg);
                                    }));
                                });
                                needAdminApply = true;
                            }

                            if (doDwm && latestDwm != null && !string.IsNullOrEmpty(latestDwm.DownloadUrl))
                            {
                                string dwmTitle = string.Format(t.StatusDownloadingPluginFmt, "DWMBlurGlass", latestDwm.Tag);
                                window.Dispatcher.BeginInvoke(new Action(() =>
                                {
                                    txtStatus.Text = dwmTitle;
                                    txtVerDwmNote.Foreground = br("#0F6CBD");
                                    txtVerDwmNote.Text = dwmTitle;
                                    updateTab3Progress(0, dwmTitle);
                                }));
                                string dwmZip = System.IO.Path.Combine(StagingUpdatesDir, "DWMBlurGlass_x64.zip");
                                DownloadFileWithTls(latestDwm.DownloadUrl, dwmZip, dwmTitle, (pct, msg) =>
                                {
                                    window.Dispatcher.BeginInvoke(new Action(() =>
                                    {
                                        txtStatus.Text = msg;
                                        txtVerDwmNote.Text = msg;
                                        txtVerDwmNote.ToolTip = msg;
                                        updateTab3Progress(pct, msg);
                                    }));
                                });
                                needAdminApply = true;
                            }
                        }
                        catch (Exception ex)
                        {
                            errMsg = ex.Message;
                        }

                        window.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            if (!string.IsNullOrEmpty(errMsg))
                            {
                                hideTab3Progress();
                                txtStatus.Text = string.Format(t.StatusDownloadFailedFmt, errMsg);
                            }
                            else
                            {
                                if (needAdminApply)
                                {
                                    txtStatus.Text = t.StatusApplyingAdminUpdates;
                                    updateTab3Progress(-1, t.StatusApplyingAdminUpdates);
                                    window.Dispatcher.Invoke(new Action(() => { }), DispatcherPriority.Background);
                                    RunSelfElevated("--apply-staged-updates");
                                }
                                bool dummyElev;
                                ApplyUnifiedPluginLanguageUser(GetSavedLangPref(), out dummyElev);
                                refreshAllStates();
                                hideTab3Progress();
                                txtStatus.Text = string.Format(t.StatusUpdatesDoneFmt, DateTime.Now.ToString("HH:mm:ss"));
                            }
                            btnCheckUpdates.IsEnabled = true;
                            btnRunUpdates.IsEnabled = true;
                        }));
                    });
                };

                if (latestRb == null || latestOs == null || latestDwm == null)
                    checkOnlineAsync(startDownloadFlow);
                else
                    startDownloadFlow();
            };

            btnRunUpdates.Click += (s, e) => runSelectedUpdates();

            // Streamlined Tab 3 Card 1: One-Click Environment Fix & Manual .NET Download Dialog
            btnManualDotNet.Click += (s, e) => ShowDotNetManualDownloadDialog(window, refreshAllStates, txtStatus);
            if (badgeDn10 != null) badgeDn10.MouseLeftButtonUp += (s, e) => ShowDotNetManualDownloadDialog(window, refreshAllStates, txtStatus);
            if (badgeDn9  != null) badgeDn9.MouseLeftButtonUp  += (s, e) => ShowDotNetManualDownloadDialog(window, refreshAllStates, txtStatus);

            btnAutoFixEnv.Click += (s, e) =>
            {
                ApplyCrossPcSystemVisualOptimizations(true);
                bool dummyElev;
                ApplyUnifiedPluginLanguageUser(GetSavedLangPref(), out dummyElev);

                setDeployButtonsEnabled(false);
                RunSelfElevatedAsync(window, txtStatus, refreshAllStates,
                    t.StatusDeployLocalInit,
                    "--bootstrap-env standard 1",
                    ok =>
                    {
                        hideTab3Progress();
                        setDeployButtonsEnabled(true);
                        refreshAllStates();
                        txtStatus.Text = ok
                            ? string.Format(t.StatusBootstrapDoneFmt, DateTime.Now.ToString("HH:mm:ss"))
                            : t.StatusBootstrapCancelled;
                        if (ok && (!HasDotNetDesktopRuntime(10) || !HasDotNetDesktopRuntime(9)))
                            ShowDotNetManualDownloadDialog(window, refreshAllStates, txtStatus);
                    }, updateTab3Progress);
            };

            // Tab 4: About Links & Single Smart Self-Auto-Updater (Check -> Morph into 1-Click Upgrade + Live ProgressBar)
            btnOpenProjRepo.Click += (s, e) => OpenUrlSafe(ProjectRepoUrl);
            btnOpenProjReleases.Click += (s, e) => OpenUrlSafe(ProjectReleasesUrl);
            btnVisitRb.Click += (s, e) => OpenUrlSafe(RetroBarRepoUrl);
            btnVisitOs.Click += (s, e) => OpenUrlSafe(OpenShellRepoUrl);
            btnVisitDwm.Click += (s, e) => OpenUrlSafe(DwmBlurGlassRepoUrl);

            OnlineReleaseInfo latestSelfRel = null;
            bool selfUpdateAvailable = false;

            Action<int, string> updateTab4Progress = (pct, msg) =>
            {
                if (panelTab4Prog == null) return;
                panelTab4Prog.Visibility = Visibility.Visible;
                if (txtTab4Prog != null) txtTab4Prog.Text = msg ?? "";
                if (pbTab4Prog != null)
                {
                    if (pct >= 0 && pct <= 100)
                    {
                        pbTab4Prog.IsIndeterminate = false;
                        pbTab4Prog.Value = pct;
                        if (txtTab4ProgPct != null) txtTab4ProgPct.Text = pct + "%";
                    }
                    else
                    {
                        pbTab4Prog.IsIndeterminate = true;
                        if (txtTab4ProgPct != null) txtTab4ProgPct.Text = "...";
                    }
                }
            };

            btnSmartSelfUpdate.Click += (s, e) =>
            {
                if (!selfUpdateAvailable || latestSelfRel == null || string.IsNullOrEmpty(latestSelfRel.Tag))
                {
                    btnSmartSelfUpdate.IsEnabled = false;
                    txtSelfUpdateState.Text = t.AboutSelfChecking;
                    txtSelfUpdateState.Foreground = br("#334155");
                    txtStatus.Text = t.AboutSelfChecking;

                    ThreadPool.QueueUserWorkItem(_ =>
                    {
                        var rel = FetchLatestSelfRelease();
                        window.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            btnSmartSelfUpdate.IsEnabled = true;
                            latestSelfRel = rel;

                            if (!string.IsNullOrEmpty(rel.Error) || string.IsNullOrEmpty(rel.Tag))
                            {
                                string err = string.IsNullOrEmpty(rel.Error) ? t.VerNoReleaseInfo : rel.Error;
                                txtSelfUpdateState.Text = string.Format(t.AboutSelfCheckErrFmt, err);
                                txtSelfUpdateState.Foreground = br("#DC2626");
                                txtStatus.Text = txtSelfUpdateState.Text;
                                selfUpdateAvailable = false;
                                return;
                            }

                            string cleanTag = rel.Tag.StartsWith("v", StringComparison.OrdinalIgnoreCase) ? rel.Tag : ("v" + rel.Tag);
                            int cmp = CompareVersions(CurrentAppReleaseTag, rel.Tag);
                            if (cmp < 0)
                            {
                                txtSelfUpdateState.Text = string.Format(t.AboutSelfNewVerFmt, cleanTag);
                                txtSelfUpdateState.Foreground = br("#D97706");
                                txtStatus.Text = txtSelfUpdateState.Text;
                                selfUpdateAvailable = true;
                                btnSmartSelfUpdate.Content = string.Format(t.BtnUpgradeToFmt, cleanTag);
                                btnSmartSelfUpdate.Style = styleAction;
                            }
                            else
                            {
                                txtSelfUpdateState.Text = string.Format(t.AboutSelfUpToDateFmt, cleanTag);
                                txtSelfUpdateState.Foreground = br("#15803D");
                                txtStatus.Text = txtSelfUpdateState.Text;
                                selfUpdateAvailable = false;
                                btnSmartSelfUpdate.Content = t.BtnCheckSelfUpdate;
                                btnSmartSelfUpdate.Style = styleSecondary;
                            }
                        }));
                    });
                    return;
                }

                if (string.IsNullOrEmpty(latestSelfRel.DownloadUrl))
                {
                    OpenUrlSafe(ProjectReleasesUrl);
                    return;
                }

                string selfPath = Assembly.GetExecutingAssembly().Location;
                if (string.IsNullOrEmpty(selfPath) || !File.Exists(selfPath))
                {
                    OpenUrlSafe(ProjectReleasesUrl);
                    return;
                }

                string cleanTagDl = latestSelfRel.Tag.StartsWith("v", StringComparison.OrdinalIgnoreCase) ? latestSelfRel.Tag : ("v" + latestSelfRel.Tag);
                string dlTitle = string.Format(t.AboutSelfDownloadingFmt, cleanTagDl);
                Directory.CreateDirectory(StagingUpdatesDir);
                string newExePath = System.IO.Path.Combine(StagingUpdatesDir, "SelfUpdate_New.exe");

                btnSmartSelfUpdate.IsEnabled = false;
                txtSelfUpdateState.Text = dlTitle;
                txtSelfUpdateState.Foreground = br("#0F6CBD");
                txtStatus.Text = dlTitle;
                updateTab4Progress(0, dlTitle);

                ThreadPool.QueueUserWorkItem(_ =>
                {
                    string dlErr = null;
                    try
                    {
                        if (File.Exists(newExePath)) File.Delete(newExePath);
                        DownloadFileWithTls(latestSelfRel.DownloadUrl, newExePath, dlTitle, (pct, msg) =>
                        {
                            window.Dispatcher.BeginInvoke(new Action(() =>
                            {
                                txtStatus.Text = msg;
                                txtSelfUpdateState.Text = msg;
                                updateTab4Progress(pct, msg);
                            }));
                        });

                        var fi = new FileInfo(newExePath);
                        if (!fi.Exists || fi.Length < 1024 * 1024)
                            throw new Exception("Downloaded executable is incomplete.");

                        byte[] hdr = new byte[2];
                        using (var fs = File.OpenRead(newExePath))
                        {
                            if (fs.Read(hdr, 0, 2) < 2 || hdr[0] != (byte)'M' || hdr[1] != (byte)'Z')
                                throw new Exception("Invalid Win32 PE executable header.");
                        }
                        UnblockFile(newExePath);
                    }
                    catch (Exception ex)
                    {
                        dlErr = ex.Message;
                        try { if (File.Exists(newExePath)) File.Delete(newExePath); } catch { }
                    }

                    window.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        if (!string.IsNullOrEmpty(dlErr))
                        {
                            if (panelTab4Prog != null) panelTab4Prog.Visibility = Visibility.Collapsed;
                            btnSmartSelfUpdate.IsEnabled = true;
                            txtSelfUpdateState.Text = string.Format(t.AboutSelfCheckErrFmt, dlErr);
                            txtSelfUpdateState.Foreground = br("#DC2626");
                            txtStatus.Text = txtSelfUpdateState.Text;
                            return;
                        }

                        txtSelfUpdateState.Text = t.AboutSelfApplying;
                        txtStatus.Text = t.AboutSelfApplying;
                        updateTab4Progress(-1, t.AboutSelfApplying);
                        window.Dispatcher.Invoke(new Action(() => { }), DispatcherPriority.Background);

                        bool needsAdminReplace = false;
                        try
                        {
                            string selfDir = System.IO.Path.GetDirectoryName(selfPath);
                            string probe = System.IO.Path.Combine(selfDir, ".upd_write_test_" + Guid.NewGuid().ToString("N"));
                            File.WriteAllText(probe, "1");
                            File.Delete(probe);
                        }
                        catch
                        {
                            needsAdminReplace = true;
                        }

                        string cmdArgs = "/c ping 127.0.0.1 -n 2 > nul & move /y \"" + newExePath + "\" \"" + selfPath + "\" > nul & start \"\" \"" + selfPath + "\"";
                        if (needsAdminReplace)
                        {
                            Process.Start(new ProcessStartInfo
                            {
                                FileName = "cmd.exe",
                                Arguments = cmdArgs,
                                Verb = "runas",
                                UseShellExecute = true,
                                WindowStyle = ProcessWindowStyle.Hidden
                            });
                        }
                        else
                        {
                            Process.Start(new ProcessStartInfo
                            {
                                FileName = "cmd.exe",
                                Arguments = cmdArgs,
                                CreateNoWindow = true,
                                UseShellExecute = false,
                                WindowStyle = ProcessWindowStyle.Hidden
                            });
                        }
                        Application.Current.Shutdown();
                    }));
                });
            };

            refreshAllStates();
        }
    }
}
