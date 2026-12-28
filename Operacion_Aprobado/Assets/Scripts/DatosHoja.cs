using UnityEngine;
using UnityEngine.Serialization;

public class DatosHoja : MonoBehaviour, IInteractuable
{
    public static bool pistaCesarMostrada;

    [SerializeField, FormerlySerializedAs("canvasInteraccion")]
    private GameObject _canvasInteraccion;
    public string nombreEscenaMinijuego;
    [SerializeField] private string textoNota;
    [SerializeField] private RectTransform canvasNota;
    private ConfirmacionBorrado ventanaNota;
    private static DatosHoja notaActual;
    public static bool NotaAbierta => notaActual != null;
    [SerializeField] private ObjetoMoneda recompensa;
    public ObjetoMoneda Recompensa => recompensa;
    public bool Resuelta { get; private set; }

    public static DatosHoja Buscar(string escena)
    {
        foreach (var hoja in FindObjectsByType<DatosHoja>(FindObjectsInactive.Include))
            if (hoja.nombreEscenaMinijuego == escena) return hoja;
        return null;
    }

    public void MarcarResuelta(Inventario inventario)
    {
        if (Resuelta) return;
        if (recompensa == null || inventario == null)
        {
            Debug.LogError($"Falta el inventario o la recompensa de {name}.", this);
            return;
        }

        inventario.RecibirMoneda(recompensa);
        Resuelta = true;
        gameObject.SetActive(false);
    }
    
    
    /// <summary>
    /// Muestra la nota o abre la escena del puzzle.
    /// </summary>
    public void Interactuar()
    {
        if (Resuelta || GameManager.JuegoBloqueado) return;
        if (!string.IsNullOrWhiteSpace(textoNota))
        {
            if (!pistaCesarMostrada)
            {
                pistaCesarMostrada = true;
                GestorDialogo.Mostrar(new[]
                {
                    LineaDialogo.Pensamiento("Si no recuerdo mal… Esto es algo que he estudiado en STI."),
                    LineaDialogo.Pensamiento("Puede que sea la contraseña del profe.")
                }, MostrarNota);
                return;
            }
            MostrarNota();
            return;
        }
        GameManager.EntrarPuzzle(nombreEscenaMinijuego);
    }
    
    private void MostrarNota()
    {
        if (ventanaNota == null)
        {
            var prefab = Resources.Load<ConfirmacionBorrado>("ConfirmacionBorrado");
            if (prefab == null || canvasNota == null)
            {
                Debug.LogError("Falta la interfaz de la nota.", this);
                return;
            }

            ventanaNota = Instantiate(prefab, canvasNota, false);
            ventanaNota.name = "VentanaNota";
            ventanaNota.pregunta.text = textoNota;
            ventanaNota.no.gameObject.SetActive(false);

            var ok = ventanaNota.si;
            ok.GetComponentInChildren<TMPro.TMP_Text>(true).text = "OK";
            var rect = (RectTransform)ok.transform;
            rect.anchorMin = new Vector2(0.34f, rect.anchorMin.y);
            rect.anchorMax = new Vector2(0.66f, rect.anchorMax.y);
            ok.onClick.AddListener(CerrarNota);
        }

        notaActual = this;
        ventanaNota.gameObject.SetActive(true);
        ventanaNota.si.Select();
        GameManager.AplicarEstadoGlobal();
    }

    private void CerrarNota()
    {
        if (ventanaNota != null) ventanaNota.gameObject.SetActive(false);
        notaActual = null;
        GameManager.AplicarEstadoGlobal();
    }

    private void OnDisable()
    {
        if (notaActual == this) CerrarNota();
    }

    /// <summary>
    /// get: Obtiene el canvas que aparece para interactuar.
    /// </summary>
    public GameObject canvasInteraccion
    {
        get { return _canvasInteraccion; }
    }
}
