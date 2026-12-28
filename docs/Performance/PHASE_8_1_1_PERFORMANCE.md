# Rendimiento y memoria de 8.1.1

Windows x64, .NET 10, Release, misma máquina y configuración Default con semilla 42, modo y límite indicados. Un proceso por observación, sin otras campañas simultáneas. Observe.Profile calienta 30 pasos, solicita GC y mide desde la creación del motor hasta terminar el ciclo final. Ejemplo reproducible con ambos ensamblados de control y candidato.

```powershell
dotnet build tests/Observe -c Release
foreach ($n in 100,1000) {
    foreach ($m in 'normal','fast') {
        dotnet tests/Observe/bin/Release/net10.0/Observe.dll profile $m $n
    }
}
```

## Medianas por revisión

Megabytes decimales. Asignación acumulada por GC.GetTotalAllocatedBytes. Pico residente de toda la vida del proceso. GC presenta medianas por generación, por lo que puede incluir medios puntos. Ciclos por segundo calculados con la mediana del tiempo.

| Escenario | Revisión | n | s | ciclos/s | MB asignados | Pico MB | GC 0/1/2 |
|---|---|---:|---:|---:|---:|---:|---|
| normal C100 | Base | 6 | 3.727 | 26.83 | 919.18 | 74.84 | 148/27/8 |
| normal C100 | Rama | 6 | 3.805 | 26.28 | 917.60 | 79.55 | 148/26.5/8 |
| rápido C100 | Base | 6 | 1.867 | 53.58 | 337.13 | 67.19 | 54/6/1 |
| rápido C100 | Rama | 6 | 1.931 | 51.78 | 333.51 | 67.09 | 54/7/1.5 |
| normal C1000 | Base | 6 | 78.507 | 12.74 | 17439.86 | 82.15 | 2746/590/184.5 |
| normal C1000 | Rama | 6 | 81.861 | 12.22 | 17440.64 | 81.21 | 2745.5/601.5/184 |
| rápido C1000 | Base | 4 | 20.520 | 48.73 | 5915.64 | 82.07 | 962/242.5/36.5 |
| rápido C1000 | Rama | 4 | 20.675 | 48.37 | 5918.11 | 85.18 | 962.5/242.5/37 |

## Investigación del umbral del 5 %

Dos repeticiones iniciales agrupadas por revisión. Después se alternó el orden de las versiones cuatro veces para C100 y se invirtió la secuencia en C1000. Para C1000 normal se añadieron dos muestras por versión con el mismo código ampliado de Observe en orden base, rama, rama, base. Se conservan todas las mediciones.

| Escenario | Primeras dos | Adicionales | Total |
|---|---:|---:|---:|
| normal C100 | 4.09 % | 2.09 % | 2.09 % |
| rápido C100 | 8.25 % | 0.56 % | 3.46 % |
| normal C1000 | 4.75 % | 2.97 % | 4.27 % |
| rápido C1000 | 6.71 % | -9.22 % | 0.76 % |

Tras cuatro observaciones por lado C1000 normal marcaba +7,36 %. En la última pareja de series la mediana fue 79,179 s en la base y 76,167 s en la rama. La dirección del efecto cambia. La mediana conjunta no supera el umbral, pero la variación impide atribuir el coste al traslado o afirmar que haya una mejora. Las cifras iniciales y finales de rápido también cambian de signo al alternar. La asignación de C1000 normal aumentó aproximadamente 0,78 MB entre medianas sobre más de 17 GB acumulados.

| Escenario | Revisión | Segundos por proceso en orden de ejecución de cada versión |
|---|---|---|
| normal C100 | Base | 3.624 · 3.957 · 3.714 · 3.740 · 3.320 · 4.162 |
| normal C100 | Rama | 4.111 · 3.780 · 3.814 · 3.643 · 4.171 · 3.797 |
| rápido C100 | Base | 1.780 · 1.788 · 1.837 · 1.896 · 1.982 · 1.970 |
| rápido C100 | Rama | 1.924 · 1.938 · 1.922 · 1.812 · 2.084 · 1.965 |
| normal C1000 | Base | 78.011 · 78.289 · 78.837 · 78.724 · 80.255 · 78.103 |
| normal C1000 | Rama | 82.739 · 80.983 · 87.007 · 85.832 · 75.918 · 76.415 |
| rápido C1000 | Base | 19.655 · 20.033 · 23.220 · 21.007 |
| rápido C1000 | Rama | 21.153 · 21.196 · 20.196 · 19.952 |

## Aislamiento de la proyección

En una sonda externa de Release se cargaron las dos versiones en contextos separados. Se crearon delegados tipados antes de medir, con diagnóstico fijo por tipo y tres regiones para BoomBust. Tras 20 000 llamadas de calentamiento se alternaron cinco tandas de 200 000 invocaciones, conservando el resultado en un campo. GC.GetAllocatedBytesForCurrentThread mostró los mismos bytes por llamada en ambas versiones.

| Metabólica | Térmica | Tamaño | Locomoción | Alimentación | BoomBust |
|---:|---:|---:|---:|---:|---:|
| 80 | 96 | 120 | 112 | 120 | 488 |

El incremento directo observado fue cero bytes. La latencia de BoomBust dio 174 frente a 275 ns en la primera sonda y 105 frente a 100 ns al invertir la carga. Incluso 101 ns adicionales una vez por paso serían unos 0,1 ms en 1000 ciclos. No explican por sí solos la dispersión de segundos de la simulación. Las mediciones no aíslan frecuencia de CPU, compilación escalonada ni actividad del sistema operativo.

## Tamaño y complejidad

Roslyn contó 4551 y 4222 líneas físicas, y 14 y 8 declaraciones de método. Se estimó complejidad sumando una unidad por método más if, condicional ternario, bucles for y foreach, while, do, catch, AND y OR de cortocircuito, case y brazos de switch, incluidas expresiones de lambdas anidadas. La suma del motor pasa de 126 a 120. Step sigue en 98. Los seis métodos trasladados tienen complejidad individual 1. No se redujo la complejidad combinada de las tres clases.
