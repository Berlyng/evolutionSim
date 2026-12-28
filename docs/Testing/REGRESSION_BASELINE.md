# Referencias de regresión v1

Motor y configuración originales de [978bf63](https://github.com/Berlyng/evolutionSim/commit/978bf63cf27e54baaecdf840358ead33227c1d83). El programa de captura se agregó fuera de EvolutionSim. Los cinco [JSON](../../tests/Baselines) se generaron directamente con el motor sin modificaciones. La configuración está completa en Data.config. Se fijó el perfil normal, 1000 individuos, límite de 1000 ciclos y censo cada 25. Las constantes del mundo y los sistemas se identifican mediante el SHA.

| Semilla | C0 | C10 | C100 | C500 | C1000 | Especies C1000 | Nac. acum. | Muertes acum. | E media | Valle/Bosque/Llanura |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---|
| 42 | 1000 | 1052 | 5320 | 11809 | 4467 | 1 | 148872 | 145405 | 37.99 | 2054/2234/179 |
| 123 | 1000 | 1049 | 5359 | 13467 | 2082 | 1 | 151648 | 150566 | 91.39 | 146/1935/1 |
| 2026 | 1000 | 1050 | 5307 | 12063 | 1587 | 1 | 149431 | 148844 | 91.48 | 49/1538/0 |
| 9999 | 1000 | 1050 | 5371 | 12766 | 12120 | 1 | 171372 | 160252 | 55.84 | 2809/8104/1207 |
| 123456 | 1000 | 1052 | 5295 | 12364 | 8128 | 1 | 168400 | 161272 | 74.78 | 3391/4619/118 |

Todos alcanzaron el límite. Sin extinción global en estas cinco corridas. En una extinción anticipada se guarda una sola vez el ciclo terminal real, End = extinction y no se simulan puntos posteriores. En C0 aún no existe resultado de paso, por lo que eventos y filogenia son null. La especie ancestral sí consta. La media de lista vacía en la proyección se codifica como 0 y se interpreta junto a Population.

## Qué se compara

- Censos, distancia media al centroide por especie, desviación poblacional de velocidad (SpeedSD), energía, fenotipos térmico y metabólico, biomasa aérea, raíces, semillas, carroña, temperatura regional, abundancia, eventos acumulados y árbol. SpeedSD es un indicador parcial de dispersión de rasgos. El censo es la última detección disponible.
- BiologicalHash es SHA-256 del JSON compacto de individuos en orden del motor. Se asignan ordinales por primera aparición en todos los pasos, incluidos progenitores que ya murieron. Incluye enlaces, generación, edad, último evento reproductivo, energía, ubicación, rasgos por clave ordinal, loci, fenotipo completo y morfología. Cambiar el orden de población es significativo para el RNG.
- System.Text.Json usa números independientes de la cultura. Comparación exacta del contenido biológico y formato, sin tolerancia numérica. La prueba independiente del promedio de velocidad permite 10 decimales por diferencias de reducción. Procedencia, reloj, rendimiento y GUID crudos quedan fuera del comparador. La huella no permite restaurar memoria privada o RNG.
- Category=Regression compara C0 y C10 de cada semilla. Category=Long verifica todos los puntos y metadatos de Data. Una diferencia informa campo y ciclo. No actualizar expectativas como reacción automática a un fallo.

## Actualización deliberada

Desde una revisión confirmada y limpia, registrar motivo científico y conservar el diff para revisión. Usar PowerShell desde la raíz.

```powershell
git status --short
dotnet run --project tests/Audit -c Release -- update (git rev-parse HEAD)
git diff -- tests/Baselines
dotnet test EvolutionSim.Tests -c Release --filter Category=Long
```

El comando update reemplaza los cinco archivos uno a uno. Verificar los cinco SHA si se interrumpe. Ni CI ni xUnit llaman al escritor. Revisar primero el punto más temprano distinto, configuración, plataforma y orden de sorteos.
