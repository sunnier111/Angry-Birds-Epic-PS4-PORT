param([Parameter(Mandatory=$true)][string]$LogPath)
$ErrorActionPreference = 'Stop'
if (!(Test-Path -LiteralPath $LogPath -PathType Leaf)) { return }
$log = [IO.File]::ReadAllText($LogPath)
if ($log -match "Assertion failed on expression: 'wmiOpened'") {
    'Unity could not access WMI in this execution session.'
}
if ($log -match 'Timed-out after [0-9.]+s, waiting for channel:') {
    'Unity licensing IPC timed out in this execution session.'
}
if ($log -match 'Machine identification is invalid for current license\.') {
    'Unity fallback licensing rejected machine binding in this execution session; this does not establish the license state in the normal user session. Preserve the existing license.'
}
