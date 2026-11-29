param([string]$UnityEditorPath)
$ErrorActionPreference = 'Stop'
$root = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
$tempBase = [IO.Path]::GetFullPath([IO.Path]::GetTempPath()).TrimEnd('\')
$fixture = [IO.Path]::GetFullPath((Join-Path $tempBase ('EpicBuildTests-' + [guid]::NewGuid().ToString('N'))))
if (!$fixture.StartsWith($tempBase + '\', [StringComparison]::OrdinalIgnoreCase)) { throw 'Invalid test directory.' }
$results = [Collections.Generic.List[object]]::new()
function Check([string]$name, [scriptblock]$action) {
    $failure = $null
    try { & $action } catch { $failure = $_.Exception.Message }
    $results.Add([pscustomobject]@{Name=$name;Passed=($null -eq $failure);Error=$failure})
}
function Invoke-Check([string]$target = 'WindowsLab') {
    & (Get-Process -Id $PID).Path -NoProfile -File (Join-Path $fixture 'Tools\Build-Port.ps1') -Target $target -UnityEditorPath (Join-Path $fixture 'missing-Unity.exe') -InspectOnly *> $null
    if ($LASTEXITCODE -ne 2) { throw 'Expected blocked exit code 2.' }
    $report = Get-Content (Join-Path $fixture ('Reports\build-' + $target + '.json')) -Raw | ConvertFrom-Json
    if ($report.UnityStarted -or $report.Status -ne 'blocked') { throw 'Blocked build was treated as started or ready.' }
    return $report
}
try {
    [IO.Directory]::CreateDirectory((Join-Path $fixture 'Tools')) | Out-Null
    [IO.Directory]::CreateDirectory((Join-Path $fixture 'Game\ProjectSettings')) | Out-Null
    Copy-Item -LiteralPath (Join-Path $root 'Tools\Build-Port.ps1') -Destination (Join-Path $fixture 'Tools\Build-Port.ps1')
    Copy-Item -LiteralPath (Join-Path $root 'Tools\Read-UnityBuildFailure.ps1') -Destination (Join-Path $fixture 'Tools\Read-UnityBuildFailure.ps1')
    $version = Join-Path $fixture 'Game\ProjectSettings\ProjectVersion.txt'
    [IO.File]::WriteAllText($version, 'm_EditorVersion: 2021.3.6f1')
    Check 'receipt freshness accepts UTC JSON dates and rejects stale output' {
        $tokens = $null; $parseErrors = $null
        $tree = [Management.Automation.Language.Parser]::ParseFile((Join-Path $root 'Tools\Build-Port.ps1'), [ref]$tokens, [ref]$parseErrors)
        $gate = $tree.Find({param($node) $node -is [Management.Automation.Language.IfStatementAst] -and $node.Extent.Text.StartsWith('if ($receipt.Result')}, $true)
        if (!$gate) { throw 'Build receipt acceptance gate not found.' }
        $condition = [scriptblock]::Create($gate.Clauses[0].Item1.Extent.Text)
        $expectedOutput = Join-Path $fixture 'EpicPortLab.exe'
        $outputPresent = $true
        $result = [pscustomobject]@{GeneratedUtc='2026-11-22T23:09:00.9890620Z'}
        $receipt = [pscustomobject]@{Result='Succeeded'; Output=[IO.Path]::GetFullPath($expectedOutput); StartedUtc=$null}
        foreach ($date in @('2026-11-22T23:17:51.9792624Z', [DateTime]::Parse('2026-11-22T23:17:51.9792624Z', [Globalization.CultureInfo]::InvariantCulture, [Globalization.DateTimeStyles]::RoundtripKind))) {
            $receipt.StartedUtc = $date
            if (!(& $condition)) { throw 'Fresh receipt rejected when JSON date and launch string have different DateTime kinds.' }
        }
        $receipt.StartedUtc = [DateTime]::Parse('2026-11-22T23:08:00Z', [Globalization.CultureInfo]::InvariantCulture, [Globalization.DateTimeStyles]::RoundtripKind)
        if (& $condition) { throw 'Stale receipt accepted.' }
    }
    Check 'captured licensing failure reports IPC, WMI and machine binding separately' {
        $log = Join-Path $fixture 'license-failure.log'
        [IO.File]::WriteAllText($log, @"
Assertion failed on expression: 'wmiOpened'
[Licensing::Module] Timed-out after 60.01s, waiting for channel: "LicenseClient-test"
LICENSE SYSTEM [20261122 20:35:56] Machine identification is invalid for current license.
"@)
        $failures = @(& (Join-Path $root 'Tools\Read-UnityBuildFailure.ps1') -LogPath $log)
        if ($failures.Count -ne 3 -or !($failures -like '*WMI*') -or !($failures -like '*IPC*') -or !($failures -like '*machine binding*')) { throw 'Actual failure was not classified.' }
    }
    Check 'client launch alone is not classified as a licensing failure' {
        $log = Join-Path $fixture 'client-start.log'
        [IO.File]::WriteAllText($log, '[Licensing::Module] Successfully launched the LicensingClient (PId: 123)')
        if (@(& (Join-Path $root 'Tools\Read-UnityBuildFailure.ps1') -LogPath $log).Count) { throw 'Client startup was treated as failure.' }
    }
    if ($UnityEditorPath) {
        Check 'installed pinned editor with revision suffix passes inspection without launch' {
            $inspectionReport = Join-Path $fixture 'Reports\installed-editor.json'
            & (Get-Process -Id $PID).Path -NoProfile -File (Join-Path $fixture 'Tools\Build-Port.ps1') -Target WindowsLab -UnityEditorPath $UnityEditorPath -InspectOnly -Report $inspectionReport *> $null
            $inspectionExit = $LASTEXITCODE
            $r = Get-Content -LiteralPath $inspectionReport -Raw | ConvertFrom-Json
            if ($inspectionExit -ne 0 -or $r.Status -ne 'inspection-passed' -or $r.UnityStarted) {
                throw ('Pinned editor inspection failed: ' + ($r.Blockers -join '; '))
            }
        }
    }
    Check 'missing editor produces a blocked report without invoking Unity' {
        $r = Invoke-Check
        if ($r.Blockers -notcontains 'Pinned Unity editor is missing.') { throw 'Missing editor was not reported.' }
    }
    Check 'engine mismatch is reported independently' {
        [IO.File]::WriteAllText($version, 'm_EditorVersion: 6000.6.9f1')
        $r = Invoke-Check
        if ($r.Blockers -notcontains 'Game is not pinned to Unity 2021.3.6f1.') { throw 'Engine mismatch was not reported.' }
        [IO.File]::WriteAllText($version, 'm_EditorVersion: 2021.3.6f1')
    }
    Check 'unlocked leftover project lock is preserved without blocking' {
        $lockDirectory = Join-Path $fixture 'Game\Temp'
        [IO.Directory]::CreateDirectory($lockDirectory) | Out-Null
        $lockPath = Join-Path $lockDirectory 'UnityLockfile'
        [IO.File]::WriteAllText($lockPath, 'leftover')
        $r = Invoke-Check
        if ($r.Blockers -like '*project lock file*' -or $r.Blockers -like '*already open in Unity*') { throw 'Unlocked leftover still blocks the launcher.' }
        if ([IO.File]::ReadAllText($lockPath) -ne 'leftover') { throw 'Leftover lock file was modified.' }
    }
    Check 'held project lock blocks without starting Unity' {
        $lockPath = Join-Path $fixture 'Game\Temp\UnityLockfile'
        $heldLock = [IO.File]::Open($lockPath, [IO.FileMode]::Open, [IO.FileAccess]::ReadWrite, [IO.FileShare]::None)
        try {
            $r = Invoke-Check
            if (!($r.Blockers -like 'Cannot exclusively open the project lock file*')) { throw 'Held lock was not reported.' }
        } finally { $heldLock.Dispose() }
    }
    Check 'existing build output is blocked and preserved' {
        $output = Join-Path $fixture 'Game\Builds\WindowsLab'
        [IO.Directory]::CreateDirectory($output) | Out-Null
        $sentinel = Join-Path $output 'existing.txt'
        [IO.File]::WriteAllText($sentinel, 'previous build')
        $r = Invoke-Check
        if (!($r.Blockers -like 'Build output is not empty.*') -or [IO.File]::ReadAllText($sentinel) -ne 'previous build') { throw 'Previous output was not protected.' }
    }
    Check 'PS4 build requires hardware input evidence' {
        $r = Invoke-Check 'PS4Standard'
        if ($r.Blockers -notcontains 'Hardware-verified PS4 input profile is missing.') { throw 'Missing hardware evidence was not reported.' }
    }
} finally {
    if (Test-Path -LiteralPath $fixture) { Remove-Item -LiteralPath $fixture -Recurse -Force }
}
$report = [pscustomobject]@{GeneratedUtc=[DateTime]::UtcNow.ToString('o');Checks=$results.Count;Failures=@($results|Where-Object {!$_.Passed}).Count;Scope='Build launcher rejection paths on a temporary project; no Unity process or game build';Results=$results}
$report | ConvertTo-Json -Depth 6 | Set-Content (Join-Path $root 'Reports\build-launcher-checks.json') -Encoding utf8
$report | ConvertTo-Json -Depth 6
if ($report.Failures) { exit 1 }
