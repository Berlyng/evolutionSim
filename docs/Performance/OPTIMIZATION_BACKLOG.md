# Backlog sin cambios funcionales

Cada nombre de clase remite a su archivo .cs. Costes observados en C150, salvo historia. No hay P0 de rendimiento demostrado. D, B y R son dificultad, riesgo biológico y riesgo para repetibilidad (bajo, medio, alto). Todos los cambios necesitan repetir las cadenas y los contratos de salida.

| Prioridad | Problema y lugar | Evidencia | Propuesta y beneficio buscado | D/B/R | Prueba adicional |
|---|---|---|---|---|---|
| P1 | GenomeStructuralStatisticsCalculator.Calculate revisita portadores | 11,39 % inclusivo | Agrupar por familia en una pasada conservando el orden de suma, reducir F barridos | M/B/M | loci duplicados por portador, familias vacías |
| P1 | Organism.Morphology repite Express | 678 MB muestreados | Reutilizar la expresión en una proyección de solo lectura, reducir objetos efímeros | M/B/M | perfiles y mutabilidad por paso |
| P1 | LocomotionSelectionDiagnosticsCalculator.BuildCohort y promedios | 9,53 % inclusivo | Evitar enumeraciones y listas redundantes en cohortes, medir materializaciones | M/B/M | medias bit a bit, cohortes vacías |
| P1 | StepStages.CaptureEligibility y ObserveParents | 620 ms combinados | Agrupaciones por región reutilizables dentro de una frontera, reducir N×R | M/M/M | emigrantes, padres muertos, orden |
| P1 | PatchMovementSystem.Move / MigrationSystem.Migrate | 484 MB en rápido | Medir por sitio y retirar copias de listas que no sean instantáneas necesarias | M/M/A | movimiento de varios organismos al mismo parche |
| P2 | FeedingSystem.Feed ordena por parche | 1048 ms rápido | Evaluar estructuras locales e índices estables sin repetir claves aleatorias | A/A/A | empates y consumo de RNG |
| P2 | SexualReproductionSystem.Reproduce consulta N por parche | 677 ms rápido | Índices por parche actualizados tras migración, preservar barajado y elegibilidad | A/A/A | semillas con varias parejas |
| P2 | SpeciesHistoryTracker.GetHistories / PhylogenyBuilder.Build | 693 observaciones en C10000 | Historial compacto e incremental con reconstrucción verificable | A/M/M | altas, fusiones, bajas y reanudación |
| P2 | SimulationEngine.Step mezcla DTO y telemetría | 4962 ms en bloque agregado | Separar más proyecciones y comparar generación bajo demanda | A/M/M | #7 y cierre completo |
| P3 | SimulationPresenter y formateo | 167 ms con informes | Reducir cadenas en salidas silenciosas si se conserva el contrato | M/B/M | cuatro culturas y líneas vacías |
| P3 | SimulationFactory.Create y mundos | 16 intercalados, 2,06 s | Estudiar procesos independientes con presupuesto global, aislar catálogo y salida | A/M/A | repetición bajo carga y reinicio |
| P3 | SimulationEngine.Step individual | 42,30 ciclos/s en C10000 | Cohortes y poblaciones agregadas para escalas largas con validación independiente | A/A/A | conservación, dispersión y transiciones de resolución |

El primer experimento recomendado es perfilar el conteo de portadores con F variable. Ninguna fila promete una aceleración concreta ni justifica por sí sola una incidencia nueva.
