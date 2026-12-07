param([string]$CompilerPath = '')
$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path $PSScriptRoot -Parent
$version = [IO.File]::ReadAllText((Join-Path $repoRoot 'VERSION')).Trim()
if ($version -notmatch '^\d+\.\d+\.\d+$') { throw 'Ungültige VERSION.' }
if (!$CompilerPath) {
    $tools = Join-Path $repoRoot 'build/tools'
    $compilerRoot = Join-Path $tools 'inno-6.7.3'
    $CompilerPath = Join-Path $compilerRoot 'ISCC.exe'
    if (!(Test-Path -LiteralPath $CompilerPath)) {
        New-Item -ItemType Directory -Force $tools | Out-Null
        $download = Join-Path $tools 'innosetup-6.7.3.exe'
        if (!(Test-Path -LiteralPath $download)) { Invoke-WebRequest -Uri 'https://github.com/jrsoftware/issrc/releases/download/is-6_7_3/innosetup-6.7.3.exe' -OutFile $download }
        $expected = '9c73c3bae7ed48d44112a0f48e66742c00090bdb5bef71d9d3c056c66e97b732'
        if ((Get-FileHash -LiteralPath $download -Algorithm SHA256).Hash.ToLowerInvariant() -ne $expected) { throw 'Inno-Setup-Prüfsumme stimmt nicht.' }
        # Portable compiler: no system installation, registry associations or shortcuts.
        $install = Start-Process -FilePath $download -ArgumentList @('/VERYSILENT','/SUPPRESSMSGBOXES','/NORESTART','/SP-','/NOICONS','/PORTABLE=1','/CURRENTUSER','/LANG=English',"/LOG=`"$tools\compiler-install.log`"","/DIR=`"$compilerRoot`"") -WindowStyle Hidden -PassThru -Wait
        if ($install.ExitCode -ne 0) { throw "Portabler Compiler konnte nicht entpackt werden: $($install.ExitCode)" }
    }
}
if (!(Test-Path -LiteralPath $CompilerPath)) { throw "ISCC.exe fehlt: $CompilerPath" }
& $CompilerPath "/DAppVersion=$version" "/DRepoRoot=$repoRoot" (Join-Path $repoRoot 'installer/FolienWerk.iss')
if ($LASTEXITCODE -ne 0) { throw 'Installer-Build fehlgeschlagen.' }
$installer = Join-Path $repoRoot "dist/FolienWerk-Setup-$version.exe"
$hash = (Get-FileHash -LiteralPath $installer -Algorithm SHA256).Hash.ToLowerInvariant()
[IO.File]::WriteAllText("$installer.sha256", "$hash  FolienWerk-Setup-$version.exe`n", [Text.Encoding]::ASCII)
Write-Output "Windows-Installer erstellt: $installer"
