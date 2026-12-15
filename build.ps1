$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$compiler="$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if(!(Test-Path $compiler)){throw 'Requires Windows x64 with .NET Framework 4.8'}
New-Item -ItemType Directory -Force bin | Out-Null
& $compiler /nologo /target:exe /out:bin\Brand.exe /r:System.Drawing.dll Brand.cs
if($LASTEXITCODE){throw 'Icon compilation failed'}
& .\bin\Brand.exe
if($LASTEXITCODE){throw 'Icon generation failed'}
& $compiler /nologo /win32icon:bin\WorkDirect.ico /target:winexe /platform:x64 /optimize+ /debug- /out:bin\WorkDirect.exe /r:System.Management.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll WorkDirect.cs
if($LASTEXITCODE){throw 'Compilation failed'}
$p=Start-Process -FilePath "$PSScriptRoot\bin\WorkDirect.exe" -ArgumentList '--self-test' -Wait -PassThru -WindowStyle Hidden
if($p.ExitCode -ne 0){throw "Self-test failed: $($p.ExitCode)"}
'Self-test passed'
& $compiler /nologo /target:exe /platform:x64 /main:Integration /out:bin\Tests.exe /r:System.Management.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll WorkDirect.cs Tests.cs
if($LASTEXITCODE){throw 'Test compilation failed'}
& .\bin\Tests.exe
if($LASTEXITCODE){throw 'Integration test failed'}
