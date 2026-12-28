# Biodiversidad observada

Las seis trayectorias de 5000 pasos terminaron con más de una especie. En C1000 las seis todavía tenían una. Las celdas de ciclo muestran población / especies confirmadas. Una confirmación no garantiza persistencia.

| Semilla | C1000 | C1600 | C2000 | C5000 | Primera confirmación descendiente | Máx. simultáneo | Linajes registrados |
|---|---:|---:|---:|---:|---:|---:|---:|
| 42 | 4467 / 1 | 5437 / 1 | 10247 / 1 | 7142 / 2 | 2875 | 2 | 2 |
| 123 | 2082 / 1 | 4956 / 1 | 6614 / 1 | 9447 / 2 | 3225 | 2 | 2 |
| 2026 | 1587 / 1 | 6859 / 1 | 6823 / 1 | 6965 / 2 | 4275 | 2 | 2 |
| 9999 | 12120 / 1 | 2836 / 2 | 1282 / 1 | 9862 / 3 | 1175 | 3 | 6 |
| 123456 | 8128 / 1 | 9373 / 2 | 9581 / 2 | 7337 / 2 | 1250 | 3 | 7 |
| 98765 | 2625 / 1 | 1971 / 2 | 9227 / 1 | 3933 / 2 | 1200 | 3 | 8 |

## Pérdidas locales y flujos

Las tres primeras columnas numéricas cuentan transiciones de ocupación positiva a cero detectadas en cada paso, sin contar las regiones inicialmente vacías. Se registraron 136 en Llanura, cuatro en Valle y una en Bosque. Ninguna extinción global. Las seis corridas acabaron con las tres regiones ocupadas. Un censo con pendientes puede ser parte de una misma candidatura.

| Semilla | Valle | Bosque | Llanura | Migraciones | Nacimientos | Muertes | Censos con pendientes |
|---|---:|---:|---:|---:|---:|---:|---:|
|42|2|1|26|200405|804730|798588|3|
|123|0|0|33|226286|833212|824765|3|
|2026|2|0|38|250243|754695|748730|3|
|9999|0|0|3|184290|1003934|995072|20|
|123456|0|0|20|163875|999778|993441|19|
|98765|0|0|16|194419|931148|928215|43|

## Rasgos y diferencias

| Semilla | d genética media C0 → C5000 | Distancia fenotípica C5000 | Mediana de tamaño C0 → C5000 | Adaptación cárnica C5000 | Metabolismo C5000 |
|---|---|---:|---|---:|---:|
|42|0.2783 → 0.3869|0.01244|0.9965 → 1.8504|0|1.1369|
|123|0.2833 → 0.3804|0.01134|0.9983 → 1.9384|0|1.1917|
|2026|0.2776 → 0.3668|0.00974|0.9843 → 1.7852|0|1.0550|
|9999|0.2813 → 0.4954|0.00828|0.9934 → 2.0086|0.2786|1.2563|
|123456|0.2790 → 0.3957|0.01035|1.0013 → 2.1693|0|1.3394|
|98765|0.2780 → 0.4378|0.00861|0.9906 → 2.0276|0|1.4673|

Distancias por muestra de 1024 pares. Las columnas de rasgos son medianas poblacionales. El cero publicado tiene seis decimales en el CSV. Todas las distancias fenotípicas partieron de cero. La mediana inicial de adaptación cárnica fue próxima a 0.05 en las seis semillas. En 9999 el contraste entre d genética alta y distancia fenotípica más baja al cierre muestra que los indicadores ordenan las corridas de forma distinta. La mediana cárnica describe un rasgo y no el porcentaje de presas ingeridas.

## Linajes y duración

Identificadores locales por semilla. Intervalos desde confirmación hasta pérdida de detección, con extremo derecho excluido. Un signo + indica persistencia al cierre.

| Semilla | Filiación y ventanas de detección |
|---|---|
| 42 | S1 0+ → S2 2875+ |
| 123 | S1 0+ → S2 3225+ |
| 2026 | S1 0+ → S2 4275+ |
| 9999 | S1 0–1250 → S2 1175–1900. De S2 nacen S3 1400–1725 y S4 1825+. S4 → S5 2050+ → S6 2625+. |
| 123456 | S1 0+ da S2 1250+, S3 2150–2300, S4 2400–2550, S5 2725–2775, S6 2875–2900 y S7 3000–3375. |
| 98765 | S1 0–1275 → S2 1200–1450 → S3 1400+. S3 da S4 1600–1700, S5 1800–1875, S6 2125–2200 y S7 2800–3825. S7 → S8 3600+. |

La semilla 9999 ya tenía en C1000 una distancia de 0.209940 entre Bosque y Llanura con una sola especie. En C5000 esa distancia fue 0.705506 y había tres especies. Esto describe coincidencia temporal. No aísla un efecto causal de la geografía. En 98765 se observan ocho IDs históricos y sólo dos activos al cierre, por lo que contar únicamente el último censo oculta reemplazos.

La primera confirmación ocurrió después de C1000 en todas las corridas. El horizonte de fase 8.0 explica por qué no se observó aún ninguna confirmación allí. No puede inferirse que los umbrales sean óptimos, que la migración sea la causa de la demora ni que toda semilla acabará diversificándose. Para discriminar mecanismos habrá que medir éxito reproductivo de migrantes y duración de cada grupo candidato con controles pareados, en otra fase.

[CSV por censo, configuración, pérdidas y genealogías](../../experiments/phase-8.1.0/README.md) · [Reglas de reconocimiento](SPECIATION_ANALYSIS.md)
