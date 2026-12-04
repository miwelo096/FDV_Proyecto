using UnityEngine;

public class Puerta_VPN : MonoBehaviour, IInteractuable
{
    [SerializeField]
    private GameObject _canvasInteraccion;

    [Header("Configuración de la puerta")]
    public bool estaAbierta = false;

    void Awake()
    {
        if (_canvasInteraccion != null) _canvasInteraccion.SetActive(false);
    }

    public void Interactuar()
    {
        Debug.Log($"[Puerta_VPN] Interactuar -> eduroamConectado = {GameManager.eduroamConectado}, estaAbierta = {estaAbierta}");
        if (estaAbierta) return;

        if (GameManager.eduroamConectado)
        {
            AbrirPuerta();
        }
        else
        {
            Debug.LogWarning("Es necesario conectarse a Eduroam para abrir esta puerta.", this);
        }
    }

    void AbrirPuerta()
    {
        Debug.Log($"[Puerta_VPN] Ejecutando AbrirPuerta() en {name}");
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