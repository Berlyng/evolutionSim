# Genesis 8.1.3 · Encapsulación del estado

## Resumen ejecutivo

Se centralizó la modificación estructural que realiza el motor y se incorporó una consulta viva sin exponer las listas originales desde la vista. Se mantuvieron las firmas públicas, la identidad de las listas instaladas y las dos rutas biológicas. La protección es deliberadamente parcial. Un cliente con acceso al estado original todavía puede modificarlo.

[PR #17](https://github.com/Berlyng/evolutionSim/pull/17) integrado tras [CI del suplemento](https://github.com/Berlyng/evolutionSim/actions/runs/52522194720). Referencia de develop `1e2c005e81d05ad6651f968f7b5e9d3c50896b07`. Rama `feature/phase-8.1.3-state-encapsulation`. [Issue #18](https://github.com/Berlyng/evolutionSim/issues/18).

El [suplemento de 8.1.2](PHASE_8_1_2_SUPPLEMENT.md) registra 8 transcripciones coincidentes en cuatro culturas, 4222 a 3506 líneas, 98 a 68 de complejidad estimada de Step, 68 a 0 llamadas directas a WriteLine y variaciones de +1,84 % normal y −1,36 % rápido en C1000.

## Comparación de 8.1.3

| Indicador | Antes | Después | Diferencia |
|---|---:|---:|---:|
| Líneas de SimulationEngine | 3506 | 3506 | 0 |
| Complejidad estimada de Step | 68 | 68 | 0 |
| Setters públicos en SimulationState | 2 | 2 | 0 |
| Listas mutables expuestas por el estado heredado | 2 | 2 | 0 |
| Reemplazos directos en el motor | 4 | 0 | −4 |
| Altas directas por AddRange en el motor | 2 | 0 | −2 |
| Transiciones explícitas del estado | 1 | 4 | +3 |
| Pruebas tras el suplemento | 75 | 85 | +10 |
| Tiempo normal C1000 | 76,406 s | 75,800 s | −0,79 % |
| Tiempo rápido C1000 | 19,044 s | 19,498 s | +2,38 % |
| Asignación normal C1000 | 17 439,098 MB | 17 445,880 MB | +6,782 MB |
| Asignación rápida C1000 | 5918,150 MB | 5913,589 MB | −4,561 MB |
| Divergencias biológicas | 0 | 0 | 0 |
| Divergencias textuales entre revisiones | 0 | 0 | 0 |

La tabla cuenta posiciones de escritura del motor. Las propiedades Population y DetectedSpecies conservan setters para clientes externos. Los métodos internos AddNewborns, ReplacePopulation y ReplaceDetectedSpecies reciben listas existentes. AdvanceTo conserva su semántica. El motor sigue decidiendo cuándo y en qué orden efectuar las transiciones. [Matriz de propiedad](../Architecture/STATE_OWNERSHIP.md) · [Mutaciones](../Architecture/STATE_MUTATION_MAP.md) · [Límites de acceso](../Architecture/STATE_ENCAPSULATION.md) · [Identidad](../Testing/REFERENCE_IDENTITY.md).

## Evidencia

Release de la solución y del observador correctos. 85 casos locales aprobados, incluidas cinco regresiones largas y los 25 puntos oficiales. El panel WPF compiló y se revisó su lectura. No se automatizó la interfaz. Coincidieron los 6606 pares de estados, 13 212 registros de texto y 12 CSV muestreados. Control 98765 en C1600 con 1971 individuos, 369 en Valle, 917 en Bosque, 685 en Llanura y 2 especies. Las seis extensiones rápidas reprodujeron las cifras históricas de C5000.

El comparador exacto informó 3005 valores morfológicos diferentes en la campaña normal y 692 en el control adicional. Sólo los tres campos de #12, sin diferencias textuales. Se preservaron los defectos #2, #3, #4, #7, #8, #9 y #12. No se regeneraron baselines. [Tabla por semilla y protocolo](../Testing/STATE_REGRESSION.md).

La vista se materializa al primer uso y conserva dos adaptadores. Se midieron 104 bytes iniciales por estado consultado en la sonda caliente. No se observaron asignaciones adicionales al consultar Count repetidamente ni al instalar listas existentes. El pico residente normal C1000 fue 82,891 MB frente a 82,473 MB. [Mediciones, GC y ejecución intercalada](../Performance/PHASE_8_1_3_PERFORMANCE.md).

## Límites y decisiones

- **¿Pueden interferir dos mundos?** Sí, si se comparten referencias externas, emisores o catálogos modificados. La fábrica estándar creó mundos aislados en las pruebas secuenciales e intercaladas, incluso con la misma semilla. No se demuestra seguridad entre hilos. [Ensayos A–E](../Testing/SIMULATION_ISOLATION_TESTS.md).
- **¿Quién modifica la población?** El motor instala las crías y supervivientes mediante el estado. La fábrica crea las listas. Los sistemas individuales modifican los organismos. Los clientes de los setters y quienes retengan las listas pueden cambiar la estructura. Observadores, experimentos, la consola y clientes de Controller.State todavía pueden obtener referencias mutables. Refresh de WPF usa la vista.
- **¿Qué impediría reanudar en C3000?** Guardar sólo SimulationState perdería secuencias RNG, anomalías, carroña, candidatos, secuencia de especies, memoria histórica, rachas, inmigrantes, configuración y control. Hace falta restaurar identidades, enlaces y orden sin ejecutar una inicialización nueva. [Inventario](../Persistence/STATE_SERIALIZATION_INVENTORY.md) y [propuesta 8.3](../Persistence/FUTURE_PERSISTENCE_REQUIREMENTS.md).
- **¿Qué falta para un reloj autónomo?** Definir autoridad temporal, fin de biosfera frente a fin de mundo y cadencia de etapas sin vida. CanStep permanece ligado a población y límite. [Ciclo de vida](../Architecture/STATE_LIFECYCLE.md).
- **¿Y para varios planetas?** Resolver catálogos mutables, propiedad de recursos, relojes, canales de salida, RNG y espacios de identidad. Se reprodujeron [#19](https://github.com/Berlyng/evolutionSim/issues/19) y [#20](https://github.com/Berlyng/evolutionSim/issues/20) antes de encapsular. Se documentaron sin alterar el contrato. [Riesgos de aislamiento](../Architecture/STATE_ISOLATION.md).
- **¿Se pueden unificar las rutas?** Hay evidencia para preparar una extracción limitada en 8.1.4. No se ha probado la intercambiabilidad de las colas completas. Con autorización, empezar por una operación compartida, verificar posiciones de recién nacidos, altas, orden de bajas y ambos registros de carroña, comparar cada modo contra sí mismo y preservar las omisiones de seguimiento rápido. No mover de forma conjunta la captura de padres, el censo y las rachas.

## Archivos y trazabilidad

- [6fce44d](https://github.com/Berlyng/evolutionSim/commit/6fce44d) en SimulationState.cs, SimulationStateView.cs y SimulationEngine.cs.
- [94cfde8](https://github.com/Berlyng/evolutionSim/commit/94cfde8) en EvolutionSim.Desktop/MainWindow.xaml.cs.
- [b6f215b](https://github.com/Berlyng/evolutionSim/commit/b6f215b) en EvolutionSim.Tests/State/StateOwnershipTests.cs y StateIsolationTests.cs.
- [72b1685](https://github.com/Berlyng/evolutionSim/commit/72b1685) incorpora los documentos de arquitectura, pruebas y persistencia enlazados arriba, además de DEPENDENCY_MAP y REFACTORING_PLAN_8_1. El cierre incorpora README, ROADMAP, rendimiento e informe.

## Aceptación

Se verificaron localmente los criterios de implementación y pruebas descritos arriba. El PR asociado a #18 registra la publicación, el SHA y el resultado final de GitHub Actions. La aprobación de una fusión queda fuera de esta entrega. No se implementaron persistencia, reloj físico, ejecución simultánea en producción ni la unificación de rutas.
