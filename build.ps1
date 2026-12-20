$ErrorActionPreference = "Stop"

$fx = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319"
$csc = Join-Path $fx "csc.exe"
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $root

if (-not (Test-Path "assets")) {
    New-Item -ItemType Directory -Path "assets" | Out-Null
}

Write-Host "[1/3] Compiling IconGenerator..." -ForegroundColor Cyan
$iconExe = "tools\IconGenerator.exe"
& $csc /nologo /target:exe /optimize+ /codepage:65001 /utf8output `
    /r:"$fx\System.dll" `
    /r:"$fx\System.Drawing.dll" `
    /out:$iconExe `
    "tools\IconGenerator.cs"
if ($LASTEXITCODE -ne 0) {
    throw "IconGenerator compilation failed with exit code $LASTEXITCODE"
}

Write-Host "[2/3] Generating croocial.ico and croocial-logo.png..." -ForegroundColor Cyan
& $iconExe "assets"
if ($LASTEXITCODE -ne 0) {
    throw "IconGenerator execution failed with exit code $LASTEXITCODE"
}
Remove-Item $iconExe -Force -ErrorAction SilentlyContinue

Write-Host "[3/3] Compiling croocial.exe..." -ForegroundColor Cyan
& $csc /nologo /target:winexe /optimize+ /platform:anycpu /codepage:65001 /utf8output `
    /win32icon:"assets\croocial.ico" `
    /win32manifest:"src\app.manifest" `
    /resource:"assets\croocial.ico,croocial.ico" `
    /r:"$fx\System.dll" `
    /r:"$fx\System.Core.dll" `
    /r:"$fx\System.Drawing.dll" `
    /r:"$fx\System.Xaml.dll" `
    /r:"$fx\WPF\WindowsBase.dll" `
    /r:"$fx\WPF\PresentationCore.dll" `
    /r:"$fx\WPF\PresentationFramework.dll" `
    /out:"croocial.exe" `
    "src\Models.cs" `
    "src\AppCatalog.cs" `
    "src\ThemeAndLocale.cs" `
    "src\MainWindow.cs" `
    "src\Program.cs"
if ($LASTEXITCODE -ne 0) {
    throw "croocial.exe compilation failed with exit code $LASTEXITCODE"
}

$info = Get-Item "croocial.exe"
Write-Host ("BUILD_SUCCESS: {0} ({1:N0} bytes)" -f $info.FullName, $info.Length) -ForegroundColor Green
