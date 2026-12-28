param([string]$Root = $PSScriptRoot)
$ErrorActionPreference = 'Stop'
$total = 0
foreach ($seed in 42,123,2026,9999,123456,98765) {
    $rows = @(Import-Csv -LiteralPath "$Root/biodiversity/$seed.csv")
    $pair = Get-Content "$Root/equivalence/$seed.json" -Raw | ConvertFrom-Json
    $summary = Get-Content "$Root/summaries/$seed.json" -Raw | ConvertFrom-Json
    $limit = if ($seed -eq 98765) {1600} else {1000}
    if ($pair.stop -or $pair.compared -ne ($limit+1) -or $rows.Count -ne 201 -or
        $summary.CurrentCycle -ne 5000 -or $summary.Population -ne [int]$rows[-1].population -or
        $summary.Lineages.Count -ne [int]$rows[-1].lineages) { throw "Incomplete seed $seed" }
    $total += $pair.compared
    for ($i=0; $i -lt $rows.Count; $i++) {
        $row = $rows[$i]
        if ([int]$row.cycle -ne 25*$i -or [int]$row.population -ne (1000+[int]$row.births-[int]$row.deaths) -or
            [int]$row.population -ne ([int]$row.valley+[int]$row.forest+[int]$row.plain)) {
            throw "Balance seed=$seed cycle=$($row.cycle)"
        }
    }
    foreach ($point in $pair.checks) {
        if (!$point.Equal -or $point.leftHash -cne $point.rightHash) { throw "Digest seed=$seed cycle=$($point.Cycle)" }
    }
    if ($seed -eq 98765) {
        $control = $pair.checks[-1]
        if ($control.Cycle -ne 1600 -or $control.Population -ne 1971 -or $control.Species -ne 2 -or
            ($control.Regions -join '/') -ne '369/917/685') { throw 'Historic control' }
    } else {
        $baseline = Get-Content "$PSScriptRoot/../../tests/Baselines/$seed.json" -Raw | ConvertFrom-Json
        foreach ($point in $baseline.Data.points) {
            $observed = @($pair.checks | Where-Object Cycle -eq $point.CurrentCycle)
            if ($observed.Count -ne 1 -or $observed[0].Population -ne $point.Population -or
                ($observed[0].Regions -join '/') -ne ($point.Regions.Population -join '/') -or
                $observed[0].Species -ne $point.Species.Count) { throw "Reference seed=$seed cycle=$($point.CurrentCycle)" }
        }
    }
    "$seed OK"
}
"Compared states: $total"
