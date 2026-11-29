[CmdletBinding()]
param([Parameter(Mandatory)][string]$UnityEditorPath)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$game = Join-Path $root 'Game'
$editor = Get-Item -LiteralPath $UnityEditorPath
if ($editor.VersionInfo.ProductVersion -notmatch '^2021\.3\.6f1(?:_[0-9a-fA-F]+)?$') { throw 'Requires the pinned Unity editor.' }
$data = Join-Path $editor.DirectoryName 'Data'
$dotnet = Join-Path $data 'NetCoreRuntime\dotnet.exe'
$compiler = Join-Path $data 'DotNetSdkRoslyn\csc.dll'
$responses = @(Get-ChildItem -LiteralPath (Join-Path $game 'Library\Bee\artifacts') -Recurse -File -Filter 'Assembly-CSharp.rsp')
if ($responses.Count -ne 1) { throw 'Requires exactly one cached Unity compilation graph; run Unity import first.' }
$responseDirectory = $responses[0].DirectoryName
$output = Join-Path $root ('Artifacts\UnityAssemblyCompile-' + [guid]::NewGuid().ToString('N'))
[IO.Directory]::CreateDirectory($output) | Out-Null
$sourceLock = Get-Content -LiteralPath 'C:\Users\brun1\Downloads\EpicPCv2.0.0-decomp\Packages\packages-lock.json' -Raw | ConvertFrom-Json
$currentLock = Get-Content -LiteralPath (Join-Path $game 'Packages\packages-lock.json') -Raw | ConvertFrom-Json
$removedAssemblies = [Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
foreach ($package in $sourceLock.dependencies.PSObject.Properties) {
    if ($currentLock.dependencies.PSObject.Properties[$package.Name]) { continue }
    $cache = Join-Path $game ('Library\PackageCache\' + $package.Name + '@' + $package.Value.version)
    if (!(Test-Path -LiteralPath $cache)) { throw "Missing package provenance: $cache" }
    foreach ($definition in Get-ChildItem -LiteralPath $cache -Recurse -File -Filter '*.asmdef') {
        $assembly = Get-Content -LiteralPath $definition.FullName -Raw | ConvertFrom-Json
        [void]$removedAssemblies.Add($assembly.name + '.ref.dll')
        [void]$removedAssemblies.Add($assembly.name + '.dll')
    }
}
$results = [Collections.Generic.List[object]]::new()
$assemblyNames = @('Assembly-CSharp-firstpass','Assembly-CSharp','Assembly-CSharp-Editor')
Push-Location -LiteralPath $game
try {
    foreach ($name in $assemblyNames) {
        $sourceResponse = Join-Path $responseDirectory ($name + '.rsp')
        $excluded = [Collections.Generic.List[string]]::new()
        $lines = foreach ($line in Get-Content -LiteralPath $sourceResponse) {
            if ($line -match '^-out:') { '-out:"' + (Join-Path $output ($name + '.dll')) + '"'; continue }
            if ($line -match '^-refout:') { '-refout:"' + (Join-Path $output ($name + '.ref.dll')) + '"'; continue }
            if ($line -match '^-r:"(.+)"$') {
                $reference = $Matches[1]
                $fileName = [IO.Path]::GetFileName($reference)
                if ($removedAssemblies.Contains($fileName)) { $excluded.Add($reference); continue }
                if ($fileName -in @($assemblyNames | ForEach-Object { $_ + '.ref.dll' })) {
                    '-r:"' + (Join-Path $output $fileName) + '"'; continue
                }
            }
            $line
        }
        $responsePath = Join-Path $output ($name + '.rsp')
        [IO.File]::WriteAllLines($responsePath, [string[]]$lines, [Text.UTF8Encoding]::new($false))
        $log = Join-Path $output ($name + '.log')
        & $dotnet exec $compiler /nostdlib /noconfig ('@' + $responsePath) *> $log
        $exitCode = $LASTEXITCODE
        $results.Add([pscustomobject]@{Assembly=$name;ExitCode=$exitCode;SourceResponse=$sourceResponse;SourceResponseSHA256=(Get-FileHash -LiteralPath $sourceResponse).Hash;ExcludedRemovedPackageReferences=@($excluded);Log=$log;Output=(Join-Path $output ($name + '.dll'))})
        Write-Output "$name compiler exit: $exitCode"
        if ($exitCode -ne 0) { Get-Content -LiteralPath $log -Tail 30; break }
    }
} finally {
    Pop-Location
    $report = [pscustomobject]@{GeneratedUtc=[DateTime]::UtcNow.ToString('o');UnityEditor=$UnityEditorPath;Output=$output;Results=@($results);Succeeded=($results.Count -eq 3 -and @($results | Where-Object ExitCode -ne 0).Count -eq 0);Scope='Standalone C# compilation using Unity-generated response files and bundled compiler. Removed-package assembly references excluded according to package asmdefs. Outputs isolated from Unity cache. No Unity import, asset serialization, player build, gameplay or PS4 execution.'}
    $report | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath (Join-Path $root 'Reports\unity-assembly-compile.json') -Encoding utf8
}
if (!$report.Succeeded) { exit 1 }
