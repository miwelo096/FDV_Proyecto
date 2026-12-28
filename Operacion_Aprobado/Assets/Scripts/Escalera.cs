using UnityEngine;

/// <summary>
/// Escalera entre plantas. Al pulsar E carga la otra planta conservando
/// el inventario, las monedas, las vidas y el progreso (ver SaveManager.CambiarDePlanta).
/// </summary>
public class Escalera : MonoBehaviour, IInteractuable
{
    [SerializeField]
    private GameObject _canvasInteraccion;

    [Header("Destino")]
    [SerializeField] private string escenaDestino;
    [Tooltip("Posición (en coordenadas de mundo) en la que aparece el jugador en la otra planta")]
    [SerializeField] private Vector2 posicionLlegada;

    void Awake()
    {
        if (_canvasInteraccion != null) _canvasInteraccion.SetActive(false);
        if (string.IsNullOrWhiteSpace(escenaDestino))
        {
            Debug.LogError($"Escalera: falta escenaDestino ({name})", this);
        }
    }

    public void Interactuar()
    {
        if (GameManager.JuegoBloqueado) return;

        if (SaveManager.Instance == null)
        {
            Debug.LogError("Escalera: falta SaveManager en la escena.", this);
            return;
        }

        SaveManager.Instance.CambiarDePlanta(escenaDestino, posicionLlegada);
    }

    /// <summary>
    /// get: Obtiene el canvas que aparece para interactuar.
    /// </summary>
    public GameObject canvasInteraccion
    {
        get { return _canvasInteraccion; }
    }
}
