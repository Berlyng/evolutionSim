# Dependencias

Las flechas indican consumo. Los grupos del ejecutable son espacios de nombres, no bibliotecas independientes.

```mermaid
flowchart TD
  Desktop --> Controller
  Program --> Runner --> Controller
  Program --> Experiments
  Experiments --> Factory
  Experiments --> Models
  Experiments --> Evolution
  Controller --> Engine
  Factory --> Engine
  Factory --> WorldFactory --> World
  Factory --> InitialPopulationFactory --> Models
  Factory --> SystemsFactory --> Systems
  Engine --> Config
  Engine --> State --> World
  State --> Models
  Engine --> Systems
  Systems --> Ecology
  Systems --> Evolution
  Systems --> Statistics
  Engine --> Output
  Engine --> StepResult
  Statistics --> Output
  Statistics --> Evolution
  Statistics --> Ecology
  Evolution --> Ecology
  Evolution --> Models
  Evolution --> World
  Ecology --> Models
  Ecology --> World
  Tests --> Factory
  Audit --> Factory
```

Sin ciclo de referencias de proyectos. Los imports revisados no muestran un ciclo entre esos módulos del núcleo. La dependencia de presentación persiste en los textos construidos por Step y los impresores dentro de Statistics. El controlador recibe una función de creación, lo que permite Reset sin conocer al host.

## Cambios de 8.1.1

```mermaid
flowchart TD
    E[SimulationEngine] --> C[CohortStatisticsMapper]
    E --> P[PopulationStatisticsMapper]
    C --> S[Registros de SimulationStepResult]
    P --> S
    E --> R[Calculadores y trackers existentes]
```

Los mapas dependen de registros de entrada y salida dentro del mismo ensamblado. No reciben SimulationSystems, SimulationState, generadores, consola ni referencias al motor. Se mantienen las dependencias de SimulationEngine de los sistemas que capturan y actualizan las estadísticas.

## Estado en 8.1.3

El panel usa SimulationController.State.AsReadOnly() al refrescar. La vista depende del estado, que conserva los objetos originales. Las rutas del motor siguen dependiendo de SimulationSystems y de las listas concretas para cálculos existentes. Sólo la instalación de listas y la incorporación de crías pasan por métodos internos. [Diagrama y métricas](STATE_ENCAPSULATION.md).

## Fase 8.1.4

Step y RunFastExperimentTail usan cinco auxiliares privados estáticos del motor. Reciben dependencias existentes sin crear servicios, campos o dependencias de proyecto. [Inventario](SHARED_BIOLOGICAL_OPERATIONS.md).
