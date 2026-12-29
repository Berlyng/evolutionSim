# Regresión de estado · 8.1.3

Base independiente 1e2c005e81d05ad6651f968f7b5e9d3c50896b07. Se compiló antes de modificar el motor. Para la campaña se reutilizaron las trazas completas del #17. Una inspección de metadatos comparó las 5490 firmas y los 5488 cuerpos de métodos con IL de EvolutionSim entre el binario de esas trazas y la compilación limpia de la base. Coincidieron. El control Default se volvió a ejecutar en las dos compilaciones.

El código de producción evaluado corresponde a 6fce44d y la migración WPF a 94cfde8. Las pruebas se añadieron en b6f215b. Compilación Release de la solución Windows, incluido WPF, y del observador sin errores ni advertencias. No se automatizó una sesión gráfica. Los 70 casos de la propuesta inicial se conservaron, el suplemento agregó cinco y la encapsulación agregó diez. Resultado final de 80/80 fuera de Long y 5/5 largas. Se compararon los 25 puntos de C0, C10, C100, C500 y C1000 con los JSON intactos mediante Reference.Config.

## Campaña

Default con límite 5000 y semilla indicada. Ambos modos se comparan desde C0 con sus respectivas referencias hasta el corte. verify-modes coteja los estados entre modos y reproduce la cadena histórica de 8.1.0 cada 25 ciclos. Los pasos posteriores al corte se ejecutaron sólo en rápido y se verificó el recuento final.

| Semilla | Estados pareados | C1000 individuos / especies | C5000 individuos / especies | Ciclos normales con diferencias de DTO | Valores distintos |
|---|---:|---:|---:|---:|---:|
| 42 | 1001 | 4467 / 1 | 7142 / 2 | 40 | 450 |
| 123 | 1001 | 2082 / 1 | 9447 / 2 | 40 | 475 |
| 2026 | 1001 | 1587 / 1 | 6965 / 2 | 40 | 447 |
| 9999 | 1001 | 12120 / 1 | 9862 / 3 | 40 | 480 |
| 123456 | 1001 | 8128 / 1 | 7337 / 2 | 40 | 467 |
| 98765 | 1601 | 2625 / 1 | 3933 / 2 | 58 | 686 |

Coincidieron 6606 pares biológicos, 13 212 registros de texto, los 12 archivos CSV estadísticos de prueba y todos los resultados rápidos. Los 3005 valores normales divergentes en 258 ciclos se limitan a #12. El control adicional Default 98765 con límite 1600 dio 1971 individuos, 369/917/685, dos especies y coincidencia del CSV y del texto. En este control se observaron otros 692 valores en 58 ciclos. Los tres campos afectados son Average y StandardDeviation de las dimensiones por especie y MeanAssignedGeneticDistance de la asignación. La primera diferencia de 42 en C25 fue 1.0576323901771794 frente a 1.0576323901771791 en la media de la primera dimensión de la primera especie. No se aplicó tolerancia. No se detectó una primera divergencia biológica ni de presentación.

## Reproducción

Usar compilaciones independientes de develop en la base indicada y de esta rama. Seguir el [protocolo de proyecciones](PROJECTION_EQUIVALENCE.md) con esas revisiones. El comparador exacto devuelve código distinto de cero para los campos de #12. Inspeccionar todas las rutas del informe. Los CSV se muestrean según el protocolo anterior. Las rutas conservan sus diferencias de diagnóstico y de cierre, incluida #7.

```powershell
dotnet build EvolutionSim.slnx -c Release
dotnet test EvolutionSim.Tests -c Release --no-build --filter 'Category!=Long'
dotnet test EvolutionSim.Tests -c Release --no-build --filter 'Category=Long'
dotnet build tests/Observe -c Release
dotnet tests/Observe/bin/Release/net10.0/Observe.dll project default.jsonl 98765 normal 1600 1600
```

Véanse [identidad](REFERENCE_IDENTITY.md), [aislamiento](SIMULATION_ISOLATION_TESTS.md) y [rendimiento](../Performance/PHASE_8_1_3_PERFORMANCE.md).
