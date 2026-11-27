param([switch]$Download)
$ErrorActionPreference='Stop'
$repo='yousefayat732-prog/Charli-Spotify-Boost'
$current=[version]'1.2.0'
try {$r=Invoke-RestMethod "https://api.github.com/repos/$repo/releases/latest" -TimeoutSec 15 -Headers @{'User-Agent'='Charli-Spotify-Boost'}}
catch {Write-Warning 'No accessible stable GitHub release. Nothing changed.'; return}
if($r.draft -or $r.prerelease -or $r.tag_name -notmatch '^v(\d+\.\d+\.\d+)$'){throw 'Unexpected release metadata.'}
$v=[version]$Matches[1]
if($v -le $current){Write-Output "Up to date ($current).";return}
Write-Output "Update $v available: https://github.com/$repo/releases/tag/v$v"
if(!$Download){return}
$name="Charli-Spotify-Boost-v$v.zip"
$a=@($r.assets | Where-Object {$_.name -eq $name})
if($a.Count -ne 1 -or $a[0].digest -notmatch '^sha256:([a-fA-F0-9]{64})$'){throw 'No trusted GitHub asset digest; download stopped.'}
$hash=$Matches[1]
$url="https://github.com/$repo/releases/download/v$v/$name"
if($a[0].browser_download_url -cne $url -or $a[0].size -gt 10485760){throw 'Unexpected asset URL or size.'}
$dir=Join-Path $PSScriptRoot 'updates';New-Item -ItemType Directory $dir -Force | Out-Null
$dest=Join-Path $dir $name
$tmp=Join-Path $dir ([guid]::NewGuid().ToString()+'.partial')
try{Invoke-WebRequest -UseBasicParsing $url -OutFile $tmp -TimeoutSec 30
if((Get-FileHash $tmp -Algorithm SHA256).Hash -ne $hash){throw 'Integrity check failed.'}
if(Test-Path $dest){throw 'Download already exists; not overwritten.'}
Move-Item $tmp $dest
Write-Output "Verified download: $dest. Review compatibility and install manually; no code executed."}
finally{if(Test-Path $tmp){Remove-Item $tmp}}
