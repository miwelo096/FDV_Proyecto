using UnityEngine;

public class Puerta : MonoBehaviour, IInteractuable
{
    public static bool tutorialMostrado;

    [SerializeField]
    private GameObject _canvasInteraccion;
    private enum Acceso { Llave, SalaReuniones, Logica, LogicaVestibulo, Monedas }
    [SerializeField] private RectTransform canvasConfirmacion;
    private ConfirmacionBorrado confirmacion;
    public static Puerta EntradaPendiente { get; private set; }

    private static Puerta logicaEnCurso;
    private bool UsaCircuito => acceso == Acceso.Logica || acceso == Acceso.LogicaVestibulo;

    [Header("Configuración de la puerta")]
    [SerializeField] private Acceso acceso;
    public string idPuertaRequerida;
    [Tooltip("Solo para Acceso = Monedas: ids de las monedas necesarias")]
    public string[] monedasRequeridas = { "DRACoin", "AIRECoin" };
    public bool estaAbierta = false;


    void Awake()
    {
        if (_canvasInteraccion != null) _canvasInteraccion.SetActive(false);
        if (acceso == Acceso.Llave && string.IsNullOrEmpty(idPuertaRequerida))
        {
            Debug.LogError($"No hay idPuertaRequerida ({name})");
        }
    }

    public void Interactuar()
    {
        if (estaAbierta || GameManager.JuegoBloqueado) return;
        if (acceso == Acceso.SalaReuniones)
        {
            if (GameManager.sorpresaAbierta) PreguntarEntrada();
            return;
        }
        if (UsaCircuito)
        {
            GameManager.EntrarPuzzle(Constantes.ESCENALOGICA);
            if (GameManager.InPuzzle) logicaEnCurso = this;
            return;
        }

        Inventario inventarioJugador = FindAnyObjectByType<Inventario>();

        if (acceso == Acceso.Monedas)
        {
            if (inventarioJugador == null)
            {
                Debug.LogError($"No se ha encontrado Inventario ({name})");
                return;
            }
            if (TieneMonedas(inventarioJugador)) AbrirPuerta();
            else
            {
                GestorDialogo.Mostrar(new[]
                {
                    LineaDialogo.Pensamiento("Esta puerta tiene una ranura con dos huecos... Parecen del tamaño de esas monedas tan raras."),
                    LineaDialogo.Tutorial("Necesitas un DRACoin y un AIRECoin para abrir esta puerta.")
                });
            }
            return;
        }

        if (inventarioJugador != null)
        {
            bool tieneLlave = false;
            foreach(Objeto item in inventarioJugador.listaInventario)
            {
                if (item is ObjetoClave clave && clave.id == idPuertaRequerida)
                {
                    tieneLlave = true;
                    break;
                }
            }

            if (tieneLlave)
            {
                AbrirPuerta();
            }
            else if (!tutorialMostrado)
            {
                tutorialMostrado = true;
                GestorDialogo.Mostrar(new[]
                {
                    LineaDialogo.Pensamiento("Esta puerta está cerrada… Tengo que encontrar la llave o, ¿acaso puedo intentar con técnicas de ganzúa?"),
                    LineaDialogo.Tutorial("Algunas puertas solo se abren con la llave, la tendrás que buscar por el edificio. Otras se pueden abrir solucionando algunos puzzles de ganzúa. Ánimo.")
                });
            }
        }
        else
        {
            Debug.LogError($"No se ha encontrado Inventario ({name})");
        }
    }


    private bool TieneMonedas(Inventario inventario)
    {
        if (monedasRequeridas == null) return true;
        foreach (string id in monedasRequeridas)
        {
            bool encontrada = false;
            foreach (Objeto item in inventario.listaInventario)
            {
                if (item is ObjetoMoneda moneda && moneda.id == id)
                {
                    encontrada = true;
                    break;
                }
            }
            if (!encontrada) return false;
        }
        return true;
    }

    private void PreguntarEntrada()
    {
        if (confirmacion == null)
        {
            var prefab = Resources.Load<ConfirmacionBorrado>("ConfirmacionBorrado");
            if (prefab == null || canvasConfirmacion == null)
            {
                Debug.LogError("Falta la interfaz de la sala de reuniones.", this);
                return;
            }
            confirmacion = Instantiate(prefab, canvasConfirmacion, false);
            confirmacion.name = "ConfirmacionSalaReuniones";
            confirmacion.pregunta.text = "¿Quieres entrar a la sala de reuniones?";
            confirmacion.si.onClick.AddListener(ConfirmarEntrada);
            confirmacion.no.onClick.AddListener(CancelarEntrada);
        }

        EntradaPendiente = this;
        confirmacion.gameObject.SetActive(true);
        confirmacion.no.Select();
        GameManager.AplicarEstadoGlobal();
    }

    public void CancelarEntrada()
    {
        if (EntradaPendiente != this) return;
        EntradaPendiente = null;
        if (confirmacion != null) confirmacion.gameObject.SetActive(false);
        GameManager.AplicarEstadoGlobal();
    }

    private void ConfirmarEntrada()
    {
        if (EntradaPendiente != this || !GameManager.sorpresaAbierta) return;
        AbrirPuerta();
        Finales.Cargar(Finales.Tipo.Happy);
    }

    private void OnDisable()
    {
        if (EntradaPendiente == this) CancelarEntrada();
        if (logicaEnCurso == this) logicaEnCurso = null;
    }

    public static void CompletarCircuito()
    {
        if (logicaEnCurso != null) logicaEnCurso.DesbloquearLogica();
    }

    public static Puerta BuscarLogica(bool vestibulo = false)
    {
        Acceso tipo = vestibulo ? Acceso.LogicaVestibulo : Acceso.Logica;
        foreach (Puerta puerta in FindObjectsByType<Puerta>(FindObjectsInactive.Include))
            if (puerta.acceso == tipo) return puerta;
        return null;
    }

    public void DesbloquearLogica()
    {
        if (UsaCircuito) AbrirPuerta();
    }

    void AbrirPuerta()
    {
        estaAbierta = true;
        if (_canvasInteraccion != null) _canvasInteraccion.SetActive(false);

        gameObject.SetActive(false);
    }

    /// <summary>
    /// get: Obtiene el canvas que aparece para interactuar.
    /// </summary>
    public GameObject canvasInteraccion
    {
        get { return _canvasInteraccion; }
    }
}
