using UnityEngine;

public class MenuLibro : MonoBehaviour
{
    [SerializeField] private GameObject interfazLibro;

    public static MenuLibro Instance { get; private set; }
    public static bool IsLibroOpen { get; private set; }


    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        IsLibroOpen = false;

        GameAsserts.IsValidReference(interfazLibro, $"interfazLibro ({name})");

        interfazLibro.SetActive(false);
    }


    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }


    void OnEnable()
    {
        InputManager.OnClosePressed += CerrarLibro;
        InterfazLibro.OnCloseLibro += CerrarLibro;
    }

    void OnDisable()
    {
        InputManager.OnClosePressed -= CerrarLibro;
        InterfazLibro.OnCloseLibro -= CerrarLibro;
    }


    /// <summary>
    /// Abre el libro dado.
    /// </summary>
    /// <param name="libro">Libro a abrir</param>
    public void AbrirLibro(ObjetoCuaderno libro)
    {
        if (interfazLibro == null) return;
        
        IsLibroOpen = true;
        interfazLibro.SetActive(true);

        if (interfazLibro != null && libro != null)
        {
            var interfaz = interfazLibro.GetComponent<InterfazLibro>();
            if (interfaz != null)
            {
                interfaz.AbrirLibro(libro);
            }
        }
    }

    /// <summary>
    /// Cierra el libro.
    /// </summary>
    void CerrarLibro()
    {
        if (interfazLibro == null) return;

        IsLibroOpen = false;
        interfazLibro.SetActive(false);
    }


    public bool PerteneceAlLibro(Transform t)
    {
        if (transform != null && t.IsChildOf(transform))
            return true;

        if (interfazLibro != null && t.IsChildOf(interfazLibro.transform)) 
            return true;

        return false; 
    }
}
