# Ensayos de independencia

StateIsolationTests usa Default con 100 fundadores, límite 125 y las semillas indicadas. Cada observación incluye ciclo, CanStep, hash canónico de población y parentesco, ambiente, contadores comunes, censo interno, historia, BoomBust y líneas de salida. Se preservan literales no finitos. No se exige identidad de GUID entre motores. La comparación total de DTO y la incidencia #12 se revisan en la campaña separada.

| Caso | Protocolo | Resultado |
|---|---|---|
| A | Generar dos referencias aisladas 42 y 123. Crear otras dos instancias, alternar un paso A y otro B hasta C100 y comparar en C0 y cada ciclo. | Coinciden ambas secuencias. |
| B | Repetir con dos 42, comparar también las dos referencias entre sí y verificar objetos independientes. | Coinciden, mundos e historiales distintos. |
| C | Observar A en C100, construir B y repetir observación de A. | Sin cambios. |
| D | Avanzar y reiniciar el controlador A. Conservar vista antigua y observar B antes y después. | Nueva vista en C0, antigua en C1, B intacta. |
| E | Matar la población de A y avanzar hasta terminal. Comparar 25 pasos de B con otra instancia. | A se detiene y B conserva su trayectoria. |

Ejecutar con dotnet test EvolutionSim.Tests -c Release --filter FullyQualifiedName~StateIsolationTests. No se lanzan hilos ni se pretende probar sincronización concurrente.
