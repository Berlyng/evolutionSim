# Regresión incremental

Se añadieron 17 casos antes de cambiar el motor. Cada extracción se compiló en Release y pasó 97 casos sin la categoría larga, incluidos los específicos. Para semilla 42 y límite 24 los dos recorridos de 25 estados coinciden exactamente con la referencia. Con límite 100 se compararon 101 estados de cada modo con su propio original. Todas las comparaciones mantuvieron el CSV. Las dos últimas columnas cuentan valores distintos de morfología #12, sin tolerancias.

| Revisión | Líneas | Métodos | Complejidad total | Step | Normal | Rápido |
|---|---:|---:|---:|---:|---:|---:|
| 7c87e4f | 3506 | 7 | 88 | 68 | — | — |
| 3b85bb8 | 3471 | 8 | 87 | 66 | 44 | 13 |
| d8d0004 | 3448 | 9 | 88 | 66 | 41 | 12 |
| f43ac98 | 3439 | 10 | 87 | 64 | 43 | 12 |
| a40e6a0 | 3440 | 11 | 88 | 64 | 45 | 11 |
| 31f0e76 | 3448 | 12 | 89 | 64 | 43 | 12 |

Control D con procesos independientes y límite 100. Original contra original dio 42 y 12 valores distintos. Nueva contra nueva dio 41 y 10. El primer censo observable en normal es C25 y en rápido C100. Por ejemplo, la repetición normal en C25 dio 1.0576323901771805 y 1.05763239017718 en SpeciesGroups[0].Dimensions[0].Average. La variabilidad ya aparece sin cambiar el binario. Se conservan las diferencias individuales con semilla, modo, ciclo, ruta y ambos valores. No se deduce de ello la causa numérica exacta.

MixedModeTests intercala normal 42 con rápido 42 o 123 hasta C51 y contrasta cada trayectoria aislada. Comprueba censo cada 25, campos ausentes, silencio, cierre completo y Step posterior. Las pruebas de 8.1.3 mantienen cobertura de reinicio, terminación y extinción independientes. Intercalar secuencialmente no demuestra seguridad concurrente.

Reproducir con dotnet test EvolutionSim.Tests -c Release. Véanse las pruebas de [población](POPULATION_TRANSITIONS.md), [carroña](CARCASS_REGISTRATION.md) y la [campaña](BIOLOGICAL_EQUIVALENCE.md).
