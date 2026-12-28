# Registro de hallazgos

Rutas relativas a EvolutionSim salvo Desktop. Las ubicaciones son de 978bf63. Severidad según bloqueo de entrega, riesgo de interpretación y coste de mantenimiento.

| Severidad | Archivo y ubicación | Evidencia e impacto | Acción |
|---|---|---|---|
| Crítico para compilación | EvolutionSim.Desktop/MainWindow.xaml:65–225 y MainWindow.xaml.cs | Archivo vacío, 13 CS1061. MainWindow.xml.cs:1 declara registros homónimos del motor. Impedía construir la solución. | Reparado en ef91d82. Mantener exclusión de duplicados, validar UI interactivamente. |
| Alto | Statistics/SimulationStatisticsCollector.cs:276–320 | División por población cero. AverageSpeed da NaN en TerminalTests. Riesgo de exportación inválida. | [#2](https://github.com/Berlyng/evolutionSim/issues/2) definir ausencia de muestra. |
| Alto | Simulation/SimulationEngine.cs:1062–1107, 3722 ss. | Extinción entre censos conserva DetectedSpecies anterior aunque el historial se cierre. | [#3](https://github.com/Berlyng/evolutionSim/issues/3) distinguir fecha de censo y vigencia. |
| Alto | Simulation/SimulationEngine.cs:123–3621, 3623 ss. | Step supera 3400 líneas físicas. Cola rápida repite reproducción, eliminación y detección. Cambios unilaterales pueden alterar RNG y resultados. | Extraer primero proyecciones puras y contrastar ambas rutas antes de unificar. |
| Alto | Simulation/SimulationState.cs:9–44 y Simulation/SimulationSystems.cs | Población y censo reemplazables, AdvanceTo público y estado privado distribuido. Un host puede desincronizar mundo y motor. | Un propietario por corrida, vistas de lectura y pruebas de frontera. |
| Alto | Models/Organism.cs:5, 873 y Models/PhenotypeEcologyContext.cs:15–60 | GUID externos y acoplamientos implícitos AsyncLocal. Fuera de Step algunos valores vuelven al perfil de reserva. | Resolver identidad lógica en comparadores y registrar el ámbito al medir efectos. |
| Medio | World/Worldd.cs:242–272 y Evolution/SexualReproductionSystem.cs:Reproduce | Filtrar aristas por consulta y población por parche asigna listas. Coste O(N·E) y O(P·N) en recorridos respectivos. | Medir índices estables antes de sustituir recorridos. |
| Medio | Models/Organism.cs:441–1377 | Energía, movimiento, reproducción y aptitud en una entidad mutable. Morphology se vuelve a expresar al leer. | Caracterizar cálculos y separar lecturas puras. |
| Medio | Simulation/SimulationEngine.cs:2257 ss. y Statistics/*Printer.cs | Formato cada 10 ciclos aun con destino nulo. Complica aislar el coste de observación. | Separar proyección y escritura con pruebas del texto. |
| Medio | Experiments/*ExperimentRunner.cs:RunDefault, RunSingle, WriteSummaryCsv | Cinco implementaciones de 1179–1270 líneas repiten agregación y CSV. Nombres fijos pueden colisionar entre procesos. | Validar esquemas y aislar directorios antes de compartir utilidades. |
| Medio | Evolution/SpeciesDetectionSystem.cs:33–105, Detect | Umbrales fijos y candidaturas temporales. Un intervalo distinto altera la persistencia efectiva. | Registrar sensibilidad y separar identificación de interpretación. |
| Medio | Evolution/GenomeMutator.cs:250–310 y GenomeRecombiner.cs:115 ss. | La unión de dos genomas puede exceder 24 loci tras mutación. | [#4](https://github.com/Berlyng/evolutionSim/issues/4) decidir si el umbral debe ser global. |
| Bajo | Statistics/GenealogyCsvExporter.cs:6, SimulationStatisticsCollector.cs:8 | No se encontró invocación directa desde el motor por sus nombres. Posible uso externo. | Verificar consumidores antes de retirar o integrar. |
| Bajo | Simulation/SimulationFactory.cs:65–85 y README_FASE_8_1.txt | Comentario de dos flujos frente a tres reales y numeración histórica ambigua. | Documentar procedencia y nombres históricos. |

N es población, P parches, E aristas. No se infiere un coste temporal medido de esos órdenes.
