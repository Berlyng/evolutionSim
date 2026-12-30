# Resolución de #19

Referencia ad9808c. Se reemplazaron las exposiciones de arrays por vistas privadas estructuralmente inmutables. Las conversiones a array o lista mutable dejan de estar disponibles. Se comparte la secuencia de distancia y herencia. [Decisión](../Architecture/GENETIC_CATALOG_IMMUTABILITY.md) · [Pruebas y repetición](../Testing/GENETIC_CATALOG_INTEGRITY.md).

Pasaron 111 pruebas en Release, con 25 puntos oficiales, genética y aislamiento. Frente a ad9808c y 5268ac2 respectivamente hubo 40/44 y 11/12 diferencias morfológicas en normal y rápido C100 con semilla 42. En 98765 C1600 hubo 696/694. Todas en las tres rutas numéricas de #12 durante censos, sin tolerancias. Control 1971, reparto 369/917/685, dos especies. Sin diferencias de biología, texto o CSV. WPF y Observe compilaron.

## Coste del catálogo

Medianas de cinco procesos alternados por versión con configuración predeterminada de .NET 10. Las sumas de control coinciden.

| Operación | Versión | ns/operación | B/operación |
|---|---|---:|---:|
| access | Antes | 12.27 | 0 |
| enumeration | Antes | 310.08 | 32 |
| distance | Antes | 1510.69 | 32 |
| mutation | Antes | 4213.13 | 1672 |
| recombination | Antes | 4406.74 | 2480 |
| access | Después | 12.07 | 0 |
| enumeration | Después | 312.82 | 32 |
| distance | Después | 1495.15 | 32 |
| mutation | Después | 4209.32 | 1672 |
| recombination | Después | 4405.15 | 2480 |

Se investigó también con DOTNET_TieredCompilation=0. El acceso a las tres cuentas pasó de 1,82 a 2,05 ns (+0,23 ns), sin asignación. La enumeración pasó de 5,25 a 5,47 ns y la distancia de 540,88 a 540,96 ns. La diferencia relativa de acceso supera 5 % en ese microensayo, sensible a especialización del JIT. No se reprodujo en el runtime predeterminado ni como penalización global. Los 32 bytes del enumerador en configuración habitual ya existían antes y no son copias del catálogo.

Observe bench C1000, semilla 42, N1000, calentamiento 30, dos procesos por revisión en orden anterior, nueva, nueva, anterior. Normal pasó de unos 71,57 a 70,39 s, rápido de 18,60 a 17,87 s. Se conservaron 4467 individuos finales en todos los procesos. Sin evidencia de degradación global sostenida. La reproducción completa se incluye en este ensayo y la recombinación aislada en la tabla.
