# Encapsulación estructural en 8.1.3

Antes, Step y RunFastExperimentTail llamaban a Population.AddRange y asignaban directamente Population y DetectedSpecies. Ahora delegan esas operaciones en SimulationState. En las dos rutas el motor conserva el filtro de vivos, la llamada al detector y el momento exacto de transición. Los setters delegan en los mismos métodos internos. El constructor asigna los campos una vez y mantiene las referencias recibidas.

```mermaid
flowchart LR
    F[SimulationFactory] --> S[SimulationState]
    E[SimulationEngine] -->|AddNewborns y ReplacePopulation| S
    E -->|ReplaceDetectedSpecies y AdvanceTo| S
    L[Clientes heredados] -->|List y setters públicos| S
    S -->|AsReadOnly| V[SimulationStateView]
    V -->|Contador y dos listas vivas| W[MainWindow.Refresh]
```

## Indicadores

Se cuentan miembros declarados en SimulationState y sitios estructurales del motor de producción. Una lectura de un DTO llamado Population no es un acceso al estado. El recuento excluye inicialización, herramientas y pruebas salvo indicación.

| Indicador | Antes | Después |
|---|---|---|
| Propiedades con setter público | 2 | 2 |
| Listas públicas mutables por estado | 2 | 2 |
| Listas mutables entregadas por la vista | Sin vista | 0 de 2 |
| Asignaciones directas a listas desde el motor | 4 | 0 |
| AddRange directo desde el motor | 2 | 0 |
| Transiciones explícitas del estado, incluido AdvanceTo | 1 | 4 |
| Escritores estructurales observados en producción tras inicializar | Motor | Motor a través del estado |
| Campos estáticos declarados en SimulationState | 0 | 0 |
| Tipos de dominio referenciados directamente por el estado | Worldd, Organism, SpeciesCluster | Los mismos y SimulationStateView como adaptador |
| Alias de entrada retenidos | Mundo y dos listas | Los mismos |
| Acceso de Refresh a listas a través de su variable local | Dos List | Dos IReadOnlyList vivas |
| Propietario de los reemplazos y altas | Motor | SimulationState |
| Riesgos compartidos | Referencias externas y catálogo global | Persisten, véanse #19 y #20 |

La fábrica, el controlador y el motor siguen exponiendo tipos compatibles. State y Engine permiten recuperar acceso mutable incluso desde un host que elige la vista. Los cinco runners experimentales, la consola inicial, los colectores, Observe y las pruebas aún tienen acceso al estado completo. Los runners necesitan mundo y algunos calculadores exigen List. No se amplió esta migración a todas sus firmas.

## Protección exacta

AsReadOnly es un método para evitar añadir una propiedad al contrato habitual de serialización. La vista se crea al primer uso por estado y no guarda resultados. Sus adaptadores privados sólo implementan IReadOnlyList y enumeración. No son List, IList ni arrays convertibles mediante un cast normal. No exponen Worldd porque permitiría avanzar el ambiente o cambiar la topología. Una interfaz adicional sin otro proveedor no aportaría protección.

El acceso por índice, Count y los enumeradores nuevos consultan la lista vigente. Un enumerador iniciado sigue la lista anterior. La vista mantiene vivos los objetos y puede prolongar la vida del estado. Los organismos, genomas, diccionarios internos y mundo siguen teniendo sus propias reglas de mutabilidad. La vista no es un snapshot, no congela elementos ni sincroniza hilos. Encapsular las listas heredadas de forma absoluta requerirá versionar las firmas públicas y resolver los alias de entrada.
