param([string]$OutputDirectory = '')
$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path $PSScriptRoot -Parent
$version = [IO.File]::ReadAllText((Join-Path $repoRoot 'VERSION')).Trim()
if ($version -notmatch '^\d+\.\d+\.\d+$') { throw 'VERSION muss MAJOR.MINOR.PATCH enthalten.' }
if (!$OutputDirectory) { $OutputDirectory = Join-Path $repoRoot 'dist' }
New-Item -ItemType Directory -Force $OutputDirectory | Out-Null
$buildRoot = Join-Path $repoRoot 'build'
New-Item -ItemType Directory -Force $buildRoot | Out-Null
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (!(Test-Path -LiteralPath $compiler)) { $compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe' }
$assembly = @"
using System.Reflection;
[assembly: AssemblyVersion("$version.0")]
[assembly: AssemblyFileVersion("$version.0")]
[assembly: AssemblyInformationalVersion("$version")]
[assembly: AssemblyProduct("FolienWerk")]
"@
[IO.File]::WriteAllText((Join-Path $buildRoot 'AssemblyInfo.cs'), $assembly)
$manifest = [IO.File]::ReadAllText((Join-Path $repoRoot 'src/Folienwerk.manifest')) -replace 'version="1\.5\.3\.0"', "version=`"$version.0`""
[IO.File]::WriteAllText((Join-Path $buildRoot 'Folienwerk.manifest'), $manifest)
$sources = @(Get-ChildItem -LiteralPath (Join-Path $repoRoot 'src') -Filter '*.cs' | ForEach-Object FullName)
$references = @('/r:System.Drawing.dll','/r:System.Windows.Forms.dll','/r:System.Xml.Linq.dll','/r:System.IO.Compression.dll','/r:System.IO.Compression.FileSystem.dll','/r:System.Net.Http.dll','/r:System.Web.Extensions.dll')
& $compiler /nologo /target:winexe /optimize+ "/win32icon:$repoRoot\assets\FolienWerk.ico" "/resource:$repoRoot\assets\FolienWerk.ico,FolienWerk.AppIcon.ico" "/win32manifest:$buildRoot\Folienwerk.manifest" "/out:$OutputDirectory\Folienwerk-Windows.exe" $references $sources (Join-Path $buildRoot 'AssemblyInfo.cs')
if ($LASTEXITCODE -ne 0) { throw 'App-Build fehlgeschlagen.' }
& $compiler /nologo /target:winexe /optimize+ "/win32icon:$repoRoot\assets\FolienWerk.ico" "/out:$OutputDirectory\FolienWerk-Start.exe" /r:System.Windows.Forms.dll (Join-Path $repoRoot 'launcher/Launcher.cs') (Join-Path $buildRoot 'AssemblyInfo.cs')
if ($LASTEXITCODE -ne 0) { throw 'Launcher-Build fehlgeschlagen.' }
Copy-Item -LiteralPath (Join-Path $repoRoot 'src/Folienwerk-Windows.exe.config') -Destination $OutputDirectory -Force
Copy-Item -LiteralPath (Join-Path $repoRoot 'Anleitung.md') -Destination $OutputDirectory -Force
Write-Output "FolienWerk $version gebaut: $OutputDirectory"
