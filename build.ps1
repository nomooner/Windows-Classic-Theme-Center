param(
    [string]$OutDir = [Environment]::GetFolderPath("Desktop")
)

$ErrorActionPreference = "Stop"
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

# 1. Build Full Edition (with 2K/4K Native Wallpapers)
$FullZip = Join-Path $ProjectRoot "RetroPayload.zip"
$FullExe = Join-Path $OutDir "Windows经典主题中心.exe"
Write-Host "[1/2] Packing full payload archive..."
New-PayloadZip -ZipPath $FullZip -IncludeWallpapers $true
Write-Host "[1/2] Compiling Full Edition -> $FullExe"
& $CscPath /nologo /target:winexe /platform:x64 /optimize+ /codepage:65001 `
    "/win32icon:$ProjectRoot\app.ico" "/win32manifest:$ProjectRoot\app.manifest" `
    "/resource:$FullZip,RetroPayload.zip" @Refs `
    "/out:$FullExe" "$ProjectRoot\Program.cs" "$ProjectRoot\Localization.cs"
if ($LASTEXITCODE -ne 0) { throw "Full Edition compilation failed!" }

# 2. Build Lightweight No-Wallpaper Edition (/define:NO_WALLPAPERS)
$LiteZip = Join-Path $ProjectRoot "RetroPayload_NoWp.zip"
$LiteExe = Join-Path $OutDir "Windows经典主题中心_无壁纸版.exe"
Write-Host "[2/2] Packing lightweight no-wallpaper payload archive..."
New-PayloadZip -ZipPath $LiteZip -IncludeWallpapers $false
Write-Host "[2/2] Compiling No-Wallpaper Edition -> $LiteExe"
& $CscPath /nologo /target:winexe /platform:x64 /optimize+ /codepage:65001 /define:NO_WALLPAPERS `
    "/win32icon:$ProjectRoot\app.ico" "/win32manifest:$ProjectRoot\app.manifest" `
    "/resource:$LiteZip,RetroPayload.zip" @Refs `
    "/out:$LiteExe" "$ProjectRoot\Program.cs" "$ProjectRoot\Localization.cs"
if ($LASTEXITCODE -ne 0) { throw "No-Wallpaper Edition compilation failed!" }

Remove-Item -Force $LiteZip -ErrorAction SilentlyContinue
Write-Host "Done! Built both editions successfully."
