$ErrorActionPreference='Stop'
$name='charli-spotify-boost.js'
$dir=Join-Path $env:APPDATA 'spicetify'
$config=Join-Path $dir 'config-xpui.ini'
$target=Join-Path $dir "Extensions\$name"
if(Test-Path $config){
  $line=Get-Content $config | Where-Object {$_ -match '^\s*extensions\s*='} | Select-Object -First 1
  if($line -and (($line -split '=',2)[1].Trim() -split '\|') -contains $name){
    & spicetify config extensions "$name-"
    if($LASTEXITCODE -ne 0){throw 'Could not unregister; file retained.'}
    Write-Warning 'If previously applied, select Original in Spotify and use Spicetify apply only after compatibility review.'
  }
}
if(Test-Path $target){if((Get-FileHash $target).Hash -eq (Get-FileHash (Join-Path $PSScriptRoot $name)).Hash){Remove-Item -LiteralPath $target}else{throw 'File differs; retained to avoid deleting user changes.'}}
Write-Output 'Own staged extension removed; other customizations unchanged.'
