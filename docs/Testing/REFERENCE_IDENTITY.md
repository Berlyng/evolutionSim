# Identidad de referencias

StateOwnershipTests distingue la referencia pública heredada de la vista obtenida mediante AsReadOnly.

| Operación | Lista pública heredada | Adaptador vivo |
|---|---|---|
| Constructor | Se conserva la referencia entregada, también para el mundo. | Mismos elementos en el mismo orden. |
| Altas | La lista previa recibe las crías al final. | Se refleja la modificación. |
| Filtrado | El motor crea la lista de vivos en el orden anterior y la sustituye, incluso si nadie muere. | El mismo adaptador ve el reemplazo. |
| Detección | La lista cambia cuando corresponde el censo. | La próxima lectura ve el censo vigente. |
| Setter público | Se instala la referencia del llamador, sin copiar ni validar de forma nueva. | Un enumerador ya iniciado mantiene su lista original. |
| Reset estándar | Nuevo motor y estado. | Una vista retenida sigue vinculada al anterior. |

Se prueban listas vacías, un individuo, regiones sin población, orden inverso, alias de entrada, mutación externa, retroceso rechazado y terminal por límite. El adaptador no implementa IList genérica ni no genérica. Cada elemento sigue siendo la instancia original y puede exponer operaciones individuales. No equivale a una instantánea inmutable.
