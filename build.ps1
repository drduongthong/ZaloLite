<#
.SYNOPSIS
    Bien dich lai ZaloLite.exe va ZaloPCLite.exe tu ma nguon C# (khong can cai them SDK).
#>
$ErrorActionPreference = 'Stop'

$csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path $csc)) {
    throw "Khong tim thay trinh bien dich .NET Framework 4.x tai: $csc"
}

$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$ico  = Join-Path $root 'assets\zalo.ico'
$iconArg = if (Test-Path $ico) { "/win32icon:$ico" } else { $null }

$commonArgs = @('/nologo', '/target:winexe', '/platform:x64', '/optimize+', '/utf8output',
                '/r:System.dll', '/r:System.Drawing.dll', '/r:System.Windows.Forms.dll')
if ($iconArg) { $commonArgs += $iconArg }

Write-Host "Dang bien dich ZaloLite.exe..." -ForegroundColor Cyan
& $csc @commonArgs "/out:$(Join-Path $root 'ZaloLite.exe')" (Join-Path $root 'src\ZaloLite.cs')
if ($LASTEXITCODE -ne 0) { throw "Bien dich ZaloLite.exe that bai (code $LASTEXITCODE)" }

Write-Host "Dang bien dich ZaloPCLite.exe..." -ForegroundColor Cyan
& $csc @commonArgs "/out:$(Join-Path $root 'ZaloPCLite.exe')" (Join-Path $root 'src\ZaloPCLite.cs')
if ($LASTEXITCODE -ne 0) { throw "Bien dich ZaloPCLite.exe that bai (code $LASTEXITCODE)" }

Get-Item (Join-Path $root 'ZaloLite.exe'), (Join-Path $root 'ZaloPCLite.exe') |
    Select-Object Name, @{N='KB';E={[math]::Round($_.Length/1KB,1)}}, LastWriteTime |
    Format-Table -AutoSize
Write-Host "Hoan tat!" -ForegroundColor Green
