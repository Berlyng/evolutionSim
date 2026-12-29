# Registro de carroña

CarcassSystem.AdvanceCycle limpia la deduplicación de identificadores y aplica el factor 0,8 a los depósitos anteriores con umbral 0,0001. RegisterDeath aporta biomasa según tamaño positivo por 2,5 al parche de la baja. El HashSet de GUID distingue organismos aunque compartan ubicación. Una baja registrada y consumida sigue marcada durante el ciclo.

| Momento | Universo recorrido | Efecto de eliminarlo o moverlo |
|---|---|---|
| PredationSystem al capturar | presa, antes del consumo inmediato | cambiaría el alimento disponible para cazador y carroñeros |
| Step tras ConsumeEnergy | población previa en orden | diferiría el depósito de bajas tempranas hasta después del movimiento |
| Tras AddNewborns | población ampliada sin filtrar | se perderían bajas del movimiento o coste parental si se filtrase primero |

ConsumptionBetweenRegistrationsDoesNotReplenishAnExistingDeath prueba depósitos en parches y regiones, consumo parcial y repetición. TwoScansDepositEachDeadOrganismOnceInPopulationOrder reconstruye la biomasa esperada con la referencia antigua, comprueba total y extinción en ambos modos y detalle donde se publica. PopulationTransitionTests cubre ausencia y presencia con bajas tardías. La inspección de los sitios de llamada complementa las pruebas de estado final, pues deduplicar puede ocultar una visita repetida.
