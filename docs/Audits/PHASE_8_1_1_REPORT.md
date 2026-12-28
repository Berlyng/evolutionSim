# Project Genesis · Informe de fase 8.1.1

## Dictamen

Se extrajeron seis conversiones puras con sus contratos y sin cambiar el momento de ninguna lectura. Coinciden los estados biológicos, los campos extraídos y la presentación comprobada. La igualdad exacta de toda la telemetría normal queda abierta por la variabilidad anterior de tres campos morfológicos.

[PR #10](https://github.com/Berlyng/evolutionSim/pull/10) integrado en develop. Base exacta `7d52b8b48d678cc76903572c41677c59a8cebae5`. Rama `feature/phase-8.1.1-statistics-telemetry-extraction` creada desde el árbol limpio de esa revisión. [Issue #14](https://github.com/Berlyng/evolutionSim/issues/14). El PR #13 representa una propuesta más amplia y queda fuera de esta rama. Sin cambios en main ni en las referencias oficiales.

## Arquitectura y reversión

Antes, SimulationEngine transformaba directamente cada diagnóstico en resultados. Ahora delega las copias en CohortStatisticsMapper y PopulationStatisticsMapper, clases internas sin estado. Seis métodos y las llamadas directas a siete constructores salen del motor. No se elimina ningún servicio ni referencia de proyecto. [Diagrama y tipos](../Architecture/STATISTICS_PROJECTIONS.md) · [Clasificación y exclusiones](../Architecture/TELEMETRY_RESPONSIBILITIES.md).

| Cambio independiente | Commit |
|---|---|
| Contratos y comparación por campo | [be03c49](https://github.com/Berlyng/evolutionSim/commit/be03c49) |
| Verificación de estados y extensión | [1740ceb](https://github.com/Berlyng/evolutionSim/commit/1740ceb) |
| MapCohort | [0020b1c](https://github.com/Berlyng/evolutionSim/commit/0020b1c) |
| MapThermalRegulationCohort | [e918f8c](https://github.com/Berlyng/evolutionSim/commit/e918f8c) |
| MapBodySizeCohort | [0b268bb](https://github.com/Berlyng/evolutionSim/commit/0b268bb) |
| MapLocomotionCohort | [a7d2ca5](https://github.com/Berlyng/evolutionSim/commit/a7d2ca5) |
| MapFeedingSpecializationCohort | [4faa89a](https://github.com/Berlyng/evolutionSim/commit/4faa89a) |
| MapBoomBustDiagnostics | [5075955](https://github.com/Berlyng/evolutionSim/commit/5075955) |
| Arquitectura y protocolo | [1eb972b](https://github.com/Berlyng/evolutionSim/commit/1eb972b) |

## Resumen medido

| Indicador | Antes | Después | Diferencia |
|---|---:|---:|---:|
| Líneas SimulationEngine | 4551 | 4222 | −329 (−7,23 %) |
| Métodos | 14 | 8 | −6 |
| Pruebas automatizadas | 54 | 64 | +10 |
| Tiempo normal C1000 | 78.507 s | 81.861 s | 4.27 % |
| Asignación normal C1000 | 17439.86 MB | 17440.64 MB | 0.00 % |
| Tiempo rápido C1000 | 20.520 s | 20.675 s | 0.76 % |
| Asignación rápido C1000 | 5915.64 MB | 5918.11 MB | 0.04 % |
| Divergencias biológicas entre modos | 0/6606 | 0/6606 | 0 |
| Divergencias de telemetría frente a referencia, Default C1600 | 58/1600 entre controles | 58/1600 frente al control | 0 en el recuento |
| Divergencias de la campaña frente a la base | Referencia | 258 normales y 0 rápidas | 258 ciclos |

[Mediciones de rendimiento y memoria](../Performance/PHASE_8_1_1_PERFORMANCE.md). El recuento de métodos excluye constructor, accesores y lambdas. Las diferencias de telemetría cuentan ciclos, no propiedades individuales. El control original contra sí mismo corresponde a dos ejecuciones independientes de Default a C1600, fuera de la campaña.

## Pruebas y trayectorias

Windows, .NET 10 y Release. Restore correcto y compilación de solución, WPF y observador sin advertencias ni errores. Pasaron 54/54 antes y 64/64 después. El resultado final incluye 59 pruebas fuera de Long y cinco largas. Se conservaron las 54 pruebas y los 25 puntos de control. Las diez nuevas cubren cohortes, materialización regional y extinción en ambos modos. [Pruebas y configuraciones](../Testing/TELEMETRY_REGRESSION.md).

| Semilla | Estados C0 al corte | Población / especies C1000 | Población / especies C5000 rápido | Ciclos normales con diferencia | Valores distintos |
|---|---:|---:|---:|---:|---:|
| 42 | 1001 | 4467 / 1 | 7142 / 2 | 40 | 450 |
| 123 | 1001 | 2082 / 1 | 9447 / 2 | 40 | 477 |
| 2026 | 1001 | 1587 / 1 | 6965 / 2 | 40 | 443 |
| 9999 | 1001 | 12120 / 1 | 9862 / 3 | 40 | 480 |
| 123456 | 1001 | 8128 / 1 | 7337 / 2 | 40 | 488 |
| 98765 | 1601 | 2625 / 1 | 3933 / 2 | 58 | 701 |

Los 6606 pares normal/rápido coinciden con las cadenas de 8.1.0, desde C0 y con límite configurado 5000. Se validaron también 6606 filas por modo contra su propia referencia. Las seis extensiones rápidas coinciden en población y especies en C5000. Después del corte pareado sólo se comprobó el cierre. En el control separado con límite 1600, ambas revisiones dan 1971 individuos, 369 en Valle, 917 en Bosque, 685 en Llanura y dos especies.

## Telemetría, diagnóstico y límites

Coinciden las colecciones ordenadas, nulos, campos de selección y demografía, rutas, historia, resultados ambientales, datos de WPF y líneas completas de ISimulationOutput. Los 12 CSV de la campaña y el CSV del control histórico coinciden byte por byte en las muestras descritas en el [protocolo](../Testing/PROJECTION_EQUIVALENCE.md). La interfaz se compiló y se inspeccionaron los datos de entrada. No se automatizaron ventanas ni todas las campañas experimentales.

En rápido hay cero diferencias. En normal hay 3039 valores distintos en 258 ciclos de campaña, máximo absoluto 1,1991 × 10⁻¹⁴. El control separado presenta 688 valores distintos en 58 ciclos, máximo 1,2879 × 10⁻¹⁴. Son medias y desviaciones por dimensión de SpeciesGroups y MeanAssignedGeneticDistance de SpeciesAssignment dentro de MorphologyDivergence. Ninguna diferencia se descartó al comparar.

Ejemplo de semilla 42 normal, C25, Result.MorphologyDivergence.SpeciesGroups[0].Dimensions[0].Average. La referencia dio 1.057632390177179 y el candidato 1.0576323901771787. El desempate por identificador en MorphologyDivergenceCalculator se introdujo en [978bf63](https://github.com/Berlyng/evolutionSim/blob/978bf63cf27e54baaecdf840358ead33227c1d83/EvolutionSim/Evolution/MorphologyDivergenceCalculator.cs#L398-L406). El orden de suma puede variar. Dos controles independientes del motor base reprodujeron los tres campos con máximo 9,104 × 10⁻¹⁵. [Incidencia #12](https://github.com/Berlyng/evolutionSim/issues/12). Ningún commit de esta extracción cambia ese cálculo. La herramienta produce un informe JSONL con ciclo, semilla, modo, propiedad y valores para cada desviación.

No se detectaron regresiones atribuibles a las extracciones. Siguen pendientes #2, #3, #4, #7, #8, #9 y #12. Se conserva la racha incompleta de la ruta rápida. No se alteró la forma de decidir, consumir azar, clasificar ni imprimir.

## Archivos y aceptación

- Producción en EvolutionSim/Simulation/SimulationEngine.cs y EvolutionSim/Statistics/Projections/{CohortStatisticsMapper,PopulationStatisticsMapper}.cs.
- Pruebas en EvolutionSim.Tests/Statistics/Projections/ProjectionTests.cs y herramienta en tests/Observe/{Program,ProjectionTrace}.cs.
- README.md, docs/Genesis/ROADMAP.md, docs/Architecture/{DEPENDENCY_MAP,REFACTORING_PLAN_8_1,SIMULATION_STEP_FLOW,STATISTICS_PROJECTIONS,TELEMETRY_RESPONSIBILITIES}.md, docs/Testing/{PROJECTION_EQUIVALENCE,TELEMETRY_REGRESSION}.md, docs/Performance/PHASE_8_1_1_PERFORMANCE.md y este informe.

Verificados localmente el origen de la rama, la compilación, las pruebas, la extracción, la conservación de baselines, el orden de llamadas, la trayectoria, el control histórico, la salida textual y el rendimiento. El consumo aleatorio se respalda por inspección y trayectorias, sin instrumentar cada sorteo. La igualdad bit a bit de toda la telemetría normal sigue pendiente por #12. Consultar el PR vinculado a #14 para el SHA publicado y el estado de CI.

## Recomendación para 8.1.2

Con autorización independiente, empezar por una sola sección de impresión que reciba datos ya materializados. Registrar cada llamada a ISimulationOutput y comparar texto, cultura y líneas vacías en C10, C25, C50, C100, extinción y cierre rápido. Mantener los límites anidados, los avisos del detector y el cálculo de estadísticas en su sitio. Separar los cambios de presentación de cualquier modificación de rachas, historia o nomenclatura taxonómica. Aplazar las proyecciones de historia y regiones que consultan estado vivo y el ordenamiento morfológico hasta disponer de pruebas específicas. Esta rama no implementa 8.1.2.
