#requires -Version 5.1
<#
Copies the console's Wine prefix into Artifacts\prefix-source, which is what
Tools\Build-StandaloneLauncherPkg.ps1 packs into the PKG. Read-only on the console.

  .\Tools\Pull-ConsolePrefix.ps1 -ConsoleHost 192.168.100.212
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$ConsoleHost,
    [int]$FtpPort = 2121,
    [string]$Destination,
    [string]$RemotePrefix = '/data/prospero-win/prefixes/epic-port-lab'
)

$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
if (!$Destination) { $Destination = Join-Path $root 'Artifacts\prefix-source' }
if (Test-Path -LiteralPath $Destination) { throw "Refusing to overwrite $Destination" }

# Player files ship in /app0 already; runtime state and the player's saves must not ship.
$excluded = @('/drive_c/Games', '/.wineserver', '/drive_c/users/prospero/AppData/LocalLow', '/dosdevices')
$credentials = New-Object Net.NetworkCredential('anonymous', 'anonymous@')
$ftpBase = "ftp://{0}:{1}" -f $ConsoleHost, $FtpPort

function New-FtpRequest([string]$Path, [string]$Method) {
    $request = [Net.FtpWebRequest]::Create([Uri]($ftpBase + $Path))
    $request.Method = $Method
    $request.UseBinary = $true
    $request.UsePassive = $true
    $request.Credentials = $credentials
    $request.Timeout = 120000
    $request.ReadWriteTimeout = 300000
    return $request
}

function Get-RemoteLines([string]$Path) {
    $response = (New-FtpRequest $Path ([Net.WebRequestMethods+Ftp]::ListDirectoryDetails)).GetResponse()
    $reader = New-Object IO.StreamReader($response.GetResponseStream())
    $text = $reader.ReadToEnd()
    $reader.Dispose()
    $response.Close()
    if (!$text) { return @() }
    return @($text -split "`r?`n" | Where-Object { $_ -and $_.Trim() })
}

function Save-RemoteFile([string]$Path, [string]$LocalPath) {
    $request = New-FtpRequest $Path ([Net.WebRequestMethods+Ftp]::DownloadFile)
    $response = $request.GetResponse()
    $target = [IO.File]::Create($LocalPath)
    try { $response.GetResponseStream().CopyTo($target) } finally { $target.Dispose(); $response.Close() }
}

$script:files = 0
$script:bytes = 0
$script:failures = New-Object System.Collections.ArrayList

function Copy-RemoteTree([string]$RemotePath, [string]$Relative) {
    $lines = Get-RemoteLines $RemotePath
    foreach ($line in $lines) {
        $parts = $line -split '\s+', 9
        if ($parts.Count -lt 9) { continue }
        $name = $parts[8]
        if ($name -eq '.' -or $name -eq '..') { continue }
        # Colons are drive links inside dosdevices; Windows cannot name a local file that way.
        if ($name.Contains(':')) { continue }
        $childRelative = "$Relative/$name"
        if ($excluded -contains $childRelative) { continue }
        $childRemote = "$RemotePath/$name"
        $childLocal = Join-Path $Destination ($childRelative.TrimStart('/') -replace '/', '\')
        if ($parts[0].StartsWith('d')) {
            [IO.Directory]::CreateDirectory($childLocal) | Out-Null
            Copy-RemoteTree $childRemote $childRelative
        } else {
            [IO.Directory]::CreateDirectory((Split-Path -Parent $childLocal)) | Out-Null
            try {
                Save-RemoteFile $childRemote $childLocal
                $script:files++
                $script:bytes += (Get-Item -LiteralPath $childLocal).Length
            } catch {
                [void]$script:failures.Add($childRemote)
            }
        }
    }
}

Write-Host "Pulling $RemotePrefix -> $Destination"
[IO.Directory]::CreateDirectory($Destination) | Out-Null
Copy-RemoteTree $RemotePrefix ''

# The runtime recreates the drive links from this file, so pack it explicitly.
$dosDevices = Join-Path $Destination 'dosdevices'
[IO.Directory]::CreateDirectory($dosDevices) | Out-Null
Save-RemoteFile "$RemotePrefix/dosdevices/.pw-symlinks" (Join-Path $dosDevices '.pw-symlinks')
$script:files++
$script:bytes += (Get-Item -LiteralPath (Join-Path $dosDevices '.pw-symlinks')).Length

Write-Host ("Copied {0} files, {1:N0} bytes" -f $script:files, $script:bytes)
Write-Host "Excluded: $($excluded -join ', ')"
if ($script:failures.Count) {
    Write-Host "FAILED ($($script:failures.Count)):"
    $script:failures | Select-Object -First 20 | ForEach-Object { Write-Host "  $_" }
    exit 1
}
