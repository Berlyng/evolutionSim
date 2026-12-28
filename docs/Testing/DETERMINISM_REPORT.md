# Auditoría de determinismo

## Fuentes y alcance

| Origen | Estado, consumidores y riesgo |
|---|---|
| Simulation/SimulationFactory.cs:69–85, semilla s | System.Random compartido por la población inicial (un Next y once NextDouble por fundador), FeedingSystem, PredationSystem, capacidades de Organism, PatchMovementSystem, MigrationSystem, SexualReproductionSystem, GenomeRecombiner y GenomeMutator para rasgos. Añadir una sola extracción desplaza las posteriores. |
| s+1000 | ClimateSystem. Sortea anomalías en orden de regiones, con memoria por región. |
| s+2000 | Recombina y muta loci estructurales, incluidos identificadores NextInt64. El constructor legado sin este flujo tiene comportamiento distinto. |
| Models/Organism.cs:873 | Guid.NewGuid identifica individuos, padres, muertes ya contabilizadas y migrantes. No se compara el GUID bruto. El contador de especies pertenece a cada detector. |
| Experiments/*Runner.cs | Parallel.ForEach con grado según Environment.ProcessorCount. Semillas 98765–98774 en cuatro campañas, 98765–98784 en metabólica. La finalización y mensajes pueden intercalarse. No compartir un motor entre hilos. |
| Models/PhenotypeEcologyContext.cs | Cinco AsyncLocal con Push y Dispose en Step. El ámbito exterior puede usar otros valores. Prueba de restauración del acoplamiento corporal. |
| Colecciones y coma flotante | Población ordenada, diccionarios, agrupaciones, empates de ordenación y sumas. Exp, Pow, Sin y Sqrt pueden propagar diferencias pequeñas a decisiones discretas. Mantener orden actual y runtime para comparación estricta. |

La búsqueda en el código original no encontró Random.Shared, Random sin semilla, DateTime.Now, DateTime.UtcNow ni uso del reloj para decisiones del motor. El temporizador de la ventana reparada elige cuándo llamar Tick. El formato de consola y gráficas puede depender de cultura. Los exportadores revisados usan InvariantCulture. La salida a nombres CSV fijos puede sufrir colisiones entre campañas concurrentes.

## Evidencia

- Mismo proceso. Dos instancias independientes, reinicio, Tick/Step y trazas normales frente a salida contada y modo rápido. El ensayo de modo rápido usa 100 fundadores durante 30 pasos, huella cada cinco pasos. El modo rápido entrega colecciones vacías en pasos intermedios. No se presupone igualdad de telemetría. No hay interruptor independiente para todos los diagnósticos.
- Cultura. La referencia corta de 42 se serializó bajo es-ES y en-US en el mismo proceso. Igualdad completa en esa prueba.
- Procesos separados. El escritor y el host xUnit son independientes. Los cinco arranques se contrastaron hasta C10. Véase el [informe](../Audits/PHASE_8_0_AUDIT.md) para el cierre de las comparaciones a C1000.
- Control histórico adicional en proceso de consola. 98765 llegó a C1600 con 1971 individuos, 369 en Valle, 917 en Bosque, 685 en Llanura y dos especies, como indica README_FASE_8_1.txt.
- Plataforma verificada localmente Windows x64 con .NET 10.0.16. No se ha demostrado identidad entre arquitecturas, versiones de runtime o sistemas operativos. El hash es de estado biológico observable, no una garantía de igualdad de todas las variables privadas.
