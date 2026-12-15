# Local source test. Run only on trusted code. No tray, CLI executable or GPU needed.
$ErrorActionPreference = 'Stop'
$doc = Get-Content -LiteralPath "$PSScriptRoot\..\docs\CLI.md" -Raw -Encoding UTF8
$blocks = [regex]::Matches($doc, '(?s)~~~powershell\s+(.*?)\s+~~~')
if ($blocks.Count -ne 2) { throw 'Missing example' }
$snippet = $blocks[1].Groups[1].Value.Replace('& .\DualGrayCtl.exe @args', 'Invoke-FakeTray @args')
if ($snippet -match '\.exe' -or $snippet -notmatch 'Invoke-FakeTray') { throw 'Mock substitution failed' }
$example = [scriptblock]::Create($snippet)

function Read-Host {
    $script:prompted = $true
    if ($case -eq 'manual') { $script:mode = 'soft' }
    if ($case -eq 'interrupt') { throw 'simulated interruption' }
}
function Invoke-FakeTray {
    $script:LASTEXITCODE = 0
    $ok = $true
    $total = 2
    $ready = $true
    $errorValue = $null
    if ($case -eq 'ambiguous') { $total = 3 }
    if ($case -eq 'no-mag') { $ready = $false }
    if ($case -eq 'unsupported') { $errorValue = 'nvapi_unavailable' }
    if ($args[0] -eq 'set') {
        $script:calls += $args -join ' '
        if ($case -ne 'ignored') { $script:mode = $args[4] }
        if ($case -eq 'late-failure' -and $args[4] -eq 'reading') {
            $script:LASTEXITCODE = 4
            $ok = $false
        }
        if ($case -eq 'other-screen') { $script:primary = 'soft' }
        if ($case -eq 'bad-restore' -and $args[4] -eq 'gray-soft') { $script:mode = 'normal' }
    }
    $level = if ($script:mode -in @('normal', 'soft')) { 61 } else { 0 }
    # Intentionally return the secondary first.
    $screens = @(
        @{display='secondary';mode=$script:mode;error=$errorValue;vibrance=$level;soft_edge=40},
        @{display='primary';mode=$script:primary;error=$null;vibrance=53;soft_edge=40}
    )
    @{ok=$ok;displays=$screens;display_count=$total;magnification_initialized=$ready} |
        ConvertTo-Json -Compress -Depth 4
}

function Test-Recipe ($case, $initial, $expected, $writes, $prompt, $failure) {
    $script:primary = 'normal'
    $script:mode = $initial
    $script:calls = @()
    $script:prompted = $false
    $failed = $false
    try { & $example 6>$null } catch { $failed = $true }
    $sequence = @($writes | ForEach-Object { "set --display secondary --mode $_" })
    if ($script:mode -ne $expected -or $script:prompted -ne $prompt -or
        $failed -ne $failure -or ($script:calls -join ',') -ne ($sequence -join ',')) {
        throw "Unexpected result for $case. End mode $script:mode. Calls $script:calls. Prompt $script:prompted. Failed $failed."
    }
    Write-Output "PASS $case"
}
foreach ($initial in @('normal','soft','gray','gray-soft','invert')) {
    Test-Recipe "restore-$initial" $initial $initial @('reading',$initial) $true $false
}
Test-Recipe 'already' 'reading' 'reading' @() $false $false
foreach ($case in @('ambiguous','unsupported','no-mag')) {
    Test-Recipe $case 'normal' 'normal' @() $false $true
}
Test-Recipe 'manual' 'gray-soft' 'soft' @('reading') $true $true
Test-Recipe 'interrupt' 'invert' 'invert' @('reading','invert') $true $true
Test-Recipe 'ignored' 'gray' 'gray' @('reading') $false $true
Test-Recipe 'late-failure' 'soft' 'soft' @('reading','soft') $false $true
Test-Recipe 'other-screen' 'normal' 'reading' @('reading') $false $true
Test-Recipe 'bad-restore' 'gray-soft' 'normal' @('reading','gray-soft') $true $true
