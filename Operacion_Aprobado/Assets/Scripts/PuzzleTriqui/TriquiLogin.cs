using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;

public class TriquiLogin : MonoBehaviour
{
    private const int OrdenDialogo = 50;

    [Header("Paneles")]
    public GameObject panelVentanilla;
    public GameObject panelTerminal;

    [Header("Elementos del Terminal")]
    public TextMeshProUGUI textoTerminal;
    public TMP_InputField inputTerminal;
    public ScrollRect scrollRect;

    [Header("Configuración")]
    private string usuarioCorrecto;
    private string contrasenaCorrecta;

    // Variables de estado del juego
    // 0: Pidiendo usuario, 1: Pidiendo "yes", 2: Pidiendo contraseña, 3: Terminal normal
    private int estadoLogin = 0;
    private bool enCarpetaSecreta = false;
    private bool resuelto = false;
    private bool falloMostrado;
    private bool lsMostrado;
    private bool ficheroMostrado;

    private Canvas canvas;
    private CanvasGroup grupo;
    private int ordenCanvas;

    private void OnEnable()
    {
        GestorDialogo.OnDialogoIniciado += Bloquear;
        GestorDialogo.OnDialogoTerminado += Restaurar;
    }

    private void OnDisable()
    {
        GestorDialogo.OnDialogoIniciado -= Bloquear;
        GestorDialogo.OnDialogoTerminado -= Restaurar;
        if (canvas != null) canvas.sortingOrder = ordenCanvas;
    }

    void Start()
    {
        usuarioCorrecto = Constantes.USUARIOTRIQUI;
        contrasenaCorrecta = Constantes.CONTRASEÑATRIQUI;

        GameAsserts.IsValidReference(panelVentanilla, $"panelVentanilla ({name})");
        GameAsserts.IsValidReference(panelTerminal, $"panelTerminal ({name})");

        if (panelVentanilla == null || panelTerminal == null || textoTerminal == null || inputTerminal == null)
        {
            Debug.LogError("TriquiLogin: faltan paneles, texto o campo del terminal.", this);
            enabled = false;
            return;
        }
        // Todo empieza cerrado
        panelVentanilla.SetActive(false);
        panelTerminal.SetActive(false);

        canvas = panelTerminal.GetComponentInParent<Canvas>(true);
        if (canvas != null)
        {
            ordenCanvas = canvas.sortingOrder;
            grupo = canvas.gameObject.GetComponent<CanvasGroup>();
            if (grupo == null) grupo = canvas.gameObject.AddComponent<CanvasGroup>();
        }

        // Configuramos el input para que al pulsar Enter se envíe el comando
        inputTerminal.onSubmit.AddListener(ProcesarComando);
        inputTerminal.ActivateInputField();

        GestorDialogo.Pensar(null,
            "Será mejor que me asegure de que tengo la clave correcta antes de introducirla. No puedo arriesgarme a estas alturas.");
    }

    private void Bloquear()
    {
        if (canvas != null) canvas.sortingOrder = OrdenDialogo;
        if (grupo != null)
        {
            grupo.interactable = false;
            grupo.blocksRaycasts = false;
        }
        if (inputTerminal != null)
        {
            inputTerminal.DeactivateInputField();
            inputTerminal.interactable = false;
        }
    }

    private void Restaurar()
    {
        if (canvas != null) canvas.sortingOrder = ordenCanvas;
        if (grupo != null)
        {
            grupo.interactable = true;
            grupo.blocksRaycasts = true;
        }
        if (inputTerminal != null)
        {
            inputTerminal.interactable = true;
            if (panelTerminal != null && panelTerminal.activeInHierarchy)
                inputTerminal.ActivateInputField();
        }
    }

    void LateUpdate()
    {
        if (PauseMenu.IsPaused || InputManager.PausaPulsadaEsteFrame || GestorDialogo.EnDialogo)
        {
            return;
        }

        Mouse raton = Mouse.current;

        if (raton == null)
        {
            return;
        }

        // El menú de escritorio solo se abre con el terminal cerrado.
        if (raton.rightButton.wasPressedThisFrame &&
            !panelTerminal.activeSelf)
        {
            panelVentanilla.SetActive(true);
        }

        if (!raton.leftButton.wasPressedThisFrame ||
            !panelVentanilla.activeSelf)
        {
            return;
        }

        RectTransform rectVentanilla =
            panelVentanilla.GetComponent<RectTransform>();

        if (rectVentanilla == null)
        {
            Debug.LogError(
                "TriquiLogin: Panel Ventanilla necesita un RectTransform.",
                this);
            enabled = false;
            return;
        }

        if (!RectTransformUtility.RectangleContainsScreenPoint(
            rectVentanilla,
            raton.position.ReadValue()))
        {
            panelVentanilla.SetActive(false);
        }
    }

    // FUNCIONES DE LOS BOTONES

    public void AbrirTerminal()
    {
        if (!isActiveAndEnabled || PauseMenu.IsPaused || InputManager.PausaPulsadaEsteFrame) return;
        panelVentanilla.SetActive(false);
        panelTerminal.SetActive(true);
        textoTerminal.text = "upm@etsiinf:~/Escritorio$ ";
        inputTerminal.text = "";
        estadoLogin = 0;
        enCarpetaSecreta = false;
    }

    public void CerrarTerminal()
    {
        if (!isActiveAndEnabled || PauseMenu.IsPaused || InputManager.PausaPulsadaEsteFrame) return;
        panelTerminal.SetActive(false);
    }

    public void SalirEscena()
    {
        if (resuelto) GameManager.SalirPuzzle(gameObject.scene, () => GameManager.DialogoTrasPuzzle());
        else GameManager.SalirPuzzle(gameObject.scene);
    }

    // LÓGICA DEL TERMINAL

    public void ProcesarComando(string comando)
    {
        if (!isActiveAndEnabled || panelTerminal == null || !panelTerminal.activeInHierarchy ||
            PauseMenu.IsPaused || InputManager.PausaPulsadaEsteFrame || GestorDialogo.EnDialogo ||
            string.IsNullOrWhiteSpace(comando)) return;

        // Escribimos lo que el jugador ha tecleado en la pantalla
        textoTerminal.text += estadoLogin == 2 ? "\n" : comando + "\n";
        string cmd = comando.ToLower().Trim();

        // Evaluamos en qué estado estamos
        if (estadoLogin == 0)
        {
            string comandoEsperado = "ssh " + usuarioCorrecto.ToLower();

            if (cmd == comandoEsperado)
            {
                textoTerminal.text += "The authenticity of host 'triqui.fi.upm.es' can't be established.\n";
                textoTerminal.text += "Are you sure you want to continue connecting (yes/no)?\n> ";
                estadoLogin = 1;
            }
            else
            {
                textoTerminal.text += "Comando no reconocido o usuario incorrecto. Inténtalo de nuevo.\n> ";
            }
        }
        else if (estadoLogin == 1)
        {
            if (cmd == "yes")
            {
                textoTerminal.text += "Warning: Permanently added 'triqui.fi.upm.es' to the list of known hosts.\n";
                textoTerminal.text += "ZZZ.Z@triqui.fi.upm.es's password:\n> ";
                estadoLogin = 2;
            }
            else
            {
                textoTerminal.text += "Operación cancelada.\n> ";
                estadoLogin = 0;
            }
        }
        else if (estadoLogin == 2)
        {
            // Ocultamos la contraseña que se acaba de escribir en el historial

            // Usamos comando.Trim() porque el jugador podría meter espacios sin querer
            if (comando.Trim() == contrasenaCorrecta)
            {
                textoTerminal.text += "\nConexión establecida.\n";
                textoTerminal.text += "Bienvenido a Triqui (triqui.fi.upm.es)\n> ";
                estadoLogin = 3; // Pasamos al terminal normal
                GestorDialogo.Pensar(null,
                    "Por un momento pensé que todo esto iba a acabar aquí.",
                    "Ahora a ver si me acuerdo de lo que nos enseñaron en clase de Sistemas Operativos.",
                    "Lo primero será comprobar qué archivos y carpetas hay aquí.");
            }
            else
            {
                SillaProfesor.Buscar()?.RegistrarFallo();
                // Si falla, volvemos a pedir la contraseña
                textoTerminal.text += "Permission denied, please try again.\n";
                textoTerminal.text += "ZZZ.Z@triqui.fi.upm.es's password:\n> ";
                if (!falloMostrado)
                {
                    falloMostrado = true;
                    GestorDialogo.Pensar(null, "¡Joder! No era esa...");
                }
            }
        }
        else if (estadoLogin == 3)
        {
            // Navegación por el terminal
            if (cmd == "ls")
            {
                if (enCarpetaSecreta)
                {
                    textoTerminal.text += "fichero.txt\n> ";
                    if (!ficheroMostrado)
                    {
                        ficheroMostrado = true;
                        GestorDialogo.Pensar(null,
                            "Parece que hay un fichero de texto. ¿Qué contendrá? Recuerdo que había un comando para mostrar directamente el contenido de un fichero en el terminal...");
                    }
                }
                else
                {
                    textoTerminal.text += "Secreto\n> ";
                    if (!lsMostrado)
                    {
                        lsMostrado = true;
                        GestorDialogo.Pensar(null,
                            "¿Una carpeta llamada “secreto”? Vaya, qué discreto... Quizá el profesor guarde ahí los documentos del examen. Tendré que echar un vistazo dentro.");
                    }
                }
            }
            else if (cmd == "cd secreto")
            {
                enCarpetaSecreta = true;
                textoTerminal.text += "Entrando en el directorio Secreto...\n> ";
            }
            else if (cmd == "cat fichero.txt")
            {
                if (enCarpetaSecreta)
                {
                    textoTerminal.text += "Pegado debajo de la silla...\n> ";
                    var silla = SillaProfesor.Buscar();
                    if (silla == null || !silla.gameObject.activeSelf)
                    {
                        silla?.Desbloquear();
                        GameManager.PuzzleCompletado(gameObject.scene, 1f);
                    }
                    if (!resuelto)
                    {
                        resuelto = true;
                        GestorDialogo.Pensar(null,
                            "¡Ahí está! No me lo puedo creer... ¿De verdad he llegado hasta aquí por un examen?",
                            "Ahora va a casa, mañana apruebo de locos.");
                    }
                }
                else
                    textoTerminal.text += "cat: fichero.txt: No such file or directory\n> ";
            }
            else
            {
                textoTerminal.text += "Comando no reconocido.\n> ";
            }
        }

        inputTerminal.text = "";
        if (!GestorDialogo.EnDialogo) inputTerminal.ActivateInputField();

    }

    private void OnDestroy()
    {
        if (inputTerminal != null) inputTerminal.onSubmit.RemoveListener(ProcesarComando);
    }

}
