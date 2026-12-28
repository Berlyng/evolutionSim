param([Parameter(Mandatory)] [string] $Path)
# Duración inclusiva por familia dentro de Step. Las categorías pueden solaparse.
$trace = Get-Content -Raw -LiteralPath $Path | ConvertFrom-Json
$patterns = [ordered]@{
    Step = 'SimulationEngine\.Step\('
    Feeding = 'FeedingSystem\.Feed\('
    Movement = 'PatchMovementSystem\.Move\('
    Migration = 'MigrationSystem\.Migrate\('
    Reproduction = 'SexualReproductionSystem\.Reproduce\('
    Census = 'SpeciesDetectionSystem\.Detect\('
    Genetics = 'GeneticDistanceCalculator\.|GenomeMutator\.|GenomeRecombiner\.|GenomePhenotypeMapper\.|GenomeMorphologyMapper\.'
    Diagnostics = 'StatisticsCalculator\.|DiagnosticsCalculator\.|DivergenceCalculator\.|ImmigrantReproductiveSuccessCalculator\.|DiagnosticsTracker\.|PhylogenyBuilder\.|SpeciesHistoryTracker\.'
    Collections = 'System\.Linq\.|System\.Collections\.Generic\.'
    Projection = 'Simulation\w+StepResult\.\.ctor|SimulationEngine\.Map|SimulationEngine\+.*<Step>'
    Formatting = 'InterpolatedStringHandler\.|Number\.Format|System\.String\.Format|Printer\.|SimulationOutput\.WriteLine'
}
$totals = @{}
$frames = foreach ($item in $trace.shared.frames) {
    $matchesForFrame = foreach ($key in $patterns.Keys) {
        if ($item.name.Split('(')[0] + '(' -match $patterns[$key]) { $key }
    }
    [pscustomobject]@{ Tags = @($matchesForFrame) }
}
foreach ($profile in $trace.profiles) {
    if ($profile.type -ne 'evented' -or $profile.unit -ne 'milliseconds') { throw 'Expected evented ms' }
    $active = @{}
    $previous = 0
    foreach ($event in $profile.events) {
        $dt = $event.at - $previous
        if ($dt -gt 0 -and $active.Step -gt 0) {
            foreach ($key in $patterns.Keys) {
                if ($active[$key] -gt 0) { $totals[$key] += $dt }
            }
        }
        $previous = $event.at
        foreach ($key in $frames[$event.frame].Tags) {
            if ($event.type -eq 'O') { $active[$key]++ } else { $active[$key]-- }
        }
    }
}
if (!$totals.Step) { throw 'No Step samples' }
foreach ($key in $patterns.Keys) {
    [pscustomobject]@{ Area=$key; InclusiveMs=[math]::Round($totals[$key],2)
        Percent=[math]::Round(100*$totals[$key]/$totals.Step,2) }
}
