# Propiedad del estado

| Propietario efectivo | Duración y mutación | Observación segura |
|---|---|---|
| SimulationController | Factory, Engine, LastResult e IsRunning hasta Reset | Un llamador por motor. Tick pausado no consume ciclo. |
| SimulationEngine | Configuración, agregador de sistemas, salida, historial, rachas y calculadores durante la corrida | Step no es reentrante. Config es un registro con valores de inicialización. |
| SimulationState | Contador, Worldd, listas reemplazables Population y DetectedSpecies | Retener una lista no congela organismos. El censo es periódico. |
| Worldd, Region, Patch, PlantPopulation | Contador, temperatura, recursos y reservas. Conexiones y capacidades configuradas por WorldFactory | Registrar después del paso. No llamar Grow ni AdvanceCycle para consultar. |
| Organism | GUID, ascendencia y genoma por vida. Edad, energía, posición y última reproducción mutables | Phenotype está almacenado. Morphology se reconstruye. Los modificadores ecológicos leen contexto. |
| SimulationSystems | RNG compartidos por consumidores de la misma simulación, anomalías climáticas, carroña por parche, registros de muertes, fotos de recursos, rutas del último paso | Únicamente lectura una vez finalizado Step. Las rutas no son acumulativas. |
| SpeciesDetectionSystem y SpeciesHistoryTracker | Próximo ID, núcleos y candidatos, historial de observaciones y eventos activos y cerrados | Distinguir centroide interno de núcleo y centroide publicado con pendientes. |
| Seguimiento de inmigrantes y BoomBust | Registros por identidad, éxito y rachas acumuladas sólo en ruta completa | Los vacíos del modo rápido no representan ausencia de sucesos. |
| PhenotypeEcologyContext | Cinco AsyncLocal con alcance delimitado por Step | Los valores fuera del ámbito pueden diferir. No trasladar cálculos fuera del using. |

Un JSON de resultados no permite reanudar una corrida. Faltan las secuencias internas de Random y la memoria completa de sistemas.

## Matriz de propiedad de 8.1.3

Rutas relativas a EvolutionSim. Cada tipo se encuentra en el archivo homónimo .cs salvo indicación. SF significa SimulationFactory y SSF significa SimulationSystemsFactory. Las prioridades alta, media y baja expresan riesgo para aislamiento o reanudación. La última columna distingue persistencia científica, estadística, derivación y presentación.

| Tipo y archivo | Creador → propietario y vida | Lectores y dependencias | Escritura y reemplazo | Protección, riesgo y prioridad | Persistencia futura |
|---|---|---|---|---|---|
| Simulation/SimulationConfig | Default o cliente → motor por corrida | SF, motor, campañas y perfiles | Inicialización o with, nueva instancia al reset | Registro, bajo si no se comparten objetos externos | Científica, conservar valores efectivos |
| Simulation/SimulationController | SF o cliente → host por sesión | WPF, Runner, pruebas, CanStep e IsCompleted | Start, Pause, Resume, Tick, Step y Reset reemplazan motor o resultado | Setters privados, fábrica inyectable, media | Control temporal y presentación |
| Simulation/SimulationEngine | SF → controlador por corrida | Tick, Step manual y experimentos | Step coordina sistemas, ámbitos y estado. Reset cambia la instancia | Estado público heredado, alta | Reconstruir dependencias y conservar progreso |
| Simulation/SimulationState | SF → motor, vida del mundo | Motor, WPF mediante vista, observador, experimentos | AdvanceTo solo valida igualdad desde #20. AddNewborns, ReplacePopulation y ReplaceDetectedSpecies. Dos setters delegados | Listas y mundo con alias, alta | Científica y temporal |
| Simulation/SimulationStateView | AsReadOnly → estado al consultar | Refresh y consultas, referencias al estado | Sólo lectura estructural, sigue cambios de listas, no Reset | Sin IList, elementos vivos, media | Derivable |
| Models/Organism | InitialPopulationFactory y SexualReproductionSystem → población por vida | Alimentación, movimiento, reproducción, detector, estadísticas | ConsumeEnergy, Eat, SpendEnergy, Die, Reproduce, MoveToLocation y MoveToPatch. Bajas por filtro | Referencia mutable con edad, energía, ubicación y reproducción, alta | Científica, GUID y padres |
| Models/Genome, PhenotypeProfile y MorphologyProfile | Creación inicial o recombinación → individuo | Expresión, costes, detector, estrategias | Construcción, recombinación y mutación en descendencia. No se reemplaza la identidad del padre | Referencias de colecciones internas, media | Genoma y loci indispensables, derivación bajo perfil |
| World/Worldd | Simulation/WorldFactory → estado por mundo | Clima, movimientos, alimentación y detector | AdvanceSimulationCycle interno, AdvanceCycle público solo para mundos independientes, ConnectRegions, ConnectPatches. Referencia de mundo fija | Grafo mutable y reloj propio, alta | Científica, orden y conexiones |
| World/Region y Patch | WorldFactory → mundo y región | Posición, microclima, plantas | SetTemperature, conexiones desde Worldd, plantas por parche | Objetos compartibles si se reutiliza mundo, media | IDs, temperaturas, desplazamientos y enlaces |
| World/PlantPopulation | WorldFactory → parche por mundo | GrazingSystem y balance | Grow y Consume, cambia biomasa, raíces y semillas | Setters privados, métodos públicos, alta | Reservas y capacidades |
| World/ClimateSystem | SSF → SimulationSystems por motor | AdvanceCycle depende de perfiles y RNG climático | AdvanceCycle escribe anomalías y temperatura | Diccionario privado por sistema, alta | Anomalías y perfiles |
| Ecology/CarcassSystem | SSF → sistemas por motor | Alimentación y presentación | AdvanceCycle, RegisterDeath y ConsumeFromPatch. Reinicio parcial por paso | Depósitos y deduplicación privados, alta | Reservas y corte de fase |
| Ecology/FeedingSystem, GrazingSystem y PredationSystem | SSF → sistemas por corrida | Individuos, plantas, cadáveres y RNG | Feed y acciones de alimentación cambian recursos y organismos | Estado compartido dentro del mundo, alta | Entidades y RNG, resultado por ciclo |
| Ecology/MigrationSystem y PatchMovementSystem | SSF → sistemas por corrida | Grafo, energía y RNG | Migrate y Move cambian ubicaciones y reemplazan rutas y eventos recientes | Último ciclo, media | Movimientos finales y diagnósticos |
| Evolution/SpeciesDetectionSystem y SpeciesCluster | SSF y Detect → sistemas y estado | Genética, compatibilidad, historial y consumidores de censo | Detect actualiza confirmados, candidatos, ID y publica lista nueva | Núcleos privados, censo público, alta | Científica, identidad y continuidad |
| Evolution/SpeciesHistoryTracker y PhylogenyBuilder | Motor → corrida | Censos, eventos, filogenia y presentación | RecordDetection y RecordSimulationExtinction actualizan registros. Build deriva árbol | Memoria privada por motor, alta | Historia y eventos, árbol derivable |
| Ecology/PlantResourceCycleTracker | SSF → sistemas por corrida | Plantas y balance regional | CaptureBeforeGrowth, CaptureAfterGrowth, CalculateAfterFeeding | Fotografías parciales por ciclo, media | Estadística y corte de fase |
| Evolution/InmigrantReproductiveSuccessCalculator.cs, tipo ImmigrantReproductiveSuccessCalculator | SSF → sistemas por motor | Eventos de migración y padres | RegisterMigrations y Calculate actualizan seguimiento por GUID | Diccionario interno, alta | Estadística acumulada |
| Statistics/PopulationBoomBustDiagnosticsTracker | Motor → corrida | Población, nacimientos, bajas, recursos y regiones | Calculate escribe rachas globales, escasez y recuperación | Interno, omitido en rápido intermedio, alta | Estadística acumulada |
| Simulation/SimulationStepResult y Output/SimulationPresenter | Motor → controlador y consumidor por paso | Panel y salida, estadísticas regionales y diagnósticos | Resultado nuevo por paso, emisión síncrona | Colecciones anidadas sin garantía profunda, media | Presentación y último resultado |
| Models/PhenotypeEcologyContext | Cinco AsyncLocal estáticos → contexto lógico | Energía y rasgos, acoplamientos de configuración | Push y Dispose dentro de Step | Flujo del contexto, media | Configuración efectiva, no handles |
| System.Random en Simulation/SimulationFactory.cs | SF → sistemas de un motor | Población, alimentación, movimientos, reproducción y genética | Next y NextDouble, semilla s, sin sustitución por paso | Compartido sólo dentro del motor estándar, alta | Estado exacto de secuencia |
| Random climático y estructural en Simulation/SimulationFactory.cs | SF → clima y genética | ClimateSystem y GenomeMutator | NextDouble y sorteos estructurales, semillas s+1000 y s+2000 | Flujos distintos por instancia, alta | Ambos estados y posición |
| Guid en Models/Organism.cs y contador de especies en Evolution/SpeciesDetectionSystem.cs | Constructor y detector → individuo y motor | Ascendencia, seguimiento y censo | Guid.NewGuid y Detect asignan IDs | GUID ajeno al RNG sembrado, alta | Identidades, próximo ID y desempates |
| Models/GenomeTraitCatalog | Inicialización estática → proceso | Mutación, recombinación y distancias | Sin escrituras ordinarias. Arrays convertibles (#19) | Global, alta | Orden y versión |
| Experiments/*ExperimentRunner.cs | Runners → campaña | Semillas, acoplamientos, resultados y archivos | Bucles de campaña, contadores y escritura CSV | Tablas estáticas y destino de salida, media | Estadística y metadatos |

El tipo SimulationSystems en Simulation/SimulationSystems.cs agrupa referencias instaladas por SSF, no sustituye sus objetos durante el paso. El controlador puede reemplazar el conjunto al crear otro motor. Véanse [mapa de mutaciones](STATE_MUTATION_MAP.md), [ciclo de vida](STATE_LIFECYCLE.md) y [aislamiento](STATE_ISOLATION.md).
