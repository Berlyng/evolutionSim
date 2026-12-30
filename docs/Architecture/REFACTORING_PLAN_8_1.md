# Plan de extracción propuesto

La autorización para 8.1.1 se limita a proyecciones puras. Se ejecutó 8.1.1a para cinco cohortes y el mapa demográfico. Se aplazan 8.1.1b y 8.1.1c para conservar las capturas y el seguimiento en el motor. Véase [la clasificación](TELEMETRY_RESPONSIBILITIES.md). Se ejecutó [8.1.2](../Audits/PHASE_8_1_2_REPORT.md) conservando las condiciones de impresión en el motor. Cada fase siguiente requiere autorización, rama desde develop, incidencia, pruebas y PR propio. No cambiar una regla biológica en una extracción.

| Fase y orden | Responsabilidad, dependencias y contrato | Estado, riesgo y protección | Reversión |
|---|---|---|---|
| 8.1.0 | Observación externa y pruebas. Las referencias 8.0 son de sólo lectura. | Medir cada punto antes de mover código. | Retirar sólo herramientas y pruebas nuevas. |
| 8.1.1a | Extraer primero MapCohort y mapas de diagnóstico a funciones estáticas concretas. Entrada calculada → registros sin enumerar población de nuevo. | Riesgo bajo. Sin RNG ni cambios en ámbitos. Comparar DTO por campo y orden, incluidos casos vacíos. | Revertir el commit de cada mapa. |
| 8.1.1b | Agrupar proyecciones regionales, de historia y especie en constructores concretos. Mantener callbacks de cálculo en los instantes actuales. | Riesgo medio por diferimiento LINQ y AsyncLocal. Conservar materialización. Comparar C1,10,25,50,100,final y terminal temprano. | Restaurar un constructor por vez y mantener llamadas originales. |
| 8.1.1c | Separar seguimiento con memoria de la proyección. Inmigración recibe eventos y padres, BoomBust recibe balance, nacimientos y reservas. | Riesgo alto. Una instancia por motor. No duplicar actualizaciones ni llenar rachas omitidas en rápido. Cubrir #7 expresamente. | Revertir la sustitución del propietario sin alterar muestras. |
| 8.1.2 | Presentación textual consume datos ya calculados y mantiene ISimulationOutput. Mantener límites anidados de impresión. | Orden, redondeo y cultura observables. Comparar líneas, archivos y rótulos. | Restaurar emisor anterior y verificar salida idéntica. |
| 8.1.3 | Delimitar SimulationState y agrupar sólo dependencias de uso conjunto por composición. Exponer lectura y operaciones de avance explícitas. | Sustitución de listas y referencias vivas. Probar Reset, dos motores y ausencia de contaminación. | Revertir sitio de escritura antes de retirar acceso anterior. |
| 8.1.4 | Unificar Reproduce, incorporación, segundo registro, filtrado y censo entre rutas con llamadas concretas. | Muy alto por RNG, duplicación de muertes y orden de padres. Mantener ventanas de observación separadas. Comparar las seis trazas y pérdidas locales. | Volver a las dos colas con un revert. No mantener dos implementaciones activas a la vez. |
| 8.1.5 | Componer etapas en orden real. Clima y recursos → alimentación → gasto y bajas → movimientos → reproducción → cierre y bajas → especiación. Cada etapa recibe sólo los sistemas y datos necesarios y devuelve sus contadores. | Muy alto. Mantener los mismos tres RNG, el orden de población, los dos registros y un ámbito por paso. Sin contenedor global ni interfaz de etapa hasta tener sustitutos útiles. | Un commit por límite. Revertir desde la primera huella divergente. |
| 8.1.6 | Validación integral con compilación, TRX, JSON, control histórico, estados completos, consola y campañas. Repetir perfil en equipo aislado. | No usar tiempos concurrentes como umbral rígido. | Bloquear integración si cambia una observación sin explicación. |
| 8.1.7 | Resolver por separado #2, #3, #4, #7, #8 y #9 tras acordar cada contrato. | Algunas decisiones alteran taxonomía, herencia o formatos. Medir efectos con controles pareados. | PR independiente por incidencia y versionado explícito si se autorizan referencias nuevas. |

**Puerta de salida de 8.1.1.** Confirmar la compilación en Windows, los 25 puntos sin reescritura, 98765 a C1600 y equivalencia de trazas entre commits con la misma configuración. Comparar resultados y textos en el mismo modo. Un cambio sólo de telemetría sigue siendo una regresión de presentación si no fue autorizado. No se propone todavía un reloj multiescala.

## Corte de 8.1.3

Se centralizaron las mutaciones de listas del motor y se migró la lectura del panel. Se mantienen los setters públicos y AdvanceTo por compatibilidad. Véanse [propiedad](STATE_OWNERSHIP.md) y [límites](STATE_ENCAPSULATION.md). Para 8.1.4 se recomienda comparar primero las ventanas de observación y hacer una sola sustitución por commit con prueba de orden e identidad. Requiere autorización independiente.

## Fase 8.1.4

La unificación incremental cubre reproducción, incorporación, registro, supervivencia y censo. Se mantienen dos orquestaciones. La modularización requiere autorización independiente. [Evidencia](../Testing/BIOLOGICAL_EQUIVALENCE.md).

## Fases 8.1.5 y 8.1.6

Las [etapas](STEP_STAGES.md) quedaron integradas mediante #24. La [evaluación](../Audits/PHASE_8_1_6_REPORT.md) conserva los contratos y documenta los [costes dominantes](PERFORMANCE_BOTTLENECKS.md). No se aplicaron optimizaciones ni correcciones científicas.
