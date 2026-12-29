# Project Genesis · Informe técnico 8.1.4

Se compartieron cinco operaciones biológicas con dos orquestaciones explícitas. Se conservaron las trayectorias observadas, los contratos de salida y la ventaja rápida. La evidencia permite plantear una modularización gradual tras revisión y autorización independiente.

## Control de cambios

El [PR #21](https://github.com/Berlyng/evolutionSim/pull/21) se fusionó en develop tras verificar el destino, los 22 archivos de encapsulación, ausencia de conflictos y revisiones pendientes, baselines intactos y [Actions correcto](https://github.com/Berlyng/evolutionSim/actions/runs/52526370586) en 997c6ef. La referencia independiente es [7c87e4f1ecb21b4fc26fc931073a911ae272db23](https://github.com/Berlyng/evolutionSim/commit/7c87e4f1ecb21b4fc26fc931073a911ae272db23). main queda intacta.

[Issue #22](https://github.com/Berlyng/evolutionSim/issues/22) · [Rama y commits](https://github.com/Berlyng/evolutionSim/commits/feature/phase-8.1.4-biological-pipeline-unification) · [PR de la rama y comprobaciones](https://github.com/Berlyng/evolutionSim/pulls?q=is%3Apr+head%3Afeature/phase-8.1.4-biological-pipeline-unification). La comprobación remota de la nueva revisión corresponde al PR tras publicar este informe. La entrega queda abierta para revisión.

## Medición del cambio

| Indicador | Antes | Después | Diferencia |
|---|---:|---:|---:|
| Líneas SimulationEngine | 3506 | 3448 | −58 |
| Complejidad Step | 68 | 64 | −4 |
| Bloques duplicados | 5 | 0 | −5 |
| Operaciones compartidas en el alcance | 0 | 5 | +5 |
| Condiciones FastExperimentMode | 1 | 1 | 0 |
| Pruebas automatizadas | 85 | 102 | +17 |
| Tiempo normal C1000 | 80,706 s | 77,260 s | −4,27 % |
| Tiempo rápido C1000 | 20,538 s | 19,250 s | −6,27 % |
| Memoria asignada normal C1000 | 17439,993 MB | 17440,258 MB | +0,265 MB |
| Memoria asignada rápida C1000 | 5913,942 MB | 5916,467 MB | +2,525 MB |
| Divergencias biológicas entre modos | 0 | 0 | 0 |
| Divergencias textuales respecto a referencia por modo | 0 | 0 | 0 |

La columna inicial de texto es la propia referencia. La biología inicial corresponde a la campaña de 8.1.3. Se cuenta como duplicada una responsabilidad de coordinación con dos o más cuerpos equivalentes dentro del motor. Son reproducción y recuento, anexo con revisión posterior, recorrido de bajas, filtro y balance, detección y publicación. El recorrido está anidado en la incorporación y también se usa antes del movimiento. Se cuentan responsabilidades, sin sumar líneas solapadas ni incluir el prefijo ya común. Los sistemas de dominio subyacentes ya eran compartidos.

Roslyn cuenta líneas físicas y métodos declarados sin constructores ni accesores. Complejidad estimada por método igual a uno más decisiones if, ternarios, bucles, catch, operadores lógicos condicionales, casos y brazos switch, incluidas lambdas. Los métodos pasan de 7 a 12 y la suma de complejidades de 88 a 89. El máximo sigue en Step. Véase el [desglose por revisión](../Testing/EXECUTION_MODE_REGRESSION.md).

En el motor, los sitios de llamada a Reproduce, AddNewborns, ReplacePopulation, RegisterDeath, Detect y ReplaceDetectedSpecies pasan respectivamente de 2/2/2/3/2/2 a 1/1/1/1/1/1. Se eliminan siete repeticiones de código fuente y ninguna ejecución requerida. Where pasa de 12 a 11 y ToList de 35 a 34. Como indicadores estáticos de observación se mantienen 33 llamadas al presentador, 17 sitios Calculate y dos construcciones de SimulationStepResult. Solo las 33 llamadas se clasifican aquí como salida exclusiva. RecordDetection sigue en tres puntos incluida inicialización y RecordSimulationExtinction en dos. Sin altas ni bajas de servicios.

## Qué se comparte y qué queda separado

Los [diagramas originales y finales](../Architecture/BIOLOGICAL_EXECUTION_PATHS.md), la [matriz por operación](../Architecture/EXECUTION_MODE_MATRIX.md), el [inventario de extracciones](../Architecture/SHARED_BIOLOGICAL_OPERATIONS.md) y los [efectos temporales](../Architecture/BIOLOGICAL_SIDE_EFFECTS.md) describen las fronteras. Los dos modos ya usan el mismo cuerpo para las cinco responsabilidades. Una regla propia de cualquiera de ellas puede aplicarse en un lugar. Persisten dos secuencias de llamadas y decisiones sobre censo, extinción, historial y construcción del resultado. No se unificaron las capturas de progenitores, bajas regionales, rachas ni salida porque dependen de la lista observada o de omisiones específicas de modo. El registro en caza precede al consumo y los dos barridos conservan sus posiciones.

## Verificación

- Release correcto, incluidas las dependencias de WPF. Se comprobaron los campos publicados mediante los resultados serializados y pruebas de contrato. La interfaz gráfica no se ejercitó manualmente.
- Pasaron las 85 pruebas previas y las 17 nuevas. Se validaron [crías y supervivientes](../Testing/POPULATION_TRANSITIONS.md), [carroña](../Testing/CARCASS_REGISTRATION.md), censos, regiones vacías, extinción, aislamiento intercalado y cierre. Los auxiliares carecen de estado persistente. Estas pruebas no garantizan seguridad entre hilos.
- [Matriz A–D y resultados por semilla](../Testing/BIOLOGICAL_EQUIVALENCE.md). Coincidieron los 25 controles oficiales, 6606 pares biológicos, el control 98765 C1600 y las seis extensiones rápidas C5000. No se detectaron cambios biológicos ni ambientales. El orden aleatorio se verificó por inspección y trayectoria sin interceptar el generador.
- Coincidieron 13212 registros de presentación y 12 CSV. Se conservan las pruebas de es-DO, es-ES, en-US e invariante, secuencia, líneas vacías, ciclos silenciosos y mensajes terminales. En el resultado normal hubo 3023 valores morfológicos distintos de #12. El control D reproduce la variación en la propia referencia. No se añadió tolerancia.
- [Mediciones completas](../Performance/PHASE_8_1_4_PERFORMANCE.md). El modo rápido conservó una ventaja de 4,01 veces en C1000. El porcentaje exclusivamente estadístico queda sin determinar por solapamiento de costes.

## Alcance y próximos pasos

Cambió solo EvolutionSim/Simulation/SimulationEngine.cs en producción. Se añadieron PopulationTransitionTests.cs y CarcassRegistrationTests.cs en BiologicalOperations y MixedModeTests.cs en ExecutionModes. Los otros cambios son README, ROADMAP, los cuatro documentos de arquitectura enlazados y los mapas SIMULATION_STEP_FLOW, RANDOM_CONSUMPTION_MAP, STATE_MUTATION_MAP, DEPENDENCY_MAP y REFACTORING_PLAN_8_1, cuatro documentos de pruebas, rendimiento y este informe.

Sin incidencias nuevas identificadas. Permanecen #2 población vacía, #3 especies visibles, #4 loci, #7 rachas, #8 CSV, #9 taxonomía, #12 morfología, #19 catálogo global y #20 reloj. Reproducir estos comportamientos documenta compatibilidad y no valida sus supuestos científicos.

Para 8.1.5 conviene empezar por supervivencia y balance, después censo y publicación. Reproducción requiere preservar el generador y las capturas. Antes de mover la carroña hay que fijar sus ventanas de consumo. Los riesgos son las referencias vivas, las lecturas intercaladas, el reloj, el catálogo global y la divergencia entre el cierre configurado y una extinción anticipada. Mantener la matriz como condición de revisión. No se inició esa fase.
