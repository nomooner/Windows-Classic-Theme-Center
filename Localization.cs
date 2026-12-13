using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;

namespace RetroThemeCenter
{
    public class LanguageOption
    {
        public string Code;
        public string NativeLabel;
    }

    public class UiText
    {
        public string Code;
        public string FontFamily;
        public string AppTitle;
        public string AuthorCredit;
        public string StartupErrPrefix;
        public string MissingPayloadErr;

        public string GlassBadgeChecking;
        public string GlassBadgeOn;
        public string GlassBadgeOff;

        public string Tab1Header;
        public string Tab2HeaderFull;
        public string Tab2HeaderNoWp;
        public string Tab3Header;

        // Tab 1 Top Bar
        public string LblTaskbarStyle;
        public string StyleIconOnly;
        public string StyleCompactText;
        public string StyleClassicText;
        public string StyleShortIconOnly;
        public string StyleShortCompact;
        public string StyleShortClassic;

        public string LblScale;
        public string ScaleAuto;
        public string Scale100;
        public string Scale120;
        public string Scale125;
        public string Scale150;

        public string ChkMultiMon;
        public string ChkMultiMonTip;
        public string BtnRestoreNative;
        public string BtnRestoreNativeTip;

        // 15 Theme Presets (Name & Subtitle with " · " before wallpaper segment)
        public Dictionary<string, string> ThemeNames;
        public Dictionary<string, string> ThemeSubtitles;

        // Tab 2 Wallpapers & Aero Glass
        public string WpHeaderFmt;
        public string WpDesc;
        public string BtnApplyWp;
        public string BtnOpenWpDir;

        public string DwmHeaderFull;
        public string DwmHeaderNoWp;
        public string DwmStateChecking;
        public string DwmStateOn;
        public string DwmStateOff;
        public string DwmDesc;
        public string BtnEnableGlass;
        public string BtnDisableGlass;
        public string BtnOpenDwmGui;

        // Tab 3 Section 1: Auto-Start & Localization
        public string Sec1Title;
        public string LblAutoStart;
        public string ChkAutoRb;
        public string ChkAutoOs;
        public string ChkAutoDwm;
        public string BtnSaveAuto;
        public string BtnAutoOffAll;

        public string LblLocalLang;
        public string LangAutoOptionFmt;
        public string BtnApplyLocalLang;
        public string LangStateReadyFmt;
        public string LangStateFallbackFmt;
        public string LangStatePendingFmt;

        // Tab 3 Section 2: Plugin Versions & Online Updater
        public string Sec2Title;
        public string BundledOfflineBanner;
        public string ColComponent;
        public string ColInstalledVer;
        public string ColLatestVer;
        public string ColStatusNote;
        public string ChkUpdRb;
        public string ChkUpdOs;
        public string ChkUpdDwm;
        public string VerChecking;
        public string VerNotInstalled;
        public string VerInstalled;
        public string VerUnchecked;
        public string VerQueryFailed;
        public string VerNetTimeout;
        public string VerNoReleaseInfo;
        public string NoteNotInstalled;
        public string NoteNewVersion;
        public string NoteUpToDate;
        public string BtnCheckUpdates;
        public string BtnRunUpdates;

        // Tab 3 Section 3: Environment Detection & Cross-PC Deploy
        public string Sec3Title;
        public string BadgeDn10Title;
        public string BadgeDn9Title;
        public string BadgeCoreTitle;
        public string BadgeSymTitle;
        public string EnvReadyVerFmt;
        public string EnvCoreReady;
        public string EnvCorePending;
        public string EnvSymReady;
        public string EnvSymPending;
        public string ChkSysOpt;
        public string OsArchDesc;
        public string BtnSyncSym;
        public string BtnSyncSymTip;
        public string BtnDeployLocal;
        public string BtnDeployLatest;

        // Footer & Live Status / Dialog Messages
        public string StatusReady;
        public string StatusAppliedPresetFmt;
        public string StatusSavedTaskbarFmt;
        public string StatusRestoredNativeFullFmt;
        public string StatusRestoredNativeNoWpFmt;
        public string StatusAppliedWpFmt;
        public string StatusSwitchingToFmt;
        public string StatusBootstrapInit;
        public string StatusBootstrapCancelled;
        public string StatusBootstrapDoneFmt;
        public string StatusDwmTurningOff;
        public string StatusDwmTurningOn;
        public string StatusDwmFirstSymOn;
        public string StatusDwmToggledOnFmt;
        public string StatusDwmToggledOffFmt;
        public string StatusAdminCancelled;
        public string StatusDn9Installing;
        public string StatusDn9OpenedGui;
        public string StatusDn9Failed;
        public string StatusOpenedDwmGui;
        public string StatusAutoSavedFmt;
        public string StatusAutoSavedPartial;
        public string StatusAppliedLangFmt;
        public string StatusAppliedLangFallbackFmt;
        public string StatusCheckingGitHub;
        public string StatusCheckDoneFmt;
        public string StatusDownloadingUpdates;
        public string StatusDownloadingPluginFmt;
        public string StatusDownloadFailedFmt;
        public string StatusApplyingAdminUpdates;
        public string StatusUpdatesDoneFmt;
        public string StatusSyncingSymbols;
        public string StatusSyncCancelled;
        public string StatusSyncDoneFmt;
        public string StatusSyncFailed;
        public string StatusDeployLocalInit;
        public string StatusDeployStep1;
        public string StatusDeployCancelled;
        public string StatusDeployStep2;

        // Background Elevated Live Progress Strings
        public string ProgDownloadMbPctFmt;
        public string ProgDownloadMbFmt;
        public string ProgMatchingPdbFmt;
        public string ProgDownloadingDotNetFmt;
        public string ProgInstallingDotNetFmt;
        public string ProgWingetDotNetFmt;
        public string ProgExtractingCore;
        public string ProgInstallingOpenShell;
        public string ProgApplyingLocalLang;
        public string ProgCheckingDn10;
        public string ProgCheckingDn9;
        public string ProgMatchingDwmSym;
        public string ProgBootstrapAllDone;
        public string ProgStartingDwmEngine;

        // MessageBox Dialogs
        public string DlgBootstrapTitle;
        public string DlgBootstrapBodyFmt;
        public string DlgNeedDn9Title;
        public string DlgNeedDn9Body;
        public string DlgTipTitle;
        public string DlgSelectPluginBody;
        public string DlgDeployLatestTitle;
        public string DlgDeployLatestBody;

        // Tab 4: About, Open-Source Credits & App Self-Update
        public string Tab4Header;
        public string AboutProjSecTitle;
        public string AboutProjDesc;
        public string AboutEditionFull;
        public string AboutEditionLite;
        public string AboutMetaFmt;
        public string AboutLblReleases;
        public string BtnOpenProjRepo;
        public string BtnOpenProjReleases;
        public string BtnCheckSelfUpdate;
        public string BtnRunSelfUpdate;
        public string AboutSelfStateIdle;
        public string AboutSelfChecking;
        public string AboutSelfUpToDateFmt;
        public string AboutSelfNewVerFmt;
        public string AboutSelfCheckErrFmt;
        public string AboutSelfDownloadingFmt;
        public string AboutSelfApplying;
        public string AboutPluginsSecTitle;
        public string AboutRbMeta;
        public string AboutRbDesc;
        public string AboutOsMeta;
        public string AboutOsDesc;
        public string AboutDwmMeta;
        public string AboutDwmDesc;
        public string BtnVisitRepo;
        public string AboutLicenseNote;
        public string AboutWallpaperNote;
        public string GlassBadgeClickTip;
        public string LblUnifiedGlass;
        public string GlassPresetOff;
        public string GlassPresetClassic;
        public string GlassPresetFull;
        public string StatusAppliedGlassPctFmt;
        public string BadgeActiveTheme;
        public string BtnRestoreOrigWp;
        public string StatusRestoredWpOnlyFmt;
        public string WpCatAll;
        public string BtnPrevWp;
        public string BtnNextWp;
        public string WpDoubleClickHint;
        public string BtnAutoFixEnv;
        public string BtnManualDotNet;
        public string DnBadgeClickTip;
        public string DnDlgTitle;
        public string DnDlgIntro;
        public string DnDlgCopyUrl;
        public string DnDlgOpenBrowser;
        public string DnDlgCopiedFmt;
        public string DnDlgOpenPortal;
        public string DnDlgAltTip;
        public string DnDlgRecheck;
        public string BtnUpgradeToFmt;
    }

    public static class L10n
    {
        public static readonly LanguageOption[] SupportedLanguages = new[]
        {
            new LanguageOption { Code = "zh-CN", NativeLabel = "简体中文 (Simplified Chinese)" },
            new LanguageOption { Code = "zh-TW", NativeLabel = "繁體中文 (Traditional Chinese)" },
            new LanguageOption { Code = "en-US", NativeLabel = "English" },
            new LanguageOption { Code = "ja-JP", NativeLabel = "日本語 (Japanese)" },
            new LanguageOption { Code = "ko-KR", NativeLabel = "한국어 (Korean)" },
            new LanguageOption { Code = "de-DE", NativeLabel = "Deutsch (German)" },
            new LanguageOption { Code = "fr-FR", NativeLabel = "Français (French)" },
            new LanguageOption { Code = "es-ES", NativeLabel = "Español (Spanish)" },
            new LanguageOption { Code = "ru-RU", NativeLabel = "Русский (Russian)" },
            new LanguageOption { Code = "pt-BR", NativeLabel = "Português (Portuguese)" }
        };

        static Dictionary<string, UiText> _dict;

        [DllImport("kernel32.dll")]
        static extern ushort GetUserDefaultUILanguage();

        public static CultureInfo GetOsCulture()
        {
            try
            {
                ushort langId = GetUserDefaultUILanguage();
                if (langId != 0)
                {
                    var winCi = CultureInfo.GetCultureInfo((int)langId);
                    if (winCi != null && !string.IsNullOrEmpty(winCi.Name))
                        return winCi;
                }
            }
            catch { }
            try
            {
                var inst = CultureInfo.InstalledUICulture;
                if (inst != null && !string.IsNullOrEmpty(inst.Name)) return inst;
                var cur = CultureInfo.CurrentUICulture;
                if (cur != null && !string.IsNullOrEmpty(cur.Name)) return cur;
            }
            catch { }
            return new CultureInfo("en-US");
        }

        public static bool IsTraditionalChinese(string cultureName)
        {
            if (string.IsNullOrEmpty(cultureName)) return false;
            string c = cultureName.ToLowerInvariant();
            return c.Contains("tw") || c.Contains("hk") || c.Contains("mo") || c.Contains("hant") || c.Contains("cht");
        }

        public static string ResolveAppUiLang(string savedPref)
        {
            EnsureInitialized();
            if (!string.IsNullOrEmpty(savedPref) && !string.Equals(savedPref, "Auto", StringComparison.OrdinalIgnoreCase))
            {
                if (_dict.ContainsKey(savedPref)) return savedPref;
                return MapCultureToSupportedUiCode(savedPref);
            }

            string osName = GetOsCulture().Name;
            return MapCultureToSupportedUiCode(osName);
        }

        public static string MapCultureToSupportedUiCode(string cultureName)
        {
            if (string.IsNullOrEmpty(cultureName)) return "en-US";
            string low = cultureName.ToLowerInvariant();
            if (low.StartsWith("zh")) return IsTraditionalChinese(low) ? "zh-TW" : "zh-CN";
            if (low.StartsWith("ja")) return "ja-JP";
            if (low.StartsWith("ko")) return "ko-KR";
            if (low.StartsWith("de")) return "de-DE";
            if (low.StartsWith("fr")) return "fr-FR";
            if (low.StartsWith("es")) return "es-ES";
            if (low.StartsWith("ru")) return "ru-RU";
            if (low.StartsWith("pt")) return "pt-BR";
            return "en-US";
        }

        public static string ResolveTargetPluginCulture(string savedPref)
        {
            if (!string.IsNullOrEmpty(savedPref) && !string.Equals(savedPref, "Auto", StringComparison.OrdinalIgnoreCase))
                return savedPref;
            return GetOsCulture().Name;
        }

        public static string GetLanguageNativeShortName(string code)
        {
            if (string.IsNullOrEmpty(code)) return "English";
            string low = code.ToLowerInvariant();
            if (low.StartsWith("zh")) return IsTraditionalChinese(low) ? "繁體中文" : "简体中文";
            if (low.StartsWith("ja")) return "日本語";
            if (low.StartsWith("ko")) return "한국어";
            if (low.StartsWith("de")) return "Deutsch";
            if (low.StartsWith("fr")) return "Français";
            if (low.StartsWith("es")) return "Español";
            if (low.StartsWith("ru")) return "Русский";
            if (low.StartsWith("pt")) return "Português";
            if (low.StartsWith("en")) return "English";
            try
            {
                var ci = new CultureInfo(code);
                if (!string.IsNullOrEmpty(ci.NativeName)) return ci.NativeName;
            }
            catch { }
            return code;
        }

        // 1. RetroBar exact embedded language resolver with automatic English fallback
        public static string ResolveRetroBarLanguage(string targetCulture, out bool fellBackToEnglish)
        {
            fellBackToEnglish = false;
            if (string.IsNullOrEmpty(targetCulture)) { fellBackToEnglish = true; return "English"; }
            string low = targetCulture.ToLowerInvariant();

            if (low == "en-gb") return "English (United Kingdom)";
            if (low.StartsWith("en")) return "English";
            if (low.StartsWith("zh")) return IsTraditionalChinese(low) ? "\u4e2d\u6587(\u7e41\u9ad4)" : "\u4e2d\u6587(\u7b80\u4f53)";
            if (low.StartsWith("ja")) return "\u65e5\u672c\u8a9e";
            if (low.StartsWith("ko")) return "\ud55c\uad6d\uc5b4";
            if (low.StartsWith("de")) return "Deutsch";
            if (low.StartsWith("fr")) return "fran\u00e7ais";
            if (low.StartsWith("es")) return "espa\u00f1ol";
            if (low.StartsWith("ru")) return "\u0440\u0443\u0441\u0441\u043a\u0438\u0439";
            if (low.StartsWith("pt")) return "portugu\u00eas";
            if (low.StartsWith("it")) return "italiano";
            if (low.StartsWith("nl")) return "Nederlands";
            if (low.StartsWith("pl")) return "polski";
            if (low.StartsWith("tr")) return "T\u00fcrk\u00e7e";
            if (low.StartsWith("vi")) return "Ti\u1ebfng Vi\u1ec7t";
            if (low.StartsWith("id")) return "Indonesia";
            if (low.StartsWith("sv")) return "svenska";
            if (low.StartsWith("cs")) return "\u010de\u0161tina";
            if (low.StartsWith("da")) return "dansk";
            if (low.StartsWith("fi")) return "Suomi";
            if (low.StartsWith("el")) return "\u03b5\u03bb\u03bb\u03b7\u03bd\u03b9\u03ba\u03ac";
            if (low.StartsWith("hu")) return "magyar";
            if (low.StartsWith("nb") || low.StartsWith("nn") || low.StartsWith("no")) return "Norsk (bokm\u00e5l)";
            if (low.StartsWith("ro")) return "rom\u00e2n\u0103";
            if (low.StartsWith("sk")) return "sloven\u010dina";
            if (low.StartsWith("sl")) return "sloven\u0161\u010dina";
            if (low.StartsWith("uk")) return "\u0443\u043a\u0440\u0430\u0457\u043d\u0441\u044c\u043a\u0430";
            if (low.StartsWith("ar")) return "\u0627\u0644\u0639\u0631\u0628\u064a\u0629";
            if (low.StartsWith("he")) return "\u05e2\u05d1\u05e8\u05d9\u05ea";
            if (low.StartsWith("th")) return "\u0e44\u0e17\u0e22";
            if (low.StartsWith("fa")) return "\u0641\u0627\u0631\u0633\u06cc";
            if (low.StartsWith("bg")) return "\u0431\u044a\u043b\u0433\u0430\u0440\u0441\u043a\u0438";
            if (low.StartsWith("hr")) return "hrvatski";
            if (low.StartsWith("ca")) return "catal\u00e0";
            if (low.StartsWith("ms")) return "Melayu";

            fellBackToEnglish = true;
            return "English";
        }

        // 2. Open-Shell language DLL resolver with automatic English fallback
        public static string NormalizeOpenShellCandidate(string targetCulture)
        {
            if (string.IsNullOrEmpty(targetCulture)) return "en-US";
            string low = targetCulture.ToLowerInvariant();
            if (low.StartsWith("en")) return "en-US";
            if (low.StartsWith("zh")) return IsTraditionalChinese(low) ? "zh-TW" : "zh-CN";
            if (low.StartsWith("ja")) return "ja-JP";
            if (low.StartsWith("ko")) return "ko-KR";
            if (low.StartsWith("de")) return "de-DE";
            if (low.StartsWith("fr")) return "fr-FR";
            if (low.StartsWith("es")) return "es-ES";
            if (low.StartsWith("ru")) return "ru-RU";
            if (low.StartsWith("pt")) return "pt-BR";
            if (low.StartsWith("it")) return "it-IT";
            if (low.StartsWith("nl")) return "nl-NL";
            if (low.StartsWith("pl")) return "pl-PL";
            if (low.StartsWith("tr")) return "tr-TR";
            if (low.StartsWith("cs")) return "cs-CZ";
            if (low.StartsWith("sv")) return "sv-SE";
            if (low.StartsWith("hu")) return "hu-HU";
            if (low.StartsWith("ro")) return "ro-RO";
            if (low.StartsWith("bg")) return "bg-BG";
            if (low.StartsWith("fa")) return "fa-IR";
            return targetCulture;
        }

        public static string ResolveOpenShellLanguage(string targetCulture, string bundledLangDir, string progDataLangDir, string installDir, out bool fellBackToEnglish)
        {
            fellBackToEnglish = false;
            string candidate = NormalizeOpenShellCandidate(targetCulture);
            if (string.Equals(candidate, "en-US", StringComparison.OrdinalIgnoreCase))
                return "en-US";

            string dllName = candidate + ".dll";
            bool hasDll = (!string.IsNullOrEmpty(bundledLangDir) && File.Exists(Path.Combine(bundledLangDir, dllName)))
                       || (!string.IsNullOrEmpty(progDataLangDir) && File.Exists(Path.Combine(progDataLangDir, dllName)))
                       || (!string.IsNullOrEmpty(installDir) && File.Exists(Path.Combine(installDir, dllName)));

            if (hasDll)
                return candidate;

            fellBackToEnglish = true;
            return "en-US";
        }

        // 3. DWMBlurGlass XML language resolver with automatic English fallback
        public static string ResolveDwmXmlFileName(string targetCulture, string templatesDir, out bool fellBackToEnglish)
        {
            fellBackToEnglish = false;
            if (string.IsNullOrEmpty(targetCulture)) { fellBackToEnglish = true; return "en-US.xml"; }
            string low = targetCulture.ToLowerInvariant();
            if (low.StartsWith("en")) return "en-US.xml";

            if (string.IsNullOrEmpty(templatesDir) || !Directory.Exists(templatesDir))
            {
                fellBackToEnglish = true;
                return "en-US.xml";
            }

            string exact = targetCulture + ".xml";
            if (File.Exists(Path.Combine(templatesDir, exact)))
                return exact;

            if (low.StartsWith("zh"))
            {
                string zhFile = IsTraditionalChinese(low) ? "zh-TW.xml" : "zh-CN.xml";
                if (File.Exists(Path.Combine(templatesDir, zhFile))) return zhFile;
            }
            else if (low.StartsWith("es"))
            {
                if (low == "es-mx" && File.Exists(Path.Combine(templatesDir, "es-MX.xml"))) return "es-MX.xml";
                if (File.Exists(Path.Combine(templatesDir, "es-ES.xml"))) return "es-ES.xml";
                if (File.Exists(Path.Combine(templatesDir, "es.xml"))) return "es.xml";
            }
            else if (low.StartsWith("pt"))
            {
                if (low == "pt-pt" && File.Exists(Path.Combine(templatesDir, "pt-PT.xml"))) return "pt-PT.xml";
                if (File.Exists(Path.Combine(templatesDir, "pt-BR.xml"))) return "pt-BR.xml";
            }
            else
            {
                string baseLang = targetCulture.Split('-')[0];
                if (!string.IsNullOrEmpty(baseLang))
                {
                    string baseExact = baseLang + ".xml";
                    if (File.Exists(Path.Combine(templatesDir, baseExact))) return baseExact;
                    string[] matches = Directory.GetFiles(templatesDir, baseLang + "-*.xml");
                    if (matches != null && matches.Length > 0)
                        return Path.GetFileName(matches[0]);
                }
            }

            fellBackToEnglish = true;
            return "en-US.xml";
        }

        public static UiText Get(string savedPref)
        {
            EnsureInitialized();
            string code = ResolveAppUiLang(savedPref);
            UiText t;
            if (_dict.TryGetValue(code, out t)) return t;
            return _dict["en-US"];
        }

        static Dictionary<string, string> BuildMap(params string[] kv)
        {
            var d = new Dictionary<string, string>(StringComparer.Ordinal);
            for (int i = 0; i + 1 < kv.Length; i += 2)
                d[kv[i]] = kv[i + 1];
            return d;
        }

        static void EnsureInitialized()
        {
            if (_dict != null) return;
            _dict = new Dictionary<string, UiText>(StringComparer.OrdinalIgnoreCase);

            // ==================== 1. zh-CN (简体中文) ====================
            _dict["zh-CN"] = new UiText
            {
                Code = "zh-CN",
                FontFamily = "Microsoft YaHei UI, Segoe UI",
                AppTitle = "Windows 经典主题中心",
                AuthorCredit = "作者：KKpoler",
                StartupErrPrefix = "启动异常：\n",
                MissingPayloadErr = "内置资源包缺失 (RetroPayload.zip)。",
                GlassBadgeChecking = "毛玻璃检测中",
                GlassBadgeOn = "窗口毛玻璃：已开启",
                GlassBadgeOff = "窗口毛玻璃：已关闭",
                Tab1Header = "  经典 Windows 主题库  ",
                Tab2HeaderFull = "  壁纸库与窗口毛玻璃  ",
                Tab2HeaderNoWp = "  窗口毛玻璃效果  ",
                Tab3Header = "  环境部署 · 本地化语言 · 版本与自启  ",
                LblTaskbarStyle = "任务栏样式：",
                StyleIconOnly = "纯图标 (无文字)",
                StyleCompactText = "精简带文字 (紧凑)",
                StyleClassicText = "经典带文字 (宽按钮)",
                StyleShortIconOnly = "纯图标",
                StyleShortCompact = "精简带文字",
                StyleShortClassic = "经典带文字",
                LblScale = "缩放比例：",
                ScaleAuto = "自适应屏幕",
                Scale100 = "100% (1080P)",
                Scale120 = "120% (2K 默认)",
                Scale125 = "125% (稍大)",
                Scale150 = "150% (4K 推荐)",
                ChkMultiMon = "多屏同步",
                ChkMultiMonTip = "连接双屏或多显示器时在所有屏幕同步显示经典任务栏",
                BtnRestoreNative = "恢复系统原生桌面",
                BtnRestoreNativeTip = "退出经典任务栏与开始菜单，恢复 Windows 原生桌面",
                ThemeNames = BuildMap(
                    "Vista", "Windows Vista Aero",
                    "Win7", "Windows 7 Aero",
                    "VistaBasic", "Windows Vista Basic（简装版）",
                    "Longhorn", "Windows Longhorn 4074（开发版）",
                    "Win81", "Windows 8.1 Metro 扁平经典",
                    "WinXP", "Windows XP 经典蓝（Luna Blue）",
                    "WinXPOlive", "Windows XP 橄榄绿（Olive Green）",
                    "WinXPSilver", "Windows XP 金属银（Silver）",
                    "WinXPRoyale", "Windows XP Royale（皇家水晶蓝）",
                    "WinXPZune", "Windows XP Zune / Noir（暗黑橙）",
                    "Win2003", "Windows Server 2003（经典银色）",
                    "Win2000", "Windows 2000 专业版经典",
                    "WinMe", "Windows Me（千禧版经典）",
                    "Win98", "Windows 98 怀旧经典",
                    "Win95", "Windows 95 初代经典"
                ),
                ThemeSubtitles = BuildMap(
                    "Vista", "黑曜毛玻璃圆球 · Aero 菜单 · 原版极光 2K",
                    "Win7", "冰蓝毛玻璃 · 双行时间日期与桌面预览 · 原版 Harmony",
                    "VistaBasic", "非透明高光黑灰栏 · Basic 蓝青菜单 · Vista 原版默认",
                    "Longhorn", "石板灰毛玻璃 · 暗曜搜索菜单 · 原版麦田 2K",
                    "Win81", "原生透视窗扁平透明栏 · Win8 菜单 · 原版黄橙几何默认",
                    "WinXP", "绿色开始按钮 · 双栏蓝菜单 · 原版 Bliss 草原",
                    "WinXPOlive", "官方庄园绿任务栏 · 橄榄绿菜单 · 原版 Autumn 秋林",
                    "WinXPSilver", "Luna 圆角银灰任务栏 · 银色菜单 · 原版 Ascent 雪山",
                    "WinXPRoyale", "Media Center 高光蓝 · 水晶绿按钮 · 原版 Energy Bliss",
                    "WinXPZune", "官方曜石黑任务栏 + 橙色按钮 · 原版 Vortec 星空",
                    "Win2003", "拉丝钛银金属开始按钮与高光栏 · 银色菜单 · 原版银灰壁纸",
                    "Win2000", "干练暖灰立体栏 · 3D 单栏经典菜单 · 原版 Win2000 默认壁纸",
                    "WinMe", "千禧暖灰立体栏 · 3D 单栏菜单 · 原版 Windows Me 默认壁纸",
                    "Win98", "立体快速启动栏 · 竖排单栏菜单 · 原版 Win98 四色旗默认壁纸",
                    "Win95", "初代无快速启动 3D 栏 · 竖排单栏菜单 · 原版 Win95 蓝天白云"
                ),
                WpHeaderFmt = "1. 内置 {0} 张历代系统默认 2K / 4K 高清壁纸库（实时缩略图预览）",
                WpDesc = "已补齐 Windows 95 / 98 / Me / 2000 / Server 2003 / XP 全系 / Longhorn / Vista / Win7 / Win8.1 / Win10 / Win11 原版壁纸：",
                BtnApplyWp = "应用所选壁纸",
                BtnOpenWpDir = "打开壁纸目录",
                DwmHeaderFull = "2. 全局窗口 Aero 毛玻璃效果（DWMBlurGlass 直接开关）",
                DwmHeaderNoWp = "全局窗口 Aero 毛玻璃效果（DWMBlurGlass 直接开关 · 无壁纸精简版保留当前系统壁纸）",
                DwmStateChecking = "当前状态：检测中...",
                DwmStateOn = "当前状态：窗口 Aero 毛玻璃已开启",
                DwmStateOff = "当前状态：窗口 Aero 毛玻璃已关闭",
                DwmDesc = "内置已调校的 Vista Aero 稳定配置（自动识别 Win10 / Win11 适配窗口边框，首次开启如缺少当前系统内核符号将自动联网匹配下载）。",
                BtnEnableGlass = "开启毛玻璃",
                BtnDisableGlass = "关闭毛玻璃",
                BtnOpenDwmGui = "打开高级参数界面",
                Sec1Title = "2. 开机自启动与本地化语言设置",
                LblAutoStart = "开机自启动：",
                ChkAutoRb = "RetroBar 任务栏",
                ChkAutoOs = "Open-Shell 开始菜单",
                ChkAutoDwm = "DWMBlurGlass 毛玻璃",
                BtnSaveAuto = "保存自启",
                BtnAutoOffAll = "全部关闭",
                LblLocalLang = "本地化语言：",
                LangAutoOptionFmt = "跟随系统语言 ({0})",
                BtnApplyLocalLang = "应用本地化语言",
                LangStateReadyFmt = "已同步：{0}",
                LangStateFallbackFmt = "已同步：{0}（部分不支持插件已回退英语）",
                LangStatePendingFmt = "目标语言：{0}（点击右侧按钮应用到插件）",
                Sec2Title = "3. 插件当前版本查看与在线选择更新（连接 GitHub 官方仓库）",
                BundledOfflineBanner = "已内置离线捆绑三件套（RetroBar / Open-Shell / DWMBlurGlass），切换主题或点击「一键初始化」即可自动安装，无需联网下载；下方仅用于可选追更 GitHub 最新版。",
                ColComponent = "勾选要更新的组件",
                ColInstalledVer = "当前已装版本",
                ColLatestVer = "GitHub 最新版本",
                ColStatusNote = "状态说明",
                ChkUpdRb = "RetroBar (经典任务栏)",
                ChkUpdOs = "Open-Shell (开始菜单)",
                ChkUpdDwm = "DWMBlurGlass (毛玻璃)",
                VerChecking = "检测中...",
                VerNotInstalled = "未安装",
                VerInstalled = "已安装",
                VerUnchecked = "未检查",
                VerQueryFailed = "查询失败",
                VerNetTimeout = "网络超时",
                VerNoReleaseInfo = "未获取到版本信息",
                NoteNotInstalled = "已内置离线包，切主题或一键初始化即可自动安装（无需下载）",
                NoteNewVersion = "发现新版本！已自动勾选",
                NoteUpToDate = "已是最新版本（仍可勾选重装）",
                BtnCheckUpdates = "检查在线最新版本",
                BtnRunUpdates = "下载并更新所选插件",
                Sec3Title = "1. 系统运行环境检测与跨 Win10 / Win11 新电脑一键部署",
                BadgeDn10Title = ".NET 10 桌面运行时",
                BadgeDn9Title = ".NET 9 桌面运行时",
                BadgeCoreTitle = "核心美化组件",
                BadgeSymTitle = "本机 DWM 内核符号",
                EnvReadyVerFmt = "已就绪 v{0}",
                EnvCoreReady = "已完整部署",
                EnvCorePending = "待初始化",
                EnvSymReady = "已匹配本机内核",
                EnvSymPending = "待匹配当前系统",
                ChkSysOpt = "自动开启系统透明效果并适配 Win10 / Win11 边框与菜单对齐",
                OsArchDesc = "内置微软官方 CDN 直连下载器（无需预装应用商店或 winget，自动匹配当前系统版本内核符号）",
                BtnSyncSym = "匹配本机符号",
                BtnSyncSymTip = "系统更新后或新电脑上单独匹配下载当前 Windows 内核 DWM 符号",
                BtnDeployLocal = "一键初始化本机环境",
                BtnDeployLatest = "部署全套最新环境",
                StatusReady = "就绪：选择任意经典主题或功能即可立即生效。",
                StatusAppliedPresetFmt = "已应用：{0}（{1} · 缩放 {2}% · {3}）",
                StatusSavedTaskbarFmt = "已保存任务栏设置：{0} · 缩放 {1}%（点击任意主题卡片即可启动应用）",
                StatusRestoredNativeFullFmt = "已安全退出经典任务栏与菜单，恢复系统原生桌面与默认壁纸（{0}）",
                StatusRestoredNativeNoWpFmt = "已安全退出经典任务栏与菜单，恢复系统原生桌面（{0}）",
                StatusAppliedWpFmt = "已应用壁纸：{0}（{1}）",
                StatusSwitchingToFmt = "正在切换到 {0} ...",
                StatusBootstrapInit = "正在请求管理员权限并初始化运行环境...",
                StatusBootstrapCancelled = "已取消环境初始化。",
                StatusBootstrapDoneFmt = "本机运行环境初始化完成！（{0}）",
                StatusDwmTurningOff = "正在关闭全局窗口毛玻璃...",
                StatusDwmTurningOn = "正在开启全局窗口毛玻璃...",
                StatusDwmFirstSymOn = "首次开启：正在自动匹配下载当前系统内核符号并开启毛玻璃...",
                StatusDwmToggledOnFmt = "已开启全局窗口 Aero 毛玻璃（{0}）",
                StatusDwmToggledOffFmt = "已关闭全局窗口 Aero 毛玻璃（{0}）",
                StatusAdminCancelled = "已取消操作（未授予管理员权限）。",
                StatusDn9Installing = "正在下载并安装 .NET 9 桌面运行时...",
                StatusDn9OpenedGui = "已安装 .NET 9 并打开 DWMBlurGlass 高级设置界面。",
                StatusDn9Failed = "未完成 .NET 9 桌面运行时安装。",
                StatusOpenedDwmGui = "已打开 DWMBlurGlass 高级设置界面。",
                StatusAutoSavedFmt = "开机自启设置已保存生效（{0}）",
                StatusAutoSavedPartial = "已保存当前用户自启项（DWM 毛玻璃计划任务未授予管理员权限）。",
                StatusAppliedLangFmt = "已应用界面与三款插件本地化语言：{0}（{1}）",
                StatusAppliedLangFallbackFmt = "已应用本地化语言：{0}（不支持该语言的插件已自动默认英语 · {1}）",
                StatusCheckingGitHub = "正在连接 GitHub 检查三款插件的最新官方版本...",
                StatusCheckDoneFmt = "版本检查完成（{0}）。可自由勾选需要更新或重装的组件。",
                StatusDownloadingUpdates = "正在从 GitHub 下载所选插件更新包，请稍候...",
                StatusDownloadingPluginFmt = "正在下载最新 {0} ({1}) ...",
                StatusDownloadFailedFmt = "下载更新失败：{0}",
                StatusApplyingAdminUpdates = "下载完成，正在请求管理员权限应用更新并同步本地化配置...",
                StatusUpdatesDoneFmt = "所选插件已全部更新完成！（{0}）",
                StatusSyncingSymbols = "正在从微软官方符号服务器匹配并下载当前 Windows 版本的 DWM 内核符号...",
                StatusSyncCancelled = "已取消符号匹配操作。",
                StatusSyncDoneFmt = "当前系统 DWM 内核符号已匹配就绪！（{0}）",
                StatusSyncFailed = "符号下载未完成，请检查网络连接后重试。",
                StatusDeployLocalInit = "正在一键初始化本机环境（安装内置组件、补齐 .NET 运行时并自动匹配本机 DWM 符号）...",
                StatusDeployStep1 = "第 1/2 步：正在部署最新 .NET 9 & .NET 10 运行时并匹配本机 DWM 符号...",
                StatusDeployCancelled = "已取消系统环境部署。",
                StatusDeployStep2 = "第 2/2 步：正在检查并拉取 GitHub 最新插件版本...",
                ProgDownloadMbPctFmt = "{0}：{1:0.0} / {2:0.0} MB ({3}%)...",
                ProgDownloadMbFmt = "{0}：已下载 {1:0.0} MB...",
                ProgMatchingPdbFmt = "正在匹配下载本机 DWM 内核符号 ({0})",
                ProgDownloadingDotNetFmt = "正在从微软官方服务器下载 .NET {0} 桌面运行时",
                ProgInstallingDotNetFmt = "正在静默安装 .NET {0} 桌面运行时，请稍候...",
                ProgWingetDotNetFmt = "正在通过系统包管理器补齐 .NET {0} 桌面运行时...",
                ProgExtractingCore = "正在校验并释放内置核心美化组件包...",
                ProgInstallingOpenShell = "[1/4] 正在静默安装 Open-Shell 开始菜单组件...",
                ProgApplyingLocalLang = "[1/4] 正在配置插件本地化语言包与系统兼容项...",
                ProgCheckingDn10 = "[2/4] 正在检查并部署 .NET 10 桌面运行时...",
                ProgCheckingDn9 = "[3/4] 正在检查并部署 .NET 9 桌面运行时...",
                ProgMatchingDwmSym = "[4/4] 正在校验并匹配当前 Windows 版本 DWM 内核符号...",
                ProgBootstrapAllDone = "系统运行环境初始化全部完成！",
                ProgStartingDwmEngine = "正在启动 DWM 全局窗口 Aero 毛玻璃引擎...",
                DlgBootstrapTitle = "新电脑环境自动初始化",
                DlgBootstrapBodyFmt = "检测到当前电脑尚未初始化运行环境（缺少 Open-Shell 或 .NET 10 桌面运行时）。\n\n是否立即一键自动部署并应用「{0}」？\n（底部状态栏将实时显示下载与安装进度，默认不开启开机自启）",
                DlgNeedDn9Title = "需要 .NET 9 桌面运行时",
                DlgNeedDn9Body = "打开 DWMBlurGlass 高级图形界面需要 .NET 9 桌面运行时（日常直接开关毛玻璃无需此界面）。\n\n是否立即自动下载安装 .NET 9 桌面运行时并打开高级界面？",
                DlgTipTitle = "提示",
                DlgSelectPluginBody = "请先勾选至少一个需要更新的插件！",
                DlgDeployLatestTitle = "部署全套最新系统环境",
                DlgDeployLatestBody = "将执行全套最新系统环境部署：\n\n1. 直连微软官方服务器安装/升级最新 .NET 9 与 .NET 10 桌面运行时（无需 winget）；\n2. 自动匹配并下载当前 Windows 版本对应的 DWM 内核符号及 Win10/11 兼容参数；\n3. 自动从 GitHub 拉取并更新最新的 RetroBar、Open-Shell 与 DWMBlurGlass，且同步应用本地化语言。\n\n是否立即开始？",
                Tab4Header = "  关于与自动更新  ",
                AboutProjSecTitle = "1. 本项目 GitHub 官方发布页与主程序自动更新",
                AboutProjDesc = "便携单文件 Windows 经典桌面美化与环境中心，一键还原 Win95 至 Win8.1 共 15 款经典主题，支持 10 国语言自适应与跨电脑免配置部署。",
                AboutEditionFull = "完整带壁纸版",
                AboutEditionLite = "无壁纸精简版",
                AboutMetaFmt = "作者：KKpoler (@nomooner)   |   当前运行形态：{0}",
                AboutLblReleases = "官方发布页：",
                BtnOpenProjRepo = "访问项目主页",
                BtnOpenProjReleases = "打开 GitHub 发布页",
                BtnCheckSelfUpdate = "检查主程序更新",
                BtnRunSelfUpdate = "自动下载并更新主程序",
                AboutSelfStateIdle = "点击「检查主程序更新」可直连 GitHub Releases 检测本项目最新发布版本。",
                AboutSelfChecking = "正在连接 GitHub Releases 检查主程序最新版本...",
                AboutSelfUpToDateFmt = "当前主程序已是最新发布版本（{0}）！",
                AboutSelfNewVerFmt = "发现主程序新版本 {0}！点击「自动下载并更新主程序」即可无缝替换并自动重启。",
                AboutSelfCheckErrFmt = "检查主程序更新失败：{0}",
                AboutSelfDownloadingFmt = "正在下载新版主程序 ({0})，请稍候...",
                AboutSelfApplying = "下载校验完成，正在无缝替换主程序并自动重启...",
                AboutPluginsSecTitle = "2. 内置三大开源插件来源、许可证与项目地址",
                AboutRbMeta = "作者：dremin   |   开源协议：MIT License",
                AboutRbDesc = "高精度还原 Windows 95 / 98 / Me / 2000 / Server 2003 / XP / Longhorn / Vista / 7 / 8.1 经典任务栏核心引擎。",
                AboutOsMeta = "作者：Open-Shell Team (源自 Classic Shell)   |   开源协议：MIT License",
                AboutOsDesc = "提供经典单栏、Windows XP 双栏及 Vista / Win7 Aero 毛玻璃开始菜单引擎与官方多语言资源包。",
                AboutDwmMeta = "作者：Maplespe   |   开源协议：LGPL-3.0 License",
                AboutDwmDesc = "提供 Windows 10 / 11 全局 DWM 窗口标题栏 Aero 毛玻璃渲染、反射纹理及内核符号自动匹配。",
                BtnVisitRepo = "访问项目地址",
                AboutLicenseNote = "开源致谢声明：本项目遵循各上游组件开源许可证（MIT / LGPL-3.0）集成官方原版组件与精细调校配置，在此向三位核心开源作者致谢。您可随时访问上述官方仓库或在「环境部署」页独立更新任意组件。",
                AboutWallpaperNote = "壁纸版权说明：完整版所附带的经典风格壁纸均为面向现代 2K / 4K 高分屏重绘渲染的高清图像，其原始视觉设计及对应操作系统商标版权均归Microsoft Corporation所有，仅供非商业桌面怀旧交流使用。",
                GlassBadgeClickTip = "点击快速开启或关闭窗口毛玻璃效果",
                LblUnifiedGlass = "统一毛玻璃 (Vista/7/8)：",
                GlassPresetOff = "0% 关闭",
                GlassPresetClassic = "65% 经典",
                GlassPresetFull = "100% 全透",
                StatusAppliedGlassPctFmt = "已三端同步应用 {0}% 毛玻璃效果（任务栏 + 开始菜单 + 窗口标题栏）({1})。",
                BadgeActiveTheme = "当前使用",
                BtnRestoreOrigWp = "恢复原系统壁纸",
                StatusRestoredWpOnlyFmt = "已恢复您原来的系统壁纸（{0}），当前任务栏与菜单保持不变。",
                WpCatAll = "全部",
                BtnPrevWp = "◀ 上一张",
                BtnNextWp = "下一张 ▶",
                WpDoubleClickHint = "单击缩略图预览，双击直接设为桌面壁纸",
                BtnAutoFixEnv = "一键补齐 / 修复环境",
                BtnManualDotNet = "手动下载 .NET",
                DnBadgeClickTip = "点击查看官方直链与手动高速下载方式",
                DnDlgTitle = "手动高速下载 .NET 桌面运行时",
                DnDlgIntro = "软件内置 6 线程加速下载；若您所在地区直连微软较慢，可复制下方官方直链使用迅雷、IDM、浏览器或代理工具下载安装，完成后点「重新检测」即可立即生效：",
                DnDlgCopyUrl = "复制直链",
                DnDlgOpenBrowser = "浏览器下载",
                DnDlgCopiedFmt = "已复制 .NET {0} 官方直链到剪贴板，可粘贴到迅雷 / IDM / 浏览器高速下载。",
                DnDlgOpenPortal = "打开微软 .NET 官方总下载页",
                DnDlgAltTip = "提示：也可在终端执行 winget install Microsoft.DotNet.DesktopRuntime.10 或通过常用软件管家搜索 .NET Desktop Runtime 安装。",
                DnDlgRecheck = "重新检测状态",
                BtnUpgradeToFmt = "一键升级至 {0}"
            };

            // ==================== 2. zh-TW (繁體中文) ====================
            _dict["zh-TW"] = new UiText
            {
                Code = "zh-TW",
                FontFamily = "Microsoft JhengHei UI, Segoe UI",
                AppTitle = "Windows 經典主題中心",
                AuthorCredit = "作者：KKpoler",
                StartupErrPrefix = "啟動異常：\n",
                MissingPayloadErr = "內建資源包遺失 (RetroPayload.zip)。",
                GlassBadgeChecking = "毛玻璃偵測中",
                GlassBadgeOn = "視窗毛玻璃：已開啟",
                GlassBadgeOff = "視窗毛玻璃：已關閉",
                Tab1Header = "  經典 Windows 主題庫  ",
                Tab2HeaderFull = "  桌布庫與視窗毛玻璃  ",
                Tab2HeaderNoWp = "  視窗毛玻璃效果  ",
                Tab3Header = "  環境部署 · 在地化語言 · 版本與自啟  ",
                LblTaskbarStyle = "工作列樣式：",
                StyleIconOnly = "純圖示 (無文字)",
                StyleCompactText = "精簡帶文字 (緊湊)",
                StyleClassicText = "經典帶文字 (寬按鈕)",
                StyleShortIconOnly = "純圖示",
                StyleShortCompact = "精簡帶文字",
                StyleShortClassic = "經典帶文字",
                LblScale = "縮放比例：",
                ScaleAuto = "自適應螢幕",
                Scale100 = "100% (1080P)",
                Scale120 = "120% (2K 預設)",
                Scale125 = "125% (稍大)",
                Scale150 = "150% (4K 推薦)",
                ChkMultiMon = "多螢幕同步",
                ChkMultiMonTip = "連接雙螢幕或多顯示器時在所有螢幕顯示經典工作列",
                BtnRestoreNative = "恢復系統原生桌面",
                BtnRestoreNativeTip = "退出經典工作列與開始功能表，恢復 Windows 原生桌面",
                ThemeNames = BuildMap(
                    "Vista", "Windows Vista Aero",
                    "Win7", "Windows 7 Aero",
                    "VistaBasic", "Windows Vista Basic（簡裝版）",
                    "Longhorn", "Windows Longhorn 4074（開發版）",
                    "Win81", "Windows 8.1 Metro 扁平經典",
                    "WinXP", "Windows XP 經典藍（Luna Blue）",
                    "WinXPOlive", "Windows XP 橄欖綠（Olive Green）",
                    "WinXPSilver", "Windows XP 金屬銀（Silver）",
                    "WinXPRoyale", "Windows XP Royale（皇家水晶藍）",
                    "WinXPZune", "Windows XP Zune / Noir（暗黑橙）",
                    "Win2003", "Windows Server 2003（經典銀色）",
                    "Win2000", "Windows 2000 專業版經典",
                    "WinMe", "Windows Me（千禧版經典）",
                    "Win98", "Windows 98 懷舊經典",
                    "Win95", "Windows 95 初代經典"
                ),
                ThemeSubtitles = BuildMap(
                    "Vista", "黑曜毛玻璃圓球 · Aero 選單 · 原版極光 2K",
                    "Win7", "冰藍毛玻璃 · 雙行時間日期與顯示桌面 · 原版 Harmony",
                    "VistaBasic", "非透明高光黑灰列 · Basic 藍青選單 · Vista 原版預設",
                    "Longhorn", "石板灰毛玻璃 · 暗曜搜尋選單 · 原版麥田 2K",
                    "Win81", "原生透視窗扁平透明列 · Win8 選單 · 原版幾何預設",
                    "WinXP", "綠色開始按鈕 · 雙欄藍選單 · 原版 Bliss 草原",
                    "WinXPOlive", "官方莊園綠工作列 · 橄欖綠選單 · 原版 Autumn 秋林",
                    "WinXPSilver", "Luna 圓角銀灰工作列 · 銀色選單 · 原版 Ascent 雪山",
                    "WinXPRoyale", "Media Center 高光藍 · 水晶綠按鈕 · 原版 Energy Bliss",
                    "WinXPZune", "官方曜石黑工作列 + 橙色按鈕 · 原版 Vortec 星空",
                    "Win2003", "髮絲紋鈦銀開始按鈕與高光列 · 銀色選單 · 原版銀灰桌布",
                    "Win2000", "俐落暖灰立體列 · 3D 單欄經典選單 · 原版 Win2000 桌布",
                    "WinMe", "千禧暖灰立體列 · 3D 單欄選單 · 原版 Windows Me 桌布",
                    "Win98", "立體快速啟動列 · 直排單欄選單 · 原版 Win98 四色旗桌布",
                    "Win95", "初代無快速啟動 3D 列 · 直排單欄選單 · 原版 Win95 藍天白雲"
                ),
                WpHeaderFmt = "1. 內建 {0} 張歷代系統預設 2K / 4K 高清桌布庫（即時縮圖預覽）",
                WpDesc = "已補齊 Windows 95 / 98 / Me / 2000 / Server 2003 / XP 全系 / Longhorn / Vista / Win7 / Win8.1 / Win10 / Win11 原版桌布：",
                BtnApplyWp = "套用所選桌布",
                BtnOpenWpDir = "開啟桌布目錄",
                DwmHeaderFull = "2. 全域視窗 Aero 毛玻璃效果（DWMBlurGlass 直接開關）",
                DwmHeaderNoWp = "全域視窗 Aero 毛玻璃效果（DWMBlurGlass 直接開關 · 無桌布精簡版保留目前系統桌布）",
                DwmStateChecking = "目前狀態：偵測中...",
                DwmStateOn = "目前狀態：視窗 Aero 毛玻璃已開啟",
                DwmStateOff = "目前狀態：視窗 Aero 毛玻璃已關閉",
                DwmDesc = "內建已調校的 Vista Aero 穩定設定（自動識別 Win10 / Win11 適配視窗邊框，首次開啟若缺少目前系統核心符號將自動連線下載）。",
                BtnEnableGlass = "開啟毛玻璃",
                BtnDisableGlass = "關閉毛玻璃",
                BtnOpenDwmGui = "開啟進階參數介面",
                Sec1Title = "2. 開機自動啟動與在地化語言設定",
                LblAutoStart = "開機自啟動：",
                ChkAutoRb = "RetroBar 工作列",
                ChkAutoOs = "Open-Shell 開始功能表",
                ChkAutoDwm = "DWMBlurGlass 毛玻璃",
                BtnSaveAuto = "儲存自啟",
                BtnAutoOffAll = "全部關閉",
                LblLocalLang = "在地化語言：",
                LangAutoOptionFmt = "跟隨系統語言 ({0})",
                BtnApplyLocalLang = "套用在地化語言",
                LangStateReadyFmt = "已同步：{0}",
                LangStateFallbackFmt = "已同步：{0}（不支援之外掛已預設英語）",
                LangStatePendingFmt = "目標語言：{0}（點擊右側按鈕套用至外掛）",
                Sec2Title = "3. 外掛目前版本檢視與線上選擇更新（連線 GitHub 官方儲存庫）",
                BundledOfflineBanner = "已內建離線捆綁三件套（RetroBar / Open-Shell / DWMBlurGlass），切換主題或點擊「一鍵初始化」即可自動安裝，無需連線下載；下方僅供可選追更 GitHub 最新版。",
                ColComponent = "勾選要更新的元件",
                ColInstalledVer = "目前已裝版本",
                ColLatestVer = "GitHub 最新版本",
                ColStatusNote = "狀態說明",
                ChkUpdRb = "RetroBar (經典工作列)",
                ChkUpdOs = "Open-Shell (開始功能表)",
                ChkUpdDwm = "DWMBlurGlass (毛玻璃)",
                VerChecking = "偵測中...",
                VerNotInstalled = "未安裝",
                VerInstalled = "已安裝",
                VerUnchecked = "未檢查",
                VerQueryFailed = "查詢失敗",
                VerNetTimeout = "網路逾時",
                VerNoReleaseInfo = "未取得版本資訊",
                NoteNotInstalled = "已內建離線包，切主題或一鍵初始化即可自動安裝（無需下載）",
                NoteNewVersion = "發現新版本！已自動勾選",
                NoteUpToDate = "已是最新版本（仍可勾選重裝）",
                BtnCheckUpdates = "檢查線上最新版本",
                BtnRunUpdates = "下載並更新所選外掛",
                Sec3Title = "1. 系統執行環境偵測與跨 Win10 / Win11 新電腦一鍵部署",
                BadgeDn10Title = ".NET 10 桌面執行階段",
                BadgeDn9Title = ".NET 9 桌面執行階段",
                BadgeCoreTitle = "核心美化元件",
                BadgeSymTitle = "本機 DWM 核心符號",
                EnvReadyVerFmt = "已就緒 v{0}",
                EnvCoreReady = "已完整部署",
                EnvCorePending = "待初始化",
                EnvSymReady = "已匹配本機核心",
                EnvSymPending = "待匹配目前系統",
                ChkSysOpt = "自動開啟系統透明效果並適配 Win10 / Win11 邊框與選單對齊",
                OsArchDesc = "內建微軟官方 CDN 直連下載器（無需預先安裝 Microsoft Store 或 winget，自動匹配目前系統核心符號）",
                BtnSyncSym = "匹配本機符號",
                BtnSyncSymTip = "系統更新後或新電腦上單獨匹配下載目前 Windows 核心 DWM 符號",
                BtnDeployLocal = "一鍵初始化本機環境",
                BtnDeployLatest = "部署全套最新環境",
                StatusReady = "就緒：選擇任意經典主題或功能即可立即生效。",
                StatusAppliedPresetFmt = "已套用：{0}（{1} · 縮放 {2}% · {3}）",
                StatusSavedTaskbarFmt = "已儲存工作列設定：{0} · 縮放 {1}%（點擊任意主題卡片即可啟動套用）",
                StatusRestoredNativeFullFmt = "已安全退出經典工作列與選單，恢復系統原生桌面與預設桌布（{0}）",
                StatusRestoredNativeNoWpFmt = "已安全退出經典工作列與選單，恢復系統原生桌面（{0}）",
                StatusAppliedWpFmt = "已套用桌布：{0}（{1}）",
                StatusSwitchingToFmt = "正在切換至 {0} ...",
                StatusBootstrapInit = "正在請求系統管理員權限並初始化執行環境...",
                StatusBootstrapCancelled = "已取消環境初始化。",
                StatusBootstrapDoneFmt = "本機執行環境初始化完成！（{0}）",
                StatusDwmTurningOff = "正在關閉全域視窗毛玻璃...",
                StatusDwmTurningOn = "正在開啟全域視窗毛玻璃...",
                StatusDwmFirstSymOn = "首次開啟：正在自動匹配下載目前系統核心符號並開啟毛玻璃...",
                StatusDwmToggledOnFmt = "已開啟全域視窗 Aero 毛玻璃（{0}）",
                StatusDwmToggledOffFmt = "已關閉全域視窗 Aero 毛玻璃（{0}）",
                StatusAdminCancelled = "已取消操作（未授予系統管理員權限）。",
                StatusDn9Installing = "正在下載並安裝 .NET 9 桌面執行階段...",
                StatusDn9OpenedGui = "已安裝 .NET 9 並開啟 DWMBlurGlass 進階設定介面。",
                StatusDn9Failed = "未完成 .NET 9 桌面執行階段安裝。",
                StatusOpenedDwmGui = "已開啟 DWMBlurGlass 進階設定介面。",
                StatusAutoSavedFmt = "開機自啟設定已儲存生效（{0}）",
                StatusAutoSavedPartial = "已儲存目前使用者自啟項（DWM 毛玻璃排程工作未授予管理員權限）。",
                StatusAppliedLangFmt = "已套用介面與三款外掛在地化語言：{0}（{1}）",
                StatusAppliedLangFallbackFmt = "已套用在地化語言：{0}（不支援該語言之外掛已自動預設英語 · {1}）",
                StatusCheckingGitHub = "正在連線 GitHub 檢查三款外掛的最新官方版本...",
                StatusCheckDoneFmt = "版本檢查完成（{0}）。可自由勾選需要更新或重裝的元件。",
                StatusDownloadingUpdates = "正在從 GitHub 下載所選外掛更新包，請稍候...",
                StatusDownloadingPluginFmt = "正在下載最新 {0} ({1}) ...",
                StatusDownloadFailedFmt = "下載更新失敗：{0}",
                StatusApplyingAdminUpdates = "下載完成，正在請求管理員權限套用更新並同步在地化設定...",
                StatusUpdatesDoneFmt = "所選外掛已全部更新完成！（{0}）",
                StatusSyncingSymbols = "正在從微軟官方符號伺服器匹配並下載目前 Windows 版本的 DWM 核心符號...",
                StatusSyncCancelled = "已取消符號匹配操作。",
                StatusSyncDoneFmt = "目前系統 DWM 核心符號已匹配就緒！（{0}）",
                StatusSyncFailed = "符號下載未完成，請檢查網路連線後重試。",
                StatusDeployLocalInit = "正在一鍵初始化本機環境（安裝內建元件、補齊 .NET 執行階段並自動匹配本機 DWM 符號）...",
                StatusDeployStep1 = "第 1/2 步：正在部署最新 .NET 9 & .NET 10 執行階段並匹配本機 DWM 符號...",
                StatusDeployCancelled = "已取消系統環境部署。",
                StatusDeployStep2 = "第 2/2 步：正在檢查並取得 GitHub 最新外掛版本...",
                ProgDownloadMbPctFmt = "{0}：{1:0.0} / {2:0.0} MB ({3}%)...",
                ProgDownloadMbFmt = "{0}：已下載 {1:0.0} MB...",
                ProgMatchingPdbFmt = "正在匹配下載本機 DWM 核心符號 ({0})",
                ProgDownloadingDotNetFmt = "正在從微軟官方伺服器下載 .NET {0} 桌面執行階段",
                ProgInstallingDotNetFmt = "正在背景安裝 .NET {0} 桌面執行階段，請稍候...",
                ProgWingetDotNetFmt = "正在透過系統套件管理員補齊 .NET {0} 桌面執行階段...",
                ProgExtractingCore = "正在校驗並釋放內建核心美化元件包...",
                ProgInstallingOpenShell = "[1/4] 正在背景安裝 Open-Shell 開始功能表元件...",
                ProgApplyingLocalLang = "[1/4] 正在設定外掛在地化語言包與系統相容項...",
                ProgCheckingDn10 = "[2/4] 正在檢查並部署 .NET 10 桌面執行階段...",
                ProgCheckingDn9 = "[3/4] 正在檢查並部署 .NET 9 桌面執行階段...",
                ProgMatchingDwmSym = "[4/4] 正在校驗並匹配目前 Windows 版本 DWM 核心符號...",
                ProgBootstrapAllDone = "系統執行環境初始化全部完成！",
                ProgStartingDwmEngine = "正在啟動 DWM 全域視窗 Aero 毛玻璃引擎...",
                DlgBootstrapTitle = "新電腦環境自動初始化",
                DlgBootstrapBodyFmt = "偵測到目前電腦尚未初始化執行環境（缺少 Open-Shell 或 .NET 10 桌面執行階段）。\n\n是否立即一鍵自動部署並套用「{0}」？\n（底部狀態列將即時顯示下載與安裝進度，預設不開啟開機自啟）",
                DlgNeedDn9Title = "需要 .NET 9 桌面執行階段",
                DlgNeedDn9Body = "開啟 DWMBlurGlass 進階圖形介面需要 .NET 9 桌面執行階段（日常直接開關毛玻璃無需此介面）。\n\n是否立即自動下載安裝 .NET 9 桌面執行階段並開啟進階介面？",
                DlgTipTitle = "提示",
                DlgSelectPluginBody = "請先勾選至少一個需要更新的外掛！",
                DlgDeployLatestTitle = "部署全套最新系統環境",
                DlgDeployLatestBody = "將執行全套最新系統環境部署：\n\n1. 直連微軟官方伺服器安裝/升級最新 .NET 9 與 .NET 10 桌面執行階段（無需 winget）；\n2. 自動匹配並下載目前 Windows 版本對應的 DWM 核心符號及 Win10/11 相容參數；\n3. 自動從 GitHub 取得並更新最新的 RetroBar、Open-Shell 與 DWMBlurGlass，並同步套用在地化語言。\n\n是否立即開始？",
                Tab4Header = "  關於與自動更新  ",
                AboutProjSecTitle = "1. 本專案 GitHub 官方發佈頁與主程式自動更新",
                AboutProjDesc = "單一檔案可攜式 Windows 經典桌面美化與環境中心，一鍵還原 Win95 至 Win8.1 共 15 款經典主題，支援 10 國語言自適應與跨電腦免設定部署。",
                AboutEditionFull = "完整含桌布版",
                AboutEditionLite = "無桌布精簡版",
                AboutMetaFmt = "作者：KKpoler (@nomooner)   |   目前執行版本：{0}",
                AboutLblReleases = "官方發佈頁：",
                BtnOpenProjRepo = "造訪專案首頁",
                BtnOpenProjReleases = "開啟 GitHub 發佈頁",
                BtnCheckSelfUpdate = "檢查主程式更新",
                BtnRunSelfUpdate = "自動下載並更新主程式",
                AboutSelfStateIdle = "點擊「檢查主程式更新」可直連 GitHub Releases 偵測本專案最新發佈版本。",
                AboutSelfChecking = "正在連線 GitHub Releases 檢查主程式最新版本...",
                AboutSelfUpToDateFmt = "目前主程式已是最新發佈版本（{0}）！",
                AboutSelfNewVerFmt = "發現主程式新版本 {0}！點擊「自動下載並更新主程式」即可無縫替換並自動重啟。",
                AboutSelfCheckErrFmt = "檢查主程式更新失敗：{0}",
                AboutSelfDownloadingFmt = "正在下載新版主程式 ({0})，請稍候...",
                AboutSelfApplying = "下載校驗完成，正在無縫替換主程式並自動重啟...",
                AboutPluginsSecTitle = "2. 內建三大開源外掛來源、授權條款與專案位址",
                AboutRbMeta = "作者：dremin   |   開源授權：MIT License",
                AboutRbDesc = "高精度還原 Windows 95 / 98 / Me / 2000 / Server 2003 / XP / Longhorn / Vista / 7 / 8.1 經典工作列核心引擎。",
                AboutOsMeta = "作者：Open-Shell Team (源自 Classic Shell)   |   開源授權：MIT License",
                AboutOsDesc = "提供經典單欄、Windows XP 雙欄及 Vista / Win7 Aero 毛玻璃開始功能表引擎與官方多語言套件。",
                AboutDwmMeta = "作者：Maplespe   |   開源授權：LGPL-3.0 License",
                AboutDwmDesc = "提供 Windows 10 / 11 全域 DWM 視窗標題列 Aero 毛玻璃渲染、反射紋理及核心符號自動匹配。",
                BtnVisitRepo = "造訪專案位址",
                AboutLicenseNote = "開源致謝聲明：本專案遵循各上游元件開源授權條款（MIT / LGPL-3.0）整合官方原版程式與調校設定，特此向三位開源作者致謝。您可隨時造訪上述官方儲存庫或在「環境部署」頁獨立更新任意外掛。",
                AboutWallpaperNote = "桌布版權說明：完整版所附帶的經典風格桌布均為針對現代 2K / 4K 高解析度螢幕重繪渲染的高清圖像，其原始視覺設計及對應作業系統商標版權均歸Microsoft Corporation所有，僅供非商業懷舊學習交流使用。",
                GlassBadgeClickTip = "點擊快速開啟或關閉視窗毛玻璃效果",
                LblUnifiedGlass = "統一毛玻璃 (Vista/7/8)：",
                GlassPresetOff = "0% 關閉",
                GlassPresetClassic = "65% 經典",
                GlassPresetFull = "100% 全透",
                StatusAppliedGlassPctFmt = "已三端同步套用 {0}% 毛玻璃效果（工作列 + 開始功能表 + 視窗標題列）({1})。",
                BadgeActiveTheme = "目前使用",
                BtnRestoreOrigWp = "恢復原系統桌布",
                StatusRestoredWpOnlyFmt = "已恢復您原來的系統桌布（{0}），目前工作列與功能表保持不變。",
                WpCatAll = "全部",
                BtnPrevWp = "◀ 上一張",
                BtnNextWp = "下一張 ▶",
                WpDoubleClickHint = "單擊縮圖預覽，雙擊直接設為桌面桌布",
                BtnAutoFixEnv = "一鍵補齊 / 修復環境",
                BtnManualDotNet = "手動下載 .NET",
                DnBadgeClickTip = "點擊檢視官方直鏈與手動高速下載方式",
                DnDlgTitle = "手動高速下載 .NET 桌面執行階段",
                DnDlgIntro = "軟體內建 6 執行緒加速下載；若您所在地區直連微軟較慢，可複製下方官方直鏈透過瀏覽器、IDM 或其他下載工具手動安裝，完成後點擊「重新偵測」即可：",
                DnDlgCopyUrl = "複製直鏈",
                DnDlgOpenBrowser = "瀏覽器下載",
                DnDlgCopiedFmt = "已複製 .NET {0} 官方直鏈至剪貼簿。",
                DnDlgOpenPortal = "開啟微軟 .NET 官方下載總頁",
                DnDlgAltTip = "提示：亦可於終端機執行 winget install Microsoft.DotNet.DesktopRuntime.10 安裝。",
                DnDlgRecheck = "重新偵測狀態",
                BtnUpgradeToFmt = "一鍵升級至 {0}"
            };

            // ==================== 3. en-US (English - Default / Fallback) ====================
            _dict["en-US"] = new UiText
            {
                Code = "en-US",
                FontFamily = "Segoe UI, Microsoft YaHei UI",
                AppTitle = "Windows Classic Theme Center",
                AuthorCredit = "Author: KKpoler",
                StartupErrPrefix = "Startup Error:\n",
                MissingPayloadErr = "Embedded resource archive is missing (RetroPayload.zip).",
                GlassBadgeChecking = "Checking Aero Glass",
                GlassBadgeOn = "Aero Glass: ON",
                GlassBadgeOff = "Aero Glass: OFF",
                Tab1Header = "  Classic Windows Themes  ",
                Tab2HeaderFull = "  Wallpapers & Aero Glass  ",
                Tab2HeaderNoWp = "  Window Aero Glass  ",
                Tab3Header = "Environment · Localization · Startup",
                LblTaskbarStyle = "Style:",
                StyleIconOnly = "Icons Only (No Labels)",
                StyleCompactText = "Compact Labels",
                StyleClassicText = "Classic Wide Labels",
                StyleShortIconOnly = "Icons Only",
                StyleShortCompact = "Compact",
                StyleShortClassic = "Classic",
                LblScale = "Scale:",
                ScaleAuto = "Auto (Fit Screen)",
                Scale100 = "100% (1080p)",
                Scale120 = "120% (2K Default)",
                Scale125 = "125% (Medium)",
                Scale150 = "150% (4K Recommended)",
                ChkMultiMon = "Multi-Monitor",
                ChkMultiMonTip = "Show classic taskbar across all connected monitors",
                BtnRestoreNative = "Restore Native Desktop",
                BtnRestoreNativeTip = "Exit classic taskbar and Start Menu to restore the native Windows desktop",
                ThemeNames = BuildMap(
                    "Vista", "Windows Vista Aero",
                    "Win7", "Windows 7 Aero",
                    "VistaBasic", "Windows Vista Basic",
                    "Longhorn", "Windows Longhorn 4074 (Dev)",
                    "Win81", "Windows 8.1 Metro Classic",
                    "WinXP", "Windows XP Luna Blue",
                    "WinXPOlive", "Windows XP Olive Green",
                    "WinXPSilver", "Windows XP Metallic Silver",
                    "WinXPRoyale", "Windows XP Royale (Media Center)",
                    "WinXPZune", "Windows XP Zune / Noir",
                    "Win2003", "Windows Server 2003 (Silver)",
                    "Win2000", "Windows 2000 Professional",
                    "WinMe", "Windows Me (Millennium)",
                    "Win98", "Windows 98 Classic",
                    "Win95", "Windows 95 Original"
                ),
                ThemeSubtitles = BuildMap(
                    "Vista", "Obsidian glass orb · Aero menu · Aurora 2K",
                    "Win7", "Ice-blue Superbar · 2-line clock & Peek · Harmony",
                    "VistaBasic", "Opaque glossy slate bar · Basic menu · Vista Default",
                    "Longhorn", "Slate frosted glass · Midnight menu · Field 2K",
                    "Win81", "Flat translucent Metro bar · Win8 menu · Harmony 8.1",
                    "WinXP", "Green Start button · 2-column Luna menu · Bliss 2K",
                    "WinXPOlive", "Homestead olive taskbar · Olive menu · Autumn 2K",
                    "WinXPSilver", "Metallic silver taskbar · Silver menu · Ascent 2K",
                    "WinXPRoyale", "Glossy Royale blue · Crystal green button · Energy Bliss",
                    "WinXPZune", "Obsidian dark taskbar + orange button · Vortec Space",
                    "Win2003", "Brushed titanium-silver Start & bar · Server Silver",
                    "Win2000", "Crisp warm-gray 3D bar · Classic menu · Win2000 Default",
                    "WinMe", "Millennium 3D bar · Single-column menu · WinMe Default",
                    "Win98", "3D Quick Launch bar · Classic menu · Win98 Flag 2K",
                    "Win95", "Original 3D bar (no Quick Launch) · Win95 Clouds"
                ),
                WpHeaderFmt = "1. Built-in {0} Classic OS Default 2K / 4K Wallpapers (Live Thumbnail Preview)",
                WpDesc = "Includes authentic default wallpapers from Windows 95 / 98 / Me / 2000 / Server 2003 / XP / Longhorn / Vista / Win7 / Win8.1 / Win10 / Win11:",
                BtnApplyWp = "Apply Wallpaper",
                BtnOpenWpDir = "Open Folder",
                DwmHeaderFull = "2. Global Window Aero Glass Effect (Direct DWMBlurGlass Switch)",
                DwmHeaderNoWp = "Global Window Aero Glass Effect (Direct DWMBlurGlass Switch · Lite Edition Keeps Current Wallpaper)",
                DwmStateChecking = "Current Status: Checking...",
                DwmStateOn = "Current Status: Window Aero Glass is ON",
                DwmStateOff = "Current Status: Window Aero Glass is OFF",
                DwmDesc = "Pre-tuned Vista Aero stable profile (auto-adapts borders for Win10 / Win11 and downloads matching Microsoft DWM symbols automatically on first enable).",
                BtnEnableGlass = "Enable Aero Glass",
                BtnDisableGlass = "Disable Aero Glass",
                BtnOpenDwmGui = "Advanced Settings UI",
                Sec1Title = "2. Startup & Localization Settings",
                LblAutoStart = "Run at Startup:",
                ChkAutoRb = "RetroBar Taskbar",
                ChkAutoOs = "Open-Shell Menu",
                ChkAutoDwm = "DWMBlurGlass Aero",
                BtnSaveAuto = "Save Startup",
                BtnAutoOffAll = "Disable All",
                LblLocalLang = "Localization:",
                LangAutoOptionFmt = "System Default ({0})",
                BtnApplyLocalLang = "Apply Localized Language",
                LangStateReadyFmt = "Active: {0}",
                LangStateFallbackFmt = "Active: {0} (unsupported plugins defaulted to English)",
                LangStatePendingFmt = "Target: {0} (click button to apply)",
                Sec2Title = "3. Plugin Versions & Selective Online Updater (Official GitHub Releases)",
                BundledOfflineBanner = "All 3 plugins (RetroBar / Open-Shell / DWMBlurGlass) are bundled offline and auto-install on theme switch or Initialize — no download required. Online updates below are optional.",
                ColComponent = "Select Component to Update",
                ColInstalledVer = "Installed Version",
                ColLatestVer = "Latest on GitHub",
                ColStatusNote = "Status / Repository",
                ChkUpdRb = "RetroBar (Classic Taskbar)",
                ChkUpdOs = "Open-Shell (Start Menu)",
                ChkUpdDwm = "DWMBlurGlass (Aero Glass)",
                VerChecking = "Checking...",
                VerNotInstalled = "Not Installed",
                VerInstalled = "Installed",
                VerUnchecked = "Not Checked",
                VerQueryFailed = "Query Failed",
                VerNetTimeout = "Network Timeout",
                VerNoReleaseInfo = "No release info found",
                NoteNotInstalled = "Bundled offline — auto-installs on theme switch or Initialize (no download needed)",
                NoteNewVersion = "New update available! Auto-selected",
                NoteUpToDate = "Up to date (can still select to reinstall)",
                BtnCheckUpdates = "Check Latest Versions",
                BtnRunUpdates = "Download & Update Selected",
                Sec3Title = "1. System Runtime Detection & One-Click Cross-PC Environment Setup (Win10 / Win11)",
                BadgeDn10Title = ".NET 10 Desktop Runtime",
                BadgeDn9Title = ".NET 9 Desktop Runtime",
                BadgeCoreTitle = "Core Theme Plugins",
                BadgeSymTitle = "OS DWM Kernel Symbols",
                EnvReadyVerFmt = "Ready v{0}",
                EnvCoreReady = "Fully Deployed",
                EnvCorePending = "Needs Init",
                EnvSymReady = "Matched OS Build",
                EnvSymPending = "Pending Match",
                ChkSysOpt = "Auto-enable Windows transparency and adapt Win10 / Win11 borders & menu alignment",
                OsArchDesc = "Direct Microsoft CDN downloader built-in (works without Microsoft Store or winget; auto-matches exact OS build DWM PDB symbols).",
                BtnSyncSym = "Match OS Symbols",
                BtnSyncSymTip = "Download matching DWM kernel symbols for your current Windows build after an OS update",
                BtnDeployLocal = "Initialize Local Environment",
                BtnDeployLatest = "Deploy Full Latest Environment",
                StatusReady = "Ready: Select any classic Windows theme or feature to apply immediately.",
                StatusAppliedPresetFmt = "Applied: {0} ({1} · Scale {2}% · {3})",
                StatusSavedTaskbarFmt = "Saved taskbar settings: {0} · Scale {1}% (click any theme card to launch)",
                StatusRestoredNativeFullFmt = "Exited classic taskbar & menu and restored native desktop & wallpaper ({0})",
                StatusRestoredNativeNoWpFmt = "Exited classic taskbar & menu and restored native Windows desktop ({0})",
                StatusAppliedWpFmt = "Applied wallpaper: {0} ({1})",
                StatusSwitchingToFmt = "Switching to {0} ...",
                StatusBootstrapInit = "Requesting administrator privileges to initialize runtime environment...",
                StatusBootstrapCancelled = "Environment initialization cancelled.",
                StatusBootstrapDoneFmt = "Local runtime environment initialized! ({0})",
                StatusDwmTurningOff = "Disabling global window Aero Glass...",
                StatusDwmTurningOn = "Enabling global window Aero Glass...",
                StatusDwmFirstSymOn = "First launch: Matching & downloading OS DWM symbols and enabling Aero Glass...",
                StatusDwmToggledOnFmt = "Enabled global window Aero Glass ({0})",
                StatusDwmToggledOffFmt = "Disabled global window Aero Glass ({0})",
                StatusAdminCancelled = "Operation cancelled (administrator permission not granted).",
                StatusDn9Installing = "Downloading and installing .NET 9 Desktop Runtime...",
                StatusDn9OpenedGui = "Installed .NET 9 and opened DWMBlurGlass Advanced Settings.",
                StatusDn9Failed = ".NET 9 Desktop Runtime installation did not complete.",
                StatusOpenedDwmGui = "Opened DWMBlurGlass Advanced Settings UI.",
                StatusAutoSavedFmt = "Startup settings saved ({0})",
                StatusAutoSavedPartial = "Saved user startup items (administrator permission declined for DWM scheduled task).",
                StatusAppliedLangFmt = "Applied localized language to UI and all 3 plugins: {0} ({1})",
                StatusAppliedLangFallbackFmt = "Applied localized language: {0} (plugins without local pack defaulted to English · {1})",
                StatusCheckingGitHub = "Connecting to GitHub to check latest official plugin releases...",
                StatusCheckDoneFmt = "Version check completed ({0}). Select any component to update or reinstall.",
                StatusDownloadingUpdates = "Downloading selected plugin updates from GitHub, please wait...",
                StatusDownloadingPluginFmt = "Downloading latest {0} ({1}) ...",
                StatusDownloadFailedFmt = "Update download failed: {0}",
                StatusApplyingAdminUpdates = "Downloads complete. Requesting admin privileges to apply updates & localization...",
                StatusUpdatesDoneFmt = "Selected plugins updated successfully! ({0})",
                StatusSyncingSymbols = "Matching and downloading DWM kernel symbols from Microsoft Symbol Server...",
                StatusSyncCancelled = "Symbol matching cancelled.",
                StatusSyncDoneFmt = "Current OS DWM kernel symbols matched and ready! ({0})",
                StatusSyncFailed = "Symbol download incomplete. Please check your internet connection and retry.",
                StatusDeployLocalInit = "Initializing local environment (installing core plugins, .NET runtimes & DWM symbols)...",
                StatusDeployStep1 = "Step 1/2: Deploying latest .NET 9 & .NET 10 runtimes and matching OS DWM symbols...",
                StatusDeployCancelled = "Environment deployment cancelled.",
                StatusDeployStep2 = "Step 2/2: Checking and pulling latest plugin releases from GitHub...",
                ProgDownloadMbPctFmt = "{0}: {1:0.0} / {2:0.0} MB ({3}%)...",
                ProgDownloadMbFmt = "{0}: Downloaded {1:0.0} MB...",
                ProgMatchingPdbFmt = "Downloading matching OS DWM symbol ({0})",
                ProgDownloadingDotNetFmt = "Downloading .NET {0} Desktop Runtime from Microsoft CDN",
                ProgInstallingDotNetFmt = "Silently installing .NET {0} Desktop Runtime, please wait...",
                ProgWingetDotNetFmt = "Installing .NET {0} Desktop Runtime via winget...",
                ProgExtractingCore = "Verifying and extracting embedded core theme components...",
                ProgInstallingOpenShell = "[1/4] Silently installing Open-Shell Start Menu...",
                ProgApplyingLocalLang = "[1/4] Applying localized plugin language packs & OS compatibility...",
                ProgCheckingDn10 = "[2/4] Checking and deploying .NET 10 Desktop Runtime...",
                ProgCheckingDn9 = "[3/4] Checking and deploying .NET 9 Desktop Runtime...",
                ProgMatchingDwmSym = "[4/4] Matching and downloading DWM kernel symbols for this Windows build...",
                ProgBootstrapAllDone = "System runtime environment initialization complete!",
                ProgStartingDwmEngine = "Starting DWM global window Aero Glass engine...",
                DlgBootstrapTitle = "Automatic Environment Setup",
                DlgBootstrapBodyFmt = "This PC has not initialized the required runtime environment yet (Open-Shell or .NET 10 Desktop Runtime is missing).\n\nInitialize automatically now and apply \"{0}\"?\n(Live download & install progress will appear in the status bar; boot auto-start remains OFF by default.)",
                DlgNeedDn9Title = ".NET 9 Desktop Runtime Required",
                DlgNeedDn9Body = "Opening the DWMBlurGlass Advanced GUI requires .NET 9 Desktop Runtime (toggling Aero Glass directly does not require it).\n\nDownload and install .NET 9 Desktop Runtime automatically now?",
                DlgTipTitle = "Notice",
                DlgSelectPluginBody = "Please select at least one plugin to update!",
                DlgDeployLatestTitle = "Deploy Full Latest System Environment",
                DlgDeployLatestBody = "This will deploy the complete latest environment:\n\n1. Install/upgrade latest .NET 9 & .NET 10 Desktop Runtimes directly from Microsoft CDN;\n2. Match and download DWM kernel symbols & Win10/11 border settings for this PC;\n3. Pull and update the latest RetroBar, Open-Shell, and DWMBlurGlass from GitHub and apply localized languages.\n\nStart now?",
                Tab4Header = "  About & Updates  ",
                AboutProjSecTitle = "1. Official GitHub Releases & App Auto-Updater",
                AboutProjDesc = "Single-file portable Windows classic desktop & Aero Glass center restoring 15 authentic Windows themes (Win95 to Win8.1) with 10-language auto-localization.",
                AboutEditionFull = "Full Edition (with 2K/4K Wallpapers)",
                AboutEditionLite = "Lite Edition (No Wallpapers)",
                AboutMetaFmt = "Author: KKpoler (@nomooner)   |   Current Edition: {0}",
                AboutLblReleases = "GitHub Releases:",
                BtnOpenProjRepo = "Project Repository",
                BtnOpenProjReleases = "Open Releases Page",
                BtnCheckSelfUpdate = "Check for App Update",
                BtnRunSelfUpdate = "Auto-Download & Update App",
                AboutSelfStateIdle = "Click \"Check for App Update\" to check GitHub Releases for a newer build of this program.",
                AboutSelfChecking = "Connecting to GitHub Releases to check for app updates...",
                AboutSelfUpToDateFmt = "You are running the latest published release ({0})!",
                AboutSelfNewVerFmt = "New release {0} available! Click \"Auto-Download & Update App\" to replace in-place and restart.",
                AboutSelfCheckErrFmt = "Update check failed: {0}",
                AboutSelfDownloadingFmt = "Downloading new app build ({0}), please wait...",
                AboutSelfApplying = "Download verified. Replacing executable in-place and restarting...",
                AboutPluginsSecTitle = "2. Bundled Open-Source Plugins — Credits, Licenses & Repositories",
                AboutRbMeta = "Author: dremin   |   License: MIT License",
                AboutRbDesc = "Authentic classic Windows 95 / 98 / Me / 2000 / Server 2003 / XP / Longhorn / Vista / 7 / 8.1 taskbar engine.",
                AboutOsMeta = "Author: Open-Shell Team (fork of Classic Shell)   |   License: MIT License",
                AboutOsDesc = "Classic single-column, Windows XP two-column, and Vista / Win7 Aero Glass Start Menu engine & language packs.",
                AboutDwmMeta = "Author: Maplespe   |   License: LGPL-3.0 License",
                AboutDwmDesc = "Global Windows 10 / 11 DWM titlebar Aero Glass blur, reflection texture & automatic symbol matcher.",
                BtnVisitRepo = "View on GitHub",
                AboutLicenseNote = "Open-Source Notice: This project integrates unmodified upstream binaries with curated 1:1 theme configurations in compliance with their MIT and LGPL-3.0 licenses. Special thanks to all upstream authors.",
                AboutWallpaperNote = "Wallpaper Copyright Notice: All classic-style wallpapers in the Full Edition are high-definition 2K / 4K re-rendered and remade images adapted for modern displays; original visual designs and OS trademarks belong to Microsoft Corporation for non-commercial tribute use only.",
                GlassBadgeClickTip = "Click to toggle Aero Glass window titlebars on/off",
                LblUnifiedGlass = "Unified Aero Glass (Vista/7/8):",
                GlassPresetOff = "0% Off",
                GlassPresetClassic = "65% Classic",
                GlassPresetFull = "100% Clear",
                StatusAppliedGlassPctFmt = "Applied {0}% unified Aero Glass across taskbar, Start menu & window frames ({1}).",
                BadgeActiveTheme = "Active",
                BtnRestoreOrigWp = "Restore Original Wallpaper",
                StatusRestoredWpOnlyFmt = "Restored your original system wallpaper ({0}); classic taskbar & menu kept active.",
                WpCatAll = "All",
                BtnPrevWp = "◀ Prev",
                BtnNextWp = "Next ▶",
                WpDoubleClickHint = "Click thumbnail to preview, double-click to set wallpaper immediately",
                BtnAutoFixEnv = "One-Click Setup / Repair Env",
                BtnManualDotNet = "Manual .NET Download",
                DnBadgeClickTip = "Click to view direct official URLs for manual high-speed download",
                DnDlgTitle = "Manual .NET Desktop Runtime Download",
                DnDlgIntro = "Built-in downloader uses 6-thread parallel chunks. If Microsoft CDN is slow in your region, copy a direct URL below to download via your browser, IDM, or proxy and install manually:",
                DnDlgCopyUrl = "Copy URL",
                DnDlgOpenBrowser = "Open in Browser",
                DnDlgCopiedFmt = "Copied .NET {0} direct download URL to clipboard.",
                DnDlgOpenPortal = "Open Microsoft .NET Download Portal",
                DnDlgAltTip = "Tip: You can also run 'winget install Microsoft.DotNet.DesktopRuntime.10' in Terminal, then click Re-check below.",
                DnDlgRecheck = "Re-check Status",
                BtnUpgradeToFmt = "Upgrade to {0}"
            };

            // ==================== 4. ja-JP (日本語) ====================
            _dict["ja-JP"] = new UiText
            {
                Code = "ja-JP",
                FontFamily = "Yu Gothic UI, Meiryo UI, Segoe UI",
                AppTitle = "Windows クラシックテーマセンター",
                AuthorCredit = "作成者: KKpoler",
                StartupErrPrefix = "起動エラー:\n",
                MissingPayloadErr = "内蔵リソースパッケージが見つかりません (RetroPayload.zip)。",
                GlassBadgeChecking = "Aero グラス確認中",
                GlassBadgeOn = "Aero グラス: オン",
                GlassBadgeOff = "Aero グラス: オフ",
                Tab1Header = "  クラシック Windows テーマ  ",
                Tab2HeaderFull = "  壁紙と Aero グラス  ",
                Tab2HeaderNoWp = "  ウィンドウ Aero グラス  ",
                Tab3Header = "  環境構築 · 言語設定 · 更新と自動起動  ",
                LblTaskbarStyle = "スタイル:",
                StyleIconOnly = "アイコンのみ (ラベルなし)",
                StyleCompactText = "コンパクト (ラベル付き)",
                StyleClassicText = "クラシック幅広 (ラベル付き)",
                StyleShortIconOnly = "アイコンのみ",
                StyleShortCompact = "コンパクト",
                StyleShortClassic = "クラシック",
                LblScale = "拡大率:",
                ScaleAuto = "自動調整",
                Scale100 = "100% (1080P)",
                Scale120 = "120% (2K 既定)",
                Scale125 = "125% (やや大きめ)",
                Scale150 = "150% (4K 推奨)",
                ChkMultiMon = "マルチモニター",
                ChkMultiMonTip = "複数ディスプレイ接続時にすべての画面にクラシックタスクバーを表示します",
                BtnRestoreNative = "標準デスクトップに戻す",
                BtnRestoreNativeTip = "クラシックタスクバーとスタートメニューを終了し、Windows 標準デスクトップに戻します",
                ThemeNames = BuildMap(
                    "Vista", "Windows Vista Aero",
                    "Win7", "Windows 7 Aero",
                    "VistaBasic", "Windows Vista Basic（ベーシック）",
                    "Longhorn", "Windows Longhorn 4074（開発版）",
                    "Win81", "Windows 8.1 Metro クラシック",
                    "WinXP", "Windows XP ルナ ブルー (Luna Blue)",
                    "WinXPOlive", "Windows XP オリーブ グリーン",
                    "WinXPSilver", "Windows XP シルバー (Silver)",
                    "WinXPRoyale", "Windows XP Royale (Media Center)",
                    "WinXPZune", "Windows XP Zune / Noir (ダークオレンジ)",
                    "Win2003", "Windows Server 2003 (シルバー)",
                    "Win2000", "Windows 2000 Professional",
                    "WinMe", "Windows Me (Millennium)",
                    "Win98", "Windows 98 クラシック",
                    "Win95", "Windows 95 オリジナル"
                ),
                ThemeSubtitles = BuildMap(
                    "Vista", "黒曜すりガラス球体 · Aero メニュー · Aurora 2K",
                    "Win7", "氷青 Aero グラス · 2段時計とデスクトップ表示 · Harmony",
                    "VistaBasic", "不透明グロスバー · Basic メニュー · Vista 標準壁紙",
                    "Longhorn", "スレートすりガラス · Midnight メニュー · Field 2K",
                    "Win81", "フラット半透明バー · Win8 メニュー · Win8.1 標準壁紙",
                    "WinXP", "緑のスタートボタン · 2列ブルーメニュー · Bliss 草原",
                    "WinXPOlive", "オリーブグリーンバー · オリーブメニュー · Autumn 2K",
                    "WinXPSilver", "メタリックシルバーバー · シルバーメニュー · Ascent 2K",
                    "WinXPRoyale", "光沢ロイヤルブルー · クリスタルボタン · Energy Bliss",
                    "WinXPZune", "漆黒タスクバー + オレンジボタン · Vortec 2K",
                    "Win2003", "ヘアライン銀ボタンと光沢バー · Server Silver 壁紙",
                    "Win2000", "立体ウォームグレーバー · 単列メニュー · Win2000 標準",
                    "WinMe", "Millennium 立体バー · 単列メニュー · WinMe 標準",
                    "Win98", "立体クイック起動バー · 縦ロゴメニュー · Win98 標準",
                    "Win95", "初代 3D タスクバー · 縦ロゴメニュー · Win95 雲壁紙"
                ),
                WpHeaderFmt = "1. 内蔵 2K / 4K 歴代 OS 標準壁紙ライブラリ（全 {0} 枚・リアルタイムプレビュー）",
                WpDesc = "Windows 95 / 98 / Me / 2000 / Server 2003 / XP / Longhorn / Vista / Win7 / Win8.1 / Win10 / Win11 の標準壁紙を収録：",
                BtnApplyWp = "選択した壁紙を適用",
                BtnOpenWpDir = "壁紙フォルダーを開く",
                DwmHeaderFull = "2. ウィンドウ Aero グラス効果（DWMBlurGlass ダイレクト切替）",
                DwmHeaderNoWp = "ウィンドウ Aero グラス効果（DWMBlurGlass ダイレクト切替 · 壁紙なし軽量版）",
                DwmStateChecking = "現在の状態: 確認中...",
                DwmStateOn = "現在の状態: ウィンドウ Aero グラス 有効",
                DwmStateOff = "現在の状態: ウィンドウ Aero グラス 無効",
                DwmDesc = "調整済み Vista Aero 安定プロファイル内蔵（Win10 / Win11 の枠を自動判別し、初回起動時は OS 用の DWM シンボルを自動取得します）。",
                BtnEnableGlass = "グラスを有効化",
                BtnDisableGlass = "グラスを無効化",
                BtnOpenDwmGui = "詳細設定を開く",
                Sec1Title = "2. 自動起動とローカライズ言語の設定",
                LblAutoStart = "自動起動:",
                ChkAutoRb = "RetroBar タスクバー",
                ChkAutoOs = "Open-Shell メニュー",
                ChkAutoDwm = "DWMBlurGlass グラス",
                BtnSaveAuto = "設定を保存",
                BtnAutoOffAll = "すべてオフ",
                LblLocalLang = "表示言語:",
                LangAutoOptionFmt = "システム言語に合わせる ({0})",
                BtnApplyLocalLang = "ローカライズ言語を適用",
                LangStateReadyFmt = "適用済み: {0}",
                LangStateFallbackFmt = "適用済み: {0}（未対応プラグインは英語にフォールバック）",
                LangStatePendingFmt = "選択言語: {0}（右のボタンで適用）",
                Sec2Title = "3. プラグインのバージョン確認とオンライン更新（GitHub 公式リポジトリ）",
                BundledOfflineBanner = "3つのプラグイン（RetroBar / Open-Shell / DWMBlurGlass）はオフライン同梱済みです。テーマ切替や「初期化」で自動導入されるためダウンロード不要です（下の更新は任意）。",
                ColComponent = "更新するコンポーネント",
                ColInstalledVer = "現在のバージョン",
                ColLatestVer = "GitHub 最新版",
                ColStatusNote = "ステータス",
                ChkUpdRb = "RetroBar (タスクバー)",
                ChkUpdOs = "Open-Shell (スタートメニュー)",
                ChkUpdDwm = "DWMBlurGlass (Aero グラス)",
                VerChecking = "確認中...",
                VerNotInstalled = "未インストール",
                VerInstalled = "導入済み",
                VerUnchecked = "未確認",
                VerQueryFailed = "取得失敗",
                VerNetTimeout = "タイムアウト",
                VerNoReleaseInfo = "リリース情報なし",
                NoteNotInstalled = "オフライン同梱済み（テーマ切替または初期化で自動導入・DL不要）",
                NoteNewVersion = "新バージョンあり！自動選択済み",
                NoteUpToDate = "最新です（再インストールも可能）",
                BtnCheckUpdates = "最新バージョンを確認",
                BtnRunUpdates = "選択したプラグインを更新",
                Sec3Title = "1. システム実行環境の検出と新 PC ワンクリック環境構築（Win10 / Win11 対応）",
                BadgeDn10Title = ".NET 10 デスクトップ",
                BadgeDn9Title = ".NET 9 デスクトップ",
                BadgeCoreTitle = "コアテーマ部品",
                BadgeSymTitle = "OS DWM シンボル",
                EnvReadyVerFmt = "導入済 v{0}",
                EnvCoreReady = "展開完了",
                EnvCorePending = "未初期化",
                EnvSymReady = "OS 適合済み",
                EnvSymPending = "未取得",
                ChkSysOpt = "Windows の透明効果を自動有効化し、Win10 / Win11 の枠とメニュー位置を最適化",
                OsArchDesc = "Microsoft 公式 CDN 直結ダウンローダー内蔵（Store や winget 不要で現在の OS ビルドに合う DWM シンボルを自動取得）。",
                BtnSyncSym = "OS シンボル取得",
                BtnSyncSymTip = "Windows Update 後や新しい PC で現在の OS カーネル用 DWM シンボルを取得します",
                BtnDeployLocal = "ローカル環境を初期化",
                BtnDeployLatest = "最新環境を一括デプロイ",
                StatusReady = "準備完了: 任意のクラシックテーマまたは機能を選択すると即座に反映されます。",
                StatusAppliedPresetFmt = "適用完了: {0}（{1} · 拡大率 {2}% · {3}）",
                StatusSavedTaskbarFmt = "タスクバー設定を保存しました: {0} · 拡大率 {1}%（テーマカードをクリックして起動）",
                StatusRestoredNativeFullFmt = "クラシック UI を終了し、標準デスクトップと壁紙を復元しました（{0}）",
                StatusRestoredNativeNoWpFmt = "クラシック UI を終了し、Windows 標準デスクトップを復元しました（{0}）",
                StatusAppliedWpFmt = "壁紙を適用しました: {0}（{1}）",
                StatusSwitchingToFmt = "{0} に切り替え中 ...",
                StatusBootstrapInit = "管理者権限を要求して実行環境を初期化しています...",
                StatusBootstrapCancelled = "環境の初期化がキャンセルされました。",
                StatusBootstrapDoneFmt = "ローカル実行環境の初期化が完了しました！（{0}）",
                StatusDwmTurningOff = "Aero グラスを無効化しています...",
                StatusDwmTurningOn = "Aero グラスを有効化しています...",
                StatusDwmFirstSymOn = "初回起動: OS の DWM シンボルを自動取得して Aero グラスを有効化しています...",
                StatusDwmToggledOnFmt = "ウィンドウ Aero グラスを有効にしました（{0}）",
                StatusDwmToggledOffFmt = "ウィンドウ Aero グラスを無効にしました（{0}）",
                StatusAdminCancelled = "操作がキャンセルされました（管理者権限が未承認）。",
                StatusDn9Installing = ".NET 9 デスクトップ ランタイムをダウンロード・インストール中...",
                StatusDn9OpenedGui = ".NET 9 を導入し、DWMBlurGlass 詳細設定を開きました。",
                StatusDn9Failed = ".NET 9 デスクトップ ランタイムの導入が完了しませんでした。",
                StatusOpenedDwmGui = "DWMBlurGlass 詳細設定画面を開きました。",
                StatusAutoSavedFmt = "自動起動設定を保存しました（{0}）",
                StatusAutoSavedPartial = "ユーザー自動起動を保存しました（DWM タスクの管理者権限は未承認）。",
                StatusAppliedLangFmt = "UI と全プラグインにローカライズ言語を適用しました: {0}（{1}）",
                StatusAppliedLangFallbackFmt = "ローカライズ言語を適用: {0}（未対応プラグインは英語に設定 · {1}）",
                StatusCheckingGitHub = "GitHub に接続してプラグインの最新バージョンを確認中...",
                StatusCheckDoneFmt = "バージョン確認完了（{0}）。更新する項目を選択できます。",
                StatusDownloadingUpdates = "GitHub から更新パッケージをダウンロードしています...",
                StatusDownloadingPluginFmt = "最新の {0} ({1}) をダウンロード中 ...",
                StatusDownloadFailedFmt = "更新のダウンロードに失敗: {0}",
                StatusApplyingAdminUpdates = "ダウンロード完了。管理者権限で更新とローカライズを適用しています...",
                StatusUpdatesDoneFmt = "選択したプラグインの更新が完了しました！（{0}）",
                StatusSyncingSymbols = "Microsoft シンボルサーバーから現在の OS 用 DWM シンボルを取得中...",
                StatusSyncCancelled = "シンボル取得がキャンセルされました。",
                StatusSyncDoneFmt = "現在の OS 用 DWM シンボルの準備が完了しました！（{0}）",
                StatusSyncFailed = "シンボルのダウンロードに失敗しました。通信環境を確認して再試行してください。",
                StatusDeployLocalInit = "ローカル環境を初期化中（内蔵コンポーネント・.NET・DWM シンボルを構成）...",
                StatusDeployStep1 = "ステップ 1/2: 最新の .NET 9 / 10 ランタイムと DWM シンボルを構成中...",
                StatusDeployCancelled = "環境デプロイがキャンセルされました。",
                StatusDeployStep2 = "ステップ 2/2: GitHub から最新のプラグインを確認・取得中...",
                ProgDownloadMbPctFmt = "{0}: {1:0.0} / {2:0.0} MB ({3}%)...",
                ProgDownloadMbFmt = "{0}: {1:0.0} MB ダウンロード済み...",
                ProgMatchingPdbFmt = "OS 用 DWM シンボルを取得中 ({0})",
                ProgDownloadingDotNetFmt = "Microsoft 公式サーバーから .NET {0} ランタイムをダウンロード中",
                ProgInstallingDotNetFmt = ".NET {0} デスクトップ ランタイムをサイレント導入中...",
                ProgWingetDotNetFmt = "winget で .NET {0} ランタイムを導入中...",
                ProgExtractingCore = "内蔵コアコンポーネントを検証・展開しています...",
                ProgInstallingOpenShell = "[1/4] Open-Shell スタートメニューをサイレント導入中...",
                ProgApplyingLocalLang = "[1/4] ローカライズ言語パックと OS 互換設定を適用中...",
                ProgCheckingDn10 = "[2/4] .NET 10 デスクトップ ランタイムを確認・導入中...",
                ProgCheckingDn9 = "[3/4] .NET 9 デスクトップ ランタイムを確認・導入中...",
                ProgMatchingDwmSym = "[4/4] 現在の Windows ビルド用 DWM シンボルを照合中...",
                ProgBootstrapAllDone = "システム実行環境の初期化が完了しました！",
                ProgStartingDwmEngine = "DWM Aero グラスエンジンを起動しています...",
                DlgBootstrapTitle = "実行環境の自動初期化",
                DlgBootstrapBodyFmt = "必要な実行環境（Open-Shell または .NET 10 デスクトップ ランタイム）がまだ初期化されていません。\n\n今すぐ自動セットアップして「{0}」を適用しますか？\n（進捗は下部ステータスバーに表示され、自動起動は既定でオフのままです）",
                DlgNeedDn9Title = ".NET 9 デスクトップ ランタイムが必要",
                DlgNeedDn9Body = "DWMBlurGlass の詳細 GUI を開くには .NET 9 デスクトップ ランタイムが必要です（通常のグラス切替には不要です）。\n\n今すぐ自動ダウンロード・インストールして開きますか？",
                DlgTipTitle = "お知らせ",
                DlgSelectPluginBody = "更新するプラグインを少なくとも 1 つ選択してください。",
                DlgDeployLatestTitle = "最新システム環境の一括デプロイ",
                DlgDeployLatestBody = "最新のシステム環境を一括構築します：\n\n1. Microsoft 公式 CDN から最新の .NET 9 / .NET 10 ランタイムを導入・更新；\n2. 現在の Windows バージョンに対応する DWM シンボルと Win10/11 最適化を適用；\n3. GitHub から最新の RetroBar・Open-Shell・DWMBlurGlass を取得し、ローカライズ言語を適用。\n\n開始しますか？",
                Tab4Header = "  情報と自動更新  ",
                AboutProjSecTitle = "1. 本プロジェクトの公式 GitHub リリースと本体の自動更新",
                AboutProjDesc = "単一ファイルで動作するポータブル Windows クラシックテーマセンター。Win95〜Win8.1 の全 15 テーマを再現し、10 言語自動判別に対応します。",
                AboutEditionFull = "壁紙収録フル版",
                AboutEditionLite = "壁紙なし軽量版",
                AboutMetaFmt = "作成者: KKpoler (@nomooner)   |   現在のエディション: {0}",
                AboutLblReleases = "公式リリース頁:",
                BtnOpenProjRepo = "プロジェクト頁を開く",
                BtnOpenProjReleases = "GitHub Releases を開く",
                BtnCheckSelfUpdate = "本体の更新を確認",
                BtnRunSelfUpdate = "本体を自動ダウンロード更新",
                AboutSelfStateIdle = "「本体の更新を確認」をクリックすると GitHub Releases の最新版を確認できます。",
                AboutSelfChecking = "GitHub Releases に接続して本体の最新版を確認中...",
                AboutSelfUpToDateFmt = "現在のプログラムは最新リリース版（{0}）です！",
                AboutSelfNewVerFmt = "新バージョン {0} が公開されています！右のボタンで自動更新・再起動できます。",
                AboutSelfCheckErrFmt = "更新の確認に失敗しました: {0}",
                AboutSelfDownloadingFmt = "新しい本体 ({0}) をダウンロードしています...",
                AboutSelfApplying = "ダウンロード完了。本体を置き換えて自動再起動しています...",
                AboutPluginsSecTitle = "2. 同梱オープンソースプラグインの出典・ライセンス・公式 URL",
                AboutRbMeta = "作成者: dremin   |   ライセンス: MIT License",
                AboutRbDesc = "Windows 95 / 98 / Me / 2000 / Server 2003 / XP / Longhorn / Vista / 7 / 8.1 のクラシックタスクバー再現エンジン。",
                AboutOsMeta = "作成者: Open-Shell Team (Classic Shell 派生)   |   ライセンス: MIT License",
                AboutOsDesc = "クラシック単列・Windows XP 2列・Vista / Win7 Aero スタートメニュー再現エンジンと公式言語パック。",
                AboutDwmMeta = "作成者: Maplespe   |   ライセンス: LGPL-3.0 License",
                AboutDwmDesc = "Windows 10 / 11 ウィンドウタイトルバーの Aero グラスぼかし・反射テクスチャおよび DWM シンボル自動照合。",
                BtnVisitRepo = "GitHub を開く",
                AboutLicenseNote = "オープンソース謝辞: 本プロジェクトは各上流プロジェクトのライセンス（MIT / LGPL-3.0）に準拠して公式バイナリと最適化構成を統合しています。各開発者の皆様に心より感謝申し上げます。",
                AboutWallpaperNote = "壁紙の著作権表記: フル版に含まれるクラシック風壁紙はすべて現代の 2K / 4K 高解像度画面向けに再描画・高精細レンダリングされた画像であり、元のデザインおよび OS 商標の著作権はMicrosoft Corporationに帰属します（非商用・学習目的限定）。",
                GlassBadgeClickTip = "クリックして Aero ガラス効果をオン/オフ",
                LblUnifiedGlass = "統合 Aero ガラス (Vista/7/8):",
                GlassPresetOff = "0% オフ",
                GlassPresetClassic = "65% 標準",
                GlassPresetFull = "100% 全透明",
                StatusAppliedGlassPctFmt = "タスクバー・スタートメニュー・タイトルバーへ {0}% Aero ガラスを同期適用しました ({1})。",
                BadgeActiveTheme = "使用中",
                BtnRestoreOrigWp = "元の壁紙に戻す",
                StatusRestoredWpOnlyFmt = "元のシステム壁紙を復元しました（{0}）。タスクバーとメニューは維持されます。",
                WpCatAll = "すべて",
                BtnPrevWp = "◀ 前へ",
                BtnNextWp = "次へ ▶",
                WpDoubleClickHint = "クリックでプレビュー、ダブルクリックで壁紙に設定",
                BtnAutoFixEnv = "ワンクリック環境構築・修復",
                BtnManualDotNet = ".NET を手動ダウンロード",
                DnBadgeClickTip = "クリックして公式直リンクを表示",
                DnDlgTitle = ".NET Desktop Runtime 手動ダウンロード",
                DnDlgIntro = "内蔵ダウンローダーは 6 並列分割に対応しています。接続が遅い地域では以下の公式直リンクをブラウザやダウンローダーで手動取得・インストールしてください：",
                DnDlgCopyUrl = "URL コピー",
                DnDlgOpenBrowser = "ブラウザで開く",
                DnDlgCopiedFmt = ".NET {0} の公式直リンクをコピーしました。",
                DnDlgOpenPortal = "Microsoft .NET 公式ページを開く",
                DnDlgAltTip = "ヒント: 端末で winget install Microsoft.DotNet.DesktopRuntime.10 を実行して導入することもできます。",
                DnDlgRecheck = "状態を再確認",
                BtnUpgradeToFmt = "{0} へ今すぐ更新"
            };

            // ==================== 5. ko-KR (한국어) ====================
            _dict["ko-KR"] = new UiText
            {
                Code = "ko-KR",
                FontFamily = "Malgun Gothic, Segoe UI",
                AppTitle = "Windows 클래식 테마 센터",
                AuthorCredit = "제작자: KKpoler",
                StartupErrPrefix = "시작 오류:\n",
                MissingPayloadErr = "내장 리소스 패키지가 없습니다 (RetroPayload.zip).",
                GlassBadgeChecking = "Aero 글래스 확인 중",
                GlassBadgeOn = "Aero 글래스: 켜짐",
                GlassBadgeOff = "Aero 글래스: 꺼짐",
                Tab1Header = "  클래식 Windows 테마  ",
                Tab2HeaderFull = "  배경화면 및 Aero 글래스  ",
                Tab2HeaderNoWp = "  창 Aero 글래스 효과  ",
                Tab3Header = "  환경 배포 · 로컬 언어 · 업데이트 및 자동 시작  ",
                LblTaskbarStyle = "작업 표시줄:",
                StyleIconOnly = "아이콘만 (텍스트 없음)",
                StyleCompactText = "간결한 아이콘+텍스트",
                StyleClassicText = "클래식 넓은 버튼",
                StyleShortIconOnly = "아이콘만",
                StyleShortCompact = "간결한 텍스트",
                StyleShortClassic = "클래식 텍스트",
                LblScale = "배율:",
                ScaleAuto = "화면 자동 맞춤",
                Scale100 = "100% (1080P)",
                Scale120 = "120% (2K 기본값)",
                Scale125 = "125% (약간 크게)",
                Scale150 = "150% (4K 권장)",
                ChkMultiMon = "다중 모니터",
                ChkMultiMonTip = "듀얼/다중 모니터 연결 시 모든 화면에 클래식 작업 표시줄 표시",
                BtnRestoreNative = "기본 데스크톱 복원",
                BtnRestoreNativeTip = "클래식 작업 표시줄과 시작 메뉴를 종료하고 Windows 기본 데스크톱으로 복원",
                ThemeNames = BuildMap(
                    "Vista", "Windows Vista Aero",
                    "Win7", "Windows 7 Aero",
                    "VistaBasic", "Windows Vista Basic (베이직)",
                    "Longhorn", "Windows Longhorn 4074 (개발판)",
                    "Win81", "Windows 8.1 Metro 클래식",
                    "WinXP", "Windows XP 루나 블루 (Luna Blue)",
                    "WinXPOlive", "Windows XP 올리브 그린 (Olive Green)",
                    "WinXPSilver", "Windows XP 메탈릭 실버 (Silver)",
                    "WinXPRoyale", "Windows XP Royale (로열 블루)",
                    "WinXPZune", "Windows XP Zune / Noir (다크 오렌지)",
                    "Win2003", "Windows Server 2003 (클래식 실버)",
                    "Win2000", "Windows 2000 Professional",
                    "WinMe", "Windows Me (밀레니엄 클래식)",
                    "Win98", "Windows 98 클래식",
                    "Win95", "Windows 95 오리지널"
                ),
                ThemeSubtitles = BuildMap(
                    "Vista", "블랙 글래스 오브 · Aero 메뉴 · 순정 Aurora 2K",
                    "Win7", "아이스 블루 글래스 · 2줄 시계 및 바탕 화면 보기 · Harmony",
                    "VistaBasic", "불투명 슬레이트 바 · Basic 메뉴 · Vista 기본 배경",
                    "Longhorn", "슬레이트 반투명 글래스 · Midnight 메뉴 · Field 2K",
                    "Win81", "플랫 반투명 메트로 바 · Win8 메뉴 · Win8.1 기본 배경",
                    "WinXP", "초록 시작 버튼 · 2단 루나 메뉴 · 순정 Bliss 초원",
                    "WinXPOlive", "올리브 그린 작업 표시줄 · 올리브 메뉴 · Autumn 2K",
                    "WinXPSilver", "메탈릭 실버 작업 표시줄 · 실버 메뉴 · Ascent 2K",
                    "WinXPRoyale", "로열 고광택 블루 · 크리스탈 그린 버튼 · Energy Bliss",
                    "WinXPZune", "옵시디언 블랙 바 + 오렌지 버튼 · Vortec 2K",
                    "Win2003", "브러시드 티타늄 실버 버튼 및 바 · Server Silver 배경",
                    "Win2000", "깔끔한 3D 그레이 바 · 단일 열 클래식 메뉴 · Win2000 기본",
                    "WinMe", "밀레니엄 3D 바 · 단일 열 메뉴 · Windows Me 기본 배경",
                    "Win98", "3D 빠른 실행 바 · 세로 로고 메뉴 · Win98 깃발 배경",
                    "Win95", "초대 3D 작업 표시줄 · 세로 로고 메뉴 · Win95 구름 배경"
                ),
                WpHeaderFmt = "1. 내장 역대 OS 순정 2K / 4K 배경화면 라이브러리 ({0}장 · 실시간 미리보기)",
                WpDesc = "Windows 95 / 98 / Me / 2000 / Server 2003 / XP / Longhorn / Vista / Win7 / Win8.1 / Win10 / Win11 순정 배경화면 포함:",
                BtnApplyWp = "선택 배경화면 적용",
                BtnOpenWpDir = "배경화면 폴더 열기",
                DwmHeaderFull = "2. 전역 창 Aero 글래스 효과 (DWMBlurGlass 바로 켜기/끄기)",
                DwmHeaderNoWp = "전역 창 Aero 글래스 효과 (DWMBlurGlass 바로 켜기/끄기 · 배경화면 제외 경량판)",
                DwmStateChecking = "현재 상태: 확인 중...",
                DwmStateOn = "현재 상태: 창 Aero 글래스 켜짐",
                DwmStateOff = "현재 상태: 창 Aero 글래스 꺼짐",
                DwmDesc = "최적화된 Vista Aero 안정 프로필 내장 (Win10 / Win11 테두리 자동 감지 및 최초 실행 시 현재 OS 커널 심볼 자동 다운로드).",
                BtnEnableGlass = "글래스 켜기",
                BtnDisableGlass = "글래스 끄기",
                BtnOpenDwmGui = "고급 설정 열기",
                Sec1Title = "2. 시작프로그램 및 로컬 언어 설정",
                LblAutoStart = "자동 시작:",
                ChkAutoRb = "RetroBar 작업 표시줄",
                ChkAutoOs = "Open-Shell 시작 메뉴",
                ChkAutoDwm = "DWMBlurGlass 글래스",
                BtnSaveAuto = "설정 저장",
                BtnAutoOffAll = "모두 끄기",
                LblLocalLang = "로컬 언어:",
                LangAutoOptionFmt = "시스템 언어 따르기 ({0})",
                BtnApplyLocalLang = "로컬 언어 적용",
                LangStateReadyFmt = "동기화됨: {0}",
                LangStateFallbackFmt = "동기화됨: {0} (미지원 플러그인은 영어로 기본 설정됨)",
                LangStatePendingFmt = "대상 언어: {0} (오른쪽 버튼으로 적용)",
                Sec2Title = "3. 플러그인 버전 확인 및 온라인 선택 업데이트 (공식 GitHub 저장소)",
                BundledOfflineBanner = "3개 플러그인(RetroBar / Open-Shell / DWMBlurGlass)이 오프라인으로 내장되어 있어 테마 전환 또는 '초기화' 시 다운로드 없이 자동 설치됩니다. 아래 온라인 업데이트는 선택 사항입니다.",
                ColComponent = "업데이트할 구성 요소",
                ColInstalledVer = "설치된 버전",
                ColLatestVer = "GitHub 최신 버전",
                ColStatusNote = "상태 설명",
                ChkUpdRb = "RetroBar (클래식 작업 표시줄)",
                ChkUpdOs = "Open-Shell (시작 메뉴)",
                ChkUpdDwm = "DWMBlurGlass (Aero 글래스)",
                VerChecking = "확인 중...",
                VerNotInstalled = "미설치",
                VerInstalled = "설치됨",
                VerUnchecked = "미확인",
                VerQueryFailed = "조회 실패",
                VerNetTimeout = "네트워크 시간 초과",
                VerNoReleaseInfo = "버전 정보 없음",
                NoteNotInstalled = "오프라인 내장됨 — 테마 전환 또는 초기화 시 자동 설치 (다운로드 불필요)",
                NoteNewVersion = "새 버전 발견! 자동 선택됨",
                NoteUpToDate = "최신 버전입니다 (재설치 가능)",
                BtnCheckUpdates = "온라인 최신 버전 확인",
                BtnRunUpdates = "선택한 플러그인 업데이트",
                Sec3Title = "1. 시스템 런타임 감지 및 Win10 / Win11 새 PC 원클릭 환경 배포",
                BadgeDn10Title = ".NET 10 데스크톱 런타임",
                BadgeDn9Title = ".NET 9 데스크톱 런타임",
                BadgeCoreTitle = "핵심 테마 구성 요소",
                BadgeSymTitle = "OS DWM 커널 심볼",
                EnvReadyVerFmt = "준비됨 v{0}",
                EnvCoreReady = "배포 완료",
                EnvCorePending = "초기화 필요",
                EnvSymReady = "OS 커널 일치",
                EnvSymPending = "일치 필요",
                ChkSysOpt = "Windows 투명 효과 자동 활성화 및 Win10 / Win11 창 테두리·메뉴 정렬 최적화",
                OsArchDesc = "Microsoft 공식 CDN 직접 다운로더 내장 (Store나 winget 없이 현재 Windows 빌드에 맞는 DWM 심볼 자동 다운로드).",
                BtnSyncSym = "OS 심볼 매칭",
                BtnSyncSymTip = "Windows 업데이트 후 현재 커널 버전에 맞는 DWM 심볼을 다시 다운로드합니다",
                BtnDeployLocal = "로컬 환경 원클릭 초기화",
                BtnDeployLatest = "최신 전체 환경 배포",
                StatusReady = "준비 완료: 원하는 클래식 테마나 기능을 선택하면 즉시 적용됩니다.",
                StatusAppliedPresetFmt = "적용 완료: {0} ({1} · 배율 {2}% · {3})",
                StatusSavedTaskbarFmt = "작업 표시줄 설정 저장됨: {0} · 배율 {1}% (테마 카드를 클릭하면 시작됩니다)",
                StatusRestoredNativeFullFmt = "클래식 작업 표시줄과 메뉴를 종료하고 기본 데스크톱 및 배경화면을 복원했습니다 ({0})",
                StatusRestoredNativeNoWpFmt = "클래식 작업 표시줄과 메뉴를 종료하고 기본 데스크톱을 복원했습니다 ({0})",
                StatusAppliedWpFmt = "배경화면 적용됨: {0} ({1})",
                StatusSwitchingToFmt = "{0} 테마로 전환 중 ...",
                StatusBootstrapInit = "관리자 권한을 요청하여 실행 환경을 초기화하는 중...",
                StatusBootstrapCancelled = "환경 초기화가 취소되었습니다.",
                StatusBootstrapDoneFmt = "로컬 실행 환경 초기화 완료! ({0})",
                StatusDwmTurningOff = "전역 창 Aero 글래스를 끄는 중...",
                StatusDwmTurningOn = "전역 창 Aero 글래스를 켜는 중...",
                StatusDwmFirstSymOn = "최초 실행: 현재 OS 커널 심볼을 자동 다운로드하고 Aero 글래스를 켜는 중...",
                StatusDwmToggledOnFmt = "전역 창 Aero 글래스 켜짐 ({0})",
                StatusDwmToggledOffFmt = "전역 창 Aero 글래스 꺼짐 ({0})",
                StatusAdminCancelled = "작업이 취소되었습니다 (관리자 권한 미승인).",
                StatusDn9Installing = ".NET 9 데스크톱 런타임 다운로드 및 설치 중...",
                StatusDn9OpenedGui = ".NET 9 설치 후 DWMBlurGlass 고급 설정을 열었습니다.",
                StatusDn9Failed = ".NET 9 데스크톱 런타임 설치가 완료되지 않았습니다.",
                StatusOpenedDwmGui = "DWMBlurGlass 고급 설정 창을 열었습니다.",
                StatusAutoSavedFmt = "자동 시작 설정이 저장되었습니다 ({0})",
                StatusAutoSavedPartial = "현재 사용자 자동 시작 저장됨 (DWM 예약 작업 관리자 권한 미승인).",
                StatusAppliedLangFmt = "UI 및 3개 플러그인 로컬 언어 적용 완료: {0} ({1})",
                StatusAppliedLangFallbackFmt = "로컬 언어 적용됨: {0} (미지원 플러그인은 영어로 자동 설정 · {1})",
                StatusCheckingGitHub = "GitHub에 연결하여 플러그인 최신 버전을 확인하는 중...",
                StatusCheckDoneFmt = "버전 확인 완료 ({0}). 업데이트할 항목을 선택하세요.",
                StatusDownloadingUpdates = "GitHub에서 선택한 플러그인 업데이트를 다운로드하는 중...",
                StatusDownloadingPluginFmt = "최신 {0} ({1}) 다운로드 중 ...",
                StatusDownloadFailedFmt = "업데이트 다운로드 실패: {0}",
                StatusApplyingAdminUpdates = "다운로드 완료. 관리자 권한으로 업데이트 및 로컬 언어 설정을 적용 중...",
                StatusUpdatesDoneFmt = "선택한 플러그인이 모두 업데이트되었습니다! ({0})",
                StatusSyncingSymbols = "Microsoft 심볼 서버에서 현재 Windows 버전의 DWM 심볼을 다운로드하는 중...",
                StatusSyncCancelled = "심볼 매칭 작업이 취소되었습니다.",
                StatusSyncDoneFmt = "현재 OS DWM 커널 심볼 매칭 완료! ({0})",
                StatusSyncFailed = "심볼 다운로드 실패. 네트워크 연결을 확인한 후 다시 시도하세요.",
                StatusDeployLocalInit = "로컬 환경 원클릭 초기화 중 (내장 구성 요소, .NET 런타임 및 DWM 심볼 구성)...",
                StatusDeployStep1 = "1/2단계: 최신 .NET 9 & .NET 10 런타임 배포 및 DWM 심볼 매칭 중...",
                StatusDeployCancelled = "시스템 환경 배포가 취소되었습니다.",
                StatusDeployStep2 = "2/2단계: GitHub에서 최신 플러그인 버전을 확인 및 가져오는 중...",
                ProgDownloadMbPctFmt = "{0}: {1:0.0} / {2:0.0} MB ({3}%)...",
                ProgDownloadMbFmt = "{0}: {1:0.0} MB 다운로드됨...",
                ProgMatchingPdbFmt = "현재 PC용 DWM 커널 심볼 다운로드 중 ({0})",
                ProgDownloadingDotNetFmt = "Microsoft 공식 서버에서 .NET {0} 데스크톱 런타임 다운로드 중",
                ProgInstallingDotNetFmt = ".NET {0} 데스크톱 런타임 자동 설치 중, 잠시만 기다려 주세요...",
                ProgWingetDotNetFmt = "시스템 패키지 관리자로 .NET {0} 런타임 설치 중...",
                ProgExtractingCore = "내장 핵심 테마 구성 요소를 확인 및 추출하는 중...",
                ProgInstallingOpenShell = "[1/4] Open-Shell 시작 메뉴 자동 설치 중...",
                ProgApplyingLocalLang = "[1/4] 플러그인 로컬 언어 팩 및 호환성 설정 적용 중...",
                ProgCheckingDn10 = "[2/4] .NET 10 데스크톱 런타임 확인 및 배포 중...",
                ProgCheckingDn9 = "[3/4] .NET 9 데스크톱 런타임 확인 및 배포 중...",
                ProgMatchingDwmSym = "[4/4] 현재 Windows 버전용 DWM 커널 심볼 확인 중...",
                ProgBootstrapAllDone = "시스템 실행 환경 초기화가 모두 완료되었습니다!",
                ProgStartingDwmEngine = "DWM 전역 창 Aero 글래스 엔진 시작 중...",
                DlgBootstrapTitle = "새 PC 실행 환경 자동 초기화",
                DlgBootstrapBodyFmt = "현재 PC에 실행 환경(Open-Shell 또는 .NET 10 데스크톱 런타임)이 아직 초기화되지 않았습니다.\n\n지금 원클릭으로 자동 배포하고 「{0}」 테마를 적용하시겠습니까?\n(하단 상태 표시줄에 진행률이 표시되며, 자동 시작은 기본적으로 꺼져 있습니다.)",
                DlgNeedDn9Title = ".NET 9 데스크톱 런타임 필요",
                DlgNeedDn9Body = "DWMBlurGlass 고급 설정 GUI를 열려면 .NET 9 데스크톱 런타임이 필요합니다 (일반 글래스 켜기/끄기에는 필요하지 않음).\n\n지금 자동으로 설치하고 고급 설정을 여시겠습니까?",
                DlgTipTitle = "알림",
                DlgSelectPluginBody = "업데이트할 플러그인을 하나 이상 선택해 주세요!",
                DlgDeployLatestTitle = "최신 전체 시스템 환경 배포",
                DlgDeployLatestBody = "최신 전체 시스템 환경 배포를 실행합니다:\n\n1. Microsoft 공식 서버에서 최신 .NET 9 및 .NET 10 데스크톱 런타임 설치/업그레이드;\n2. 현재 Windows 버전에 맞는 DWM 커널 심볼 다운로드 및 Win10/11 최적화;\n3. GitHub에서 최신 RetroBar, Open-Shell, DWMBlurGlass 업데이트 및 로컬 언어 동기화.\n\n지금 시작하시겠습니까?",
                Tab4Header = "  정보 및 자동 업데이트  ",
                AboutProjSecTitle = "1. 본 프로젝트 공식 GitHub 릴리스 페이지 및 프로그램 자동 업데이트",
                AboutProjDesc = "단일 파일 포터블 Windows 클래식 테마 센터로 Win95부터 Win8.1까지 15종의 클래식 테마와 10개 국어 자동 감지를 지원합니다.",
                AboutEditionFull = "배경화면 포함 전체판",
                AboutEditionLite = "배경화면 제외 경량판",
                AboutMetaFmt = "제작자: KKpoler (@nomooner)   |   현재 실행 에디션: {0}",
                AboutLblReleases = "공식 릴리스:",
                BtnOpenProjRepo = "프로젝트 홈 열기",
                BtnOpenProjReleases = "GitHub 릴리스 열기",
                BtnCheckSelfUpdate = "프로그램 업데이트 확인",
                BtnRunSelfUpdate = "자동 다운로드 및 업데이트",
                AboutSelfStateIdle = "「프로그램 업데이트 확인」을 클릭하면 GitHub Releases에서 최신 배포판을 확인합니다.",
                AboutSelfChecking = "GitHub Releases에 연결하여 최신 버전을 확인하는 중...",
                AboutSelfUpToDateFmt = "현재 최신 배포 버전({0})을 사용 중입니다!",
                AboutSelfNewVerFmt = "새 버전 {0} 발견! 버튼을 클릭하면 자동으로 다운로드하여 교체 후 재시작합니다.",
                AboutSelfCheckErrFmt = "업데이트 확인 실패: {0}",
                AboutSelfDownloadingFmt = "새 버전 프로그램({0})을 다운로드하는 중...",
                AboutSelfApplying = "다운로드 완료. 실행 파일을 교체하고 자동으로 다시 시작합니다...",
                AboutPluginsSecTitle = "2. 내장 3대 오픈소스 플러그인 출처, 라이선스 및 저장소 주소",
                AboutRbMeta = "개발자: dremin   |   라이선스: MIT License",
                AboutRbDesc = "Windows 95 / 98 / Me / 2000 / Server 2003 / XP / Longhorn / Vista / 7 / 8.1 클래식 작업 표시줄 구현 엔진.",
                AboutOsMeta = "개발자: Open-Shell Team (Classic Shell 기반)   |   라이선스: MIT License",
                AboutOsDesc = "클래식 단일 열, Windows XP 2단 및 Vista / Win7 Aero 시작 메뉴 엔진과 공식 다국어 리소스 팩.",
                AboutDwmMeta = "개발자: Maplespe   |   라이선스: LGPL-3.0 License",
                AboutDwmDesc = "Windows 10 / 11 전역 창 제목 표시줄 Aero 글래스 블러, 반사 텍스처 및 커널 심볼 자동 매칭.",
                BtnVisitRepo = "GitHub 방문",
                AboutLicenseNote = "오픈소스 고지: 본 프로젝트는 상위 오픈소스 컴포넌트의 라이선스(MIT / LGPL-3.0)를 준수하여 공식 바이너리와 최적화된 테마 구성을 통합하였습니다. 모든 오픈소스 개발자분들께 감사드립니다.",
                AboutWallpaperNote = "배경화면 저작권 안내: 전체판에 포함된 클래식 배경화면은 현대 2K / 4K 고해상도 디스플레이에 맞춰 재렌더링 및 리메이크된 고화질 이미지이며, 원본 디자인 및 운영체제 상표 저작권은 Microsoft Corporation에게 귀속됩니다(비상업적 용도 전용).",
                GlassBadgeClickTip = "클릭하여 창 에어로 글래스 효과 켜기/끄기",
                LblUnifiedGlass = "통합 에어로 글래스 (Vista/7/8):",
                GlassPresetOff = "0% 끄기",
                GlassPresetClassic = "65% 기본",
                GlassPresetFull = "100% 완전투명",
                StatusAppliedGlassPctFmt = "작업 표시줄·시작 메뉴·창 제목 표시줄에 {0}% 통합 에어로 글래스를 적용했습니다 ({1}).",
                BadgeActiveTheme = "사용 중",
                BtnRestoreOrigWp = "원래 배경화면 복원",
                StatusRestoredWpOnlyFmt = "원래 시스템 배경화면을 복원했습니다({0}). 작업 표시줄과 메뉴는 유지됩니다.",
                WpCatAll = "전체",
                BtnPrevWp = "◀ 이전",
                BtnNextWp = "다음 ▶",
                WpDoubleClickHint = "클릭하여 미리보기, 더블 클릭으로 배경화면 즉시 적용",
                BtnAutoFixEnv = "원클릭 환경 구축 / 복구",
                BtnManualDotNet = ".NET 수동 다운로드",
                DnBadgeClickTip = "클릭하여 공식 직접 다운로드 링크 확인",
                DnDlgTitle = ".NET 데스크톱 런타임 수동 다운로드",
                DnDlgIntro = "내장 다운로더는 6스레드 분할 가속을 지원합니다. 다운로드가 느린 지역이라면 아래 공식 직링크를 복사해 브라우저나 IDM 등으로 직접 설치하세요:",
                DnDlgCopyUrl = "링크 복사",
                DnDlgOpenBrowser = "브라우저에서 열기",
                DnDlgCopiedFmt = ".NET {0} 공식 다운로드 링크를 복사했습니다.",
                DnDlgOpenPortal = "Microsoft .NET 공식 다운로드 페이지 열기",
                DnDlgAltTip = "팁: 터미널에서 winget install Microsoft.DotNet.DesktopRuntime.10 명령으로 설치한 뒤 아래 '상태 다시 확인'을 누르세요.",
                DnDlgRecheck = "상태 다시 확인",
                BtnUpgradeToFmt = "{0}(으)로 즉시 업그레이드"
            };

            // ==================== 6. de-DE (Deutsch) ====================
            _dict["de-DE"] = new UiText
            {
                Code = "de-DE",
                FontFamily = "Segoe UI, Microsoft YaHei UI",
                AppTitle = "Windows Klassik-Themencenter",
                AuthorCredit = "Autor: KKpoler",
                StartupErrPrefix = "Startfehler:\n",
                MissingPayloadErr = "Integriertes Ressourcenpaket fehlt (RetroPayload.zip).",
                GlassBadgeChecking = "Aero Glass prüfen",
                GlassBadgeOn = "Aero Glass: EIN",
                GlassBadgeOff = "Aero Glass: AUS",
                Tab1Header = "  Klassische Windows-Themen  ",
                Tab2HeaderFull = "  Hintergründe & Aero Glass  ",
                Tab2HeaderNoWp = "  Fenster-Aero-Glass  ",
                Tab3Header = "Umgebung · Sprache · Updates & Start",
                LblTaskbarStyle = "Stil:",
                StyleIconOnly = "Nur Symbole (ohne Text)",
                StyleCompactText = "Kompakt mit Text",
                StyleClassicText = "Klassisch breit",
                StyleShortIconOnly = "Nur Symbole",
                StyleShortCompact = "Kompakt",
                StyleShortClassic = "Klassisch",
                LblScale = "Skalierung:",
                ScaleAuto = "Automatisch",
                Scale100 = "100% (1080p)",
                Scale120 = "120% (2K Standard)",
                Scale125 = "125% (Mittel)",
                Scale150 = "150% (4K Empfohlen)",
                ChkMultiMon = "Multi-Monitor",
                ChkMultiMonTip = "Klassische Taskleiste auf allen angeschlossenen Monitoren anzeigen",
                BtnRestoreNative = "Original-Desktop",
                BtnRestoreNativeTip = "Klassische Taskleiste und Startmenü beenden und nativen Windows-Desktop wiederherstellen",
                ThemeNames = BuildMap(
                    "Vista", "Windows Vista Aero",
                    "Win7", "Windows 7 Aero",
                    "VistaBasic", "Windows Vista Basic",
                    "Longhorn", "Windows Longhorn 4074 (Dev)",
                    "Win81", "Windows 8.1 Metro Klassisch",
                    "WinXP", "Windows XP Luna Blau",
                    "WinXPOlive", "Windows XP Olivgrün",
                    "WinXPSilver", "Windows XP Silber (Metallic)",
                    "WinXPRoyale", "Windows XP Royale (Media Center)",
                    "WinXPZune", "Windows XP Zune / Noir",
                    "Win2003", "Windows Server 2003 (Silber)",
                    "Win2000", "Windows 2000 Professional",
                    "WinMe", "Windows Me (Millennium)",
                    "Win98", "Windows 98 Klassisch",
                    "Win95", "Windows 95 Original"
                ),
                ThemeSubtitles = BuildMap(
                    "Vista", "Obsidian-Glaskugel · Aero-Menü · Aurora 2K",
                    "Win7", "Eisblaues Superbar-Glas · 2-zeilige Uhr · Harmony",
                    "VistaBasic", "Opake Glanzleiste · Basic-Menü · Vista Standard",
                    "Longhorn", "Schiefer-Milchglas · Midnight-Menü · Field 2K",
                    "Win81", "Flache transparente Leiste · Win8-Menü · Harmony 8.1",
                    "WinXP", "Grüner Startknopf · 2-Spalten-Menü · Bliss 2K",
                    "WinXPOlive", "Olivgrüne Taskleiste · Oliv-Menü · Autumn 2K",
                    "WinXPSilver", "Silberne Luna-Leiste · Silber-Menü · Ascent 2K",
                    "WinXPRoyale", "Hochglanz Royale-Blau · Grüner Knopf · Energy Bliss",
                    "WinXPZune", "Obsidian-Leiste + oranger Startknopf · Vortec 2K",
                    "Win2003", "Gebürstetes Titansilber & Leiste · Server Silber",
                    "Win2000", "Prägnante 3D-Grauleiste · Klassik-Menü · Win2000",
                    "WinMe", "Millennium 3D-Leiste · Einspaltiges Menü · WinMe",
                    "Win98", "3D-Schnellstartleiste · Klassik-Menü · Win98-Flagge",
                    "Win95", "Originale 3D-Leiste ohne Schnellstart · Win95 Wolken"
                ),
                WpHeaderFmt = "1. Integrierte 2K / 4K Standard-Hintergründe ({0} Bilder · Live-Vorschau)",
                WpDesc = "Originale Standard-Hintergründe aus Windows 95 / 98 / Me / 2000 / Server 2003 / XP / Longhorn / Vista / Win7 / Win8.1 / Win10 / Win11:",
                BtnApplyWp = "Hintergrund anwenden",
                BtnOpenWpDir = "Ordner öffnen",
                DwmHeaderFull = "2. Globaler Fenster-Aero-Glass-Effekt (Direktschalter für DWMBlurGlass)",
                DwmHeaderNoWp = "Globaler Fenster-Aero-Glass-Effekt (Direktschalter · Lite-Version behält aktuelles Hintergrundbild)",
                DwmStateChecking = "Status: Wird geprüft...",
                DwmStateOn = "Status: Fenster-Aero-Glass ist AKTIV",
                DwmStateOff = "Status: Fenster-Aero-Glass ist AUS",
                DwmDesc = "Abgestimmtes Vista-Aero-Profil integriert (erkennt Win10 / Win11 automatisch und lädt beim ersten Start passende DWM-Symbole herunter).",
                BtnEnableGlass = "Aero Glass ein",
                BtnDisableGlass = "Aero Glass aus",
                BtnOpenDwmGui = "Erweiterte Einstellungen",
                Sec1Title = "2. Autostart- & Lokalisierungseinstellungen",
                LblAutoStart = "Autostart:",
                ChkAutoRb = "RetroBar-Leiste",
                ChkAutoOs = "Open-Shell-Menü",
                ChkAutoDwm = "DWMBlurGlass",
                BtnSaveAuto = "Speichern",
                BtnAutoOffAll = "Alle aus",
                LblLocalLang = "Sprache:",
                LangAutoOptionFmt = "Systemsprache ({0})",
                BtnApplyLocalLang = "Lokalisierte Sprache anwenden",
                LangStateReadyFmt = "Aktiv: {0}",
                LangStateFallbackFmt = "Aktiv: {0} (nicht unterstützte Plugins auf Englisch)",
                LangStatePendingFmt = "Ziel: {0} (rechts klicken zum Anwenden)",
                Sec2Title = "3. Plugin-Versionen & Online-Updater (Offizielle GitHub-Releases)",
                BundledOfflineBanner = "Alle 3 Plugins (RetroBar / Open-Shell / DWMBlurGlass) sind offline integriert und werden beim Themenwechsel oder über 'Initialisieren' automatisch installiert — kein Download nötig.",
                ColComponent = "Komponente auswählen",
                ColInstalledVer = "Installiert",
                ColLatestVer = "GitHub-Version",
                ColStatusNote = "Status / Hinweis",
                ChkUpdRb = "RetroBar (Taskleiste)",
                ChkUpdOs = "Open-Shell (Startmenü)",
                ChkUpdDwm = "DWMBlurGlass (Aero Glass)",
                VerChecking = "Prüfe...",
                VerNotInstalled = "Nicht installiert",
                VerInstalled = "Installiert",
                VerUnchecked = "Ungeprüft",
                VerQueryFailed = "Fehler",
                VerNetTimeout = "Zeitüberschreitung",
                VerNoReleaseInfo = "Keine Versionsinfo",
                NoteNotInstalled = "Offline integriert — automatische Installation bei Themenwechsel (kein Download nötig)",
                NoteNewVersion = "Update verfügbar! Automatisch gewählt",
                NoteUpToDate = "Aktuell (Neuinstallation möglich)",
                BtnCheckUpdates = "Online-Versionen prüfen",
                BtnRunUpdates = "Ausgewählte aktualisieren",
                Sec3Title = "1. Laufzeitprüfung & Ein-Klick-Bereitstellung für Win10 / Win11",
                BadgeDn10Title = ".NET 10 Desktop-Runtime",
                BadgeDn9Title = ".NET 9 Desktop-Runtime",
                BadgeCoreTitle = "Kernkomponenten",
                BadgeSymTitle = "OS-DWM-Symbole",
                EnvReadyVerFmt = "Bereit v{0}",
                EnvCoreReady = "Vollständig",
                EnvCorePending = "Ausstehend",
                EnvSymReady = "OS abgeglichen",
                EnvSymPending = "Abgleich nötig",
                ChkSysOpt = "Windows-Transparenz automatisch aktivieren und Win10/11-Ränder & Menüausrichtung anpassen",
                OsArchDesc = "Direkter Microsoft-CDN-Downloader integriert (kein Store/winget nötig; lädt exakt passende DWM-Symbole automatisch).",
                BtnSyncSym = "Symbole abgleichen",
                BtnSyncSymTip = "Passende DWM-Kernelsymbole nach einem Windows-Update herunterladen",
                BtnDeployLocal = "Lokale Umgebung initialisieren",
                BtnDeployLatest = "Neueste Gesamtumgebung installieren",
                StatusReady = "Bereit: Wählen Sie ein klassisches Thema oder eine Funktion zur sofortigen Anwendung.",
                StatusAppliedPresetFmt = "Angewendet: {0} ({1} · Skalierung {2}% · {3})",
                StatusSavedTaskbarFmt = "Taskleisteneinstellung gespeichert: {0} · {1}% (Themenkarte klicken zum Starten)",
                StatusRestoredNativeFullFmt = "Klassische Leiste & Menü beendet, Original-Desktop & Hintergrund wiederhergestellt ({0})",
                StatusRestoredNativeNoWpFmt = "Klassische Leiste & Menü beendet, Original-Desktop wiederhergestellt ({0})",
                StatusAppliedWpFmt = "Hintergrundbild angewendet: {0} ({1})",
                StatusSwitchingToFmt = "Wechsle zu {0} ...",
                StatusBootstrapInit = "Administratorrechte werden angefordert, Umgebung wird initialisiert...",
                StatusBootstrapCancelled = "Initialisierung abgebrochen.",
                StatusBootstrapDoneFmt = "Lokale Laufzeitumgebung erfolgreich initialisiert! ({0})",
                StatusDwmTurningOff = "Aero Glass wird deaktiviert...",
                StatusDwmTurningOn = "Aero Glass wird aktiviert...",
                StatusDwmFirstSymOn = "Erststart: DWM-Symbole werden geladen und Aero Glass aktiviert...",
                StatusDwmToggledOnFmt = "Fenster-Aero-Glass aktiviert ({0})",
                StatusDwmToggledOffFmt = "Fenster-Aero-Glass deaktiviert ({0})",
                StatusAdminCancelled = "Abgebrochen (keine Administratorrechte erteilt).",
                StatusDn9Installing = ".NET 9 Desktop-Runtime wird heruntergeladen und installiert...",
                StatusDn9OpenedGui = ".NET 9 installiert und erweiterte DWMBlurGlass-Oberfläche geöffnet.",
                StatusDn9Failed = ".NET 9-Installation wurde nicht abgeschlossen.",
                StatusOpenedDwmGui = "Erweiterte DWMBlurGlass-Einstellungen geöffnet.",
                StatusAutoSavedFmt = "Autostart-Einstellungen gespeichert ({0})",
                StatusAutoSavedPartial = "Benutzer-Autostart gespeichert (Adminrechte für DWM-Aufgabe abgelehnt).",
                StatusAppliedLangFmt = "Lokalisierte Sprache für UI & alle Plugins angewendet: {0} ({1})",
                StatusAppliedLangFallbackFmt = "Sprache angewendet: {0} (nicht unterstützte Plugins auf Englisch · {1})",
                StatusCheckingGitHub = "Verbinde mit GitHub zur Prüfung auf neue Plugin-Versionen...",
                StatusCheckDoneFmt = "Versionsprüfung abgeschlossen ({0}). Komponenten zum Update wählbar.",
                StatusDownloadingUpdates = "Ausgewählte Updates werden von GitHub heruntergeladen...",
                StatusDownloadingPluginFmt = "Lade neuestes {0} ({1}) herunter ...",
                StatusDownloadFailedFmt = "Update-Download fehlgeschlagen: {0}",
                StatusApplyingAdminUpdates = "Download fertig. Wende Updates & Lokalisierung mit Adminrechten an...",
                StatusUpdatesDoneFmt = "Ausgewählte Plugins erfolgreich aktualisiert! ({0})",
                StatusSyncingSymbols = "Passende DWM-Kernelsymbole werden vom Microsoft-Server geladen...",
                StatusSyncCancelled = "Symbolabgleich abgebrochen.",
                StatusSyncDoneFmt = "DWM-Kernelsymbole für dieses System sind bereit! ({0})",
                StatusSyncFailed = "Symbol-Download unvollständig. Bitte Internetverbindung prüfen.",
                StatusDeployLocalInit = "Initialisiere lokale Umgebung (Plugins, .NET-Runtimes & DWM-Symbole)...",
                StatusDeployStep1 = "Schritt 1/2: Installiere .NET 9 & 10 Runtimes und gleiche DWM-Symbole ab...",
                StatusDeployCancelled = "Umgebungsbereitstellung abgebrochen.",
                StatusDeployStep2 = "Schritt 2/2: Prüfe und lade neueste Plugin-Releases von GitHub...",
                ProgDownloadMbPctFmt = "{0}: {1:0.0} / {2:0.0} MB ({3}%)...",
                ProgDownloadMbFmt = "{0}: {1:0.0} MB geladen...",
                ProgMatchingPdbFmt = "Lade passendes DWM-Symbol ({0})",
                ProgDownloadingDotNetFmt = "Lade .NET {0} Desktop-Runtime von Microsoft CDN",
                ProgInstallingDotNetFmt = "Installiere .NET {0} Desktop-Runtime im Hintergrund...",
                ProgWingetDotNetFmt = "Installiere .NET {0} Desktop-Runtime über winget...",
                ProgExtractingCore = "Integrierte Kernkomponenten werden entpackt...",
                ProgInstallingOpenShell = "[1/4] Open-Shell Startmenü wird installiert...",
                ProgApplyingLocalLang = "[1/4] Lokalisierte Sprachpakete & Kompatibilität werden konfiguriert...",
                ProgCheckingDn10 = "[2/4] Prüfe und installiere .NET 10 Desktop-Runtime...",
                ProgCheckingDn9 = "[3/4] Prüfe und installiere .NET 9 Desktop-Runtime...",
                ProgMatchingDwmSym = "[4/4] Gleiche DWM-Kernelsymbole für dieses Windows ab...",
                ProgBootstrapAllDone = "Initialisierung der Systemumgebung abgeschlossen!",
                ProgStartingDwmEngine = "Starte globale DWM Aero-Glass-Engine...",
                DlgBootstrapTitle = "Automatische Umgebungsinitialisierung",
                DlgBootstrapBodyFmt = "Die Laufzeitumgebung ist auf diesem PC noch nicht eingerichtet (Open-Shell oder .NET 10 Desktop-Runtime fehlt).\n\nJetzt automatisch einrichten und „{0}“ anwenden?\n(Fortschritt wird unten angezeigt; Autostart bleibt standardmäßig deaktiviert.)",
                DlgNeedDn9Title = ".NET 9 Desktop-Runtime erforderlich",
                DlgNeedDn9Body = "Für die erweiterte DWMBlurGlass-Oberfläche wird die .NET 9 Desktop-Runtime benötigt (für das normale Ein-/Ausschalten nicht nötig).\n\nJetzt automatisch herunterladen und installieren?",
                DlgTipTitle = "Hinweis",
                DlgSelectPluginBody = "Bitte wählen Sie mindestens ein Plugin zur Aktualisierung aus!",
                DlgDeployLatestTitle = "Neueste Gesamtumgebung bereitstellen",
                DlgDeployLatestBody = "Folgende Schritte werden ausgeführt:\n\n1. Neueste .NET 9 & .NET 10 Desktop-Runtimes direkt von Microsoft installieren;\n2. Passende DWM-Kernelsymbole & Win10/11-Parameter abgleichen;\n3. Neueste Versionen von RetroBar, Open-Shell und DWMBlurGlass von GitHub laden und lokalisieren.\n\nJetzt starten?",
                Tab4Header = "  Über & Updates  ",
                AboutProjSecTitle = "1. Offizielle GitHub-Releases & Automatisches Programm-Update",
                AboutProjDesc = "Portables Einzeldatei-Themencenter für 15 klassische Windows-Desktops (Win95 bis Win8.1) mit automatischer 10-Sprachen-Erkennung.",
                AboutEditionFull = "Vollversion (mit Hintergründen)",
                AboutEditionLite = "Lite-Version (ohne Hintergründe)",
                AboutMetaFmt = "Autor: KKpoler (@nomooner)   |   Aktuelle Edition: {0}",
                AboutLblReleases = "GitHub-Releases:",
                BtnOpenProjRepo = "Projektseite öffnen",
                BtnOpenProjReleases = "Releases-Seite öffnen",
                BtnCheckSelfUpdate = "App-Update prüfen",
                BtnRunSelfUpdate = "App automatisch aktualisieren",
                AboutSelfStateIdle = "Klicken Sie auf „App-Update prüfen“, um auf GitHub Releases nach neuen Versionen zu suchen.",
                AboutSelfChecking = "Verbinde mit GitHub Releases zur Suche nach Programm-Updates...",
                AboutSelfUpToDateFmt = "Sie verwenden bereits die neueste veröffentlichte Version ({0})!",
                AboutSelfNewVerFmt = "Neue Version {0} verfügbar! Rechts klicken zum automatischen Herunterladen und Neustarten.",
                AboutSelfCheckErrFmt = "Updateprüfung fehlgeschlagen: {0}",
                AboutSelfDownloadingFmt = "Lade neue Programmversion ({0}) herunter...",
                AboutSelfApplying = "Download geprüft. Programm wird ersetzt und neu gestartet...",
                AboutPluginsSecTitle = "2. Integrierte Open-Source-Plugins — Herkunft, Lizenzen & Projektadressen",
                AboutRbMeta = "Autor: dremin   |   Lizenz: MIT License",
                AboutRbDesc = "Detailgetreue klassische Taskleiste für Windows 95 / 98 / Me / 2000 / Server 2003 / XP / Longhorn / Vista / 7 / 8.1.",
                AboutOsMeta = "Autor: Open-Shell Team (Classic-Shell-Fork)   |   Lizenz: MIT License",
                AboutOsDesc = "Klassisches einspaltiges, Windows-XP-zweispaltiges sowie Vista/Win7-Aero-Startmenü samt Sprachpaketen.",
                AboutDwmMeta = "Autor: Maplespe   |   Lizenz: LGPL-3.0 License",
                AboutDwmDesc = "Globaler Windows 10 / 11 DWM Aero-Glass-Unschärfeeffekt, Reflexionstextur und automatischer Symbolabgleich.",
                BtnVisitRepo = "GitHub öffnen",
                AboutLicenseNote = "Open-Source-Hinweis: Dieses Projekt integriert unveränderte Originalkomponenten gemäß deren MIT- und LGPL-3.0-Lizenzen. Herzlichen Dank an alle Upstream-Entwickler.",
                AboutWallpaperNote = "Hintergrundbild-Urheberrecht: Alle Hintergrundbilder der Vollversion sind für moderne 2K/4K-Displays neu gerenderte HD-Grafiken; ursprüngliche Designs und OS-Markenrechte liegen bei Microsoft Corporation (nur zur nichtkommerziellen Nutzung).",
                GlassBadgeClickTip = "Klicken, um Aero Glass ein-/auszuschalten",
                LblUnifiedGlass = "Aero Glass (Vista/7/8):",
                GlassPresetOff = "0% Aus",
                GlassPresetClassic = "65% Klassisch",
                GlassPresetFull = "100% Klar",
                StatusAppliedGlassPctFmt = "{0}% einheitliches Aero Glass auf Taskleiste, Startmenü & Fensterrahmen angewendet ({1}).",
                BadgeActiveTheme = "Aktiv",
                BtnRestoreOrigWp = "Original-Hintergrund",
                StatusRestoredWpOnlyFmt = "Original-Hintergrundbild wiederhergestellt ({0}); Taskleiste & Menü bleiben aktiv.",
                WpCatAll = "Alle",
                BtnPrevWp = "◀ Zurück",
                BtnNextWp = "Weiter ▶",
                WpDoubleClickHint = "Klick = Vorschau, Doppelklick = direkt als Hintergrundbild setzen",
                BtnAutoFixEnv = "1-Klick-Setup / Reparatur",
                BtnManualDotNet = ".NET manuell laden",
                DnBadgeClickTip = "Klicken für direkte offizielle .NET-Download-Links",
                DnDlgTitle = ".NET Desktop Runtime manuell herunterladen",
                DnDlgIntro = "Der integrierte Downloader nutzt 6 parallele Streams. Bei langsamer Verbindung kopieren Sie einfach den direkten Link für Browser oder Download-Manager:",
                DnDlgCopyUrl = "Link kopieren",
                DnDlgOpenBrowser = "Im Browser öffnen",
                DnDlgCopiedFmt = "Direkter .NET-{0}-Download-Link in die Zwischenablage kopiert.",
                DnDlgOpenPortal = "Offizielle Microsoft-.NET-Seite öffnen",
                DnDlgAltTip = "Tipp: Alternativ 'winget install Microsoft.DotNet.DesktopRuntime.10' ausführen und unten neu prüfen.",
                DnDlgRecheck = "Neu prüfen",
                BtnUpgradeToFmt = "Auf {0} aktualisieren"
            };

            // ==================== 7. fr-FR (Français) ====================
            _dict["fr-FR"] = new UiText
            {
                Code = "fr-FR",
                FontFamily = "Segoe UI, Microsoft YaHei UI",
                AppTitle = "Centre de thèmes Windows classiques",
                AuthorCredit = "Auteur : KKpoler",
                StartupErrPrefix = "Erreur au démarrage :\n",
                MissingPayloadErr = "Archive de ressources intégrée introuvable (RetroPayload.zip).",
                GlassBadgeChecking = "Vérification Aero",
                GlassBadgeOn = "Aero Glass : ACTIVÉ",
                GlassBadgeOff = "Aero Glass : DÉSACTIVÉ",
                Tab1Header = "  Thèmes Windows classiques  ",
                Tab2HeaderFull = "  Fonds d'écran & Aero Glass  ",
                Tab2HeaderNoWp = "  Effet Aero Glass  ",
                Tab3Header = "Environnement · Langue · Mises à jour",
                LblTaskbarStyle = "Style :",
                StyleIconOnly = "Icônes seules (sans texte)",
                StyleCompactText = "Compact avec texte",
                StyleClassicText = "Classique large",
                StyleShortIconOnly = "Icônes seules",
                StyleShortCompact = "Compact",
                StyleShortClassic = "Classique",
                LblScale = "Échelle :",
                ScaleAuto = "Automatique",
                Scale100 = "100 % (1080p)",
                Scale120 = "120 % (2K défaut)",
                Scale125 = "125 % (Moyen)",
                Scale150 = "150 % (4K conseillé)",
                ChkMultiMon = "Multi-écrans",
                ChkMultiMonTip = "Afficher la barre des tâches classique sur tous les écrans connectés",
                BtnRestoreNative = "Bureau natif",
                BtnRestoreNativeTip = "Quitter la barre classique et le menu Démarrer pour restaurer le bureau Windows natif",
                ThemeNames = BuildMap(
                    "Vista", "Windows Vista Aero",
                    "Win7", "Windows 7 Aero",
                    "VistaBasic", "Windows Vista Basic",
                    "Longhorn", "Windows Longhorn 4074 (Dév)",
                    "Win81", "Windows 8.1 Metro Classique",
                    "WinXP", "Windows XP Bleu Luna",
                    "WinXPOlive", "Windows XP Vert Olive",
                    "WinXPSilver", "Windows XP Argent métallisé",
                    "WinXPRoyale", "Windows XP Royale (Media Center)",
                    "WinXPZune", "Windows XP Zune / Noir",
                    "Win2003", "Windows Server 2003 (Argent)",
                    "Win2000", "Windows 2000 Professionnel",
                    "WinMe", "Windows Me (Millennium)",
                    "Win98", "Windows 98 Classique",
                    "Win95", "Windows 95 Original"
                ),
                ThemeSubtitles = BuildMap(
                    "Vista", "Orbe de verre obsidienne · Menu Aero · Aurora 2K",
                    "Win7", "Verre bleu glacé · Horloge 2 lignes & Aperçu · Harmony",
                    "VistaBasic", "Barre opaque brillante · Menu Basic · Vista défaut",
                    "Longhorn", "Verre dépoli ardoise · Menu Midnight · Field 2K",
                    "Win81", "Barre plate translucide · Menu Win8 · Harmony 8.1",
                    "WinXP", "Bouton Démarrer vert · Menu Luna bleu · Bliss 2K",
                    "WinXPOlive", "Barre vert olive officielle · Menu olive · Autumn 2K",
                    "WinXPSilver", "Barre Luna argentée · Menu argent · Ascent 2K",
                    "WinXPRoyale", "Bleu Royale brillant · Bouton cristal · Energy Bliss",
                    "WinXPZune", "Barre noire obsidienne + bouton orange · Vortec 2K",
                    "Win2003", "Bouton titane brossé & barre argent · Server Silver",
                    "Win2000", "Barre 3D grise sobre · Menu classique · Win2000",
                    "WinMe", "Barre 3D Millennium · Menu une colonne · WinMe",
                    "Win98", "Barre Lancement rapide 3D · Menu classique · Win98",
                    "Win95", "Barre 3D originale sans Lancement rapide · Win95"
                ),
                WpHeaderFmt = "1. Bibliothèque intégrée de {0} fonds d'écran 2K / 4K d'origine (Aperçu direct)",
                WpDesc = "Fonds d'écran officiels inclus pour Windows 95 / 98 / Me / 2000 / Server 2003 / XP / Longhorn / Vista / Win7 / Win8.1 / Win10 / Win11 :",
                BtnApplyWp = "Appliquer le fond",
                BtnOpenWpDir = "Ouvrir le dossier",
                DwmHeaderFull = "2. Effet Aero Glass global des fenêtres (Interrupteur direct DWMBlurGlass)",
                DwmHeaderNoWp = "Effet Aero Glass global des fenêtres (Interrupteur direct · Édition sans fonds d'écran)",
                DwmStateChecking = "État actuel : Vérification...",
                DwmStateOn = "État actuel : Aero Glass des fenêtres ACTIVÉ",
                DwmStateOff = "État actuel : Aero Glass des fenêtres DÉSACTIVÉ",
                DwmDesc = "Profil stable Vista Aero préconfiguré (adapte les bordures Win10 / Win11 et télécharge automatiquement les symboles DWM au premier lancement).",
                BtnEnableGlass = "Activer Aero Glass",
                BtnDisableGlass = "Désactiver Aero",
                BtnOpenDwmGui = "Paramètres avancés",
                Sec1Title = "2. Démarrage automatique et langue de localisation",
                LblAutoStart = "Démarrage :",
                ChkAutoRb = "Barre RetroBar",
                ChkAutoOs = "Menu Open-Shell",
                ChkAutoDwm = "DWMBlurGlass",
                BtnSaveAuto = "Enregistrer",
                BtnAutoOffAll = "Tout couper",
                LblLocalLang = "Langue :",
                LangAutoOptionFmt = "Langue du système ({0})",
                BtnApplyLocalLang = "Appliquer la langue locale",
                LangStateReadyFmt = "Synchronisé : {0}",
                LangStateFallbackFmt = "Synchronisé : {0} (anglais par défaut si non traduit)",
                LangStatePendingFmt = "Cible : {0} (cliquer pour appliquer)",
                Sec2Title = "3. Versions des extensions & mise à jour en ligne (Dépôts GitHub officiels)",
                BundledOfflineBanner = "Les 3 extensions (RetroBar / Open-Shell / DWMBlurGlass) sont intégrées hors ligne et s'installent automatiquement au changement de thème ou via 'Initialiser' — aucun téléchargement requis.",
                ColComponent = "Composant à mettre à jour",
                ColInstalledVer = "Version installée",
                ColLatestVer = "Dernière sur GitHub",
                ColStatusNote = "État / Dépôt",
                ChkUpdRb = "RetroBar (Barre classique)",
                ChkUpdOs = "Open-Shell (Menu Démarrer)",
                ChkUpdDwm = "DWMBlurGlass (Aero Glass)",
                VerChecking = "Analyse...",
                VerNotInstalled = "Non installé",
                VerInstalled = "Installé",
                VerUnchecked = "Non vérifié",
                VerQueryFailed = "Échec",
                VerNetTimeout = "Délai dépassé",
                VerNoReleaseInfo = "Aucune version trouvée",
                NoteNotInstalled = "Intégré hors ligne — installation auto au changement de thème (sans téléchargement)",
                NoteNewVersion = "Nouvelle version disponible ! Pré-cochée",
                NoteUpToDate = "À jour (réinstallation possible)",
                BtnCheckUpdates = "Vérifier les mises à jour",
                BtnRunUpdates = "Mettre à jour la sélection",
                Sec3Title = "1. Détection de l'environnement & déploiement en un clic (Win10 / Win11)",
                BadgeDn10Title = "Runtime .NET 10 Desktop",
                BadgeDn9Title = "Runtime .NET 9 Desktop",
                BadgeCoreTitle = "Composants clés",
                BadgeSymTitle = "Symboles noyau DWM",
                EnvReadyVerFmt = "Prêt v{0}",
                EnvCoreReady = "Déployé",
                EnvCorePending = "À initialiser",
                EnvSymReady = "Noyau synchronisé",
                EnvSymPending = "À synchroniser",
                ChkSysOpt = "Activer la transparence système et adapter automatiquement les bordures et le menu Win10 / Win11",
                OsArchDesc = "Téléchargeur CDN Microsoft intégré (sans Microsoft Store ni winget ; récupère automatiquement les symboles DWM exacts du système).",
                BtnSyncSym = "Synchroniser symboles",
                BtnSyncSymTip = "Télécharger les symboles noyau DWM correspondant à votre build Windows après une mise à jour",
                BtnDeployLocal = "Initialiser l'environnement local",
                BtnDeployLatest = "Déployer l'environnement complet",
                StatusReady = "Prêt : Sélectionnez un thème classique ou une option pour l'appliquer immédiatement.",
                StatusAppliedPresetFmt = "Appliqué : {0} ({1} · Échelle {2} % · {3})",
                StatusSavedTaskbarFmt = "Réglages enregistrés : {0} · Échelle {1} % (cliquez sur un thème pour lancer)",
                StatusRestoredNativeFullFmt = "Barre et menu classiques fermés, bureau et fond natifs restaurés ({0})",
                StatusRestoredNativeNoWpFmt = "Barre et menu classiques fermés, bureau Windows natif restauré ({0})",
                StatusAppliedWpFmt = "Fond d'écran appliqué : {0} ({1})",
                StatusSwitchingToFmt = "Passage à {0} ...",
                StatusBootstrapInit = "Demande des droits administrateur et initialisation de l'environnement...",
                StatusBootstrapCancelled = "Initialisation annulée.",
                StatusBootstrapDoneFmt = "Environnement local initialisé avec succès ! ({0})",
                StatusDwmTurningOff = "Désactivation d'Aero Glass...",
                StatusDwmTurningOn = "Activation d'Aero Glass...",
                StatusDwmFirstSymOn = "Premier lancement : Téléchargement des symboles DWM et activation d'Aero Glass...",
                StatusDwmToggledOnFmt = "Aero Glass global activé ({0})",
                StatusDwmToggledOffFmt = "Aero Glass global désactivé ({0})",
                StatusAdminCancelled = "Opération annulée (droits administrateur refusés).",
                StatusDn9Installing = "Téléchargement et installation du runtime .NET 9 Desktop...",
                StatusDn9OpenedGui = ".NET 9 installé et interface avancée DWMBlurGlass ouverte.",
                StatusDn9Failed = "L'installation de .NET 9 Desktop n'a pas abouti.",
                StatusOpenedDwmGui = "Interface avancée DWMBlurGlass ouverte.",
                StatusAutoSavedFmt = "Paramètres de démarrage enregistrés ({0})",
                StatusAutoSavedPartial = "Démarrage utilisateur enregistré (droits admin refusés pour la tâche DWM).",
                StatusAppliedLangFmt = "Langue locale appliquée à l'interface et aux extensions : {0} ({1})",
                StatusAppliedLangFallbackFmt = "Langue locale appliquée : {0} (anglais par défaut pour les extensions non traduites · {1})",
                StatusCheckingGitHub = "Connexion à GitHub pour vérifier les dernières versions...",
                StatusCheckDoneFmt = "Vérification terminée ({0}). Cochez les composants à mettre à jour.",
                StatusDownloadingUpdates = "Téléchargement des mises à jour sélectionnées depuis GitHub...",
                StatusDownloadingPluginFmt = "Téléchargement de {0} ({1}) ...",
                StatusDownloadFailedFmt = "Échec du téléchargement : {0}",
                StatusApplyingAdminUpdates = "Téléchargement terminé. Application des mises à jour et de la langue...",
                StatusUpdatesDoneFmt = "Les extensions sélectionnées ont été mises à jour ! ({0})",
                StatusSyncingSymbols = "Téléchargement des symboles DWM depuis le serveur Microsoft...",
                StatusSyncCancelled = "Synchronisation des symboles annulée.",
                StatusSyncDoneFmt = "Symboles noyau DWM prêts pour ce système ! ({0})",
                StatusSyncFailed = "Échec du téléchargement des symboles. Vérifiez votre connexion Internet.",
                StatusDeployLocalInit = "Initialisation locale (composants intégrés, runtimes .NET et symboles DWM)...",
                StatusDeployStep1 = "Étape 1/2 : Déploiement de .NET 9 & 10 et synchronisation des symboles DWM...",
                StatusDeployCancelled = "Déploiement annulé.",
                StatusDeployStep2 = "Étape 2/2 : Récupération des dernières versions d'extensions sur GitHub...",
                ProgDownloadMbPctFmt = "{0} : {1:0.0} / {2:0.0} Mo ({3} %)...",
                ProgDownloadMbFmt = "{0} : {1:0.0} Mo téléchargés...",
                ProgMatchingPdbFmt = "Téléchargement du symbole DWM système ({0})",
                ProgDownloadingDotNetFmt = "Téléchargement du runtime .NET {0} Desktop depuis Microsoft CDN",
                ProgInstallingDotNetFmt = "Installation silencieuse de .NET {0} Desktop en cours...",
                ProgWingetDotNetFmt = "Installation de .NET {0} Desktop via winget...",
                ProgExtractingCore = "Vérification et extraction des composants intégrés...",
                ProgInstallingOpenShell = "[1/4] Installation silencieuse du menu Open-Shell...",
                ProgApplyingLocalLang = "[1/4] Configuration des packs de langue locale et de la compatibilité...",
                ProgCheckingDn10 = "[2/4] Vérification et déploiement de .NET 10 Desktop...",
                ProgCheckingDn9 = "[3/4] Vérification et déploiement de .NET 9 Desktop...",
                ProgMatchingDwmSym = "[4/4] Synchronisation des symboles noyau DWM pour ce Windows...",
                ProgBootstrapAllDone = "Initialisation de l'environnement système terminée !",
                ProgStartingDwmEngine = "Démarrage du moteur Aero Glass DWM...",
                DlgBootstrapTitle = "Initialisation automatique de l'environnement",
                DlgBootstrapBodyFmt = "L'environnement requis n'est pas encore initialisé sur ce PC (Open-Shell ou .NET 10 Desktop manquant).\n\nVoulez-vous tout déployer automatiquement et appliquer « {0} » ?\n(La progression s'affichera en bas ; le démarrage auto reste désactivé par défaut.)",
                DlgNeedDn9Title = "Runtime .NET 9 Desktop requis",
                DlgNeedDn9Body = "L'interface avancée de DWMBlurGlass nécessite .NET 9 Desktop (inutile pour activer/désactiver Aero Glass directement).\n\nTélécharger et installer .NET 9 automatiquement maintenant ?",
                DlgTipTitle = "Information",
                DlgSelectPluginBody = "Veuillez cocher au moins une extension à mettre à jour !",
                DlgDeployLatestTitle = "Déployer l'environnement complet le plus récent",
                DlgDeployLatestBody = "Cette opération va déployer l'environnement complet à jour :\n\n1. Installation/mise à niveau de .NET 9 et .NET 10 Desktop depuis les serveurs Microsoft ;\n2. Téléchargement des symboles noyau DWM adaptés à ce Windows ;\n3. Mise à jour de RetroBar, Open-Shell et DWMBlurGlass depuis GitHub avec application de la langue locale.\n\nCommencer maintenant ?",
                Tab4Header = "  À propos & Mises à jour  ",
                AboutProjSecTitle = "1. Page officielle GitHub Releases & mise à jour automatique",
                AboutProjDesc = "Centre portable tout-en-un restaurant 15 thèmes Windows classiques (Win95 à Win8.1) avec détection automatique en 10 langues.",
                AboutEditionFull = "Édition complète (avec fonds)",
                AboutEditionLite = "Édition légère (sans fonds)",
                AboutMetaFmt = "Auteur : KKpoler (@nomooner)   |   Édition active : {0}",
                AboutLblReleases = "Page Releases :",
                BtnOpenProjRepo = "Dépôt du projet",
                BtnOpenProjReleases = "Ouvrir GitHub Releases",
                BtnCheckSelfUpdate = "Vérifier mise à jour",
                BtnRunSelfUpdate = "Mettre à jour l'application",
                AboutSelfStateIdle = "Cliquez sur « Vérifier mise à jour » pour rechercher une nouvelle version sur GitHub Releases.",
                AboutSelfChecking = "Connexion à GitHub Releases pour vérifier les mises à jour...",
                AboutSelfUpToDateFmt = "Vous utilisez déjà la dernière version publiée ({0}) !",
                AboutSelfNewVerFmt = "Nouvelle version {0} disponible ! Cliquez pour télécharger et redémarrer automatiquement.",
                AboutSelfCheckErrFmt = "Échec de la vérification : {0}",
                AboutSelfDownloadingFmt = "Téléchargement de la nouvelle version ({0})...",
                AboutSelfApplying = "Téléchargement vérifié. Remplacement et redémarrage automatique...",
                AboutPluginsSecTitle = "2. Extensions Open Source intégrées — Crédits, licences et dépôts officiels",
                AboutRbMeta = "Auteur : dremin   |   Licence : MIT License",
                AboutRbDesc = "Moteur fidèle de barre des tâches classique Windows 95 / 98 / Me / 2000 / Server 2003 / XP / Longhorn / Vista / 7 / 8.1.",
                AboutOsMeta = "Auteur : Open-Shell Team (issu de Classic Shell)   |   Licence : MIT License",
                AboutOsDesc = "Menu Démarrer classique, Windows XP à deux colonnes et Vista / Win7 Aero Glass avec packs multilingues.",
                AboutDwmMeta = "Auteur : Maplespe   |   Licence : LGPL-3.0 License",
                AboutDwmDesc = "Effet Aero Glass global DWM pour barres de titre Windows 10 / 11, reflets et synchronisation de symboles.",
                BtnVisitRepo = "Voir sur GitHub",
                AboutLicenseNote = "Mention Open Source : Ce projet intègre les composants officiels conformément à leurs licences MIT et LGPL-3.0. Un grand merci aux auteurs respectifs.",
                AboutWallpaperNote = "Droits d'auteur des fonds d'écran : Les fonds d'écran de l'édition complète sont des images HD 2K / 4K redessinées et re-rendues pour écrans modernes ; les concepts visuels originaux et marques appartiennent à Microsoft Corporation (usage non commercial uniquement).",
                GlassBadgeClickTip = "Cliquer pour activer/désactiver Aero Glass",
                LblUnifiedGlass = "Aero Glass unifié (Vista/7/8) :",
                GlassPresetOff = "0% Désactivé",
                GlassPresetClassic = "65% Classique",
                GlassPresetFull = "100% Clair",
                StatusAppliedGlassPctFmt = "Aero Glass unifié à {0}% appliqué à la barre des tâches, au menu Démarrer et aux fenêtres ({1}).",
                BadgeActiveTheme = "Actif",
                BtnRestoreOrigWp = "Fond d'origine",
                StatusRestoredWpOnlyFmt = "Fond d'écran d'origine restauré ({0}) ; la barre et le menu restent actifs.",
                WpCatAll = "Tous",
                BtnPrevWp = "◀ Préc.",
                BtnNextWp = "Suiv. ▶",
                WpDoubleClickHint = "Clic = aperçu, double-clic = appliquer comme fond d'écran",
                BtnAutoFixEnv = "Configuration / Réparation 1-clic",
                BtnManualDotNet = "Télécharger .NET",
                DnBadgeClickTip = "Cliquer pour les liens directs officiels .NET",
                DnDlgTitle = "Téléchargement manuel de .NET Desktop Runtime",
                DnDlgIntro = "Le téléchargeur intégré utilise 6 flux parallèles. Si le débit est lent, copiez un lien direct ci-dessous pour votre navigateur ou gestionnaire de téléchargements :",
                DnDlgCopyUrl = "Copier le lien",
                DnDlgOpenBrowser = "Ouvrir navigateur",
                DnDlgCopiedFmt = "Lien direct .NET {0} copié dans le presse-papiers.",
                DnDlgOpenPortal = "Ouvrir le portail Microsoft .NET",
                DnDlgAltTip = "Astuce : Vous pouvez aussi exécuter 'winget install Microsoft.DotNet.DesktopRuntime.10' puis cliquer sur Revérifier.",
                DnDlgRecheck = "Revérifier",
                BtnUpgradeToFmt = "Mettre à jour vers {0}"
            };

            // ==================== 8. es-ES (Español) ====================
            _dict["es-ES"] = new UiText
            {
                Code = "es-ES",
                FontFamily = "Segoe UI, Microsoft YaHei UI",
                AppTitle = "Centro de temas clásicos de Windows",
                AuthorCredit = "Autor: KKpoler",
                StartupErrPrefix = "Error de inicio:\n",
                MissingPayloadErr = "Falta el paquete de recursos integrado (RetroPayload.zip).",
                GlassBadgeChecking = "Comprobando Aero",
                GlassBadgeOn = "Aero Glass: ACTIVO",
                GlassBadgeOff = "Aero Glass: INACTIVO",
                Tab1Header = "  Temas clásicos de Windows  ",
                Tab2HeaderFull = "  Fondos y Aero Glass  ",
                Tab2HeaderNoWp = "  Efecto Aero Glass  ",
                Tab3Header = "Entorno · Idioma local · Actualizaciones",
                LblTaskbarStyle = "Estilo:",
                StyleIconOnly = "Solo iconos (sin texto)",
                StyleCompactText = "Compacto con texto",
                StyleClassicText = "Clásico ancho",
                StyleShortIconOnly = "Solo iconos",
                StyleShortCompact = "Compacto",
                StyleShortClassic = "Clásico",
                LblScale = "Escala:",
                ScaleAuto = "Automática",
                Scale100 = "100% (1080p)",
                Scale120 = "120% (2K pred.)",
                Scale125 = "125% (Medio)",
                Scale150 = "150% (4K recom.)",
                ChkMultiMon = "Multimonitor",
                ChkMultiMonTip = "Mostrar la barra de tareas clásica en todas las pantallas conectadas",
                BtnRestoreNative = "Escritorio nativo",
                BtnRestoreNativeTip = "Cerrar la barra clásica y el menú Inicio para restaurar el escritorio nativo de Windows",
                ThemeNames = BuildMap(
                    "Vista", "Windows Vista Aero",
                    "Win7", "Windows 7 Aero",
                    "VistaBasic", "Windows Vista Basic",
                    "Longhorn", "Windows Longhorn 4074 (Dev)",
                    "Win81", "Windows 8.1 Metro Clásico",
                    "WinXP", "Windows XP Azul Luna",
                    "WinXPOlive", "Windows XP Verde Oliva",
                    "WinXPSilver", "Windows XP Plata Metálico",
                    "WinXPRoyale", "Windows XP Royale (Media Center)",
                    "WinXPZune", "Windows XP Zune / Noir",
                    "Win2003", "Windows Server 2003 (Plata)",
                    "Win2000", "Windows 2000 Professional",
                    "WinMe", "Windows Me (Millennium)",
                    "Win98", "Windows 98 Clásico",
                    "Win95", "Windows 95 Original"
                ),
                ThemeSubtitles = BuildMap(
                    "Vista", "Orbe cristal obsidiana · Menú Aero · Aurora 2K",
                    "Win7", "Cristal azul hielo · Reloj 2 líneas y Peek · Harmony",
                    "VistaBasic", "Barra opaca brillante · Menú Basic · Vista original",
                    "Longhorn", "Cristal esmerilado pizarra · Menú Midnight · Field 2K",
                    "Win81", "Barra plana translúcida · Menú Win8 · Harmony 8.1",
                    "WinXP", "Botón Inicio verde · Menú Luna azul · Bliss 2K",
                    "WinXPOlive", "Barra verde oliva oficial · Menú oliva · Autumn 2K",
                    "WinXPSilver", "Barra Luna plateada · Menú plata · Ascent 2K",
                    "WinXPRoyale", "Azul Royale brillante · Botón cristal · Energy Bliss",
                    "WinXPZune", "Barra negra obsidiana + botón naranja · Vortec 2K",
                    "Win2003", "Botón titanio cepillado y barra plata · Server Silver",
                    "Win2000", "Barra 3D gris sobria · Menú clásico · Win2000",
                    "WinMe", "Barra 3D Millennium · Menú una columna · WinMe",
                    "Win98", "Barra Inicio rápido 3D · Menú clásico · Win98",
                    "Win95", "Barra 3D original sin Inicio rápido · Win95 Nubes"
                ),
                WpHeaderFmt = "1. Biblioteca integrada de {0} fondos originales 2K / 4K (Vista previa en vivo)",
                WpDesc = "Incluye fondos originales de Windows 95 / 98 / Me / 2000 / Server 2003 / XP / Longhorn / Vista / Win7 / Win8.1 / Win10 / Win11:",
                BtnApplyWp = "Aplicar fondo",
                BtnOpenWpDir = "Abrir carpeta",
                DwmHeaderFull = "2. Efecto Aero Glass global en ventanas (Interruptor directo DWMBlurGlass)",
                DwmHeaderNoWp = "Efecto Aero Glass global en ventanas (Interruptor directo · Edición ligera conserva su fondo actual)",
                DwmStateChecking = "Estado actual: Comprobando...",
                DwmStateOn = "Estado actual: Aero Glass en ventanas ACTIVADO",
                DwmStateOff = "Estado actual: Aero Glass en ventanas DESACTIVADO",
                DwmDesc = "Perfil estable Vista Aero preajustado (adapta bordes en Win10 / Win11 y descarga símbolos DWM automáticamente al activarlo por primera vez).",
                BtnEnableGlass = "Activar Aero Glass",
                BtnDisableGlass = "Desactivar Aero",
                BtnOpenDwmGui = "Ajustes avanzados",
                Sec1Title = "2. Inicio automático e idioma de localización",
                LblAutoStart = "Inicio auto.:",
                ChkAutoRb = "Barra RetroBar",
                ChkAutoOs = "Menú Open-Shell",
                ChkAutoDwm = "DWMBlurGlass",
                BtnSaveAuto = "Guardar",
                BtnAutoOffAll = "Desactivar todo",
                LblLocalLang = "Idioma local:",
                LangAutoOptionFmt = "Idioma del sistema ({0})",
                BtnApplyLocalLang = "Aplicar idioma local",
                LangStateReadyFmt = "Sincronizado: {0}",
                LangStateFallbackFmt = "Sincronizado: {0} (inglés por defecto si no está disponible)",
                LangStatePendingFmt = "Objetivo: {0} (pulse el botón para aplicar)",
                Sec2Title = "3. Versiones de complementos y actualización en línea (GitHub oficial)",
                BundledOfflineBanner = "Los 3 complementos (RetroBar / Open-Shell / DWMBlurGlass) vienen integrados sin conexión y se instalan automáticamente al cambiar de tema o pulsar 'Inicializar' — no hace falta descargar.",
                ColComponent = "Componente a actualizar",
                ColInstalledVer = "Versión instalada",
                ColLatestVer = "Última en GitHub",
                ColStatusNote = "Estado / Repositorio",
                ChkUpdRb = "RetroBar (Barra clásica)",
                ChkUpdOs = "Open-Shell (Menú Inicio)",
                ChkUpdDwm = "DWMBlurGlass (Aero Glass)",
                VerChecking = "Comprobando...",
                VerNotInstalled = "No instalado",
                VerInstalled = "Instalado",
                VerUnchecked = "Sin comprobar",
                VerQueryFailed = "Error",
                VerNetTimeout = "Tiempo agotado",
                VerNoReleaseInfo = "Sin datos de versión",
                NoteNotInstalled = "Integrado sin conexión — se instala automáticamente al cambiar de tema (sin descargar)",
                NoteNewVersion = "¡Nueva versión disponible! Seleccionada",
                NoteUpToDate = "Actualizado (puede marcar para reinstalar)",
                BtnCheckUpdates = "Comprobar versiones",
                BtnRunUpdates = "Actualizar seleccionados",
                Sec3Title = "1. Detección del entorno y despliegue en un clic para Win10 / Win11",
                BadgeDn10Title = "Runtime .NET 10 Desktop",
                BadgeDn9Title = "Runtime .NET 9 Desktop",
                BadgeCoreTitle = "Componentes base",
                BadgeSymTitle = "Símbolos DWM del SO",
                EnvReadyVerFmt = "Listo v{0}",
                EnvCoreReady = "Desplegado",
                EnvCorePending = "Pendiente",
                EnvSymReady = "SO sincronizado",
                EnvSymPending = "Por sincronizar",
                ChkSysOpt = "Activar transparencia del sistema y adaptar bordes y menú en Win10 / Win11",
                OsArchDesc = "Descargador directo desde CDN de Microsoft integrado (sin Store ni winget; descarga automáticamente los símbolos DWM exactos del sistema).",
                BtnSyncSym = "Sincronizar símbolos",
                BtnSyncSymTip = "Descargar símbolos DWM para la compilación actual de Windows tras actualizar el sistema",
                BtnDeployLocal = "Inicializar entorno local",
                BtnDeployLatest = "Desplegar entorno más reciente",
                StatusReady = "Listo: Seleccione cualquier tema clásico o función para aplicarlo al instante.",
                StatusAppliedPresetFmt = "Aplicado: {0} ({1} · Escala {2}% · {3})",
                StatusSavedTaskbarFmt = "Ajustes de barra guardados: {0} · Escala {1}% (pulse un tema para iniciar)",
                StatusRestoredNativeFullFmt = "Barra y menú clásicos cerrados; escritorio y fondo nativos restaurados ({0})",
                StatusRestoredNativeNoWpFmt = "Barra y menú clásicos cerrados; escritorio nativo restaurado ({0})",
                StatusAppliedWpFmt = "Fondo aplicado: {0} ({1})",
                StatusSwitchingToFmt = "Cambiando a {0} ...",
                StatusBootstrapInit = "Solicitando permisos de administrador e inicializando entorno...",
                StatusBootstrapCancelled = "Inicialización cancelada.",
                StatusBootstrapDoneFmt = "¡Entorno local inicializado correctamente! ({0})",
                StatusDwmTurningOff = "Desactivando Aero Glass global...",
                StatusDwmTurningOn = "Activando Aero Glass global...",
                StatusDwmFirstSymOn = "Primer uso: Descargando símbolos DWM del sistema y activando Aero Glass...",
                StatusDwmToggledOnFmt = "Aero Glass global activado ({0})",
                StatusDwmToggledOffFmt = "Aero Glass global desactivado ({0})",
                StatusAdminCancelled = "Operación cancelada (permiso de administrador denegado).",
                StatusDn9Installing = "Descargando e instalando .NET 9 Desktop Runtime...",
                StatusDn9OpenedGui = ".NET 9 instalado y ajustes avanzados de DWMBlurGlass abiertos.",
                StatusDn9Failed = "No se completó la instalación de .NET 9 Desktop Runtime.",
                StatusOpenedDwmGui = "Ajustes avanzados de DWMBlurGlass abiertos.",
                StatusAutoSavedFmt = "Ajustes de inicio automático guardados ({0})",
                StatusAutoSavedPartial = "Inicio de usuario guardado (permiso admin denegado para tarea DWM).",
                StatusAppliedLangFmt = "Idioma local aplicado a la interfaz y complementos: {0} ({1})",
                StatusAppliedLangFallbackFmt = "Idioma aplicado: {0} (inglés por defecto en complementos sin traducción · {1})",
                StatusCheckingGitHub = "Conectando con GitHub para comprobar las últimas versiones...",
                StatusCheckDoneFmt = "Comprobación completada ({0}). Marque los componentes a actualizar.",
                StatusDownloadingUpdates = "Descargando actualizaciones seleccionadas desde GitHub...",
                StatusDownloadingPluginFmt = "Descargando {0} ({1}) ...",
                StatusDownloadFailedFmt = "Error en la descarga: {0}",
                StatusApplyingAdminUpdates = "Descarga completa. Aplicando actualizaciones e idioma con permisos de admin...",
                StatusUpdatesDoneFmt = "¡Complementos seleccionados actualizados correctamente! ({0})",
                StatusSyncingSymbols = "Descargando símbolos DWM desde el servidor oficial de Microsoft...",
                StatusSyncCancelled = "Sincronización de símbolos cancelada.",
                StatusSyncDoneFmt = "¡Símbolos DWM del sistema listos! ({0})",
                StatusSyncFailed = "Descarga de símbolos incompleta. Compruebe su conexión a Internet.",
                StatusDeployLocalInit = "Inicializando entorno local (componentes base, .NET y símbolos DWM)...",
                StatusDeployStep1 = "Paso 1/2: Desplegando .NET 9 y 10 y sincronizando símbolos DWM...",
                StatusDeployCancelled = "Despliegue cancelado.",
                StatusDeployStep2 = "Paso 2/2: Obteniendo las últimas versiones desde GitHub...",
                ProgDownloadMbPctFmt = "{0}: {1:0.0} / {2:0.0} MB ({3}%)...",
                ProgDownloadMbFmt = "{0}: {1:0.0} MB descargados...",
                ProgMatchingPdbFmt = "Descargando símbolo DWM del sistema ({0})",
                ProgDownloadingDotNetFmt = "Descargando .NET {0} Desktop Runtime desde Microsoft CDN",
                ProgInstallingDotNetFmt = "Instalando .NET {0} Desktop Runtime en segundo plano...",
                ProgWingetDotNetFmt = "Instalando .NET {0} Desktop Runtime mediante winget...",
                ProgExtractingCore = "Verificando y extrayendo componentes principales...",
                ProgInstallingOpenShell = "[1/4] Instalando silenciosamente el menú Open-Shell...",
                ProgApplyingLocalLang = "[1/4] Configurando idioma local de complementos y compatibilidad...",
                ProgCheckingDn10 = "[2/4] Comprobando e instalando .NET 10 Desktop Runtime...",
                ProgCheckingDn9 = "[3/4] Comprobando e instalando .NET 9 Desktop Runtime...",
                ProgMatchingDwmSym = "[4/4] Sincronizando símbolos DWM para esta versión de Windows...",
                ProgBootstrapAllDone = "¡Inicialización del entorno del sistema completada!",
                ProgStartingDwmEngine = "Iniciando motor global Aero Glass DWM...",
                DlgBootstrapTitle = "Inicialización automática del entorno",
                DlgBootstrapBodyFmt = "Este equipo aún no ha inicializado el entorno necesario (falta Open-Shell o .NET 10 Desktop Runtime).\n\n¿Desea desplegarlo automáticamente ahora y aplicar «{0}»?\n(El progreso se mostrará abajo; el inicio automático permanece desactivado por defecto).",
                DlgNeedDn9Title = "Se requiere .NET 9 Desktop Runtime",
                DlgNeedDn9Body = "Abrir la interfaz avanzada de DWMBlurGlass requiere .NET 9 Desktop Runtime (no es necesario para activar/desactivar Aero Glass directamente).\n\n¿Descargar e instalar .NET 9 automáticamente ahora?",
                DlgTipTitle = "Aviso",
                DlgSelectPluginBody = "¡Seleccione al menos un complemento para actualizar!",
                DlgDeployLatestTitle = "Desplegar entorno completo más reciente",
                DlgDeployLatestBody = "Se ejecutará el despliegue completo actualizado:\n\n1. Instalar/actualizar .NET 9 y .NET 10 Desktop Runtime desde servidores oficiales de Microsoft;\n2. Descargar símbolos DWM exactos para este Windows y ajustes Win10/11;\n3. Actualizar RetroBar, Open-Shell y DWMBlurGlass desde GitHub y aplicar el idioma local.\n\n¿Comenzar ahora?",
                Tab4Header = "  Acerca de y Actualización  ",
                AboutProjSecTitle = "1. Página oficial de GitHub Releases y actualización automática",
                AboutProjDesc = "Centro portátil en un solo archivo que restaura 15 temas clásicos de Windows (Win95 a Win8.1) con detección automática en 10 idiomas.",
                AboutEditionFull = "Edición completa (con fondos)",
                AboutEditionLite = "Edición ligera (sin fondos)",
                AboutMetaFmt = "Autor: KKpoler (@nomooner)   |   Edición actual: {0}",
                AboutLblReleases = "GitHub Releases:",
                BtnOpenProjRepo = "Repositorio del proyecto",
                BtnOpenProjReleases = "Abrir página Releases",
                BtnCheckSelfUpdate = "Buscar actualización",
                BtnRunSelfUpdate = "Actualizar programa ahora",
                AboutSelfStateIdle = "Pulse «Buscar actualización» para comprobar en GitHub Releases si existe una nueva versión.",
                AboutSelfChecking = "Conectando con GitHub Releases para buscar actualizaciones...",
                AboutSelfUpToDateFmt = "¡Ya está ejecutando la última versión publicada ({0})!",
                AboutSelfNewVerFmt = "¡Nueva versión {0} disponible! Pulse el botón para descargar, reemplazar y reiniciar.",
                AboutSelfCheckErrFmt = "Error al comprobar actualización: {0}",
                AboutSelfDownloadingFmt = "Descargando nueva versión del programa ({0})...",
                AboutSelfApplying = "Descarga verificada. Reemplazando ejecutable y reiniciando...",
                AboutPluginsSecTitle = "2. Complementos Open Source integrados — Origen, licencias y repositorios",
                AboutRbMeta = "Autor: dremin   |   Licencia: MIT License",
                AboutRbDesc = "Motor fiel de barra de tareas clásica para Windows 95 / 98 / Me / 2000 / Server 2003 / XP / Longhorn / Vista / 7 / 8.1.",
                AboutOsMeta = "Autor: Open-Shell Team (basado en Classic Shell)   |   Licencia: MIT License",
                AboutOsDesc = "Motor de menú Inicio clásico, Windows XP de dos columnas y Vista / Win7 Aero Glass con paquetes de idioma.",
                AboutDwmMeta = "Autor: Maplespe   |   Licencia: LGPL-3.0 License",
                AboutDwmDesc = "Efecto Aero Glass global DWM en barras de título de Windows 10 / 11, reflejos y descarga automática de símbolos.",
                BtnVisitRepo = "Ver en GitHub",
                AboutLicenseNote = "Aviso Open Source: Este proyecto integra los binarios originales respetando sus licencias MIT y LGPL-3.0. Agradecimiento especial a sus autores originales.",
                AboutWallpaperNote = "Aviso sobre fondos de pantalla: Los fondos incluidos en la Edición Completa son imágenes HD 2K / 4K redibujadas y re-renderizadas para pantallas modernas; los diseños originales y marcas registradas pertenecen a Microsoft Corporation (solo uso no comercial).",
                GlassBadgeClickTip = "Haz clic para activar o desactivar Aero Glass",
                LblUnifiedGlass = "Aero Glass unificado (Vista/7/8):",
                GlassPresetOff = "0% Apagado",
                GlassPresetClassic = "65% Clásico",
                GlassPresetFull = "100% Cristal",
                StatusAppliedGlassPctFmt = "Aplicado {0}% de Aero Glass unificado en barra de tareas, menú Inicio y ventanas ({1}).",
                BadgeActiveTheme = "Activo",
                BtnRestoreOrigWp = "Restaurar fondo original",
                StatusRestoredWpOnlyFmt = "Fondo de pantalla original restaurado ({0}); barra y menú se mantienen activos.",
                WpCatAll = "Todos",
                BtnPrevWp = "◀ Anterior",
                BtnNextWp = "Siguiente ▶",
                WpDoubleClickHint = "Un clic para vista previa, doble clic para aplicar al escritorio",
                BtnAutoFixEnv = "Configurar / Reparar en 1 clic",
                BtnManualDotNet = "Descargar .NET manual",
                DnBadgeClickTip = "Haz clic para ver los enlaces directos oficiales de .NET",
                DnDlgTitle = "Descarga manual de .NET Desktop Runtime",
                DnDlgIntro = "El descargador integrado usa 6 hilos paralelos. Si es lento en tu región, copia el enlace directo para usar tu navegador o gestor de descargas:",
                DnDlgCopyUrl = "Copiar enlace",
                DnDlgOpenBrowser = "Abrir navegador",
                DnDlgCopiedFmt = "Enlace directo de .NET {0} copiado al portapapeles.",
                DnDlgOpenPortal = "Abrir portal oficial Microsoft .NET",
                DnDlgAltTip = "Consejo: También puedes ejecutar 'winget install Microsoft.DotNet.DesktopRuntime.10' y pulsar Recomprobar.",
                DnDlgRecheck = "Recomprobar",
                BtnUpgradeToFmt = "Actualizar a {0}"
            };

            // ==================== 9. ru-RU (Русский) ====================
            _dict["ru-RU"] = new UiText
            {
                Code = "ru-RU",
                FontFamily = "Segoe UI, Microsoft YaHei UI",
                AppTitle = "Центр классических тем Windows",
                AuthorCredit = "Автор: KKpoler",
                StartupErrPrefix = "Ошибка запуска:\n",
                MissingPayloadErr = "Встроенный архив ресурсов отсутствует (RetroPayload.zip).",
                GlassBadgeChecking = "Проверка Aero Glass",
                GlassBadgeOn = "Aero Glass: ВКЛ",
                GlassBadgeOff = "Aero Glass: ВЫКЛ",
                Tab1Header = "  Классические темы Windows  ",
                Tab2HeaderFull = "  Обои и Aero Glass  ",
                Tab2HeaderNoWp = "  Эффект Aero Glass  ",
                Tab3Header = "Среда · Язык · Обновления и запуск",
                LblTaskbarStyle = "Стиль:",
                StyleIconOnly = "Только значки (без текста)",
                StyleCompactText = "Компактный с текстом",
                StyleClassicText = "Классический широкий",
                StyleShortIconOnly = "Только значки",
                StyleShortCompact = "Компактный",
                StyleShortClassic = "Классический",
                LblScale = "Масштаб:",
                ScaleAuto = "Автоматически",
                Scale100 = "100% (1080p)",
                Scale120 = "120% (2K по умолч.)",
                Scale125 = "125% (Средний)",
                Scale150 = "150% (4K реком.)",
                ChkMultiMon = "Мультимонитор",
                ChkMultiMonTip = "Показывать классическую панель задач на всех подключенных мониторах",
                BtnRestoreNative = "Родной рабочий стол",
                BtnRestoreNativeTip = "Закрыть классическую панель и меню «Пуск», вернув стандартный рабочий стол Windows",
                ThemeNames = BuildMap(
                    "Vista", "Windows Vista Aero",
                    "Win7", "Windows 7 Aero",
                    "VistaBasic", "Windows Vista Basic (Упрощённая)",
                    "Longhorn", "Windows Longhorn 4074 (Dev)",
                    "Win81", "Windows 8.1 Metro Классика",
                    "WinXP", "Windows XP Синяя Luna",
                    "WinXPOlive", "Windows XP Оливковая",
                    "WinXPSilver", "Windows XP Серебристая",
                    "WinXPRoyale", "Windows XP Royale (Media Center)",
                    "WinXPZune", "Windows XP Zune / Noir",
                    "Win2003", "Windows Server 2003 (Серебро)",
                    "Win2000", "Windows 2000 Профессиональная",
                    "WinMe", "Windows Me (Millennium)",
                    "Win98", "Windows 98 Классическая",
                    "Win95", "Windows 95 Оригинальная"
                ),
                ThemeSubtitles = BuildMap(
                    "Vista", "Стеклянная сфера · Меню Aero · Обои Aurora 2K",
                    "Win7", "Ледяное стекло Superbar · Часы в 2 строки · Harmony",
                    "VistaBasic", "Непрозрачная панель · Меню Basic · Обои Vista",
                    "Longhorn", "Матовое сланцевое стекло · Меню Midnight · Field 2K",
                    "Win81", "Плоская прозрачная панель · Меню Win8 · Harmony 8.1",
                    "WinXP", "Зелёная кнопка Пуск · Двухколоночное меню · Bliss 2K",
                    "WinXPOlive", "Оливковая панель задач · Оливковое меню · Autumn 2K",
                    "WinXPSilver", "Серебристая панель Luna · Серебряное меню · Ascent 2K",
                    "WinXPRoyale", "Глянцевый синий Royale · Зелёный Пуск · Energy Bliss",
                    "WinXPZune", "Чёрная панель + оранжевая кнопка Пуск · Vortec 2K",
                    "Win2003", "Титан-серебристая кнопка и панель · Server Silver",
                    "Win2000", "Строгая 3D-панель · Классическое меню · Win2000",
                    "WinMe", "3D-панель Millennium · Одиночное меню · WinMe",
                    "Win98", "3D-панель быстрого запуска · Меню Win98 · Флаг 2K",
                    "Win95", "Первая 3D-панель без быстрого запуска · Win95 Облака"
                ),
                WpHeaderFmt = "1. Встроенная коллекция штатных обоев 2K / 4K ({0} шт. · Предпросмотр)",
                WpDesc = "Оригинальные обои из Windows 95 / 98 / Me / 2000 / Server 2003 / XP / Longhorn / Vista / Win7 / Win8.1 / Win10 / Win11:",
                BtnApplyWp = "Применить обои",
                BtnOpenWpDir = "Открыть папку",
                DwmHeaderFull = "2. Глобальный эффект стекла Aero Glass (Прямой переключатель DWMBlurGlass)",
                DwmHeaderNoWp = "Глобальный эффект стекла Aero Glass (Прямой переключатель · Лёгкая версия без обоев)",
                DwmStateChecking = "Состояние: Проверка...",
                DwmStateOn = "Состояние: Эффект стекла Aero Glass ВКЛЮЧЁН",
                DwmStateOff = "Состояние: Эффект стекла Aero Glass ВЫКЛЮЧЕН",
                DwmDesc = "Встроен стабильный профиль Vista Aero (автоадаптация рамок Win10 / Win11 и автозагрузка символов DWM при первом включении).",
                BtnEnableGlass = "Включить Aero Glass",
                BtnDisableGlass = "Выключить Aero",
                BtnOpenDwmGui = "Расширенные настройки",
                Sec1Title = "2. Автозапуск и язык локализации",
                LblAutoStart = "Автозапуск:",
                ChkAutoRb = "Панель RetroBar",
                ChkAutoOs = "Меню Open-Shell",
                ChkAutoDwm = "DWMBlurGlass",
                BtnSaveAuto = "Сохранить",
                BtnAutoOffAll = "Отключить всё",
                LblLocalLang = "Язык:",
                LangAutoOptionFmt = "Язык системы ({0})",
                BtnApplyLocalLang = "Применить язык локализации",
                LangStateReadyFmt = "Активен: {0}",
                LangStateFallbackFmt = "Активен: {0} (при отсутствии перевода — английский)",
                LangStatePendingFmt = "Выбран: {0} (нажмите кнопку справа)",
                Sec2Title = "3. Версии плагинов и онлайн-обновление (Официальные репозитории GitHub)",
                BundledOfflineBanner = "Все 3 плагина (RetroBar / Open-Shell / DWMBlurGlass) встроены офлайн и устанавливаются автоматически при смене темы или нажатии «Инициализировать» — скачивание не требуется.",
                ColComponent = "Компонент для обновления",
                ColInstalledVer = "Установлено",
                ColLatestVer = "Версия на GitHub",
                ColStatusNote = "Статус / Репозиторий",
                ChkUpdRb = "RetroBar (Панель задач)",
                ChkUpdOs = "Open-Shell (Меню Пуск)",
                ChkUpdDwm = "DWMBlurGlass (Aero Glass)",
                VerChecking = "Проверка...",
                VerNotInstalled = "Не установлен",
                VerInstalled = "Установлен",
                VerUnchecked = "Не проверено",
                VerQueryFailed = "Ошибка",
                VerNetTimeout = "Тайм-аут сети",
                VerNoReleaseInfo = "Нет данных о релизе",
                NoteNotInstalled = "Встроено офлайн — автоустановка при смене темы или инициализации (без загрузки)",
                NoteNewVersion = "Доступна новая версия! Отмечено",
                NoteUpToDate = "Актуальная версия (можно переустановить)",
                BtnCheckUpdates = "Проверить обновления",
                BtnRunUpdates = "Обновить выбранные",
                Sec3Title = "1. Проверка среды и развёртывание в один клик на новом ПК (Win10 / Win11)",
                BadgeDn10Title = "Среда .NET 10 Desktop",
                BadgeDn9Title = "Среда .NET 9 Desktop",
                BadgeCoreTitle = "Базовые плагины",
                BadgeSymTitle = "Символы ядра DWM",
                EnvReadyVerFmt = "Готово v{0}",
                EnvCoreReady = "Развёрнуто",
                EnvCorePending = "Требует иниц.",
                EnvSymReady = "Сборка совпала",
                EnvSymPending = "Нужна загрузка",
                ChkSysOpt = "Автоматически включать прозрачность Windows и адаптировать рамки и меню для Win10 / Win11",
                OsArchDesc = "Встроен прямой загрузчик с CDN Microsoft (без Store и winget; автоматически подбирает символы DWM под текущую сборку ОС).",
                BtnSyncSym = "Загрузить символы",
                BtnSyncSymTip = "Скачать символы ядра DWM для текущей сборки Windows после обновления системы",
                BtnDeployLocal = "Инициализировать среду ПК",
                BtnDeployLatest = "Развернуть новейшую среду",
                StatusReady = "Готово: выберите любую классическую тему или функцию для мгновенного применения.",
                StatusAppliedPresetFmt = "Применено: {0} ({1} · Масштаб {2}% · {3})",
                StatusSavedTaskbarFmt = "Настройки панели сохранены: {0} · Масштаб {1}% (нажмите на тему для запуска)",
                StatusRestoredNativeFullFmt = "Классическая панель и меню закрыты, восстановлен родной рабочий стол и обои ({0})",
                StatusRestoredNativeNoWpFmt = "Классическая панель и меню закрыты, восстановлен родной рабочий стол ({0})",
                StatusAppliedWpFmt = "Обои применены: {0} ({1})",
                StatusSwitchingToFmt = "Переключение на {0} ...",
                StatusBootstrapInit = "Запрос прав администратора и инициализация рабочей среды...",
                StatusBootstrapCancelled = "Инициализация среды отменена.",
                StatusBootstrapDoneFmt = "Рабочая среда компьютера инициализирована! ({0})",
                StatusDwmTurningOff = "Отключение глобального Aero Glass...",
                StatusDwmTurningOn = "Включение глобального Aero Glass...",
                StatusDwmFirstSymOn = "Первый запуск: загрузка символов DWM и включение Aero Glass...",
                StatusDwmToggledOnFmt = "Глобальный эффект Aero Glass включён ({0})",
                StatusDwmToggledOffFmt = "Глобальный эффект Aero Glass выключен ({0})",
                StatusAdminCancelled = "Операция отменена (права администратора не предоставлены).",
                StatusDn9Installing = "Загрузка и установка .NET 9 Desktop Runtime...",
                StatusDn9OpenedGui = ".NET 9 установлен, открыты расширенные настройки DWMBlurGlass.",
                StatusDn9Failed = "Установка .NET 9 Desktop Runtime не завершена.",
                StatusOpenedDwmGui = "Открыты расширенные настройки DWMBlurGlass.",
                StatusAutoSavedFmt = "Настройки автозапуска сохранены ({0})",
                StatusAutoSavedPartial = "Автозапуск пользователя сохранён (нет прав админа для задачи DWM).",
                StatusAppliedLangFmt = "Язык локализации применён к интерфейсу и плагинам: {0} ({1})",
                StatusAppliedLangFallbackFmt = "Язык применён: {0} (плагины без перевода переключены на английский · {1})",
                StatusCheckingGitHub = "Подключение к GitHub для проверки свежих версий плагинов...",
                StatusCheckDoneFmt = "Проверка завершена ({0}). Отметьте компоненты для обновления.",
                StatusDownloadingUpdates = "Загрузка выбранных обновлений с GitHub, подождите...",
                StatusDownloadingPluginFmt = "Загрузка {0} ({1}) ...",
                StatusDownloadFailedFmt = "Ошибка загрузки обновления: {0}",
                StatusApplyingAdminUpdates = "Загрузка завершена. Применение обновлений и локализации с правами админа...",
                StatusUpdatesDoneFmt = "Выбранные плагины успешно обновлены! ({0})",
                StatusSyncingSymbols = "Загрузка символов ядра DWM с сервера Microsoft...",
                StatusSyncCancelled = "Загрузка символов отменена.",
                StatusSyncDoneFmt = "Символы ядра DWM для вашей системы готовы! ({0})",
                StatusSyncFailed = "Не удалось загрузить символы. Проверьте подключение к Интернету.",
                StatusDeployLocalInit = "Инициализация среды (установка компонентов, .NET и символов DWM)...",
                StatusDeployStep1 = "Шаг 1/2: Установка .NET 9 и 10 и загрузка символов DWM...",
                StatusDeployCancelled = "Развёртывание среды отменено.",
                StatusDeployStep2 = "Шаг 2/2: Проверка и загрузка свежих версий плагинов с GitHub...",
                ProgDownloadMbPctFmt = "{0}: {1:0.0} / {2:0.0} МБ ({3}%)...",
                ProgDownloadMbFmt = "{0}: Загружено {1:0.0} МБ...",
                ProgMatchingPdbFmt = "Загрузка символа ядра DWM ({0})",
                ProgDownloadingDotNetFmt = "Загрузка .NET {0} Desktop Runtime с серверов Microsoft",
                ProgInstallingDotNetFmt = "Тихая установка .NET {0} Desktop Runtime, подождите...",
                ProgWingetDotNetFmt = "Установка .NET {0} Desktop Runtime через winget...",
                ProgExtractingCore = "Проверка и распаковка встроенных компонентов...",
                ProgInstallingOpenShell = "[1/4] Тихая установка меню Пуск Open-Shell...",
                ProgApplyingLocalLang = "[1/4] Настройка языковых пакетов локализации и совместимости...",
                ProgCheckingDn10 = "[2/4] Проверка и установка .NET 10 Desktop Runtime...",
                ProgCheckingDn9 = "[3/4] Проверка и установка .NET 9 Desktop Runtime...",
                ProgMatchingDwmSym = "[4/4] Подбор и загрузка символов DWM для текущей сборки Windows...",
                ProgBootstrapAllDone = "Инициализация системной среды полностью завершена!",
                ProgStartingDwmEngine = "Запуск движка Aero Glass (DWMBlurGlass)...",
                DlgBootstrapTitle = "Автоматическая настройка среды",
                DlgBootstrapBodyFmt = "На этом ПК ещё не инициализирована рабочая среда (отсутствует Open-Shell или .NET 10 Desktop Runtime).\n\nРазвернуть всё автоматически сейчас и применить «{0}»?\n(Ход загрузки отобразится внизу; автозапуск по умолчанию остаётся выключенным.)",
                DlgNeedDn9Title = "Требуется .NET 9 Desktop Runtime",
                DlgNeedDn9Body = "Для открытия расширенного окна настроек DWMBlurGlass требуется .NET 9 Desktop Runtime (для обычного включения Aero Glass он не нужен).\n\nСкачать и установить .NET 9 автоматически?",
                DlgTipTitle = "Уведомление",
                DlgSelectPluginBody = "Пожалуйста, отметьте хотя бы один плагин для обновления!",
                DlgDeployLatestTitle = "Развёртывание новейшей среды",
                DlgDeployLatestBody = "Будет выполнено полное обновление системной среды:\n\n1. Установка/обновление .NET 9 и .NET 10 Desktop Runtime напрямую с CDN Microsoft;\n2. Подбор и загрузка символов ядра DWM и параметров совместимости Win10/11;\n3. Загрузка свежих версий RetroBar, Open-Shell и DWMBlurGlass с GitHub с применением локализации.\n\nНачать сейчас?",
                Tab4Header = "  О проекте и Обновление  ",
                AboutProjSecTitle = "1. Официальная страница GitHub Releases и автообновление программы",
                AboutProjDesc = "Портативный центр классических тем Windows в одном файле: 15 тем от Win95 до Win8.1 и автоопределение 10 языков.",
                AboutEditionFull = "Полная версия (с обоями)",
                AboutEditionLite = "Лёгкая версия (без обоев)",
                AboutMetaFmt = "Автор: KKpoler (@nomooner)   |   Текущая редакция: {0}",
                AboutLblReleases = "Страница релизов:",
                BtnOpenProjRepo = "Репозиторий проекта",
                BtnOpenProjReleases = "Открыть GitHub Releases",
                BtnCheckSelfUpdate = "Проверить обновление",
                BtnRunSelfUpdate = "Автообновление программы",
                AboutSelfStateIdle = "Нажмите «Проверить обновление», чтобы проверить наличие новой версии на GitHub Releases.",
                AboutSelfChecking = "Подключение к GitHub Releases для проверки обновлений...",
                AboutSelfUpToDateFmt = "У вас уже установлена последняя опубликованная версия ({0})!",
                AboutSelfNewVerFmt = "Доступна новая версия {0}! Нажмите кнопку для автозагрузки и перезапуска.",
                AboutSelfCheckErrFmt = "Ошибка проверки обновлений: {0}",
                AboutSelfDownloadingFmt = "Загрузка новой версии программы ({0})...",
                AboutSelfApplying = "Файл проверен. Замена исполняемого файла и перезапуск...",
                AboutPluginsSecTitle = "2. Встроенные открытые плагины — Авторы, лицензии и адреса проектов",
                AboutRbMeta = "Автор: dremin   |   Лицензия: MIT License",
                AboutRbDesc = "Точная реализация классической панели задач Windows 95 / 98 / Me / 2000 / Server 2003 / XP / Longhorn / Vista / 7 / 8.1.",
                AboutOsMeta = "Автор: Open-Shell Team (форк Classic Shell)   |   Лицензия: MIT License",
                AboutOsDesc = "Классическое меню Пуск, двухколоночное меню XP и стеклянное меню Vista / Win7 Aero с языковыми пакетами.",
                AboutDwmMeta = "Автор: Maplespe   |   Лицензия: LGPL-3.0 License",
                AboutDwmDesc = "Глобальный эффект стекла Aero Glass для заголовков окон Windows 10 / 11 и автоподбор символов DWM.",
                BtnVisitRepo = "Открыть GitHub",
                AboutLicenseNote = "Уведомление Open Source: Проект объединяет оригинальные компоненты в соответствии с лицензиями MIT и LGPL-3.0. Благодарим авторов всех используемых проектов.",
                AboutWallpaperNote = "Авторские права на обои: все классические обои в полной версии являются перерисованными и заново отрендеренными HD-изображениями 2K / 4K; права на оригинальные концепции и товарные знаки ОС принадлежат Microsoft Corporation (только для некоммерческого использования).",
                GlassBadgeClickTip = "Нажмите, чтобы включить или выключить Aero Glass",
                LblUnifiedGlass = "Единый Aero Glass (Vista/7/8):",
                GlassPresetOff = "0% Выкл",
                GlassPresetClassic = "65% Классика",
                GlassPresetFull = "100% Прозрачн.",
                StatusAppliedGlassPctFmt = "Применён единый эффект Aero Glass {0}% для панели задач, меню «Пуск» и окон ({1}).",
                BadgeActiveTheme = "Активна",
                BtnRestoreOrigWp = "Вернуть исходные обои",
                StatusRestoredWpOnlyFmt = "Исходные системные обои восстановлены ({0}); панель и меню сохранены.",
                WpCatAll = "Все",
                BtnPrevWp = "◀ Пред.",
                BtnNextWp = "След. ▶",
                WpDoubleClickHint = "Клик — просмотр, двойной клик — сразу установить на рабочий стол",
                BtnAutoFixEnv = "Настроить / Починить в 1 клик",
                BtnManualDotNet = "Скачать .NET вручную",
                DnBadgeClickTip = "Нажмите для получения прямых официальных ссылок .NET",
                DnDlgTitle = "Ручная загрузка .NET Desktop Runtime",
                DnDlgIntro = "Встроенный загрузчик использует 6 параллельных потоков. Если скорость низкая, скопируйте прямую ссылку для браузера или менеджера загрузок:",
                DnDlgCopyUrl = "Копировать URL",
                DnDlgOpenBrowser = "Открыть в браузере",
                DnDlgCopiedFmt = "Прямая ссылка .NET {0} скопирована в буфер обмена.",
                DnDlgOpenPortal = "Открыть официальный сайт Microsoft .NET",
                DnDlgAltTip = "Совет: также можно выполнить 'winget install Microsoft.DotNet.DesktopRuntime.10' и нажать «Проверить снова».",
                DnDlgRecheck = "Проверить снова",
                BtnUpgradeToFmt = "Обновить до {0}"
            };

            // ==================== 10. pt-BR (Português) ====================
            _dict["pt-BR"] = new UiText
            {
                Code = "pt-BR",
                FontFamily = "Segoe UI, Microsoft YaHei UI",
                AppTitle = "Central de Temas Clássicos do Windows",
                AuthorCredit = "Autor: KKpoler",
                StartupErrPrefix = "Erro ao iniciar:\n",
                MissingPayloadErr = "Pacote de recursos interno ausente (RetroPayload.zip).",
                GlassBadgeChecking = "Verificando Aero",
                GlassBadgeOn = "Aero Glass: ATIVO",
                GlassBadgeOff = "Aero Glass: INATIVO",
                Tab1Header = "  Temas Clássicos do Windows  ",
                Tab2HeaderFull = "  Papéis de Parede e Aero Glass  ",
                Tab2HeaderNoWp = "  Efeito Aero Glass  ",
                Tab3Header = "Ambiente · Idioma Local · Atualizações",
                LblTaskbarStyle = "Estilo:",
                StyleIconOnly = "Apenas ícones (sem texto)",
                StyleCompactText = "Compacto com texto",
                StyleClassicText = "Clássico largo",
                StyleShortIconOnly = "Apenas ícones",
                StyleShortCompact = "Compacto",
                StyleShortClassic = "Clássico",
                LblScale = "Escala:",
                ScaleAuto = "Automática",
                Scale100 = "100% (1080p)",
                Scale120 = "120% (2K padrão)",
                Scale125 = "125% (Médio)",
                Scale150 = "150% (4K recom.)",
                ChkMultiMon = "Multimonitor",
                ChkMultiMonTip = "Exibir a barra de tarefas clássica em todos os monitores conectados",
                BtnRestoreNative = "Área de trabalho nativa",
                BtnRestoreNativeTip = "Fechar a barra clássica e o menu Iniciar para restaurar o desktop nativo do Windows",
                ThemeNames = BuildMap(
                    "Vista", "Windows Vista Aero",
                    "Win7", "Windows 7 Aero",
                    "VistaBasic", "Windows Vista Basic",
                    "Longhorn", "Windows Longhorn 4074 (Dev)",
                    "Win81", "Windows 8.1 Metro Clássico",
                    "WinXP", "Windows XP Azul Luna",
                    "WinXPOlive", "Windows XP Verde-Oliva",
                    "WinXPSilver", "Windows XP Prata Metálico",
                    "WinXPRoyale", "Windows XP Royale (Media Center)",
                    "WinXPZune", "Windows XP Zune / Noir",
                    "Win2003", "Windows Server 2003 (Prata)",
                    "Win2000", "Windows 2000 Professional",
                    "WinMe", "Windows Me (Millennium)",
                    "Win98", "Windows 98 Clássico",
                    "Win95", "Windows 95 Original"
                ),
                ThemeSubtitles = BuildMap(
                    "Vista", "Orbe de vidro obsidiana · Menu Aero · Aurora 2K",
                    "Win7", "Vidro azul-gelo · Relógio 2 linhas e Peek · Harmony",
                    "VistaBasic", "Barra opaca brilhante · Menu Basic · Vista padrão",
                    "Longhorn", "Vidro fosco ardósia · Menu Midnight · Field 2K",
                    "Win81", "Barra plana translúcida · Menu Win8 · Harmony 8.1",
                    "WinXP", "Botão Iniciar verde · Menu Luna azul · Bliss 2K",
                    "WinXPOlive", "Barra verde-oliva oficial · Menu oliva · Autumn 2K",
                    "WinXPSilver", "Barra Luna prateada · Menu prata · Ascent 2K",
                    "WinXPRoyale", "Azul Royale brilhante · Botão cristal · Energy Bliss",
                    "WinXPZune", "Barra preta obsidiana + botão laranja · Vortec 2K",
                    "Win2003", "Botão titânio escovado e barra prata · Server Silver",
                    "Win2000", "Barra 3D cinza sóbria · Menu clássico · Win2000",
                    "WinMe", "Barra 3D Millennium · Menu coluna única · WinMe",
                    "Win98", "Barra Inicialização Rápida 3D · Menu clássico · Win98",
                    "Win95", "Barra 3D original sem Inic. Rápida · Win95 Nuvens"
                ),
                WpHeaderFmt = "1. Biblioteca integrada com {0} papéis de parede 2K / 4K originais (Prévia ao vivo)",
                WpDesc = "Inclui papéis de parede originais do Windows 95 / 98 / Me / 2000 / Server 2003 / XP / Longhorn / Vista / Win7 / Win8.1 / Win10 / Win11:",
                BtnApplyWp = "Aplicar papel",
                BtnOpenWpDir = "Abrir pasta",
                DwmHeaderFull = "2. Efeito Aero Glass global nas janelas (Chave direta DWMBlurGlass)",
                DwmHeaderNoWp = "Efeito Aero Glass global nas janelas (Chave direta · Versão leve mantém papel atual)",
                DwmStateChecking = "Status atual: Verificando...",
                DwmStateOn = "Status atual: Aero Glass nas janelas ATIVADO",
                DwmStateOff = "Status atual: Aero Glass nas janelas DESATIVADO",
                DwmDesc = "Perfil estável Vista Aero pré-ajustado (adapta bordas no Win10 / Win11 e baixa símbolos DWM automaticamente na primeira ativação).",
                BtnEnableGlass = "Ativar Aero Glass",
                BtnDisableGlass = "Desativar Aero",
                BtnOpenDwmGui = "Ajustes avançados",
                Sec1Title = "2. Inicialização automática e idioma local",
                LblAutoStart = "Iniciar c/ PC:",
                ChkAutoRb = "Barra RetroBar",
                ChkAutoOs = "Menu Open-Shell",
                ChkAutoDwm = "DWMBlurGlass",
                BtnSaveAuto = "Salvar",
                BtnAutoOffAll = "Desativar tudo",
                LblLocalLang = "Idioma local:",
                LangAutoOptionFmt = "Idioma do sistema ({0})",
                BtnApplyLocalLang = "Aplicar idioma local",
                LangStateReadyFmt = "Sincronizado: {0}",
                LangStateFallbackFmt = "Sincronizado: {0} (inglês padrão onde não suportado)",
                LangStatePendingFmt = "Alvo: {0} (clique no botão para aplicar)",
                Sec2Title = "3. Versões dos plugins e atualização online (GitHub oficial)",
                BundledOfflineBanner = "Os 3 plugins (RetroBar / Open-Shell / DWMBlurGlass) já vêm integrados offline e são instalados automaticamente ao trocar de tema ou clicar em 'Inicializar' — sem precisar baixar.",
                ColComponent = "Componente para atualizar",
                ColInstalledVer = "Versão instalada",
                ColLatestVer = "Última no GitHub",
                ColStatusNote = "Status / Repositório",
                ChkUpdRb = "RetroBar (Barra clássica)",
                ChkUpdOs = "Open-Shell (Menu Iniciar)",
                ChkUpdDwm = "DWMBlurGlass (Aero Glass)",
                VerChecking = "Verificando...",
                VerNotInstalled = "Não instalado",
                VerInstalled = "Instalado",
                VerUnchecked = "Não verificado",
                VerQueryFailed = "Falha",
                VerNetTimeout = "Tempo esgotado",
                VerNoReleaseInfo = "Sem dados de versão",
                NoteNotInstalled = "Integrado offline — instalação automática ao trocar de tema (sem download)",
                NoteNewVersion = "Nova versão disponível! Pré-selecionada",
                NoteUpToDate = "Atualizado (pode marcar para reinstalar)",
                BtnCheckUpdates = "Verificar atualizações",
                BtnRunUpdates = "Atualizar selecionados",
                Sec3Title = "1. Detecção do ambiente e implantação em um clique para Win10 / Win11",
                BadgeDn10Title = "Runtime .NET 10 Desktop",
                BadgeDn9Title = "Runtime .NET 9 Desktop",
                BadgeCoreTitle = "Plugins principais",
                BadgeSymTitle = "Símbolos DWM do SO",
                EnvReadyVerFmt = "Pronto v{0}",
                EnvCoreReady = "Implantado",
                EnvCorePending = "Pendente",
                EnvSymReady = "SO sincronizado",
                EnvSymPending = "Sincronizar",
                ChkSysOpt = "Ativar transparência do Windows e adaptar bordas e menu para Win10 / Win11",
                OsArchDesc = "Baixador direto da CDN oficial da Microsoft integrado (sem Store ou winget; baixa automaticamente os símbolos DWM exatos do sistema).",
                BtnSyncSym = "Sincronizar símbolos",
                BtnSyncSymTip = "Baixar símbolos DWM para a compilação atual do Windows após uma atualização do sistema",
                BtnDeployLocal = "Inicializar ambiente local",
                BtnDeployLatest = "Implantar ambiente mais recente",
                StatusReady = "Pronto: Selecione qualquer tema clássico ou recurso para aplicar imediatamente.",
                StatusAppliedPresetFmt = "Aplicado: {0} ({1} · Escala {2}% · {3})",
                StatusSavedTaskbarFmt = "Ajustes da barra salvos: {0} · Escala {1}% (clique em um tema para iniciar)",
                StatusRestoredNativeFullFmt = "Barra e menu clássicos fechados; desktop e papel nativos restaurados ({0})",
                StatusRestoredNativeNoWpFmt = "Barra e menu clássicos fechados; desktop nativo restaurado ({0})",
                StatusAppliedWpFmt = "Papel de parede aplicado: {0} ({1})",
                StatusSwitchingToFmt = "Alternando para {0} ...",
                StatusBootstrapInit = "Solicitando permissão de administrador e inicializando ambiente...",
                StatusBootstrapCancelled = "Inicialização cancelada.",
                StatusBootstrapDoneFmt = "Ambiente local inicializado com sucesso! ({0})",
                StatusDwmTurningOff = "Desativando Aero Glass global...",
                StatusDwmTurningOn = "Ativando Aero Glass global...",
                StatusDwmFirstSymOn = "Primeiro uso: Baixando símbolos DWM do sistema e ativando Aero Glass...",
                StatusDwmToggledOnFmt = "Aero Glass global ativado ({0})",
                StatusDwmToggledOffFmt = "Aero Glass global desativado ({0})",
                StatusAdminCancelled = "Operação cancelada (permissão de administrador negada).",
                StatusDn9Installing = "Baixando e instalando o .NET 9 Desktop Runtime...",
                StatusDn9OpenedGui = ".NET 9 instalado e ajustes avançados do DWMBlurGlass abertos.",
                StatusDn9Failed = "A instalação do .NET 9 Desktop Runtime não foi concluída.",
                StatusOpenedDwmGui = "Ajustes avançados do DWMBlurGlass abertos.",
                StatusAutoSavedFmt = "Configurações de inicialização salvas ({0})",
                StatusAutoSavedPartial = "Inicialização do usuário salva (permissão admin negada para tarefa DWM).",
                StatusAppliedLangFmt = "Idioma local aplicado à interface e aos plugins: {0} ({1})",
                StatusAppliedLangFallbackFmt = "Idioma aplicado: {0} (inglês definido nos plugins sem tradução · {1})",
                StatusCheckingGitHub = "Conectando ao GitHub para verificar as versões mais recentes...",
                StatusCheckDoneFmt = "Verificação concluída ({0}). Marque os itens que deseja atualizar.",
                StatusDownloadingUpdates = "Baixando atualizações selecionadas do GitHub, aguarde...",
                StatusDownloadingPluginFmt = "Baixando {0} ({1}) ...",
                StatusDownloadFailedFmt = "Falha no download: {0}",
                StatusApplyingAdminUpdates = "Download concluído. Aplicando atualizações e idioma com permissão admin...",
                StatusUpdatesDoneFmt = "Plugins selecionados atualizados com sucesso! ({0})",
                StatusSyncingSymbols = "Baixando símbolos DWM do servidor oficial da Microsoft...",
                StatusSyncCancelled = "Sincronização de símbolos cancelada.",
                StatusSyncDoneFmt = "Símbolos DWM do sistema prontos! ({0})",
                StatusSyncFailed = "Download de símbolos incompleto. Verifique sua conexão com a Internet.",
                StatusDeployLocalInit = "Inicializando ambiente local (plugins internos, .NET e símbolos DWM)...",
                StatusDeployStep1 = "Etapa 1/2: Implantando .NET 9 e 10 e sincronizando símbolos DWM...",
                StatusDeployCancelled = "Implantação cancelada.",
                StatusDeployStep2 = "Etapa 2/2: Buscando as versões mais recentes dos plugins no GitHub...",
                ProgDownloadMbPctFmt = "{0}: {1:0.0} / {2:0.0} MB ({3}%)...",
                ProgDownloadMbFmt = "{0}: {1:0.0} MB baixados...",
                ProgMatchingPdbFmt = "Baixando símbolo DWM do sistema ({0})",
                ProgDownloadingDotNetFmt = "Baixando .NET {0} Desktop Runtime da CDN da Microsoft",
                ProgInstallingDotNetFmt = "Instalando silenciosamente o .NET {0} Desktop Runtime...",
                ProgWingetDotNetFmt = "Instalando .NET {0} Desktop Runtime via winget...",
                ProgExtractingCore = "Verificando e extraindo componentes principais...",
                ProgInstallingOpenShell = "[1/4] Instalando silenciosamente o menu Open-Shell...",
                ProgApplyingLocalLang = "[1/4] Configurando pacotes de idioma local e compatibilidade...",
                ProgCheckingDn10 = "[2/4] Verificando e instalando .NET 10 Desktop Runtime...",
                ProgCheckingDn9 = "[3/4] Verificando e instalando .NET 9 Desktop Runtime...",
                ProgMatchingDwmSym = "[4/4] Sincronizando símbolos DWM para esta versão do Windows...",
                ProgBootstrapAllDone = "Inicialização do ambiente do sistema concluída!",
                ProgStartingDwmEngine = "Iniciando mecanismo global Aero Glass DWM...",
                DlgBootstrapTitle = "Inicialização Automática do Ambiente",
                DlgBootstrapBodyFmt = "Este PC ainda não inicializou o ambiente necessário (Open-Shell ou .NET 10 Desktop Runtime ausente).\n\nDeseja implantar automaticamente agora e aplicar \"{0}\"?\n(O progresso aparecerá na barra inferior; a inicialização automática permanece desativada por padrão.)",
                DlgNeedDn9Title = ".NET 9 Desktop Runtime Necessário",
                DlgNeedDn9Body = "Abrir a interface avançada do DWMBlurGlass requer o .NET 9 Desktop Runtime (não é necessário para ativar/desativar o Aero Glass diretamente).\n\nBaixar e instalar o .NET 9 automaticamente agora?",
                DlgTipTitle = "Aviso",
                DlgSelectPluginBody = "Selecione pelo menos um plugin para atualizar!",
                DlgDeployLatestTitle = "Implantar Ambiente Completo Mais Recente",
                DlgDeployLatestBody = "Isso executará a implantação completa atualizada:\n\n1. Instalar/atualizar .NET 9 e .NET 10 Desktop Runtime diretamente da Microsoft;\n2. Baixar símbolos DWM exatos para este Windows e ajustes Win10/11;\n3. Atualizar RetroBar, Open-Shell e DWMBlurGlass pelo GitHub e aplicar o idioma local.\n\nIniciar agora?",
                Tab4Header = "  Sobre e Atualização  ",
                AboutProjSecTitle = "1. Página Oficial GitHub Releases e Atualização Automática",
                AboutProjDesc = "Central portátil em arquivo único que restaura 15 temas clássicos do Windows (Win95 ao Win8.1) com detecção automática em 10 idiomas.",
                AboutEditionFull = "Edição Completa (com papéis)",
                AboutEditionLite = "Edição Leve (sem papéis)",
                AboutMetaFmt = "Autor: KKpoler (@nomooner)   |   Edição atual: {0}",
                AboutLblReleases = "GitHub Releases:",
                BtnOpenProjRepo = "Repositório do Projeto",
                BtnOpenProjReleases = "Abrir GitHub Releases",
                BtnCheckSelfUpdate = "Verificar atualização",
                BtnRunSelfUpdate = "Baixar e atualizar agora",
                AboutSelfStateIdle = "Clique em \"Verificar atualização\" para consultar novas versões no GitHub Releases.",
                AboutSelfChecking = "Conectando ao GitHub Releases para verificar atualizações...",
                AboutSelfUpToDateFmt = "Você já está usando a versão mais recente publicada ({0})!",
                AboutSelfNewVerFmt = "Nova versão {0} disponível! Clique no botão para baixar, substituir e reiniciar.",
                AboutSelfCheckErrFmt = "Falha ao verificar atualização: {0}",
                AboutSelfDownloadingFmt = "Baixando nova versão do programa ({0})...",
                AboutSelfApplying = "Download verificado. Substituindo executável e reiniciando...",
                AboutPluginsSecTitle = "2. Plugins Open Source Integrados — Créditos, Licenças e Repositórios",
                AboutRbMeta = "Autor: dremin   |   Licença: MIT License",
                AboutRbDesc = "Mecanismo fiel da barra de tarefas clássica do Windows 95 / 98 / Me / 2000 / Server 2003 / XP / Longhorn / Vista / 7 / 8.1.",
                AboutOsMeta = "Autor: Open-Shell Team (derivado do Classic Shell)   |   Licença: MIT License",
                AboutOsDesc = "Menu Iniciar clássico, Windows XP de duas colunas e Vista / Win7 Aero Glass com pacotes de idiomas.",
                AboutDwmMeta = "Autor: Maplespe   |   Licença: LGPL-3.0 License",
                AboutDwmDesc = "Efeito Aero Glass global DWM nas barras de título do Windows 10 / 11, reflexos e símbolos automáticos.",
                BtnVisitRepo = "Abrir GitHub",
                AboutLicenseNote = "Aviso Open Source: Este projeto integra os binários originais em conformidade com suas licenças MIT e LGPL-3.0. Agradecimento especial aos desenvolvedores originais.",
                AboutWallpaperNote = "Direitos autorais dos papéis de parede: Todos os papéis de parede da Edição Completa são imagens HD 2K / 4K redesenhadas e re-renderizadas para telas modernas; os designs originais e marcas pertencem à Microsoft Corporation (apenas uso não comercial).",
                GlassBadgeClickTip = "Clique para ligar/desligar o efeito Aero Glass",
                LblUnifiedGlass = "Aero Glass unificado (Vista/7/8):",
                GlassPresetOff = "0% Desl.",
                GlassPresetClassic = "65% Clássico",
                GlassPresetFull = "100% Cristal",
                StatusAppliedGlassPctFmt = "Aero Glass unificado de {0}% aplicado à barra de tarefas, menu Iniciar e janelas ({1}).",
                BadgeActiveTheme = "Em uso",
                BtnRestoreOrigWp = "Restaurar papel original",
                StatusRestoredWpOnlyFmt = "Papel de parede original restaurado ({0}); barra e menu mantidos.",
                WpCatAll = "Todos",
                BtnPrevWp = "◀ Anterior",
                BtnNextWp = "Próximo ▶",
                WpDoubleClickHint = "Clique para visualizar, clique duplo para aplicar imediatamente",
                BtnAutoFixEnv = "Configurar / Reparar em 1 clique",
                BtnManualDotNet = "Baixar .NET manual",
                DnBadgeClickTip = "Clique para ver os links diretos oficiais do .NET",
                DnDlgTitle = "Download manual do .NET Desktop Runtime",
                DnDlgIntro = "O downloader integrado usa 6 conexões paralelas. Se estiver lento na sua região, copie o link direto abaixo para usar navegador ou IDM:",
                DnDlgCopyUrl = "Copiar link",
                DnDlgOpenBrowser = "Abrir no navegador",
                DnDlgCopiedFmt = "Link direto do .NET {0} copiado para a área de transferência.",
                DnDlgOpenPortal = "Abrir página oficial Microsoft .NET",
                DnDlgAltTip = "Dica: Você também pode executar 'winget install Microsoft.DotNet.DesktopRuntime.10' e clicar em Reverificar.",
                DnDlgRecheck = "Reverificar",
                BtnUpgradeToFmt = "Atualizar para {0}"
            };
        }
    }
}
