# EvolutionSim · Project Genesis 8.1.7-A

Simulación individual en .NET 10 con genoma heredable, clima, recursos, migración y detección de especies. La [fase 8.1.1](docs/Audits/PHASE_8_1_1_REPORT.md) separa seis proyecciones puras. Véanse [arquitectura](docs/Architecture/STATISTICS_PROJECTIONS.md) y [equivalencia](docs/Testing/PROJECTION_EQUIVALENCE.md). [Informe 8.0](docs/Audits/PHASE_8_0_AUDIT.md) · [Arquitectura](docs/Architecture/CURRENT_ARCHITECTURE.md) · [Modelo](docs/Science/CURRENT_EVOLUTION_MODEL.md) · [Hoja de ruta](docs/Genesis/ROADMAP.md)

La [fase 8.1.2](docs/Audits/PHASE_8_1_2_REPORT.md) separa la presentación de consola y comprueba las transcripciones por ciclo y cultura.

La [fase 8.1.3](docs/Audits/PHASE_8_1_3_REPORT.md) centraliza los cambios de listas y añade una [vista viva de consulta](docs/Architecture/STATE_ENCAPSULATION.md). El acceso heredado sigue siendo mutable.

La [fase 8.1.4](docs/Audits/PHASE_8_1_4_REPORT.md) comparte cinco operaciones biológicas y conserva las observaciones de cada modo. Consulta los [recorridos](docs/Architecture/BIOLOGICAL_EXECUTION_PATHS.md) y la [comparación de trayectorias](docs/Testing/BIOLOGICAL_EQUIVALENCE.md).

La [fase 8.1.5](docs/Audits/PHASE_8_1_5_REPORT.md) organiza el paso de simulación en [etapas explícitas](docs/Architecture/STEP_STAGES.md) desde el clima hasta el censo.

La [validación 8.1.6](docs/Audits/PHASE_8_1_6_REPORT.md) incluye [instrucciones para compilar, probar, medir y regenerar gráficos](experiments/phase-8.1.6/README.md). Las campañas de rendimiento se ejecutan a petición.

El [bloque 8.1.7-A](docs/Audits/PHASE_8_1_7_A_REPORT.md) protege el [reloj](docs/Architecture/TEMPORAL_AUTHORITY.md) y el [catálogo genético](docs/Architecture/GENETIC_CATALOG_IMMUTABILITY.md). Para distinguir una [muestra vacía](docs/Science/EMPTY_POPULATION_STATISTICS.md) de un promedio observado de cero, consultar Population.

## Caracterización 8.1.0

[Informe](docs/Audits/PHASE_8_1_0_REPORT.md) · [Orden real de Step](docs/Architecture/SIMULATION_STEP_FLOW.md) · [Especiación](docs/Science/SPECIATION_ANALYSIS.md) · [Resultados por semilla](docs/Science/BIODIVERSITY_ANALYSIS.md) · [Plan de extracción](docs/Architecture/REFACTORING_PLAN_8_1.md)

Desde la raíz en PowerShell, los siguientes comandos ejecutan las pruebas nuevas, comparan los modos, reproducen la diferencia de rachas de #7 y contrastan dos semillas distintas.

```powershell
dotnet test EvolutionSim.Tests -c Release --filter "Category=Characterization|Category=Integration|Category=Experiment"
dotnet build tests/Observe -c Release
$app = 'tests/Observe/bin/Release/net10.0/Observe.dll'
dotnet $app ./scratch-modes 42 100 100 25 fast 42
dotnet $app ./scratch-streak 42 2 2 1 fast 42
dotnet $app ./scratch-diff 42 10 10 1 normal 123
Get-Content ./scratch-diff/equivalence/42.json
./experiments/phase-8.1.0/Verify.ps1
foreach ($seed in 42,123,2026,9999,123456,98765) {
    $until = if ($seed -eq 98765) {1600} else {1000}
    dotnet $app ./replay-810 $seed 5000 $until 25 fast $seed
}
Import-Csv ./replay-810/biodiversity/98765.csv | Where-Object cycle -eq 1600
```

El último bucle puede tardar varios minutos. Cada directorio de salida se reutiliza por semilla. Consultar [trazas entre versiones](docs/Testing/TRAJECTORY_COMPARISON.md), [metodología](experiments/phase-8.1.0/README.md) y [perfil](docs/Performance/PRE_REFACTORING_PROFILE.md).

## Compilar y ejecutar

Desde la raíz en PowerShell, con SDK .NET 10 y Windows para la solución WPF completa.

```powershell
dotnet restore EvolutionSim.slnx
dotnet build EvolutionSim.slnx -c Release --no-restore
dotnet run -c Release --no-build --project EvolutionSim
dotnet run -c Release --no-build --project EvolutionSim.Desktop
```

El ejecutable de consola se puede compilar por separado con `dotnet build EvolutionSim -c Release`. La corrida por defecto usa semilla 98765, población de 1000 y hasta 1600 ciclos. En Desktop están conectados los controles y parte del panel principal. Las vistas secundarias aún requieren datos.

## Campañas existentes

Elegir un argumento por corrida. Las campañas usan nombres CSV fijos. Este ejemplo ejecuta la metabólica en un directorio temporal nuevo para proteger los resultados históricos.

```powershell
$exe = (Resolve-Path EvolutionSim/bin/Release/net10.0/EvolutionSim.dll).Path
$dir = New-Item -ItemType Directory -Path (Join-Path ([IO.Path]::GetTempPath()) ([IO.Path]::GetRandomFileName()))
Push-Location $dir
try { dotnet $exe --metabolic-experiment } finally { Pop-Location }
$dir.FullName
```

| Argumento | Canal |
|---|---|
| --metabolic-experiment | Eficiencia metabólica |
| --thermal-experiment | Regulación térmica |
| --body-size-experiment | Tamaño corporal |
| --locomotion-experiment | Locomoción |
| --feeding-experiment | Especialización alimentaria |

Se conservan los TXT y CSV históricos. [Perfil de fase 7](ESTADO_FENOTIPICO_FASE_7.txt) y [morfología pasiva](README_FASE_8_1.txt) usan la nomenclatura previa a Genesis.

## Comprobación y comparación

```powershell
dotnet test EvolutionSim.Tests -c Release --filter "Category!=Long&Category!=Regression&Category!=Experiment&Category!=Integration&Category!=Characterization"
dotnet test EvolutionSim.Tests -c Release --filter Category=Regression
dotnet test EvolutionSim.Tests -c Release --filter Category=Long
dotnet run -c Release --project tests/Audit -- bench
dotnet run -c Release --project tests/Audit -- long
```

Sin filtro se ejecutan todas las pruebas. La regresión corta compara C0 y C10. La larga compara también C100, C500 y C1000, o el final real. Sólo para sustituir referencias de forma intencional en una revisión limpia ejecutar `dotnet run -c Release --project tests/Audit -- update (git rev-parse HEAD)` y revisar `git diff -- tests/Baselines`.

La consola muestra nacimientos y muertes del paso. Los JSON acumulan ambos desde C0. La población cuenta individuos vivos al cierre. Las especies pertenecen al último censo y no necesariamente al ciclo mostrado. El tiempo es abstracto y la energía usa unidades internas.

- [Lectura de los JSON y actualización](docs/Testing/REGRESSION_BASELINE.md)
- [Determinismo](docs/Testing/DETERMINISM_REPORT.md)
- [Rendimiento y GC](docs/Performance/PERFORMANCE_BASELINE.md)
- [Deuda técnica](docs/Architecture/TECHNICAL_DEBT.md)
- [Supuestos](docs/Science/SCIENTIFIC_ASSUMPTIONS.md) y [límites](docs/Science/MODEL_LIMITATIONS.md)

GitHub Actions comprueba los PR hacia develop y main, los push a esas ramas y la ejecución manual. Los ensayos prolongados son opcionales en el disparador manual. El flujo debe estar en la rama predeterminada para lanzarlo desde la interfaz de Actions.
