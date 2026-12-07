$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path $PSScriptRoot -Parent
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (!(Test-Path -LiteralPath $compiler)) { $compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe' }
$testRoot = Join-Path $repoRoot ('build/tests-' + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Force $testRoot | Out-Null
$sources = @(Get-ChildItem -LiteralPath (Join-Path $repoRoot 'src') -Filter '*.cs' | ForEach-Object FullName)
$references = @('/r:System.Drawing.dll','/r:System.Windows.Forms.dll','/r:System.Xml.Linq.dll','/r:System.IO.Compression.dll','/r:System.IO.Compression.FileSystem.dll','/r:System.Net.Http.dll','/r:System.Web.Extensions.dll')
$tests = @('UpdateRegression','BrandingRegression','NumberingRegression','NavigationDragRegression','PresenterRegression','ImageRegression','AnimationRegression')
foreach ($test in $tests) {
    $exe = Join-Path $testRoot "$test.exe"
    & $compiler /nologo /target:exe "/main:$test" "/out:$exe" $references $sources (Join-Path $repoRoot "tests/$test.cs") (Join-Path $repoRoot 'build/AssemblyInfo.cs')
    if ($LASTEXITCODE -ne 0) { throw "Test-Build fehlgeschlagen: $test" }
    $data = Join-Path $testRoot $test
    if ($test -eq 'UpdateRegression') { & $exe (Join-Path $repoRoot 'dist') $data } elseif ($test -eq 'BrandingRegression') { & $exe (Join-Path $repoRoot 'dist') } else { & $exe $data }
    if ($LASTEXITCODE -ne 0) { throw "Test fehlgeschlagen: $test" }
}
$launcherTest = Join-Path $testRoot 'LauncherRegression.exe'
& $compiler /nologo /target:exe /main:LauncherRegression "/out:$launcherTest" /r:System.Windows.Forms.dll (Join-Path $repoRoot 'launcher/Launcher.cs') (Join-Path $repoRoot 'tests/LauncherRegression.cs')
if ($LASTEXITCODE -ne 0) { throw 'Launcher-Test-Build fehlgeschlagen.' }
& $launcherTest
if ($LASTEXITCODE -ne 0) { throw 'Launcher-Test fehlgeschlagen.' }
