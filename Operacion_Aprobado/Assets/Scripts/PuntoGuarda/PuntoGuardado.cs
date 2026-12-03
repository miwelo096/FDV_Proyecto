using UnityEngine;

public class PuntoGuardado : MonoBehaviour, IInteractuable
{
    [Header("Interacción Visual")]
    [SerializeField] private GameObject _canvasInteraccion;
    [SerializeField] private GuardadoMenu guardadoMenu;

    private void Awake()
    {
        if (_canvasInteraccion != null) _canvasInteraccion.SetActive(false);
        if (guardadoMenu == null)
        {
            Debug.LogError("PuntoGuardado: falta asignar el menú de guardado de la escena.", this);
            enabled = false;
        }
    }

    public void Interactuar()
    {
        if (!isActiveAndEnabled || GameManager.JuegoBloqueado || guardadoMenu == null) return;
        guardadoMenu.AlternarInterfazGuardado();
        if (_canvasInteraccion != null) _canvasInteraccion.SetActive(false);
    }

    public GameObject canvasInteraccion => _canvasInteraccion;
}
