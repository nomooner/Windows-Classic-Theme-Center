param(
    [switch]$ForceRelease,
    [switch]$DryRun
)

$ErrorActionPreference = "Stop"
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12

$ProjectRoot = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
$PayloadDir  = Join-Path $ProjectRoot "payload"
$StateFile   = Join-Path $ProjectRoot "upstream-versions.json"
$ProgramCs   = Join-Path $ProjectRoot "Program.cs"
$DistDir     = Join-Path $ProjectRoot "dist"
New-Item -ItemType Directory -Force -Path $DistDir | Out-Null

$Headers = @{ "User-Agent" = "WindowsClassicThemeCenter-AutoSync" }
if ($env:GITHUB_TOKEN) {
    $Headers["Authorization"] = "Bearer $($env:GITHUB_TOKEN)"
}

function Get-UpstreamRelease {
    param([string]$Repo, [string]$AssetRegex, [bool]$AllowPrerelease)
    $uri = if ($AllowPrerelease) {
        "https://api.github.com/repos/$Repo/releases?per_page=5"
    } else {
        "https://api.github.com/repos/$Repo/releases/latest"
    }
    $resp = Invoke-RestMethod -Uri $uri -Headers $Headers -TimeoutSec 30
    $rel = if ($AllowPrerelease) { $resp | Select-Object -First 1 } else { $resp }
    if (-not $rel) { throw "No release returned for $Repo" }
    $asset = $rel.assets | Where-Object { $_.name -match $AssetRegex } | Select-Object -First 1
    if (-not $asset) { throw "No matching asset ($AssetRegex) in $Repo $($rel.tag_name)" }
    return [PSCustomObject]@{
        Tag  = [string]$rel.tag_name
        Name = [string]$asset.name
        Url  = [string]$asset.browser_download_url
    }
}

function Merge-IniPreservingTunedValues {
    param([string]$TunedIniPath, [string]$UpstreamIniPath)
    if (-not (Test-Path $UpstreamIniPath) -or -not (Test-Path $TunedIniPath)) { return }
    $tunedLines = [System.Collections.Generic.List[string]](Get-Content -Path $TunedIniPath -Encoding UTF8)
    $existingKeys = New-Object 'System.Collections.Generic.HashSet[string]' ([System.StringComparer]::OrdinalIgnoreCase)
    foreach ($line in $tunedLines) {
        if ($line -match '^\s*([A-Za-z0-9_]+)\s*=') {
            [void]$existingKeys.Add($Matches[1])
        }
    }
    $added = $false
    foreach ($uLine in (Get-Content -Path $UpstreamIniPath -Encoding UTF8)) {
        if ($uLine -match '^\s*([A-Za-z0-9_]+)\s*=' -and -not $existingKeys.Contains($Matches[1])) {
            $tunedLines.Add($uLine)
            [void]$existingKeys.Add($Matches[1])
            $added = $true
        }
    }
    if ($added) {
        [System.IO.File]::WriteAllLines($TunedIniPath, $tunedLines, (New-Object System.Text.UTF8Encoding($false)))
    }
}

$state = Get-Content -Path $StateFile -Raw -Encoding UTF8 | ConvertFrom-Json

Write-Host "Checking upstream plugin releases on GitHub..."
$rbRel  = Get-UpstreamRelease -Repo "dremin/RetroBar" -AssetRegex 'RetroBar\.Portable\.zip$' -AllowPrerelease $false
$osRel  = Get-UpstreamRelease -Repo "Open-Shell/Open-Shell-Menu" -AssetRegex '^OpenShellSetup.*\.exe$' -AllowPrerelease $false
$dwmRel = Get-UpstreamRelease -Repo "Maplespe/DWMBlurGlass" -AssetRegex 'x64\.zip$' -AllowPrerelease $true

Write-Host "Current -> Latest:"
Write-Host "  RetroBar     : $($state.retroBarTag) -> $($rbRel.Tag)"
Write-Host "  Open-Shell   : $($state.openShellTag) -> $($osRel.Tag)"
Write-Host "  DWMBlurGlass : $($state.dwmBlurGlassTag) -> $($dwmRel.Tag)"

$updatedItems = New-Object 'System.Collections.Generic.List[string]'
$tmpWork = Join-Path $env:TEMP ("rtc_sync_" + [guid]::NewGuid().ToString("N"))
New-Item -ItemType Directory -Force -Path $tmpWork | Out-Null

try {
    # 1. Adapt RetroBar update (update App binaries; add new upstream Data files without clobbering tuned 1:1 custom themes/PNGs)
    if ($rbRel.Tag -ne $state.retroBarTag) {
        Write-Host "Adapting new RetroBar release $($rbRel.Tag)..."
        if (-not $DryRun) {
            $rbZip = Join-Path $tmpWork $rbRel.Name
            Invoke-WebRequest -Uri $rbRel.Url -OutFile $rbZip -UseBasicParsing -TimeoutSec 180
            $rbExt = Join-Path $tmpWork "rb"
            Expand-Archive -Path $rbZip -DestinationPath $rbExt -Force
            $src64 = Join-Path $rbExt "64-bit"
            if (-not (Test-Path $src64)) { $src64 = $rbExt }

            $appDst = Join-Path $PayloadDir "RetroBar\App"
            New-Item -ItemType Directory -Force -Path $appDst | Out-Null
            foreach ($f in (Get-ChildItem -Path $src64 -File)) {
                Copy-Item -Path $f.FullName -Destination (Join-Path $appDst $f.Name) -Force
            }
            # Explicit allowlist of our custom-authored 1:1 themes and HD Start button resources.
            # Upstream official base themes (System.xaml, Windows Vista Aero.xaml, Windows XP Blue.xaml, etc.)
            # are ALWAYS updated from new upstream RetroBar releases so new RetroBar.exe never crashes on missing keys!
            $protectedCustomFiles = New-Object 'System.Collections.Generic.HashSet[string]' ([System.StringComparer]::OrdinalIgnoreCase)
            foreach ($pf in @(
                "Windows Server 2003 Silver.xaml",
                "Windows 8 Metro.xaml",
                "Windows 95.xaml",
                "Windows Vista Aero - Hidden Labels.xaml",
                "Windows 7 Aero - Hidden Labels.xaml",
                "Windows 7 Aero - Hidden Labels Small Spacing.xaml",
                "Windows 7 Aero - Shown Labels.xaml",
                "Windows 7 Aero - Shown Labels Small Icons.xaml",
                "Windows 7 Aero - Shown Labels Small Spacing.xaml",
                "start2003silverbutton.png",
                "win7button.png",
                "win7taskbar.png",
                "win7taskbardark.png",
                "win7showdesktop.png",
                "win7traytoggleicon.png"
            )) { [void]$protectedCustomFiles.Add($pf) }

            # Sync upstream Themes/*.xaml -> BaseThemes/ (keeping upstream base themes up-to-date while protecting custom files)
            $uThemes = Join-Path $src64 "Themes"
            $dBase   = Join-Path $PayloadDir "RetroBar\Data\BaseThemes"
            if (Test-Path $uThemes) {
                New-Item -ItemType Directory -Force -Path $dBase | Out-Null
                foreach ($uf in (Get-ChildItem -Path $uThemes -File)) {
                    if ($protectedCustomFiles.Contains($uf.Name)) { continue }
                    Copy-Item -Path $uf.FullName -Destination (Join-Path $dBase $uf.Name) -Force
                }
            }
            $uRes = Join-Path $src64 "Resources"
            $dRes = Join-Path $PayloadDir "RetroBar\Data\Resources"
            if (Test-Path $uRes) {
                New-Item -ItemType Directory -Force -Path $dRes | Out-Null
                foreach ($uf in (Get-ChildItem -Path $uRes -File)) {
                    if ($protectedCustomFiles.Contains($uf.Name)) { continue }
                    Copy-Item -Path $uf.FullName -Destination (Join-Path $dRes $uf.Name) -Force
                }
            }
        }
        $updatedItems.Add(('RetroBar: `{0}` -> `{1}`' -f $state.retroBarTag, $rbRel.Tag))
        $state.retroBarTag = $rbRel.Tag
    }

    # 2. Adapt Open-Shell update (extract slim x64-only OpenShellSetup64_*.msi while preserving all 9 bundled Languages/*.dll packs)
    if ($osRel.Tag -ne $state.openShellTag) {
        Write-Host "Adapting new Open-Shell release $($osRel.Tag)..."
        if (-not $DryRun) {
            $osDir = Join-Path $PayloadDir "OpenShell"
            New-Item -ItemType Directory -Force -Path $osDir | Out-Null
            $newInstaller = Join-Path $tmpWork $osRel.Name
            Invoke-WebRequest -Uri $osRel.Url -OutFile $newInstaller -UseBasicParsing -TimeoutSec 180
            if ((Get-Item $newInstaller).Length -lt 1MB) { throw "Downloaded Open-Shell installer is too small!" }

            $msiTmp = Join-Path $tmpWork "os_msi"
            New-Item -ItemType Directory -Force -Path $msiTmp | Out-Null
            $proc = Start-Process -FilePath $newInstaller -ArgumentList "extract64" -WorkingDirectory $msiTmp -Wait -PassThru -WindowStyle Hidden
            $extractedMsi = Get-ChildItem -Path $msiTmp -Filter "OpenShellSetup64*.msi" | Select-Object -First 1

            Get-ChildItem -Path $osDir -Filter "OpenShellSetup*.exe" | Remove-Item -Force
            Get-ChildItem -Path $osDir -Filter "OpenShellSetup*.msi" | Remove-Item -Force

            if ($extractedMsi -and $extractedMsi.Length -gt 1MB) {
                Copy-Item -Path $extractedMsi.FullName -Destination (Join-Path $osDir $extractedMsi.Name) -Force
                Write-Host "Extracted slim x64 MSI: $($extractedMsi.Name) ($([math]::Round($extractedMsi.Length/1MB,2)) MB)"
            } else {
                # Fallback to keeping the full bootstrapper EXE if upstream ever changes extract64 behavior
                Copy-Item -Path $newInstaller -Destination (Join-Path $osDir $osRel.Name) -Force
            }
        }
        $updatedItems.Add(('Open-Shell: `{0}` -> `{1}`' -f $state.openShellTag, $osRel.Tag))
        $state.openShellTag = $osRel.Tag
    }

    # 3. Adapt DWMBlurGlass update (update binaries & lang XMLs, preserve tuned Vista_Aero_Stable.ini + ensure es-ES.xml)
    if ($dwmRel.Tag -ne $state.dwmBlurGlassTag) {
        Write-Host "Adapting new DWMBlurGlass release $($dwmRel.Tag)..."
        if (-not $DryRun) {
            $dwmZip = Join-Path $tmpWork $dwmRel.Name
            Invoke-WebRequest -Uri $dwmRel.Url -OutFile $dwmZip -UseBasicParsing -TimeoutSec 180
            $dwmExt = Join-Path $tmpWork "dwm"
            Expand-Archive -Path $dwmZip -DestinationPath $dwmExt -Force
            $srcRel = Join-Path $dwmExt "Release"
            if (-not (Test-Path $srcRel)) { $srcRel = $dwmExt }

            $dwmDst = Join-Path $PayloadDir "DWMBlurGlass"
            $vistaIni = Join-Path $dwmDst "data\Vista_Aero_Stable.ini"
            $cfgIni   = Join-Path $dwmDst "data\config.ini"

            foreach ($f in (Get-ChildItem -Path $srcRel -Recurse -File)) {
                $rel = $f.FullName.Substring($srcRel.Length).TrimStart('\', '/')
                if ($rel -ieq "data\Vista_Aero_Stable.ini") { continue }
                if ($rel -ieq "data\config.ini" -and (Test-Path $cfgIni)) {
                    Merge-IniPreservingTunedValues -TunedIniPath $cfgIni -UpstreamIniPath $f.FullName
                    Merge-IniPreservingTunedValues -TunedIniPath $vistaIni -UpstreamIniPath $f.FullName
                    continue
                }
                $dstFile = Join-Path $dwmDst $rel
                New-Item -ItemType Directory -Force -Path (Split-Path -Parent $dstFile) | Out-Null
                Copy-Item -Path $f.FullName -Destination $dstFile -Force
            }

            $esSrc = Join-Path $dwmDst "data\lang\es.xml"
            $esDst = Join-Path $dwmDst "data\lang\es-ES.xml"
            if (Test-Path $esSrc) {
                Copy-Item -Path $esSrc -Destination $esDst -Force
            }
        }
        $updatedItems.Add(('DWMBlurGlass: `{0}` -> `{1}`' -f $state.dwmBlurGlassTag, $dwmRel.Tag))
        $state.dwmBlurGlassTag = $dwmRel.Tag
    }
} finally {
    Remove-Item -Recurse -Force $tmpWork -ErrorAction SilentlyContinue
}

$hasChanges = ($updatedItems.Count -gt 0) -or $ForceRelease.IsPresent

if (-not $hasChanges) {
    Write-Host "All 3 upstream plugins are already at the latest version. Nothing to release."
    if ($env:GITHUB_OUTPUT) {
        Add-Content -Path $env:GITHUB_OUTPUT -Value "changed=false"
    }
    exit 0
}

# Bump patch version (e.g. 1.0.0 -> 1.0.1) & payload marker generation
$verParts = ($state.appVersion -split '\.')
$major = [int]$verParts[0]
$minor = [int]$verParts[1]
$patch = [int]$verParts[2] + 1
$newAppVer = "$major.$minor.$patch"
$newGen    = [int]$state.payloadGeneration + 1

$state.appVersion = $newAppVer
$state.payloadGeneration = $newGen

if (-not $DryRun) {
    # Update Program.cs CurrentAppReleaseTag and PayloadMarker generation
    $csText = Get-Content -Path $ProgramCs -Raw -Encoding UTF8
    $csText = [regex]::Replace($csText, 'const string CurrentAppReleaseTag = "[^"]+";', "const string CurrentAppReleaseTag = `"$newAppVer`";")
    $csText = [regex]::Replace($csText, 'payload_nowp_v\d+\.txt', "payload_nowp_v$newGen.txt")
    $csText = [regex]::Replace($csText, 'payload_clean_v\d+\.txt', "payload_clean_v$newGen.txt")
    [System.IO.File]::WriteAllText($ProgramCs, $csText, (New-Object System.Text.UTF8Encoding($false)))

    $BuildPs1 = Join-Path $ProjectRoot "build.ps1"
    if (Test-Path $BuildPs1) {
        $bText = Get-Content -Path $BuildPs1 -Raw -Encoding UTF8
        $bText = [regex]::Replace($bText, '\[string\]\$Version\s*=\s*"[^"]+"', "[string]`$Version = `"$newAppVer`"")
        [System.IO.File]::WriteAllText($BuildPs1, $bText, (New-Object System.Text.UTF8Encoding($false)))
    }

    $jsonOut = $state | ConvertTo-Json -Depth 4
    [System.IO.File]::WriteAllText($StateFile, $jsonOut + "`r`n", (New-Object System.Text.UTF8Encoding($false)))
}

if ($updatedItems.Count -eq 0) {
    $updatedItems.Add(('Manual triggered rebuild & release (`RetroBar {0}`, `Open-Shell {1}`, `DWMBlurGlass {2}`)' -f $state.retroBarTag, $state.openShellTag, $state.dwmBlurGlassTag))
}

$bulletList = ($updatedItems | ForEach-Object { "- $_" }) -join "`r`n"
$notes = @"
## Automated Upstream Sync Release v$newAppVer | 插件同步自动更新版 v$newAppVer

### 🔄 Upstream Component Updates | 本次自动同步更新内容
$bulletList

---

### 📦 Download Packages (EXE & MSI) | 安装包下载说明（便携 EXE 与标准 MSI）

- **`WindowsClassicThemeCenter_Full_x64.exe`** — Portable Full Single-File Edition (单文件绿色完整带壁纸版)
- **`WindowsClassicThemeCenter_Lite_NoWallpapers_x64.exe`** — Portable Lite Single-File Edition (单文件绿色无壁纸精简版)
- **`WindowsClassicThemeCenter_Full_x64.msi`** — Standard Windows Installer Full Edition (标准 MSI 安装包 · 完整带壁纸版)
- **`WindowsClassicThemeCenter_Lite_NoWallpapers_x64.msi`** — Standard Windows Installer Lite Edition (标准 MSI 安装包 · 无壁纸精简版)

> Existing users can also click **Check for App Update (检查主程序更新)** in the **About & Updates (关于与自动更新)** tab to upgrade in-place automatically.
"@

$notesPath = Join-Path $DistDir "release_notes.md"
[System.IO.File]::WriteAllText($notesPath, $notes, (New-Object System.Text.UTF8Encoding($false)))

Write-Host "Prepared automated release v$newAppVer (payload generation v$newGen)."
if ($env:GITHUB_OUTPUT) {
    Add-Content -Path $env:GITHUB_OUTPUT -Value "changed=true"
    Add-Content -Path $env:GITHUB_OUTPUT -Value "new_version=$newAppVer"
}
