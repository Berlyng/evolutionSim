# Ciclo de vida del estado

```mermaid
stateDiagram-v2
    [*] --> Pausa: fábrica y censo C0
    Pausa --> Activo: Start o Resume con CanStep
    Activo --> Pausa: Pause
    Activo --> Activo: Tick con paso disponible
    Pausa --> Pausa: Tick sin efecto o Step manual
    Activo --> Pausa: Step manual
    Activo --> Terminal: límite o población vacía
    Pausa --> Terminal: último paso manual
    Terminal --> Pausa: Reset con fábrica nueva
```

CanStep exige CurrentCycle menor que Cycles y población no vacía. En 8.1.7.1 el estado lee World.Cycle. El clima usa el índice local siguiente antes del avance del mundo. Los saltos directos se rechazan. Véase [autoridad temporal](TEMPORAL_AUTHORITY.md).

Tick pausado devuelve null. Step manual deja el controlador pausado. ExecuteOneStep conserva el último resultado y detiene IsRunning al finalizar. Reset se admite también desde pausa y ejecución. Limpia LastResult e invoca la fábrica recibida. El aislamiento presupone que esa fábrica retorna otro motor. Una vista anterior conserva su estado original.

Para 8.2 habrá que decidir qué reloj es autoridad, cómo se coordinan clima y reservas sin organismos, qué etapas quedan vacías y qué significa terminar una corrida. Separar fin de biosfera de fin del mundo exige especificar detección, eventos de extinción únicos, pausas, límites, cadencias y unidades antes de cambiar CanStep. No se han introducido años, escalas físicas ni un reloj nuevo.
