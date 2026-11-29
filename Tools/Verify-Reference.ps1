[CmdletBinding()]
param([string]$Source = 'C:\Users\brun1\Downloads\EpicPCv2.0.0-decomp')
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$game = Join-Path $root 'Game'
$Source = [IO.Path]::GetFullPath($Source).TrimEnd('\')
$manifest = @(Get-Content -LiteralPath (Join-Path $root 'Reports\patch-manifest.json') -Raw | ConvertFrom-Json)
$expected = @{}
foreach ($entry in $manifest) { $expected[$entry.Path] = $entry }
$unexpected = [Collections.Generic.List[string]]::new()
$changed = [Collections.Generic.List[string]]::new()
$count = 0
foreach ($file in Get-ChildItem -LiteralPath $Source -Recurse -File) {
    $count++
    $relative = $file.FullName.Substring($Source.Length+1)
    $other = Join-Path $game $relative
    if (!(Test-Path -LiteralPath $other -PathType Leaf)) { $unexpected.Add("Missing: $relative"); continue }
    $sourceHash = (Get-FileHash -LiteralPath $file.FullName -Algorithm SHA256).Hash
    $portHash = (Get-FileHash -LiteralPath $other -Algorithm SHA256).Hash
    if ($expected.ContainsKey($relative)) {
        $entry = $expected[$relative]
        if ($sourceHash -ne $entry.SourceSHA256 -or $portHash -ne $entry.PatchedSHA256) { $unexpected.Add("Manifest mismatch: $relative") }
        $changed.Add($relative)
    } elseif ($sourceHash -ne $portHash) { $unexpected.Add("Unplanned change: $relative") }
}
$generatedFonts = 0
$fontReport = Join-Path $root 'Reports\font-resources.json'
if (Test-Path -LiteralPath $fontReport) {
    foreach ($font in @(Get-Content -LiteralPath $fontReport -Raw | ConvertFrom-Json)) {
        foreach ($item in @([pscustomobject]@{Path=$font.Path; Hash=$font.SHA256}, [pscustomobject]@{Path=($font.Path + '.meta'); Hash=$font.MetaSHA256})) {
            $path = Join-Path $game $item.Path
            if (!(Test-Path -LiteralPath $path -PathType Leaf) -or (Get-FileHash -LiteralPath $path).Hash -ne $item.Hash) {
                $unexpected.Add("Generated font mismatch: $($item.Path)")
            }
        }
        $generatedFonts++
    }
}
if ($generatedFonts -ne 12) { $unexpected.Add("Expected 12 derived font prefabs; report contains $generatedFonts.") }
$report = [pscustomobject]@{
    GeneratedUtc=[DateTime]::UtcNow.ToString('o'); Reference=$Source; WorkingCopy=$game
    ComparedFiles=$count; PlannedChangedFiles=@($changed); UnexpectedChanges=@($unexpected)
    GeneratedFontPrefabs=$generatedFonts
    Verified=($unexpected.Count -eq 0 -and $changed.Count -eq $manifest.Count)
}
$report | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath (Join-Path $root 'Reports\reference-integrity.json') -Encoding utf8
Write-Output "Compared $count files; planned changes: $($changed.Count); derived font prefabs: $generatedFonts; unexpected changes: $($unexpected.Count)"
if (!$report.Verified) { exit 1 }
