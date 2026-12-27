using UnityEngine;
using UnityEngine.Serialization;

public class DatosHoja : MonoBehaviour, IInteractuable
{
    [SerializeField, FormerlySerializedAs("canvasInteraccion")]
    private GameObject _canvasInteraccion;
    public string nombreEscenaMinijuego;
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
    /// Al interactuar con el objeto, entra en el puzzle que se encuentra en la escena nombreEscenaMinijuego.
    /// </summary>
    public void Interactuar()
    {
        if (!Resuelta) GameManager.EntrarPuzzle(nombreEscenaMinijuego);
    }
    
    /// <summary>
    /// get: Obtiene el canvas que aparece para interactuar.
    /// </summary>
    public GameObject canvasInteraccion
    {
        get { return _canvasInteraccion; }
    }
}
