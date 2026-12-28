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
