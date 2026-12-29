# Rendimiento de 8.1.4

Observe profile en Release, .NET 10, configuración Default con semilla 42, modo y límite indicados. Por proceso se calientan 30 ciclos, se fuerza GC y se cronometra creación y ejecución de otro motor. Las campañas largas terminaron antes de iniciar las series emparejadas. Orden por escenario base, cambio, cambio, base. Se promedian segundos, asignación acumulada y recuentos de GC por generación. Se informa el máximo residente del proceso, incluido el calentamiento. MB decimales. El rendimiento divide ciclos entre tiempo medio.

Referencia previa al cambio de código, independiente de las repeticiones posteriores sobre el mismo binario de base.

| Escenario | s | MB asignados | Pico MB | GC 0/1/2 |
|---|---:|---:|---:|---|
| Normal 100 | 3.470 | 919.389 | 69.222 | 148/26/8 |
| Rápido 100 | 1.978 | 332.315 | 61.170 | 53/8/1 |
| Normal 1000 | 85.112 | 17441.648 | 79.835 | 2744/585/182 |
| Rápido 1000 | 22.449 | 5918.166 | 80.163 | 966/243/39 |

| Ruta y ciclos | Versión | Segundos observados | Media s | ciclos/s | MB asignados | Pico MB | GC 0/1/2 | Δ tiempo |
|---|---|---|---:|---:|---:|---:|---|---:|
| Normal 100 | Antes | 3.973 / 3.970 | 3.971 | 25.180 | 921.123 | 70.611 | 148/27.5/8 | — |
| Normal 100 | Después | 4.008 / 3.150 | 3.579 | 27.942 | 917.274 | 70.304 | 148/28.5/8 | -9.88 % |
| Rápido 100 | Antes | 1.888 / 1.846 | 1.867 | 53.567 | 337.629 | 60.748 | 54/6/1 | — |
| Rápido 100 | Después | 1.860 / 1.869 | 1.865 | 53.633 | 337.133 | 61.264 | 55/7.5/2 | -0.12 % |
| Normal 1000 | Antes | 81.038 / 80.375 | 80.706 | 12.391 | 17439.993 | 82.313 | 2745.5/600/183.5 | — |
| Normal 1000 | Después | 76.584 / 77.936 | 77.260 | 12.943 | 17440.258 | 82.567 | 2747/600/185 | -4.27 % |
| Rápido 1000 | Antes | 19.335 / 21.742 | 20.538 | 48.690 | 5913.942 | 80.523 | 964.5/244.5/38 | — |
| Rápido 1000 | Después | 19.598 / 18.903 | 19.250 | 51.947 | 5916.467 | 78.103 | 960/246/34.5 | -6.27 % |

En C1000 el cociente de tiempos normal/rápido pasa de 3,93 a 4,01. La asignación cambia +0,265 MB en normal y +2,525 MB en rápido (ambas menos del 0,05 %). En C100 cambia −3,849 y −0,496 MB. No se observó degradación sostenida superior al 5 %. Dos muestras por versión, la dispersión de C100 y la referencia histórica de 8.1.3 (75,800 y 19,498 s con 17445,880 y 5913,589 MB) aconsejan evitar atribuciones causales.

Como aproximación de carga se sumaron poblaciones al inicio de cada ciclo de la trayectoria 42, con 1000 fundadores. Son 308278 y 5937632 organismos-ciclo para 100 y 1000 pasos. Dividir por las medias arroja respectivamente 77624 → 86138, 165135 → 165339, 73571 → 76853, 289101 → 308442 organismos-ciclo/s en el orden de la tabla. No se cuentan visitas individuales de cada subsistema.

Los cinco auxiliares conservan las operaciones subyacentes. Por paso se mantiene una materialización de supervivientes, dos recorridos de bajas y una reproducción. El censo depende del intervalo. No se añadieron enumeraciones, copias, cierres ni objetos por paso en el código extraído. La tupla de retorno es de valor. No se aisló el tiempo exclusivo de cada auxiliar ni de estadísticas. Restar tiempos entre modos incluiría diagnósticos, presentación y otras diferencias. Las extensiones C5000 se usaron como control funcional. Por coste de repetir las series largas, no hay benchmark alternado de C5000 o C10000.
