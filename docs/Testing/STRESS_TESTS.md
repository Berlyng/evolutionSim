# Pruebas de estrés

Se avanzó por ocho tamaños en procesos distintos, sin ampliar recursos ni alterar reglas. Presupuesto de 60 s por ejecución y 1200 MB, sin paralelismo. Run-Series detiene la escalada tras 35 s o 600 MB en el ensayo anterior. El mayor pico de la serie hasta 100 fue 117,96 MB. Ningún ensayo agotó el presupuesto. El caso de 50000 terminó en extinción y no se reinició. [Resultados por carga](../Performance/SCALABILITY_ANALYSIS.md). La extinción por sí sola no demuestra un defecto. Se conserva el contrato de finalización anticipada de la ruta rápida.
