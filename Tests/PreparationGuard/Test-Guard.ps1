$ErrorActionPreference = 'Stop'
$root = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
$reference = 'C:\Users\brun1\Downloads\EpicPCv2.0.0-decomp'
$tempBase = [IO.Path]::GetFullPath([IO.Path]::GetTempPath()).TrimEnd('\')
$fixture = [IO.Path]::GetFullPath((Join-Path $tempBase ('EpicPortPrepareTests-' + [guid]::NewGuid().ToString('N'))))
if (!$fixture.StartsWith($tempBase + '\', [StringComparison]::OrdinalIgnoreCase)) { throw 'Invalid fixture directory.' }
$source = Join-Path $fixture 'Source'
$destination = Join-Path $fixture 'Game'
$python = 'C:\Users\brun1\AppData\Local\Python\pythoncore-3.14-64\python.exe'
$results = [Collections.Generic.List[object]]::new()
function Check([string]$name, [scriptblock]$action) {
    $errorText = $null
    try { & $action } catch { $errorText = $_.Exception.Message }
    $results.Add([pscustomobject]@{Name=$name;Passed=($null -eq $errorText);Error=$errorText})
    Write-Output "$(if ($errorText) {'FAIL'} else {'PASS'}) $name"
}
function Expect([bool]$condition) { if (!$condition) { throw 'Expected condition was false.' } }
function Prepare-Mini {
    $output = & (Get-Process -Id $PID).Path -NoProfile -File (Join-Path $fixture 'Tools\Prepare-Port.ps1') -Source $source -Destination $destination -Python $python 2>&1
    return [pscustomobject]@{ExitCode=$LASTEXITCODE;Output=($output | Out-String)}
}
try {
    [IO.Directory]::CreateDirectory((Join-Path $fixture 'Tools')) | Out-Null
    foreach ($name in @('Prepare-Port.ps1','Repair-LocalizationFraming.py','Prepare-FontResources.py')) {
        Copy-Item -LiteralPath (Join-Path $root ('Tools\' + $name)) -Destination (Join-Path $fixture ('Tools\' + $name))
    }
    Copy-Item -LiteralPath (Join-Path $root 'PortOverlay') -Destination (Join-Path $fixture 'PortOverlay') -Recurse
    $paths = [Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
    foreach ($entry in @(Get-Content -LiteralPath (Join-Path $root 'Reports\patch-manifest.json') -Raw | ConvertFrom-Json)) { [void]$paths.Add($entry.Path) }
    [void]$paths.Add('ProjectSettings\ProjectVersion.txt')
    [void]$paths.Add('Assets\StreamingAssets\local\live_English.bytes')
    [void]$paths.Add('Assets\Scripts\Assembly-CSharp\ShopService.cs')
    [void]$paths.Add('Assets\Scripts\Assembly-CSharp\ClassItemInfo.cs')
    foreach ($font in @(Get-Content -LiteralPath (Join-Path $root 'Reports\font-resources.json') -Raw | ConvertFrom-Json)) {
        [void]$paths.Add($font.SourcePrefab); [void]$paths.Add($font.FullFont); [void]$paths.Add($font.FullFont + '.meta')
    }
    foreach ($path in $paths) {
        $target = Join-Path $source $path
        [IO.Directory]::CreateDirectory((Split-Path $target -Parent)) | Out-Null
        Copy-Item -LiteralPath (Join-Path $reference $path) -Destination $target
    }
    $initial = Prepare-Mini
    if ($initial.ExitCode -ne 0) { throw $initial.Output }
    $manifestFile = Join-Path $fixture 'Reports\patch-manifest.json'
    $relative = 'Assets\Scripts\Assembly-CSharp\AppResumeService.cs'
    $target = Join-Path $destination $relative
    $golden = [IO.File]::ReadAllText($target)
    $goldenHash = (Get-FileHash -LiteralPath $target).Hash
    Check 'preparation is repeatable on an isolated reference subset' {
        $before = (Get-FileHash -LiteralPath $manifestFile).Hash
        $run = Prepare-Mini
        Expect ($run.ExitCode -eq 0 -and (Get-FileHash -LiteralPath $manifestFile).Hash -eq $before)
    }
    Check 'an exact previously recorded patch revision can be upgraded' {
        [IO.File]::WriteAllText($target, "// prior owned revision`n" + $golden)
        $manifest = @(Get-Content -LiteralPath $manifestFile -Raw | ConvertFrom-Json)
        ($manifest | Where-Object Path -eq $relative).PatchedSHA256 = (Get-FileHash -LiteralPath $target).Hash
        $manifest | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath $manifestFile -Encoding utf8
        $run = Prepare-Mini
        Expect ($run.ExitCode -eq 0 -and (Get-FileHash -LiteralPath $target).Hash -eq $goldenHash)
    }
    Check 'unused incompatible packages are removed with a complete unchanged-version dependency closure' {
        $packageManifest = Get-Content -LiteralPath (Join-Path $destination 'Packages\manifest.json') -Raw | ConvertFrom-Json
        $packageLock = Get-Content -LiteralPath (Join-Path $destination 'Packages\packages-lock.json') -Raw | ConvertFrom-Json
        $originalLock = Get-Content -LiteralPath (Join-Path $source 'Packages\packages-lock.json') -Raw | ConvertFrom-Json
        foreach ($removed in @('com.unity.ads','com.unity.shadergraph')) {
            Expect (!$packageManifest.dependencies.PSObject.Properties[$removed] -and !$packageLock.dependencies.PSObject.Properties[$removed])
        }
        foreach ($package in $packageLock.dependencies.PSObject.Properties) {
            Expect ($package.Value.version -eq $originalLock.dependencies.PSObject.Properties[$package.Name].Value.version)
            foreach ($dependency in $package.Value.dependencies.PSObject.Properties) {
                Expect ($null -ne $packageLock.dependencies.PSObject.Properties[$dependency.Name])
            }
        }
        foreach ($dependency in $packageManifest.dependencies.PSObject.Properties) {
            Expect ($packageLock.dependencies.PSObject.Properties[$dependency.Name].Value.depth -eq 0)
        }
    }
    Check 'unrecorded package manifest edits are rejected and preserved' {
        $packagePath = Join-Path $destination 'Packages\manifest.json'
        $packageGolden = [IO.File]::ReadAllText($packagePath)
        try {
            [IO.File]::WriteAllText($packagePath, $packageGolden + "`n ")
            $before = (Get-FileHash -LiteralPath $packagePath).Hash
            $run = Prepare-Mini
            Expect ($run.ExitCode -ne 0 -and (Get-FileHash -LiteralPath $packagePath).Hash -eq $before)
        } finally { [IO.File]::WriteAllText($packagePath, $packageGolden, [Text.UTF8Encoding]::new($false)) }
    }
    Check 'unrecorded user edits are rejected and preserved' {
        [IO.File]::WriteAllText($target, $golden + "`n// user edit")
        $before = (Get-FileHash -LiteralPath $target).Hash
        $manifestBefore = (Get-FileHash -LiteralPath $manifestFile).Hash
        $run = Prepare-Mini
        Expect ($run.ExitCode -ne 0 -and (Get-FileHash -LiteralPath $target).Hash -eq $before -and (Get-FileHash -LiteralPath $manifestFile).Hash -eq $manifestBefore)
        [IO.File]::WriteAllText($target, $golden)
    }
    Check 'a changed reference cannot authorize an old patch overwrite' {
        $sourceFile = Join-Path $source $relative
        [IO.File]::WriteAllText($sourceFile, "// changed reference`n" + [IO.File]::ReadAllText($sourceFile))
        $before = (Get-FileHash -LiteralPath $target).Hash
        $run = Prepare-Mini
        Expect ($run.ExitCode -ne 0 -and (Get-FileHash -LiteralPath $target).Hash -eq $before)
    }
} finally {
    if (Test-Path -LiteralPath $fixture) { Remove-Item -LiteralPath $fixture -Recurse -Force }
}
$failures = @($results | Where-Object { !$_.Passed }).Count
[pscustomobject]@{GeneratedUtc=[DateTime]::UtcNow.ToString('o');Checks=$results.Count;Failures=$failures;Scope='Real Prepare-Port against a temporary reference subset; original project and working Game not written';Results=@($results)} | ConvertTo-Json -Depth 7 | Set-Content -LiteralPath (Join-Path $root 'Reports\preparation-guard-tests.json') -Encoding utf8
if ($failures -gt 0) { exit 1 }
