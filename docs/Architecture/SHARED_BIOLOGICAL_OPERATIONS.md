# Cinco extracciones y sus límites

El estado de 8.1.3 ya encapsulaba las escrituras estructurales. Se comparte ahora el código que las invoca. Cada fila corresponde a un método privado estático en SimulationEngine. La columna final identifica las llamadas tras los cambios.

| Commit | Método | Decisión | Sitios |
|---|---|---|---|
| 3b85bb8 | AddNewbornsAndRegisterDeaths | Las dos ramas anexaban y recorrían sin observaciones intermedias. Se deja fuera la captura de padres. | 900, 2968 |
| d8d0004 | ReplaceWithSurvivors | El mismo filtro inmediato y balance cabe después de las bajas regionales. | 950, 2975 |
| f43ac98 | RegisterDeaths | El recorrido temprano coincide con el tardío ya compartido. Se reutiliza el cuerpo en dos momentos. | 371 y dentro de la incorporación |
| a40e6a0 | RefreshSpecies | Detect y ReplaceDetectedSpecies son contiguos. La condición y la historia permanecen visibles en cada ruta. | 1009, 2990 |
| 31f0e76 | Reproduce | Los dos sitios delegaban en el mismo sistema y tomaban Count antes de observar. Se pasan los escalares evaluados por cada llamador y se devuelve una tupla de valor. | 757, 2955 |

No hay servicios ni dependencias de proyecto nuevos o eliminados. Worldd y los sistemas recibidos ya pertenecían al flujo. Ningún auxiliar guarda estado, consulta el modo o construye otro generador. Quedan duplicadas las decisiones de censo, coordinación de la historia, cálculo de extinción y partes del ensamblaje de resultados. Combinar esas ramas exigiría separar primero la presentación y las lecturas temporales propias de los dos contratos. La caza necesita su propio registro inmediato.

Para una regla inherente a una transición de la tabla basta un cuerpo. Para una regla entre transiciones hay que verificar ambos llamadores y las observaciones que los separan.
