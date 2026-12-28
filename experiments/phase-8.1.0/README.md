# Campaña observacional Genesis 8.1.0

Motor f0552740a6da8bd52530d1df820e18acbf31b711, misma carpeta EvolutionSim que en 978bf63. .NET 10.0.16 x64, SDK 10.0.405, Windows. Sin recalibración. En la raíz del repositorio, ejecutar en un directorio de salida propio.

```powershell
dotnet build tests/Observe -c Release
$app = 'tests/Observe/bin/Release/net10.0/Observe.dll'
foreach ($seed in 42,123,2026,9999,123456,98765) {
    $until = if ($seed -eq 98765) {1600} else {1000}
    dotnet $app ./replay-810 $seed 5000 $until 25 fast $seed
    if ($LASTEXITCODE) { throw "Error en $seed" }
}
./experiments/phase-8.1.0/Verify.ps1 -Root ./replay-810
```

En la medición se usaron seis procesos independientes simultáneos. El orden entre semillas no es significativo. En cada par se avanza con dos motores independientes desde C0 hasta el corte indicado, después continúa el rápido hasta C5000 sin reiniciar. Los archivos del mismo destino y primera semilla se sustituyen al ejecutar. Verificar los datos publicados sin repetir la campaña con `./experiments/phase-8.1.0/Verify.ps1`.

- **biodiversity** contiene 201 filas por semilla, cada 25 ciclos incluido C0. Poblaciones, especies del último censo, pendientes, linajes acumulados y flujos acumulativos desde C0. Las columnas de tamaño, adaptación cárnica y metabolismo indican cuantiles 10, 50 y 90 por índice inferior sobre N−1. No se infiere la dieta efectivamente consumida a partir de la adaptación.
- **equivalence** registra configuraciones completas, cantidad de estados comparados, huellas de población por corte, primera diferencia por área y bandera de parada. El SHA del motor fija las constantes externas a la configuración.
- **trajectories** conserva el encadenamiento SHA-256 por intervalo de la ruta izquierda hasta el último ciclo pareado. Incluye todos los pasos intermedios. Para identificar un paso distinto entre revisiones, usar trace y diff.
- **summaries** registra entradas a cero desde una ocupación positiva por región y ciclo exacto, genealogía taxonómica, punto terminal, máximos y acumulados. Un final de linaje significa pérdida de detección. El censo siguiente puede redistribuir individuos.
- **profile** contiene mediciones del controlador de perfil y fracciones inclusivas de pilas. No se incluyen trazas completas de diagnóstico.

Regiones 0 Valle, 1 Bosque y 2 Llanura. Una distancia regional vacía indica ausencia de una población. En cada punto se muestrean 1024 pares con reposición entre pares e índices distintos dentro del par. Random de análisis se crea con 17001 + ciclo. No se extrae azar del motor. meanDistance y maxDistance son estimaciones de muestra. phenotypeDistance cubre cinco modificadores. La biblioteca de CSV usa seis decimales para métricas continuas. Las huellas no usan estos redondeos.

[Análisis](../../docs/Science/BIODIVERSITY_ANALYSIS.md) · [Comparador](../../docs/Testing/TRAJECTORY_COMPARISON.md) · [Perfil](../../docs/Performance/PRE_REFACTORING_PROFILE.md)
