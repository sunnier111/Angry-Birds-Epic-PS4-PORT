[CmdletBinding()]
param([string]$HostAddress, [int]$Port = 0, [int]$TimeoutMs = 3000)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$target = Get-Content -LiteralPath (Join-Path $root 'Config\target.json') -Raw | ConvertFrom-Json
if (!$HostAddress) { $HostAddress = $target.consoleHost }
if ($Port -eq 0) { $Port = $target.ftpPort }
if ($TimeoutMs -lt 100 -or $TimeoutMs -gt 10000) { throw 'Timeout must be between 100 and 10000 ms.' }
$client = [Net.Sockets.TcpClient]::new()
$exitCode = 1
try {
    $task = $client.ConnectAsync($HostAddress, $Port)
    if (!$task.Wait($TimeoutMs)) { throw "Connection timed out after $TimeoutMs ms" }
    $stream = $client.GetStream()
    $stream.ReadTimeout = $TimeoutMs
    $buffer = [byte[]]::new(2048)
    $count = $stream.Read($buffer, 0, $buffer.Length)
    $banner = [Text.Encoding]::ASCII.GetString($buffer, 0, $count)
    $isFtp = $banner -match '^220[ -]'
    $report = [pscustomobject]@{
        GeneratedUtc=[DateTime]::UtcNow.ToString('o'); Host=$HostAddress; Port=$Port
        Connected=$true; FtpGreeting=$isFtp; Banner=$banner.Trim()
        Observation='Only a TCP connection and server greeting. No login, file listing, upload, or installation.'
    }
    $exitCode = if ($isFtp) { 0 } else { 1 }
} catch {
    $report = [pscustomobject]@{
        GeneratedUtc=[DateTime]::UtcNow.ToString('o'); Host=$HostAddress; Port=$Port
        Connected=$false; Error=$_.Exception.GetBaseException().Message
        Observation='Connection failed; console reachability and FTP service are unverified.'
    }
} finally { $client.Dispose() }
[IO.Directory]::CreateDirectory((Join-Path $root 'Reports')) | Out-Null
$report | ConvertTo-Json -Depth 4 | Set-Content -LiteralPath (Join-Path $root 'Reports\console-probe.json') -Encoding utf8
$report | ConvertTo-Json -Depth 4
exit $exitCode
