# 8.1.5 · Modularización gradual de Step

El [PR #23](https://github.com/Berlyng/evolutionSim/pull/23) se integró en develop tras comprobar alcance, revisiones, ausencia de conflictos y [Actions](https://github.com/Berlyng/evolutionSim/actions/runs/52607364533). Base df249dfe07e149ed6412d425ffadb37fa190116d, árbol idéntico al de a26a8a1. Se conservaron contratos públicos, configuración, generadores, orden de iteración y archivos de referencia.

## Cambio

[Etapas y orden de ejecución](../Architecture/STEP_STAGES.md). El motor sigue coordinando el ciclo. Se separaron ambiente, alimentación, gasto, movimiento, elegibilidad, reproducción y observación parental, cierre y censo en ocho commits. El cierre rápido omite el recuento regional. El censo comparte la actualización de historia y recibe el presentador solo en la ruta completa. Se conservan ambos barridos de bajas.

| Medición Roslyn | Motor anterior | Motor actual | StepStages |
|---|---:|---:|---:|
| Líneas | 3448 | 2718 | 553 |
| Métodos | 12 | 8 | 13 |
| Complejidad máxima | 64 | 43 | 13 |
| Suma de complejidades | 89 | 61 | 35 |

La complejidad de Step baja 21 puntos. La suma de ambos archivos aumenta de 89 a 96 al contar una unidad por método y las decisiones según [8.1.4](PHASE_8_1_4_REPORT.md). Queda trabajo de presentación y ensamblaje del resultado dentro del motor.

## Validación

Antes de extraer se añadieron tres casos de StepBoundaryTests con pares de límite e intervalo (1,1), (7,3) y (12,4). Comprueban población canónica, bajas, carroña, censo, salida terminal y rechazo de pasos adicionales. Cada extracción pasó compilación Release, 100 casos cortos y comparación exacta de C0 a C24 en ambas rutas con límite 24 y semilla 42. Al final pasaron además las cinco pruebas largas de GoldenTests con 25 puntos oficiales. Total 105 de 105.

Se usaron project, compare-project y verify-modes de tests/Observe con las trazas conservadas de 8.1.4, límite 5000 y cortes históricos. No se prolongó la simulación tras el corte. Las cadenas históricas y los campos comunes coincidieron en 6606 pares, incluidos población canónica, entorno, censo e historia. Las trazas de cada modo conservaron los 13212 registros de texto y los 12 CSV. En rápido no hubo diferencias con su original.

| Semilla | Corte | Población C1000 | Diferencias #12 en normal |
|---|---:|---:|---:|
| 42 | 1000 | 4467 | 450 |
| 123 | 1000 | 2082 | 468 |
| 2026 | 1000 | 1587 | 430 |
| 9999 | 1000 | 12120 | 483 |
| 123456 | 1000 | 8128 | 477 |
| 98765 | 1600 | 2625 | 692 |

En C1000 todas tuvieron una especie. En C1600 la semilla 98765 alcanzó 1971 individuos y dos especies. De los 3000 valores distintos del resultado normal, 1298 son Average, 1460 StandardDeviation y 242 MeanAssignedGeneticDistance de MorphologyDivergence. Son los mismos campos variables en [los controles independientes previos](../Testing/EXECUTION_MODE_REGRESSION.md). No se alteró el comparador ni se aplicaron tolerancias.

La comprobación del consumo aleatorio es indirecta mediante orden de llamadas y trayectorias. No se midió rendimiento ni se inició la fase 8.1.6.
