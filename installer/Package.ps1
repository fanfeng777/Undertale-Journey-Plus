# For maintainers only. Do not redistribute reference inputs or build directories.
param(
  [Parameter(Mandatory=$true)][string]$English,
  [Parameter(Mandatory=$true)][string]$EnglishMod,
  [Parameter(Mandatory=$true)][string]$Chinese,
  [Parameter(Mandatory=$true)][string]$ChineseMod,
  [Parameter(Mandatory=$true)][string]$Output
)
$ErrorActionPreference='Stop'
if(Test-Path -LiteralPath $Output){throw 'Choose a new directory'}
$dir=(New-Item -ItemType Directory -Path $Output).FullName
$compiler=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$license=Join-Path (Split-Path $PSScriptRoot -Parent) 'LICENSE'
$plan=Join-Path $dir 'plan.gz'
$icon=Join-Path $dir 'icon.ico'
$exe=Join-Path $dir 'JourneyPlus-v1-Setup.exe'
node "$PSScriptRoot\recipe.cjs" $English $EnglishMod $Chinese $ChineseMod $plan
if($LASTEXITCODE -ne 0){throw 'Recipe generation failed'}
node "$PSScriptRoot\icon.cjs" $icon
if($LASTEXITCODE -ne 0){throw 'Icon generation failed'}
& $compiler /nologo /target:winexe /platform:x64 /codepage:65001 /debug- /optimize+ "/out:$exe" "/win32icon:$icon" "/resource:$plan,plan" "/resource:$license,license" /r:System.Windows.Forms.dll /r:System.Drawing.dll "$PSScriptRoot\Setup.cs" "$PSScriptRoot\Install.cs" "$PSScriptRoot\Patch.cs"
if($LASTEXITCODE -ne 0){throw 'Compiler error'}
# Keep the v1 assembly identity and give the player download its patch version.
$version=(Get-Item -LiteralPath $exe).VersionInfo.ProductVersion
if($version -notmatch '^v[0-9]+(\.[0-9]+){2}$'){throw 'Unexpected installer version'}
$release=Rename-Item -LiteralPath $exe -NewName "JourneyPlus-$version-Setup.exe" -PassThru
Get-FileHash -LiteralPath $release.FullName | ForEach-Object Hash
