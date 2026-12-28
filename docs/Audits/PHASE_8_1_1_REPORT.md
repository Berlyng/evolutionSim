# Genesis 8.1.1 · Estadísticas y telemetría

Base de comparación `7d52b8b`, integración de #10 en develop. Alcance de #11.

## Límites del cambio

| Componente interno | Momento de lectura y responsabilidad |
| --- | --- |
| DiagnosticMapper | Convierte estadísticas ya calculadas en registros de salida. Conserva los campos y el orden original de cada colección. |
| ReproductionTelemetry | Registra migraciones y captura candidatos antes de reproducir. Lee recién nacidos y padres antes de incorporarlos a la población. Reutiliza el calculador de inmigrantes del motor. |
| DemographicTelemetry | Cuenta las bajas antes del filtrado y actualiza BoomBust después, con el balance vegetal del ciclo. Cada motor tiene su propio seguimiento. |
| StepTelemetry | Tras el censo proyecta regiones, especies, historia, filogenia, diagnósticos y rutas. Devuelve también las estadísticas que la consola necesita. BuildFast conserva la proyección mínima. |

SimulationEngine conserva las decisiones biológicas, los ámbitos de expresión, el registro del censo y la salida de consola. Las dos rutas siguen separadas. La ruta rápida omite las actualizaciones intermedias de BoomBust y conserva el comportamiento terminal documentado en #7. El historial sigue perteneciendo al motor.

## Verificación reproducible

Ejecutar en Windows con .NET 10 desde la raíz.

```powershell
dotnet build EvolutionSim.slnx -c Release
dotnet test EvolutionSim.Tests -c Release --no-build --filter 'Category!=Long'
dotnet test EvolutionSim.Tests -c Release --no-build --filter 'Category=Long'
dotnet build tests/Observe -c Release
$app = 'tests/Observe/bin/Release/net10.0/Observe.dll'
foreach ($mode in 'normal','fast') {
    dotnet $app trace "short-$mode.jsonl" 42 100 $mode all
    dotnet $app trace "full-$mode.jsonl" 98765 1600 $mode all
}
```

Comparar por ciclo y modo con la misma herramienta sobre el motor base. Puede usarse el commit dfbb017 como control. Contiene el motor original y permite representar infinitos en la traza cuando hay consumo sin rebrote. El cambio de serialización se limita a Observe. Mantener las referencias de tests/Baselines en modo de lectura.

Las pruebas añadidas intercalan motores independientes y verifican que las instantáneas regionales conservan el orden, la pertenencia de parches y los recuentos anteriores. Los resultados de ejecución se documentan en el PR.

## Diferencias conocidas del control

Dos corridas del motor original con semilla 98765 en modo normal hasta C1600 produjeron texto idéntico y diferencias en tres campos de MorphologyDivergence. Variaron Average y StandardDeviation de las dimensiones por especie y MeanAssignedGeneticDistance de la asignación. La diferencia absoluta máxima observada entre esos controles fue 9,103828801926284 × 10⁻¹⁵. La incidencia #12 documenta el desempate por identificador aleatorio. Esta magnitud describe los controles, no establece una tolerancia. Revisar cualquier diferencia de resultado por campo y conservar las huellas exactas.
