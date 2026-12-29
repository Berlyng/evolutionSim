# Rendimiento de la encapsulación

## Una simulación

Release, Windows x64, .NET 10, perfil de Observe con 1000 fundadores, semilla 42 y límite de 100 o 1000 pasos. Calentamiento de 30 pasos, recolección y proceso nuevo por medición. Secuencia base, rama, rama, base y un escenario a la vez. El cronómetro incluye construcción del motor y pasos. MB decimales de asignación acumulada media y máximo de los picos residentes de proceso. GC es el promedio por generación. Los cocientes se calculan antes del redondeo.

| Ruta y ciclos | Versión | Segundos observados | Media s | ciclos/s | MB asignados | Pico MB | GC 0/1/2 | Δ tiempo |
|---|---|---|---:|---:|---:|---:|---|---:|
| Normal 100 | Antes | 3.710 / 3.152 | 3.431 | 29.144 | 917.803 | 70.885 | 148/26.5/8 | — |
| Normal 100 | Después | 3.593 / 3.432 | 3.512 | 28.472 | 925.354 | 69.505 | 150/27.5/9 | 2.36 % |
| Rápido 100 | Antes | 1.661 / 1.913 | 1.787 | 55.961 | 332.678 | 62.759 | 53/7/1 | — |
| Rápido 100 | Después | 1.771 / 1.712 | 1.742 | 57.416 | 331.723 | 61.395 | 53/6/1 | -2.53 % |
| Normal 1000 | Antes | 74.021 / 78.792 | 76.406 | 13.088 | 17439.098 | 82.473 | 2745.5/605/183.5 | — |
| Normal 1000 | Después | 74.182 / 77.417 | 75.800 | 13.193 | 17445.880 | 82.891 | 2748/588/185 | -0.79 % |
| Rápido 1000 | Antes | 18.692 / 19.397 | 19.044 | 52.509 | 5918.150 | 81.293 | 960.5/244/34.5 | — |
| Rápido 1000 | Después | 19.786 / 19.210 | 19.498 | 51.287 | 5913.589 | 80.790 | 965/244/39 | 2.38 % |

## Dos simulaciones intercaladas

Sonda externa en el mismo entorno. Motores con semillas 42 y 123, alternando un paso por motor, 30 ciclos de calentamiento por mundo y 100 pasos medidos por mundo. Mismo orden de revisiones. La productividad se refiere a los 200 pasos totales.

| Modo y revisión | Tiempos s | pasos/s | MB asignados | Pico MB | GC 0/1/2 | Δ tiempo |
|---|---|---:|---:|---:|---|---:|
| Normal base | 5,852 / 5,847 | 34,19 | 1835,70 | 76,65 | 293,5/41/13 | — |
| Normal rama | 5,786 / 5,880 | 34,29 | 1836,48 | 77,19 | 294/39/13 | −0,28 % |
| Rápido base | 2,796 / 2,813 | 71,31 | 662,96 | 73,18 | 106,5/11,5/3 | — |
| Rápido rama | 2,837 / 2,832 | 70,56 | 661,51 | 71,38 | 106/12/3 | +1,05 % |

Ningún escenario mostró un aumento medio sostenido superior al 5 %. En rápido C1000 la primera pareja pasó de 18,692 a 19,786 s pero al invertir el orden pasó de 19,397 a 19,210 s. Las asignaciones medias de esa ruta descendieron en 4,561 MB. Dos repeticiones por revisión sirven como control local, sin demostrar una mejora general.

## Coste directo

Tres procesos Release, 10 000 estados construidos antes de medir la primera consulta. Tras inicializar los selectores estáticos, AsReadOnly asignó 104 bytes por estado consultado para la vista y dos adaptadores. SimulationState añade una referencia de instancia para la vista opcional. El motor sin consultas de vista no crea los adaptadores.

50 000 operaciones de calentamiento, un millón medido con Stopwatch y GC.GetAllocatedBytesForCurrentThread en cada proceso. Medianas locales, con el coste del bucle incluido.

| Operación | ns por operación | Bytes en el millón |
|---|---:|---:|
| Sumar dos Count directos | 6,574 | 0 |
| Sumar los dos Count a través de AsReadOnly | 22,301 | 0 |
| Reemplazar las dos listas preexistentes por setters | 11,550 | 0 |

El par de reemplazos alternó dos referencias de cada tipo ya creadas. No mide el filtrado de vivos. Se conserva una materialización de supervivientes por paso. La encapsulación añade cero copias completas y cero objetos por ciclo en esas transiciones. Enumerar por interfaz puede empaquetar el enumerador de List, por lo que no se generaliza el resultado de Count a foreach, LINQ ni a WPF.

La medición Roslyn de 8.1.1 arroja 3506 líneas, 7 métodos, complejidad estimada 68 de Step y suma 88 en el motor tanto antes como después. No se movieron bifurcaciones.
