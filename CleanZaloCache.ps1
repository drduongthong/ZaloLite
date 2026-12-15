<#
.SYNOPSIS
    Don dep bo nho dem (Cache) an toan cho Zalo PC va Zalo Lite.
    KHONG xoa tin nhan, lich su chat (SQLite), file da tai hay phien dang nhap.
#>
param(
    [switch]$WhatIf
)

$ErrorActionPreference = 'SilentlyContinue'

$zaloRunning = Get-Process -Name 'Zalo', 'ZaloLite' -ErrorAction SilentlyContinue
if ($zaloRunning) {
    Write-Warning "Dang co Zalo hoac ZaloLite chay. Mot so file cache dang bi khoa se duoc bo qua (nen thoat Zalo truoc de don sach nhat)."
}

$targets = @()
$zaloData = Join-Path $env:APPDATA 'ZaloData'
if (Test-Path $zaloData) {
    $relDirs = @(
        'Cache',
        'Code Cache',
        'GPUCache',
        'DawnCache',
        'DawnGraphiteCache',
        'DawnWebGPUCache',
        'GrShaderCache',
        'ShaderCache',
        'Crashpad',
        'Partitions\zalo\Cache',
        'Partitions\zalo\Code Cache',
        'Partitions\zalo\GPUCache',
        'Partitions\zalo\DawnCache'
    )
    foreach ($rel in $relDirs) {
        $full = Join-Path $zaloData $rel
        if (Test-Path $full) { $targets += $full }
    }
}

$zaloLiteData = Join-Path $env:LOCALAPPDATA 'ZaloLite\WebView2Data'
if (Test-Path $zaloLiteData) {
    $liteDirs = @(
        'EBWebView\Default\Cache',
        'EBWebView\Default\Code Cache',
        'EBWebView\Default\GPUCache',
        'EBWebView\Default\DawnCache',
        'EBWebView\Default\DawnGraphiteCache',
        'EBWebView\Default\DawnWebGPUCache',
        'EBWebView\GrShaderCache',
        'EBWebView\ShaderCache'
    )
    foreach ($rel in $liteDirs) {
        $full = Join-Path $zaloLiteData $rel
        if (Test-Path $full) { $targets += $full }
    }
}

if ($targets.Count -eq 0) {
    Write-Host "Khong tim thay thu muc cache nao can don." -ForegroundColor Yellow
    exit 0
}

[int64]$totalBytes = 0
$totalFiles = 0

foreach ($dir in $targets) {
    $files = Get-ChildItem -Path $dir -Recurse -File -Force -ErrorAction SilentlyContinue
    [int64]$dirBytes = 0
    $dirCount = 0
    foreach ($f in $files) {
        $len = $f.Length
        if ($WhatIf) {
            $dirBytes += $len
            $dirCount++
        } else {
            try {
                Remove-Item -LiteralPath $f.FullName -Force -ErrorAction Stop
                $dirBytes += $len
                $dirCount++
            } catch {
                # File locked by running process - skip safely
            }
        }
    }
    if ($dirCount -gt 0) {
        $mb = [math]::Round($dirBytes / 1MB, 2)
        $action = if ($WhatIf) { "[WhatIf] Se xoa" } else { "Da xoa" }
        Write-Host ("{0} {1,7:N2} MB ({2} files) - {3}" -f $action, $mb, $dirCount, $dir) -ForegroundColor Green
        $totalBytes += $dirBytes
        $totalFiles += $dirCount
    }
}

Write-Host ("`nTong cong: {0:N2} MB ({1} file cache)." -f ($totalBytes / 1MB), $totalFiles) -ForegroundColor Cyan
