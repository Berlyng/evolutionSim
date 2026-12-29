# Recorridos biológicos de 8.1.4

Referencia 7c87e4f. C0 representa la inicialización. Cada Step admisible establece los contextos de diagnóstico y avanza el reloj. Las flechas expresan orden, incluidos los puntos donde aún se puede observar la lista anterior.

## Normal original y cierre configurado de ambos modos

```mermaid
flowchart TD
 A[CanStep y AdvanceTo] --> B[Clima y plantas antes y después de AdvanceCycle]
 B --> C[Decaimiento de carroña y alimentación con bajas de caza]
 C --> D[Consumo y edad → registro temprano → balance vegetal]
 D --> E[Movimiento y migración]
 E --> F[Migrantes y candidatos por región y parche]
 F --> G[Reproducir y contar]
 G --> H[Capturar parejas y progenitores antes de insertar]
 H --> I[Anexar y registrar bajas otra vez]
 I --> J[Bajas regionales]
 J --> K[Filtrar y publicar lista → balance → rachas]
 K --> L{Censo}
 L -->|sí| M[Detectar y publicar → historia y presentación]
 L -->|no| N[Registrar extinción si procede]
 M --> O[Proyecciones y resultado completo]
 N --> O
 O --> P[Salida según calendario y extinción]
```

## Rápido original antes del límite

```mermaid
flowchart TD
 A[Reloj → clima → plantas → carroña] --> B[Alimentación y caza → gasto y edad]
 B --> C[Primer registro → balance vegetal → movimiento y migración]
 C --> D[Reproducir y contar]
 D --> E[Anexar y segundo registro]
 E --> F[Filtrar y publicar → balance]
 F --> G{Censo}
 G -->|sí| H[Detectar y publicar → historia]
 G -->|no| I[Anotar extinción si procede]
 H --> J[Resultado reducido y retorno]
 I --> J
```

La extinción anticipada en la cola rápida no reconstruye la salida normal. El último ciclo configurado entra por la ruta normal aunque esté activado el modo rápido.

## Resultado

```mermaid
flowchart TD
 A[Prefijo común con RegisterDeaths tras el gasto] --> B{FastExperimentMode y ciclo menor que límite}
 B -->|sí| C[RunFastExperimentTail]
 B -->|no| D[Step y candidatos]
 C --> E[Reproduce]
 D --> E
 E -->|normal| F[Observación parental]
 E -->|rápido| G[AddNewbornsAndRegisterDeaths]
 F --> G
 G --> H[RegisterDeaths tardío]
 H -->|normal| I[Bajas regionales]
 I --> J[ReplaceWithSurvivors]
 H -->|rápido| J
 J -->|normal| K[Rachas]
 K --> L{Censo}
 J -->|rápido| L
 L -->|sí| M[RefreshSpecies]
 M --> N[Historia según llamador]
 L -->|no| O[Extinción si procede]
 N --> P[Resultado propio de cada ruta]
 O --> P
```

La convergencia representa cuerpos compartidos. Los dos llamadores conservan la secuencia explícita. Véanse la [matriz](EXECUTION_MODE_MATRIX.md) y los [efectos](BIOLOGICAL_SIDE_EFFECTS.md).
