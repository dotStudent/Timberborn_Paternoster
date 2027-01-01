# PowerShell 7. Check the packed model with the game's own reader.
param([string]$Archive = (Join-Path $PSScriptRoot 'Paternoster.zip'))
$ErrorActionPreference = 'Stop'
$game = $env:TIMBERBORN_DIR ?? 'C:\Program Files (x86)\Steam\steamapps\common\Timberborn'
foreach ($lib in 'UnityEngine.CoreModule','Timberborn.TimbermeshDTO','Timberborn.Timbermesh') {
    [void][Reflection.Assembly]::LoadFrom("$game\Timberborn_Data\Managed\$lib.dll")
}
$zip = [IO.Compression.ZipFile]::OpenRead($Archive)
function Test-LandingDeck($node, $height, $lane, $cabin, $rear) {
    $positions = ($node.VertexProperties | Where-Object Name -eq 'position').Data
    # Cabin coordinates are centred on the passenger, frames on their footprint.
    # The generator emits one independent quad per box face.
    $found = $false
    for ($i=0; $i -lt $node.VertexCount; $i+=4) {
        $x = @(); $z = @(); $flat = $true
        for ($v=$i; $v -lt $i+4; $v++) {
            $x += [BitConverter]::ToSingle($positions,12*$v) + .5*$cabin
            $depth = [BitConverter]::ToSingle($positions,12*$v+8) + .5*$cabin
            $z += $(if ($rear) { 1-$depth } else { $depth })
            if ([BitConverter]::ToSingle($positions,12*$v+4) -ne $height) { $flat = $false }
        }
        # Leave clearance outside the 0.68-wide sill for the chain pins.
        $inset = if ($cabin) { .1 } else { .161 }
        if ($flat -and ($x | Measure-Object -Minimum).Minimum -le ($lane+$inset) -and
            ($x | Measure-Object -Maximum).Maximum -ge ($lane+1-$inset) -and
            ($z | Measure-Object -Minimum).Minimum -le (.922-.10*$cabin) -and
            ($z | Measure-Object -Maximum).Maximum -ge (.999-.081*$cabin)) {
            $found = $true
            break
        }
    }
    if (!$found) { throw "No flush deck in shaft $lane at height $height" }
    "PASS $model, shaft $lane, flush surface at $height, rear=$rear"
}

function Test-ChainMounts($node) {
    $positions = ($node.VertexProperties | Where-Object Name -eq 'position').Data
    foreach ($side in -1,1) {
        $height = if ($side -gt 0) { -.022 } else { -.043 }
        $ends = 0
        for ($v=0; $v -lt $node.VertexCount; $v++) {
            $x = [BitConverter]::ToSingle($positions,12*$v)
            $y = [BitConverter]::ToSingle($positions,12*$v+4)
            $z = [BitConverter]::ToSingle($positions,12*$v+8)
            if ($side*$z -gt .45 -and [Math]::Abs($x-$side*.385) -lt .017 -and
                [Math]::Abs($y-$height) -lt .017) { $ends++ }
        }
        if ($ends -lt 4) { throw "Missing cabin pin on side $side" }
        "PASS diagonal mounting pin, side $side"
    }
}

try {
    foreach ($model in 'Frame','Start','Cabin','Wheel','Link','Bearing') {
        $root = 'Paternoster/Buildings/Paths/Paternoster/'
        $stream = [IO.MemoryStream]::new()
        $source = $zip.GetEntry($root+$model+'.Model.timbermesh').Open()
        try {
            $source.CopyTo($stream)
            $stream.Position = 0
            $node = [Timberborn.Timbermesh.TimbermeshReader]::ReadFromStream($stream).Nodes[0]
        } finally {
            $source.Dispose()
            $stream.Dispose()
        }
        if ($model -eq 'Cabin') {
            Test-ChainMounts $node
            foreach($rear in 0,1) { Test-LandingDeck $node 0 0 1 $rear }
            continue
        }
        if ($model -in 'Link','Bearing') {
            if ($node.VertexCount -lt 72) { throw "Incomplete $model mesh" }
            "PASS $model, $($node.VertexCount) vertices"
            continue
        }
        if ($model -eq 'Wheel') {
            if ($node.VertexCount -lt 100) { throw 'Empty wheel' }
            "PASS return wheel, $($node.VertexCount) vertices"
            continue
        }
        $levels = if ($model -eq 'Start') { 1..4 } else { 1 }
        foreach ($level in $levels) {
            foreach ($lane in 0,1) {
                foreach($rear in 0,1) { Test-LandingDeck $node $level $lane 0 $rear }
            }
        }
    }
} finally {
    $zip.Dispose()
}
