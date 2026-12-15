[CmdletBinding()]
param(
    # Game: player + runtime + profile (no prefix). Setup: prefix + profile (no player).
    [ValidateSet('Game', 'Setup')][string]$Mode = 'Game',
    [string]$PackagePath,
    [string]$GameBuildPath,
    [string]$IconPath,
    [string]$PrefixSourcePath
)

$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$config = Get-Content -LiteralPath (Join-Path $root 'Config\orbis-win.json') -Raw | ConvertFrom-Json
$runtimePackage = Join-Path $root 'Toolchains\orbis-win-runtime\IV0000-GLDS10043_00-GLDS100430000000.pkg'
if (!$GameBuildPath) { $GameBuildPath = Join-Path $root 'Game\Builds\WindowsLab' }
if (!$PrefixSourcePath) { $PrefixSourcePath = Join-Path $root 'Artifacts\prefix-source' }
$includePlayer = $Mode -eq 'Game'
$includePrefix = $Mode -eq 'Setup'
$title = if ($includePlayer) { 'Angry Birds Epic' } else { 'Epic Port Setup' }
$titleId = if ($includePlayer) { 'ABEP00001' } else { 'ABEP00002' }
$contentId = if ($includePlayer) { 'IV0000-ABEP00001_00-ABEPICPORT000001' } else { 'IV0000-ABEP00002_00-ABEPICPORT000002' }
# Higher than any installed copy so the package installer replaces it instead of refusing.
$appVersion = if ($includePlayer) { '01.02' } else { '01.03' }
if (!$PackagePath) {
    $PackagePath = Join-Path $root $(if ($includePlayer) { 'Artifacts\AngryBirdsEpic-PS4-Game.pkg' } else { 'Artifacts\EpicPort-Setup.pkg' })
}

$PackagePath = [IO.Path]::GetFullPath($PackagePath)
$artifacts = [IO.Path]::GetFullPath((Join-Path $root 'Artifacts')).TrimEnd('\') + '\'
if (!$PackagePath.StartsWith($artifacts, [StringComparison]::OrdinalIgnoreCase)) { throw 'Keep the private PKG under Artifacts.' }
if (Test-Path -LiteralPath $PackagePath) { throw "Refusing to overwrite package: $PackagePath" }
if (!$IconPath) { $IconPath = Join-Path $root 'Artifacts\AngryBirdsEpic-PS4-AppIcon.png' }
$IconPath = [IO.Path]::GetFullPath($IconPath)
if (!$IconPath.StartsWith($artifacts, [StringComparison]::OrdinalIgnoreCase)) { throw 'Keep the private package icon under Artifacts.' }
if (!(Test-Path -LiteralPath $IconPath -PathType Leaf)) { throw "The private package icon source is missing: $IconPath" }
$GameBuildPath = [IO.Path]::GetFullPath($GameBuildPath)
if (!$GameBuildPath.StartsWith([IO.Path]::GetFullPath((Join-Path $root 'Game\Builds')).TrimEnd('\') + '\', [StringComparison]::OrdinalIgnoreCase)) {
    throw 'The game input must stay under Game\Builds.'
}

$playerFiles = @()
$prefixFiles = @()
if ($includePlayer) {
    $buildReport = $null
    foreach ($receiptFile in (Get-ChildItem -LiteralPath (Join-Path $root 'Reports') -Filter 'build-WindowsLab-*.json' -File |
            Sort-Object LastWriteTimeUtc -Descending)) {
        try { $candidate = Get-Content -LiteralPath $receiptFile.FullName -Raw | ConvertFrom-Json } catch { continue }
        if ($candidate.Target -eq 'WindowsLab' -and $candidate.Status -eq 'built' -and $candidate.ExitCode -eq 0) {
            $buildReport = $candidate
            break
        }
    }
    if (!$buildReport) { throw 'No successful WindowsLab build receipt is available.' }
    if (!(Test-Path -LiteralPath $GameBuildPath -PathType Container)) { throw "WindowsLab build is missing: $GameBuildPath" }

    $required = @(
        'EpicPortLab.exe', 'UnityPlayer.dll', 'EpicPortLab_Data\globalgamemanagers',
        'EpicPortLab_Data\Managed\Assembly-CSharp.dll', 'MonoBleedingEdge\EmbedRuntime\mono-2.0-bdwgc.dll'
    )
    foreach ($relative in $required) {
        $file = Join-Path $GameBuildPath $relative
        if (!(Test-Path -LiteralPath $file -PathType Leaf) -or (Get-Item -LiteralPath $file).Length -eq 0) {
            throw "WindowsLab build is incomplete: $relative"
        }
    }
    $playerFiles = @(Get-ChildItem -LiteralPath $GameBuildPath -Recurse -File)
    if ($playerFiles.Count -lt 700) { throw "Unexpectedly small WindowsLab build: $($playerFiles.Count) files." }
    $exe = [IO.File]::ReadAllBytes((Join-Path $GameBuildPath 'EpicPortLab.exe'))
    if ($exe.Length -lt 256 -or $exe[0] -ne 0x4d -or $exe[1] -ne 0x5a) { throw 'EpicPortLab.exe is not a PE file.' }
    $peOffset = [BitConverter]::ToInt32($exe, 0x3c)
    if ($peOffset -lt 64 -or $peOffset + 6 -ge $exe.Length -or
        [BitConverter]::ToUInt16($exe, $peOffset + 4) -ne 0x8664) { throw 'EpicPortLab.exe is not an x86_64 Windows player.' }
}

if ($includePrefix) {
    $PrefixSourcePath = [IO.Path]::GetFullPath($PrefixSourcePath)
    if (!(Test-Path -LiteralPath $PrefixSourcePath -PathType Container)) {
        throw "The Wine prefix source is missing: $PrefixSourcePath - run Tools\Pull-ConsolePrefix.ps1 first."
    }
    $prefixRequired = @(
        'system.reg', 'user.reg', 'userdef.reg', 'dosdevices\.pw-symlinks',
        'drive_c\windows\system32\ntdll.dll', 'drive_c\windows\syswow64\ntdll.dll',
        'drive_c\users\prospero'
    )
    foreach ($relative in $prefixRequired) {
        if (!(Test-Path -LiteralPath (Join-Path $PrefixSourcePath $relative))) { throw "The Wine prefix source is incomplete: $relative" }
    }
    if (Test-Path -LiteralPath (Join-Path $PrefixSourcePath 'drive_c\Games\EpicPortLab')) {
        throw 'The prefix source must not carry the player: it ships in the game package.'
    }
    if (Test-Path -LiteralPath (Join-Path $PrefixSourcePath 'drive_c\users\prospero\AppData\LocalLow')) {
        throw 'The prefix source must not carry a player profile or saves.'
    }
    $prefixFiles = @(Get-ChildItem -LiteralPath $PrefixSourcePath -Recurse -File)
    if ($prefixFiles.Count -lt 1000) { throw "Unexpectedly small Wine prefix: $($prefixFiles.Count) files." }
}

$sdk = Join-Path $root 'Toolchains\OpenOrbis-llvm18\OpenOrbis\PS4Toolchain'
$tools = & (Join-Path $PSScriptRoot 'Get-OpenOrbisTools.ps1') -SdkRoot $sdk
$fself = Join-Path $sdk 'bin\windows\create-fself.exe'
$gp4Tool = Join-Path $sdk 'bin\windows\create-gp4.exe'
$pkgTool = Join-Path $sdk 'bin\windows\PkgTool.Core.dll'
$pkgToolOrigin = 'OpenOrbis toolchain bundled PkgTool.Core.dll'
$patchedPkgTool = Join-Path $root 'Artifacts\LibOrbisPkg-patched\PkgTool.Core.dll'
if (Test-Path -LiteralPath $patchedPkgTool -PathType Leaf) {
    $pkgTool = $patchedPkgTool
    $pkgToolOrigin = 'Local LibOrbisPkg source build with iterative PlayGo hash sizing fix'
}
foreach ($tool in @($fself, $gp4Tool, $pkgTool)) { if (!(Test-Path -LiteralPath $tool)) { throw "Missing package tool: $tool" } }
if (!$tools.SdkComplete -or !$tools.Clang -or !$tools.Linker) { throw 'OpenOrbis compiler/linker is incomplete.' }
if (!(Test-Path -LiteralPath $runtimePackage)) { throw 'The pinned Orbis-Win v0.0.9 package is missing.' }
if ((Get-FileHash -LiteralPath $runtimePackage -Algorithm SHA256).Hash.ToLowerInvariant() -ne $config.runtimeSHA256.ToLowerInvariant()) {
    throw 'Orbis-Win package hash differs from the pinned release.'
}

$stage = Join-Path $root ('Artifacts\AngryBirdsEpic-OnePkgBuild-' + [DateTime]::UtcNow.ToString('yyyyMMdd-HHmmss'))
if (Test-Path -LiteralPath $stage) { throw "Refusing to overwrite build stage: $stage" }
$gameRoot = Join-Path $stage 'EpicPortLab'
$runtimePath = Join-Path $stage 'orbiswin_runtime.elf'
$profilePath = Join-Path $stage 'profiles\epic-port-bundled.profile'
$source = Join-Path $PSScriptRoot 'StandaloneLauncher\main.cpp'
$object = Join-Path $stage 'launcher.o'
$elf = Join-Path $stage 'launcher.elf'
$boot = Join-Path $stage 'eboot.bin'
$icon = Join-Path $stage 'sce_sys\icon0.png'
$sfo = Join-Path $stage 'sce_sys\param.sfo'
$gp4 = Join-Path $stage 'Project.gp4'

$oldRollForward = $env:DOTNET_ROLL_FORWARD
$oldToolchain = $env:OO_PS4_TOOLCHAIN
$env:DOTNET_ROLL_FORWARD = 'Major'
$env:OO_PS4_TOOLCHAIN = $sdk
try {
    function Invoke-PkgTool([string[]]$Arguments) {
        & dotnet exec $pkgTool @Arguments
        if ($LASTEXITCODE -ne 0) { throw "PkgTool failed ($LASTEXITCODE): $($Arguments -join ' ')" }
    }
    function Add-Gp4DirectoryTree([System.Xml.XmlDocument]$Document, [System.Xml.XmlElement]$Parent, [string]$Path) {
        foreach ($directory in (Get-ChildItem -LiteralPath $Path -Directory)) {
            $node = $Document.CreateElement('dir')
            $node.SetAttribute('targ_name', $directory.Name)
            [void]$Parent.AppendChild($node)
            Add-Gp4DirectoryTree $Document $node $directory.FullName
        }
    }

    $runtimeValidation = @(& dotnet exec $pkgTool pkg_validate $runtimePackage 2>&1) -join "`n"
    if ($LASTEXITCODE -ne 0 -or $runtimeValidation -notmatch '\[OK\].*PKG Header Digest') { throw 'Pinned Orbis-Win package failed validation.' }
    Invoke-PkgTool @('pkg_makegp4', $runtimePackage, $stage)
    if (!(Test-Path -LiteralPath $gp4) -or !(Test-Path -LiteralPath (Join-Path $stage 'eboot.bin'))) { throw 'Could not extract the Orbis-Win package project.' }

    if ($includePlayer) {
        Move-Item -LiteralPath (Join-Path $stage 'eboot.bin') -Destination $runtimePath
        [IO.Directory]::CreateDirectory($gameRoot) | Out-Null
        foreach ($file in $playerFiles) {
            $relative = $file.FullName.Substring($GameBuildPath.Length + 1)
            $destination = Join-Path $gameRoot $relative
            [IO.Directory]::CreateDirectory((Split-Path $destination -Parent)) | Out-Null
            Copy-Item -LiteralPath $file.FullName -Destination $destination
        }
    } else {
        # Setup mode: fself builds eboot.bin below (same as Game mode).
        # Drop only the Wine payload (win/) from GP4 entries — files can stay on disk.
        # Keep all sce_module PRXs so kernel can exec the SELF.
    }
    if ($includePrefix) {
        $prefixStage = Join-Path $stage 'prefix'
        [IO.Directory]::CreateDirectory($prefixStage) | Out-Null
        foreach ($file in $prefixFiles) {
            $relative = $file.FullName.Substring($PrefixSourcePath.Length + 1)
            $destination = Join-Path $prefixStage $relative
            [IO.Directory]::CreateDirectory((Split-Path $destination -Parent)) | Out-Null
            Copy-Item -LiteralPath $file.FullName -Destination $destination
        }
    }
    [IO.Directory]::CreateDirectory((Split-Path $profilePath -Parent)) | Out-Null
    $profileText = @'
; Private single-app profile for the bundled Orbis-Win runtime.
[application]
id = epic-port-bundled
name = Angry Birds Epic
executable = Z:\app0\EpicPortLab\EpicPortLab.exe
working_directory = Z:\app0\EpicPortLab
arguments = -force-d3d11 -job-worker-count 1 -epic-console -screen-fullscreen 0 -screen-width 1920 -screen-height 1080
dll_overrides = d3d8,d3d9,d3d10core,d3d11,dxgi=n
prefix = epic-port-lab
runtime = wine-wow64
architecture = pe64
graphics = dxvk

[display]
desktop = 1920x1080

[input]
mode = keyboard
mouse = none
keyboard_stick = left_stick
stick_up = up
stick_down = down
stick_left = left
stick_right = right
cross = enter
circle = escape
up = up
down = down
left = left
right = right
r1 = tab
triangle = space
l2 = h
options = escape
'@
    [IO.File]::WriteAllText($profilePath, $profileText.Trim() + "`n", [Text.UTF8Encoding]::new($false))
    # Same file the install guide tells users to upload; keep the shipped copy in sync.
    Copy-Item -LiteralPath $profilePath -Destination (Join-Path $root 'Artifacts\epic-port-bundled.profile') -Force

    # --- Compile, link, fself: both modes build their own SELF via fself.
    # Setup mode uses the same fself call as Game; only Content ID differs (in SFO).
    $compile = @('--target=x86_64-pc-freebsd12-elf', '-std=c++17', '-Oz', '-fPIC', '-funwind-tables',
        '-ffunction-sections', '-fdata-sections', '-c',
        '-isysroot', $sdk, '-isystem', (Join-Path $sdk 'include'), '-isystem', (Join-Path $sdk 'include\c++\v1'),
        '-o', $object, $source)
    & $tools.Clang @compile
    if ($LASTEXITCODE -ne 0) { throw "PS4 bootstrap compilation failed: $LASTEXITCODE" }
    $link = @('-flavor', 'gnu', '-m', 'elf_x86_64', '-pie', '--gc-sections', '--script',
        (Join-Path $sdk 'link.x'), '--eh-frame-hdr',
        ('-L' + (Join-Path $sdk 'lib')), $object, '-lSceSystemService', '-lc', '-lkernel', '-lc++',
        (Join-Path $sdk 'lib\crt1.o'), '-o', $elf)
    & $tools.Linker @link
    if ($LASTEXITCODE -ne 0) { throw "PS4 bootstrap linking failed: $LASTEXITCODE" }
    # --eboot writes a relative filename into the process CWD; -out is the OELF. Keep them distinct.
    $oelf = Join-Path $stage 'launcher.oelf'
    Push-Location -LiteralPath $stage
    try {
        & $fself "-in=$elf" "-out=$oelf" --eboot 'eboot.bin' --ptype fake
        if ($LASTEXITCODE -ne 0 -or !(Test-Path -LiteralPath $boot)) { throw 'Could not create the PS4 app bootstrap.' }
    } finally { Pop-Location }
    $bootMagic = [IO.File]::ReadAllBytes($boot)[0..3]
    if ($bootMagic[0] -ne 0x4f -or $bootMagic[1] -ne 0x15 -or $bootMagic[2] -ne 0x3d -or $bootMagic[3] -ne 0x1d) {
        throw 'The staged eboot.bin is an OELF, not a signed SELF.'
    }

    if (!$includePlayer) {
        # Setup package: drop the Wine payload (win/) from the extracted runtime.
        # Keep all sce_module PRXs — the kernel may expect them for SELF exec.
        Remove-Item -LiteralPath (Join-Path $stage 'win') -Recurse -Force -ErrorAction SilentlyContinue
    }

    Add-Type -AssemblyName PresentationCore
    Add-Type -AssemblyName WindowsBase
    $gameIcon = $IconPath
    $bitmap = [System.Windows.Media.Imaging.BitmapImage]::new()
    $bitmap.BeginInit(); $bitmap.CacheOption = [System.Windows.Media.Imaging.BitmapCacheOption]::OnLoad
    $bitmap.UriSource = [Uri]::new($gameIcon); $bitmap.EndInit(); $bitmap.Freeze()
    $scale = [System.Windows.Media.ScaleTransform]::new(512.0 / $bitmap.PixelWidth, 512.0 / $bitmap.PixelHeight)
    $scaled = [System.Windows.Media.Imaging.TransformedBitmap]::new($bitmap, $scale); $scaled.Freeze()
    $rgb = [System.Windows.Media.Imaging.FormatConvertedBitmap]::new($scaled, [System.Windows.Media.PixelFormats]::Bgr24, $null, 0); $rgb.Freeze()
    $frame = [System.Windows.Media.Imaging.BitmapFrame]::Create($rgb)
    $encoder = [System.Windows.Media.Imaging.PngBitmapEncoder]::new(); $encoder.Frames.Add($frame)
    $iconStream = [IO.File]::Create($icon)
    try { $encoder.Save($iconStream) } finally { $iconStream.Dispose() }
    $iconBytes = [IO.File]::ReadAllBytes($icon)
    if ($iconBytes.Length -lt 26) { throw 'The package icon PNG is truncated.' }
    $iconWidth = [uint32](([uint64]$iconBytes[16] * 16777216) + ([uint64]$iconBytes[17] * 65536) + ([uint64]$iconBytes[18] * 256) + [uint64]$iconBytes[19])
    $iconHeight = [uint32](([uint64]$iconBytes[20] * 16777216) + ([uint64]$iconBytes[21] * 65536) + ([uint64]$iconBytes[22] * 256) + [uint64]$iconBytes[23])
    if ($iconBytes[25] -ne 2 -or $iconWidth -ne 512 -or $iconHeight -ne 512) {
        throw 'The package icon must be opaque RGB at 512x512.'
    }

    Invoke-PkgTool @('sfo_setentry', $sfo, 'TITLE', '--type', 'Utf8', '--maxsize', '128', '--value', $title)
    Invoke-PkgTool @('sfo_setentry', $sfo, 'TITLE_ID', '--type', 'Utf8', '--maxsize', '12', '--value', $titleId)
    Invoke-PkgTool @('sfo_setentry', $sfo, 'CONTENT_ID', '--type', 'Utf8', '--maxsize', '48', '--value', $contentId)
    Invoke-PkgTool @('sfo_setentry', $sfo, 'APP_VER', '--type', 'Utf8', '--maxsize', '8', '--value', $appVersion)
    # ATTRIBUTE=0 matches the pinned Orbis-Win runtime package, which is the app that
    # already writes /data/prospero-win; the klog shows it launching with this value.
    Invoke-PkgTool @('sfo_setentry', $sfo, 'ATTRIBUTE', '--type', 'Int32', '--maxsize', '4', '--value', '0')
    $sfoText = @(Invoke-PkgTool @('sfo_listentries', $sfo)) -join "`n"
    foreach ($expected in @($titleId, $contentId, $title)) { if (!$sfoText.Contains($expected)) { throw "SFO is missing $expected" } }

    $xml = [Xml.XmlDocument]::new()
    $xml.PreserveWhitespace = $true
    $xml.Load($gp4)
    $package = $xml.SelectSingleNode('/psproject/volume/package')
    if (!$package) { throw 'The extracted runtime GP4 has no package metadata.' }
    $package.SetAttribute('content_id', $contentId)
    $filesNode = $xml.SelectSingleNode('/psproject/files')
    if (!$filesNode) { throw 'The extracted runtime GP4 has no file table.' }
    $runtimeEntry = $filesNode.SelectSingleNode("file[@targ_path='eboot.bin']")
    if (!$runtimeEntry) { throw 'The extracted runtime GP4 has no eboot entry.' }
    $runtimeEntry.SetAttribute('orig_path', 'eboot.bin')
    $runtimeEntry.SetAttribute('targ_path', 'eboot.bin')
    if ($includePlayer) {
        $runtimePayload = $xml.CreateElement('file')
        $runtimePayload.SetAttribute('targ_path', 'orbiswin_runtime.elf')
        $runtimePayload.SetAttribute('orig_path', 'orbiswin_runtime.elf')
        [void]$filesNode.AppendChild($runtimePayload)
    }
    foreach ($file in $playerFiles) {
        $relative = 'EpicPortLab/' + $file.FullName.Substring($GameBuildPath.Length + 1).Replace('\', '/')
        $entry = $xml.CreateElement('file')
        $entry.SetAttribute('targ_path', $relative)
        $entry.SetAttribute('orig_path', $relative)
        [void]$filesNode.AppendChild($entry)
    }
    foreach ($file in $prefixFiles) {
        $relative = 'prefix/' + $file.FullName.Substring($PrefixSourcePath.Length + 1).Replace('\', '/')
        $entry = $xml.CreateElement('file')
        $entry.SetAttribute('targ_path', $relative)
        $entry.SetAttribute('orig_path', $relative)
        [void]$filesNode.AppendChild($entry)
    }
    $profileEntry = $xml.CreateElement('file')
    $profileEntry.SetAttribute('targ_path', 'profiles/epic-port-bundled.profile')
    $profileEntry.SetAttribute('orig_path', 'profiles/epic-port-bundled.profile')
    [void]$filesNode.AppendChild($profileEntry)

    $rootDirectory = $xml.SelectSingleNode('/psproject/rootdir')
    if (!$rootDirectory) { throw 'The extracted runtime GP4 has no directory table.' }
    if (!$includePlayer) {
        # The setup package does not run the runtime, so its 414 MB Wine payload is dropped.
        foreach ($entry in @($filesNode.SelectNodes("file[starts-with(@targ_path,'win/')]"))) { [void]$filesNode.RemoveChild($entry) }
        $winDirectory = $rootDirectory.SelectSingleNode("dir[@targ_name='win']")
        if ($winDirectory) { [void]$rootDirectory.RemoveChild($winDirectory) }
    }
    $directories = @('profiles')
    if ($includePlayer) { $directories = @('EpicPortLab') + $directories }
    if ($includePrefix) { $directories = @('prefix') + $directories }
    foreach ($name in $directories) {
        if ($rootDirectory.SelectSingleNode("dir[@targ_name='$name']")) { throw "Unexpected existing GP4 directory: $name" }
        $node = $xml.CreateElement('dir')
        $node.SetAttribute('targ_name', $name)
        [void]$rootDirectory.AppendChild($node)
        Add-Gp4DirectoryTree $xml $node (Join-Path $stage $name)
    }
    $xml.Save($gp4)

    Invoke-PkgTool @('pkg_build', $gp4, $stage)
} finally {
    $env:DOTNET_ROLL_FORWARD = $oldRollForward
    $env:OO_PS4_TOOLCHAIN = $oldToolchain
}

$built = @(Get-ChildItem -LiteralPath $stage -Filter '*.pkg' -File)
if ($built.Count -ne 1) { throw "Expected one package in staging, found $($built.Count)." }
Move-Item -LiteralPath $built[0].FullName -Destination $PackagePath

$oldRollForward = $env:DOTNET_ROLL_FORWARD
$env:DOTNET_ROLL_FORWARD = 'Major'
try {
    $validation = @(& dotnet exec $pkgTool pkg_validate $PackagePath 2>&1) -join "`n"
    if ($LASTEXITCODE -ne 0 -or $validation -notmatch '\[OK\].*PKG Header Digest') { throw 'The generated package failed PkgTool validation.' }
    $outerEntries = @(& dotnet exec $pkgTool pkg_listentries $PackagePath 2>&1) -join "`n"
    if ($LASTEXITCODE -ne 0 -or $outerEntries -notmatch 'PARAM_SFO' -or $outerEntries -notmatch 'ICON0_PNG') { throw 'The generated package metadata is incomplete.' }
} finally { $env:DOTNET_ROLL_FORWARD = $oldRollForward }

$gp4Count = $xml.SelectNodes('/psproject/files/file').Count
$report = [ordered]@{
    GeneratedUtc = [DateTime]::UtcNow.ToString('o')
    Status = 'created-static-validation-passed-hardware-unverified'
    Mode = $Mode
    Package = $PackagePath
    Bytes = (Get-Item -LiteralPath $PackagePath).Length
    SHA256 = (Get-FileHash -LiteralPath $PackagePath -Algorithm SHA256).Hash
    Title = $title
    TitleId = $titleId
    ContentId = $contentId
    GameFiles = $playerFiles.Count
    IconSource = $IconPath
    IconSHA256 = (Get-FileHash -LiteralPath $IconPath -Algorithm SHA256).Hash
    RuntimeBundled = $includePlayer
    GameBundled = $includePlayer
    PrefixBundled = $includePrefix
    PrefixFiles = $prefixFiles.Count
    PrefixPayloadBytes = ($prefixFiles | Measure-Object -Property Length -Sum).Sum
    PrefixSource = if ($includePrefix) { $PrefixSourcePath } else { $null }
    EmbeddedRuntimeEntry = if ($includePlayer) { '/app0/orbiswin_runtime.elf' } else { $null }
    LaunchTarget = if ($includePlayer) { '/app0/EpicPortLab/EpicPortLab.exe' } else { $null }
    LaunchArguments = if ($includePlayer) { @('profile=epic-port-bundled') } else { @() }
    ManifestEntries = $gp4Count
    PackageTool = $pkgToolOrigin
    PackageToolPath = $pkgTool
    RequiresInstalledOrbisWinApp = $false
    RequiresExistingWinePrefix = !$includePrefix
    ProfileBundled = $true
    BootstrapExtractsPrefix = '/app0/prefix -> /data/prospero-win/prefixes/epic-port-lab (present only in the Setup package; never overwrites an existing prefix)'
    BootstrapInstallsProfile = '/app0/profiles/epic-port-bundled.profile -> /data/prospero-win/profiles/epic-port-bundled.profile (atomic replacement when different)'
    RequiredConsoleProfile = '/data/prospero-win/profiles/epic-port-bundled.profile'
    ProfileFileForConsole = Join-Path $root 'Artifacts\epic-port-bundled.profile'
    ProfileSHA256 = (Get-FileHash -LiteralPath $profilePath -Algorithm SHA256).Hash
    RequiredConsolePrefix = '/data/prospero-win/prefixes/epic-port-lab'
    ExistingGamePrefixIsReused = $true
    UsesZDriveApp0Path = $includePlayer
    UnityBuild = 'WindowsLab Mono x86_64; not a native PS4 Unity build'
    PackageValidation = 'PkgTool PKG digest and required outer metadata checks passed'
    HardwareLaunchVerified = $false
    Limitations = if ($includePlayer) {
        @(
            'The game package embeds the Windows player, the Orbis-Win runtime and the runtime profile, but no Wine prefix; the setup package installs that.',
            'The bootstrap uses sceSystemServiceLoadExec to run the embedded runtime SELF. A PS4 launch test is required to verify this chain and the Z:\app0 game path.'
        )
    } else {
        @(
            'The setup package carries the Wine prefix and the runtime profile only; it ships no player and no runtime and returns to the XMB when done.',
            'Its launcher unpacks the prefix into /data/prospero-win/prefixes/epic-port-lab, which writes outside the application sandbox. An existing prefix is left untouched, so saves survive reinstall.',
            'The bundled prefix carries no player profile or saves, and no drive_c/Games copy of the player.',
            'A PS4 run is required to verify the prefix unpack and the profile install.'
        )
    }
}
$reportPath = Join-Path $root $(if ($includePlayer) { 'Reports\one-pkg-game-build.json' } else { 'Reports\setup-pkg-build.json' })
$report | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath $reportPath -Encoding utf8
# Every build otherwise leaves a 0.4-2.2 GB staging tree behind in Artifacts.
Remove-Item -LiteralPath $stage -Recurse -Force
$report | ConvertTo-Json -Depth 6
