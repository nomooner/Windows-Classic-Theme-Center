param(
    [string]$DistDir = ""
)

$ErrorActionPreference = "Stop"
$ProjectRoot = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
$PayloadDir  = Join-Path $ProjectRoot "payload"

function Assert-FileHeader {
    param([string]$Path, [byte[]]$ExpectedPrefix, [long]$MinBytes, [string]$Label)
    if (-not (Test-Path $Path)) { throw "[FAIL] Missing required file ($Label): $Path" }
    $fi = Get-Item $Path
    if ($fi.Length -lt $MinBytes) { throw "[FAIL] File too small ($Label): $($fi.Length) B < $MinBytes B ($Path)" }
    $fs = [System.IO.File]::OpenRead($Path)
    try {
        $buf = New-Object byte[] $ExpectedPrefix.Length
        [void]$fs.Read($buf, 0, $buf.Length)
        for ($i = 0; $i -lt $ExpectedPrefix.Length; $i++) {
            if ($buf[$i] -ne $ExpectedPrefix[$i]) {
                throw "[FAIL] Invalid binary header ($Label): $Path"
            }
        }
    } finally {
        $fs.Close()
    }
    Write-Host "  [OK] $Label ($([math]::Round($fi.Length / 1MB, 2)) MB)"
}

$MZ  = [byte[]]@(0x4D, 0x5A)
$MSI = [byte[]]@(0xD0, 0xCF, 0x11, 0xE0)

Write-Host "=== Gate 1: Payload Integrity & Binary Headers ==="
Assert-FileHeader (Join-Path $PayloadDir "RetroBar\App\RetroBar.exe") $MZ 1000000 "RetroBar.exe"

$osMsi = Get-ChildItem (Join-Path $PayloadDir "OpenShell") -Filter "OpenShellSetup64*.msi" -ErrorAction SilentlyContinue | Select-Object -First 1
$osExe = Get-ChildItem (Join-Path $PayloadDir "OpenShell") -Filter "OpenShellSetup*.exe" -ErrorAction SilentlyContinue | Select-Object -First 1
if ($osMsi) {
    Assert-FileHeader $osMsi.FullName $MSI 1000000 "Open-Shell x64 MSI ($($osMsi.Name))"
} elseif ($osExe) {
    Assert-FileHeader $osExe.FullName $MZ 1000000 "Open-Shell Setup EXE ($($osExe.Name))"
} else {
    throw "[FAIL] No OpenShellSetup64*.msi or OpenShellSetup*.exe found in payload/OpenShell!"
}

$osLangs = Get-ChildItem (Join-Path $PayloadDir "OpenShell\Languages") -Filter "*.dll" -ErrorAction SilentlyContinue
if ($osLangs.Count -lt 9) { throw "[FAIL] Expected >= 9 Open-Shell language DLLs, found $($osLangs.Count)" }
Write-Host "  [OK] Open-Shell Language DLLs ($($osLangs.Count) languages)"

Assert-FileHeader (Join-Path $PayloadDir "DWMBlurGlass\DWMBlurGlassGUI.exe")  $MZ 50000 "DWMBlurGlassGUI.exe"
Assert-FileHeader (Join-Path $PayloadDir "DWMBlurGlass\DWMBlurGlassHost.dll") $MZ 50000 "DWMBlurGlassHost.dll"
Assert-FileHeader (Join-Path $PayloadDir "DWMBlurGlass\DWMBlurGlassExt.dll")  $MZ 50000 "DWMBlurGlassExt.dll"
if (-not (Test-Path (Join-Path $PayloadDir "DWMBlurGlass\data\Vista_Aero_Stable.ini"))) {
    throw "[FAIL] Missing tuned DWMBlurGlass Vista_Aero_Stable.ini!"
}
Write-Host "  [OK] DWMBlurGlass tuned Vista_Aero_Stable.ini present"

Write-Host "`n=== Gate 2: WPF XamlReader Compatibility Gate (All Base & Custom RetroBar Themes) ==="
Add-Type -AssemblyName PresentationFramework, PresentationCore, WindowsBase, System.Xaml
if ($null -eq [System.Windows.Application]::Current) {
    $wpfApp = New-Object System.Windows.Application
} else {
    $wpfApp = [System.Windows.Application]::Current
}

$baseThemesDir = Join-Path $PayloadDir "RetroBar\Data\BaseThemes"
$customThemesDir = Join-Path $PayloadDir "RetroBar\Data\Themes"

$pcSys = New-Object System.Windows.Markup.ParserContext
$pcSys.BaseUri = New-Object System.Uri("$baseThemesDir\")
$fsSys = [System.IO.File]::OpenRead((Join-Path $baseThemesDir "System.xaml"))
$sysDict = [System.Windows.Markup.XamlReader]::Load($fsSys, $pcSys)
$fsSys.Close()
$wpfApp.Resources.MergedDictionaries.Clear()
$wpfApp.Resources.MergedDictionaries.Add($sysDict)

$xamlChecked = 0
foreach ($dir in @($baseThemesDir, $customThemesDir)) {
    if (-not (Test-Path $dir)) { continue }
    foreach ($xf in (Get-ChildItem $dir -Filter "*.xaml")) {
        $pc = New-Object System.Windows.Markup.ParserContext
        $pc.BaseUri = New-Object System.Uri("$dir\")
        $fs = [System.IO.File]::OpenRead($xf.FullName)
        try {
            $dict = [System.Windows.Markup.XamlReader]::Load($fs, $pc)
            if ($null -eq $dict) { throw "Loaded null ResourceDictionary" }
            $xamlChecked++
        } catch {
            throw "[FAIL] RetroBar XAML compatibility broken in '$($xf.Name)': $($_.Exception.Message)"
        } finally {
            $fs.Close()
        }
    }
}
Write-Host "  [OK] All $xamlChecked RetroBar Base & Custom XAML themes parsed cleanly via WPF XamlReader!"

if (-not [string]::IsNullOrEmpty($DistDir)) {
    Write-Host "`n=== Gate 3: Compiled EXE + MSI Package Integrity & Headless --self-test ==="
    $fullExe = Join-Path $DistDir "WindowsClassicThemeCenter_Full_x64.exe"
    $liteExe = Join-Path $DistDir "WindowsClassicThemeCenter_Lite_NoWallpapers_x64.exe"
    $fullMsi = Join-Path $DistDir "WindowsClassicThemeCenter_Full_x64.msi"
    $liteMsi = Join-Path $DistDir "WindowsClassicThemeCenter_Lite_NoWallpapers_x64.msi"

    Assert-FileHeader $fullExe $MZ  25000000 "Built Full EXE"
    Assert-FileHeader $liteExe $MZ  12000000 "Built Lite EXE"
    Assert-FileHeader $fullMsi $MSI 25000000 "Built Full MSI"
    Assert-FileHeader $liteMsi $MSI 12000000 "Built Lite MSI"

    foreach ($exePath in @($fullExe, $liteExe)) {
        $p = Start-Process -FilePath $exePath -ArgumentList "--self-test" -Wait -PassThru -NoNewWindow
        if ($p.ExitCode -ne 0) {
            throw "[FAIL] Headless --self-test failed (exit code $($p.ExitCode)) for $exePath"
        }
        Write-Host "  [OK] Headless --self-test passed (exit 0): $(Split-Path -Leaf $exePath)"
    }
}

Write-Host "`nALL CONTINUOUS AVAILABILITY VERIFICATION GATES PASSED!"
