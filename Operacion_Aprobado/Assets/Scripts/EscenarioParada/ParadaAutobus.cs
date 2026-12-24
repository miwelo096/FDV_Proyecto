using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class ParadaAutobus : MonoBehaviour
{
    public GameObject dialogo;
    public TMP_Text titulo, texto, objetivo;
    public Camera camara;
    public UnityEngine.UI.Button botonNo;
    public GameObject confirmacion;

    private string[] mensajes;
    private int indice, inicio;
    private Action alTerminar;
    private bool iniciado, vistoEduroam, vistaVPN;
    private bool desdePuerta;
    private conectarVPN vpn;
    private CanvasGroup interfazPuzzle;
    private string puzzle;
    private const string IndicacionMovil = "ESC   /   Inventario   /   Móvil de Alumno   /   Usar";

    private const string IndicacionPuerta = "Acércate a la puerta de la universidad y pulsa E para entrar.";
    private static bool ConsultaCompleta => GameManager.eduroamConectado && GameManager.vpnConectado;

    public static bool EnDialogo { get; private set; }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += PrepararPuzzle;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= PrepararPuzzle;
        EnDialogo = false;
    }

    private void Start()
    {
        GameManager.eduroamConectado = GameManager.vpnConectado = GameManager.sorpresaAbierta = false;
        objetivo.text = "Usa el móvil desde el inventario (ESC) o acércate al autobús o a la puerta.";
        if (SaveManager.Instance != null &&
            SaveManager.Instance.EscenaPendienteDeCarga == gameObject.scene.name) return;

        Hablar(null,
            "Mañana es el examen... Llevo días estudiando y sigo sin entender la mitad del temario.",
            "Como suspenda otra vez, estoy perdido… Y a estas alturas, no creo que una noche más de estudio vaya a cambiar mucho.",
            "Aunque... seguramente el profesor ya tenga preparado el examen de mañana. Quizá también tenga las soluciones en su despacho.",
            "¿En serio estoy pensando en hacer esto? Si me pillan, podría acabar mucho peor que con un suspenso.",
            "Todavía estoy a tiempo de volver a casa y olvidarme de esta estupidez... Pero ¿y si esta es mi única oportunidad?",
            "Tengo que decidirme. El autobús va a irse.",
            "#Puedes moverte con las teclas WASD o las flechas. También puedes correr con la tecla ESPACIO.",
            "#Pulsa ESC para abrir el menú de pausa, consultar el inventario, cargar partida o salir.");
    }

    public void GuardarConsulta(ClaseSave datos)
    {
        datos.consultaIniciada = iniciado;
    }

    public void RestaurarConsulta(ClaseSave datos)
    {
        iniciado = vistoEduroam = datos.consultaIniciada;
        if (ConsultaCompleta) objetivo.text = IndicacionPuerta;
        else if (iniciado) objetivo.text = IndicacionMovil;
    }

    public void PreguntarRegreso()
    {
        EnDialogo = true;
        confirmacion.SetActive(true);
        botonNo.Select();
    }

    public void VolverACasa()
    {
        if (confirmacion.activeSelf && !PauseMenu.IsPaused)
            Finales.Cargar(Finales.Tipo.Moral);
    }

    public void Quedarse()
    {
        if (!confirmacion.activeSelf || PauseMenu.IsPaused) return;
        confirmacion.SetActive(false);
        EnDialogo = false;
    }

    public void Entrar()
    {
        if (ConsultaCompleta)
        {
            SceneManager.LoadScene(Constantes.ESCENAPRINCIPAL);
            return;
        }
        if (iniciado)
        {
            Hablar(null, "#Para continuar, pulsa ESC y selecciona Móvil de Alumno > Usar en el inventario.");
            return;
        }
        iniciado = true;
        Hablar(() => AbrirConsulta(true),
            "Bueno... Supongo que ya he tomado una decisión. El problema es que ni siquiera sé dónde está el despacho del profesor.",
            "Creo recordar que en la web del DATSI aparecen los despachos de todos los profesores.");
    }

    public void UsarMovil()
    {
        if (GameManager.InPuzzle || ConsultaCompleta) return;
        // El inventario también se puede abrir durante la introducción.
        if (EnDialogo)
        {
            confirmacion.SetActive(false);
            dialogo.SetActive(false);
            EnDialogo = false;
            alTerminar = null;
        }
        AbrirConsulta(false);
    }

    private void AbrirConsulta(bool porPuerta)
    {
        iniciado = true;
        desdePuerta = porPuerta;
        puzzle = GameManager.eduroamConectado ? Constantes.ESCENAVPN : Constantes.ESCENAEDUROAM;
        GameManager.EntrarPuzzle(puzzle);
        if (!GameManager.InPuzzle) puzzle = null;
    }

    private void PrepararPuzzle(Scene escena, LoadSceneMode modo)
    {
        if (modo != LoadSceneMode.Additive || escena.name != puzzle) return;
        foreach (var raiz in escena.GetRootGameObjects())
        {
            var canvas = raiz.GetComponent<Canvas>();
            if (canvas) interfazPuzzle = canvas.gameObject.AddComponent<CanvasGroup>();
            var controlador = raiz.GetComponentInChildren<conectarVPN>(true);
            if (controlador) vpn = controlador;
        }

        if (puzzle == Constantes.ESCENAEDUROAM && !vistoEduroam)
        {
            vistoEduroam = true;
            Hablar(null,
                "Tendré que conectarme a la wifi de la universidad para consultarlo.",
                "Todavía puedo echarme atrás... Solo voy a mirar dónde está su despacho.",
                "#Puedes volver atrás con Cancelar. Para continuar, abre el inventario con ESC y utiliza el móvil.");
        }
        if (puzzle == Constantes.ESCENAVPN && !vistaVPN)
        {
            vistaVPN = true;
            Hablar(null,
                "Supongo que podré encontrarlo en la página web de la escuela.",
                "Si no recuerdo mal, para acceder tengo que conectarme primero a la VPN de la escuela por el PHP ese.");
        }
    }

    private void Update()
    {
        camara.orthographicSize = Mathf.Max(5.5f, 9.5f / camara.aspect);
        if (PauseMenu.IsPaused || InputManager.PausaPulsadaEsteFrame) return;

        if (puzzle != null && !GameManager.InPuzzle)
        {
            string cerrado = puzzle;
            puzzle = null;
            if (cerrado == Constantes.ESCENAEDUROAM && GameManager.eduroamConectado)
            {
                // La apertura automática de VPN conserva el acceso de esta sesión.
                AbrirConsulta(desdePuerta);
            }
            else if (cerrado == Constantes.ESCENAVPN && ConsultaCompleta)
            {
                if (desdePuerta)
                {
                    SceneManager.LoadScene(Constantes.ESCENAPRINCIPAL);
                    return;
                }
                objetivo.text = IndicacionPuerta;
            }
            else objetivo.text = IndicacionMovil;
        }

        if (vpn)
        {
            if (vpn.panelSorpresa.activeInHierarchy && !GameManager.sorpresaAbierta)
            {
                GameManager.sorpresaAbierta = true;
                Hablar(null,
                    "María... Casi olvido que iba a quedarse estudiando.",
                    "Quizá debería ir con ella. Siempre se le ha dado mejor esta asignatura que a mí.",
                    "Ella también tiene el examen mañana y está esforzándose. Mientras tanto, yo estoy aquí pensando en robar las soluciones.",
                    "¿Qué debería hacer?",
                    "#Algunas decisiones pueden llevar a finales muy distintos.");
            }
        }
        objetivo.gameObject.SetActive(!GameManager.InPuzzle && !EnDialogo);
        if (!EnDialogo || confirmacion.activeSelf || inicio == Time.frameCount) return;
        var teclado = Keyboard.current;
        if ((teclado != null && (teclado.eKey.wasPressedThisFrame || teclado.enterKey.wasPressedThisFrame))
            || (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame))
            Avanzar();
    }

    private void Hablar(Action fin, params string[] lineas)
    {
        mensajes = lineas;
        alTerminar = fin;
        inicio = Time.frameCount;
        indice = 0;
        EnDialogo = true;
        dialogo.SetActive(true);
        if (interfazPuzzle) interfazPuzzle.interactable = false;
        Avanzar();
    }

    private void Avanzar()
    {
        if (indice < mensajes.Length)
        {
            string linea = mensajes[indice++];
            titulo.text = linea.StartsWith("#") ? "MINI TUTORIAL" : "ALUMNO ALÚMNEZ";
            texto.text = linea.TrimStart('#');
            return;
        }
        dialogo.SetActive(false);
        EnDialogo = false;
        if (interfazPuzzle) interfazPuzzle.interactable = true;
        alTerminar?.Invoke();
    }
}
