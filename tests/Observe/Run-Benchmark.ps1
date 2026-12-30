param(
    [Parameter(Mandatory)][string]$App,
    [Parameter(Mandatory)][string]$Revision,
    [Parameter(Mandatory)][string]$OutputDir,
    [ValidateSet('normal','fast')][string]$Mode='fast',
    [int]$Seed=42, [int]$Population=1000, [int]$Cycles=100,
    [int]$Warm=30, [int]$Sample=0, [int]$Repeat=1,
    [int]$Seconds=600, [int]$MemoryMB=1200,
    [string]$Profiler
)
$ErrorActionPreference='Stop'
if ($Repeat -lt 1 -or $Seconds -lt 1 -or $MemoryMB -lt 1) { throw 'Presupuesto inválido' }
$dir=New-Item -ItemType Directory -Path $OutputDir -Force
$file=Join-Path $dir.FullName 'runs.jsonl'
foreach ($i in 1..$Repeat) {
    $start=[Diagnostics.ProcessStartInfo]::new()
    $start.FileName='dotnet'
    $start.UseShellExecute=$false
    if ($Profiler) {
        $start.FileName=$Profiler
        $trace=Join-Path $dir.FullName "$Mode-$Seed-$Cycles-$i.nettrace"
        foreach ($v in 'collect','--profile','dotnet-sampled-thread-time','--format','Speedscope','-o',$trace,'--','dotnet') {
            $start.ArgumentList.Add($v)
        }
    }
    foreach ($v in $App,'bench',$Mode,$Seed,$Population,$Cycles,$Warm,$Sample,$Seconds,$MemoryMB,$file,$Revision) {
        $start.ArgumentList.Add([string]$v)
    }
    $process=[Diagnostics.Process]::Start($start)
    try {
        while (!$process.WaitForExit(250)) {
            $process.Refresh()
            if ($process.WorkingSet64 -gt $MemoryMB*1000000L -or
                ([datetime]::Now-$process.StartTime).TotalSeconds -gt $Seconds+10) {
                $process.Kill($true)
                $process.WaitForExit()
                throw "Presupuesto externo agotado ($Mode, $Seed, $Population, $Cycles)"
            }
        }
        if ($process.ExitCode) { throw "Error $($process.ExitCode)" }
    } finally { $process.Dispose() }
    $row=Get-Content -LiteralPath $file -Tail 1 | ConvertFrom-Json
    if ($row.stop -in 'memory','time') { throw "Límite interno $($row.stop)" }
}
