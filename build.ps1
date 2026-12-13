param(
    [string]$OutDir = [Environment]::GetFolderPath("Desktop"),
    [string]$Version = "1.0.0",
    [switch]$BuildMsi,
    [switch]$AsciiNames
)

$ErrorActionPreference = "Stop"
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12

$ProjectRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$PayloadDir  = Join-Path $ProjectRoot "payload"
$CscPath     = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$WpfDir      = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\WPF"

if (-not (Test-Path $CscPath)) {
    throw ".NET Framework 4.x x64 compiler not found at $CscPath"
}

Add-Type -AssemblyName System.IO.Compression, System.IO.Compression.FileSystem

function New-PayloadZip {
    param([string]$ZipPath, [bool]$IncludeWallpapers)
    if (Test-Path $ZipPath) { Remove-Item -Force $ZipPath }
    $fs = [System.IO.File]::Create($ZipPath)
    $zip = New-Object System.IO.Compression.ZipArchive($fs, [System.IO.Compression.ZipArchiveMode]::Create)
    try {
        $files = Get-ChildItem -Path $PayloadDir -Recurse | Where-Object { -not $_.PSIsContainer }
        foreach ($f in $files) {
            $rel = $f.FullName.Substring($PayloadDir.Length + 1).Replace('\', '/')
            if (-not $IncludeWallpapers -and $rel.StartsWith("Wallpapers/", [System.StringComparison]::OrdinalIgnoreCase)) {
                continue
            }
            [System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, $f.FullName, $rel, [System.IO.Compression.CompressionLevel]::Optimal) | Out-Null
        }
    } finally {
        $zip.Dispose()
        $fs.Dispose()
    }
}

function Ensure-WixBinaries {
    $cmdCandle = Get-Command candle.exe -ErrorAction SilentlyContinue
    if ($cmdCandle) {
        return (Split-Path -Parent $cmdCandle.Source)
    }
    if ($env:WIX -and (Test-Path (Join-Path $env:WIX "bin\candle.exe"))) {
        return (Join-Path $env:WIX "bin")
    }
    $wixLocal = Join-Path $env:LOCALAPPDATA "Programs\WiX314"
    if (-not (Test-Path (Join-Path $wixLocal "candle.exe"))) {
        Write-Host "Fetching portable WiX Toolset v3.14 binaries..."
        $hdr = @{ "User-Agent" = "RetroThemeCenter-Builder" }
        $rel = Invoke-RestMethod -Uri "https://api.github.com/repos/wixtoolset/wix3/releases/latest" -Headers $hdr -TimeoutSec 30
        $asset = $rel.assets | Where-Object { $_.name -match 'wix.*-binaries\.zip$' } | Select-Object -First 1
        if (-not $asset) { throw "Could not find wix-binaries.zip in wixtoolset/wix3 latest release!" }
        $tmpZip = Join-Path $env:TEMP ("wix314_" + [guid]::NewGuid().ToString("N") + ".zip")
        Invoke-WebRequest -Uri $asset.browser_download_url -OutFile $tmpZip -UseBasicParsing -TimeoutSec 180
        New-Item -ItemType Directory -Force -Path $wixLocal | Out-Null
        Expand-Archive -Path $tmpZip -DestinationPath $wixLocal -Force
        Remove-Item -Force $tmpZip -ErrorAction SilentlyContinue
    }
    return $wixLocal
}

function Build-MsiPackage {
    param([string]$WixBin, [string]$ExePath, [string]$MsiOutPath, [string]$ProdName, [string]$ProdVer)
    $env:COMPLUS_OnlyUseLatestCLR = "1"
    $candle = Join-Path $WixBin "candle.exe"
    $light  = Join-Path $WixBin "light.exe"
    $wxs    = Join-Path $ProjectRoot "installer\Product.wxs"
    $ico    = Join-Path $ProjectRoot "app.ico"
    $wixObj = Join-Path $env:TEMP ("rtc_msi_" + [guid]::NewGuid().ToString("N") + ".wixobj")

    try {
        & $candle -nologo -arch x64 `
            "-dProductName=$ProdName" `
            "-dProductVersion=$ProdVer" `
            "-dExePath=$ExePath" `
            "-dIconPath=$ico" `
            -out $wixObj $wxs
        if ($LASTEXITCODE -ne 0) { throw "WiX candle.exe failed ($LASTEXITCODE)" }

        & $light -nologo -sval -spdb -out $MsiOutPath $wixObj
        if ($LASTEXITCODE -ne 0) { throw "WiX light.exe failed ($LASTEXITCODE)" }
    } finally {
        Remove-Item -Force $wixObj -ErrorAction SilentlyContinue
    }
}

# Normalize MSI 3-part numeric version (e.g. "v1.0.1" -> "1.0.1")
$CleanVer = ($Version -replace '^[^0-9]+', '')
if ($CleanVer -notmatch '^\d+\.\d+\.\d+') { $CleanVer = "1.0.0" }

$Refs = @(
    "/r:$WpfDir\PresentationFramework.dll",
    "/r:$WpfDir\PresentationCore.dll",
    "/r:$WpfDir\WindowsBase.dll",
    "/r:C:\Windows\Microsoft.NET\Framework64\v4.0.30319\System.Xaml.dll",
    "/r:C:\Windows\Microsoft.NET\Framework64\v4.0.30319\System.IO.Compression.dll",
    "/r:C:\Windows\Microsoft.NET\Framework64\v4.0.30319\System.IO.Compression.FileSystem.dll",
    "/r:C:\Windows\Microsoft.NET\Framework64\v4.0.30319\System.Web.Extensions.dll",
    "/r:C:\Windows\Microsoft.NET\Framework64\v4.0.30319\System.Xml.dll"
)

New-Item -ItemType Directory -Force -Path $OutDir | Out-Null

$FullExeName = if ($AsciiNames) { "WindowsClassicThemeCenter_Full_x64.exe" } else { "Windows经典主题中心.exe" }
$LiteExeName = if ($AsciiNames) { "WindowsClassicThemeCenter_Lite_NoWallpapers_x64.exe" } else { "Windows经典主题中心_无壁纸版.exe" }
$FullMsiName = if ($AsciiNames) { "WindowsClassicThemeCenter_Full_x64.msi" } else { "Windows经典主题中心_安装包.msi" }
$LiteMsiName = if ($AsciiNames) { "WindowsClassicThemeCenter_Lite_NoWallpapers_x64.msi" } else { "Windows经典主题中心_无壁纸版_安装包.msi" }

# 1. Build Full Edition EXE
$FullZip = Join-Path $ProjectRoot "RetroPayload.zip"
$FullExe = Join-Path $OutDir $FullExeName
Write-Host "[1/2] Packing full payload archive..."
New-PayloadZip -ZipPath $FullZip -IncludeWallpapers $true
Write-Host "[1/2] Compiling Full Edition EXE -> $FullExe"
& $CscPath /nologo /target:winexe /platform:x64 /optimize+ /codepage:65001 `
    "/win32icon:$ProjectRoot\app.ico" "/win32manifest:$ProjectRoot\app.manifest" `
    "/resource:$FullZip,RetroPayload.zip" @Refs `
    "/out:$FullExe" "$ProjectRoot\Program.cs" "$ProjectRoot\Localization.cs"
if ($LASTEXITCODE -ne 0) { throw "Full Edition EXE compilation failed!" }
Remove-Item -Force $FullZip -ErrorAction SilentlyContinue

# 2. Build Lightweight No-Wallpaper Edition EXE
$LiteZip = Join-Path $ProjectRoot "RetroPayload_NoWp.zip"
$LiteExe = Join-Path $OutDir $LiteExeName
Write-Host "[2/2] Packing lightweight no-wallpaper payload archive..."
New-PayloadZip -ZipPath $LiteZip -IncludeWallpapers $false
Write-Host "[2/2] Compiling No-Wallpaper Edition EXE -> $LiteExe"
& $CscPath /nologo /target:winexe /platform:x64 /optimize+ /codepage:65001 /define:NO_WALLPAPERS `
    "/win32icon:$ProjectRoot\app.ico" "/win32manifest:$ProjectRoot\app.manifest" `
    "/resource:$LiteZip,RetroPayload.zip" @Refs `
    "/out:$LiteExe" "$ProjectRoot\Program.cs" "$ProjectRoot\Localization.cs"
if ($LASTEXITCODE -ne 0) { throw "No-Wallpaper Edition EXE compilation failed!" }
Remove-Item -Force $LiteZip -ErrorAction SilentlyContinue

# 3. Build Standard Windows Installer (.msi) Packages when -BuildMsi is specified
if ($BuildMsi) {
    $WixBinDir = Ensure-WixBinaries
    $FullMsi = Join-Path $OutDir $FullMsiName
    $LiteMsi = Join-Path $OutDir $LiteMsiName

    Write-Host "[MSI 1/2] Building Full Edition MSI -> $FullMsi"
    Build-MsiPackage -WixBin $WixBinDir -ExePath $FullExe -MsiOutPath $FullMsi `
        -ProdName "Windows Classic Theme Center" -ProdVer $CleanVer

    Write-Host "[MSI 2/2] Building No-Wallpaper Edition MSI -> $LiteMsi"
    Build-MsiPackage -WixBin $WixBinDir -ExePath $LiteExe -MsiOutPath $LiteMsi `
        -ProdName "Windows Classic Theme Center (Lite)" -ProdVer $CleanVer
}

Write-Host "Done! All requested packages built successfully."
