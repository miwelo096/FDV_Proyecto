using UnityEngine;
using System.Collections.Generic;
using System.Linq;


[RequireComponent(typeof(Collider2D))]
public class Inventario : MonoBehaviour
{
    public static bool tutorialLanzable;

    [SerializeField] private InterfazInventario interfaz;

    [Header("Sonido")]
    [SerializeField] private AudioSource sonidos;
    [SerializeField] private AudioClip sonidoRecoger;

    [SerializeField] private GameObject prefabObjetoCaido;

    [SerializeField] private List<Objeto> objetosIniciales = new();

    private List<Objeto> inventarioList = new();


    // Las recompensas permanentes no consumen huecos de los objetos normales.
    private int HuecosOcupados => inventarioList.Count(item => !(item is ObjetoMoneda));

    public void RecibirMoneda(ObjetoMoneda moneda)
    {
        if (moneda == null || inventarioList.Contains(moneda)) return;
        inventarioList.Add(moneda);
        interfaz.ActualizarInterfaz();
    }

    void Awake()
    {
        if (objetosIniciales == null) return;
        foreach (Objeto objeto in objetosIniciales)
        {
            if (objeto != null &&
                inventarioList.Count < Constantes.OBJETOSMAXIMOS)
            {
                inventarioList.Add(objeto);
            }
        }
    }


    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (!isActiveAndEnabled ||
            GameManager.JuegoBloqueado)
        {
            return;
        }

        if (!collision.CompareTag(Constantes.ITEMTAG)) return;

        ObjetoCaido objetoCaido = collision.GetComponent<ObjetoCaido>();

        if (objetoCaido == null ||
            objetoCaido.Recogido ||
            !collision.enabled)
        {
            return;
        }

        if (AddObjeto(objetoCaido.Objeto))
        {
            objetoCaido.Recogido = true;
            if (!string.IsNullOrEmpty(objetoCaido.idObjetoCaido)) SaveManager.objetosRecogidos.Add(objetoCaido.idObjetoCaido);
            if (sonidos != null && sonidoRecoger != null) sonidos.PlayOneShot(sonidoRecoger);
            Destroy(collision.gameObject);

            if (!tutorialLanzable && objetoCaido.Objeto is ObjetoLanzable)
            {
                tutorialLanzable = true;
                GestorDialogo.Mostrar(new[]
                {
                    LineaDialogo.Pensamiento("Esto podría servirme para distraerlos."),
                    LineaDialogo.Tutorial("Para preparar el lanzamiento de un objeto, pulsa Q. Para confirmar el lanzamiento, pulsa el botón izquierdo del ratón. Para cancelarlo, solo tiene que pulsar el botón derecho del ratón. Suerte.")
                });
            }
        }
    }

    /// <summary>
    /// Añade objeto al inventario
    /// </summary>
    ///
    /// <param name="objeto">Objeto a añadir</param>
    /// <returns>True si se ha guardado en el inventario</returns>
    private bool AddObjeto(Objeto objeto)
    {
        if (objeto == null)
        {
            Debug.LogError(
                "Inventario: el recogible no tiene un Objeto asignado.",
                this);
            return false;
        }

        if (interfaz == null)
        {
            Debug.LogError(
                "Inventario: falta asignar la interfaz.",
                this);
            return false;
        }

        if (!interfaz.ValidarReferencias(this))
        {
            return false;
        }

        if (HuecosOcupados >= Constantes.OBJETOSMAXIMOS)
        {
            return false;
        }

        inventarioList.Add(objeto);
        interfaz.ActualizarInterfaz();

        return true;
    }


    /// <summary>
    /// Suelta el objeto del inventario.
    /// </summary>
    ///
    /// <param name="objeto">Objeto a soltar del inventario</param>
    public bool SoltarObjeto(Objeto objeto)
    {
        if (!PuedeModificar(objeto)) return false;

        if (prefabObjetoCaido == null ||
            prefabObjetoCaido.GetComponent<ObjetoCaido>() == null ||
            prefabObjetoCaido.GetComponent<Collider2D>() == null)
        {
            Debug.LogError(
                "Inventario: asigna un Prefab Objeto Caido con ObjetoCaido y Collider2D.",
                this);
            return false;
        }

        GameObject objetoInstanciado = Instantiate(
            prefabObjetoCaido,
            transform.position,
            Quaternion.identity,
            transform.parent);

        ObjetoCaido objetoCaido =
            objetoInstanciado.GetComponent<ObjetoCaido>();

        if (objetoCaido == null || !objetoCaido.Initialize(objeto))
        {
            Destroy(objetoInstanciado);
            return false;
        }

        if (!EliminarObjeto(objeto))
        {
            Destroy(objetoInstanciado);
            return false;
        }

        return true;
    }

    /// <summary>
    /// Se consume el objeto y se elimina para siempre
    /// </summary>
    ///
    /// <param name="objeto">Objeto a consumir</param>
    public bool ConsumirObjeto(Objeto objeto)
    {
        if (!PuedeModificar(objeto)) return false;

        return EliminarObjeto(objeto);
    }

    /// <summary>
    /// Comprueba el estado, la pertenencia del objeto y las referencias de interfaz.
    /// </summary>
    ///
    /// <param name="objeto">Objeto que se quiere modificar</param>
    private bool PuedeModificar(Objeto objeto)
    {
        if (!isActiveAndEnabled || GameManager.InPuzzle) return false;
        if (objeto == null || !inventarioList.Contains(objeto))
        {
            Debug.LogWarning("Inventario: el objeto es nulo o no pertenece al inventario.", this);
            return false;
        }
        if (interfaz == null)
        {
            Debug.LogError("Inventario: falta asignar la interfaz.", this);
            return false;
        }
        return interfaz.ValidarReferencias(this);
    }

    private bool EliminarObjeto(Objeto objeto)
    {
        if (!inventarioList.Remove(objeto))
        {
            return false;
        }

        interfaz.ActualizarInterfaz();
        return true;
    }

    /// <summary>
    /// get: Obtiene si el inventario está vacio
    /// </summary>
    public bool IsNotEmpty
    {
        get { return inventarioList.Count > 0; }
    }

    /// <summary>
    /// get: Obtiene la lista del inventario en modo solo lectura.
    /// </summary>
    public IReadOnlyList<Objeto> listaInventario
    {
        get { return inventarioList.AsReadOnly(); }
    }

    /// <summary>
    /// get: Obtiene el script de InterfazInventario.
    /// </summary>
    public InterfazInventario Interfaz
    {
        get { return interfaz; }
    }

    public void LimpiarInventario()
    {
        inventarioList.Clear();
        if (interfaz != null) interfaz.ActualizarInterfaz();
    }

    public void AddObjetoDesdeSave(Objeto objeto)
    {
        if (objeto == null) return;
        if (HuecosOcupados >= Constantes.OBJETOSMAXIMOS) return;
        inventarioList.Add(objeto);
    }
}
