# Mundos por proceso

Semillas 42 a 42+K−1, alternando normal y rápido, 200 fundadores y 30 ciclos por mundo. Un proceso por estrategia y K, con calentamiento normal previo. Creación incluida. Se detiene el cronómetro para estimar memoria administrada con GC forzado. En secuencial se conserva un motor al medir, en intercalado los K. Una observación por combinación.

| K | Secuencial s | Intercalado s | s/mundo intercalado | MB adicionales intercalados |
|---:|---:|---:|---:|---:|
|1|0,31|0,33|0,330|0,35|
|2|0,47|0,48|0,240|0,72|
|4|0,64|0,91|0,228|1,45|
|8|1,57|1,21|0,151|2,89|
|16|1,98|2,06|0,129|5,77|

![Mundos](../../experiments/phase-8.1.6/summaries/worlds.svg)

[Inicialización y mediciones originales](../../experiments/phase-8.1.6/isolation/runs.jsonl). En 16 mundos la creación costó 0,031 y 0,048 s, respectivamente. El incremento observado fue aproximadamente 0,36 MB por motor simultáneo al cierre. El JIT compartido, la mezcla de modos y una sola muestra impiden inferir aceleración.

Fuera del cronómetro se comparó cada paso con ejecuciones aisladas incluyendo huella, entorno, resultados comunes, censo e historia. Se recreó la primera instancia en C15, las otras terminaron antes y rechazaron Step posteriores. Con K=16 fueron 495 comparaciones correctas por proceso. No se detectó contaminación. Antes de paralelizar se necesitan catálogos inmutables (#19), reloj coordinado (#20), control de contextos, salidas independientes, presupuestos de memoria y pruebas concurrentes con oráculo secuencial. El intercalado no demuestra seguridad entre hilos.
