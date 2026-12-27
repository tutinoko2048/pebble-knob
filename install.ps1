# ビルドして常駐させる。-Uninstall で常駐をやめる。
param([switch]$Uninstall)

$ErrorActionPreference = 'Stop'
$installDir = Join-Path $env:LOCALAPPDATA 'Programs\PebbleKnob'
$exe = Join-Path $installDir 'PebbleKnob.exe'
$runKey = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run'

if (-not $Uninstall) {
    $dotnet = Join-Path $env:ProgramFiles 'dotnet\dotnet.exe'
    & $dotnet build (Join-Path $PSScriptRoot 'PebbleKnob.csproj') -c Release --nologo -v quiet
    if ($LASTEXITCODE -ne 0) { throw 'ビルドに失敗しました' }
}

# 起動中だと exe を置き換えられないので、先に止める
$running = Get-Process PebbleKnob -ErrorAction Ignore
if ($running) {
    $running | Stop-Process -Force
    $running | Wait-Process -Timeout 10
}

if ($Uninstall) {
    Remove-ItemProperty $runKey -Name PebbleKnob -ErrorAction Ignore
    Remove-Item $exe -ErrorAction Ignore
    Write-Host '常駐を解除しました'
    return
}

New-Item -ItemType Directory -Force $installDir | Out-Null
Copy-Item (Join-Path $PSScriptRoot 'bin\Release\net48\PebbleKnob.exe') $exe -Force
Set-ItemProperty $runKey -Name PebbleKnob -Value "`"$exe`""
Start-Process $exe
Write-Host "常駐を開始しました: $exe"
