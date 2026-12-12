$ErrorActionPreference = 'Stop'
$projectDirectory = $PSScriptRoot
$publishDirectory = Join-Path $projectDirectory 'publish\win-x64'
$archivePath = Join-Path $projectDirectory 'publish\WvWSummaryTool-win-x64.zip'

# Runtime packs are fetched explicitly; ordinary builds keep the offline NuGet configuration.
dotnet publish (Join-Path $projectDirectory 'WvWSummaryTool.csproj') -p:PublishProfile=Portable --source https://api.nuget.org/v3/index.json
if ($LASTEXITCODE -ne 0) { throw 'Portable publish failed.' }

$packageFiles = @('WvWSummaryTool.exe', 'README.md', 'THIRD-PARTY-NOTICES.md', 'LICENSE-WVW-FIGHT-ANALYSIS')
foreach ($file in $packageFiles | Select-Object -Skip 1) {
    Copy-Item -LiteralPath (Join-Path $projectDirectory $file) -Destination $publishDirectory -Force
}
$archiveFiles = $packageFiles | ForEach-Object { Join-Path $publishDirectory $_ }
Compress-Archive -LiteralPath $archiveFiles -DestinationPath $archivePath -Force
Write-Host "Portable package: $archivePath"
