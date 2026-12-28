# Qué identifica el detector

Lectura de Evolution/SpeciesDetectionSystem.cs en f055274. La unidad es un grupo de genomas de individuos vivos reconocido por una regla de compatibilidad. No es una etiqueta permanente de cada organismo ni una medición directa de fertilidad entre especies.

```mermaid
flowchart TD
  A[Vivos] --> B{Hay núcleos confirmados}
  B -->|No| C[Una raíz, si hay vivos]
  B -->|Sí| D[Dividir por aceptación al centroide]
  D --> E[Absorber grupos menores de 30]
  E --> F[Fusionar máxima aceptación superior a 0.60]
  F --> G[Asignación uno a uno hasta distancia 0.80]
  G --> H[Grupos sin asignar buscan progenitor]
  H --> I{Mismo progenitor y distancia hasta 0.60}
  I -->|Sí| J[Incrementar racha]
  I -->|No| K[Reiniciar en uno]
  J --> L{Cuatro detecciones}
  L -->|Sí| M[Nuevo ID y fecha de primera observación]
  L -->|No| N[Mostrar dentro del progenitor]
  K --> N
```

### 1. Condiciones exactas

Detect:160 filtra vivos. Sin vivos limpia confirmados y pendientes. Sin confirmados crea una raíz con todos. SplitRecursively:844 compara cada individuo con el centroide aritmético de once rasgos. Ordena la aceptación y toma índice piso((N−1)·0.10). Si el valor es ≥0.70 o N<60 detiene esa división. En caso contrario usa el menos compatible con el centroide y el menos compatible con éste. Cada individuo se asigna al más compatible, con empate al primero. Semillas iguales o partición vacía cancelan la división.

ConsolidateSmallClusters absorbe grupos menores de 30 en el grupo grande de mayor aceptación, recalculando centroide. Sin grupos grandes reúne todos. MergeReproductivelyConnectedClusters combina repetidamente el par más compatible mientras su aceptación sea estrictamente mayor que 0.60. Este umbral de aceptación y la distancia 0.60 de continuidad de candidatos son magnitudes distintas.

Detect:306–843 asigna pares núcleo anterior/grupo con distancia genética ≤0.80 ordenados por distancia, primera fecha, ID y posición de grupo. Reserva ambos una sola vez. Cada grupo sobrante busca el núcleo asignado más próximo o, sin asignaciones, el ID anterior más antiguo. FindMatchingPendingCandidate:1512 exige el mismo progenitor, candidato previo sin usar y distancia mínima ≤0.60. Si no coincide inicia una racha de uno. Los pendientes se suman a la población mostrada del progenitor, pero el núcleo interno conserva su centroide propio.

### 2. Duración

Cuatro censos sucesivos, con tres intervalos de 25 entre primera observación y confirmación, es decir 75 pasos desde la primera observación. El inicio real podría ser anterior. FirstDetectedCycle se retrotrae al inicio de racha. ConfirmedCycle señala el alta efectiva. La pérdida de continuidad borra el candidato anterior en el siguiente reemplazo. Si un confirmado deja de asignarse, SpeciesHistoryTracker registra NoLongerDetected. Eso no prueba la muerte de sus integrantes. La extinción global tiene evento separado.

### 3–5. Rasgos, geografía y migración

Véase [distancias](GENETIC_DIVERGENCE.md). La prueba de aceptación usa once rasgos y un segundo término ecológico con cinco de ellos. No usa distancia geográfica, parentesco, morfología expresada ni aislamiento observado. El grafo condiciona los encuentros porque Reproduce opera por parche. Migrar puede homogeneizar si los recién llegados se reproducen. Un cruce de región no certifica flujo génico efectivo.

### 6–9. Interpretación y restricciones

Puede haber diferencias genéticas regionales con un solo taxón. Un cuantil descarta la influencia de colas pequeñas en la decisión inicial. Los cortes de tamaño, fusión, asignación a núcleos previos y persistencia pueden ocultar linajes breves o raros. Su contribución causal requeriría variar cada regla en un experimento posterior. El clasificador aproxima aislamiento con compatibilidad potencial. SexualReproductionSystem.FindCompatiblePartner selecciona por parche, aptitud, energía y aceptación estocástica sin consultar SpeciesId. Así puede haber cruces entre grupos confirmados. Esta campaña no identifica tales parejas individuales.

### 10–11. Radiación y diversidad

La división recursiva admite varios grupos y múltiples descendientes del mismo nodo. PhylogenyBuilder organiza nodos por progenitor histórico y profundidad. Para llamar adaptativa a una radiación faltan pruebas de ventaja funcional y ocupación diferencial. Diversidad genética mide diferencias heredables, fenotípica mide expresión y taxonómica cuenta grupos confirmados. MorphologyDivergenceCalculator asigna individuos a centroides respetando capacidades oficiales con fines diagnósticos. No cambia la clasificación ni impone barreras.

### 12. Evidencia histórica 98765

En C1000 y C1025 hubo un pendiente y en C1050 ninguno. Otra candidatura en C1075 se interrumpió. La primera secuencia que confirmó un descendiente comenzó en C1125. S2 se confirmó en C1200, S1 dejó de detectarse en C1275. S3 apareció como candidato en C1325 y se confirmó en C1400 bajo S2. S2 salió del censo en C1450. En C1525, C1550 y C1575 volvió a verse un pendiente. En C1600 se confirmó S4 bajo S3. Los dos grupos presentes fueron S3 y S4, no los dos fundadores de una separación permanentemente estable. S4 dejó de detectarse en C1700.

Entre C1525 y C1600 el tamaño global varió de 3355 a 1971 y la distancia genética Bosque–Llanura de 0.193718 a 0.193796, con valores intermedios 0.102437 y 0.118374. La continuidad durante cuatro censos se infiere de la fecha confirmada, el historial y el código. La separación geográfica o un cuello de botella como causa precisa exigirían controles adicionales. No se registran aceptaciones de cada división individual.

**Excepción reproducida [#9](https://github.com/Berlyng/evolutionSim/issues/9).** Con reemplazo sintético total de 60 individuos de óptimo 0 por 60 de óptimo 40 se supera la distancia de continuidad. No queda asignación de núcleo, el detector devuelve cero grupos visibles con un pendiente y en la siguiente detección crea una raíz nueva al estar vacía la lista confirmada. Este caso no invalida el requisito de cuatro detecciones para un descendiente ordinario. No se corrigió.
