# Efectos secundarios y observabilidad

| Operación aparentemente local | Efecto y riesgo | Control previo a extracción |
|---|---|---|
| Evaluate, ordenar y enumerar capacidades de alimento | Las claves llaman a Random. Reenumerar altera el siguiente sorteo. | Comparar cada ciclo y conservar ToList. |
| TryHunt, Move y Migrate | Cobran energía antes de terminar la acción. Puede haber bajas sin desplazamiento. | Conciliar energía, rutas y cadáveres antes de filtrar. |
| CarcassSystem.RegisterDeath | Modifica depósito y conjunto de GUID. Llamadas repetidas en el ciclo se deduplican. | Probar segunda llamada y degradación siguiente. |
| Reproduce | Actualiza progenitores mientras construye descendencia. | Observar elegibilidad antes y éxito después, sin insertar prematuramente. |
| Detect, RecordDetection y RecordSimulationExtinction | Actualizan memoria e identidades incluso con población inmóvil. | Nunca repetir Detect sobre el mismo motor para explicar un resultado. |
| Calculate en seguimiento demográfico y reproductivo de inmigrantes | Acumula episodios, rachas y seguimiento. | Separar de las proyecciones sin memoria. |
| Lectura de costes térmicos y energéticos | Depende de AsyncLocal. Mover la consulta puede cambiar el valor aunque no escriba. | Comparar dentro del alcance de Step y comprobar su restauración. |
| GetHistories, Morphology, LINQ y construcción del DTO | Producen objetos y listas. Una colección de sólo lectura no siempre congela sus elementos. | Materializar una vez, preservar orden. |
| Interpolación y WriteLine | El texto se construye aun con NullSimulationOutput. Cultura y orden observables. | Verificar límites 10, 25, 50 y 100. |
| Exportadores y campañas | Escriben con nombres y formatos concretos, pueden sobrescribir archivos. | Usar directorios aislados y comprobar encabezado y aridad. |

Véanse [orden del ciclo](SIMULATION_STEP_FLOW.md) y [estado](STATE_OWNERSHIP.md).
