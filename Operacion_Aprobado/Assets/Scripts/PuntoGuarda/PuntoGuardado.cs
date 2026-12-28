using UnityEngine;

public class PuntoGuardado : MonoBehaviour, IInteractuable
{
    public static bool tutorialMostrado;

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
        if (_canvasInteraccion != null) _canvasInteraccion.SetActive(false);

        if (!tutorialMostrado)
        {
            tutorialMostrado = true;
            GestorDialogo.Mostrar(new[]
            {
                LineaDialogo.Pensamiento("Uf... Será mejor que me prepare para lo que venga."),
                LineaDialogo.Tutorial("Puedes guardar la partida del juego aquí y para cargarlo necesitas abrir el menú de LoadGame con ESC o desde el menú Inicial.")
            }, guardadoMenu.AlternarInterfazGuardado);
            return;
        }

        guardadoMenu.AlternarInterfazGuardado();
    }

    public GameObject canvasInteraccion => _canvasInteraccion;
}
