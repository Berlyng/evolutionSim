# Inventario para una futura reanudación

| Clase | Información | Cobertura de SimulationState | Requisito futuro |
|---|---|---|---|
| Biológica indispensable | Población ordenada, identidad, padres, edad, energía, reproducción, posición, genoma, loci y parámetros individuales | Referencias presentes, sin contrato de restauración | Conservar valores exactos y orden, resolver enlaces e IDs ausentes. |
| Ambiental indispensable | Regiones, parches, conexiones, biomasas, raíces, semillas, capacidades, clima y carroña | Mundo visible, faltan perfiles y anomalías del sistema y depósitos externos | Reconstruir topología y reservas, distinguir estado intra e interciclo. |
| Evolutiva | Núcleos, candidatos, secuencia de IDs, asignaciones y censo publicado | Sólo censo publicado | Restaurar detector completo, incluida continuidad temporal. |
| Temporal | Ciclo del mundo y del estado, límite, modo, pausa y control | Dos relojes visibles, configuración y controlador externos | Preservar ambos sin inferir uno del otro. |
| Aleatoria | Tres flujos y sus consumidores, semilla, evolución interna y GUID | No incluidos como estado reanudable | Exigir estrategia validada para cada flujo. |
| Histórica | Linajes, últimas detecciones, especies vivas previas, registros y eventos | Fuera del estado | Conservar memoria interna y referencias por ID. |
| Estadística | Inmigrantes, rachas, episodios, recuperación, acumuladores de campaña | Externos | Necesarios para equivalencia de diagnóstico y salida. |
| Derivable | Resúmenes, filogenia construida, fenotipo y morfología calculables | Parcial | Recalcular sólo bajo idéntico contexto, versión y precisión. |
| Presentación | Último DTO, salida, posiciones en informes, cultura | Externos | Distinguir continuación visual y científica. Evitar duplicar filas. |
| Dependencias | Catálogos, runtime, versión, configuración efectiva, límites y perfiles | Externos | Versionar o validar equivalencia. No serializar servicios ni vistas vivas. |
