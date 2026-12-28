# Arquitectura en 978bf63

La solución original contiene un ejecutable net10.0 y un consumidor WPF net10.0-windows. No contiene pruebas, AGENTS.md ni README general. Los siete TXT describen entregas históricas. Los doce CSV son resultados anteriores y se conservan sin reejecutar sus campañas. Véase el [inventario por archivo](SOURCE_INDEX.md).

| Entrada o módulo | Responsabilidad y frontera |
|---|---|
| Program, SimulationRunner | Selección de campaña por argumento o bucle Start/Tick con salida de consola. |
| SimulationFactory, SimulationSystemsFactory | Construyen mundo, tres RNG, sistemas, población, censo inicial y motor. SimulationSystems agrupa instancias que conservan memoria entre pasos. |
| SimulationConfig, PhenotypePhase7Profile | Registro de parámetros y perfil. Default usa 98765, 1000 individuos y 1600 ciclos. Hay además constantes en las clases biológicas. |
| SimulationController | Coordina pausa, paso y reinicio por fábrica. Tick pausado devuelve null. No posee hilo. |
| SimulationState, WorldFactory, Worldd | Listas públicas reemplazables, ciclo monótono y grafo fijo. El estado visible no incluye RNG, anomalías, carroña, candidatos ni todo el historial. |
| SimulationEngine.Step | Abre cinco ámbitos de acoplamiento. Avanza ciclo, clima, plantas, carroña, alimentación, gasto, muertes, desplazamiento local y migración. Reproduce, filtra, detecta y emite resultados. La cola rápida sustituye el tramo posterior a migración salvo en el último ciclo. |
| Models, Evolution | Genoma y organismo, expresión, apareamiento, detección e historia. Los calculadores de selección comparan cohortes observadas. |
| Ecology, World | Alimentación, persecución, consumo, reservas, cadáveres y movimientos sobre parches conectados. |
| Statistics, Output | Resúmenes y exportadores, impresores de variación y distancia, seguimiento demográfico. El motor construye también texto por su cuenta y registros SimulationStepResult. |
| Experiments | Cinco runners paralelos, resultados tipados, seguimiento regional, detalle y resumen CSV. Paralelismo entre corridas. |
| Desktop | Páginas XAML, controles de tendencias y árbol. El original no compilaba. En 8.0 se enlazan temporizador, navegación, acciones y parte del dashboard. Las páginas secundarias carecen de modelos de datos funcionales. |

**Frontera de escala.** CanStep exige población positiva y ciclo inferior al límite. Un mismo paso representa clima, edad, consumo y movimiento. Reanudar desde un JSON de métricas perdería estado privado. Un reloj planetario independiente y la agregación de cohortes exigirían validación específica posterior.
