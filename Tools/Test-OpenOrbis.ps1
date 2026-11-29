[CmdletBinding()]
param([string]$SdkRoot, [string]$LlvmToolsDirectory)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$tools = & (Join-Path $PSScriptRoot 'Get-OpenOrbisTools.ps1') -SdkRoot $SdkRoot -LlvmToolsDirectory $LlvmToolsDirectory
if (!$tools.SdkComplete -or !$tools.Clang -or !$tools.Linker -or !$tools.ReadObj) { throw 'SDK or LLVM tools are missing; inspect Get-OpenOrbisTools.ps1 output.' }
$sdk = $tools.SdkRoot
$output = Join-Path $root 'Artifacts\OpenOrbisAbi'
[IO.Directory]::CreateDirectory($output) | Out-Null
$source = Join-Path $root 'Tests\OpenOrbisAbi\probe.cpp'
$object = Join-Path $output 'probe.o'
$elf = Join-Path $output 'probe.elf'
$clang = $tools.Clang
$linker = $tools.Linker
$readobj = $tools.ReadObj
$compilerVersion = @(& $clang --version)
if ($LASTEXITCODE -ne 0) { throw 'Could not execute clang.' }
$linkerVersion = @(& $linker -flavor gnu --version)
if ($LASTEXITCODE -ne 0) { throw 'Could not execute LLD GNU driver.' }
$report = [ordered]@{
    GeneratedUtc=[DateTime]::UtcNow.ToString('o'); Tools=$tools
    CompilerVersion=$compilerVersion; LinkerVersion=$linkerVersion
    Target='x86_64-pc-freebsd12-elf'; SourceSHA256=(Get-FileHash -LiteralPath $source -Algorithm SHA256).Hash
    Compiled=$false; Linked=$false; Elf64X86=$false; RunOnTarget=$false
    UnityGameBuild=$false; Packaged=$false
}
$compileArguments = @('--target=x86_64-pc-freebsd12-elf','-std=c++17','-D_POSIX_C_SOURCE=200809L','-fPIC','-funwind-tables','-c',
    '-isysroot',$sdk,'-isystem',(Join-Path $sdk 'include'),'-isystem',(Join-Path $sdk 'include\c++\v1'),'-o',$object,$source)
$linkArguments = @('-flavor','gnu','-m','elf_x86_64','-pie','--script',(Join-Path $sdk 'link.x'),'--eh-frame-hdr',
    ('-L'+(Join-Path $sdk 'lib')),$object,'-lc','-lkernel','-lc++',(Join-Path $sdk 'lib\crt1.o'),'-o',$elf)
$report.CompileArguments = $compileArguments
$report.LinkArguments = $linkArguments
try {
    $compileLog = @(& $clang @compileArguments 2>&1 | ForEach-Object { $_.ToString() })
    $report.CompileExitCode = $LASTEXITCODE
    $report.CompileLog = $compileLog
    if ($LASTEXITCODE -ne 0) { throw 'Cross-compilation failed; see native-toolchain-check.json.' }
    $report.Compiled = $true
    $linkLog = @(& $linker @linkArguments 2>&1 | ForEach-Object { $_.ToString() })
    $report.LinkExitCode = $LASTEXITCODE
    $report.LinkLog = $linkLog
    if ($LASTEXITCODE -ne 0) { throw 'Cross-link failed; see native-toolchain-check.json.' }
    $report.Linked = $true
    $format = @(& $readobj --file-headers --needed-libs $elf 2>&1 | ForEach-Object { $_.ToString() })
    $report.FormatExitCode = $LASTEXITCODE
    $report.FormatLog = $format
    $formatText = $format -join "`n"
    $report.Elf64X86 = $LASTEXITCODE -eq 0 -and $formatText -match 'Format: elf64-x86-64' -and $formatText -match 'EM_X86_64'
    if (!$report.Elf64X86) { throw 'ELF target verification failed.' }
    $report.ElfSHA256 = (Get-FileHash -LiteralPath $elf -Algorithm SHA256).Hash
    Write-Output 'PASS: SDK headers, libc++, libc and CRT compile/link to ELF64 x86-64. No hardware execution or game build.'
} catch {
    $report.Failure = $_.Exception.Message
    throw
} finally {
    [IO.Directory]::CreateDirectory((Join-Path $root 'Reports')) | Out-Null
    $report | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath (Join-Path $root 'Reports\native-toolchain-check.json') -Encoding utf8
}
