[CmdletBinding()]
param(
    [ValidateSet('WindowsLab','PS4Standard')][string]$Target = 'WindowsLab',
    [string]$UnityEditorPath,
    [switch]$InspectOnly,
    [string]$Report,
    [switch]$GraphicsAudit
)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$project = Join-Path $root 'Game'
if (!$Report) { $Report = Join-Path $root ('Reports\build-' + $Target + '.json') }
$Report = [IO.Path]::GetFullPath($Report)
$required = '2021.3.6f1'
$blockers = [Collections.Generic.List[string]]::new()
$result = [ordered]@{
    GeneratedUtc = [DateTime]::UtcNow.ToString('o')
    Target = $Target
    RequiredUnity = $required
    Project = $project
    Editor = $null
    EditorVersion = $null
    Status = 'checking'
    UnityStarted = $false
    ExitCode = $null
    Log = $null
    Blockers = @()
    Evidence = 'Build invocation only; no installation, gameplay or console hardware observation. PS4Standard requires the standard Unity backend and does not establish homebrew compatibility.'
}
try {
    $versionFile = Join-Path $project 'ProjectSettings\ProjectVersion.txt'
    if (!(Test-Path -LiteralPath $versionFile -PathType Leaf)) { throw 'Prepare Game with Tools/Prepare-Port.ps1 first.' }
    $version = [IO.File]::ReadAllText($versionFile)
    if ($version -notmatch '(?m)^m_EditorVersion: 2021\.3\.6f1\s*$') { $blockers.Add('Game is not pinned to Unity 2021.3.6f1.') }
    if (!$UnityEditorPath) { $UnityEditorPath = 'C:\Program Files\Unity\Hub\Editor\2021.3.6f1\Editor\Unity.exe' }
    $UnityEditorPath = [IO.Path]::GetFullPath($UnityEditorPath)
    $result.Editor = $UnityEditorPath
    if (!(Test-Path -LiteralPath $UnityEditorPath -PathType Leaf)) { $blockers.Add('Pinned Unity editor is missing.') }
    else {
        $result.EditorVersion = (Get-Item -LiteralPath $UnityEditorPath).VersionInfo.ProductVersion
        if ($result.EditorVersion -notmatch '^2021\.3\.6f1(?:_[0-9a-fA-F]+)?$') { $blockers.Add('Selected editor version does not match the pinned editor.') }
        $moduleName = if ($Target -eq 'WindowsLab') { 'WindowsStandaloneSupport' } else { 'PS4Support' }
        $module = Join-Path (Split-Path $UnityEditorPath -Parent) ('Data\PlaybackEngines\' + $moduleName)
        if (!(Test-Path -LiteralPath $module -PathType Container)) { $blockers.Add('Missing build-support module: ' + $moduleName) }
    }
    if ($Target -eq 'PS4Standard') {
        if (!$env:SCE_ORBIS_SDK_DIR -or !(Test-Path -LiteralPath $env:SCE_ORBIS_SDK_DIR -PathType Container)) { $blockers.Add('Standard Unity PS4 SDK is unavailable; OpenOrbis is not its replacement.') }
        $profilePath = Join-Path $project 'Assets\EpicPort\Resources\EpicPort\ps4-input.json'
        if (!(Test-Path -LiteralPath $profilePath)) { $blockers.Add('Hardware-verified PS4 input profile is missing.') }
        else {
            $profile = Get-Content -LiteralPath $profilePath -Raw | ConvertFrom-Json
            if (!$profile.verifiedOnTarget) { $blockers.Add('PS4 input profile is not verified on hardware.') }
        }
    }
    $lockPath = Join-Path $project 'Temp\UnityLockfile'
    if (Test-Path -LiteralPath $lockPath) {
        try {
            # Preserve stale files; Unity also checks its own lock when starting.
            $lockProbe = [IO.File]::Open($lockPath, [IO.FileMode]::Open, [IO.FileAccess]::ReadWrite, [IO.FileShare]::None)
            $lockProbe.Dispose()
        } catch {
            $blockers.Add('Cannot exclusively open the project lock file; Unity may still be running: ' + $_.Exception.Message)
        }
    }
    $output = Join-Path $project $(if ($Target -eq 'WindowsLab') { 'Builds\WindowsLab' } else { 'Builds\PS4' })
    if ((Test-Path -LiteralPath $output) -and @(Get-ChildItem -LiteralPath $output -Force).Count) { $blockers.Add('Build output is not empty. Preserve or move the previous build before retrying: ' + $output) }
    if ($blockers.Count) { $result.Status = 'blocked' }
    elseif ($InspectOnly) { $result.Status = 'inspection-passed' }
    else {
        $log = Join-Path $root ('Reports\UnityBuild-' + $Target + '-' + [guid]::NewGuid().ToString('N') + '.log')
        [IO.Directory]::CreateDirectory((Split-Path $log -Parent)) | Out-Null
        $result.Log = $log
        $method = if ($Target -eq 'WindowsLab') { 'EpicPort.Editor.PortBuild.WindowsLab' } else { 'EpicPort.Editor.PortBuild.Ps4Development' }
        $start = [Diagnostics.ProcessStartInfo]::new()
        $start.FileName = $UnityEditorPath
        $start.UseShellExecute = $false
        $start.CreateNoWindow = $true
        # Windows PowerShell 5.1 has no ProcessStartInfo.ArgumentList; quote file paths explicitly.
        $graphicsOptions = if ($GraphicsAudit) { '-force-d3d11 -epic-startup-audit' } else { '-nographics' }
        $start.Arguments = '-batchmode ' + $graphicsOptions + ' -quit -projectPath "' + $project + '" -executeMethod ' + $method + ' -logFile "' + $log + '"'
        $process = [Diagnostics.Process]::Start($start)
        $result.UnityStarted = $true
        try { $process.WaitForExit(); $result.ExitCode = $process.ExitCode } finally { $process.Dispose() }
        $result.Status = if ($result.ExitCode -eq 0) { 'unity-exited-zero-unverified-output' } else { 'failed' }
        foreach ($failure in @(& (Join-Path $PSScriptRoot 'Read-UnityBuildFailure.ps1') -LogPath $log)) { $blockers.Add($failure) }
        if ($blockers.Count) { $result.Status = 'failed' }
        # The editor build method must produce a fresh success receipt. Exit 0 alone is insufficient.
        $receiptPath = Join-Path $project ('Builds\build-' + $Target + '.json')
        if (!$blockers.Count -and $result.ExitCode -eq 0 -and (Test-Path -LiteralPath $receiptPath)) {
            $receipt = Get-Content -LiteralPath $receiptPath -Raw | ConvertFrom-Json
            $expectedOutput = if ($Target -eq 'WindowsLab') { Join-Path $output 'EpicPortLab.exe' } else { $output }
            $outputPresent = if ($Target -eq 'WindowsLab') { Test-Path -LiteralPath $expectedOutput -PathType Leaf } else { (Test-Path -LiteralPath $output -PathType Container) -and @(Get-ChildItem -LiteralPath $output -Recurse -File).Count -gt 0 }
            if ($receipt.Result -eq 'Succeeded' -and ([DateTime]$receipt.StartedUtc).ToUniversalTime() -ge ([DateTime]$result.GeneratedUtc).ToUniversalTime() -and $receipt.Output -eq [IO.Path]::GetFullPath($expectedOutput) -and $outputPresent) { $result.Status = 'built' }
        }
    }
} catch { $blockers.Add($_.Exception.Message); $result.Status = 'failed' }
finally {
    $result.Blockers = @($blockers)
    [IO.Directory]::CreateDirectory((Split-Path $Report -Parent)) | Out-Null
    $result | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath $Report -Encoding utf8
    $result | ConvertTo-Json -Depth 6
}
if ($result.Status -notin @('built','inspection-passed')) { exit 2 }
