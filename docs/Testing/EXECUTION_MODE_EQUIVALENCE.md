# Comparación de modos

Seis pares independientes con configuración Default salvo semilla, límite común 5000 y FastExperimentMode de la segunda instancia. Se contrastó desde C0 hasta el límite de observación de cada par. Las instancias rápidas siguieron hasta C5000. Los cortes intermedios son prefijos de esa trayectoria, no reinicios que obligan a pasar por la ruta final. Los últimos pasos configurados se probaron por separado.

| Semilla | Hasta | Estados iguales en las áreas críticas | Primera diferencia de estructura publicada | Primera diferencia textual |
|---|---:|---:|---:|---:|
|42|1000|1001|10|10|
|123|1000|1001|9|10|
|2026|1000|1001|8|10|
|9999|1000|1001|9|10|
|123456|1000|1001|8|10|
|98765|1600|1601|9|10|

Se validaron también los cortes 10, 100, 500 y 1000 y el histórico 1600. [Evidencia por par](../../experiments/phase-8.1.0/equivalence/).

| Área | Resultado observado |
|---|---|
| A. Biología | Misma secuencia de individuos, genealogía canónica, energía, edad y estado reproductivo. |
| B. Ecología | Misma ubicación, depósitos y flujos comunes de caza, comida, movimiento, migración, nacimientos y muertes. |
| C. Genética | Mismo hash conjunto con los once rasgos, loci, expresión y morfología. |
| D. Ambiente | Mismas temperaturas, anomalías, biomasa aérea, raíces y semillas. |
| E. Detección | Idénticos grupos publicados, asignaciones de núcleos, candidatos y siguiente identificador. |
| F. Historia | Registros y eventos internos iguales. La presentación rápida intermedia entrega listas vacías. |
| G. Estadísticas | Contadores comunes y generación iguales. GenomeStructure.GenomesWithStructuralLoci muestra 1 frente a 0 por primera vez en los ciclos tabulados. Otros marcadores ya pueden diferir desde C1. |
| H. Presentación | Desde C1, 3 regiones frente a 0 en DTO. En C10 hubo 83 líneas normales y 0 rápidas por semilla. |

**Caso mínimo [#7](https://github.com/Berlyng/evolutionSim/issues/7).** Con semilla 42 y límite 1 ambas rutas son completas. Con límite 2 el tracker normal acumula 2 ciclos sin nacimientos y el rápido sólo 1. Con límite 100 la racha regional de Llanura fue 100 frente a 1. El salto en SimulationEngine.cs:438 evita el Calculate de :1029. En el último paso se calcula el DTO completo, pero con memoria incompleta. Con extinción anticipada tampoco se fuerza un último paso completo. No se detectó un efecto biológico asociado dentro del alcance medido.

Los 6606 estados coincidentes no demuestran igualdad universal ni equivalencia de todos los campos del DTO. No se comprobó identidad entre plataformas ni igualdad entre modos más allá de cada horizonte pareado.
