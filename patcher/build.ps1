param(
    [Parameter(Mandatory=$true)][string]$DeltaFolder,
    [Parameter(Mandatory=$true)][string]$Xdelta
)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$dist = Join-Path $root 'dist'
[void][IO.Directory]::CreateDirectory($dist)
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$resources = [ordered]@{
    'iso.patch' = (Join-Path $DeltaFolder 'Cromartie-KR-CD.xdelta')
    'bin.patch' = (Join-Path $DeltaFolder 'Cromartie-KR.xdelta')
    'cue' = (Join-Path $DeltaFolder 'Cromartie-KR.cue')
    'xdelta3' = $Xdelta
    'title' = (Join-Path $root 'docs\title.png')
    'licenses' = (Join-Path $dist 'licenses.txt')
}
$notice = "Xdelta 3.2.1  /  Copyright (C) Joshua MacDonald  /  Apache-2.0`r`nhttps://github.com/jmacd/xdelta/releases/tag/v3.2.1"
foreach ($item in Get-ChildItem (Join-Path $root 'licenses') -Filter '*.txt' | Sort-Object Name) {
    $notice += [Environment]::NewLine * 2 + $item.Name + [Environment]::NewLine + [IO.File]::ReadAllText($item.FullName)
}
[IO.File]::WriteAllText($resources.licenses,$notice,[Text.Encoding]::UTF8)
$arguments = foreach ($key in $resources.Keys) {
    $file = Get-Item -LiteralPath $resources[$key]
    if ($key -in @('xdelta3','iso.patch','bin.patch','cue')) {
        $digest = (Get-FileHash -LiteralPath $file.FullName -Algorithm SHA256).Hash.ToLowerInvariant()
        if (![IO.File]::ReadAllText((Join-Path $PSScriptRoot 'Patcher.cs')).Contains($digest)) {throw "Unexpected input hash for $key"}
    }
    "/resource:$($file.FullName),$key"
}
$output = Join-Path $dist 'Cromartie-Kr-Patcher-v1.1.exe'
& $compiler /nologo /target:winexe /platform:x64 /optimize+ /codepage:65001 /r:System.Windows.Forms.dll /r:System.Drawing.dll "/out:$output" @arguments (Join-Path $PSScriptRoot 'Patcher.cs')
if ($LASTEXITCODE -ne 0) {throw "Compilation failed"}
Get-FileHash -LiteralPath $output -Algorithm SHA256
