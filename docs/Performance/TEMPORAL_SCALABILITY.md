# Proyección temporal de carga

Segundos hipotéticos de cómputo a tasa fija para modo rápido. Los tres escenarios usan el coste medio observado por paso en los intervalos de 250 ciclos del seguimiento 42 hasta C10000. Optimista y pesimista usan los extremos de 11,6677 y 33,4240 ms, el representativo usa la duración total sin muestreo de 236,39801 s dividida por 10000. Los extremos miden Step y el central incluye arranque. Son sensibilidades, no intervalos estadísticos ni resultados de ejecutar esos horizontes.

| Ciclos | Optimista s | Representativo s | Pesimista s |
|---:|---:|---:|---:|
|10000|116.7|236.4|334.2|
|100000|1166.8|2364.0|3342.4|
|1000000|11667.7|23639.8|33424.0|
|10000000|116677.3|236398.0|334240.2|
|100000000|1166772.9|2363980.1|3342401.9|
|1000000000|11667728.8|23639801.0|33424019.2|

El intervalo de mayor coste observado no es una cota. Poblaciones, densidad por parche, tamaño genético, fragmentación, censos y acumulación de historia pueden cambiar el régimen o causar extinción. No existe una equivalencia validada entre ciclo y duración física.

Para 8.2 conviene separar el calendario de eventos ambientales del paso individual. Reservar resolución individual a zonas activas, mantener cohortes por hábitat, edad, linaje y distribuciones de rasgos en el resto y definir intercambios de masa, recursos y migrantes. Antes de usar cambios de resolución, calibrar contra mundos individuales en ventanas solapadas y medir error en diversidad, parentesco, conservación y eventos raros. Agregar individuos cambia el modelo y su consumo aleatorio. Hace falta validación científica independiente.
