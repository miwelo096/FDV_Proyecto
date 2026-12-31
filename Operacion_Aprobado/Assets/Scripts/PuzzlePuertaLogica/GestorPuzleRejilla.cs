using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class GestorPuzleRejilla : MonoBehaviour
{
    public static DatosNivelLogico NivelPendiente;

    [Header("Configuración y Prefab")]
    [SerializeField] private DatosNivelLogico nivelActual;
    [SerializeField] private float espaciadoCelda = 1.5f;
    [SerializeField] private float radioConexion = 0.45f;
    [SerializeField] private NodoRejilla prefabNodo;
    [SerializeField] private Material materialLinea; 

    private Dictionary<Vector2Int, NodoRejilla> mapaNodos = new Dictionary<Vector2Int, NodoRejilla>();
    private NodoRejilla nodoCerradura;
    [SerializeField] private Camera camaraPrincipal;
    private bool completado;

    private NodoRejilla nodoSeleccionado;
    private Dictionary<Collider2D, TipoNodo> opcionesActivas = new Dictionary<Collider2D, TipoNodo>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ReiniciarEstado()
    {
        NivelPendiente = null;
    }

    private void Start()
    {
        // El tablero y su cámara están separados del mapa al cargar la escena aditivamente.
        if (camaraPrincipal == null) camaraPrincipal = Camera.main;
        // Los cambios de chips solo pertenecen a este intento.
        DatosNivelLogico datos = NivelPendiente != null ? NivelPendiente : nivelActual;
        NivelPendiente = null;
        nivelActual = Instantiate(datos);
        if (materialLinea == null) materialLinea = new Material(Shader.Find("Sprites/Default"));
        CargarNivel(nivelActual);
    }

    private void Update()
    {
        if (completado || PauseMenu.IsPaused || InputManager.PausaPulsadaEsteFrame) return;
        if (Pointer.current == null || !Pointer.current.press.wasPressedThisFrame) return;

        Vector2 posicionPantalla = Pointer.current.position.ReadValue();
        Ray rayo = camaraPrincipal.ScreenPointToRay(posicionPantalla);
        RaycastHit2D[] impactos = Physics2D.GetRayIntersectionAll(rayo);

        // 1. Priorizar clic en opciones emergentes (intercambiar chip actual por el elegido)
        foreach (var hit in impactos)
        {
            if (hit.collider != null && opcionesActivas.TryGetValue(hit.collider, out TipoNodo tipoElegido))
            {
                if (nodoSeleccionado != null)
                {
                    TipoNodo tipoAnterior = nodoSeleccionado.Configuracion.tipoNodo;
                    if (tipoAnterior != tipoElegido)
                    {
                        nivelActual.chipsDisponibles.Remove(tipoElegido);
                        nivelActual.chipsDisponibles.Add(tipoAnterior);
                        nodoSeleccionado.CambiarTipoPuerta(tipoElegido);
                    }
                }
                CerrarSelectorChips();
                return;
            }
        }

        // 2. Clic en nodos de la rejilla
        foreach (var hit in impactos)
        {
            if (hit.collider != null && hit.collider.TryGetComponent(out NodoRejilla nodo))
            {
                if (nodo == nodoSeleccionado)
                {
                    CerrarSelectorChips();
                }
                else
                {
                    CerrarSelectorChips();
                    nodo.Interactuar();
                }
                return;
            }
        }

        // 3. Clic en espacio vacío
        CerrarSelectorChips();
    }

    public void AbrirSelectorChips(NodoRejilla nodoObjetivo)
    {
        CerrarSelectorChips();

        var chips = nivelActual.chipsDisponibles;
        if (chips == null || chips.Count == 0) return;

        nodoSeleccionado = nodoObjetivo;

        float separacion = 0.85f;
        float anchoTotal = (chips.Count - 1) * separacion;
        Vector3 basePos = nodoObjetivo.transform.position + new Vector3(-anchoTotal * 0.5f, 0.95f, 0f);

        for (int i = 0; i < chips.Count; i++)
        {
            Vector3 posOpcion = basePos + new Vector3(i * separacion, 0f, 0f);
            NodoRejilla opcion = Instantiate(prefabNodo, posOpcion, Quaternion.identity, transform);
            opcion.name = $"Opcion_{chips[i]}";
            opcion.transform.localScale = Vector3.one * 0.75f;
            opcion.ConfigurarComoOpcion(chips[i], materialLinea);

            opcionesActivas[opcion.GetComponent<Collider2D>()] = chips[i];
        }
    }

    public void CerrarSelectorChips()
    {
        foreach (var col in opcionesActivas.Keys)
        {
            if (col != null) Destroy(col.gameObject);
        }
        opcionesActivas.Clear();
        nodoSeleccionado = null;
    }

    public void CargarNivel(DatosNivelLogico datos)
    {
        CerrarSelectorChips();
        foreach (Transform hijo in transform) Destroy(hijo.gameObject);
        mapaNodos.Clear();

        // 1. Instanciar nodos
        foreach (var cfg in datos.nodos)
        {
            Vector3 posicion = transform.position + new Vector3(cfg.posicionRejilla.x * espaciadoCelda, cfg.posicionRejilla.y * espaciadoCelda, 0);
            NodoRejilla nodo = Instantiate(prefabNodo, posicion, Quaternion.identity, transform);
            nodo.name = $"{cfg.tipoNodo}_{cfg.posicionRejilla.x}_{cfg.posicionRejilla.y}";
            nodo.Inicializar(cfg, this, materialLinea);

            mapaNodos[cfg.posicionRejilla] = nodo;
            if (cfg.tipoNodo == TipoNodo.Cerradura) nodoCerradura = nodo;
        }

        // 2. Generar cables ortogonales y vincular eventos
        foreach (var cfg in datos.nodos)
        {
            NodoRejilla nodoDestino = mapaNodos[cfg.posicionRejilla];
            List<NodoRejilla> nodosEntrada = new List<NodoRejilla>();
            int totalEntradas = cfg.coordenadasEntrada.Count;

            for (int i = 0; i < totalEntradas; i++)
            {
                if (mapaNodos.TryGetValue(cfg.coordenadasEntrada[i], out NodoRejilla nodoOrigen))
                {
                    nodosEntrada.Add(nodoOrigen);
                    Vector3 inicio = nodoOrigen.transform.position + new Vector3(radioConexion, 0f, 0f);

                    float desfaseY = totalEntradas > 1 ? 0.2f - (i * (0.4f / (totalEntradas - 1))) : 0f;
                    Vector3 fin = nodoDestino.transform.position + new Vector3(-radioConexion, desfaseY, 0f);

                    CrearCableVisual(nodoOrigen, inicio, fin);
                }
            }
            nodoDestino.VincularEntradas(nodosEntrada);
        }

        // 3. Propagar señales iniciales ya activas
        foreach (var nodo in mapaNodos.Values)
        {
            if (nodo.Configuracion.tipoNodo == TipoNodo.FuenteEnergia || nodo.Configuracion.tipoNodo == TipoNodo.Interruptor)
            {
                nodo.Evaluar();
            }
        }

        if (nodoCerradura != null && nodoCerradura.EstadoActual)
        {
            Debug.LogWarning($"[Aviso de Nivel] El nivel {datos.name} inicia con la cerradura ya desbloqueada.");
        }
    }

    private void CrearCableVisual(NodoRejilla nodoOrigen, Vector3 inicio, Vector3 fin)
    {
        GameObject objCable = new GameObject("Cable");
        objCable.transform.SetParent(transform, false);
        LineRenderer linea = objCable.AddComponent<LineRenderer>();

        linea.startWidth = linea.endWidth = 0.08f;
        linea.numCornerVertices = 2;
        linea.numCapVertices = 2;
        linea.sortingOrder = 0;
        linea.material = materialLinea;

        // Giro vertical a horizontal justo antes de entrar al puerto de destino
        float margenEntrada = 0.25f;
        float xGiro = (fin.x - inicio.x > margenEntrada)
            ? fin.x - margenEntrada
            : Mathf.Lerp(inicio.x, fin.x, 0.75f);

        if (Mathf.Approximately(inicio.y, fin.y))
        {
            linea.positionCount = 2;
            linea.SetPosition(0, inicio);
            linea.SetPosition(1, fin);
        }
        else
        {
            linea.positionCount = 4;
            linea.SetPosition(0, inicio);
            linea.SetPosition(1, new Vector3(xGiro, inicio.y, 0f));
            linea.SetPosition(2, new Vector3(xGiro, fin.y, 0f));
            linea.SetPosition(3, fin);
        }

        System.Action<bool> actualizarColor = activo =>
        {
            Color c = activo ? Color.cyan : new Color(0.25f, 0.25f, 0.25f);
            linea.startColor = linea.endColor = c;
        };

        nodoOrigen.AlCambiarEstado += actualizarColor;
        actualizarColor(nodoOrigen.EstadoActual);
    }

    public void ComprobarVictoria()
    {
        if (completado || nodoCerradura == null || !nodoCerradura.EstadoActual) return;
        Debug.Log("¡Puerta electrónica desbloqueada!");
        if (!GameManager.InPuzzle) return;

        completado = true;
        Puerta.CompletarCircuito();
        GameManager.PuzzleCompletado(gameObject.scene, 1f);
        StartCoroutine(VolverAlNivel());
    }

    private System.Collections.IEnumerator VolverAlNivel()
    {
        yield return new WaitForSecondsRealtime(1f);
        while (PauseMenu.IsPaused || InputManager.PausaPulsadaEsteFrame) yield return null;
        GameManager.SalirPuzzle(gameObject.scene, () => GameManager.DialogoTrasPuzzle());
    }
}