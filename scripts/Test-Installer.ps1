$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path $PSScriptRoot -Parent
$version = [IO.File]::ReadAllText((Join-Path $repoRoot 'VERSION')).Trim()
$compiler = Join-Path $repoRoot 'build/tools/inno-6.7.3/ISCC.exe'
$testRoot = Join-Path $repoRoot ('build/installer-test-' + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Force $testRoot,(Join-Path $testRoot 'Programs'),(Join-Path $testRoot 'Desktop') | Out-Null
# This separate build redirects ALL install/shortcut paths into the test folder
# and disables the Windows uninstall registry entry. Never test the public setup silently.
& $compiler "/DAppVersion=$version" "/DRepoRoot=$repoRoot" "/DTestRoot=$testRoot" "/O$testRoot" '/FFolienWerk-Test-Setup' (Join-Path $repoRoot 'installer/FolienWerk.iss')
if ($LASTEXITCODE -ne 0) { throw 'Test-Installer konnte nicht kompiliert werden.' }
$setup = Join-Path $testRoot 'FolienWerk-Test-Setup.exe'
$process = Start-Process -FilePath $setup -ArgumentList @('/VERYSILENT','/SUPPRESSMSGBOXES','/NORESTART','/SP-','/TASKS=desktopicon',"/LOG=`"$testRoot\install.log`"") -PassThru -Wait -WindowStyle Hidden
if ($process.ExitCode -ne 0) { throw "Installer-Test fehlgeschlagen: $($process.ExitCode)" }
$app = Join-Path $testRoot 'app'
if ([IO.File]::ReadAllText((Join-Path $app 'current.txt')).Trim() -ne $version) { throw 'Aktive Version stimmt nicht.' }
if (!(Test-Path -LiteralPath (Join-Path $app "versions/$version/Folienwerk-Windows.exe"))) { throw 'Installierte App fehlt.' }
$shell = New-Object -ComObject WScript.Shell
foreach ($folder in @('Programs','Desktop')) {
    $path = Join-Path $testRoot "$folder/FolienWerk.lnk"
    if (!(Test-Path -LiteralPath $path)) { throw "Verknüpfung fehlt: $folder" }
    $shortcut = $shell.CreateShortcut($path)
    if ($shortcut.TargetPath -ne (Join-Path $app 'FolienWerk-Start.exe')) { throw 'Verknüpfungsziel stimmt nicht.' }
    if ($shortcut.IconLocation -notlike '*FolienWerk-Start.exe*') { throw 'App-Symbol fehlt in Verknüpfung.' }
    [Runtime.InteropServices.Marshal]::FinalReleaseComObject($shortcut) | Out-Null
}
[Runtime.InteropServices.Marshal]::FinalReleaseComObject($shell) | Out-Null
Write-Output 'PASS: Installation, aktive Version, Desktop-/Startmenüverknüpfung und Symbol.'
# Only generated application files may be removed; a user-created file must survive.
$userFile = Join-Path $app 'Meine-Praesentation.pptx'
[IO.File]::WriteAllText($userFile, 'Testdatei: erhalten')
$uninstaller = Join-Path $app 'unins000.exe'
$process = Start-Process -FilePath $uninstaller -ArgumentList @('/VERYSILENT','/SUPPRESSMSGBOXES','/NORESTART') -PassThru -Wait -WindowStyle Hidden
if ($process.ExitCode -ne 0) { throw "Deinstallation fehlgeschlagen: $($process.ExitCode)" }
if (!(Test-Path -LiteralPath $userFile)) { throw 'Benutzerdatei wurde entfernt.' }
if ((Test-Path -LiteralPath (Join-Path $testRoot 'Desktop/FolienWerk.lnk')) -or (Test-Path -LiteralPath (Join-Path $testRoot 'Programs/FolienWerk.lnk'))) { throw 'Verknüpfungen nach Deinstallation übrig.' }
if (Test-Path -LiteralPath (Join-Path $app "versions/$version/Folienwerk-Windows.exe")) { throw 'Programm wurde nicht deinstalliert.' }
Write-Output 'PASS: Deinstallation entfernt Programm/Verknüpfungen und erhält Benutzerdateien.'
