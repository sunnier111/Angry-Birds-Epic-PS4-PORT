#requires -Version 5.1
<#
Uploads the two port packages to a PS4 running GoldHEN's FTP server and verifies both
transfers. Does not install them: the console's package installer still has to be confirmed
on screen, and the setup app has to be started once before the game.

  .\Tools\Install-Port.ps1 -ConsoleHost 192.168.100.212
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$ConsoleHost,
    [int]$FtpPort = 2121,
    [string[]]$PackagePath,
    [switch]$SkipHashCheck
)

$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
if (!$PackagePath) {
    $PackagePath = @(
        (Join-Path $root 'Artifacts\AngryBirdsEpic-PS4-Game.pkg'),
        (Join-Path $root 'Artifacts\EpicPort-Setup.pkg')
    )
}

$expected = @{
    'AngryBirdsEpic-PS4-Game.pkg' = 'A26AFF31D37499C3EBD7160E17963145956D0B67F2D4F93D90DBD6219889A03F'
    'EpicPort-Setup.pkg'          = '4E14C4D9B3811750925BD0F1159BCF7BDFFB2654B51F0B2DCF208C25C7274C8A'
}

foreach ($file in $PackagePath) {
    if (!(Test-Path -LiteralPath $file -PathType Leaf)) { throw "Missing local file: $file" }
    $name = Split-Path $file -Leaf
    if ($SkipHashCheck -or !$expected.ContainsKey($name)) { continue }
    Write-Host "Hashing $name ..."
    $actual = (Get-FileHash -LiteralPath $file -Algorithm SHA256).Hash
    if ($actual -ne $expected[$name]) { throw "SHA-256 mismatch for $name`: $actual" }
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
                Write-Host (("  {0,6:N0} / {1:N0} MB") -f ($sent / 1MB), ($size / 1MB))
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
foreach ($file in $PackagePath) {
    $name = Split-Path $file -Leaf
    Write-Host "Package: $name"
    $sent = Send-FtpFile $file "/data/pkg/$name"
    $remote = Get-RemoteSize "/data/pkg/$name"
    if ($remote -ne $sent) { throw "Size of $name on console ($remote) differs from uploaded bytes ($sent)" }
    Write-Host "  on console: $remote bytes"
}

Write-Host ''
Write-Host 'Both packages are on the console. Finish on the PS4, in this order:'
Write-Host '  1. Settings > Debug Settings > Game > Package Installer > Epic Port Setup > Install'
Write-Host '  2. Start the "Epic Port Setup" tile once and wait for it to return to the XMB.'
Write-Host '     It unpacks the Wine prefix and installs the runtime profile.'
Write-Host '  3. Settings > Debug Settings > Game > Package Installer > Angry Birds Epic > Install'
Write-Host '  4. Start the "Angry Birds Epic" tile.'
