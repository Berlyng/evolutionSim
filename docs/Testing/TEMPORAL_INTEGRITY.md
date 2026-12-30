# Verificación del reloj

En un proceso con la base 5268ac2 se reprodujo C0 → AdvanceTo(3) → 3/0 → Step → 4/1. En otra instancia el avance del mundo solo produjo 0/1. De los cinco casos dirigidos, cuatro fallaron antes y los cinco pasaron después.

TemporalIntegrityTests compara el estado visible, ambiente, población canónica, contadores, candidatos e historia frente a otro motor intacto hasta C51 en ambos modos. Incluye idempotencia, negativos, retroceso, saltos de uno y varios pasos, int.MaxValue, crecimiento rechazado, cierre y Step posterior. La igualdad de estados sucesivos comprueba indirectamente el consumo aleatorio. También cubre Tick, pausa, continuación, extinción, reinicio y un mundo independiente previo a su vinculación. StateOwnershipTests mantiene la caracterización de la vista y cambia solo la expectativa del salto externo.

Repetir con `dotnet test EvolutionSim.Tests -c Release --filter "FullyQualifiedName~TemporalIntegrityTests|FullyQualifiedName~PauseManualStepAndLimit"`. El script de instrumentación de 8.1.6 admite también el desplazamiento de cuatro líneas tras retirar la doble escritura. Se recompiló la copia externa y se comprobó el perfil rápido de dos ciclos más calentamiento.
