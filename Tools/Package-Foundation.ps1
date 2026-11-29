[CmdletBinding()]
param([string]$Output = (Join-Path (Split-Path $PSScriptRoot -Parent) 'Artifacts\EpicPS4Port_foundation.zip'))
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$Output = [IO.Path]::GetFullPath($Output)
if (Test-Path -LiteralPath $Output) { throw 'Output exists. Select a new archive filename.' }
$files = [Collections.Generic.List[IO.FileInfo]]::new()
foreach ($name in @('.gitignore','AGENTS.md','NuGet.Config','README.md')) { $files.Add((Get-Item -LiteralPath (Join-Path $root $name))) }
foreach ($name in @('Config','PortOverlay','Tests','Tools','docs','Reports')) {
    $directory = Join-Path $root $name
    if (!(Test-Path -LiteralPath $directory)) { continue }
    foreach ($file in Get-ChildItem -LiteralPath $directory -Recurse -File) {
        if ($file.FullName -match '\\(bin|obj|__pycache__)\\') { continue }
        if ($name -eq 'Reports' -and $file.Name -like '*artifact-identity.json') { continue }
        if ($name -eq 'Reports' -and $file.Extension -eq '.log') { continue }
        if ($file.Extension -notin @('.cs','.csproj','.ps1','.py','.cpp','.h','.md','.json','.meta')) { throw "Unexpected package file: $($file.FullName)" }
        $files.Add($file)
    }
}
[IO.Directory]::CreateDirectory((Split-Path $Output -Parent)) | Out-Null
$stream = [IO.File]::Open($Output,[IO.FileMode]::CreateNew)
$archive = [IO.Compression.ZipArchive]::new($stream,[IO.Compression.ZipArchiveMode]::Create)
try {
    foreach ($file in $files) {
        $relative = $file.FullName.Substring($root.Length+1).Replace('\','/')
        [IO.Compression.ZipFileExtensions]::CreateEntryFromFile($archive,$file.FullName,$relative,[IO.Compression.CompressionLevel]::Optimal) | Out-Null
    }
} finally { $archive.Dispose(); $stream.Dispose() }
[pscustomobject]@{File=$Output; Files=$files.Count; Bytes=(Get-Item -LiteralPath $Output).Length; SHA256=(Get-FileHash -LiteralPath $Output -Algorithm SHA256).Hash} | ConvertTo-Json -Compress
