$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path $PSScriptRoot -Parent
$dist = Join-Path $repoRoot 'dist'
$files = @('Folienwerk-Windows.exe','Folienwerk-Windows.exe.config','FolienWerk-Start.exe','Anleitung.md') | ForEach-Object { Join-Path $dist $_ }
foreach ($file in $files) { if (!(Test-Path -LiteralPath $file)) { throw "Builddatei fehlt: $file" } }
$zip = Join-Path $dist 'FolienWerk-Windows.zip'
Compress-Archive -LiteralPath $files -DestinationPath $zip -Force
$digest = (Get-FileHash -LiteralPath $zip -Algorithm SHA256).Hash.ToLowerInvariant()
[IO.File]::WriteAllText("$zip.sha256", "$digest  FolienWerk-Windows.zip`n", [Text.Encoding]::ASCII)
Write-Output "Release-Paket erstellt: $zip"
