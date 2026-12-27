$ErrorActionPreference='Stop'
Set-Location -LiteralPath $PSScriptRoot
$compiler="C:/Windows/Microsoft.NET/Framework64/v4.0.30319/csc.exe"
$common=@('/nologo','/codepage:65001','/optimize+','/resource:work\dialog,d','/resource:work\menu.png,menu','/resource:work\opening.mp4,opening','/resource:work\ending.mp4,ending','/lib:C:\Windows\Microsoft.NET\Framework64\v4.0.30319\WPF','/r:WindowsBase.dll,PresentationCore.dll,PresentationFramework.dll,System.Xaml.dll,WindowsFormsIntegration.dll')
foreach($id in '980cb722'){$path=(Get-Item "work\codex-clipboard-$id*.jpg").FullName;$common += "/resource:$path,$($id[0])"}
foreach($i in 0..4){$ext=if($i -eq 4){"jpg"}else{"png"};$common += "/resource:work\photo$i.$ext,photo$i"}
$src=@(Get-ChildItem -File work\*.cs | ForEach-Object {$_.FullName})
& $compiler /target:exe /out:work\test.exe /define:TEST @common @src
if($LASTEXITCODE){exit $LASTEXITCODE}
& ./work/test.exe
if($LASTEXITCODE){exit $LASTEXITCODE}
New-Item -Force -Type Directory outputs | Out-Null
& $compiler /target:winexe /win32icon:work\heart.ico /out:outputs\请多关照.exe @common @src
if($LASTEXITCODE){exit $LASTEXITCODE}


