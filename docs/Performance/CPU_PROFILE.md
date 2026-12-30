# Perfil de pilas

dotnet-trace 9.0.661903, dotnet-sampled-thread-time y conversión Speedscope. Dos procesos, semilla 42, 1000 fundadores, 30 ciclos de calentamiento y 150 de medición, población final 10753. El perfil cubre ambos motores y solo cuenta intervalos dentro de SimulationEngine.Step. Muestrea tiempo de hilo, aproximación de coste, sin contadores de hardware. La primera categoría reconocida desde Step recibe el intervalo completo. El último marco visible distinto de CPU_TIME estima el coste propio. UNMANAGED_CODE_TIME conserva lo que no se resuelve. Los marcos en línea pueden faltar y las firmas genéricas se agrupan. No sumar los tiempos inclusivos.

[25 primeras posiciones propias e inclusivas normales](../../experiments/phase-8.1.6/cpu/normal.json) · [Rápidas](../../experiments/phase-8.1.6/cpu/fast.json)

| Ruta | Marco o familia | Tipo | % |
|---|---|---|---:|
|Normal|Calculadoras y estadísticas|Primera categoría|56,21|
|Normal|Enumerable.Average|Inclusivo|24,32|
|Normal|GenomeStructuralStatisticsCalculator.Calculate|Inclusivo|11,39|
|Normal|LocomotionSelectionDiagnosticsCalculator.Calculate|Inclusivo|10,24|
|Normal|ListWhereSelectIterator.MoveNext sobre GUID|Propio|10,36|
|Normal|ListWhereIterator.ToList|Propio|8,26|
|Normal|Genome.get_Size / get_Metabolism|Propio individual|7,91 / 7,87|
|Normal|ArraySortHelper.IntroSort|Propio|5,86|
|Rápida|StepStages.Move|Inclusivo|31,08|
|Rápida|FeedingSystem.Feed|Inclusivo|25,79|
|Rápida|MigrationSystem.Migrate|Inclusivo|17,85|
|Rápida|SexualReproductionSystem.Reproduce|Inclusivo|14,29|
|Rápida|ListWhereIterator.ToList|Propio|13,27|
|Rápida|Genome.get_Metabolism|Propio|9,89|
|Rápida|Span.CopyTo|Propio|7,32|

![Muestras](../../experiments/phase-8.1.6/summaries/cpu.svg)

Las rutas prioritarias son Step → cálculos y materializaciones en normal y Step → Move → Migrate en rápido. Los iteradores LINQ son compartidos entre llamadores. Las proporciones propias no identifican por sí solas una consulta concreta. Para atribuir bloques se usó el [experimento separado](EXECUTION_MODE_COSTS.md).
