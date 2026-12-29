# Orden efectivo de Step

Base f055274. Líneas de EvolutionSim/Simulation/SimulationEngine.cs salvo indicación. La numeración expresa dependencia temporal. Los símbolos R, C y L designan los tres flujos del [mapa de sorteos](RANDOM_CONSUMPTION_MAP.md). El guion indica ausencia de sorteos del motor. La última columna indica si la operación completa se puede extraer como función pura.

```mermaid
flowchart TD
  A{CanStep} -->|No| Z[null]
  A -->|Sí| B[Acoplamientos y ciclo]
  B --> C[Clima y reservas antes del crecimiento]
  C --> D[Worldd avanza y crecen plantas]
  D --> E[Reservas después y degradación de carroña]
  E --> F[Estrategias, caza, carroñeo y pastoreo]
  F --> G[Gasto y edad, registrar muertos, balance vegetal]
  G --> H[Movimiento local y migración]
  H --> I{Rápido y ciclo menor al límite}
  I -->|Sí| J[Reproducir, añadir crías y filtrar]
  I -->|No| K[Inmigrantes y candidatos reproductivos]
  K --> L[Reproducir y observar progenitores]
  L --> M[Añadir crías, registrar bajas y filtrar]
  M --> N[Balance y memoria demográfica]
  N --> O[Censo e historia si procede]
  J --> P[Censo e historia si procede]
  P --> Q[DTO mínimo]
  O --> R[Proyección, diagnósticos y DTO completo]
  R --> S[Salida periódica y extinción]
  S --> T[Restaurar ámbitos]
  Q --> T
```

| Orden y llamada | Estado leído → escritura o resultado | RNG | Dependencia, riesgo y pureza |
|---|---|---|---|
| 1 · Step 123–254 | CanStep lee población y límite. Abre cinco ámbitos, enlaza sistemas y calcula siguiente ciclo. | — | Un guard previo evita efectos tras el final. Ámbitos con Dispose, impuro. |
| 2 · 255–278, State.AdvanceTo y World/ClimateSystem.AdvanceCycle | Incrementa ciclo del estado, guarda N inicial. Perfiles y anomalía previa → anomalía y temperatura por región. | C | El reloj del mundo todavía no avanzó. Orden de regiones sensible, impuro. |
| 3 · 279–295, PlantResourceCycleTracker y World/Worldd.AdvanceCycle | Fotografía antes, aumenta ciclo mundial, PlantPopulation.Grow modifica biomasa, raíces y semillas. Fotografía después. | — | No intercambiar muestras. Estado de plantas y tracker mutable. |
| 4 · 296–317, Ecology/CarcassSystem.AdvanceCycle | Vacía deduplicación del ciclo y degrada depósitos. | — | Antes de muertes nuevas, impuro. |
| 5 · 318, Ecology/FeedingSystem.Feed | Vivos, hambre, comida y temperatura → categorías por parche. Primero caza, luego carroñeo y pastoreo. PredationSystem.TryHunt cobra energía y puede matar y registrar. GrazingSystem consume plantas. Produce FeedingResult. | R | Las listas se ordenan con claves estocásticas. El orden altera los recursos del siguiente, impuro. |
| 6 · 325–389, Models/Organism.ConsumeEnergy | Sólo vivos, temperatura de parche → resta gasto, aumenta edad. Segundo recorrido registra cadáveres de todos los muertos. | — | Deduplicación incluye presas ya registradas. No adelantar el filtro. Impuro. |
| 7 · 390–405, CalculateAfterFeeding | Población aún sin filtrar, reservas y fotos → balance vegetal por región. | — | Lectura dependiente de instante. Proyección pura si se fijan las fotos. |
| 8 · 408 y 419, PatchMovementSystem.Move y MigrationSystem.Migrate | Parches, poblaciones, aristas y energía → cobros, posiciones, rutas y eventos. | R | Un organismo puede desplazarse y migrar en el mismo paso. Un gasto puede matarlo. Impuro. |
| 9 · 438–772 | Rápido intermedio salta a 3623. Normal registra migraciones, elegibilidad por región y candidatos por parche antes de aparear. | — | Registro con memoria de inmigrantes. Proyecciones separables, registro impuro. |
| 10 · 773 o 3645, Evolution/SexualReproductionSystem.Reproduce | Adultos del parche → barajado, hasta 12 intentos por búsqueda, compatibilidad y aceptación. GenomeRecombiner.Combine precede a GenomeMutator.Mutate. Constructor Organism asigna GUID, padre, madre lógica, generación, expresión y energía. Luego cobra a ambos y marca edad reproductiva. | R,L | La cría se guarda aparte. No participa hasta el siguiente ciclo. Impuro. La morfología se calcula al consultarla. |
| 11 · 782–919 | Normal calcula éxito de parejas y de inmigrantes, nacimientos regionales e identidades parentales antes de insertar crías. | — | Los padres ya han pagado. La historia de inmigrantes tiene efectos acumulativos. |
| 12 · 920–1017 o 3662–3717 | AddRange, segundo registro de bajas, conteo regional sólo normal, reemplazo por lista de vivos. Muertes = N inicial + nacimientos − N final. | — | Filtrar antes altera balances y carroña. La fórmula es pura, la actualización no. |
| 13 · 1029–1058 | Normal actualiza rachas y episodios de PopulationBoomBustDiagnosticsTracker a partir del balance y población final. | — | No reconstruible con una sola observación. Impuro. |
| 14 · 1062–1107 o 3722–3759 | Cada intervalo, SpeciesDetectionSystem.Detect reemplaza censo, persiste candidatos y SpeciesHistoryTracker.RecordDetection actualiza historia. Normal imprime detector. Extinción fuera de censo cierra historial. | — | Impuro. Mantener frecuencia y desfase conocido #3. |
| 15 · 1109–1490 | Normal calcula divergencia morfológica en censo con vivos, media de generación, regiones, parches, rutas, especies, observaciones, eventos y PhylogenyBuilder.Build. | — | Proyecciones de estado actual y último censo. Puras con datos y orden fijados. |
| 16 · 1492–2255 | Estructura, expresión, efecto metabólico, cohortes metabólica, térmica, tamaño, locomoción, dieta y morfología → SimulationStepResult. | — | Los modificadores dependen del ámbito activo. Separables manteniendo el contexto. |
| 17 · 2260–3619 | Cada 10 ciclos escribe resumen, diagnósticos y rutas. Dentro de ese bloque, cada 50 parches, cada 100 o al límite variación y desglose, en censo divergencia y aislamiento. Al final evalúa mensaje de extinción fuera del bloque periódico. | — | El formato depende de cultura. Destino externo impuro incluso si sólo se observa. |
| 18 · alternativa 3760–3940 | Cola rápida devuelve contadores, media y marcadores vacíos. Salta salida e informes del ciclo intermedio. | — | Proyección separable. El último paso configurado sí sigue el camino completo. |
| 19 · salida de Step | El bucle de una sola iteración termina y los cinco ámbitos se restauran en orden inverso. | — | El llamador recibe el resultado y puede ver otros acoplamientos. |

No hay etapa autónoma de selección natural. Supervivencia diferencial y éxito reproductivo aparecen en las operaciones anteriores.

## Proyecciones de 8.1.1

La numeración anterior describe el original. En el punto 13, PopulationStatisticsMapper recibe el diagnóstico después de actualizar las rachas y antes del censo. En el punto 16, CohortStatisticsMapper convierte los resultados de cada calculador al construir las cohortes globales y regionales. Ambos permanecen dentro de los ámbitos de Step. El salto rápido intermedio sigue evitando estas llamadas. [Contrato de los mapas](STATISTICS_PROJECTIONS.md).

## Fase 8.1.4

El prefijo usa RegisterDeaths tras el gasto. Tras la bifurcación se comparten Reproduce, AddNewbornsAndRegisterDeaths, ReplaceWithSurvivors y RefreshSpecies. [Diagramas y cierres](BIOLOGICAL_EXECUTION_PATHS.md).

## Recorrido vigente en 8.1.5

El [mapa de etapas](STEP_STAGES.md) describe las llamadas actuales de Step y RunFastExperimentTail. Las referencias anteriores de este documento se conservan como registro histórico.
