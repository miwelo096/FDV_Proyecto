using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class Puerta : MonoBehaviour, IInteractuable
{
    public static bool tutorialMostrado;

    [SerializeField]
    private GameObject _canvasInteraccion;
    private enum Acceso { Llave, SalaReuniones, Logica, LogicaVestibulo, Monedas, UnSentido }
    [SerializeField] private RectTransform canvasConfirmacion;
    private ConfirmacionBorrado confirmacion;
    public static Puerta EntradaPendiente { get; private set; }

    private static Puerta logicaEnCurso;
    private bool UsaCircuito => acceso == Acceso.Logica || acceso == Acceso.LogicaVestibulo;

    [Header("Configuración de la puerta")]
    [SerializeField] private Acceso acceso;
    [SerializeField] private DatosNivelLogico nivelCircuito;
    [SerializeField] private AudioClip sonidoAbrir;
    [SerializeField] private AudioMixerGroup grupoSFX;
    public string idPuertaRequerida;
    [Tooltip("Solo para Acceso = Llave: pensamiento que aparece si el jugador no tiene la llave")]
    [TextArea] public string pistaSinLlave;
    [Tooltip("Solo para Acceso = Monedas: ids de las monedas necesarias")]
    public string[] monedasRequeridas = { "DRACoin", "AIRECoin" };
    [Tooltip("Solo para Acceso = UnSentido: lado desde el que se abre (p. ej. (0, 1) = desde arriba)")]
    [SerializeField] private Vector2 ladoApertura = Vector2.up;
    public bool estaAbierta = false;


    void Awake()
    {
        if (_canvasInteraccion != null) _canvasInteraccion.SetActive(false);
        if (acceso == Acceso.Llave && string.IsNullOrEmpty(idPuertaRequerida))
        {
            Debug.LogError($"No hay idPuertaRequerida ({name})");
        }
    }

    public void Interactuar()
    {
        if (estaAbierta || GameManager.JuegoBloqueado) return;
        if (acceso == Acceso.SalaReuniones)
        {
            if (GameManager.sorpresaAbierta) PreguntarEntrada();
            return;
        }
        if (UsaCircuito)
        {
            GestorPuzleRejilla.NivelPendiente = nivelCircuito;
            GameManager.EntrarPuzzle(Constantes.ESCENALOGICA);
            if (GameManager.InPuzzle) logicaEnCurso = this;
            else GestorPuzleRejilla.NivelPendiente = null;
            return;
        }

        if (acceso == Acceso.UnSentido)
        {
            if (JugadorEnLadoApertura()) AbrirPuerta();
            else
            {
                GestorDialogo.Mostrar(new[]
                {
                    LineaDialogo.Pensamiento("No hay manera de abrirla desde aquí... Parece que esta puerta solo se abre desde el otro lado.")
                });
            }
            return;
        }

        Inventario inventarioJugador = FindAnyObjectByType<Inventario>();

        if (acceso == Acceso.Monedas)
        {
            if (inventarioJugador == null)
            {
                Debug.LogError($"No se ha encontrado Inventario ({name})");
                return;
            }
            if (TieneMonedas(inventarioJugador)) AbrirPuerta();
            else
            {
                GestorDialogo.Mostrar(new[]
                {
                    LineaDialogo.Pensamiento("Esta puerta tiene una ranura con dos huecos... Parecen del tamaño de esas monedas tan raras."),
                    LineaDialogo.Tutorial("Necesitas un DRACoin y un AIRECoin para abrir esta puerta.")
                });
            }
            return;
        }

        if (inventarioJugador != null)
        {
            bool tieneLlave = false;
            foreach(Objeto item in inventarioJugador.listaInventario)
            {
                if (item is ObjetoClave clave && clave.id == idPuertaRequerida)
                {
                    tieneLlave = true;
                    break;
                }
            }

            if (tieneLlave)
            {
                AbrirPuerta();
            }
            else
            {
                List<LineaDialogo> lineas = new List<LineaDialogo>();
                if (!tutorialMostrado)
                {
                    tutorialMostrado = true;
                    lineas.Add(LineaDialogo.Pensamiento("Esta puerta está cerrada… Tengo que encontrar la llave o, ¿acaso puedo intentar con técnicas de ganzúa?"));
                    lineas.Add(LineaDialogo.Tutorial("Algunas puertas solo se abren con la llave, la tendrás que buscar por el edificio. Otras se pueden abrir solucionando algunos puzzles de ganzúa. Ánimo."));
                }
                if (!string.IsNullOrWhiteSpace(pistaSinLlave)) lineas.Add(LineaDialogo.Pensamiento(pistaSinLlave));
                if (lineas.Count > 0) GestorDialogo.Mostrar(lineas.ToArray());
            }
        }
        else
        {
            Debug.LogError($"No se ha encontrado Inventario ({name})");
        }
    }


    private bool JugadorEnLadoApertura()
    {
        GameObject jugador = GameObject.FindGameObjectWithTag(Constantes.PLAYERTAG);
        if (jugador == null) return false;
        Vector2 haciaJugador = jugador.transform.position - transform.position;
        return Vector2.Dot(haciaJugador, ladoApertura) > 0f;
    }

    private bool TieneMonedas(Inventario inventario)
    {
        if (monedasRequeridas == null) return true;
        foreach (string id in monedasRequeridas)
        {
            bool encontrada = false;
            foreach (Objeto item in inventario.listaInventario)
            {
                if (item is ObjetoMoneda moneda && moneda.id == id)
                {
                    encontrada = true;
                    break;
                }
            }
            if (!encontrada) return false;
        }
        return true;
    }

    private void PreguntarEntrada()
    {
        if (confirmacion == null)
        {
            var prefab = Resources.Load<ConfirmacionBorrado>("ConfirmacionBorrado");
            if (prefab == null || canvasConfirmacion == null)
            {
                Debug.LogError("Falta la interfaz de la sala de reuniones.", this);
                return;
            }
            confirmacion = Instantiate(prefab, canvasConfirmacion, false);
            confirmacion.name = "ConfirmacionSalaReuniones";
            confirmacion.pregunta.text = "¿Quieres entrar a la sala de reuniones?";
            confirmacion.si.onClick.AddListener(ConfirmarEntrada);
            confirmacion.no.onClick.AddListener(CancelarEntrada);
        }

        EntradaPendiente = this;
        confirmacion.gameObject.SetActive(true);
        confirmacion.no.Select();
        GameManager.AplicarEstadoGlobal();
    }

    public void CancelarEntrada()
    {
        if (EntradaPendiente != this) return;
        EntradaPendiente = null;
        if (confirmacion != null) confirmacion.gameObject.SetActive(false);
        GameManager.AplicarEstadoGlobal();
    }

    private void ConfirmarEntrada()
    {
        if (EntradaPendiente != this || !GameManager.sorpresaAbierta) return;
        AbrirPuerta();
        Finales.Cargar(Finales.Tipo.Happy);
    }

    private void OnDisable()
    {
        if (EntradaPendiente == this) CancelarEntrada();
        if (logicaEnCurso == this) logicaEnCurso = null;
    }

    public static void CompletarCircuito()
    {
        if (logicaEnCurso != null) logicaEnCurso.DesbloquearLogica();
    }

    public static Puerta BuscarLogica(bool vestibulo = false)
    {
        Acceso tipo = vestibulo ? Acceso.LogicaVestibulo : Acceso.Logica;
        foreach (Puerta puerta in FindObjectsByType<Puerta>(FindObjectsInactive.Include))
            if (puerta.acceso == tipo) return puerta;
        return null;
    }

    public void DesbloquearLogica()
    {
        if (UsaCircuito) AbrirPuerta();
    }

    /// <summary>
    /// Identificador único de la puerta (escena + nombre) para el guardado.
    /// </summary>
    public string IdGuardado => gameObject.scene.name + "/" + name;

    /// <summary>
    /// Abre las puertas de la escena cuyo identificador esté en la lista.
    /// </summary>
    public static void RestaurarAbiertas(ICollection<string> ids)
    {
        if (ids == null || ids.Count == 0) return;
        foreach (Puerta puerta in FindObjectsByType<Puerta>(FindObjectsInactive.Include))
        {
            if (!puerta.estaAbierta && ids.Contains(puerta.IdGuardado)) puerta.AbrirPuerta(false);
        }
    }

    void AbrirPuerta(bool conSonido = true)
    {
        estaAbierta = true;
        if (!SaveManager.puertasAbiertas.Contains(IdGuardado)) SaveManager.puertasAbiertas.Add(IdGuardado);
        if (_canvasInteraccion != null) _canvasInteraccion.SetActive(false);
        if (conSonido && sonidoAbrir != null) SonarApertura();

        gameObject.SetActive(false);
    }

    void SonarApertura()
    {
        // el objeto se desactiva justo despues, asi que el sonido va en uno temporal
        GameObject go = new GameObject("SonidoPuerta");
        go.transform.position = transform.position;
        AudioSource fuente = go.AddComponent<AudioSource>();
        fuente.outputAudioMixerGroup = grupoSFX;
        fuente.spatialBlend = 0f;
        fuente.PlayOneShot(sonidoAbrir);
        Destroy(go, sonidoAbrir.length + 0.1f);
    }

    /// <summary>
    /// get: Obtiene el canvas que aparece para interactuar.
    /// </summary>
    public GameObject canvasInteraccion
    {
        get { return _canvasInteraccion; }
    }
}
