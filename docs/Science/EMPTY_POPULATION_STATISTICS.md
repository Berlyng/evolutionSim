# Estadísticas de una población vacía

El denominador de Capture es el tamaño de la lista recibida. El llamador debe entregar la muestra que pretende medir. No se filtran elementos adicionales. La media Σx/N y la varianza poblacional Σx²/N − media² carecen de definición cuando N es cero. Tampoco existen extremos ni generación máxima de una colección vacía.

SimulationSnapshot tiene propiedades numéricas no anulables. Se conserva la convención usada por las medias regionales de SimulationEngine. Population igual a cero identifica ausencia y acompaña a ceros finitos en medias, desviaciones y extremos individuales. Por ejemplo, AverageAge igual a cero con cuatro fundadores sí corresponde a una edad observada. Sin fundadores es únicamente un marcador. Al combinar series debe excluirse la muestra vacía del cálculo de medias y mantener los eventos.

El único recuento necesariamente nulo es el de individuos presentes. Cycle, Births, Deaths, recursos de plantas, raíces y semillas y PlantsConsumed conservan los datos suministrados. Una extinción puede tener muertes positivas y parches con alimento. No se altera el significado de los contadores de eventos.

Antes, 0/0 generaba 13 medias y tres desviaciones NaN. Seis extremos conservaban double.MaxValue o double.MinValue. Ahora una rama local antes de acumular devuelve una instantánea sin esos valores artificiales. La generación máxima ya valía cero. Los datos válidos no vacíos conservan todas las operaciones, incluso su orden de suma. No se sustituyen errores numéricos reales, por ejemplo energía NaN en un organismo o consumo infinito introducido por el llamador.

## Límites

Capture no calcula porcentajes, tasas de mortalidad ni tasas de nacimiento. Devuelve eventos absolutos. El DTO de Step se construye aparte. En SimulationEngine las medias regionales, de generación y distancias se condicionan a tener datos. RegionalTraitVariationCalculator y GeneticDistanceBreakdownCalculator tratan listas vacías. La observación de cohortes y los cálculos de especies tienen denominadores propios. No se redefine la distancia entre poblaciones ausentes, no se fuerza una diversidad nula y no se infieren especies vivas a partir del último censo. Los contratos de grupos, aislamiento, historia y CSV siguen fuera de #2.

Guardar Population junto con las estadísticas permite conservar la distinción sin recurrir a literales no estándar de JSON. Un esquema futuro podría declarar campos anulables mediante migración explícita. Un consumidor que antes buscaba NaN debe ahora consultar Population.
