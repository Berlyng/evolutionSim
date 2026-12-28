# Project Genesis · Informe de fase 8.1.0

[Issue #6](https://github.com/Berlyng/evolutionSim/issues/6) · [PR #10 hacia develop](https://github.com/Berlyng/evolutionSim/pull/10) · [GitHub Actions](https://github.com/Berlyng/evolutionSim/pull/10/checks) · [Archivos modificados](https://github.com/Berlyng/evolutionSim/pull/10/files)

## Dictamen ejecutivo

El motor produce **evolución observable y especiación detectable bajo las reglas del detector**. Las seis poblaciones terminaron C1000 con una especie y las seis llegaron a C5000 con dos o tres. La primera confirmación descendiente ocurrió entre C1175 y C4275 según la semilla. Medir sólo en C1000 infravalora la diversificación tardía. Los resultados no demuestran aislamiento reproductivo irreversible ni una radiación adaptativa.

Hay evidencia suficiente para iniciar una extracción pequeña y reversible de proyecciones en 8.1.1 **cuando se autorice**. Los resultados acumulativos de normal y rápido difieren incluso en la última llamada. Es necesario preservar esa diferencia hasta decidir el contrato. No se ha iniciado la refactorización.

## Procedencia y ejecución

El [PR #5](https://github.com/Berlyng/evolutionSim/pull/5) estaba abierto, sin conflicto, con destino develop, sin revisiones que pidieran cambios y con [verify aprobado](https://github.com/Berlyng/evolutionSim/actions/runs/52343431450). Se verificó el SHA de la cabeza 18ed363 y se fusionó mediante GitHub sin eludir protecciones. La base de esta fase es [f0552740a6da8bd52530d1df820e18acbf31b711](https://github.com/Berlyng/evolutionSim/commit/f0552740a6da8bd52530d1df820e18acbf31b711), con árbol idéntico al del PR integrado. Rama feature/phase-8.1.0-advanced-characterization. Main permanece en 978bf63cf27e54baaecdf840358ead33227c1d83. El PR #10 queda abierto.

El trabajo se ejecutó en un clon Git del repositorio oficial. No se reescribió la copia del Escritorio de fase 8.0. El árbol de EvolutionSim y los cinco archivos tests/Baselines coinciden con develop. No se regeneraron referencias, modificaron parámetros biológicos ni cambiaron los sorteos.

## Compilación y pruebas

SDK 10.0.405, runtime 10.0.16, Windows x64. Restore correcto. Recompilación Release de solución y compilación del observador con cero errores y advertencias. El host VSTest utilizó una carpeta temporal alternativa y escribió los TRX solicitados.

| Grupo | Aprobadas | Fallidas | Omitidas |
|---|---:|---:|---:|
| Originales cortas y regresión inicial | 24 | 0 | 0 |
| Originales largas independientes | 5 | 0 | 0 |
| Nuevas de caracterización, integración y experimento | 25 | 0 | 0 |
| **Casos distintos** | **54** | **0** | **0** |

Antes de implementar se repitieron los 29 casos originales, incluidos los cinco recorridos largos que comparan 25 puntos. La corrida de consola 98765 dio C1600, población 1971, Valle 369, Bosque 917, Llanura 685 y dos especies. La última ejecución local corta incluyó 49 casos, de los que 24 son repeticiones. Los cinco largos se contabilizan una sola vez desde la validación inicial. Las comprobaciones de defectos caracterizan el estado actual. No representan criterios científicos de corrección.

[Primera CI del PR aprobada](https://github.com/Berlyng/evolutionSim/actions/runs/52356768419). CI incorpora compilación del observador, pruebas rápidas, caracterización, integración y referencias cortas. Largas y experimentales quedan en el disparador manual. [Detalle de contratos](../Testing/ADVANCED_CHARACTERIZATION.md).

## Comparación de trayectorias

| Semilla | Último ciclo pareado | Estados desde C0 | Primera diferencia del indicador de estructura |
|---|---:|---:|---:|
|42|1000|1001|10|
|123|1000|1001|9|
|2026|1000|1001|8|
|9999|1000|1001|9|
|123456|1000|1001|8|
|98765|1600|1601|9|

**6606 estados coincidentes** en identidad y ascendencia canónicas, energía, edad, posición, genoma, expresión, morfología, recursos, anomalías, clima, flujos comunes, censo y evolución interna de candidatos e historial. El comparador traduce GUID a ordinales, usa una huella por paso y genera detalle de valores y diferencia al detectar cambios. El control negativo 42 frente a 123 localizó ExplorationDrive en C0, región 0, individuo 0. No demuestra igualdad del estado privado de Random ni entre plataformas.

**Diferencias reales.** En C1 el DTO rápido presenta cero regiones frente a tres. En C10 no imprimió líneas frente a 83. Los indicadores de estructura pueden incluir ceros sustitutos. En el caso mínimo 42 con límite 2 la racha final sin nacimientos es 1 en rápido frente a 2 en normal porque la ruta rápida intermedia no actualiza el tracker. Esto afecta al informe, sin divergencia biológica detectada en los pares ensayados. Las extensiones rápidas posteriores al corte pareado no certifican equivalencia hasta C5000.

[Equivalencia por área](../Testing/EXECUTION_MODE_EQUIVALENCE.md) · [Cómo localizar una divergencia](../Testing/TRAJECTORY_COMPARISON.md)

## Campaña y biodiversidad

Dos ejecuciones por semilla hasta el corte, conservando la rápida para continuar a C5000. Se exportaron 201 observaciones por semilla, una cada 25 pasos desde cero. Se verificaron balances y sumas regionales en las 1206 filas. Los periodos entre censos conservan la última clasificación. Las celdas de ciclo son población / especies.

| Semilla | C1000 | C1600 | C2000 | C5000 | Primera confirmación descendiente | Máx. simultáneo | Linajes registrados |
|---|---:|---:|---:|---:|---:|---:|---:|
| 42 | 4467 / 1 | 5437 / 1 | 10247 / 1 | 7142 / 2 | 2875 | 2 | 2 |
| 123 | 2082 / 1 | 4956 / 1 | 6614 / 1 | 9447 / 2 | 3225 | 2 | 2 |
| 2026 | 1587 / 1 | 6859 / 1 | 6823 / 1 | 6965 / 2 | 4275 | 2 | 2 |
| 9999 | 12120 / 1 | 2836 / 2 | 1282 / 1 | 9862 / 3 | 1175 | 3 | 6 |
| 123456 | 8128 / 1 | 9373 / 2 | 9581 / 2 | 7337 / 2 | 1250 | 3 | 7 |
| 98765 | 2625 / 1 | 1971 / 2 | 9227 / 1 | 3933 / 2 | 1200 | 3 | 8 |

Las primeras tres columnas de la siguiente tabla cuentan pérdidas locales de ocupación, una transición de positivo a cero. Las demás cifras son acumuladas a C5000. Hubo 141 episodios locales y ninguna extinción global.

| Semilla | Valle | Bosque | Llanura | Migraciones | Nacimientos | Muertes | Censos con pendientes |
|---|---:|---:|---:|---:|---:|---:|---:|
|42|2|1|26|200405|804730|798588|3|
|123|0|0|33|226286|833212|824765|3|
|2026|2|0|38|250243|754695|748730|3|
|9999|0|0|3|184290|1003934|995072|20|
|123456|0|0|20|163875|999778|993441|19|
|98765|0|0|16|194419|931148|928215|43|

Hay 27 IDs taxonómicos acumulados contando las seis raíces independientes, 13 activos al final. No se deben tratar los IDs de distintas simulaciones como un catálogo común de especies. En 98765 aparecieron ocho linajes a lo largo de la historia. La primera candidatura de C1000 se interrumpió. S2 se confirmó en C1200, S3 en C1400 y S4 en C1600. En ese momento sólo coexistían S3 y S4. Al cierre de C5000 estaban S3 y S8. [Todas las filiaciones e intervalos](../Science/BIODIVERSITY_ANALYSIS.md) · [Datos completos por ciclo de censo](../../experiments/phase-8.1.0/biodiversity/).

La mediana de tamaño pasó de aproximadamente 1 a 1.79–2.17. La distancia genética media muestreada terminó en 0.367–0.495 frente a 0.278–0.283 al inicio. Los modificadores fenotípicos partieron sin dispersión y terminaron con diferencias medibles. Los cambios en rasgos heredables son observables. Se necesitan controles adicionales para atribuir por separado selección, deriva, migración y efecto fundador.

## Qué limita el reconocimiento

El detector compara once rasgos normalizados y una similitud ecológica ponderada. Divide si el cuantil inferior del 10 % de aceptación al centroide cae por debajo de 0.70 y hay al menos 60 individuos. Absorbe grupos menores de 30, fusiona pares con aceptación superior a 0.60 y conserva núcleos a distancia de hasta 0.80. Una candidatura nueva necesita cuatro censos consecutivos con el mismo progenitor y continuidad de distancia hasta 0.60. Hay 75 pasos entre primera observación y alta normal.

Hay divergencia dentro de taxones únicos. La geografía modifica oportunidades de encuentro pero no entra directamente en la clasificación. El apareamiento no consulta la etiqueta de especie. La fusión de grupos, el tamaño mínimo y la persistencia son filtros comprobados. Que sean excesivos o que el flujo génico sea el principal limitante son hipótesis. Habría que contrastar tratamientos antes de cambiar reglas. [Algoritmo](../Science/SPECIATION_ANALYSIS.md) · [Distancias](../Science/GENETIC_DIVERGENCE.md).

## Rendimiento y arquitectura

En las pilas bajo Step, dotnet-trace atribuyó tiempo inclusivo a diagnósticos y seguimiento del 56.04 % en normal y 8.71 % en rápido. LINQ y colecciones aparecieron en 71.37 % y 66.75 %. Las categorías se solapan. En 150 pasos se asignaron 2003 frente a 736 MB acumulados y el máximo residente del proceso fue aproximadamente 82.50 frente a 81.56 MB. La muestra incluye carga concurrente y no establece un umbral de rendimiento. [Protocolo](../Performance/PRE_REFACTORING_PROFILE.md).

Para millones de años faltan una escala temporal física, un reloj que sobreviva a la extinción global y una estrategia multiescala validada. El seguimiento individual, las enumeraciones por parche, ordenaciones, historiales crecientes, acoplamiento a la salida y reconstrucción de DTO hacen inviable extrapolar linealmente el modelo actual. Un JSON de observación no guarda todos los RNG ni la memoria necesaria para retomar el cálculo.

## Incidencias abiertas

| Issue | Evidencia y decisión |
|---|---|
| [#2](https://github.com/Berlyng/evolutionSim/issues/2) | Medias no finitas en población vacía. Conservada. |
| [#3](https://github.com/Berlyng/evolutionSim/issues/3) | Censo desfasado tras extinción entre intervalos. Conservada. |
| [#4](https://github.com/Berlyng/evolutionSim/issues/4) | La recombinación puede exceder el umbral de 24 loci. Conservada. |
| [#7](https://github.com/Berlyng/evolutionSim/issues/7) | Nueva. Rachas terminales incompletas en rápido. |
| [#8](https://github.com/Berlyng/evolutionSim/issues/8) | Nueva. CsvStatisticsExporter declara 33 campos y escribe 32 con uno vacío. |
| [#9](https://github.com/Berlyng/evolutionSim/issues/9) | Nueva. Una discontinuidad sintética completa puede dejar cero grupos visibles con vivos y crear una raíz nueva. No se observó en la campaña. |

## Cambios, aceptación y siguiente extracción

Se añadieron tests/Observe, pruebas y esquemas en EvolutionSim.Tests, experimentos en experiments/phase-8.1.0, cinco mapas y propuestas arquitectónicas, tres documentos científicos, tres de pruebas, perfil e informe. Se actualizaron README, roadmap, configuración del proyecto de pruebas y workflow. [Comparador](https://github.com/Berlyng/evolutionSim/commit/b6d423953764e3c8285eeb704f186e77e597b2dd) · [Pruebas](https://github.com/Berlyng/evolutionSim/commit/ac991a72ca58212d1623bd3ec1c578b441fc2664) · [Arquitectura](https://github.com/Berlyng/evolutionSim/commit/1ef289ca9e303a43c7e60b2a29ab1a705986ea3f) · [Campaña](https://github.com/Berlyng/evolutionSim/commit/914412179ff9acf08190cebc0eba9f4915333549) · [Historial](https://github.com/Berlyng/evolutionSim/pull/10/commits).

- [x] PR #5 integrado y rama nueva desde develop actualizado.
- [x] Compilación Release, originales preservadas, baselines intactos, cinco largas y control histórico verificados.
- [x] [Flujo](../Architecture/SIMULATION_STEP_FLOW.md), [azar](../Architecture/RANDOM_CONSUMPTION_MAP.md), [estado](../Architecture/STATE_OWNERSHIP.md) y [efectos](../Architecture/SIDE_EFFECTS_MAP.md) documentados.
- [x] Comparador implementado y equivalencia investigada.
- [x] Especiación caracterizada y campaña ejecutada.
- [x] Estadísticas y telemetría caracterizadas, pruebas nuevas ejecutadas.
- [x] Perfil, propuesta, documentación y planificación actualizados.
- [x] GitHub Actions verificado y PR #10 publicado hacia develop.
- [x] Código biológico preservado y regresiones verificadas.

No queda pendiente un criterio de ejecución de 8.1.0. La revisión y fusión de #10, el tratamiento de incidencias y cualquier cambio de arquitectura requieren decisiones posteriores.

**Recomendación para 8.1.1.** Empezar por MapCohort y los mapas que reciben diagnósticos ya calculados. Usar funciones concretas sin tocar la captura, el instante de lectura, los ámbitos AsyncLocal ni la salida. Comparar DTO completo y texto entre versiones, además de las 25 referencias. Extraer después las proyecciones regionales y de historia. Mantener rachas y seguimiento de inmigrantes en sus posiciones actuales. Revertir sólo la extracción que introduce la primera diferencia. [Plan de ocho subfases](../Architecture/REFACTORING_PLAN_8_1.md).
