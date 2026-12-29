# Matriz de ejecución

N = normal y cierre programado. F = rápida intermedia. Orden en EvolutionSim/Simulation/SimulationEngine.cs, Step y RunFastExperimentTail sobre 7c87e4f. Los nombres de sistemas remiten al archivo homónimo. A identifica código idéntico, B una transición equivalente rodeada de lecturas específicas, C diferencias de observación deliberadas, D contratos pendientes y E efectos sensibles. Las etiquetas pueden coexistir.

| Orden y sitio anterior | N | F | Entrada → salida y escrituras | Flujo y riesgo temporal |
|---|---|---|---|---|
| 1 Step 123–256 | común | común | CanStep, estado y límite → ciclo, contextos de diagnóstico | E, AdvanceTo una vez, #20 |
| 2 Worldd.AdvanceCycle | común | común | regiones y parches → temperatura, anomalías, reservas y biomasa, capturas antes/después | E, C climático en orden regional |
| 3 CarcassSystem.AdvanceCycle | común | común | depósitos y marcas → decaimiento y limpieza | E, antes de cualquier captura |
| 4 FeedingSystem.Feed 318 | común | común | organismos, plantas y restos → energía, recursos, bajas y depósitos | E, R, consumo inmediato en caza |
| 5 ConsumeEnergy 361 y recorrido 371 | común | común | individuos → edad, energía, bajas y carroña | E, antes del desplazamiento |
| 6 CalculateAfterFeeding 398 | común | común | parches → balance de alimentación | C, antes de cambiar posiciones |
| 7 Move 409 y migración 420 | común | común | energía y posición → coste, parche, región y registros | E, R condicional |
| 8 bifurcación 439 | migrantes y candidatos | omite estas capturas | población tras movimiento → observaciones previas | C, antes de pagar reproducción |
| 9 reproducción 773 / 2956 | escalares locales | configuración | lista, mundo y costes → parejas, gasto y crías con recuento | B/E, R y L, orden de parejas |
| 10 observación 797–914 | parejas, inmigración, nacimientos por región | omite | progenitores y crías → contadores | C, lista aún sin crías |
| 11 incorporación 921 / 2974 | igual | igual | crías → final de lista y segundo registro | A/E, incluye muertos anteriores |
| 12 bajas 960 | cuenta por región | omite | lista ampliada → mortalidad regional | C, antes del filtro |
| 13 filtro 996 / 3011 | igual | igual | lista ampliada → lista viva y bajas globales | A/E, materialización inmediata |
| 14 BoomBust 1028 | actualiza | omite | población → rachas | C/D, #7 afecta al cierre |
| 15 censo 1065 / 3036 | si toca | si toca | vivos y ciclo → detección y sustitución de especies | A/E, sin sorteo |
| 16 historia | presenta en censo | sin presentación equivalente | detección y extinción → RecordDetection o RecordSimulationExtinction fuera de censo si se extingue | B/D, #3 y #9 |
| 17 resultado | morfología en censo con vivos, regiones, historia, filogenia, resumen y detalle | mínimos y valores predeterminados | estado → SimulationStepResult, generación y contadores | C/D, #2, #7 y #12 |
| 18 salida | resumen cada 10, detalle de parches cada 50 y genética cada 100, informes según intervalo y mensaje de extinción | sale de la cola | proyecciones → llamadas al presentador | C, respetar anidamiento y líneas vacías |

R, C y L corresponden a los tres generadores del [mapa](RANDOM_CONSUMPTION_MAP.md). La categoría C de observación es independiente del generador climático. La columna F jamás describe el último ciclo configurado.
