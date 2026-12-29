# Consumo aleatorio en f055274

SimulationFactory:69–85 crea tres instancias por motor. Las líneas indican sitios estáticos de consumo, no un contador fijo por ciclo. No se ha envuelto ni adelantado Random.

| Flujo | Orden y consumidores |
|---|---|
| R = s | InitialPopulationFactory.Create efectúa Next(0,3) y once NextDouble por fundador. El mismo objeto continúa en ecología y reproducción. |
| C = s+1000 | ClimateSystem:127, un NextDouble por región en orden de enumeración. Alimenta la anomalía con memoria. |
| R | FeedingSystem:343,364 sortea caza y, si no la elige, carroñeo. Las claves de orden llaman a Organism.GetHuntingAbility, GetScavengingAbility y GetForagingAbility. PredationSystem:425,562 muestrea y evalúa presas, Organism:1238,1282 evalúa ataque y escape y PredationSystem:180 sortea captura si procede. |
| R | PatchMovementSystem:235,319,388 y MigrationSystem:294,376,441,521,591. Decisión, valoración de alternativas y cruce según rama. El parche de destino regional se sortea sólo tras sobrevivir al coste. |
| R | SexualReproductionSystem:642 baraja candidatos por parche, :363 elige índice por intento, :614 sortea aceptación de candidatos elegibles. Cada pareja exitosa consume herencia y mutación antes de continuar la búsqueda. |
| R | GenomeRecombiner:255 toma once decisiones en InheritanceOrder. GenomeMutator:131,142 prueba cada rasgo en MutationOrder y sólo si muta consume la amplitud adicional. Exploración precede a adaptación cárnica al mutar, pero la sigue al heredar. |
| L = s+2000 | GenomeRecombiner:180,198 recorre identificadores ordenados. Un sorteo elige copia compartida o transmisión unilateral. GenomeMutator:185–224 prueba pérdida, activación y valor, con amplitud condicional. Luego duplicación e innovación :260–326. CreateUniqueLocusId:362 puede repetir NextInt64 ante colisiones. |

El orden entre flujos también importa, pues el número de crías cambia con decisiones previas. Guid.NewGuid en Organism:873 identifica instancias sin consumir R, C o L. Los GUID intervienen en igualdad, deduplicación y seguimiento. Se traducen a ordinales en el diagnóstico. El detector, historia, estadísticas e impresión no sortean. Ordenar antes de calcular una clave aleatoria, paralelizar individuos o materializar dos veces una consulta con ruido cambia el contrato.

## Fase 8.1.4

Reproduce pasa la misma lista y el mismo SexualReproductionSystem una vez por ciclo. No cambia el orden de R y L. El resto de auxiliares carece de sorteos. El flujo C precede a la bifurcación. [Matriz de riesgos](EXECUTION_MODE_MATRIX.md).
