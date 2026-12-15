<#
.SYNOPSIS
    Tao shortcut Zalo Lite va Zalo PC Lite tren Desktop (tuy chon).
#>
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$desktop = [Environment]::GetFolderPath('Desktop')
$wsh = New-Object -ComObject WScript.Shell

$items = @(
    @{ Name = 'Zalo Lite';    Target = (Join-Path $root 'ZaloLite.exe');   Desc = 'Zalo Lite (WebView2 sieu nhe RAM)' },
    @{ Name = 'Zalo PC Lite'; Target = (Join-Path $root 'ZaloPCLite.exe'); Desc = 'Zalo PC goc chay che do toi uu RAM' }
)

foreach ($it in $items) {
    if (-not (Test-Path $it.Target)) { continue }
    $lnkPath = Join-Path $desktop ($it.Name + '.lnk')
    $sc = $wsh.CreateShortcut($lnkPath)
    $sc.TargetPath = $it.Target
    $sc.WorkingDirectory = $root
    $sc.Description = $it.Desc
    $sc.IconLocation = "$($it.Target),0"
    $sc.Save()
    Write-Host "Da tao shortcut: $lnkPath" -ForegroundColor Green
}
