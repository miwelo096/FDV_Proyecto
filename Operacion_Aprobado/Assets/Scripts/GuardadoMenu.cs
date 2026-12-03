using UnityEngine;

public class GuardadoMenu : MonoBehaviour
{
    [SerializeField] private GameObject interfazGuardado;
    public static bool IsPuntoGuardadoOpen { get; private set; }
    private bool interfazAbierta;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ReiniciarEstado()
    {
        IsPuntoGuardadoOpen = false;
    }

    private void Awake()
    {
        if (interfazGuardado == null)
        {
            Debug.LogError("GuardadoMenu: falta la interfaz de guardado.", this);
            enabled = false;
            return;
        }
        interfazGuardado.SetActive(false);
    }

    private void OnEnable()
    {
        InputManager.OnClosePressed += CerrarInterfazGuardado;
        InterfazGuardado.OnCloseGuardado += CerrarInterfazGuardado;
    }

    private void OnDisable()
    {
        InputManager.OnClosePressed -= CerrarInterfazGuardado;
        InterfazGuardado.OnCloseGuardado -= CerrarInterfazGuardado;
        CerrarInterfazGuardado();
    }

    public void AlternarInterfazGuardado()
    {
        if (!isActiveAndEnabled) return;
        if (interfazAbierta)
            CerrarInterfazGuardado();
        else
            AbrirInterfazGuardado();
    }

    private void AbrirInterfazGuardado()
    {
        if (GameManager.JuegoBloqueado) return;
        if (interfazGuardado == null || SaveManager.Instance == null)
        {
            Debug.LogError("GuardadoMenu: faltan la interfaz o un SaveManager activo.", this);
            return;
        }

        interfazAbierta = true;
        IsPuntoGuardadoOpen = true;
        interfazGuardado.SetActive(true);
        GameManager.AplicarEstadoGlobal();
    }

    private void CerrarInterfazGuardado()
    {
        if (!interfazAbierta) return;
        interfazAbierta = false;
        IsPuntoGuardadoOpen = false;
        if (interfazGuardado != null) interfazGuardado.SetActive(false);
        GameManager.AplicarEstadoGlobal();
    }
}
