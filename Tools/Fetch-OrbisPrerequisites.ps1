[CmdletBinding()]
param([string]$OutputDirectory = (Join-Path (Split-Path $PSScriptRoot -Parent) 'Toolchains\orbis-win-runtime'))
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$OutputDirectory = [IO.Path]::GetFullPath($OutputDirectory)
$config = Get-Content -LiteralPath (Join-Path $root 'Config\orbis-win.json') -Raw | ConvertFrom-Json
$results = [Collections.Generic.List[object]]::new()
[IO.Directory]::CreateDirectory($OutputDirectory) | Out-Null
function Fetch([string]$name, [string]$url, [string]$expectedHash, [bool]$unityInstaller) {
    $path = Join-Path $OutputDirectory $name
    $temporary = $path + '.partial'
    try {
        if (!(Test-Path -LiteralPath $path -PathType Leaf)) {
            Invoke-WebRequest -Uri $url -OutFile $temporary -TimeoutSec 60
            $candidate = $temporary
        } else { $candidate = $path }
        $hash = (Get-FileHash -LiteralPath $candidate -Algorithm SHA256).Hash
        if ($expectedHash -and $hash -ine $expectedHash) { throw 'Downloaded bytes do not match the pinned release SHA256.' }
        $signer = $null
        if ($unityInstaller) {
            $signature = Get-AuthenticodeSignature -LiteralPath $candidate
            $signer = $signature.SignerCertificate.Subject
            if ($signature.Status -ne 'Valid' -or $signer -notmatch 'Unity Technologies') { throw 'Unity installer does not have a valid Unity Technologies Authenticode signature.' }
        }
        if ($candidate -eq $temporary) { Move-Item -LiteralPath $temporary -Destination $path }
        $results.Add([pscustomobject]@{File=$path;URL=$url;Status='downloaded-verified';SHA256=$hash;Signer=$signer;Executed=$false})
    } catch {
        $results.Add([pscustomobject]@{File=$path;URL=$url;Status='failed';Error=$_.Exception.Message;Executed=$false})
    }
}
try {
    $api = 'https://api.github.com/repos/plastikman/orbis-win/releases/tags/' + $config.release
    try {
        $release = Invoke-RestMethod -Uri $api -Headers @{'User-Agent'='EpicPortLocalSetup'} -TimeoutSec 20
        $asset = @($release.assets | Where-Object name -eq $config.runtimePackage)
        if ($asset.Count -ne 1) { throw 'Pinned runtime asset was not uniquely found in the release.' }
        $uri = [Uri]$asset[0].browser_download_url
        if ($uri.Scheme -ne 'https' -or $uri.Host -ne 'github.com' -or !$uri.AbsolutePath.StartsWith('/plastikman/orbis-win/releases/download/' + $config.release + '/', [StringComparison]::Ordinal)) { throw 'Unexpected runtime download origin.' }
        Fetch $config.runtimePackage $uri.AbsoluteUri $config.runtimeSHA256 $false
    } catch {
        $results.Add([pscustomobject]@{File=$config.runtimePackage;URL=$api;Status='failed';Error=$_.Exception.Message;Executed=$false})
    }
    Fetch 'UnitySetup64-2021.3.6f1.exe' 'https://download.unity3d.com/download_unity/7da38d85baf6/Windows64EditorInstaller/UnitySetup64-2021.3.6f1.exe' $null $true
} finally {
    $report = [pscustomobject]@{GeneratedUtc=[DateTime]::UtcNow.ToString('o');Results=$results;AnyInstallerExecuted=$false;ConsoleModified=$false;Note='Download only. A Unity licence and installation, a matching Linux Wine host, a complete prefix and hardware validation remain separate steps.'}
    $report | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath (Join-Path $root 'Reports\prerequisite-downloads.json') -Encoding utf8
    $report | ConvertTo-Json -Depth 6
}
if (@($results | Where-Object Status -eq 'failed').Count) { exit 2 }
