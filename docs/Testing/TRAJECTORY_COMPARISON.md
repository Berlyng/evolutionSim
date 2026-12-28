# Diagnóstico reproducible

Desde la raíz con .NET 10 y PowerShell. Usar directorios de salida separados porque los archivos se nombran por primera semilla.

```powershell
dotnet build tests/Observe -c Release
$app = 'tests/Observe/bin/Release/net10.0/Observe.dll'
dotnet $app ./scratch-a 42 100 100 25 fast 42
dotnet $app ./scratch-b 42 10 10 1 normal 123
Get-Content ./scratch-b/equivalence/42.json
```

Los argumentos son destino, semilla normal, límite configurado, último paso comparado, intervalo de exportación, modo de la segunda instancia y su semilla. La primera divergencia de población, ambiente, contadores comunes, censo, historia o terminación detiene la comparación. Las de diagnóstico se guardan aparte. Cada entrada indica ciclo, campo, valores y magnitud numérica absoluta si procede. El área es el propietario del dato divergente, no una atribución causal.

Prueba ejecutada 42 frente a 123. En C0 el ordinal 0 en región 0 difirió en Traits.ExplorationDrive, 0.06736511705320566 frente a 0.06947039040712193, diferencia 0.002105273353916262. Es la primera clave desigual en el orden de comparación, no el primer sorteo necesario para producirla. La prueba de energía descuenta 0.25 en un individuo de prueba en C3. Tras las bajas el índice de lista 7 ya no identifica al fundador 7.

## Comparar dos revisiones

Ejecutar trace en cada revisión conservando la misma versión del observador y la misma semilla para comprobar regresiones. Como demostración positiva se usan semillas distintas. Usar rutas compartidas para archivos si se usan dos clones.

```powershell
dotnet $app trace a.jsonl 42 10 normal all
dotnet $app trace b.jsonl 123 10 normal all
dotnet $app diff a.jsonl b.jsonl
dotnet $app trace a0.jsonl 42 10 normal 0
dotnet $app trace b0.jsonl 123 10 normal 0
dotnet $app diff a0.jsonl b0.jsonl
```

La primera pasada emite huellas separadas por ciclo de población, ambiente, flujos comunes, censo, historia, DTO y texto. El segundo recorrido sólo necesita llegar al primer ciclo distinto manteniendo el límite original para respetar la cola rápida. Produce líneas de detalle de ese ciclo y diff devuelve la primera diferencia o null. Para comparar rápido y normal usar la campaña, porque un diff integral también incluye telemetría. El detalle del último registro puede incluir un historial grande.

## Representación

El hash SHA-256 binario v1 codifica en orden de población ordinal, progenitores (−1 ausente), generación, ubicación, energía, edad, última reproducción, 11 rasgos en orden del catálogo, número y contenido de loci, cinco modificadores y seis componentes morfológicos. Valores binarios de BinaryWriter en orden little endian. No se redondean. Se rechaza un cambio de cardinalidad de rasgos. El detalle usa nombres de rasgos ordenados ordinalmente y JSON invariante. La igualdad es estricta sin tolerancia voluntaria. Los GUID sólo sirven para asignar enteros independientes desde la primera aparición. La comparación sensible al orden detecta permutaciones que podrían alterar sorteos.

El estado ambiental incluye temperaturas, anomalías, plantas, raíces, semillas y carroña por parche. Se comparan también núcleos, candidatos con rachas, siguiente ID, censo visible, eventos y observaciones. Los índices regionales de la ruta JSON corresponden al mundo actual con ID consecutivo. La cadena periódica incorpora la huella izquierda de cada área crítica en todos los ciclos, no sólo los exportados. La prueba pareada valida la derecha en línea. No se serializa el estado interno de Random ni se compara toda la memoria diagnóstica privada. El espacio para organismos es proporcional al mayor paso observado más el mapa de identificadores históricos. No se almacenan poblaciones completas de todos los pasos.
