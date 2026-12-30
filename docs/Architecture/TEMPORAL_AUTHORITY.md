# Autoridad temporal · 8.1.7.1

SimulationEngine.Step autoriza un ciclo cuando CanStep indica población y margen. Worldd.Cycle almacena el único índice. SimulationState.CurrentCycle y la vista lo consultan. La fábrica crea C0, el controlador delega en Step y Reset crea otra instancia. Runner, WPF, experimentos y Observe no necesitan escribir relojes.

En 5268ac2 Step adelantaba CurrentCycle antes del clima. El mundo seguía en C hasta que crecían las plantas. Ningún consumidor interno entre ambos puntos requería leer el contador adelantado. Se conserva el argumento local C+1 para el clima y el orden de capturas y sorteos. StepStages.AdvanceEnvironment llama a AdvanceSimulationCycle en el mismo sitio que antes. No se impone una comprobación a mitad del ciclo.

Se descartó retirar AdvanceTo para conservar la firma. Mantener dos contadores con validaciones volvería a permitir divergencias. AdvanceTo(C) es idempotente. Cualquier otro índice lanza InvalidOperationException antes de escribir, sin trabajo oculto. El avance público de un Worldd independiente sigue funcionando. El constructor de SimulationState requiere mundo no nulo, adopta su ciclo si ya avanzó y vincula permanentemente el mundo. Desde entonces Worldd.AdvanceCycle también lanza InvalidOperationException antes del crecimiento. No hay desvinculación automática. Quien necesite progresar debe usar Step o Start y Tick, comprobando CanStep.

El contrato se refiere a fronteras estables y rechazos públicos. No aporta transacciones ante excepciones internas, seguridad entre hilos ni independencia si se comparten objetos manualmente. Para 8.2 aún falta un calendario de eventos, unidades físicas, reglas para mundos sin organismos y coordinación entre escalas.
