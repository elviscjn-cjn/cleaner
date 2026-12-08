$ErrorActionPreference = "Stop"

$exeName = "cleaner"
# Only stop a running cleaner.exe (never other processes) so the output file can be overwritten.
Get-Process -Name $exeName -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
Start-Sleep -Milliseconds 250

$fw = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319"
$csc = Join-Path $fw "csc.exe"
$wpf = Join-Path $fw "WPF"

$src = $PSScriptRoot
$root = Split-Path -Parent $src
$icoPath = Join-Path $src "app.ico"
$outExe = Join-Path $root ($exeName + ".exe")

if (-not (Test-Path $icoPath)) {
    & (Join-Path $src "generate_logo.ps1")
}

$localeArgs = @()
$localesDir = Join-Path $src "locales"
if (Test-Path $localesDir) {
    Get-ChildItem -Path $localesDir -Filter "*.txt" | Sort-Object Name | ForEach-Object {
        $localeArgs += "/res:$($_.FullName),locale_$($_.Name)"
    }
}

$cscArgs = @(
    "/nologo", "/target:winexe", "/optimize+", "/utf8output", "/codepage:65001",
    "/win32icon:$icoPath",
    "/r:$wpf\PresentationFramework.dll",
    "/r:$wpf\PresentationCore.dll",
    "/r:$wpf\WindowsBase.dll",
    "/r:$fw\System.Xaml.dll",
    "/r:$fw\System.Core.dll",
    "/r:$fw\Microsoft.CSharp.dll",
    "/r:$fw\System.Drawing.dll",
    "/r:$fw\System.Windows.Forms.dll",
    "/res:$src\Styles.xaml,Styles.xaml",
    "/res:$src\MainWindow.xaml,MainWindow.xaml",
    "/res:$src\Dialog.xaml,Dialog.xaml",
    "/res:$src\PowerDialog.xaml,PowerDialog.xaml",
    "/res:$src\RuleEditDialog.xaml,RuleEditDialog.xaml",
    "/res:$src\app_logo.png,app_logo.png"
) + $localeArgs + @(
    "/out:$outExe",
    "$src\AppInfo.cs",
    "$src\Localization.cs",
    "$src\ConfigAndRules.cs",
    "$src\ProcessScanner.cs",
    "$src\CleanerEngine.cs",
    "$src\ThemeAndMotion.cs",
    "$src\Dialogs.cs",
    "$src\MainController.cs",
    "$src\RuleManagement.cs",
    "$src\CleanActions.cs",
    "$src\Program.cs"
)

& $csc @cscArgs

if ($LASTEXITCODE -ne 0) {
    throw "Compilation failed with exit code $LASTEXITCODE"
}

Write-Host "Build succeeded: $outExe"
