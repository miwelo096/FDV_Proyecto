using UnityEngine;

public class PuntoGuardado : MonoBehaviour, IInteractuable
{
    [Header("Interacción Visual")]
    [SerializeField] private GameObject _canvasInteraccion;

    [SerializeField] private GuardadoMenu guardadoMenu;



    void Awake()
    {
        if (_canvasInteraccion != false) _canvasInteraccion.SetActive(false);
        GameAsserts.IsValidReference(guardadoMenu, $"guardadoMenu ({name})");
    }


    public void Interactuar()
    {
        if (_canvasInteraccion == null) return;
        if (guardadoMenu == null) return;

        guardadoMenu.AlternarInterfazGuardado();
    }


    /// <summary>
    /// get: Obtiene el canvas que aparece para interactuar.
    /// </summary>
    public GameObject canvasInteraccion
    {
        get { return _canvasInteraccion; }
    }
}
