[CmdletBinding()]
param(
    [string]$Project = (Join-Path (Split-Path $PSScriptRoot -Parent) 'Game'),
    [string]$UnityEditorPath,
    [string]$SdkPath = $env:SCE_ORBIS_SDK_DIR,
    [string]$Output = (Join-Path (Split-Path $PSScriptRoot -Parent) 'Reports\preflight.json')
)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$targetFile = Join-Path $root 'Config\target.json'
$target = if (Test-Path -LiteralPath $targetFile) { Get-Content -LiteralPath $targetFile -Raw | ConvertFrom-Json } else { $null }
$Project = [IO.Path]::GetFullPath($Project)
$versionFile = Join-Path $Project 'ProjectSettings\ProjectVersion.txt'
$version = ((Get-Content -LiteralPath $versionFile | Select-Object -First 1) -split ': ',2)[1]
$editors = @()
foreach ($base in @('C:\Program Files\Unity\Hub\Editor', "$env:LOCALAPPDATA\Unity\Editor")) {
    if (Test-Path -LiteralPath $base) {
        $editors += @(Get-ChildItem -LiteralPath $base -Directory | ForEach-Object {
            $exe = Join-Path $_.FullName 'Editor\Unity.exe'
            if (Test-Path -LiteralPath $exe) { [pscustomobject]@{Version=$_.Name; Path=$exe} }
        })
    }
}
if (!$UnityEditorPath) {
    $match = $editors | Where-Object Version -eq $version | Select-Object -First 1
    if ($match) { $UnityEditorPath = $match.Path }
}
$toolchainBlockers = [Collections.Generic.List[string]]::new()
$editorPresent = $UnityEditorPath -and (Test-Path -LiteralPath $UnityEditorPath)
$editorVersion = $null
if ($editorPresent) { $editorVersion = (Get-Item -LiteralPath $UnityEditorPath).VersionInfo.ProductVersion }
if (!$editorPresent -or !$editorVersion -or !$editorVersion.StartsWith($version)) { $toolchainBlockers.Add("Missing Unity editor $version. An engine upgrade has not been validated.") }
$module = if ($editorPresent) { Join-Path (Split-Path $UnityEditorPath -Parent) 'Data\PlaybackEngines\PS4Support' } else { $null }
$modulePresent = $module -and (Test-Path -LiteralPath $module)
if (!$modulePresent) { $toolchainBlockers.Add('Missing PS4 build-support module for the pinned editor.') }
$sdkPresent = $SdkPath -and (Test-Path -LiteralPath $SdkPath)
if (!$sdkPresent) { $toolchainBlockers.Add('PS4 SDK path not supplied or not found. Set SCE_ORBIS_SDK_DIR.') }
$homebrewBlockers = [Collections.Generic.List[string]]::new()
$nativeTools = & (Join-Path $PSScriptRoot 'Get-OpenOrbisTools.ps1')
$ooSdk = $nativeTools.SdkRoot
$ooLocated = $nativeTools.SdkComplete
if ($target -and $target.targetMode -eq 'Homebrew') {
    if (!$ooLocated) { $homebrewBlockers.Add('OpenOrbis SDK is missing or incomplete; check Config/toolchain.json or OO_PS4_TOOLCHAIN.') }
    if (!$nativeTools.Clang) { $homebrewBlockers.Add('Missing clang; set llvmToolsDirectory in Config/toolchain.json.') }
    if (!$nativeTools.Linker) { $homebrewBlockers.Add('Missing LLD; set llvmToolsDirectory in Config/toolchain.json.') }
    if ($target.executionRoute -eq 'orbis-win-experimental') {
        $homebrewBlockers.Add('Selected orbis-win route has not run: WindowsLab, pinned runtime and matching complete Wine prefix are required. See Reports/orbis-win-preparation.json; native Unity PS4 support is not used by this route.')
    } else {
        $homebrewBlockers.Add('Unity-to-homebrew engine route is unresolved. OpenOrbis headers and native tools do not supply a Unity PS4 runtime/export backend.')
    }
}
$isHomebrew = $target -and $target.targetMode -eq 'Homebrew'
$activeBlockers = if ($isHomebrew) { @($homebrewBlockers) } else { @($toolchainBlockers) }
$files = @(Get-ChildItem -LiteralPath $Project -Recurse -File | Where-Object { $_.FullName -notmatch '\\(Library|Temp|Logs|obj|Builds)\\' })
$scripts = @($files | Where-Object Extension -eq '.cs')
$native = @($scripts | Select-String -Pattern '\[DllImport\("([^"]+)"' | ForEach-Object {
    [pscustomobject]@{File=$_.Path.Substring($Project.Length+1); Library=$_.Matches[0].Groups[1].Value}
} | Sort-Object File,Library -Unique)
$streaming = Join-Path $Project 'Assets\StreamingAssets\local'
$metadata = @(Get-Content -LiteralPath (Join-Path $streaming 'metadata.txt') | Where-Object { $_.Trim().Length -gt 0 } | ForEach-Object {
    $name = ($_ -split ':',2)[0]
    $path = Join-Path $streaming $name
    $found = Test-Path -LiteralPath $path -PathType Leaf
    [pscustomobject]@{File=$name; Exists=$found; Bytes=if($found){(Get-Item -LiteralPath $path).Length}else{$null}}
})
$scenePaths = @(Get-Content -LiteralPath (Join-Path $Project 'ProjectSettings\EditorBuildSettings.asset') | ForEach-Object {
    if ($_ -match '^\s+path: (.+)$') { $Matches[1] }
})
$duplicates = @($scenePaths | Group-Object | Where-Object Count -gt 1 | Select-Object Name,Count)
$missingScenes = @($scenePaths | Where-Object { !(Test-Path -LiteralPath (Join-Path $Project $_)) } | Select-Object -Unique)
$profilePath = Join-Path $Project 'Assets\EpicPort\Resources\EpicPort\ps4-input.json'
$profile = if (Test-Path -LiteralPath $profilePath) { Get-Content -LiteralPath $profilePath -Raw | ConvertFrom-Json } else { $null }
$result = [ordered]@{
    GeneratedUtc = [DateTime]::UtcNow.ToString('o')
    Project = $Project
    TargetConfiguration = $target
    RequiredUnity = $version
    InstalledEditors = $editors
    SelectedEditor = $UnityEditorPath
    SelectedEditorVersion = $editorVersion
    PS4BuildModule = [bool]$modulePresent
    PS4SdkLocated = [bool]$sdkPresent
    ToolchainBlockers = @($activeBlockers)
    UnityToolchainBlockers = @($toolchainBlockers)
    OpenOrbisLocated = [bool]$ooLocated
    NativeTools = $nativeTools
    HomebrewBlockers = @($homebrewBlockers)
    Files = $files.Count
    SourceScripts = $scripts.Count
    SceneAssets = @($files | Where-Object Extension -eq '.unity').Count
    BuildSceneEntries = $scenePaths.Count
    UniqueBuildScenes = @($scenePaths | Select-Object -Unique).Count
    DuplicateSceneEntries = $duplicates
    MissingScenes = $missingScenes
    MetadataEntries = $metadata.Count
    MissingLocalFiles = @($metadata | Where-Object { !$_.Exists })
    EmptyBundles = @($metadata | Where-Object { $_.File.EndsWith('.assetbundle') -and $_.Bytes -eq 0 } | ForEach-Object File)
    NativeDeclarations = $native
    PS4InputProfileVerified = [bool]($profile -and $profile.verifiedOnTarget)
    ProductWork = @(
        'Run import and full game compilation in the pinned editor.',
        'Validate every Resources-based asset provider; empty legacy bundle placeholders do not prove the content is missing.',
        'Validate controller bindings and replace prototype pointer navigation with contextual focus/target selection.',
        'Implement per-user PS4 save-data integration and validate interruption recovery; desktop temp/flush/replace writes are not a console save backend.',
        'Trace live native-service paths, configure console plugins, and test offline cold start.',
        'Integrate and test user, trophy, suspend/resume, disconnected controller, and system UI behavior using platform documentation.',
        'Measure frame times and memory on base PS4 hardware; 1080p/60 is a provisional target, not a measured result.'
    )
    Evidence = 'Static inventory only. This is not a Unity compilation, a PS4 build, or a certification result.'
}
[IO.Directory]::CreateDirectory((Split-Path ([IO.Path]::GetFullPath($Output)) -Parent)) | Out-Null
$result | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath $Output -Encoding utf8
Write-Output "Preflight written to $Output"
Write-Output "Active target blockers: $(@($activeBlockers).Count); OpenOrbis SDK found: $([bool]$ooLocated); scenes: $($scenePaths.Count)"
foreach ($blocker in $activeBlockers) { Write-Output "BLOCKED: $blocker" }
if (@($activeBlockers).Count -gt 0 -or $missingScenes.Count -gt 0 -or @($result.MissingLocalFiles).Count -gt 0) { exit 2 }
