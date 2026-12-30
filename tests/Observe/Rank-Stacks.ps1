param([Parameter(Mandatory)][string]$Path)
$ErrorActionPreference='Stop'
$trace=Get-Content -Raw $Path | ConvertFrom-Json -AsHashtable
$names=foreach($frame in $trace.shared.frames){ $frame.name.Split('(')[0] }
$self=@{}
$inclusive=@{}
$groups=@{}
$total=0
foreach($p in $trace.profiles){
    if ($p.type -ne 'evented' -or $p.unit -ne 'milliseconds'){throw 'Formato incompatible'}
    $stack=[Collections.Generic.List[string]]::new()
    $previous=0
    $depth=-1
    foreach($e in $p.events){
        $dt=$e.at-$previous
        $previous=$e.at
        if($depth -ge 0 -and $dt -gt 0){
            $total+=$dt
            $leafIndex=$stack.Count-1
            if($stack[$leafIndex] -eq 'CPU_TIME'){$leafIndex--}
            $leaf=$stack[$leafIndex]
            $self[$leaf]+=$dt
            $group='Otros'
            $seen=@{}
            for($j=$depth;$j -lt $stack.Count;$j++){
                $name=$stack[$j]
                if($name -eq 'CPU_TIME'){continue}
                if(!$seen[$name]){ $inclusive[$name]+=$dt; $seen[$name]=$true }
                if($group -ne 'Otros'){continue}
                if($name -match 'StepStages\.([^.<]+)$'){ $group=$Matches[1] }
                elseif($name -match 'SimulationPresenter|Printer\.|SimulationOutput\.'){$group='Salida'}
                elseif($name -match 'Tracker\.'){$group='Trackers'}
                elseif($name -match 'Calculator\.|PhylogenyBuilder\.|EvolutionSim\.Statistics'){$group='Estadísticas'}
                elseif($name -match 'StepResult\.|StepResult\+|StepResult$'){$group='DTO'}
            }
            $groups[$group]+=$dt
        }
        if($e.type -eq 'O'){
            $name=$names[$e.frame]
            if($name -match 'SimulationEngine\.Step$'){ $depth=$stack.Count }
            $stack.Add($name)
        }else{
            $stack.RemoveAt($stack.Count-1)
            if($stack.Count -eq $depth){$depth=-1}
        }
    }
}
if(!$total){throw 'No hay muestras dentro de Step'}
function Get-Ranking($map){
    $map.GetEnumerator() | Sort-Object Value -Descending | Select-Object -First 25 | ForEach-Object {
        [ordered]@{name=$_.Key;ms=[math]::Round($_.Value,3);pct=[math]::Round(100*$_.Value/$total,3)}
    }
}
[ordered]@{ms=$total;exclusive=@(Get-Ranking $self);inclusive=@(Get-Ranking $inclusive);groups=@(Get-Ranking $groups)} | ConvertTo-Json -Depth 5
