# Project Genesis · Informe de fase 8.0

[Seguimiento #1](https://github.com/Berlyng/evolutionSim/issues/1) · [PR #5 hacia develop](https://github.com/Berlyng/evolutionSim/pull/5) · [Primera CI aprobada](https://github.com/Berlyng/evolutionSim/actions/runs/52342759841)

## Dictamen

Se dispone de una referencia repetible del motor biológico y una solución que vuelve a compilar. El cambio de mayor riesgo para 8.1 será separar el paso biológico de la telemetría manteniendo el orden de sorteos. Las tres incidencias científicas permanecen abiertas para decidir sus contratos. No se implementó ninguna fase posterior.

La carpeta del Escritorio carecía de .git. Se trabajó sobre un clon independiente del repositorio oficial, sin modificar los archivos de esa carpeta. Sólo existía main en el remoto inicial, sin etiquetas de versión. El último commit de main, [978bf63cf27e54baaecdf840358ead33227c1d83](https://github.com/Berlyng/evolutionSim/commit/978bf63cf27e54baaecdf840358ead33227c1d83), es la **referencia verificada del motor**. No hay evidencia de una revisión estable de la solución completa en los cuatro commits originales. Todos comparten el árbol Desktop d85b766, con el archivo de eventos vacío. Se crearon develop y feature/phase-8.0-audit-regression-baseline desde la referencia. Sin cambios directos en main, force push ni fusión.

## Estado e inventario

Se inventariaron 108 fuentes C#, 11 XAML, dos proyectos, la solución, siete TXT históricos, doce CSV y .gitignore. No había AGENTS.md, pruebas o README general. El examen combinó inventario automatizado de firmas, dependencias y patrones con lectura de rutas de ejecución y pruebas dinámicas. No constituye una prueba formal de cada rama ni una validación empírica de la biología.

El núcleo de consola ejecuta organismos individuales sobre un grafo de tres regiones y nueve parches. Hay clima estacional, plantas con reservas, carroña, alimentación competitiva, caza, movimiento, reproducción sexual, mutaciones escalares y estructurales, expresión fenotípica y morfología pasiva. El detector conserva candidatos, el historial alimenta la filogenia y cinco familias de campañas comparan acoplamientos. No hay equivalencia temporal física demostrada.

[Inventario](../Architecture/SOURCE_INDEX.md) · [Arquitectura](../Architecture/CURRENT_ARCHITECTURE.md) · [Mermaid](../Architecture/DEPENDENCY_MAP.md) · [Modelo](../Science/CURRENT_EVOLUTION_MODEL.md) · [Hipótesis](../Science/SCIENTIFIC_ASSUMPTIONS.md) · [Límites](../Science/MODEL_LIMITATIONS.md)

## Hallazgos y deuda

- **Crítico, resuelto para compilación.** WPF produjo 13 errores CS1061 y 39 advertencias en la construcción original. Se implementaron los eventos existentes, los controles de tiempo y parte del panel. Los archivos .xml.cs duplicados se conservan fuera de compilación. No se hizo una prueba visual interactiva. Las páginas secundarias y parte de los enlaces del panel siguen sin datos.
- **Alto.** [#2](https://github.com/Berlyng/evolutionSim/issues/2) reproduce NaN en el colector auxiliar al calcular la velocidad media de una población vacía. [#3](https://github.com/Berlyng/evolutionSim/issues/3) reproduce especies censadas todavía visibles al extinguirse fuera de intervalo, con el historial cerrado.
- **Medio.** [#4](https://github.com/Berlyng/evolutionSim/issues/4) muestra que dos genomas sintéticos de 24 loci disjuntos pueden dar una descendencia con más de 24. Falta determinar si ese umbral sólo gobierna innovación y duplicación. No se estimó su frecuencia natural.
- **Riesgo arquitectónico alto.** Step mezcla lógica, registro, mapas y salida. El estado público es mutable y la ruta rápida duplica operaciones biológicas. El [registro de deuda](../Architecture/TECHNICAL_DEBT.md) localiza cada evidencia y recomienda acciones.

## Verificación

Release local con .NET 10.0.16 y SDK 10.0.405. Compilación correcta con 0 errores y 0 advertencias. **29 pruebas aprobadas, 0 fallidas y 0 omitidas** en dos grupos disjuntos, 19 rápidas y 5 referencias cortas en short.trx, más 5 trayectorias largas en long.trx. Las 25 comparaciones de puntos del recorrido completo coincidieron en otro proceso. Las pruebas largas duraron 11.26 minutos en conjunto. Los ensayos de los tres casos límite describen el comportamiento observado, no certifican su validez científica. El host VSTest emitió un aviso de directorio temporal de artefactos y produjo los TRX correctamente.

La revisión del árbol Git muestra cero diferencias bajo EvolutionSim/ frente a la referencia. Los JSON se generaron antes de cualquier cambio del núcleo, que permaneció intacto. Las comparaciones usan identidad de aparición, parentesco, genoma, energía, posición y fenotipo. Una prueba con GUID crudos no sería repetible. La igualdad observada no certifica otras plataformas ni garantiza que dos estados privados completos sean idénticos.

| Semilla | C0 | C10 | C100 | C500 | C1000 | Especies finales |
|---|---:|---:|---:|---:|---:|---:|
| 42 | 1000 | 1052 | 5320 | 11809 | 4467 | 1 |
| 123 | 1000 | 1049 | 5359 | 13467 | 2082 | 1 |
| 2026 | 1000 | 1050 | 5307 | 12063 | 1587 | 1 |
| 9999 | 1000 | 1050 | 5371 | 12766 | 12120 | 1 |
| 123456 | 1000 | 1052 | 5295 | 12364 | 8128 | 1 |

Ninguna de las cinco se extinguió globalmente. En 2026 la Llanura terminó vacía. El control histórico 98765 reprodujo exactamente los 1971 individuos, 369/917/685 regionales y dos especies en C1600. Estas observaciones son específicas de las semillas y condiciones ensayadas.

[Resultados y metodología](../Testing/REGRESSION_BASELINE.md) · [Determinismo](../Testing/DETERMINISM_REPORT.md)

## Coste observado

En Windows x64, SDK 10.0.405 y .NET 10.0.16, las medianas normales fueron 2.643 s a 100 y 147.389 s a 1000. En rápido fueron 0.963 s y 43.933 s. A 1000 se asignaron acumulativamente 17.44 GB y 5.92 GB respectivamente. A 10000 en rápido se midieron 526.083 s y 19.01 ciclos/s de mediana, con 6247 individuos finales en las tres repeticiones. La carga concurrente varió. Se midió consola redirigida, sin renderizar una terminal. No se ejecutaron campañas históricas completas ni 10000 pasos en modo normal.

[Protocolo, GC, memoria y estadísticas](../Performance/PERFORMANCE_BASELINE.md) · [Muestras](../Performance/measurements.csv)

## Propuesta para 8.1, pendiente de autorización

1. Reutilizar SimulationFactory, el contrato del controlador, el catálogo de rasgos, los sistemas de mundo y los calculadores deterministas. Añadir primero pruebas del orden de eventos, censo, cierre por extinción y resultados regionales de ambas rutas. Fijar un contrato para cada incidencia en cambios científicos independientes.
2. Extraer del final de Step las proyecciones puras a SimulationStepResult y luego la presentación textual. Conservar en el mismo orden las lecturas sensibles a AsyncLocal. Comparar texto y registros antes de tocar una operación con efectos.
3. Encapsular el acceso mutable de SimulationState. Identificar propiedad de población, RNG, reservas, anomalías, candidatos e historia. Mantener intactos los puntos de reemplazo de listas, la enumeración y la secuencia de consumo aleatorio.
4. Unificar por tramos la cola rápida y normal después de demostrar equivalencia por ciclo de reproducción, filtrado y detector. Mantener separadas las decisiones de telemetría. Caracterizar CSV de cada campaña antes de deduplicar agregaciones.
5. Reemplazar eventualmente la construcción de texto dentro del motor por consumidores de resultados, los duplicados WPF por tipos compartidos y la dependencia del reloj global respecto a población viva por un contrato temporal en la fase correspondiente. Posponer optimizaciones e índices hasta disponer de perfiles por etapa.
6. Exigir en cada PR compilación limpia, suite corta, cinco trayectorias largas, control 98765 y comparación de asignaciones con carga aislada. Si cambia una huella, detener la extracción en el primer ciclo divergente. No regenerar el patrón para ocultar pérdidas de equivalencia.

[Visión](../Genesis/PROJECT_VISION.md) · [Principios](../Genesis/DESIGN_PRINCIPLES.md) · [Fases](../Genesis/ROADMAP.md)

## Trazabilidad de archivos

Modificados EvolutionSim.slnx, EvolutionSim.Desktop/EvolutionSim.Desktop.csproj y EvolutionSim.Desktop/MainWindow.xaml.cs. Añadidos README.md, .github/workflows/regression.yml, EvolutionSim.Tests, tests/Audit, cinco JSON en tests/Baselines y documentación bajo docs. [Diff completo](https://github.com/Berlyng/evolutionSim/pull/5/files).

[WPF](https://github.com/Berlyng/evolutionSim/commit/ef91d8259499ea4d77985ea6551e11f7901b36b2) · [Pruebas](https://github.com/Berlyng/evolutionSim/commit/465cdefd93e7b6beac00a9c27e80e6875cfb7ee7) · [Referencias y mediciones](https://github.com/Berlyng/evolutionSim/commit/d8d53d9a56bc13f95d08d5de704ea54a6792711f) · [CI](https://github.com/Berlyng/evolutionSim/commit/cc15e50d3647cd4c382168c006b0beab01afc045) · [Auditoría](https://github.com/Berlyng/evolutionSim/commit/e615c341664834726017526c73a8f1a77f16fbbd) · [Resultados](https://github.com/Berlyng/evolutionSim/commit/2aae70ae4d6e7445104fb0f93fd71c8290fa2710) · [Historial del PR](https://github.com/Berlyng/evolutionSim/pull/5/commits)

## Criterios verificados

- [x] Auditoría del código y referencia del motor identificada.
- [x] Solución compilada, suite automatizada creada y ejecutada.
- [x] Referencias reales y determinismo evaluado.
- [x] Modelo, arquitectura, deuda y riesgos documentados.
- [x] Rendimiento medido en Release.
- [x] Hoja de ruta y propuesta 8.1 preparadas.
- [x] CI configurada y ejecutada.
- [x] Núcleo preservado en el diff y comportamiento contrastado en los escenarios indicados.
- [x] Rama publicada y PR a develop abierto.

El cierre de la auditoría no implica la resolución de #2–#4, la certificación de la interfaz completa ni aprobación para avanzar.
