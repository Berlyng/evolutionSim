# Equivalencia por revisión y modo

La referencia ejecutable es 1740ceb. Sólo incorpora pruebas y herramientas sobre 7d52b8b48d678cc76903572c41677c59a8cebae5. El motor de control se compiló en be03c49 con el observador ampliado del árbol de 1740ceb. Aunque la versión informativa incluye el SHA de Git, las 5403 firmas y los 5401 cuerpos de método con IL coinciden con el ensamblado compilado en develop. Los otros dos métodos no tienen cuerpo. Construir en dos directorios independientes. Con el motor de la rama actual y el del commit de control, compilar tests/Observe en Release. Usar rutas absolutas distintas para los dos Observe.dll.

```powershell
$base = 'C:/control/tests/Observe/bin/Release/net10.0/Observe.dll'
$new = 'C:/candidato/tests/Observe/bin/Release/net10.0/Observe.dll'
foreach ($seed in 42,123,2026,9999,123456,98765) {
    $end = if ($seed -eq 98765) {1600} else {1000}
    foreach ($mode in 'normal','fast') {
        $file = "$seed-$mode"
        dotnet $base project "base-$file" $seed $mode 5000 $end
        $op = if ($mode -eq 'fast') {'project-finish'} else {'project'}
        dotnet $new $op "new-$file" $seed $mode 5000 $end
        dotnet $new compare-project "base-$file" "new-$file" "$file.diff"
        if ($LASTEXITCODE) { Write-Warning "Revisar $file.diff y el diagnóstico de consola" }
    }
    dotnet $new verify-modes "new-$seed-normal" "new-$seed-fast" "experiments/phase-8.1.0/trajectories/$seed.csv" $end
    if ($LASTEXITCODE) { throw "Divergencia en $seed" }
}
```

El límite configurado de 5000 evita convertir el último paso de observación en un cierre rápido completo. project-finish continúa hasta terminar y guarda el último recuento en .end. Se incluyen C0 y cada paso, sin muestreo de resultados. verify-modes compara las dos rutas en los componentes biológicos y reconstruye la cadena del observador 8.1.0 para contrastarla cada 25 pasos y al final. La identidad y ascendencia usan los ordinales originales del observador.

compare-project compara cada modo con la misma configuración en la otra revisión. Registra semilla, modo, ciclo, ruta con índice, valor anterior y valor nuevo. Conserva el orden de colecciones y propiedades, nulos, signo del cero y literales NaN e Infinity en el JSON. Los doubles de las cohortes se comprueban además por bits. El código de salida es distinto de cero incluso para las diferencias documentadas de #12. Revisar las rutas antes de atribuir una diferencia a la implementación. No hay lista de campos ignorados ni umbral numérico.

La salida de ISimulationOutput se compara línea a línea, incluidas líneas vacías. La comparación de CSV estadístico incluye BOM, encabezado y filas cada 25 ciclos y en el último observado, con plantsConsumed fijado en 0 en ambos lados porque Step no expone ese argumento del colector. No representa una medición de consumo. Se compara el contenido del DTO y del censo que usa WPF, sin automatizar una sesión gráfica. Las campañas experimentales tienen sus propias pruebas de esquemas.
