# Mapa de mutaciones

| Clase | Límite y autores | Protección de esta fase |
|---|---|---|
| A · Estructural | La fábrica instala las listas originales. Ambas colas llaman AddNewborns, ReplacePopulation y, en censo, ReplaceDetectedSpecies. WorldFactory crea regiones y conexiones. | Altas y reemplazos centralizados. La topología y los setters heredados siguen disponibles. |
| B · Individual | Feed, ConsumeEnergy, Eat, SpendEnergy, Die, MoveToPatch, MoveToLocation y Reproduce escriben energía, edad, ubicación o marcas. La expresión se consulta bajo los ámbitos del paso. | Sin cambios. El acceso a un elemento de la vista conserva su identidad. |
| C · Ambiental | ClimateSystem.AdvanceCycle, Region.SetTemperature, Worldd.AdvanceCycle, Grow, Consume, RegisterDeath y ConsumeFromPatch cambian temperaturas y reservas. | Se respetan el orden, los dos registros de bajas y la deduplicación. |
| D · Histórica | Detect mantiene núcleos, candidatos e IDs. RecordDetection y RecordSimulationExtinction mantienen historia y eventos. | Se conserva la actualización posterior al reemplazo y la extinción fuera de intervalo. |
| E · Estadística | Capturas vegetales, RegisterMigrations, Calculate de inmigración y BoomBust, resúmenes y resultados. | Sin duplicar llamadas en rápido ni cerrar huecos de #7. |
| F · Temporal | Step autoriza AdvanceSimulationCycle en la etapa ambiental. El estado consulta el reloj del mundo. | Se rechazan los saltos y el avance directo del mundo vinculado (#20). |
| G · Aleatoria | Tres Random de fábrica, consumo en sistemas y GUID de identidad. | Ningún sorteo en los nuevos métodos. Orden previo en [mapa RNG](RANDOM_CONSUMPTION_MAP.md). |

```mermaid
sequenceDiagram
    participant E as Motor
    participant S as Estado
    participant D as Detector
    participant H as Historial
    E->>S: Leer CurrentCycle y calcular el índice siguiente
    Note over E,S: Ambiente, alimentación, gasto y movimiento
    Note over E,S: Reproducción y capturas según modo
    E->>S: AddNewborns en lista vigente
    Note over E,S: Registrar bajas y filtrar vivos en orden
    E->>S: ReplacePopulation con lista ya materializada
    opt Censo debido
        E->>D: Detect
        D-->>E: Lista calculada
        E->>S: ReplaceDetectedSpecies
        E->>H: RecordDetection
    end
```

El diagrama resume los puntos coincidentes. Las rutas normal y rápida conservan cuerpos separados y ventanas de observación distintas. El filtro LINQ conserva su única materialización por ruta. Ninguna mutación B a G se ha unificado.

## Fase 8.1.4

AddNewbornsAndRegisterDeaths anexa sobre la referencia vigente. ReplaceWithSurvivors sustituye después de observar las bajas. RefreshSpecies publica antes de la historia. [Efectos por etapa](BIOLOGICAL_SIDE_EFFECTS.md).
