# FDV_Proyecto

Prototipo de sigilo en Unity **6000.6.0f1**, con el nuevo Input System.

[Demo publicada en UnityPlay]([https://play-prod.struckd.com/api/v1/games/game/560acaf0-e5c8-47e8-a133-384cfe3d9091/build/latest/frame](https://play.unity.com/en/games/9a0944f5-1acb-4ee7-846d-b51273f6dfe6/operacion-aprobado-iteracion-3))

## Abrir el proyecto

Abre la carpeta **Operacion_Aprobado** desde Unity Hub. El flujo de la partida es
**InicioScene → LevelScene**: el menú ofrece iniciar partida o cargar un guardado.

En la lista de escenas de la build deben permanecer habilitadas, en este orden:
InicioScene, LevelScene, PuzzleDracoScene, VPNScene, EduroamScene, SampleScene,
testScene y EscenaDePruebas. Las escenas de pruebas siguen habilitadas para poder
recargarlas por nombre al morir o cargar una partida. TriquiScene queda fuera de
la build y se conserva para pruebas aisladas en el Editor.

SampleScene y testScene permiten pruebas directas y comparten el prefab
**Servicios**, con SaveManager y ObjetoDataBase. Los servicios y los gestores de
interfaz deben estar fuera de MainGameRoot.

## Controles

| Acción | Control |
| --- | --- |
| Moverse | WASD o flechas |
| Alternar agachado | Shift izquierdo |
| Alternar carrera | Espacio |
| Preparar un objeto lanzable del inventario | Q |
| Confirmar el lanzamiento preparado | Botón izquierdo del ratón |
| Cancelar el lanzamiento preparado | Botón derecho del ratón |
| Interactuar con puertas, hojas y puntos de guardado | E |
| Pausar o reanudar | ESC |
| Cerrar el menú del punto de guardado | ESC |

El inventario se consulta desde la pausa. Seleccionar un objeto muestra su
descripción y las acciones disponibles. Agacharse mientras se corre y hay
movimiento inicia un deslizamiento; debajo de una mesa el jugador puede
esconderse. Las paredes bloquean la visión de los enemigos. El enemigo puede
ver al jugador al otro lado de una mesa; solo queda oculto cuando se esconde
debajo de ella.

La pausa, los puzzles y el menú de guardado bloquean el movimiento del mundo y
el daño. El tiempo global continúa avanzando; cada mecánica respeta ese bloqueo.

## Ruido y enemigos

El círculo alrededor del jugador indica el alcance del ruido al correr. Se
emite ruido mientras está en modo carrera y se mueve; caminar, agacharse o
permanecer quieto no emite esos pasos. Los enemigos dentro del círculo se
alertan aunque estén mirando en otra dirección. El alcance se obtiene del
CircleCollider2D de la burbuja, con su escala real (radio actual: 3 unidades).

Los objetos lanzados alertan una sola vez al impactar o agotarse su tiempo de
vida. Su círculo visible define el alcance del ruido. El enemigo se dirige
hacia el origen oído a velocidad de persecución y muestra sus líneas de visión
en rojo. La visión del jugador tiene prioridad sobre el ruido; al terminar de
acudir al último punto oído, recupera el waypoint más cercano. El ruido se
comprueba por proximidad, sin exigir línea de visión.

La pausa, los puzzles y el menú de guardado suspenden tanto la emisión de ruido
como el movimiento del enemigo.

## Vidas, guardado y carga

El jugador comienza con **tres vidas**. El contacto continuado con un enemigo
puede quitar otra vida al terminar la invulnerabilidad. Al perder las tres,
se reinicia la misma escena desde su posición e inventario iniciales.

Los puntos de guardado permiten crear hasta **cinco partidas** o sobrescribir
una existente. Los puntos de cada escena comparten una única interfaz de
guardado, que se cierra con ESC. Se puede cargar desde el menú inicial o desde la pausa. La carga
recarga la escena del guardado y restaura posición, vidas, postura, inventario
y los recogibles registrados. Un fallo de escritura mantiene el guardado
anterior y permite volver a intentarlo.

Los objetos soltados por el jugador no se conservan en el guardado. Tampoco se
almacena el progreso de puertas o puzzles. LevelScene permite abrir Eduroam
mediante el móvil; las hojas de otros puzzles se prueban en las escenas de
pruebas.

## Pruebas unitarias

Desde la raíz del repositorio, en Windows:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File Tests/Run-Tests.ps1
```

El proyecto debe haberse importado con Unity 6000.6.0f1 para disponer de sus
referencias de compilación. Si Unity está en otra ubicación, pasa `-UnityEditor`
con la ruta de su carpeta `Editor`.

El script recompila los scripts actuales y ejecuta 28 casos de GameAsserts con
Roslyn y Mono incluidos en Unity, sin abrir el Editor, usar Play ni generar una
build del juego. Comprueba referencias nulas, valores positivos, límites
inclusivos, arrays y estados del jugador. Los fallos de aserción esperados se
consideran resultados correctos; cualquier otro fallo devuelve un código de error.

El resultado esperado es `28/28 aprobadas; 0 fallidas`. Cada ejecución deja su
registro en `Tests/Results/results.txt`. El resumen de la ejecución registrada
está en [Tests/RESULTADOS.md](Tests/RESULTADOS.md). Estas pruebas cubren las
utilidades de validación, no el comportamiento completo de las escenas.

## Regresión manual pendiente

Esta lista debe comprobarse en Play y después en un ejecutable de Windows:

- [ ] InicioScene muestra el menú; Start abre LevelScene y Load abre la escena del guardado.
- [ ] SampleScene y testScene arrancan directamente con una sola instancia de cada servicio, sin referencias de menús ausentes.
- [ ] Recoger diez objetos, rechazar el undécimo, seleccionar, consumir, soltar y recuperar objetos conserva el inventario.
- [ ] Preparar, cancelar y confirmar lanzamientos respeta la UI y consume un único objeto.
- [ ] Pausar durante movimiento, deslizamiento, persecución y contacto con un enemigo detiene el mundo y el daño; al reanudar se conserva la invulnerabilidad restante.
- [ ] Abrir, resolver y cancelar puzzles conserva posición, inventario y vidas; salir al menú o cargar desde un puzzle permite moverse en la siguiente partida.
- [ ] El enemigo patrulla, espera, persigue al jugador y recupera el waypoint más cercano al perderlo; las paredes bloquean la visión. Puede ver al jugador al otro lado de una mesa, pero no cuando se esconde debajo.
- [ ] Correr dentro del alcance del círculo alerta a un enemigo que mira en otra dirección, incluso si ya estaba dentro al empezar a correr; fuera del círculo, quieto, caminando y agachado no se emiten esos pasos.
- [ ] El impacto de un objeto atrae hacia ese punto solo a los enemigos en alcance; la visión tiene prioridad y la pausa, los puzzles y el guardado suspenden la respuesta al ruido.
- [ ] Guardar, recoger otro objeto y cargar en la misma escena restaura suelo e inventario según el guardado; morir y volver a guardar no arrastra recogibles del intento anterior.
- [ ] El límite de cinco guardados, una sobrescritura, un JSON corrupto y un fallo de escritura se gestionan sin perder guardados válidos.
- [ ] Draco comienza desordenado, pausa su animación y se cierra una sola vez, incluso si se pausa durante la espera final.
- [ ] Eduroam acepta un único envío mientras comprueba; VPN y el terminal de Triqui conservan sus controles y validan sus referencias.
- [ ] El ejecutable de Windows arranca en el menú y mantiene una interfaz utilizable con distintos tamaños de ventana.
