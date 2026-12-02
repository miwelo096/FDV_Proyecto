# FDV_Proyecto

Prototipo de sigilo en Unity **6000.6.0f1**, con el nuevo Input System.

[Demo publicada en UnityPlay](https://play-prod.struckd.com/api/v1/games/game/560acaf0-e5c8-47e8-a133-384cfe3d9091/build/latest/frame)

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
esconderse. Las paredes y las mesas bloquean la visión de los enemigos.

La pausa, los puzzles y el menú de guardado bloquean el movimiento del mundo y
el daño. El tiempo global continúa avanzando; cada mecánica respeta ese bloqueo.

## Vidas, guardado y carga

El jugador comienza con **tres vidas**. El contacto continuado con un enemigo
puede quitar otra vida al terminar la invulnerabilidad. Al perder las tres,
se reinicia la misma escena desde su posición e inventario iniciales.

Los puntos de guardado permiten crear hasta **cinco partidas** o sobrescribir
una existente. Se puede cargar desde el menú inicial o desde la pausa. La carga
recarga la escena del guardado y restaura posición, vidas, postura, inventario
y los recogibles registrados. Un fallo de escritura mantiene el guardado
anterior y permite volver a intentarlo.

Los objetos soltados por el jugador no se conservan en el guardado. Tampoco se
almacena el progreso de puertas o puzzles. LevelScene permite abrir Eduroam
mediante el móvil; las hojas de otros puzzles se prueban en las escenas de
pruebas.

## Regresión manual pendiente

Esta lista debe comprobarse en Play y después en un ejecutable de Windows:

- [ ] InicioScene muestra el menú; Start abre LevelScene y Load abre la escena del guardado.
- [ ] SampleScene y testScene arrancan directamente con una sola instancia de cada servicio, sin referencias de menús ausentes.
- [ ] Recoger diez objetos, rechazar el undécimo, seleccionar, consumir, soltar y recuperar objetos conserva el inventario.
- [ ] Preparar, cancelar y confirmar lanzamientos respeta la UI y consume un único objeto.
- [ ] Pausar durante movimiento, deslizamiento, persecución y contacto con un enemigo detiene el mundo y el daño; al reanudar se conserva la invulnerabilidad restante.
- [ ] Abrir, resolver y cancelar puzzles conserva posición, inventario y vidas; salir al menú o cargar desde un puzzle permite moverse en la siguiente partida.
- [ ] El enemigo patrulla, espera, persigue al jugador y recupera el waypoint más cercano al perderlo; las paredes y mesas bloquean la visión.
- [ ] Guardar, recoger otro objeto y cargar en la misma escena restaura suelo e inventario según el guardado; morir y volver a guardar no arrastra recogibles del intento anterior.
- [ ] El límite de cinco guardados, una sobrescritura, un JSON corrupto y un fallo de escritura se gestionan sin perder guardados válidos.
- [ ] Draco comienza desordenado, pausa su animación y se cierra una sola vez, incluso si se pausa durante la espera final.
- [ ] Eduroam acepta un único envío mientras comprueba; VPN y el terminal de Triqui conservan sus controles y validan sus referencias.
- [ ] El ejecutable de Windows arranca en el menú y mantiene una interfaz utilizable con distintos tamaños de ventana.
