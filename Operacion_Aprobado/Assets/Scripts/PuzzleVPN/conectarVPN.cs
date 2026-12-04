using UnityEngine;

public class conectarVPN : MonoBehaviour
{
    [Header("Paneles")]
    public GameObject panelInicio;
    public GameObject panelApps;
    public GameObject panelVPN;
    public GameObject panelFin;
    public GameObject panelSorpresa;

    [Header("Elementos Específicos")]
    public GameObject imagenOn;
    public GameObject imagenOff;
    public GameObject botonConnect;
    public GameObject botonDisconnect;
    private bool vpnActivada; // Variable para saber si la VPN está encendida o apagada



    void Start()
    {
        if (panelInicio == null || panelApps == null || panelVPN == null || panelFin == null ||
            panelSorpresa == null || imagenOn == null || imagenOff == null ||
            botonConnect == null || botonDisconnect == null)
        {
            Debug.LogError("conectarVPN: faltan referencias de los paneles o sus controles.", this);
            enabled = false;
            return;
        }
        vpnActivada = false;
        panelInicio.SetActive(true);
        panelApps.SetActive(false);
        panelVPN.SetActive(false);
        panelFin.SetActive(false);
        panelSorpresa.SetActive(false);
        imagenOn.SetActive(false);
        imagenOff.SetActive(false);
        botonConnect.SetActive(false);
        botonDisconnect.SetActive(false);
    }

    // FUNCIONES DE LOS BOTONES

    public void PulsarCerrar()
    {
        if (!isActiveAndEnabled || PauseMenu.IsPaused || InputManager.PausaPulsadaEsteFrame) return;
        panelInicio.SetActive(false);
        panelApps.SetActive(true);
    }

    public void PulsarOpenVPN()
    {
        if (!isActiveAndEnabled || PauseMenu.IsPaused || InputManager.PausaPulsadaEsteFrame) return;
        if(vpnActivada)
        {
            imagenOn.SetActive(true);
            imagenOff.SetActive(false);
            botonConnect.SetActive(false);
            botonDisconnect.SetActive(true);
        }
        else
        {
            imagenOn.SetActive(false);
            imagenOff.SetActive(true);
            botonConnect.SetActive(true);
            botonDisconnect.SetActive(false);
        }
        panelApps.SetActive(false);
        panelVPN.SetActive(true);
    }

    public void PulsarVolver()
    {
        if (!isActiveAndEnabled || PauseMenu.IsPaused || InputManager.PausaPulsadaEsteFrame) return;
        panelVPN.SetActive(false);
        panelSorpresa.SetActive(false);
        panelApps.SetActive(true);
    }
    public void PulsarConnect()
    {
        if (!isActiveAndEnabled || PauseMenu.IsPaused || InputManager.PausaPulsadaEsteFrame) return;
        vpnActivada = !vpnActivada; // Cambia de true a false o viceversa
        GameManager.vpnConectado = vpnActivada;

        if (vpnActivada)
        {
            GameManager.PuzzleCompletado(gameObject.scene, 1f);
            imagenOn.SetActive(true);
            imagenOff.SetActive(false);
            botonConnect.SetActive(false);
            botonDisconnect.SetActive(true);
        }
        else
        {
            imagenOn.SetActive(false);
            imagenOff.SetActive(true);
            botonConnect.SetActive(true);
            botonDisconnect.SetActive(false);
        }
    }

    public void PulsarSafari()
    {
        if (!isActiveAndEnabled || PauseMenu.IsPaused || InputManager.PausaPulsadaEsteFrame) return;
        if(vpnActivada)
        {
            panelApps.SetActive(false);
            panelFin.SetActive(true);
        }
        else
        {
            panelApps.SetActive(false);
            panelInicio.SetActive(true);
        }
    }

    public void PulsarSorpresa()
    {
        if (!isActiveAndEnabled || PauseMenu.IsPaused || InputManager.PausaPulsadaEsteFrame) return;
        panelApps.SetActive(false);
        panelSorpresa.SetActive(true);
    }

    public void PulsarSalir()
    {
        if (PauseMenu.IsPaused || InputManager.PausaPulsadaEsteFrame) return;
        GameManager.SalirPuzzle(gameObject.scene);
    }
}
