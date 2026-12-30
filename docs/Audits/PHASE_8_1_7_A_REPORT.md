# Project Genesis · Integridad temporal, genética y numérica

## Resultado del bloque 8.1.7-A

Base [5268ac2abbcfb1291e24a38f4ac700c5fd278a7c](https://github.com/Berlyng/evolutionSim/commit/5268ac2abbcfb1291e24a38f4ac700c5fd278a7c), develop limpio tras #26 y #25 cerrada. Se utilizaron ramas secuenciales. Los dos primeros cambios están integrados. El tercero se entrega a revisión. No se modificaron main, las referencias oficiales, SimulationConfig ni los algoritmos de evolución. Los seis asuntos científicos y técnicos restantes no se corrigieron.

| Issue | Rama | PR | CI | Merge | Estado |
|---|---|---|---|---|---|
| [#20](https://github.com/Berlyng/evolutionSim/issues/20) | fix/issue-20-sincronizacion-temporal | [#27](https://github.com/Berlyng/evolutionSim/pull/27) | [Correcto](https://github.com/Berlyng/evolutionSim/actions/runs/52801146937) | [ad9808c](https://github.com/Berlyng/evolutionSim/commit/ad9808c4e50d4f7b33a6214473eb6a8b663d714d) | Cerrada |
| [#19](https://github.com/Berlyng/evolutionSim/issues/19) | fix/issue-19-proteccion-catalogo-genetico | [#28](https://github.com/Berlyng/evolutionSim/pull/28) | [Correcto](https://github.com/Berlyng/evolutionSim/actions/runs/52804670259) | [556b9bd](https://github.com/Berlyng/evolutionSim/commit/556b9bd959967e2d5b3b0d7842e290ade8430ba6) | Cerrada |
| [#2](https://github.com/Berlyng/evolutionSim/issues/2) | fix/issue-2-estadisticas-poblacion-vacia | [#29](https://github.com/Berlyng/evolutionSim/pull/29) | [Checks del último commit](https://github.com/Berlyng/evolutionSim/pull/29/checks) | Sin fusionar | Abierta |

GitHub confirmó ambos merges. Tras cada fetch y avance local por fast-forward se comparó el árbol de develop con el SHA revisado, sin diferencias. Los identificadores de implementación son c35699b2016176be2bc2a819d6f0a88aa0dcc65e, 4c14d0f65ac684957c7032072dd042124c15aed8 y b690786e1c592bf8f01d53c960b1b34ca3bf7e92. Los commits documentales posteriores no cambian los binarios. Los dos primeros PR terminan en ea2d6711534f0a8e0f1d9b6a10ff0f72d99fdd1b y 007ed634f1a8e5a17376c0b1c9e75ddf72ab76b2.

## Contratos y compatibilidad

1. [#20](ISSUE_20_RESOLUTION.md). Se reprodujeron 3/0, 4/1 y el avance inverso 0/1. Step autoriza el avance y Worldd.Cycle es la única lectura de tiempo. AdvanceTo acepta repetir el ciclo actual. Otros índices y el avance directo del mundo vinculado lanzan InvalidOperationException antes de mutar. Los mundos independientes conservan el avance. Se mantiene la firma pública y se rechaza un mundo nulo al construir el estado. No se puede desajustar el par de relojes por estas API. La manipulación externa de listas y las llamadas concurrentes no quedan cubiertas.
2. [#19](ISSUE_19_RESOLUTION.md). Un proceso aislado pudo reemplazar Speed por Size en los arrays originales. CatalogList conserva orden e identidad de rasgos y no expone almacenamiento editable. La distancia y la herencia comparten lectura. Definitions deja de copiar por consulta. Los casts anteriores dejan de funcionar. Una simulación ordinaria no puede alterar el orden de otra. La verificación de 32 parejas y mutaciones y del siguiente sorteo se complementó con trayectorias e intercalado de mundos.
3. [#2](ISSUE_2_RESOLUTION.md). Se reprodujeron 16 valores no finitos y seis extremos centinela. Si no hay muestra siguen siendo matemáticamente indefinidos las medias, desviaciones y extremos. Population igual a cero distingue ausencia de un cero observado. Se mantienen los eventos y los recursos reales. JSON estricto funciona con entradas válidas, incluidas las vacías. La rama no vacía conserva errores auténticos. Cambia la señal para consumidores que detectaban ausencia por NaN.

## Indicadores

| Indicador | Antes | Después | Diferencia |
|---|---:|---:|---:|
| Pruebas automatizadas |105|116|+11|
| Incidencias abiertas del inventario de nueve |9|7|−2|
| Tiempo normal C1000 |75,094 s|71,900 s|−4,25 %|
| Tiempo rápido C1000 |18,874 s|18,610 s|−1,40 %|
| Asignación normal C1000 |17439,657 MB|17433,697 MB|−5,960 MB|
| Asignación rápida C1000 |5913,111 MB|5910,899 MB|−2,212 MB|
| Divergencias biológicas inesperadas |0|0|0|
| Divergencias textuales inesperadas |0|0|0|

El recuento de incidencias usa el inventario técnico de 8.1.6. Incluyendo tickets administrativos de otras fases, la consulta de issues abiertas pasó de 16 a 14. #2 permanece abierta.

## Pruebas y regresión

Se restauró la solución inicial y se compilaron Release, WPF y Observe por revisión. Las suites completas pasaron 105, 109, 111 y 116 casos respectivamente, con cero omisiones. Incluyen cinco pruebas largas y 25 puntos en cada corte. Se añadieron cuatro casos temporales, dos genéticos y cinco numéricos. Cambiaron solo dos expectativas que fijaban defectos. La comprobación WPF cubre compilación y contratos, sin prueba visual. Los casos de aislamiento, reinicio, intercalado, rechazo y extinción pasaron. No acreditan seguridad entre hilos.

En cada versión se ejecutó el control normal 98765 con límite 1600. Resultado 1971, Valle 369, Bosque 917, Llanura 685 y dos especies. Cada cambio también se contrastó con el binario inmediatamente anterior y la base acumulada, C0–100 normal y rápido, límite 100. Los tres informes de incidencia desglosan las diferencias de #12 por comparación.

La campaña final generó doce trazas nuevas con Observe de b690786 y límite 5000. Se usó project para la ruta normal, project-finish para la rápida y verify-modes para las cadenas por semilla. Verify-Campaign.ps1 comparó las nuevas contra los datos archivados del motor vigente en 8.1.6. Se validó que el binario archivado y la compilación de 5268ac2 coincidían en las 5523 firmas y 5521 cuerpos IL. El límite 5000 evita forzar un cierre normal en el corte rápido.

| Semilla | Estados | N / grupos C1000 | N / grupos C5000 rápido | Valores #12 normales |
|---|---:|---|---|---:|
|42|1001|4467 / 1|7142 / 2|449|
|123|1001|2082 / 1|9447 / 2|478|
|2026|1001|1587 / 1|6965 / 2|432|
|9999|1001|12120 / 1|9862 / 3|479|
|123456|1001|8128 / 1|7337 / 2|479|
|98765|1601|2625 / 1|3933 / 2|689|

Los 6606 pares coinciden en orden, identidad canónica, parentesco, energía, genomas, fenotipos, entorno, recursos, clima, biomasa, censo, candidatos, historia y linajes observados. Se compararon 13212 registros de presentación y 12 CSV idénticos. Las extensiones verifican totales finales después del corte. En rápido las trazas no presentaron diferencias. En normal se registraron 3006 diferencias en MorphologyDivergence, 1289 Average, 1471 StandardDeviation y 246 MeanAssignedGeneticDistance. Ejemplo en 42 C25, desviación de grupo 0 dimensión 0 de 0.16851158462067115 a 0.16851158462067103. Todas las rutas se comprobaron sin tolerancia global. La variabilidad preexistente entre procesos está documentada en el [control D](../Testing/EXECUTION_MODE_REGRESSION.md). No se ha determinado su causa última.

## Rendimiento Release

Se alternaron procesos con tests/Observe/Run-Series.ps1, serie paired, 30 ciclos de calentamiento, semilla 42, 1000 fundadores, cinco repeticiones en C100 y dos en C1000 por modo y versión. Medias de tiempos, asignación y colecciones. Máximo de picos residentes. Sin perfilador. Los registros históricos de 8.1.6 fueron 76,61 y 19,64 s. Para el cambio porcentual se usaron los binarios alternados en la sesión actual. No se observa degradación global sostenida superior al 5 %. No se atribuye causalidad a las mejoras aparentes.

| Escenario | Revisión | s | ciclos/s | MB asignados | Pico MB | GC 0/1/2 | Δ tiempo |
|---|---|---:|---:|---:|---:|---|---:|
| normal 100 | 5268ac2 | 3.389 | 29.510 | 920.721 | 66.822 | 147.8/27.4/10 | — |
| normal 100 | b690786 | 3.448 | 28.998 | 919.141 | 67.658 | 148.4/28.4/9.8 | 1.76 % |
| fast 100 | 5268ac2 | 1.875 | 53.325 | 331.500 | 63.468 | 52.6/6.6/1.6 | — |
| fast 100 | b690786 | 1.887 | 53.006 | 331.713 | 63.029 | 52.6/6/1.6 | 0.60 % |
| normal 1000 | 5268ac2 | 75.094 | 13.317 | 17439.657 | 76.182 | 2772.5/610.5/212 | — |
| normal 1000 | b690786 | 71.900 | 13.908 | 17433.697 | 79.245 | 2775/614.5/215.5 | -4.25 % |
| fast 1000 | 5268ac2 | 18.874 | 52.983 | 5913.111 | 75.391 | 969.5/253.5/46 | — |
| fast 1000 | b690786 | 18.610 | 53.735 | 5910.899 | 73.875 | 969.5/253.5/45.5 | -1.40 % |

La evaluación específica del catálogo comparó el código tras #20 con el de #19 en orden anterior, nuevo, nuevo, anterior.

| Escenario | Revisión | s | ciclos/s | MB asignados | Pico MB | GC 0/1/2 | Δ tiempo |
|---|---|---:|---:|---:|---:|---|---:|
| normal 1000 | issue20 | 71.567 | 13.973 | 17434.680 | 76.141 | 2775.5/616/215.5 | — |
| normal 1000 | issue19 | 70.392 | 14.206 | 17442.573 | 76.136 | 2773/619/213.5 | -1.64 % |
| fast 1000 | issue20 | 18.595 | 53.778 | 5911.865 | 76.173 | 967.5/245/44.5 | — |
| fast 1000 | issue19 | 17.868 | 55.965 | 5918.999 | 75.751 | 969/243.5/44.5 | -3.91 % |

## Alcance y decisiones pendientes

[Archivos #27](https://github.com/Berlyng/evolutionSim/pull/27/files) · [Archivos #28](https://github.com/Berlyng/evolutionSim/pull/28/files) · [Archivos #29](https://github.com/Berlyng/evolutionSim/pull/29/files). En producción se tocaron SimulationEngine, SimulationState, StepStages y Worldd para el reloj, GenomeTraitCatalog para el catálogo y SimulationStatisticsCollector para el caso vacío. Se adaptó el marcador del perfilador al nuevo desplazamiento de líneas y se añadió tests/CatalogProbe. Se actualizaron pruebas y documentación. No se modificaron los contratos CSV ni la salida ordinaria.

- #3 y #9 requieren decidir cómo distinguir grupo detectado, grupo vivo, extinción, continuidad y sustitución sin identidad heredada válida. El último censo puede seguir visible tras una extinción.
- #4 requiere precisar si 24 loci limita solo la innovación o también la herencia y cómo tratar excedentes. Es una decisión biológica.
- #7 requiere definir qué historia demográfica debe conservar el modo rápido. #8 exige versionar o reparar la relación entre cabeceras y filas. #12 requiere identificar la fuente de variación sin ocultar campos.
- El reloj multiescala aún necesita unidades, calendario, límites de biosfera y sincronización entre resoluciones. Para persistir faltan cursores de RNG, identidad y orden, estado de sistemas, detección, historia, versión de catálogo y pruebas de restauración. Véanse los [requisitos](../Persistence/FUTURE_PERSISTENCE_REQUIREMENTS.md).

La base permite proponer la revisión taxonómica y genética de 8.1.7-B tras integrar el último PR y acordar criterios científicos. Ese bloque queda fuera del trabajo realizado.
