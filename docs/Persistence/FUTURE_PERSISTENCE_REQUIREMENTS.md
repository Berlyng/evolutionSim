# Propuesta técnica para 8.3

El objetivo futuro es reanudar desde una frontera estable de paso. La propuesta no instala un formato, almacenamiento ni dependencia. Serializar sólo SimulationState omitiría dependencias que determinan el siguiente paso. Véase [inventario](STATE_SERIALIZATION_INVENTORY.md).

1. Definir un punto de corte una vez finalizado Step, cerrados los ámbitos de acoplamiento y sin observadores a mitad de una enumeración. Fijar versión de código, runtime, esquema, perfil, configuración, cultura y modo.
2. Resolver primero la reproducibilidad de Random. Una semilla reinicia la secuencia. En C3000 faltan la posición y el estado interno de cada generador, incluidas las decisiones condicionales y las relaciones de uso compartido. Un contador genérico no reconstruye métodos, argumentos ni sorteos internos. System.Random no ofrece aquí un contrato de exportación. Evaluar reproducción desde el origen con registro de entradas externas o un generador versionado sólo tras autorización y validación independientes. No depender del diseño privado del runtime.
3. Conservar IDs, referencias de padres incluso fallecidos, orden de objetos, mundo y vínculos espaciales, detector e historia y estados de sistemas. Preservar el orden de inserción donde afecte al cálculo. Resolver GUID futuros y el desempate #12 para prometer igualdad exacta.
4. Reconstruir primero entidades y tablas de identidad, después enlaces, consumidores y objetos derivables. Evitar ejecutar una nueva inicialización aleatoria o un censo adicional al restaurar. Distinguir un reinicio de una reanudación.
5. Probar dos ejecuciones gemelas con cortes antes y después de censos, extinción y cierre rápido. Comparar cada estado posterior, incluyendo energía, ascendencia, recursos, censo, historia y salida. Definir rechazo explícito de versiones incompatibles.

Hasta resolver esos puntos no se puede prometer una reanudación exacta en C3000. El código actual no guarda ni carga simulaciones.

## Contratos de 8.1.7-A

Guardar un único índice en un límite estable y restaurar explícitamente el mundo completo. AdvanceTo no es una vía de restauración. Versionar los tres órdenes y metadatos genéticos, además del estado de los generadores. Conservar Population junto con cada instantánea para distinguir falta de muestra. La compatibilidad con JSON de una instantánea no constituye persistencia del motor.
