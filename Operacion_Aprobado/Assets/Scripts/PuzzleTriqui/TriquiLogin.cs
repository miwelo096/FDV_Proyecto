using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;

public class TriquiLogin : MonoBehaviour
{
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

        // Configuramos el input para que al pulsar Enter se envíe el comando
        inputTerminal.onSubmit.AddListener(ProcesarComando);
        inputTerminal.ActivateInputField();
    }

    void LateUpdate()
    {
        if (PauseMenu.IsPaused || InputManager.PausaPulsadaEsteFrame)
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
        GameManager.SalirPuzzle(gameObject.scene);
    }

    // LÓGICA DEL TERMINAL

    public void ProcesarComando(string comando)
    {
        if (!isActiveAndEnabled || panelTerminal == null || !panelTerminal.activeInHierarchy ||
            PauseMenu.IsPaused || InputManager.PausaPulsadaEsteFrame ||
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
            }
            else
            {
                SillaProfesor.Buscar()?.RegistrarFallo();
                // Si falla, volvemos a pedir la contraseña
                textoTerminal.text += "Permission denied, please try again.\n";
                textoTerminal.text += "ZZZ.Z@triqui.fi.upm.es's password:\n> ";
            }
        }
        else if (estadoLogin == 3)
        {
            // Navegación por el terminal
            if (cmd == "ls")
            {
                if (enCarpetaSecreta)
                    textoTerminal.text += "fichero.txt\n> ";
                else
                    textoTerminal.text += "Secreto\n> ";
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
        inputTerminal.ActivateInputField();

    }

    private void OnDestroy()
    {
        if (inputTerminal != null) inputTerminal.onSubmit.RemoveListener(ProcesarComando);
    }

}
