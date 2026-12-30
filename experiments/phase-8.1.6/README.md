# Repetición de la campaña 8.1.6

Desde la raíz con PowerShell 7 y .NET 10 sobre Windows. Usar un directorio nuevo por serie, pues el banco añade filas. Los datos compactos usan JSON Lines con parámetros completos de ejecución sobre SimulationConfig.Default. La clave de cada intento combina serie, posición en el archivo, revisión, modo, semilla, tamaño y límite. La revisión corresponde al motor. Para todas las filas se aplica [este entorno](environment/host.json). Los perfiles y mundos heredan 4d024b4. No guardar trazas grandes en Git.

## Preparación

```powershell
dotnet restore EvolutionSim.slnx
dotnet build EvolutionSim.slnx -c Release --no-restore
dotnet test EvolutionSim.Tests -c Release --no-build
$lab=Join-Path ([IO.Path]::GetTempPath()) ([guid]::NewGuid().ToString())
New-Item -ItemType Directory $lab
dotnet build tests/Observe -c Release -o "$lab/current"
$app="$lab/current/Observe.dll"
git archive --format=zip -o "$lab/old.zip" df249dfe07e149ed6412d425ffadb37fa190116d
Expand-Archive "$lab/old.zip" "$lab/src"
dotnet build "$lab/src/tests/Observe" -c Release -o "$lab/reference"
Copy-Item "$lab/current" "$lab/previous" -Recurse
Copy-Item "$lab/reference/EvolutionSim.dll" "$lab/previous"
$old="$lab/previous/Observe.dll"
```

## Regresión y experimentos

```powershell
# Generar las referencias solo en almacenamiento temporal si faltan las trazas archivadas.
New-Item -ItemType Directory "$lab/base"
foreach ($s in 42,123,2026,9999,123456,98765) {
  $end=if ($s -eq 98765) {1600} else {1000}
  foreach ($m in 'normal','fast') {dotnet $old project "$lab/base/$s-$m" $s $m 5000 $end}
}
./tests/Observe/Verify-Campaign.ps1 -App $app -Base "$lab/base" -Candidate "$lab/new" -OutputDir "$lab/diff" -Generate
dotnet $old project "$lab/control-old" 98765 normal 1600 1600
dotnet $app project "$lab/control" 98765 normal 1600 1600
dotnet $app compare-project "$lab/control-old" "$lab/control" "$lab/control.diff"
foreach ($series in 'paired','scale','long','extended') {
  ./tests/Observe/Run-Series.ps1 -App $app -Previous $old -Series $series -Directory "$lab/$series"
}
$run='./tests/Observe/Run-Benchmark.ps1'
foreach ($n in 100,500,1000,2500,5000,10000,25000) {
  foreach ($c in 500,1000) {
    & $run -App $app -Revision 4d024b4 -OutputDir "$lab/deep" -Population $n -Cycles $c -Warm 0 -Seconds 90
  }
}
& $run -App $app -Revision 4d024b4 -OutputDir "$lab/extra" -Cycles 25000 -Sample 250 -Seconds 600
```

compare-project devuelve 1 cuando hay diferencias. Revisar todas las rutas antes de interpretar el resultado. El ensayo adicional puede terminar al alcanzar el presupuesto y conservar la fila parcial. Evaluar los límites de cada equipo antes de escalar. No ejecutar campañas en paralelo.

## Diagnóstico separado

```powershell
# Solo si falta, instalar en directorio temporal
dotnet tool install dotnet-trace --tool-path "$lab/tools" --version 9.0.661903
./tests/Observe/Build-StageProbe.ps1 -Destination "$lab/probe"
foreach ($m in 'normal','fast') {
  & $run -App $app -Revision 4d024b4 -OutputDir "$lab/cpu" -Cycles 150 -Mode $m -Profiler "$lab/tools/dotnet-trace.exe"
  ./tests/Observe/Rank-Stacks.ps1 -Path "$lab/cpu/$m-42-150-1.speedscope.json" > "$lab/cpu/$m.json"
  dotnet $app allocations $m > "$lab/alloc-$m.json"
  $env:STAGE_REPORT="$lab/probe/$m.json"
  dotnet "$lab/probe/app/Observe.dll" bench $m 42 1000 150 0 0 180 1200 "$lab/probe/runs.jsonl" 4d024b4
  $env:STAGE_REPORT="$lab/probe/$m-check.json"
  dotnet "$lab/probe/app/Observe.dll" project "$lab/probe/$m" 42 $m 100 100
  dotnet $old project "$lab/old-$m" 42 $m 100 100
  dotnet $app compare-project "$lab/old-$m" "$lab/probe/$m" "$lab/probe/$m.diff"
}
foreach ($n in 1,2,4,8,16) {
  foreach ($a in 'false','true') {dotnet $app worlds $n $a >> "$lab/worlds.jsonl"}
}
```

En stages los vectores contienen ticks, bytes y llamadas. Frequency convierte ticks a segundos. En isolation hay 200 fundadores por mundo, C30, semillas consecutivas desde 42, modo normal en índices pares y rápido en impares. retained estima el incremento administrado tras GC. En long y extra las muestras de censo guardan índices regionales en orden Valle, Bosque y Llanura. La memoria está en bytes y los tiempos en segundos salvo ms, que cubre el intervalo reciente. Los contadores de nacimientos, bajas y migraciones son acumulativos.

## Regenerar resúmenes

Con Node 24 ejecutar `node experiments/phase-8.1.6/summarize.mjs` desde la raíz. Lee los archivos publicados y regenera CSV y doce SVG en summaries. Para otros datos usar una copia del directorio y conservar el esquema y los nombres. El workflow performance.yml es manual, con un subconjunto acotado de escenarios y artefactos durante siete días. GitHub puede exigir que el archivo exista en la rama predeterminada para mostrar workflow_dispatch. No se configuraron umbrales de rendimiento en la CI habitual.

Tras regenerar, ejecutar `node experiments/phase-8.1.6/verify.mjs` para comprobar las series publicadas. deep amplía la escala en frío y extra contiene C25000 con el mismo esquema que long. El comprobador exige los tamaños y las seis referencias de esta campaña.
