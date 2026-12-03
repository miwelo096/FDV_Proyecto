using UnityEngine;

public class GuardadoMenu : MonoBehaviour
{
    [SerializeField] private GameObject interfazGuardado;
    public static bool IsPuntoGuardadoOpen { get; private set; }




    void Awake()
    {
        IsPuntoGuardadoOpen = false;

        GameAsserts.IsValidReference(interfazGuardado, $"interfazGuardado ({name})");

        interfazGuardado.SetActive(false);
    }



    void OnEnable()
    {
        InputManager.OnClosePressed += CerrarInterfazGuardado;
        InterfazGuardado.OnCloseGuardado += CerrarInterfazGuardado;
    }

    void OnDisable()
    {
        InputManager.OnClosePressed -= CerrarInterfazGuardado;
        InterfazGuardado.OnCloseGuardado -= CerrarInterfazGuardado;
    }



    public void AlternarInterfazGuardado()
    {
        if (!IsPuntoGuardadoOpen)
        {
            AbrirInterfazGuardado();
        }
        else
        {
            CerrarInterfazGuardado();
        }
    }


    void AbrirInterfazGuardado()
    {
        if (interfazGuardado == null) return;

        IsPuntoGuardadoOpen = true;
        interfazGuardado.SetActive(true);
    }


    void CerrarInterfazGuardado()
    {
        if (interfazGuardado == null) return;

        IsPuntoGuardadoOpen = false;
        interfazGuardado.SetActive(false);
    }
}
