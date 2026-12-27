using UnityEngine;

public class Puerta : MonoBehaviour, IInteractuable
{
    [SerializeField]
    private GameObject _canvasInteraccion;
    private enum Acceso { Llave, SalaReuniones, Logica }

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
        if (acceso == Acceso.Logica)
        {
            GameManager.EntrarPuzzle(Constantes.ESCENALOGICA);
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


    public static Puerta BuscarLogica()
    {
        foreach (Puerta puerta in FindObjectsByType<Puerta>(FindObjectsInactive.Include))
            if (puerta.acceso == Acceso.Logica) return puerta;
        return null;
    }

    public void DesbloquearLogica()
    {
        if (acceso == Acceso.Logica) AbrirPuerta();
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
