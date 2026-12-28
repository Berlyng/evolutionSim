# EvolutionSim · Project Genesis 8.0

Simulación individual en .NET 10 con genoma heredable, clima, recursos, migración y detección de especies. Este corte añade pruebas, referencias y auditoría. [Informe de fase](docs/Audits/PHASE_8_0_AUDIT.md) · [Arquitectura](docs/Architecture/CURRENT_ARCHITECTURE.md) · [Modelo](docs/Science/CURRENT_EVOLUTION_MODEL.md) · [Hoja de ruta](docs/Genesis/ROADMAP.md)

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
dotnet test EvolutionSim.Tests -c Release --filter "Category!=Long&Category!=Regression"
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
