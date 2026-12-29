# Cierre de presentación y consola · #17

Referencia edb08ec71341c72d6f33c5525f12dd541823598c y propuesta 6d3c183633f454f082b7efd2711ad6022ba6240e. Se reutilizaron las compilaciones Release de producción de las campañas respectivas. Las pruebas añadidas y este suplemento no cambian los binarios de producción.

## Rendimiento

Windows, .NET 10, Observe profile, semilla 42, 1000 fundadores y límite indicado. Procesos consecutivos en orden base, propuesta, propuesta, base para cada escenario. Calentamiento independiente de 30 pasos y recolección antes de medir. Asignación acumulada media en MB decimales y máximo residente de los dos procesos de cada versión. GC medio por generación.

| Ruta y ciclos | Versión | Segundos observados | Media s | ciclos/s | MB asignados | Pico MB | GC 0/1/2 | Δ tiempo |
|---|---|---|---:|---:|---:|---:|---|---:|
| Normal 100 | Antes | 3.231 / 3.837 | 3.534 | 28.297 | 919.527 | 81.392 | 148.5/27.5/8.5 | — |
| Normal 100 | Después | 3.732 / 3.338 | 3.535 | 28.288 | 918.778 | 70.234 | 148/28/8 | 0.03 % |
| Rápido 100 | Antes | 1.771 / 2.087 | 1.929 | 51.849 | 329.396 | 68.637 | 52.5/6/1 | — |
| Rápido 100 | Después | 1.764 / 1.927 | 1.845 | 54.192 | 331.332 | 60.469 | 54/6.5/2 | -4.32 % |
| Normal 1000 | Antes | 79.854 / 80.918 | 80.386 | 12.440 | 17437.898 | 83.464 | 2745/597/183.5 | — |
| Normal 1000 | Después | 80.829 / 82.905 | 81.867 | 12.215 | 17443.520 | 81.764 | 2747.5/595/185.5 | 1.84 % |
| Rápido 1000 | Antes | 20.039 / 18.986 | 19.512 | 51.250 | 5918.260 | 86.524 | 960/239.5/34.5 | — |
| Rápido 1000 | Después | 19.365 / 19.129 | 19.247 | 51.957 | 5913.606 | 80.790 | 962/240.5/36.5 | -1.36 % |

No se observó una degradación media superior al 5 %. Dos repeticiones son una comparación local y no garantizan tiempos en otros equipos.

## Estructura y cultura

Se repitió el recuento Roslyn descrito en [8.1.1](../Performance/PHASE_8_1_1_PERFORMANCE.md). El máximo corresponde a Step.

| Métrica del motor | Base | #17 |
|---|---:|---:|
| Líneas físicas | 4222 | 3506 |
| Métodos sin constructor ni accesores | 8 | 7 |
| Complejidad estimada de Step | 98 | 68 |
| Suma de complejidades | 120 | 88 |
| Sitios WriteLine directos | 68 | 0 |
| Llamadas a SimulationPresenter, incluido FormatPatch | 0 | 34 |
| Llamadas a impresores especializados | 3 | 3 |

El constructor conserva ISimulationOutput. El campo de salida directa da paso a un presentador por motor. Continúan las dependencias de los impresores de variación y distancia.

Se compararon ocho transcripciones completas hasta C100 de las dos compilaciones, con semilla 42, 100 fundadores, intervalo 25 y ambas rutas en es-DO, en-US, es-ES y cultura invariante. Los ocho hashes coinciden con su propia referencia. PresentationTests conserva las huellas de la base y restaura la cultura en finally. Se conserva además la prueba de intervalo 7. No se modificó la cultura del motor.

Se revisaron los archivos de la campaña anterior, las cinco regresiones largas y los controles de 8.1.2. Se mantienen los límites de cobertura del [informe](PHASE_8_1_2_REPORT.md).
