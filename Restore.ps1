# Revert own registered extension and staged file, not other customizations.
& (Join-Path $PSScriptRoot 'Uninstall.ps1')
