# Proyecciones estadísticas de 8.1.1

En 7d52b8b el motor calculaba los diagnósticos y construía internamente cada DTO de cohorte y de rachas demográficas. El cambio conserva los puntos de llamada e introduce dos clases estáticas internas en EvolutionSim/Statistics/Projections.

```mermaid
flowchart LR
    S[SimulationEngine.Step] --> C[Calculadores de selección]
    S --> T[Tracker BoomBust del motor]
    C -->|Diagnóstico calculado| A[CohortStatisticsMapper]
    T -->|Diagnóstico calculado| B[PopulationStatisticsMapper]
    A --> R[SimulationStepResult]
    B --> R
    R --> D[SimulationController.LastResult]
    D --> W[WPF]
    S --> O[ISimulationOutput]
```

| Método | Entrada | Destino |
|---|---|---|
| MapCohort | MetabolicCohortDiagnostics | SimulationMetabolicCohortStepResult |
| MapThermalRegulationCohort | ThermalRegulationCohortDiagnostics | SimulationThermalRegulationCohortStepResult |
| MapBodySizeCohort | BodySizeCohortDiagnostics | SimulationBodySizeCohortStepResult |
| MapLocomotionCohort | LocomotionCohortDiagnostics | SimulationLocomotionCohortStepResult |
| MapFeedingSpecializationCohort | FeedingSpecializationCohortDiagnostics | SimulationFeedingSpecializationCohortStepResult |
| MapBoomBustDiagnostics | PopulationBoomBustDiagnostics | SimulationBoomBustDiagnosticsStepResult y sus regiones |

MapCohort copia nombre, tamaño, tres recuentos de efecto, modificador medio, multiplicador medio y percentiles 10, 50 y 90. El motor lo invoca para vivos y padres globales y regionales. Se conserva la referencia del nombre, incluso si llega nulo, y el patrón binario de cada double. No hay tratamiento nuevo para una entrada completa nula, que sigue fuera de contrato. Una cohorte vacía conserva los valores recibidos. Los demás mapas de selección copian métricas propias de cada canal.

El mapa demográfico recorre una vez la colección de regiones y materializa una lista nueva en el orden de entrada, incluso con cero elementos. El cálculo de rachas sigue ocurriendo antes de llamar al mapa. Ninguna de las dos clases tiene campos, conoce organismos, consulta Random o lee AsyncLocal. No se crean adaptadores, interfaces, servicios ni cachés.

La dependencia directa del motor de los constructores de cinco resultados de cohorte y dos resultados demográficos queda en estas clases. El motor todavía conoce los tipos para declarar resultados y sigue necesitando los calculadores, trackers y sistemas originales. El proyecto conserva sus referencias de ensamblado.
