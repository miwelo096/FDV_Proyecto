using System.Collections;
using TMPro;
using UnityEngine;

public class EduroamLogin : MonoBehaviour
{
    [Header("Referencias de UI")]
    public TMP_InputField campoUsuario;
    public TMP_InputField campoContrasena;
    public TextMeshProUGUI textoError; // Un texto para mostrar si fallan los datos

    private bool comprobando;
    private bool saliendo;

    void Start()
    {
        if (campoUsuario == null)
        {
            Debug.LogError($"No asignado input field a campoUsuario ({name})");
        }
        if (campoContrasena == null)
        {
            Debug.LogError($"No asignado input field a campoContrasena ({name})");
        }
        if (textoError == null)
        {
            Debug.LogError($"No asignado input field a textoError ({name})");
        }
        if (campoUsuario == null || campoContrasena == null || textoError == null)
            enabled = false;
    }

    public void PulsarConectar()
    {
        if (!isActiveAndEnabled || comprobando || saliendo || PauseMenu.IsPaused ||
            InputManager.PausaPulsadaEsteFrame) return;

        comprobando = true;
        StartCoroutine(ComprobarConexion());
    }

    // Función que se ejecutará al pulsar el botón "Conectar"
    IEnumerator ComprobarConexion()
    {
        string usuarioInput = campoUsuario.text.Trim();
        string contrasenaInput = campoContrasena.text;

        if (usuarioInput == Constantes.USUARIOCORRECTO &&
            contrasenaInput == Constantes.CONTRASEÑACORRECTA)
        {
            GameManager.eduroamConectado = true;
            Debug.Log($"[Eduroam] eduroamConectado = {GameManager.eduroamConectado}");
            GameManager.PuzzleCompletado(gameObject.scene, 1.5f);

            if (textoError != null)
            {
                textoError.text = "Datos correctos.";
                textoError.color = Color.green;
            }

            float espera = 1.5f;
            while (espera > 0f)
            {
                yield return null;
                if (!PauseMenu.IsPaused && !InputManager.PausaPulsadaEsteFrame)
                    espera -= Time.deltaTime;
            }

            yield return new WaitUntil(() =>
                !PauseMenu.IsPaused &&
                !InputManager.PausaPulsadaEsteFrame);

            PulsarCancelar();
        }
        else
        {
            GameManager.eduroamConectado = false;

            if (textoError != null)
            {
                textoError.text = "Datos incorrectos. Inténtalo de nuevo.";
                textoError.color = Color.red;
            }

            campoContrasena.text = "";
            comprobando = false;
        }
    }

    // Función que se ejecutará al pulsar el botón "Cancelar"
    public void PulsarCancelar()
    {
        if (saliendo || PauseMenu.IsPaused || InputManager.PausaPulsadaEsteFrame) return;
        saliendo = true;
        StopAllCoroutines();
        comprobando = false;
        GameManager.SalirPuzzle(gameObject.scene);
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        comprobando = false;
        saliendo = false;
    }
}