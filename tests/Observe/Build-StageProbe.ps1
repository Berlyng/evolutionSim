param([Parameter(Mandatory)][string]$Destination)
# Exclusivo de 4d024b4. Trabaja en una copia nueva fuera del repositorio.
$ErrorActionPreference='Stop'
$root=(Resolve-Path "$PSScriptRoot/../..").Path
$dir=[IO.Path]::GetFullPath($Destination,(Get-Location).Path)
if ((Test-Path $dir) -or $dir.StartsWith($root,[StringComparison]::OrdinalIgnoreCase)) {throw 'Elija una ruta externa nueva'}
New-Item -ItemType Directory -Path "$dir/tests" -Force | Out-Null
foreach($part in 'EvolutionSim','tests/Observe'){
    Get-ChildItem "$root/$part" -File -Recurse | Where-Object {
        $_.Extension -in '.cs','.csproj' -and $_.FullName -notmatch '[\\/](obj|bin)[\\/]'
    } | ForEach-Object {
        $target=Join-Path $dir ([IO.Path]::GetRelativePath($root,$_.FullName))
        New-Item -ItemType Directory -Path (Split-Path $target) -Force | Out-Null
        Copy-Item -LiteralPath $_.FullName -Destination $target
    }
}
$path="$dir/EvolutionSim/Simulation/SimulationEngine.cs"
$lines=Get-Content $path
if ($lines.Count -ne 2718 -or $lines[262] -notmatch 'AdvanceEnvironment'){throw 'Revisión incompatible'}
$marks=@{263='Environment';265='Feed';267='Energy';270='Move';272='Dispatch';328='MigrationTracker';
333='Eligibility';341='Reproduce';349='Parents';353='Close';355='BoomBust';401='Census';
403='StatisticsAndProjections';1511='Result';1550='PresentationAndReports';
2271='Reproduce';2279='Close';2281='Census';2283='FastResult'}
$copy=for($i=1;$i -le $lines.Count;$i++){
    if($marks.ContainsKey($i)){ 'StageProbe.Mark("'+$marks[$i]+'");' }
    if($i -eq 2232){'StageProbe.Mark(null);'}
    $lines[$i-1]
}
Set-Content $path $copy
@'
using System.Diagnostics;
using System.Text.Json;
namespace EvolutionSim.Simulation;
internal static class StageProbe
{
    static readonly Dictionary<string, long[]> Totals = new();
    static string? last;
    static long ticks, allocated;
    static StageProbe() => AppDomain.CurrentDomain.ProcessExit += (_, _) =>
        File.WriteAllText(Environment.GetEnvironmentVariable("STAGE_REPORT")!,
            JsonSerializer.Serialize(new { Stopwatch.Frequency, Totals }));
    public static void Mark(string? next)
    {
        long now = Stopwatch.GetTimestamp();
        long bytes = GC.GetAllocatedBytesForCurrentThread();
        if (last != null)
        {
            if (!Totals.TryGetValue(last, out var v)) Totals[last] = v = new long[3];
            v[0] += now - ticks;
            v[1] += bytes - allocated;
            v[2]++;
        }
        last = next;
        allocated = GC.GetAllocatedBytesForCurrentThread();
        ticks = Stopwatch.GetTimestamp();
    }
}
'@ | Set-Content "$dir/EvolutionSim/StageProbe.cs"
dotnet build "$dir/tests/Observe" -c Release -o "$dir/app"
if($LASTEXITCODE){throw 'Error de compilación'}
