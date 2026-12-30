# Recolección y pausas

C1000 normal registró pausas de 1,08 y 1,06 s. En rápido fueron 0,43 y 0,44 s. Se usa la diferencia de GC.GetTotalPauseDuration, distinta de CPU consumida por el recolector. Las asignaciones de vida corta explican presión de recolección sin implicar que todo ese volumen siga residente. Véanse [muestras](../../experiments/phase-8.1.6/paired/runs.jsonl) y [medias generacionales](../../experiments/phase-8.1.6/summaries/series.csv).

En C10000 rápido natural las pausas representaron 2,48 % del tiempo. La ejecución adicional con muestreo registró 11182/2753/356 colecciones de generaciones 0/1/2 y entre 0 y 11,04 MB de LOH según SizeAfterBytes de la última recolección disponible. Un valor cero no prueba ausencia de asignaciones grandes. El heap observado varió entre 12,62 y 46,66 MB. Estos datos favorecen investigar materializaciones antes de modificar políticas de GC.
