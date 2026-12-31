param(
    [string]$DotNet = 'dotnet',
    [string]$Configuration = 'Release'
)

$ErrorActionPreference = 'Stop'
$repo = Split-Path -Parent $MyInvocation.MyCommand.Path
$version = '2.4.1'
$spicetifyVersion = '2.46.7'
$spicetifySha = 'C5A723D31EAE529BA13F6922A7A027124238C7F3DA7EDD182A73EAB03C447E9E'
$spicetifyUrl = "https://github.com/spicetify/cli/releases/download/v$spicetifyVersion/spicetify-$spicetifyVersion-windows-x64.zip"
$buildDir = Join-Path $repo 'build'
$distDir = Join-Path $repo 'dist'
$project = Join-Path $repo 'src\SpotifyRepeatLock.App\SpotifyRepeatLock.App.csproj'
$spicetifyZip = Join-Path $buildDir "spicetify-$spicetifyVersion-windows-x64.zip"

New-Item -ItemType Directory -Force -Path $buildDir | Out-Null
New-Item -ItemType Directory -Force -Path $distDir | Out-Null

$sevenZip = $null
$sevenZipCommand = Get-Command '7z' -ErrorAction SilentlyContinue
if ($sevenZipCommand) {
    $sevenZip = $sevenZipCommand.Source
} else {
    foreach ($candidate in @('C:\Program Files\7-Zip\7z.exe', 'C:\Program Files (x86)\7-Zip\7z.exe')) {
        if (Test-Path -LiteralPath $candidate) { $sevenZip = $candidate; break }
    }
}
if (-not $sevenZip) { throw '7-Zip (7z.exe) is required to build release archives.' }

if (-not (Test-Path $spicetifyZip)) {
    $ProgressPreference = 'SilentlyContinue'
    Invoke-WebRequest -UseBasicParsing -Uri $spicetifyUrl -OutFile $spicetifyZip
}
$actualHash = (Get-FileHash -Algorithm SHA256 -LiteralPath $spicetifyZip).Hash
if ($actualHash -ne $spicetifySha) {
    throw "Spicetify archive SHA-256 mismatch: $actualHash"
}

function Build-Edition {
    param(
        [string]$Name,
        [string]$ZipName,
        [bool]$Bundle,
        [string]$EditionLabel
    )
    $stage = Join-Path $distDir "stage-$Name"
    if (Test-Path $stage) { Remove-Item -Recurse -Force -LiteralPath $stage }
    New-Item -ItemType Directory -Force -Path $stage | Out-Null
    $binDir = Join-Path $repo 'src\SpotifyRepeatLock.App\bin'
    $objDir = Join-Path $repo 'src\SpotifyRepeatLock.App\obj'
    if (Test-Path $binDir) { Remove-Item -Recurse -Force -LiteralPath $binDir }
    if (Test-Path $objDir) { Remove-Item -Recurse -Force -LiteralPath $objDir }
    $bundleValue = if ($Bundle) { 'true' } else { 'false' }
    $publishArgs = @(
        'publish', $project,
        '-c', $Configuration,
        '-r', 'win-x64',
        '--self-contained', 'true',
        '-p:PublishSingleFile=true',
        '-p:IncludeNativeLibrariesForSelfExtract=true',
        '-p:EnableCompressionInSingleFile=false',
        '-p:DebugType=none',
        '-p:SatelliteResourceLanguages=en',
        '-p:DebugSymbols=false',
        "-p:BundleSpicetify=$bundleValue",
        '-o', $stage,
        '--nologo'
    )
    & $DotNet @publishArgs
    if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed for $Name" }
    $exePath = Join-Path $stage 'SpotifyRepeatLock.exe'
    if (-not (Test-Path $exePath)) { throw "Published executable missing for $Name" }
    $unwanted = @('SpotifyRepeatLock.pdb', 'SpotifyRepeatLock.xml', 'SpotifyRepeatLock.deps.json', 'SpotifyRepeatLock.runtimeconfig.json')
    foreach ($file in $unwanted) {
        $target = Join-Path $stage $file
        if (Test-Path $target) { Remove-Item -Force -LiteralPath $target }
    }
    Copy-Item -LiteralPath (Join-Path $repo 'LICENSE') -Destination (Join-Path $stage 'LICENSE')
    Copy-Item -LiteralPath (Join-Path $repo 'THIRD-PARTY-NOTICES.md') -Destination (Join-Path $stage 'THIRD-PARTY-NOTICES.md')
    Copy-Item -LiteralPath (Join-Path $repo 'README.md') -Destination (Join-Path $stage 'README.md')
    Copy-Item -LiteralPath (Join-Path $repo 'README.en.md') -Destination (Join-Path $stage 'README.en.md')
    $licenseDir = Join-Path $stage 'licenses'
    New-Item -ItemType Directory -Force -Path $licenseDir | Out-Null
    Copy-Item -LiteralPath (Join-Path $repo 'third_party\Spicetify-LICENSE.txt') -Destination (Join-Path $licenseDir 'Spicetify-LICENSE.txt')
    $zipPath = Join-Path $distDir $ZipName
    if (Test-Path -LiteralPath $zipPath) { Remove-Item -Force -LiteralPath $zipPath }
    & $sevenZip a -t7z -m0=lzma2 -mx=9 -mfb=273 -md=256m -ms=on $zipPath (Join-Path $stage '*') | Out-Null
    if ($LASTEXITCODE -ne 0) { throw "7-Zip failed for $Name" }
    $size = (Get-Item -LiteralPath $zipPath).Length
    $hash = (Get-FileHash -Algorithm SHA256 -LiteralPath $zipPath).Hash
    Write-Output "$EditionLabel $ZipName $size bytes SHA256=$hash"
}

Build-Edition -Name 'lite' -ZipName "SpotifyRepeatLock-v$version-Lite.7z" -Bundle $false -EditionLabel 'Lite'
Build-Edition -Name 'full' -ZipName "SpotifyRepeatLock-v$version-Offline-Full.7z" -Bundle $true -EditionLabel 'Offline-Full'
