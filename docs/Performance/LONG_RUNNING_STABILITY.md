# Estabilidad prolongada

Las [seis series C5000 y C10000 adicional](../../experiments/phase-8.1.6/long/runs.jsonl) y la [extensión independiente C25000](../../experiments/phase-8.1.6/extra/runs.jsonl) finalizaron por límite de ciclos, sin reinicios. Modo rápido, 1000 fundadores, calentamiento 30 y muestra cada 250. Semilla 42 en los dos horizontes mayores. verify.mjs confirmó balances, regiones, valores numéricos registrados y concordancia de los puntos comunes de la semilla 42 hasta C10000. La verificación extensa de identidad y genomas corresponde a las trazas históricas, no a cada paso posterior.

| Fin de tramo de 5000 | ms/paso del tramo | MB residentes medios muestreados | Linajes al cierre | Observaciones acumuladas |
|---|---:|---:|---:|---:|
|5000|22,88|77,48|2|287|
|10000|23,70|75,87|4|693|
|15000|21,59|64,45|11|1133|
|20000|25,02|66,44|13|1692|
|25000|26,36|68,11|19|2317|

C25000 duró 598,325 s, con 150839325 organismos-paso, 4939187 nacimientos, 4937418 muertes, 577829 migraciones y 2769 individuos finales. La población osciló entre 19 y 15881. El paso más largo duró 417 ms. Hubo 30086/6735/1039 GC y 17,29 s de pausas. Pese a asignar 185048 MB acumulados, el máximo residente del proceso fue 105,47 MB. En las muestras el heap varió de 6,64 a 41,88 MB y el LOH llegó a 9,98 MB. No se aprecia crecimiento residente monotónico. Sí crece el historial y los dos últimos tramos tardaron más. La distribución de individuos y la genética variaron también, sin atribución causal.

![Memoria](../../experiments/phase-8.1.6/summaries/memory.svg)

No se detectaron bloqueos ni excepciones en estas series. No se extrapola estabilidad indefinida ni se descartan fugas pequeñas. Con 598 s frente al presupuesto de 600, C50000 requeriría unos 1197 s a tasa constante. Se omitió ese ensayo. Las extinciones anticipadas quedaron registradas por separado en [estrés](../Testing/STRESS_TESTS.md).
