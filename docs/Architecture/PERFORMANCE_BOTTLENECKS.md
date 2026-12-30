# Cuellos de botella de la base 4d024b4

| Orden de investigación | Componente | Evidencia | Prioridad |
|---|---|---|---|
| 1 | Estadísticas y proyecciones normales | 58,45 % de intervalos y 1179 MB en C150. Revisar portadores por familia y perfiles repetidos | P1 |
| 2 | Movimiento y migración | 31,34 % del rápido y 484 MB. Vecindad y listas temporales | P1 |
| 3 | Alimentación | 24,88 % del rápido. Orden local y consultas dependientes de RNG | P2 |
| 4 | Reproducción | 16,05 % del rápido. Filtrado por parche antes del barajado | P2 |
| 5 | Historia y filogenia | 693 observaciones en C10000 para una semilla, sensibilidad a duración | P2 |

Las categorías se comparan dentro de cada modo. El orden expresa prioridades de investigación, no una suma entre perfiles. Los resultados rápidos siguen incluyendo el cierre completo. El esfuerzo para escalas planetarias deberá considerar resolución, almacenamiento y semántica de eventos además de CPU. [Perfil](../Performance/CPU_PROFILE.md) · [Coste por etapa](../Performance/EXECUTION_MODE_COSTS.md) · [Propuestas](../Performance/OPTIMIZATION_BACKLOG.md).
