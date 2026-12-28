# Caracterización avanzada 8.1.0

Base develop f0552740a6da8bd52530d1df820e18acbf31b711, árbol idéntico a 18ed363 del PR #5. Se leyó el material de 8.0 y se repitieron restore, Release, 24 pruebas de duración corta y cada teoría larga en un proceso propio antes de escribir pruebas. Cinco TRX identifican las semillas sin solapamiento. La consola original reprodujo 98765 en C1600. No se ejecutó update.

| Categoría | Contrato |
|---|---|
| Rápidas originales | Ciclo, genética, ecología, mundo, estadísticas, determinismo y defectos conocidos. Los casos heredados sin Trait se conservan. |
| Regression y Long | Cinco pares iniciales y cinco recorridos de 1000 pasos. Las referencias originales no cambian. |
| Characterization | Orden de alimentación y edad observable, primera camada, carroña deduplicada, DTO por censo, texto, codificación, dos exportadores y diez esquemas de campañas. Separación sintética, continuidad, pérdida y filiación. |
| Integration | Diferencias por identidad estable, recursos, ausencia de perturbación al leer memoria privada, diagnóstico terminal y comparación de archivos. |
| Experiment | Cambiar intervalo de observación de 1 a 10 en la misma semilla preserva la cadena final. |

**Pruebas de defectos.** Las originales para #2–#4 siguen describiendo entradas límite. El cierre rápido temprano puede omitir eventos en el DTO aunque la historia interna registre extinción. #7 comprueba la racha incompleta. #8 conserva la discrepancia de aridad del CSV auxiliar. #9 fuerza pérdida total de continuidad en un ejemplo sintético. Revisar las expectativas al aprobar explícitamente un contrato distinto.

## Contratos de salida

- Step completo calcula salud demográfica, regiones y parches, rutas, generación, historia y filogenia, estructura, expresión y diagnósticos de selección. Se comparan vivos y progenitores después del filtrado con los registros de apareamiento obtenidos antes de insertar crías. El censo inicial es C0 y se renueva cada 25. MorphologyDivergence sólo se calcula en censo con vivos. Los acoplamientos dependen del ámbito AsyncLocal.
- El resumen sale cada 10, precedido por el aviso del detector cuando coinciden. Detalle de parches cada 50, desglose cada 100 o final dentro del bloque de 10. Un fin fuera del múltiplo de 10 no fuerza ese texto. Las rachas, inmigrantes, historial y observaciones son acumulativos. El último resultado normal no recompone la memoria omitida en rápido.
- SimulationStatisticsCollector.Capture es una vía independiente. Los CSV estadístico y genealógico usan BOM UTF-8, punto y coma, F6 invariante y GUID opcionales vacíos. El genealógico tiene 10 columnas. El estadístico anuncia 33 y escribe 32, la última vacía. No usarlo para atribuir diversidad fundadora.
- Los cinco runners producen pares detalle/resumen con coma y formato invariante. Las pruebas invocan sus escritores privados con una fila controlada sin ejecutar campañas completas ni tocar CSV del usuario. Aridades actuales cuerpo 43/27, alimentación 42/26, locomoción 42/26, metabolismo 31/22 y térmico 40/24. Los CSV metabólicos históricos de raíz son anteriores (22/21). Los encabezados vigentes se guardan bajo Fixtures/Schemas.
- WPF MainWindow.Refresh usa estado actual, último resultado, demografía, generación y tablas regionales y de especies. Las páginas secundarias siguen sin alimentación completa. La salida del motor se construye aunque se descarte.

## Frontera de evidencia

No se alteró el núcleo. El DTO rápido vacía historia y rutas, el censo público combina candidatos con su progenitor y State no expone depósitos animales por parche ni anomalía. Por ello Observer lee campos privados por reflexión sólo después del paso. No ejecuta Detect, mutación o un nuevo cálculo del tracker. GetHistories y GetEvents materializan copias. Las pruebas comparan un observador consultado repetidamente y otro sin esas consultas durante 50 pasos. Si cambia el nombre de un campo debe revisarse el adaptador. Las pruebas cubren el efecto observable de las consultas, sin afirmar cobertura formal de toda memoria.
