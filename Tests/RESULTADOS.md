# Pruebas unitarias de GameAsserts

Ejecución: 4 de diciembre de 2026, sobre los scripts del commit d34e29c.
Entorno: Windows, Unity 6000.6.0f1; compilación con Roslyn y ejecución con Mono
fuera del Editor. Se utiliza el código real de GameAsserts y Player, sin dobles
de sus implementaciones. No se modifican los scripts del juego.

| Código | Casos | Resultado |
| --- | --- | --- |
| UT-01 | Referencia nula: debe producir AssertionException. | 1/1 aprobado |
| UT-02 | Valor positivo aceptado; cero y negativo rechazados. | 3/3 aprobados |
| UT-03 | Interior y dos extremos aceptados; valores exteriores rechazados. | 5/5 aprobados |
| UT-04 | Array con elementos aceptado; vacío y nulo rechazados. | 3/3 aprobados |
| UT-05 | Estado esperado aceptado y estado distinto rechazado para cada uno de los cuatro estados. | 8/8 aprobados |
| UT-06 | Estado permitido aceptado y estado prohibido rechazado para cada uno de los cuatro estados. | 8/8 aprobados |
| **Total** | **28 casos** | **28 aprobados, 0 fallidos** |

El registro individual está en [resultado.txt](resultado.txt).

## Control del ejecutor

Al recompilar temporalmente sin UNITY_ASSERTIONS, 15 casos fallaron y el ejecutor
devolvió código 1. Al restaurar las aserciones, los 28 casos aprobaron con código 0.
Este control comprueba que las entradas incorrectas no se dan por válidas si se
desactivan las validaciones.

## Alcance

Se comprueban las seis funciones de GameAsserts. La prueba de referencias cubre
la referencia nula; no crea objetos nativos de Unity. La batería no acredita
el comportamiento de inventario, guardado, IA, físicas o interfaz en una partida.
No se ejecutó Play ni se generó una build del juego.
