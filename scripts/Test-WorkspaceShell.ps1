param([int]$TimeoutSeconds=45)
$ErrorActionPreference='Stop'
$repoRoot=Split-Path -Parent $PSScriptRoot
$stage=Join-Path $repoRoot ('.superpowers/ws-'+[Guid]::NewGuid().ToString('N').Substring(0,8))
New-Item -ItemType Directory -Path $stage | Out-Null
Copy-Item -LiteralPath (Join-Path $repoRoot 'Directory.Build.props') -Destination (Join-Path $stage 'Directory.Build.props')
foreach($folder in @('src','tests/OzelEgitimHakedis.NativeAcceptance')) {
    $source=Join-Path $repoRoot $folder
    foreach($file in Get-ChildItem -LiteralPath $source -File -Recurse) {
        $relative=[IO.Path]::GetRelativePath($repoRoot,$file.FullName)
        if($relative -match '(^|[\\/])(bin|obj)([\\/]|$)') {continue}
        $target=[IO.Path]::GetFullPath((Join-Path $stage $relative))
        if(-not $target.StartsWith($stage+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Copy outside test staging'}
        New-Item -ItemType Directory -Force -Path (Split-Path -Parent $target) | Out-Null
        Copy-Item -LiteralPath $file.FullName -Destination $target
    }
}
# Test-only path shim in a COPY: the production runtime intentionally ignores trial markers.
# App.OnStartup is never executed by --shell-smoke, so no legacy-profile migration occurs.
$paths=Join-Path $stage 'src/OzelEgitimHakedis.Core/Services/OehsRuntimePaths.cs'
$text=[IO.File]::ReadAllText($paths)
if(([regex]::Matches($text,'        false\);')).Count -ne 1){throw 'Unexpected runtime path initializer; no test run'}
$text=$text.Replace('        false);','        IsIsolatedTestPackage);')
[IO.File]::WriteAllText($paths,$text,[Text.UTF8Encoding]::new($false))
$package=Join-Path $stage 'run'
$project=Join-Path $stage 'tests/OzelEgitimHakedis.NativeAcceptance/OzelEgitimHakedis.NativeAcceptance.csproj'
& dotnet build $project -c Release -o $package -p:RunAnalyzers=false > (Join-Path $stage 'build.log') 2>&1
if($LASTEXITCODE -ne 0){Get-Content (Join-Path $stage 'build.log') -Tail 20;throw 'Isolated native build failed'}
Set-Content -LiteralPath (Join-Path $package 'OEHS_DENEME_PAKETI.flag') -Value 'Isolated test copy only'
$evidence=Join-Path $stage 'evidence'
$testProcess=Start-Process -FilePath (Join-Path $package 'OzelEgitimHakedis.NativeAcceptance.exe') -ArgumentList @('--shell-smoke',$evidence) -WindowStyle Hidden -PassThru -RedirectStandardOutput (Join-Path $stage 'stdout.log') -RedirectStandardError (Join-Path $stage 'stderr.log')
if(-not $testProcess.WaitForExit([Math]::Min(60,$TimeoutSeconds)*1000)){Stop-Process -Id $testProcess.Id;throw ('Native shell smoke timed out: '+$stage)}
if($testProcess.ExitCode -ne 0){Get-Content (Join-Path $stage 'stderr.log') -Tail 20;throw ('Native shell smoke failed: '+$stage)}
Get-Content (Join-Path $evidence 'shell-smoke.json')
Write-Output ('Evidence: '+$evidence)
