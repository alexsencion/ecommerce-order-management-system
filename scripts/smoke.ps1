<#
.SYNOPSIS
    Smoke-tests a running docker compose stack.

.EXAMPLE
    ./scripts/smoke.ps1
    ./scripts/smoke.ps1 -WebUrl http://localhost:3000 -TimeoutSeconds 180
#>
[CmdletBinding()]
param(
    [string] $WebUrl = 'http://localhost:8080',
    [string] $ApiUrl = 'http://localhost:5000',
    [int]    $TimeoutSeconds = 120
)

$ErrorActionPreference = 'Stop'

function Test-Endpoint([string] $Name, [string] $Url, [string] $Contains) {
    $deadline = (Get-Date).AddSeconds($TimeoutSeconds)
    while ($true) {
        try {
            $response = Invoke-WebRequest -Uri $Url -UseBasicParsing -TimeoutSec 5
            $bodyOk = (-not $Contains) -or ($response.Content -like "*$Contains*")
            if ($response.StatusCode -eq 200 -and $bodyOk) {
                Write-Host "PASS  $Name" -ForegroundColor Green
                return $true
            }
        }
        catch { }

        if ((Get-Date) -gt $deadline) {
            Write-Host "FAIL  $Name  ($Url)" -ForegroundColor Red
            return $false
        }
        Start-Sleep -Seconds 3
    }
}

$checks = @(
    @{ Name = 'API readiness (direct)';   Url = "$ApiUrl/health/ready";   Contains = 'Healthy' },
    @{ Name = 'Frontend served by nginx'; Url = "$WebUrl/";               Contains = 'ECommerce Admin' },
    @{ Name = 'API through nginx proxy';  Url = "$WebUrl/api/categories"; Contains = '' }
)

$failed = 0
foreach ($check in $checks) {
    if (-not (Test-Endpoint $check.Name $check.Url $check.Contains)) { $failed++ }
}

Write-Host ''
if ($failed -gt 0) {
    Write-Host "$failed check(s) failed." -ForegroundColor Red
    exit 1
}
Write-Host 'All smoke checks passed.' -ForegroundColor Green
exit 0