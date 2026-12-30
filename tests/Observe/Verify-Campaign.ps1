param([Parameter(Mandatory)][string]$App,
      [Parameter(Mandatory)][string]$Base,
      [Parameter(Mandatory)][string]$Candidate,
      [Parameter(Mandatory)][string]$OutputDir,
      [switch]$Generate)
$ErrorActionPreference='Stop'
New-Item -ItemType Directory -Force $OutputDir | Out-Null
if ($Generate) { New-Item -ItemType Directory -Force $Candidate | Out-Null }
foreach ($seed in 42,123,2026,9999,123456,98765) {
    $end=if ($seed -eq 98765) {1600} else {1000}
    foreach ($m in 'normal','fast') {
        $id="$seed-$m"
        if ($Generate) {
            dotnet $App project "$Candidate/$id" $seed $m 5000 $end
            if ($LASTEXITCODE) { throw $id }
        }
        $log="$OutputDir/$id.diff"
        $reply=dotnet $App compare-project "$Base/$id" "$Candidate/$id" $log
        $status=$LASTEXITCODE
        if ($reply -notmatch "^Rows=$($end+1) Differences=(\d+) CSV=equal$") { throw "$id $reply" }
        $count=[int]$Matches[1]
        $rows=@(Get-Content $log)
        if ($count -ne $rows.Count -or $status -ne [int]($count -gt 0)) { throw $id }
        foreach ($line in $rows) {
            $v=$line|ConvertFrom-Json
            if ($m -ne 'normal' -or $v.seed -ne $seed -or $v.cycle%25 -or
                $v.path -cnotmatch '^\$\.Result\.MorphologyDivergence\.(SpeciesAssignment\.MeanAssignedGeneticDistance|SpeciesGroups\[\d+\]\.Dimensions\[\d+\]\.(Average|StandardDeviation))$') {
                throw $line
            }
        }
        "$id $reply"
    }
    dotnet $App verify-modes "$Candidate/$seed-normal" "$Candidate/$seed-fast" "experiments/phase-8.1.0/trajectories/$seed.csv" $end
    if ($LASTEXITCODE) { throw $seed }
}
