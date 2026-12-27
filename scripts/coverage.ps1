<#
.SYNOPSIS
    Runs all tests with coverage, merges the results, builds an HTML report,
    and fails when line coverage is below the threshold.

.EXAMPLE
    ./scripts/coverage.ps1
    ./scripts/coverage.ps1 -Threshold 75 -Open
#>
[CmdletBinding()]
param(
    [ValidateRange(0, 100)]
    [double] $Threshold = 90,

    # Open the HTML report in the default browser when done
    [switch] $Open
)

$ErrorActionPreference = 'Stop'

$root     = Split-Path -Parent $PSScriptRoot
$results  = Join-Path $root 'TestResults'
$report   = Join-Path $root 'coverage-report'
$settings = Join-Path $root 'coverlet.runsettings'

$testProjects = @(
    'ECommerce.UnitTests/ECommerce.UnitTests.csproj',
    'ECommerce.IntegrationTests/ECommerce.IntegrationTests.csproj'
)

$exitCode = 0
Push-Location $root
try {
    # 1. Clean - otherwise old coverage files get merged into the new report
    foreach ($dir in @($results, $report)) {
        if (Test-Path $dir) { Remove-Item $dir -Recurse -Force }
    }

    dotnet tool restore
    if ($LASTEXITCODE -ne 0) { throw 'dotnet tool restore failed.' }

    # 2. Test with coverage
    foreach ($project in $testProjects) {
        Write-Host ""
        Write-Host ">> Testing $project" -ForegroundColor Cyan
        dotnet test $project `
            --configuration Release `
            --settings $settings `
            --collect 'XPlat Code Coverage' `
            --logger 'trx' `
            --results-directory $results
        if ($LASTEXITCODE -ne 0) { throw "Tests failed in $project." }
    }

    # 3 + 4. Merge both cobertura files and generate reports
    dotnet reportgenerator `
        "-reports:$results/**/coverage.cobertura.xml" `
        "-targetdir:$report" `
        '-reporttypes:Html;JsonSummary;TextSummary;MarkdownSummaryGithub'
    if ($LASTEXITCODE -ne 0) { throw 'Report generation failed.' }

    # 5. Enforce the threshold
    $summary = (Get-Content (Join-Path $report 'Summary.json') -Raw | ConvertFrom-Json).summary
    $line    = [double] $summary.linecoverage
    $branch  = $summary.branchcoverage

    Write-Host ""
    Get-Content (Join-Path $report 'Summary.txt') | Select-Object -First 16 | Write-Host
    Write-Host ""
    Write-Host "Line coverage:   $line%   (threshold $Threshold%)"
    Write-Host "Branch coverage: $branch%   (reported, not enforced)"
    Write-Host "Report:          $(Join-Path $report 'index.html')"
    Write-Host ""

    if ($line -lt $Threshold) {
        Write-Host "FAIL: line coverage $line% is below $Threshold%." -ForegroundColor Red
        $exitCode = 1
    }
    else {
        Write-Host "PASS: coverage gate passed." -ForegroundColor Green
    }

    if ($Open) { Invoke-Item (Join-Path $report 'index.html') }
}
catch {
    Write-Host ""
    Write-Host "ERROR: $($_.Exception.Message)" -ForegroundColor Red
    $exitCode = 1
}
finally {
    Pop-Location
}

exit $exitCode