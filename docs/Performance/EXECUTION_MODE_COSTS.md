# Costes por etapa

Build-StageProbe crea una copia externa compatible con el motor 4d024b4 y coloca marcas entre llamadas, sin tocar el proyecto de producción. Stopwatch y GC.GetAllocatedBytesForCurrentThread delimitan intervalos disjuntos. Semilla 42, N1000, C150, sin calentamiento, una medición por ruta. Incluye JIT, agregación de resultados y coste de lectura de marcas. Excluye fábrica y prólogo anterior a AdvanceEnvironment. Se midieron 149 resultados rápidos y un cierre completo. Ambas poblaciones finales fueron 10753. Al comparar procesos instrumentados desde C0 hasta C100 con la referencia de 8.1.4 hubo 42 y 11 diferencias exclusivamente #12 y ambos CSV iguales.

| Bloque | ms normal | % normal | MB normal | ms rápido | % rápido | MB rápido |
|---|---:|---:|---:|---:|---:|---:|
|AdvanceEnvironment|4,25|0,05|0,13|4,44|0,11|0,13|
|Feed|826,77|9,74|63,48|1048,40|24,88|63,48|
|ApplyEnergyCosts|303,62|3,58|0,17|429,08|10,18|0,17|
|Move|942,85|11,11|480,15|1320,81|31,34|483,53|
|CaptureEligibility|297,88|3,51|9,26|19,16|0,45|0,12|
|Reproduce|436,58|5,14|117,79|676,54|16,05|117,77|
|ObserveParents|322,18|3,79|126,81|26,60|0,63|1,99|
|ClosePopulation con o sin regiones|91,17|1,07|16,31|79,42|1,88|16,23|
|UpdateSpecies|126,77|1,49|5,01|184,70|4,38|5,01|
|Estadísticas y proyecciones|4962,41|58,45|1179,10|314,42|7,46|40,95|
|Presentación e informes|167,27|1,97|6,35|88,52|2,10|3,64|

[Detalle con recuentos, DTO y trackers](../../experiments/phase-8.1.6/summaries/stages.csv) · [Complejidad](ALGORITHMIC_COMPLEXITY.md)

![Etapas](../../experiments/phase-8.1.6/summaries/stages.svg)

Los siete bloques comunes de ambiente, alimentación, gasto, movimiento, reproducción, cierre y censo suman aproximadamente 32,18 % y 88,82 %. Incluyen balance vegetal, recuentos e historia. No equivalen a biología pura. El bloque estadístico incluye DTO secundarios y filogenia. La construcción superior normal ocupó 2,30 ms frente a 18,45 ms acumulados de preparación y construcción de resultados rápidos intermedios. RegisterMigrations y BoomBust normales sumaron 5,79 ms. El último bloque incluye diagnósticos de impresión además de formateo. La separación exacta entre toda estadística, historia y biología exigiría más instrumentación.

En el banco natural C1000 el cociente normal/rápido es 3,90 y la reducción de asignación es 66,09 %. Los dos modos usan salida nula. No se midió latencia de una terminal real. Los cambios de coste en operaciones idénticas entre perfiles cortos no establecen causalidad.
