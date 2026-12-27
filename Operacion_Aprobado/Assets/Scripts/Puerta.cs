using UnityEngine;

public class Puerta : MonoBehaviour, IInteractuable
{
    [SerializeField]
    private GameObject _canvasInteraccion;
    private enum Acceso { Llave, SalaReuniones, Logica, LogicaVestibulo }
    private static Puerta logicaEnCurso;
    private bool UsaCircuito => acceso == Acceso.Logica || acceso == Acceso.LogicaVestibulo;

    [Header("Configuración de la puerta")]
    [SerializeField] private Acceso acceso;
    public string idPuertaRequerida;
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
            if (!GameManager.sorpresaAbierta) return;
            AbrirPuerta();
            Finales.Cargar(Finales.Tipo.Happy);
            return;
        }
        if (UsaCircuito)
        {
            GameManager.EntrarPuzzle(Constantes.ESCENALOGICA);
            if (GameManager.InPuzzle) logicaEnCurso = this;
            return;
        }

        Inventario inventarioJugador = FindAnyObjectByType<Inventario>();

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
        }
        else
        {
            Debug.LogError($"No se ha encontrado Inventario ({name})");
        }
    }


    private void OnDisable()
    {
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
