# Aislamiento de instancias

SimulationFactory crea un mundo, tres generadores, detector, sistemas y motor por llamada. El motor crea historial y diagnósticos acumulativos. La configuración por defecto y perfiles compartidos son de lectura en los recorridos ensayados. NullSimulationOutput no acumula líneas. Un emisor externo compartido puede mezclar salidas. Los nombres CSV fijos de los experimentos requieren directorios separados.

No hubo contaminación observada entre motores independientes en las [pruebas intercaladas](../Testing/SIMULATION_ISOLATION_TESTS.md). Estas son secuenciales y no prueban seguridad entre hilos. Los cinco AsyncLocal siguen el contexto lógico y se restauran por los ámbitos de Step. No protegen listas compartidas ni garantizan aislamiento de tareas que hereden un contexto.

## Riesgos reproducidos antes del cambio

- [#19](https://github.com/Berlyng/evolutionSim/issues/19). Los órdenes globales de GenomeTraitCatalog son arrays convertibles. En proceso aislado se permitió una escritura del mismo valor sin alterar el orden. InheritanceOrder y GeneticDistanceOrder comparten la referencia. MutationOrder es otro array. Un consumidor podría contaminar todos los mundos. Los arrays privados de dimensiones y canales morfológicos y las tablas de los experimentos se usan como lectura en las rutas inspeccionadas.
- [#20](https://github.com/Berlyng/evolutionSim/issues/20). AdvanceTo(3) en C0 deja estado/mundo en 3/0. Un paso posterior da 4/1 tanto antes como después. La ruta ordinaria mantiene la sincronía.
- Dos estados construidos manualmente con la misma lista o mundo, dos controladores que reciben el mismo motor o clientes con referencias a organismos pueden observar mutaciones ajenas. El contrato de identidad conserva esos alias.

Antes de múltiples planetas deben tener propietario explícito los recursos, relojes, flujos aleatorios, catálogos, canales de salida e identificadores de mundo. Deben definirse cruces entre mundos, límites de concurrencia y reproducibilidad. No se implementó comunicación ni ejecución paralela.

## Estado tras 8.1.7.2

Los defectos históricos anteriores se reproducen en sus respectivas bases. [#20](TEMPORAL_AUTHORITY.md) impide el avance parcial de relojes y [#19](GENETIC_CATALOG_IMMUTABILITY.md) protege los órdenes compartidos incluso ante conversiones públicas. No se aíslan referencias cedidas explícitamente entre motores y no se garantiza ejecución concurrente.
