using UnityEngine;
using UnityEngine.UI;

public class SillaProfesor : MonoBehaviour, IInteractuable
{
    [SerializeField] private GameObject aviso;
    [SerializeField] private GameObject ventana;
    [SerializeField] private Button confirmar;
    [SerializeField] private AudioSource musica;
    [SerializeField] private AudioClip sonidoExamen;

    public GameObject canvasInteraccion => aviso;
    public bool SolucionesObtenidas { get; private set; }
    private static SillaProfesor abierta;
    public static bool MostrandoExamen => abierta != null;

    public static SillaProfesor Buscar()
    {
        return FindAnyObjectByType<SillaProfesor>(FindObjectsInactive.Include);
    }

    private void Awake()
    {
        confirmar.onClick.AddListener(Confirmar);
    }

    public int FallosTriqui { get; private set; }

    public void RegistrarFallo()
    {
        FallosTriqui++;
    }

    public void Restaurar(bool resuelto, bool obtenidas, int fallos)
    {
        FallosTriqui = fallos;
        if (resuelto) Desbloquear(obtenidas);
    }

    public void Desbloquear(bool obtenidas = false)
    {
        SolucionesObtenidas = obtenidas;
        aviso.SetActive(false);
        gameObject.SetActive(true);
        GetComponent<Collider2D>().enabled = !obtenidas;
    }

    public void Interactuar()
    {
        if (!isActiveAndEnabled || SolucionesObtenidas || GameManager.JuegoBloqueado) return;
        abierta = this;
        aviso.SetActive(false);
        if (!ventana.activeSelf && musica != null && sonidoExamen != null) musica.PlayOneShot(sonidoExamen);
        ventana.SetActive(true);
        confirmar.Select();
        GameManager.AplicarEstadoGlobal();
    }

    private void Confirmar()
    {
        if (abierta != this) return;
        abierta = null;
        ventana.SetActive(false);
        SolucionesObtenidas = true;
        GetComponent<Collider2D>().enabled = false;
        Finales.Cargar(FallosTriqui <= 3 ? Finales.Tipo.True : Finales.Tipo.Hell);
    }
}
