param(
    [Parameter(Mandatory)][string]$App,
    [Parameter(Mandatory)][string]$Directory,
    [Parameter(Mandatory)][ValidateSet('paired','scale','long','extended')][string]$Series,
    [string]$Previous,
    [string]$Revision='4d024b4',
    [string]$PreviousRevision='df249df'
)
$ErrorActionPreference='Stop'
$run=Join-Path $PSScriptRoot 'Run-Benchmark.ps1'
switch ($Series) {
    'paired' {
        if (!$Previous) { throw 'Falta Previous' }
        foreach ($c in 100,1000) {
            $n=if ($c -eq 100) {5} else {2}
            foreach ($mode in 'normal','fast') {
                foreach ($r in 1..$n) {
                    foreach ($offset in 0,1) {
                        $old=($r+$offset)%2
                        $exe=if ($old) {$Previous} else {$App}
                        $rev=if ($old) {$PreviousRevision} else {$Revision}
                        & $run -App $exe -Revision $rev -OutputDir $Directory -Mode $mode -Cycles $c
                    }
                }
            }
        }
    }
    'scale' {
        foreach ($n in 100,500,1000,2500,5000,10000,25000,50000) {
            foreach ($c in 0,1,10,100) {
                & $run -App $App -Revision $Revision -OutputDir $Directory -Population $n -Cycles $c -Warm 0 -Seconds 60
                $row=Get-Content "$Directory/runs.jsonl" -Tail 1 | ConvertFrom-Json
                if ($row.peak -gt 600000000 -or $row.total -gt 35) { return }
            }
        }
    }
    'long' {
        foreach ($s in 42,9999,98765,123,2026,123456) {
            & $run -App $App -Revision $Revision -OutputDir $Directory -Seed $s -Cycles 5000 -Sample 250 -Seconds 480
        }
        & $run -App $App -Revision $Revision -OutputDir $Directory -Cycles 10000 -Sample 250 -Seconds 600
    }
    'extended' {
        foreach ($mode in 'normal','fast') {
            & $run -App $App -Revision $Revision -OutputDir $Directory -Mode $mode -Cycles 1600 -Seconds 480
        }
        foreach ($c in 5000,10000) {
            & $run -App $App -Revision $Revision -OutputDir $Directory -Cycles $c -Seconds 600
        }
    }
}
