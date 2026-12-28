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

Un JSON de resultados no permite reanudar una corrida. Faltan las secuencias internas de Random y la memoria completa de sistemas. Ninguna de las clases anteriores cambia durante esta fase en el código de producción.
