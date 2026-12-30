# Mediciones naturales

| Escenario | Tiempo medio s | Ciclos/s | Pico MB | Asignación MB |
|---|---:|---:|---:|---:|
| Normal C100 | 3.68607 | 27.12916 | 66.99008 | 918.51588 |
| Rápido C100 | 1.83718 | 54.43128 | 61.26797 | 336.7073 |
| Normal C1000 | 76.60612 | 13.05379 | 77.93459 | 17441.26117 |
| Rápido C1000 | 19.63532 | 50.92863 | 75.99309 | 5914.49784 |
| Normal C1600 | 141.37423 | 11.31748 | 77.7257 | 28409.45062 |
| Rápido C1600 | 30.52619 | 52.41401 | 73.27334 | 9572.19749 |
| Rápido C5000 | 105.36311 | 47.45494 | 78.31962 | 32758.44957 |
| Rápido C10000 | 236.39801 | 42.30154 | 77.95507 | 68991.32956 |

[Protocolo](BENCHMARK_PROTOCOL.md) · [Muestras alternadas](../../experiments/phase-8.1.6/paired/runs.jsonl) · [Extensiones](../../experiments/phase-8.1.6/extended/runs.jsonl) · [Estadísticos y medidas por paso](../../experiments/phase-8.1.6/summaries/series.csv)

Semilla 42, N1000, salida nula. A y B cinco procesos por versión, C y D dos, E a H uno actual. Pico máximo entre procesos, media para tiempos y asignaciones. La etiqueta 4d024b4 identifica tanto la base de 8.1.6 como la implementación de 8.1.5. Con N1000, C1000 se contabilizaron 5937632 organismos-paso y 4467 finales. En C10000 fueron 62100894 y 6247. En ningún escenario principal se agotó el presupuesto.

| Ruta | Media df249df | Media 4d024b4 | Δ tiempo | CV anterior / actual |
|---|---:|---:|---:|---:|
|Normal 100|3,545|3,686|+3,98 %|8,29 / 6,62 %|
|Rápido 100|1,851|1,837|−0,77 %|5,79 / 4,92 %|
|Normal 1000|77,323|76,606|−0,93 %|2,27 / 2,48 %|
|Rápido 1000|19,173|19,635|+2,41 %|1,61 / 8,37 %|

Sin evidencia de cambio sostenido atribuible a la modularización. El cociente de tiempos de la versión nueva es 2,01 en C100, 3,90 en C1000 y 4,63 en C1600. Se calcularon reducciones de asignación del 63,34 % y 66,09 % en C100 y C1000. Los picos de memoria en C1000 se separan por menos de 2 MB.

La [auditoría 8.0](PERFORMANCE_BASELINE.md) registró medianas 147,389 y 43,933 s para C1000 en 978bf63. La [campaña 8.1.3](PHASE_8_1_3_PERFORMANCE.md) registró 75,800 y 19,498 s, y [8.1.4](PHASE_8_1_4_PERFORMANCE.md) publicó 77,260 y 19,250 s. Son antecedentes con carga, sesiones y protocolos diferentes. Solo se alternaron directamente 8.1.4 y 8.1.5.

![Rendimiento](../../experiments/phase-8.1.6/summaries/speed.svg)
![Asignaciones](../../experiments/phase-8.1.6/summaries/bytes.svg)
