using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class GestorDialogo : MonoBehaviour
{
    private const string RutaPrefab = "Dialogo/InterfazDialogo";

    public static bool EnDialogo { get; private set; }
    public static event Action OnDialogoIniciado;
    public static event Action OnDialogoTerminado;

    private static GestorDialogo instancia;

    private InterfazDialogo interfaz;
    private LineaDialogo[] lineas;
    private int indice;
    private Action alTerminar;
    private int frameApertura = -1;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ReiniciarEstado()
    {
        EnDialogo = false;
        instancia = null;
        OnDialogoIniciado = null;
        OnDialogoTerminado = null;
    }

    private static GestorDialogo ObtenerInstancia()
    {
        if (instancia != null) return instancia;

        instancia = FindAnyObjectByType<GestorDialogo>(FindObjectsInactive.Include);
        if (instancia != null) return instancia;

        // si ya hay un prefab colocado en la escena, usamos su interfaz
        InterfazDialogo interfazEnEscena =
            FindAnyObjectByType<InterfazDialogo>(FindObjectsInactive.Include);

        GameObject go = new GameObject("GestorDialogo");
        go.SetActive(false);
        GestorDialogo gestor = go.AddComponent<GestorDialogo>();
        gestor.interfaz = interfazEnEscena;
        instancia = gestor;
        go.SetActive(true);
        return instancia;
    }

    private void Awake()
    {
        if (instancia == null) instancia = this;

        if (interfaz == null)
            interfaz = GetComponentInChildren<InterfazDialogo>(true);

        if (interfaz == null)
        {
            InterfazDialogo prefab = Resources.Load<InterfazDialogo>(RutaPrefab);
            if (prefab != null)
            {
                interfaz = Instantiate(prefab, transform);
                interfaz.name = "InterfazDialogo";
            }
        }

        if (interfaz == null)
        {
            Debug.LogError("GestorDialogo: no se encuentra el prefab de diálogo.", this);
            enabled = false;
            return;
        }

        interfaz.Ocultar();
    }

    private void OnDestroy()
    {
        if (instancia != this) return;

        instancia = null;
        EnDialogo = false;
        lineas = null;
        alTerminar = null;
    }

    private void Update()
    {
        if (!EnDialogo || PauseMenu.IsPaused || InputManager.PausaPulsadaEsteFrame) return;
        // que la E que abre el dialogo no pase tambien la primera linea
        if (Time.frameCount == frameApertura) return;

        Keyboard teclado = Keyboard.current;
        bool avanzar = teclado != null &&
            (teclado.eKey.wasPressedThisFrame ||
             teclado.enterKey.wasPressedThisFrame ||
             teclado.numpadEnterKey.wasPressedThisFrame);

        if (!avanzar && Mouse.current != null)
            avanzar = Mouse.current.leftButton.wasPressedThisFrame;

        if (avanzar) AvanzarInterno();
    }

    public static void Mostrar(DatosDialogo datos, Action alTerminar = null)
    {
        if (datos == null || datos.lineas == null || datos.lineas.Count == 0) return;
        Mostrar(datos.lineas.ToArray(), alTerminar, datos.hablante);
    }

    public static void Mostrar(LineaDialogo[] lineas, Action alTerminar = null, string hablantePorDefecto = null)
    {
        if (lineas == null || lineas.Length == 0) return;

        GestorDialogo gestor = ObtenerInstancia();
        if (gestor == null || !gestor.isActiveAndEnabled || gestor.interfaz == null) return;

        gestor.Iniciar(lineas, alTerminar, hablantePorDefecto);
    }

    public static void Mostrar(TipoDialogo tipo, string hablante, Action alTerminar, params string[] lineas)
    {
        if (lineas == null || lineas.Length == 0) return;

        LineaDialogo[] resultado = new LineaDialogo[lineas.Length];
        for (int i = 0; i < lineas.Length; i++)
            resultado[i] = new LineaDialogo(tipo, lineas[i], hablante);

        Mostrar(resultado, alTerminar, hablante);
    }

    public static void Hablar(string hablante, Action alTerminar, params string[] lineas)
    {
        Mostrar(TipoDialogo.Normal, hablante, alTerminar, lineas);
    }

    public static void Pensar(Action alTerminar, params string[] lineas)
    {
        Mostrar(TipoDialogo.Pensamiento, null, alTerminar, lineas);
    }

    public static void Tutorial(Action alTerminar, params string[] lineas)
    {
        Mostrar(TipoDialogo.Tutorial, null, alTerminar, lineas);
    }

    public static void Cerrar()
    {
        if (!EnDialogo || instancia == null) return;
        instancia.Terminar(false);
    }

    private void Iniciar(LineaDialogo[] nuevas, Action fin, string hablantePorDefecto)
    {
        if (EnDialogo) Terminar(false);

        lineas = new LineaDialogo[nuevas.Length];
        for (int i = 0; i < nuevas.Length; i++)
        {
            LineaDialogo linea = nuevas[i];
            if (linea.tipo == TipoDialogo.Normal && string.IsNullOrWhiteSpace(linea.hablante))
                linea.hablante = hablantePorDefecto;
            lineas[i] = linea;
        }

        alTerminar = fin;
        indice = 0;
        frameApertura = Time.frameCount;
        EnDialogo = true;

        interfaz.Mostrar(lineas[0]);
        OnDialogoIniciado?.Invoke();
    }

    private void AvanzarInterno()
    {
        if (indice + 1 < lineas.Length)
        {
            indice++;
            interfaz.Mostrar(lineas[indice]);
            return;
        }

        Terminar(true);
    }

    private void Terminar(bool ejecutarCallback)
    {
        if (!EnDialogo) return;

        EnDialogo = false;
        lineas = null;
        if (interfaz != null) interfaz.Ocultar();

        Action fin = alTerminar;
        alTerminar = null;

        OnDialogoTerminado?.Invoke();
        if (ejecutarCallback) fin?.Invoke();
    }
}
