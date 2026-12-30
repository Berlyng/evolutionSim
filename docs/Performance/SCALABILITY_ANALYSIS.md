# Escala de población

En la [extensión a 500 y 1000 ciclos](../../experiments/phase-8.1.6/deep/runs.jsonl) se utilizaron procesos nuevos para los siete tamaños que alcanzaron C100. Todos completaron C500. Con límite 1000, 500 y 2500 fundadores se extinguieron en C645 y C597. Los otros cinco alcanzaron C1000. Con 25000 fundadores se observaron 6807403 organismos-paso, 198 como mínimo, 9119 al cierre y 92,95 MB de pico en 25,18 s. No se extendió el caso de 50000 tras la extinción.

[Serie completa](../../experiments/phase-8.1.6/scale/runs.jsonl) · [Medidas derivadas](../../experiments/phase-8.1.6/summaries/series.csv)

Semilla 42, modo rápido, ambiente original. Una ejecución independiente en frío por N y límite 0, 1, 10, 100. En 0 se construyó con límite 1 sin llamar a Step. El ciclo final incorpora diagnósticos completos. La tabla usa el último intento de cada tamaño, tiempo medio de Step y pico residente del proceso.

| Fundadores | Ciclos | Media efectiva | ms/paso | MB | Población final |
|---:|---:|---:|---:|---:|---:|
|100|100|798|14,58|52,49|3027|
|500|100|2039|19,28|53,40|4049|
|1000|100|3083|23,46|57,90|5320|
|2500|100|4721|28,00|62,17|4661|
|5000|100|5288|29,66|60,06|5163|
|10000|100|5609|32,20|62,57|5065|
|25000|100|6276|31,12|91,33|5230|
|50000|83|7131|35,61|116,20|0|

![Tiempo](../../experiments/phase-8.1.6/summaries/cost.svg)
![Residente](../../experiments/phase-8.1.6/summaries/ram.svg)

Con 50000 organismos la inicialización aislada costó 0,741 s. C1 cerró con 49965 y C10 con 8811. En la corrida con límite 100 la extinción en C83 fue natural. No se mantuvo una carga de 50000. Los fundadores de 5000 a 25000 convergieron a tamaños finales próximos, con resultados de un solo escenario por punto. La relación entre N inicial y coste mezcla JIT, cierre, densidad y mortalidad. No permite inferir un exponente ni una capacidad máxima. Tampoco acredita viabilidad con 100000 o un millón.
