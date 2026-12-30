# Regresión tras modularizar Step

Base 4d024b4f52bafd2656b74e3f773656731790df40, árbol de producción de c9701c3. El 30 de diciembre de 2026 se restauró EvolutionSim.slnx y se compiló Release sin errores ni advertencias, incluidos consola, WPF y tests/Observe. dotnet test EvolutionSim.Tests -c Release --no-build ejecutó 105 casos en 6 min 46 s, 105 correctos, cero fallidos u omitidos. VSTest avisó de la carpeta temporal alternativa al faltar VSTEST_ARTIFACTS_DIRECTORY. Las cinco FullTrajectory cubren 25 puntos. Se mantuvieron los contratos de proyecciones, culturas es-DO, es-ES, en-US e invariante, cierre, extinción, censos, aislamiento y resultados consumidos por WPF. La comprobación de escritorio es de compilación y contrato, sin interacción gráfica.

La compilación local de referencia y la archivada de 8.1.5 difieren en el archivo binario completo. Al leer los PE con System.Reflection.Metadata se comprobaron los mismos nombres y firmas en 5523 definiciones y bytes iguales en los 5521 cuerpos con IL. También coincide el árbol de código. Se volvieron a procesar las trazas archivadas de 8.1.5 contra las de 8.1.4, sin generar de nuevo esas doce trayectorias. Verify-Campaign.ps1 permite regenerarlas en otra carpeta con -Generate. Ver [determinismo](DETERMINISM_VALIDATION.md).

El control independiente sí se volvió a simular con project, semilla 98765 normal, límite y corte 1600. Obtuvo 1971 organismos, Valle 369, Bosque 917, Llanura 685, dos grupos y CSV idéntico al anterior. Hubo 689 diferencias de #12 (57 distancias, 298 medias y 334 desviaciones).

## Bloque 8.1.7-A

Se conservan las referencias de biología y salida. Solo cambian las expectativas históricas de salto temporal y media sin muestra. Véanse [reloj](TEMPORAL_INTEGRITY.md), [catálogo](GENETIC_CATALOG_INTEGRITY.md), [estadísticas](NUMERICAL_INTEGRITY.md) e [informe acumulado](../Audits/PHASE_8_1_7_A_REPORT.md).
