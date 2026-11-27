param([switch]$Register)
$ErrorActionPreference='Stop'
$name='charli-spotify-boost.js'
$dir=Join-Path $env:APPDATA 'spicetify'
$target=Join-Path $dir "Extensions\$name"
$config=Join-Path $dir 'config-xpui.ini'
$source=Join-Path $PSScriptRoot $name
if(!(Test-Path $config)){throw 'Spicetify config not found.'}
if($Register){
  $cli=(& spicetify --version | Out-String).Trim()
  $spotify=[version](Get-Item (Join-Path $env:APPDATA 'Spotify\Spotify.exe')).VersionInfo.ProductVersion
  if($cli -ne '2.46.7' -or $spotify -lt [version]'1.2.14' -or $spotify -ge [version]'1.3.10'){throw "Compatibility not validated: Spicetify $cli / Spotify $spotify. Registration stopped."}
  Write-Warning 'Unofficial client customization; check Spotify terms. This script registers only, does not apply client changes.'
}
if(Test-Path $target){if((Get-FileHash $source).Hash -ne (Get-FileHash $target).Hash){throw 'Different extension file already exists; preserve it before replacing.'}}
else {New-Item -ItemType Directory (Split-Path $target) -Force | Out-Null; Copy-Item $source $target}
if($Register){
  $backup=Join-Path $PSScriptRoot ('config-before-'+[guid]::NewGuid()+'.ini')
  Copy-Item $config $backup
  & spicetify config extensions $name
  if($LASTEXITCODE -ne 0){Copy-Item $backup $config -Force;throw 'Registration failed; config restored.'}
  Write-Output 'Registered only. Apply via Spicetify after independent compatibility and terms review.'
}else{Write-Output "Staged only: $target"}
