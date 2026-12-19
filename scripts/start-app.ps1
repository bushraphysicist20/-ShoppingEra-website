$ErrorActionPreference = 'Stop'

$root    = 'C:\Users\Administrator\ShoppingEra'
$publish = Join-Path $root 'publish'
$url     = 'http://localhost:5080'
$log     = Join-Path $root 'scripts\launcher.log'

function Test-SiteUp {
    try {
        $null = Invoke-WebRequest -Uri $url -UseBasicParsing -TimeoutSec 2
        return $true
    } catch {
        return $false
    }
}

if (-not (Test-SiteUp)) {
    $env:ASPNETCORE_ENVIRONMENT = 'Production'
    $exe = Join-Path $publish 'ShoppingEra.Web.exe'

    if (Test-Path $exe) {
        Start-Process -FilePath $exe -ArgumentList "--urls $url" -WorkingDirectory $publish -WindowStyle Hidden
    } else {
        Start-Process -FilePath 'dotnet' -ArgumentList "run --project `"$root\src\ShoppingEra.Web`" --no-launch-profile --urls $url" -WorkingDirectory $root -WindowStyle Hidden
    }

    $up = $false
    for ($i = 0; $i -lt 60; $i++) {
        Start-Sleep -Milliseconds 500
        if (Test-SiteUp) { $up = $true; break }
    }

    if (-not $up) {
        Add-Content -Path $log -Value ("[{0}] Failed to start site at {1}" -f (Get-Date), $url)
    }
}

Start-Process $url
