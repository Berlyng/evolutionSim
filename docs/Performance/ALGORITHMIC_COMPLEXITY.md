# Complejidad algorítmica

N individuos, R regiones, P parches totales, nₚ residentes por parche, S grupos detectados, K grupos candidatos o provisionales, G rasgos y loci consultados por genoma, F familias estructurales presentes, H observaciones históricas, L linajes, D vecinos accesibles, B nacimientos y T caracteres. Las tablas hash se suponen O(1) medio, y AddRange O(B) amortizado. Los tiempos son del perfil normal de 150 pasos salvo indicación. Los costes de bloques incluyen sus suboperaciones.

| Componente y método | Coste o cota | Evidencia | Coste observado | Prioridad |
|---|---|---|---|---|
| FeedingSystem.Feed | O(N + Σ nₚ log nₚ) más evaluación de claves | GroupBy y tres órdenes locales en 112,447,547,675 | 827 ms | P2 |
| Recursos y pastoreo | O(1) por acceso directo, O(P) barrido si acceso constante | depósitos locales y AdvanceEnvironment | ambiente 4 ms | P3 |
| PredationSystem | hasta seis intentos de muestreo por búsqueda más preparación local | PreySampleSize y bucle 418 | dentro de Feed | P2 |
| SexualReproductionSystem.Reproduce | O(NP) para candidatos, barajado lineal, hasta 12 intentos por búsqueda más genética de B hijos | Where dentro de cada parche, MaxMateSearchAttempts | 437 ms | P2 |
| GeneticDistanceCalculator y transmisión | O(G) por recorrido simple, ordenar identificadores puede añadir O(G log G) | GeneticDistanceCalculator.cs, GenomeRecombiner.cs | incluido en cálculos y reproducción | P2 |
| PatchMovementSystem.Move y MigrationSystem.Migrate | barridos de N y vecinos por decisión, hasta O(ND log D) si se ordenan D alternativas por individuo más búsquedas del mundo | Where, vecinos y ordenaciones 492/763 | 943 ms, 1321 en rápido | P1 |
| Gasto y bajas | O(N) más búsquedas de región y parche | ApplyEnergyCosts y RegisterDeaths | 304 ms | P2 |
| CarcassSystem.RegisterDeath | O(1) medio por identificación con HashSet, más acceso a depósito | dos barridos y registro en caza | incluido en gasto y cierre | P2 |
| Cierre | O(N+B+R), memoria O(N+B) | anexar, revisar, contar y materializar vivos | 91 ms | P2 |
| SpeciesDetectionSystem.Detect | por censo, particiones recursivas sobre subconjuntos y orden local, asignaciones hasta O(N S G), pares O(K² G) por pasada | SplitRecursively 844, pares 1259, centroides y búsquedas | UpdateSpecies 127 ms | P2 |
| CaptureEligibility y padres | O(NR+P+B) con conjuntos de IDs, más cálculos de parejas | Where por región y partición de candidatos | 298 y 322 ms | P1 |
| GenomeStructuralStatisticsCalculator.Calculate | O(NG + F N G) en peor caso del recuento | SelectMany, GroupBy y por familia Where y Any sobre loci | 11,39 % inclusivo | P1 |
| Diagnósticos fenotípicos | O(N) por barrido de cohorte con rasgos fijos, O(NR) al filtrar por región | Calculate, BuildCohort y promedios repetidos | locomoción 10,24 % inclusivo | P1 |
| SpeciesHistoryTracker | copiar O(H+L) más orden de registros | GetHistories y ToRecord | incluido en proyecciones | P2 |
| PhylogenyBuilder | ordenar aristas O(L log L), más recorridos de ascendencia según profundidad | Build, nodos y aristas | incluido en proyecciones | P2 |
| DTO y salida | O(1) constructor superior con referencias ya preparadas, más elementos emitidos y O(T) de texto | SimulationStepResult y SimulationPresenter | 2,30 ms superior, 167 ms informes | P3 |

Los bucles entre grupos no recorren todas las parejas de organismos. Las constantes del mundo actual ocultan el crecimiento en P y R. El caso F creciente puede acercar el coste de portadores al cuadrático en N incluso con G acotado. El historial copiado en cada paso puede acumular coste cuadrático en la duración si crece linealmente. Son riesgos teóricos. La población efectiva cambió en las pruebas, sin barrido independiente de F, K, P o H. Falta variar esas dimensiones de forma controlada para identificar el peor exponente empírico.
