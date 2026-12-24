# Integration tests. Supply local reference pairs. Run from Windows PowerShell 5.1 or newer.
param(
    [Parameter(Mandatory=$true)][string]$Setup,
    [Parameter(Mandatory=$true)][string]$Original,
    [Parameter(Mandatory=$true)][string]$Expected,
    [Parameter(Mandatory=$true)][string]$NewFolder
)
$ErrorActionPreference='Stop'
if(Test-Path -LiteralPath $NewFolder){throw 'Use a fresh test directory'}
$program=(Resolve-Path -LiteralPath $Setup).Path
$folder=(New-Item -Path $NewFolder -ItemType Directory).FullName
$target=Join-Path $folder 'data.win'
$bak=Join-Path $folder 'data.win.journeyplus.bak'
$initial=(Get-FileHash -LiteralPath $Original).Hash
$built=(Get-FileHash -LiteralPath $Expected).Hash
function Assert-JourneyHash([string]$Path,[string]$Hash) {
    if((Get-FileHash -LiteralPath $Path).Hash -ne $Hash){throw 'Unexpected file contents'}
}
function Invoke-JourneyTest([string]$Action,[int]$ExpectedCode){
    $process=Start-Process -FilePath $program -ArgumentList @($Action,('"'+$target+'"')) -WindowStyle Hidden -PassThru -Wait
    if($process.ExitCode -ne $ExpectedCode){ throw "Unexpected $Action result $($process.ExitCode). Expected $ExpectedCode." }
}
Copy-Item -LiteralPath $Original -Destination $target
Invoke-JourneyTest '--check' 0
Invoke-JourneyTest '--install' 0
Assert-JourneyHash $target $built
Assert-JourneyHash $bak $initial
Invoke-JourneyTest '--check' 1
Invoke-JourneyTest '--install' 11
Assert-JourneyHash $bak $initial
Invoke-JourneyTest '--uninstall' 0
Assert-JourneyHash $target $initial
if(Test-Path -LiteralPath $bak){throw 'Backup still present after restore'}
if(@(Get-ChildItem -LiteralPath $folder -Force).Count -ne 1){throw 'Unexpected files after restore'}
'PASS verified install, duplicate protection, exact restore and cleanup'
Copy-Item -LiteralPath $Expected -Destination $target -Force
Invoke-JourneyTest '--uninstall' 13
Assert-JourneyHash $target $built
Copy-Item -LiteralPath $Original -Destination $bak
$stream=[IO.File]::OpenWrite($target)
try{$stream.Position=1000; $stream.WriteByte(151);$stream.WriteByte(39)}finally{$stream.Dispose()}
$changed=(Get-FileHash -LiteralPath $target).Hash
Invoke-JourneyTest '--uninstall' 14
Assert-JourneyHash $target $changed
Assert-JourneyHash $bak $initial
Copy-Item -LiteralPath $Expected -Destination $target -Force
[IO.File]::WriteAllBytes($bak,[byte[]](1,2,3))
Invoke-JourneyTest '--uninstall' 14
Assert-JourneyHash $target $built
Assert-JourneyHash $Original $initial
Assert-JourneyHash $Expected $built
'PASS missing backup, modified output, corrupt backup, unchanged references'

# Check the same binary through WinForms as well as the command line.
# Windows uses a separate process for each case so it gets its own UI culture.
$uiFolder=(New-Item -ItemType Directory -Path (Join-Path $folder 'ui')).FullName
$probe=Join-Path $uiFolder 'TestUi.exe'
$compiler=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
& $compiler /nologo /target:exe /platform:x64 /codepage:65001 /debug- /optimize+ "/out:$probe" /r:System.Windows.Forms.dll /r:System.Drawing.dll "$PSScriptRoot\TestUi.cs"
if($LASTEXITCODE -ne 0){throw 'WinForms test compilation failed'}
function Assert-JourneyUi([string]$InputPath,[string]$Scenario,[string]$Culture) {
    & $probe $program $InputPath $Scenario $Culture
    if($LASTEXITCODE -ne 0){throw "WinForms regression: $Scenario ($Culture)"}
}
$uiTarget=Join-Path $uiFolder 'data.win'
Assert-JourneyUi $uiTarget 'Missing' 'en-US'
Assert-JourneyUi $target 'Conflict' 'zh-CN'
Copy-Item -LiteralPath $bak -Destination $uiTarget
Assert-JourneyUi $uiTarget 'Unsupported' 'en-US'
Copy-Item -LiteralPath $Original -Destination $uiTarget -Force
New-Item -ItemType File -Path (Join-Path $uiFolder 'test-copy-only.flag') | Out-Null
Assert-JourneyUi $uiTarget 'InstallCopy' 'zh-CN'
Assert-JourneyHash $uiTarget $built
Assert-JourneyHash "$uiTarget.journeyplus.bak" $initial
Assert-JourneyUi $uiTarget 'Installed' 'en-US'
Assert-JourneyHash $Original $initial
Assert-JourneyHash $Expected $built
'PASS WinForms actions, rescan, retry, install, backup and restore availability'
