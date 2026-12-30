# Etapas de Step en 8.1.5

SimulationEngine.Step mantiene CanStep, los ámbitos de acoplamiento, el reloj, el límite y la selección de modo. StepStages es una clase interna sin campos. Cada llamada utiliza las instancias ya creadas por el motor. Las tuplas devuelven contadores y referencias a las estructuras que ya existían. No hay registro de módulos, contexto global ni una interfaz para ejecutar arbitrariamente las etapas.

```mermaid
flowchart TD
 A[Índice local y población inicial] --> B[AdvanceEnvironment]
 B --> C[Feed]
 C --> D[ApplyEnergyCosts y primer registro]
 D --> E[Move]
 E --> F{Rápido antes del límite}
 F -->|sí| G[Reproduce]
 F -->|no| H[Registrar migrantes y CaptureEligibility]
 H --> I[Reproduce]
 I --> J[ObserveParents]
 J --> K[ClosePopulationWithRegions]
 G --> L[ClosePopulation]
 K --> M[Rachas demográficas]
 M --> N[UpdateSpecies con presentación]
 L --> O[UpdateSpecies sin presentación]
 N --> P[Proyecciones y salida completa]
 O --> Q[Resultado intermedio]
```

| Límite | Contrato temporal y datos |
|---|---|
| AdvanceEnvironment | Clima con el ciclo vigente, capturas antes y después del crecimiento, decaimiento y limpieza del registro de carroña. |
| Feed | La alimentación usa la población y los parches actuales. Devuelve FeedingResult sin adelantar el consumo metabólico. La caza conserva el depósito y consumo inmediatos. |
| ApplyEnergyCosts | Recorre vivos en orden, obtiene la temperatura local, aplica gasto y edad, registra bajas y devuelve el balance vegetal antes de cualquier movimiento. |
| Move | Primero el movimiento de parche y luego la migración. El motor conserva la lectura de LastMigrationEvents en la ruta completa. |
| CaptureEligibility | Solo en ejecución completa. Captura elegibilidad, conteos por parche e identidades por región después de migrar. |
| Reproduce y ObserveParents | El mismo sistema produce una lista y su tamaño. La ruta completa observa parejas, inmigrantes, nacimientos y progenitores sobre la lista anterior. |
| ClosePopulation y ClosePopulationWithRegions | Ambas anexan y repiten el barrido de bajas. Solo la segunda cuenta bajas por región antes de sustituir la lista por los supervivientes en orden. El balance se calcula tras publicar. |
| UpdateSpecies | Si toca censo, detectar, publicar, registrar historia y notificar cuando hay presentador. Fuera de censo solo se registra la extinción si corresponde. Las rachas normales preceden al censo. |

El último ciclo configurado sigue por la rama completa. La extinción rápida anticipada conserva su contrato reducido. Las observaciones costosas siguen fuera de esa ruta. El clima, la ecología y la herencia reutilizan sus flujos aleatorios anteriores. Véase el [mapa de consumo](RANDOM_CONSUMPTION_MAP.md).

## Límites del cambio

Step conserva la construcción detallada del resultado normal, los diagnósticos, la presentación y el control de duración del paso. RunFastExperimentTail conserva el resultado reducido. Los sistemas de dominio siguen siendo los propietarios de los algoritmos. La clase de etapas no guarda organismos entre pasos ni crea generadores. La [auditoría](../Audits/PHASE_8_1_5_REPORT.md) identifica las pruebas y el alcance de la equivalencia.
