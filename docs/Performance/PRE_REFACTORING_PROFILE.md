# Perfil antes de extraer componentes

Se usó dotnet-trace 9.0.661903 externo sobre .NET 10.0.16 x64, Release, Windows, i5-10505. Semilla 42, 1000 fundadores, 30 pasos de calentamiento en otro motor y 150 medidos, salida nula. Ambas rutas cerraron con 10753 individuos. Una captura por ruta bajo carga concurrente de la campaña. Las duraciones siguientes no sustituyen las [medianas de fase 8.0](PERFORMANCE_BASELINE.md).

| Ruta | Segundos medidos | MB asignados | Heap final MB | Residentes finales MB | Máximo residente MB | GC 0/1/2 |
|---|---:|---:|---:|---:|---:|---|
| Normal | 17.455 | 2003.30 | 19.42 | 69.09 | 82.50 | 321/68/19 |
| Rápida | 6.858 | 735.87 | 23.77 | 81.56 | 81.56 | 118/33/4 |

MB decimales. El máximo residente abarca la vida completa del proceso. Las asignaciones son el incremento de GC.GetTotalAllocatedBytes desde el fin del calentamiento. Un volumen acumulado alto puede coexistir con poca memoria viva. No se obtuvo atribución exacta de bytes por método.

## Tiempo inclusivo en pilas muestreadas

El denominador es tiempo de pilas bajo SimulationEngine.Step, incluido el calentamiento, 19908.36 ms normal y 8222.85 ms rápido. Las pilas se muestrean aproximadamente a 100 Hz. Se sumó una vez cada intervalo por familia activa. Las familias se solapan, especialmente colecciones y genética. No sumar los porcentajes. La captura estima tiempo de hilo y no instrucciones de CPU.

| Familia observada | Normal % | Rápido % |
|---|---:|---:|
| LINQ y colecciones genéricas | 71.37 | 66.75 |
| Calculadores diagnósticos, seguimiento y filogenia | 56.04 | 8.71 |
| Alimentación | 8.82 | 24.04 |
| Genética y expresión | 8.75 | 5.93 |
| Mapas, constructores y lambdas de Step | 7.04 | 0.95 |
| Reproducción | 5.89 | 17.32 |
| Migración | 4.77 | 13.46 |
| Movimiento local | 4.04 | 10.37 |
| Detector | 1.46 | 4.77 |
| Formato y salida identificables | 0.08 | 0.05 |

La categoría de proyección aproxima el coste de resultados, incluye otras lambdas y pierde métodos integrados por el JIT. La salida nula excluye renderizado de terminal. En 8.0 el coste adicional de consola redirigida a 100 pasos fue 4.7 ms entre medianas, menor que el ruido. La mayor fracción relativa de alimentación en rápido no prueba que tarde más. El detector fue medido antes de la diversificación. Conviene repetir cerca de un evento de confirmación antes de generalizar.

La referencia de 8.0 dio 2.643 frente a 0.963 s en 100 pasos, 147.389 frente a 43.933 s en 1000 y 526.083 s en 10000 rápidos. Esta observación respalda investigar primero la enumeración repetida dentro de diagnósticos, luego materialización de resultados y consultas por parche. Antes de optimizar, extraer sólo las proyecciones puras y volver a medir con misma población y ruta.

## Reproducción

```powershell
dotnet build tests/Observe -c Release
foreach ($mode in 'normal','fast') {
  dotnet-trace collect --profile dotnet-sampled-thread-time,dotnet-common --format Speedscope -o "$mode.nettrace" --show-child-io -- dotnet tests/Observe/bin/Release/net10.0/Observe.dll profile $mode 150
  ./tests/Observe/Measure-Stacks.ps1 "$mode.speedscope.json"
}
```

Las [muestras procesadas](../../experiments/phase-8.1.0/profile/) excluyen rutas, archivos de traza grandes y datos de otras aplicaciones. Sin instrumentación interna.
