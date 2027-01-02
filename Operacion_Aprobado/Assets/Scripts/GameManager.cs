using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using System;
using System.Collections;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static bool sorpresaAbierta;
    public static bool InPuzzle = false;
    private static bool cerrandoPuzzle;
    public GameObject mainScene;
    public static bool vpnConectado = false;
    public static bool eduroamConectado = false;
    public static bool bienvenidaMostrada = false;
    public static bool panComidoMostrado = false;

    public static bool JuegoBloqueado
    {
        get
        {
            return GestorDialogo.EnDialogo ||
                    ParadaAutobus.EnDialogo ||
                    DatosHoja.NotaAbierta ||
                    SillaProfesor.MostrandoExamen ||
                    Puerta.EntradaPendiente != null ||
                    PauseMenu.IsPaused ||
                    InPuzzle ||
                    GuardadoMenu.IsPuntoGuardadoOpen ||
                    MenuLibro.IsLibroOpen;
        }
    }

    private bool mostrandoPanelCompletado = false;
    private float temporizadorCierre = 0f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ReiniciarEstado()
    {
        InPuzzle = false;
        cerrandoPuzzle = false;
        sorpresaAbierta = false;
        vpnConectado = false;
        eduroamConectado = false;
        bienvenidaMostrada = false;
        panComidoMostrado = false;
    }

    private void Awake()
    {
        if (mainScene == null)
        {
            Debug.LogError("GameManager: falta asignar MainGameRoot en Main Scene.", this);
            return;
        }

        if (transform.IsChildOf(mainScene.transform))
        {
            Debug.LogError("GameManager: el gestor debe estar fuera de MainGameRoot.", this);
            return;
        }

        mainScene.SetActive(true);
    }

    private void Update()
    {
        if (mostrandoPanelCompletado && temporizadorCierre > 0f)
        {
            temporizadorCierre -= Time.unscaledDeltaTime;

            if (temporizadorCierre <= 0f)
            {
                mostrandoPanelCompletado = false;
            }
        }
    }


    /// <summary>
    /// Detiene los objetos lanzados en caso de que le juego esté
    /// pausado, en el inventario o en un puzzle.
    /// </summary>
    public static void AplicarEstadoGlobal()
    {
        GameManager gm = FindAnyObjectByType<GameManager>();
        if (gm == null || gm.mainScene == null) return;

        ObjetoSonido[] objetosLanzados =
            gm.mainScene.GetComponentsInChildren<ObjetoSonido>();
        foreach (ObjetoSonido objeto in objetosLanzados)
        {
            if (objeto != null)
            {
                if (JuegoBloqueado)
                    objeto.GuardarMovimiento();
                else
                    objeto.RestaurarMovimiento();
            }
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += PrepararInterfazPuzzle;
        SceneManager.sceneLoaded += CargarGuardados;
        SceneManager.sceneLoaded += DialogoEntrada;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= PrepararInterfazPuzzle;
        SceneManager.sceneLoaded -= CargarGuardados;
        SceneManager.sceneLoaded -= DialogoEntrada;
    }

    private void OnDestroy()
    {
        InPuzzle = false;
        cerrandoPuzzle = false;
    }

    private void PrepararInterfazPuzzle(Scene escena, LoadSceneMode modo)
    {
        if (!InPuzzle || modo != LoadSceneMode.Additive || escena == gameObject.scene)
            return;

        foreach (GameObject raiz in escena.GetRootGameObjects())
        {
            EventSystem[] sistemas = raiz.GetComponentsInChildren<EventSystem>(true);
            foreach (EventSystem sistema in sistemas)
            {
                sistema.gameObject.SetActive(false);
            }
        }

        if (EventSystem.current == null)
        {
            Debug.LogError("GameManager: falta un EventSystem global activo.", this);
        }
    }

    public static void EntrarPuzzle(string nombreEscena)
    {
        if (InPuzzle)
        {
            return;
        }

        GameManager gm = FindAnyObjectByType<GameManager>();

        if (gm == null || !gm.isActiveAndEnabled || gm.mainScene == null)
        {
            Debug.LogError("GameManager: falta un gestor activo con Main Scene asignado.");
            return;
        }

        if (gm.transform.IsChildOf(gm.mainScene.transform))
        {
            Debug.LogError("GameManager: el gestor debe estar fuera de MainGameRoot.", gm);
            return;
        }

        if (string.IsNullOrWhiteSpace(nombreEscena) || !Application.CanStreamedLevelBeLoaded(nombreEscena))
        {
            Debug.LogError($"GameManager: no se puede cargar la escena '{nombreEscena}'.", gm);
            return;
        }

        string nombreSimple = System.IO.Path.GetFileNameWithoutExtension(nombreEscena);
        Scene escenaExistente = SceneManager.GetSceneByName(nombreSimple);

        if (escenaExistente.IsValid() && escenaExistente.isLoaded)
        {
            Debug.LogError($"GameManager: la escena '{nombreSimple}' ya está cargada.", gm);
            return;
        }

        InPuzzle = true;

        try
        {
            AplicarEstadoGlobal();
            AsyncOperation carga = SceneManager.LoadSceneAsync(nombreEscena, LoadSceneMode.Additive);

            if (carga != null)
            {
                PauseMenu pausaMenu = FindAnyObjectByType<PauseMenu>();
                if (pausaMenu != null) pausaMenu.Resume();
                return;
            }

            Debug.LogError($"GameManager: no se pudo iniciar la carga de '{nombreEscena}'.", gm);
        }
        catch (System.Exception error)
        {
            Debug.LogError($"GameManager: error al abrir '{nombreEscena}': {error.Message}", gm);
        }

        InPuzzle = false;
        AplicarEstadoGlobal();
    }

    public static void PuzzleCompletado(Scene escenaPuzzle, float segundosMensaje = 0f)
    {
        if (!InPuzzle || cerrandoPuzzle) return;

        if (!escenaPuzzle.IsValid() || !escenaPuzzle.isLoaded)
        {
            Debug.LogError("GameManager: PuzzleCompletado recibió una escena no válida.");
            return;
        }

        GameManager gm = FindAnyObjectByType<GameManager>();
        if (gm == null || !gm.isActiveAndEnabled) return;

        gm.mostrandoPanelCompletado = true;
        gm.temporizadorCierre = segundosMensaje;
        SonidoUI.ReproducirExito();
    }

    // Dibuja el texto directamente en pantalla sin fondo
    private void OnGUI()
    {
        if (!mostrandoPanelCompletado || !InPuzzle) return;

        GUIStyle style = new GUIStyle();
        style.fontSize = Screen.height / 10;
        style.alignment = TextAnchor.MiddleCenter;
        style.fontStyle = FontStyle.Bold;
        style.normal.textColor = new Color(1f, 0.8f, 0f);

        GUIStyle shadowStyle = new GUIStyle(style);
        shadowStyle.normal.textColor = Color.black;

        // Sombra
        GUI.Label(new Rect(3, 3, Screen.width, Screen.height), "¡PUZZLE COMPLETADO!", shadowStyle);

        // Texto principal
        GUI.Label(new Rect(0, 0, Screen.width, Screen.height), "¡PUZZLE COMPLETADO!", style);
    }

    public static void SalirPuzzle(Scene escenaPuzzle, Action alTerminar = null)
    {
        if (cerrandoPuzzle || PauseMenu.IsPaused) return;

        if (!escenaPuzzle.IsValid() || !escenaPuzzle.isLoaded)
        {
            Debug.LogError("GameManager: la escena del puzzle no está cargada.");
            return;
        }

        GameManager gm = FindAnyObjectByType<GameManager>();
        bool puzzleAislado = gm == null && SceneManager.sceneCount == 1;

        if (!puzzleAislado && (gm == null || !gm.isActiveAndEnabled || gm.mainScene == null ||
            !InPuzzle || escenaPuzzle == gm.gameObject.scene))
        {
            Debug.LogError("GameManager: no hay un contexto válido para cerrar el puzzle.");
            return;
        }

        bool estadoAnterior = InPuzzle;
        cerrandoPuzzle = true;
        InPuzzle = true;

        try
        {
            AsyncOperation salida = puzzleAislado
                ? SceneManager.LoadSceneAsync(Constantes.ESCENAPRINCIPAL, LoadSceneMode.Single)
                : SceneManager.UnloadSceneAsync(escenaPuzzle);

            if (salida != null)
            {
                salida.completed += _ =>
                {
                    InPuzzle = false;
                    cerrandoPuzzle = false;

                    if (gm != null)
                    {
                        gm.mostrandoPanelCompletado = false;
                        gm.temporizadorCierre = 0f;
                    }

                    if (gm != null && gm.mainScene != null){AplicarEstadoGlobal();}Debug.Log($"[SalirPuzzle] eduroamConectado = {eduroamConectado}");
                    alTerminar?.Invoke();
                };
                return;
            }
        }
        catch (System.Exception error)
        {
            Debug.LogError($"GameManager: error al salir del puzzle: {error.Message}", gm);
        }

        InPuzzle = estadoAnterior;
        cerrandoPuzzle = false;
    }

    public static void DialogoTrasPuzzle(string monedaId = null)
    {
        List<LineaDialogo> lineas = new List<LineaDialogo>();

        if (!panComidoMostrado)
        {
            panComidoMostrado = true;
            lineas.Add(LineaDialogo.Pensamiento("¡Está pan comido para mí!"));
        }
        if (monedaId == "AIRECoin")
            lineas.Add(LineaDialogo.Pensamiento("Me deberían pagar por esto… ¡¡¿¿Pero qué coño es un AIRECoin??!!"));
        else if (monedaId == "DRACoin")
            lineas.Add(LineaDialogo.Pensamiento("¿Y un solo DRACoin por resolver esto?"));

        if (lineas.Count > 0) GestorDialogo.Mostrar(lineas.ToArray());
    }

    private void DialogoEntrada(Scene escena, LoadSceneMode modo)
    {
        if (modo != LoadSceneMode.Single || escena.name != Constantes.ESCENAPRINCIPAL || bienvenidaMostrada) return;

        bienvenidaMostrada = true;
        if (SaveManager.Instance != null && SaveManager.Instance.EscenaPendienteDeCarga == escena.name) return;

        GestorDialogo.Mostrar(new[]
        {
            LineaDialogo.Pensamiento("Qué raro se hace estar aquí a estas horas..."),
            LineaDialogo.Tutorial("¿Conseguirás robar con éxito el examen? ¿O tienes otra idea en mente? Tú decides.")
        });
    }

    void CargarGuardados(Scene escena, LoadSceneMode modo)
    {
        if (SaveManager.Instance != null && modo == LoadSceneMode.Single)
        {
            if (escena.name == SaveManager.Instance.EscenaPendienteDeCarga) StartCoroutine(EsperarYAplicar());
        }
    }

    IEnumerator EsperarYAplicar()
    {
        yield return null;
        if (SaveManager.Instance != null) SaveManager.Instance.ApplyPendingLoad();
    }
}
