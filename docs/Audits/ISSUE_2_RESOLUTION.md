# Resolución propuesta de #2

[Contrato matemático y compatibilidad](../Science/EMPTY_POPULATION_STATISTICS.md) · [Reproducción y casos](../Testing/NUMERICAL_INTEGRITY.md)

En 556b9bd, Capture dividía por la cantidad de individuos sin distinguir la lista vacía. Se devuelve una instantánea explícita tras medir las plantas cuando el tamaño es cero. Los eventos, recursos y consumo se conservan. La estructura del DTO y el formato de exportación no cambian.

En b690786 se compilaron solución Release, WPF y Observe. Las 116 pruebas pasaron, incluidas las cinco largas con 25 puntos oficiales. En C100 con semilla 42, frente a 556b9bd se registraron 42 y 10 diferencias de #12 en normal y rápido. Frente a 5268ac2 fueron 41 y 10. El control independiente 98765 con límite 1600 produjo 1971 organismos (369, 917, 685) y dos especies, con 685 y 701 diferencias de #12 respectivamente. No cambiaron la biología, el texto ni los CSV correspondientes. No se alteró la detección de especies al extinguirse una población.
