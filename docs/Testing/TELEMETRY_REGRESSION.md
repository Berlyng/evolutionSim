# Regresión de telemetría

Antes de mover código se ejecutaron las 54 pruebas originales sobre develop. Las diez nuevas se ejecutaron también con los métodos privados originales. Las pruebas usan reflexión en el ensamblado para encontrar exactamente una implementación por nombre, tanto antes como después de la extracción. Esto evita ampliar la API de producción.

| Casos añadidos | Qué protegen |
|---|---|
| 5 cohortes | Cada propiedad por nombre, igualdad binaria, valores extremos y no finitos, referencia de nombre, entrada sin mutación, repetición y recuentos vacíos. |
| 3 colecciones demográficas | Cero, una y tres regiones en orden descendente, rachas, escasez, recuperación y materialización independiente. |
| 2 extinciones | Población vacía, regiones sin vivos, ausencia de proyección rápida intermedia y fin de pasos. |

Después de cada extracción se compiló en Release y se ejecutó la suite salvo Long. Cada una de las seis rondas aprobó 59 casos. Las dos trazas de semilla 42, límite 10, coincidieron desde C0 hasta C10 con el motor base en resultados, estados, salida y CSV. Este corte incluye el cierre completo de la ruta rápida.

```powershell
dotnet restore EvolutionSim.slnx
dotnet build EvolutionSim.slnx -c Release --no-restore
dotnet test EvolutionSim.Tests -c Release --no-build --filter 'Category!=Long'
dotnet test EvolutionSim.Tests -c Release --no-build --filter 'Category=Long'
```

Las cinco pruebas largas usan Reference.Config y cotejan C0, C10, C100, C500 y C1000 de cada JSON oficial. La campaña de [equivalencia](PROJECTION_EQUIVALENCE.md) usa Default con semilla y límite de 5000. El control histórico independiente usa Default con límite original 1600. No se actualizan archivos de referencia. La ausencia de cambios en el consumo aleatorio se comprueba por inspección de llamadas y por las trayectorias completas, sin interceptar el RNG.

Se mantienen las caracterizaciones de #2, #3, #4, #7, #8 y #9. La variación de último decimal de #12 requiere inspección separada aunque la comparación de estados biológicos pase.
