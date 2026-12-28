# Rendimiento Release · semilla 42

Mediciones en Windows 10.0.19045 x64, Core i5-10505 a 3.20 GHz, 12 procesadores lógicos visibles, .NET 10.0.16 y SDK 10.0.405. Referencia 978bf63. [18 muestras](measurements.csv). Cada columna muestra su propia mediana de tres observaciones.

| Modo | Ciclos | s | ciclos/s | individuos-paso/s | MB asignados | MB heap final | MB residentes finales | GC 0/1/2 | µs por Capture |
|---|---:|---:|---:|---:|---:|---:|---:|---|---:|
| Normal silencioso | 100 | 2.6428 | 37.84 | 116648 | 917.54 | 7.33 | 55.88 | 148/27/10 | 2908.65 |
| Consola redirigida | 100 | 2.6475 | 37.77 | 116439 | 917.56 | 8.45 | 56.82 | 148/27/9 | 2731.10 |
| Rápido | 100 | 0.9627 | 103.87 | 320215 | 337.87 | 10.65 | 54.42 | 54/9/1 | 2743.50 |
| Normal silencioso | 1000 | 147.3893 | 6.78 | 40285 | 17444.08 | 17.94 | 68.97 | 2773/617/210 | 3915.53 |
| Rápido | 1000 | 43.9325 | 22.76 | 135153 | 5920.82 | 21.34 | 70.23 | 966/245/41 | 4477.67 |
| Rápido | 10000 | 526.0828 | 19.01 | 118044 | 69037.91 | 13.64 | 59.57 | 11393/2874/577 | 4012.66 |

## Protocolo

Desde la raíz, compilar tests/Audit en Release y ejecutar con bench. Para repetir el escenario largo, ejecutar long tres veces. Cada proceso calienta 30 ciclos por modo, fuerza GC antes de medir y cronometra creación, bucle y vaciado del destino. El numerador de individuos suma la población al inicio de cada paso. Mide carga biológica, no llamadas internas. MB decimales. Asignaciones acumuladas del proceso, heap gestionado sin colectar al final y conjunto residente al final son magnitudes diferentes. No se midió pico de RAM.

Se ejecutaron en orden fijo normal, consola y rápido a 100, normal y rápido a 1000. Las tres corridas largas rápidas se lanzaron en procesos simultáneos, numerados de 1 a 3 al consolidar los CSV. También coincidieron otras validaciones. El tiempo normal de 1000 varió de 93.73 a 201.68 s. Usar estas cifras como referencia de orden de magnitud, sin fijar umbrales de CI. Repetir en máquina aislada para atribuir un cambio pequeño.

## Lectura

- La lista partió de 1000. Máximos observados al cierre de paso de población y capacidad de lista coinciden en 5396, 14881 y 15881 respectivamente. Últimas poblaciones 5320, 4467 y 6247. Máximo de especies detectadas 1, 1 y 3. Los datos no miden retención de todos los diccionarios privados.
- A 1000 la razón de medianas de tiempo es aproximadamente 3.35 y las asignaciones bajan cerca del 66 % en rápido. La diferencia abarca diagnóstico, construcción de DTO y texto. El último paso rápido sigue siendo completo. No se midió normal a 10000.
- La consola escribe mediante ConsoleSimulationOutput a StreamWriter sobre Stream.Null. La diferencia de medianas a 100 es 4.7 ms, menor que la dispersión. No incluye dibujar una terminal. Ambos caminos normales formatean texto.
- Capture se cronometra por separado sobre el estado final, media de 100 invocaciones por muestra con flujos a cero. Es el colector independiente, no el conjunto de diagnósticos de Step.
- Principales candidatos para perfilado posterior son ordenaciones por parche O(Σ nᵢ log nᵢ), búsquedas de conexiones O(E) por consulta, filtrado repetido O(P·N), subdivisión recursiva del detector y materialización de registros. Las magnitudes de asignación y GC justifican medir por fase antes de optimizar. No se cambió el motor.
