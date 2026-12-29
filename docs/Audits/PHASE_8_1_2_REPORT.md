# Genesis 8.1.2 · Presentación y consola

[Issue #16](https://github.com/Berlyng/evolutionSim/issues/16). Base de develop `edb08ec71341c72d6f33c5525f12dd541823598c`, tras integrar #15 y cerrar #13 sin fusionarlo.

## Alcance

SimulationEngine pasa de 4222 a 3506 líneas. Conserva el orden y las condiciones del ciclo, la captura de estadísticas y las llamadas a los impresores especializados existentes. Delega la presentación antes escrita directamente en el motor a una instancia interna de SimulationPresenter por motor. La clase se divide en tres archivos en EvolutionSim/Output.

| Archivo | Responsabilidad |
|---|---|
| SimulationPresenter.cs | Detector, resumen, divergencia, aislamiento, especies, líneas vacías y extinción. |
| SimulationPresenter.Diagnostics.cs | Rachas demográficas, metabolismo, selección, regulación térmica, tamaño, locomoción, alimentación y morfología. |
| SimulationPresenter.Regions.cs | Regiones vacías y ocupadas, recursos, reproducción, inmigración, rutas y parches. |

La salida utiliza el mismo ISimulationOutput, de forma síncrona y con la cultura del llamador. El resumen consume SimulationStepResult y las lecturas de población y biomasa del momento de emisión. RegionTraits transporta las métricas locales sin recalcularlas. La enumeración de parches se consume en la misma llamada. No hay almacenamiento entre ciclos de los datos de presentación.

Se mantiene la detección antes del resumen, la periodicidad de diez pasos con sus condiciones internas de 50, 100 y censo, y la diferencia entre los pasos rápidos intermedios y el cierre. No cambian el controlador, WPF, las fórmulas, los generadores, el historial, los exportadores, los contratos públicos ni los baselines.

## Verificación

Se generaron cuatro huellas antes de extraer el formato a partir de las listas de líneas de cada ciclo, incluidos silencios y líneas vacías. Se usó SHA-256 sobre la serialización JSON UTF-8 de las listas, con semilla 42 y 100 fundadores hasta C100. Se probaron cultura invariante, es-ES, modo rápido y un intervalo de detección de siete pasos. Dos casos adicionales comprueban el texto de extinción y el silencio rápido. Las seis pruebas pasaron en la base y tras la extracción.

Compilación Release sin errores ni advertencias. Pasaron 65 casos fuera de Long y cinco largos, incluidos los 25 puntos originales.

Se reutilizaron las trazas de la versión de producción de #15, con árbol idéntico al de la fusión. Se ejecutó el protocolo de [equivalencia](../Testing/PROJECTION_EQUIVALENCE.md) con project en ambos modos, límite configurado 5000, observación hasta C1000 para 42, 123, 2026, 9999 y 123456 y hasta C1600 para 98765. Se comparó cada modo con su propia referencia, incluido C0. No se prolongó esta campaña hasta C5000.

- 6606 pares de estados biológicos iguales y cadenas históricas verificadas. El control 98765 da 1971 individuos y dos especies en C1600.
- 13 212 registros de salida de texto iguales y 12 CSV estadísticos de prueba idénticos byte a byte.
- En rápido todos los resultados comparados coinciden. En normal el comparador exacto informa 2991 valores diferentes en 258 ciclos, exclusivamente en los tres campos de MorphologyDivergence de [#12](https://github.com/Berlyng/evolutionSim/issues/12). Son medias y desviaciones por dimensión y distancia genética media asignada. Se conservaron el cálculo y el redondeo originales. La comparación del texto no usa tolerancias.

```powershell
dotnet build EvolutionSim.slnx -c Release
dotnet test EvolutionSim.Tests -c Release --no-build --filter 'Category!=Long'
dotnet test EvolutionSim.Tests -c Release --no-build --filter 'Category=Long'
dotnet build tests/Observe -c Release
```

La fase se detiene en la separación de presentación. Quedan fuera la encapsulación del estado y la unificación de las rutas biológicas.
