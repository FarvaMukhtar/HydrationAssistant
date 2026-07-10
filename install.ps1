# Installs Hydration Assistant as a standalone app that starts with Windows
# and runs in the tray all day, reminding you on your chosen interval.
$ErrorActionPreference = 'Stop'

$proj    = "C:\Users\farwa\Desktop\HydrationAssistant"
$csproj  = Join-Path $proj "HydrationAssistant.csproj"
$pubDir  = Join-Path $proj "publish"
$destDir = Join-Path $env:LOCALAPPDATA "HydrationAssistant\app"
$runKey  = "HKCU:\Software\Microsoft\Windows\CurrentVersion\Run"

Write-Host "1/5  Stopping any running instance..." -ForegroundColor Cyan
Get-Process -Name HydrationAssistant -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
Start-Sleep -Seconds 1

Write-Host "2/5  Publishing self-contained build (this can take a minute)..." -ForegroundColor Cyan
dotnet publish $csproj -c Release -r win-x64 --self-contained true `
    -p:PublishSingleFile=true `
    -p:IncludeNativeLibrariesForSelfExtract=true `
    -o $pubDir | Out-Null

Write-Host "3/5  Copying to permanent folder: $destDir" -ForegroundColor Cyan
New-Item -ItemType Directory -Force -Path $destDir | Out-Null
Copy-Item (Join-Path $pubDir '*') $destDir -Recurse -Force

$exe = Join-Path $destDir "HydrationAssistant.exe"
if (-not (Test-Path $exe)) { throw "Publish failed: $exe not found." }

Write-Host "4/5  Registering to start with Windows..." -ForegroundColor Cyan
New-ItemProperty -Path $runKey -Name "HydrationAssistant" `
    -Value ('"{0}" --autostart' -f $exe) -PropertyType String -Force | Out-Null

Write-Host "5/5  Launching..." -ForegroundColor Cyan
Start-Process $exe

Write-Host ""
Write-Host "DONE. Installed at:" -ForegroundColor Green
Write-Host "  $exe"
Write-Host "It is now running in the system tray and will start automatically every time you log in."
