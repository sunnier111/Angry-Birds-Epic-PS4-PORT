[CmdletBinding()]
param([string]$SdkRoot, [string]$LlvmToolsDirectory)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$configPath = Join-Path $root 'Config\toolchain.json'
$config = if (Test-Path -LiteralPath $configPath) { Get-Content -LiteralPath $configPath -Raw | ConvertFrom-Json } else { $null }
if (!$SdkRoot) { $SdkRoot = $env:OO_PS4_TOOLCHAIN }
if (!$SdkRoot -and $config) { $SdkRoot = $config.openOrbisRoot }
if ($SdkRoot -and ![IO.Path]::IsPathRooted($SdkRoot)) { $SdkRoot = Join-Path $root $SdkRoot }
if ($SdkRoot) { $SdkRoot = [IO.Path]::GetFullPath($SdkRoot) }
if (!$LlvmToolsDirectory -and $config) { $LlvmToolsDirectory = $config.llvmToolsDirectory }
$tools = @{}
foreach ($name in @('clang','lld','llvm-readobj')) {
    $path = if ($LlvmToolsDirectory) { Join-Path $LlvmToolsDirectory "$name.exe" } else { $null }
    if (!$path -or !(Test-Path -LiteralPath $path -PathType Leaf)) {
        $command = Get-Command $name -ErrorAction SilentlyContinue | Select-Object -First 1
        $path = if ($command) { $command.Source } else { $null }
    }
    $tools[$name] = $path
}
$missing = @()
foreach ($relative in @('include\orbis\Pad.h','include\c++\v1\vector','lib\libc.a','lib\libc++.a','lib\crt1.o','link.x')) {
    if (!$SdkRoot -or !(Test-Path -LiteralPath (Join-Path $SdkRoot $relative) -PathType Leaf)) { $missing += $relative }
}
[pscustomobject]@{
    SdkRoot=$SdkRoot; SdkComplete=($missing.Count -eq 0); MissingSdkFiles=$missing
    Clang=$tools['clang']; Linker=$tools['lld']; ReadObj=$tools['llvm-readobj']
    LinkerFlavor='gnu'; GlobalEnvironmentModified=$false
}
