# Equivalencia biológica y observacional

Base independiente de develop en 7c87e4f1ecb21b4fc26fc931073a911ae272db23. El ejecutable Release anterior se conservó separado. Para las doce trazas largas se reutilizaron las de 8.1.3 después de contrastar el ensamblado de producción con el de referencia (5507 firmas y 5505 cuerpos IL coincidentes). Se repitieron desde la referencia los ensayos cortos, las pruebas oficiales y el control independiente. El candidato se midió en 31f0e76. Los cambios posteriores son documentales.

| Semilla | Último estado comparado | Población / especies C1000 | C5000 rápido | Valores #12 en A |
|---|---:|---|---|---:|
| 42 | 1000 | 4467 / 1 | 7142 / 2 | 445 |
| 123 | 1000 | 2082 / 1 | 9447 / 2 | 480 |
| 2026 | 1000 | 1587 / 1 | 6965 / 2 | 443 |
| 9999 | 1000 | 12120 / 1 | 9862 / 3 | 483 |
| 123456 | 1000 | 8128 / 1 | 7337 / 2 | 480 |
| 98765 | 1600 | 2625 / 1 | 3933 / 2 | 692 |

Se mantuvo el límite 5000 en ambas rutas. Se incluye C0 y se observan 5 × 1001 + 1601 estados por modo. Las extensiones tras el corte verifican los totales terminales indicados. El control normal separado con límite 1600 terminó con 1971, Valle 369, Bosque 917, Llanura 685 y dos especies. En ese control hubo 685 diferencias #12 y CSV idéntico.

| Comparación | Evidencia |
|---|---|
| A normal original frente a normal nueva | 6606 registros, 3023 diferencias numéricas en los tres campos de #12. Ninguna otra diferencia. |
| B rápida original frente a rápida nueva | 6606 registros sin diferencias. Cierre y omisiones comprobados además con límites cortos. |
| C normal nueva frente a rápida nueva | 6606 coincidencias exactas de semilla, límite, índice, Population, Environment, Common, Census, History y CanStep, más las cadenas históricas por intervalo. Se excluyen del contrato común las proyecciones específicas de modo, comparadas completas en A y B. |
| D repeticiones por versión | [Controles independientes y resultados de cada extracción](EXECUTION_MODE_REGRESSION.md). |

Se compararon las huellas canónicas de organismos y parentesco, genomas y fenotipos, el entorno por parche, clima y recursos, contadores comunes, especies, candidatos e historia según el comparador existente. No hubo divergencia en los 13212 registros Text ni en los 12 CSV estadísticos comparados byte por byte. El único conjunto variable empieza en C25 normal y afecta a MorphologyDivergence, en Average y StandardDeviation de dimensiones de grupos y MeanAssignedGeneticDistance de SpeciesAssignment. Se registró cada valor distinto sin redondear ni relajar el comparador. La equivalencia se limita a los campos observados y a estas trayectorias.

Para reproducir, compilar tests/Observe en Release en dos directorios separados. Para cada fila usar los siguientes argumentos con Observe.dll. Sustituir los nombres entre ángulos y usar rutas distintas por versión y semilla. El control independiente usa project con límite y corte 1600.

```text
project <normal> <semilla> normal 5000 <corte>
project-finish <rapida> <semilla> fast 5000 <corte>
compare-project <anterior> <actual> <registro.diff>
verify-modes <normal> <rapida> experiments/phase-8.1.0/trajectories/<semilla>.csv <corte>
```

Revisar todos los .diff aunque el comparador termine sin error. Las cinco pruebas largas de EvolutionSim.Tests validan por separado los 25 puntos oficiales. Los baselines permanecen intactos.
