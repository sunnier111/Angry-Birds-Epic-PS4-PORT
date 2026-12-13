#requires -Version 5.1
<#
Uploads the port to a PS4 running GoldHEN's FTP server and verifies the transfer.
Does not install the package: the console's package installer still has to be confirmed
on screen. Prefix is a separate prerequisite - see docs/PREFIX.md.

  .\Tools\Install-Port.ps1 -ConsoleHost 192.168.100.212
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$ConsoleHost,
    [int]$FtpPort = 2121,
    [string]$PackagePath,
    [string]$ProfilePath,
    [switch]$SkipHashCheck
)

$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
if (!$PackagePath) { $PackagePath = Join-Path $root 'Artifacts\AngryBirdsEpic-PS4-OnePkg-29.pkg' }
if (!$ProfilePath) { $ProfilePath = Join-Path $root 'Artifacts\epic-port-bundled.profile' }

$expected = @{
    'AngryBirdsEpic-PS4-OnePkg-29.pkg' = 'B728C664BC695426701D52EDA0D1A8B6EBD8B2EA87A7799B9D790E2A8C9F5377'
}

foreach ($file in @($PackagePath, $ProfilePath)) {
    if (!(Test-Path -LiteralPath $file -PathType Leaf)) { throw "Missing local file: $file" }
}
$pkgName = Split-Path $PackagePath -Leaf
if (!$SkipHashCheck -and $expected.ContainsKey($pkgName)) {
    Write-Host "Hashing $pkgName ..."
    $actual = (Get-FileHash -LiteralPath $PackagePath -Algorithm SHA256).Hash
    if ($actual -ne $expected[$pkgName]) { throw "SHA-256 mismatch for $pkgName`: $actual" }
    Write-Host '  digest OK'
}

function Send-FtpFile([string]$LocalPath, [string]$RemotePath) {
    $size = (Get-Item -LiteralPath $LocalPath).Length
    $uri = [Uri]("ftp://{0}:{1}{2}" -f $ConsoleHost, $FtpPort, $RemotePath)
    $request = [Net.FtpWebRequest]::Create($uri)
    $request.Method = [Net.WebRequestMethods+Ftp]::UploadFile
    $request.UseBinary = $true
    $request.UsePassive = $true
    $request.Timeout = 60000
    $request.ReadWriteTimeout = 600000
    $request.Credentials = New-Object Net.NetworkCredential('anonymous', 'anonymous@')
    # Ensure the remote directory exists; GoldHEN FTP ignores an existing directory.
    $dir = [Net.FtpWebRequest]::Create([Uri]("ftp://{0}:{1}{2}" -f $ConsoleHost, $FtpPort, ($RemotePath -replace '/[^/]+$', '')))
    $dir.Method = [Net.WebRequestMethods+Ftp]::MakeDirectory
    $dir.UsePassive = $true
    $dir.Credentials = $request.Credentials
    try { $dir.GetResponse().Close() } catch { }

    $stream = $request.GetRequestStream()
    $input = [IO.File]::OpenRead($LocalPath)
    try {
        $buffer = New-Object byte[] (1MB)
        $sent = 0
        $next = 0
        while (($read = $input.Read($buffer, 0, $buffer.Length)) -gt 0) {
            $stream.Write($buffer, 0, $read)
            $sent += $read
            if ($sent -ge $next) {
                Write-Host ("  {0,6:N0} / {1:N0} MB" -f ($sent / 1MB), ($size / 1MB))
                $next = $sent + 128MB
            }
        }
    } finally {
        $input.Dispose()
        $stream.Dispose()
    }
    $response = $request.GetResponse()
    $response.Close()
    return $sent
}

function Get-RemoteSize([string]$RemotePath) {
    $request = [Net.FtpWebRequest]::Create([Uri]("ftp://{0}:{1}{2}" -f $ConsoleHost, $FtpPort, $RemotePath))
    $request.Method = [Net.WebRequestMethods+Ftp]::GetFileSize
    $request.UsePassive = $true
    $request.Credentials = New-Object Net.NetworkCredential('anonymous', 'anonymous@')
    return $request.GetResponse().ContentLength
}

Write-Host "Console: ftp://${ConsoleHost}:$FtpPort"
Write-Host "Package: $pkgName"
$sent = Send-FtpFile $PackagePath "/data/pkg/$pkgName"
$remote = Get-RemoteSize "/data/pkg/$pkgName"
if ($remote -ne $sent) { throw "Package size on console ($remote) differs from uploaded bytes ($sent)" }
Write-Host "  on console: $remote bytes"

Write-Host 'Profile: epic-port-bundled.profile'
$profileSent = Send-FtpFile $ProfilePath '/data/prospero-win/profiles/epic-port-bundled.profile'
$profileRemote = Get-RemoteSize '/data/prospero-win/profiles/epic-port-bundled.profile'
if ($profileRemote -ne $profileSent) { throw "Profile size on console ($profileRemote) differs from uploaded bytes ($profileSent)" }

Write-Host ''
Write-Host 'Files are on the console. Finish on the PS4:'
Write-Host '  Settings > Debug Settings > Game > Package Installer > Angry Birds Epic > Install'
Write-Host '  Then start the "Angry Birds Epic" tile from the XMB.'
Write-Host ''
Write-Host 'Still required: a complete Wine prefix at /data/prospero-win/prefixes/epic-port-lab'
Write-Host '(see docs/PREFIX.md). Without it the app installs but does not start.'
