# Project Genesis · Validación integral 8.1.6

## Resumen ejecutivo

La base de 8.1.5 conserva las referencias observadas. En C1000 con 1000 fundadores el modo rápido tardó 19,64 s frente a 76,61 s en normal. La comparación alternada con 8.1.4 no muestra una mejora o degradación sostenida atribuible a la modularización. En normal dominan estadísticas y proyecciones. En rápido dominan movimiento y alimentación. La semilla 42 llegó a C25000 en 598,32 s. Se recomienda revisar las incidencias científicas antes de introducir cambios de rendimiento que compliquen su diagnóstico.

## Integración y reproducibilidad

[PR #24](https://github.com/Berlyng/evolutionSim/pull/24) integrado por merge commit tras comprobar destino, ocho archivos, revisiones, conflictos, referencias y [Actions](https://github.com/Berlyng/evolutionSim/actions/runs/52614803367). GitHub confirmó merged. La rama local inicial estaba limpia en c9701c3. develop avanzó por fast-forward a [4d024b4f52bafd2656b74e3f773656731790df40](https://github.com/Berlyng/evolutionSim/commit/4d024b4f52bafd2656b74e3f773656731790df40) con el mismo árbol. No se encontró issue exclusiva de 8.1.5. #22 pertenece a 8.1.4. No se cerró ninguna incidencia.

[Issue #25](https://github.com/Berlyng/evolutionSim/issues/25) · [Rama y commits](https://github.com/Berlyng/evolutionSim/commits/feature/phase-8.1.6-performance-scalability-validation) · [PR y comprobaciones](https://github.com/Berlyng/evolutionSim/pulls?q=is%3Apr+head%3Afeature%2Fphase-8.1.6-performance-scalability-validation).

Se publicaron herramientas en tests/Observe, series compactas y SVG en experiments/phase-8.1.6, documentación y un workflow manual con tiempo limitado y resultados descargables. No se modificaron motor, escritorio, baselines ni configuración científica. El workflow manual se revisó localmente sin lanzar ejecuciones adicionales en runners remotos. La CI habitual se verifica en el PR. [Protocolo](../Performance/BENCHMARK_PROTOCOL.md) · [Comandos y versiones](../../experiments/phase-8.1.6/README.md) · [Entorno](../../experiments/phase-8.1.6/environment/host.json).

## Regresión

Las auditorías anteriores documentan 4551 líneas iniciales y complejidad estimada 98. La revisión actual mantiene 2718 y 43, con StepStages de 553 líneas y 13 métodos. Compilación Release correcta. Pasaron 105 pruebas, incluidas las cinco largas y los 25 puntos. Se volvieron a comparar 6606 pares de estados archivados y 13212 registros de presentación. Los 12 CSV coincidieron. Como control adicional se ejecutó de nuevo 98765 normal con límite 1600 y se obtuvieron 1971 organismos y dos grupos. Las seis ejecuciones nuevas a C5000 coincidieron con los valores históricos. El alcance y los datos variables quedan en [regresión](../Testing/INTEGRAL_REGRESSION.md) y [determinismo](../Testing/DETERMINISM_VALIDATION.md).

## A · Rendimiento natural

| Escenario | Tiempo medio s | Ciclos/s | Pico MB | Asignación MB |
|---|---:|---:|---:|---:|
| Normal C100 | 3.68607 | 27.12916 | 66.99008 | 918.51588 |
| Rápido C100 | 1.83718 | 54.43128 | 61.26797 | 336.7073 |
| Normal C1000 | 76.60612 | 13.05379 | 77.93459 | 17441.26117 |
| Rápido C1000 | 19.63532 | 50.92863 | 75.99309 | 5914.49784 |
| Normal C1600 | 141.37423 | 11.31748 | 77.7257 | 28409.45062 |
| Rápido C1600 | 30.52619 | 52.41401 | 73.27334 | 9572.19749 |
| Rápido C5000 | 105.36311 | 47.45494 | 78.31962 | 32758.44957 |
| Rápido C10000 | 236.39801 | 42.30154 | 77.95507 | 68991.32956 |

[Comparación histórica y dispersión](../Performance/PERFORMANCE_BASELINE_8_1_6.md) · [Pausas y colecciones](../Performance/GC_ANALYSIS.md) · [Tipos asignados](../Performance/MEMORY_PROFILE.md).

## B–E · Resultados y prioridades

- **B.** [Escalabilidad por tamaño](../Performance/SCALABILITY_ANALYSIS.md) y [estrés](../Testing/STRESS_TESTS.md). Se alcanzó C1000 desde 25000 fundadores con 6807 individuos medios por paso. Los 50000 iniciales se extinguieron en C83.
- **C.** [Cuellos de botella](../Architecture/PERFORMANCE_BOTTLENECKS.md), [CPU](../Performance/CPU_PROFILE.md), [etapas](../Performance/EXECUTION_MODE_COSTS.md) y [complejidad](../Performance/ALGORITHMIC_COMPLEXITY.md).
- **D.** [Biodiversidad por semilla](../Science/EXTENDED_BIODIVERSITY_OBSERVATIONS.md), [estabilidad](../Performance/LONG_RUNNING_STABILITY.md) y [mundos independientes](../Performance/MULTI_WORLD_PERFORMANCE.md).
- **E.** [Propuestas, coste y riesgo](../Performance/OPTIMIZATION_BACKLOG.md) y [proyecciones hasta mil millones de ciclos](../Performance/TEMPORAL_SCALABILITY.md).

## Incidencias abiertas y orden sugerido

Verificadas en GitHub. A, M y B indican riesgo alto, medio y bajo. La frecuencia indica la evidencia disponible. Una condición cubierta por una prueba no proporciona una tasa de incidencia en el mundo.

| Orden | Incidencia | Severidad | Frecuencia o condición | Ciencia | Arquitectura | Persistencia | Escala |
|---:|---|---|---|---|---|---|---|
|1|#20 AdvanceTo|A|uso externo, sin desincronización observada en Step|A|A|A|M|
|2|#19 catálogo mutable|A|mutación externa posible, sin contaminación detectada al intercalar|A|A|A|A|
|3|#2 NaN|A|población vacía, tres extinciones en estrés, sin medir NaN por evento|A|M|A|M|
|4|#3 grupos tras extinción|A|extinción entre censos, frecuencia sin cuantificar|A|M|A|M|
|5|#9 continuidad taxonómica|A|no se atribuyen los recambios al defecto, sin tasa|A|M|A|M|
|6|#4 límite de loci|M|no se extrajo máximo individual, media 10,73 en C25000|A|M|A|A|
|7|#7 rachas rápidas|A|omisión caracterizada en pasos intermedios|A|M|A|M|
|8|#8 columnas CSV|M|contrato conocido 33/32, igualdad binaria no demuestra validez|M|M|A|B|
|9|#12 morfología|M|3000 valores distintos en 6606 registros normales y 689 en control|M|M|M|B|

Separar cada corrección, definir resultado científico esperado y preservar comparadores anteriores. No aparecieron defectos nuevos suficientemente aislados para abrir otra issue. Las extinciones observadas requieren interpretación ecológica.

## Decisiones estratégicas

1. El principal coste normal es StatisticsAndProjections, 58,45 % de los intervalos medidos.
2. El muestreo de pilas señala calculadoras y promedios en normal, y Move en rápido. No permite descomponer exactamente CPU física.
3. El bloque estadístico asignó 1179 MB en C150 normal. MorphologyProfile fue el tipo con mayor volumen muestreado. En rápido el bloque Move asignó 484 MB.
4. En C25000 creció el historial. La memoria residente no creció de forma sostenida durante los cinco tramos.
5. El equipo procesó 150839325 organismos-paso en 25000 ciclos. No se sostuvo un N fijo ni se estableció capacidad máxima.
6. El conteo de portadores por familia y el filtrado por parche tienen riesgo de escalamiento al crecer F y P. Faltan barridos controlados para ordenar empíricamente los exponentes.
7. Rápido fue 2,01, 3,90 y 4,63 veces más veloz en C100, C1000 y C1600.
8. Frente a 8.1.4, C1000 cambió −0,93 % en normal y +2,41 % en rápido. Dos pares no prueban una mejora ni un perjuicio.
9. No está demostrada la viabilidad de 100000 individuos sostenidos. Habría que aislar capacidad ecológica y computacional.
10. Un millón queda fuera de la evidencia. Harían falta pruebas de memoria, densidad, índices y nivel de representación.
11. Para múltiples planetas hacen falta independencia de reloj, catálogo, RNG y salida, presupuestos por proceso y pruebas concurrentes. Se validaron hasta 16 mundos intercalados.
12. Las etapas comunes representaron aproximadamente 32 % normal y 89 % rápido en la copia instrumentada. Incluyen observación, de modo que no se dispone de una fracción puramente biológica.
13. Después de C5000 hubo más linajes y se observaron cuatro grupos en C25000 para 42. No se generaliza a todas las semillas.
14. Limitan el coste por individuo, copias, censos, genética y reconstrucción de historia. A tasa constante de C10000, un millón de ciclos demandaría unos 23640 segundos.
15. Primero investigar portadores por familia, lecturas morfológicas repetidas y listas de movimiento, con comprobación de orden e identidad.
16. El diseño multiescala puede estudiarse sin optimizar previamente. Para campañas geológicas habrá que validar una representación más económica.
17. Antes de persistir, resolver reloj, catálogo, finitud, semántica de extinción y continuidad, esquema genético, trackers y formatos. Especificar cursores aleatorios y tolerancias por campo si se justifican científicamente.
18. La evidencia permite proponer 8.1.7 en cambios aislados tras revisión y autorización. No se inició.
19. No existe equivalencia física de ciclo a año. La extrapolación ignora cambios de régimen, ambiente y evolución del historial.
20. Estudiar cohortes por hábitat y linaje, individuos donde importen las interacciones y transferencias auditables de población, energía y diversidad. Evaluar el error contra simulaciones individuales.

## Límites de aceptación

C50000 se descartó al consumir C25000 casi todo el presupuesto. Sin prueba multiplataforma, garantías de concurrencia, prueba visual de WPF, captura literal del estado de Random ni diagnóstico de raíces de memoria. La cifra de CPU es muestral. No se ejecutó el workflow manual remoto. Los escenarios observados permiten revisar el PR, sin extrapolar la equivalencia a configuraciones no ensayadas.
