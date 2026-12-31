using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Finales : MonoBehaviour
{
    public enum Tipo { Moral, Happy, Bad, Hell, True }
    public GameObject moral, happy, bad, hell, verdadero;
    [SerializeField] private GameObject pantallaTitulo;
    [SerializeField] private GameObject[] titulos;
    [SerializeField] private Button volver;
    [SerializeField] private AudioSource musica;
    [SerializeField] private AudioClip[] musicas;
    [SerializeField] private float duracionTimbre = 4f;
    [SerializeField] private float duracionBus = 2f;
    [SerializeField] private float duracionFundido = 3f;
    [SerializeField] private float volumenBus = 5.5f;
    [SerializeField] private AudioClip sonidoAutobus;
    private GameObject pantallaNegro;
    private AudioSource sonidoBus;
    private Tipo tipoActual;
    private static Tipo? pendiente;

    public static void Cargar(Tipo final)
    {
        pendiente = final;
        SceneManager.LoadScene(Constantes.ESCENAFINALES);
    }

    private void Awake()
    {
        volver.onClick.AddListener(VolverInicio);
        if (pendiente.HasValue) Mostrar(pendiente.Value);
#if UNITY_EDITOR
        else modoPrueba = true;
#endif
        pendiente = null;
    }

#if UNITY_EDITOR
    private bool modoPrueba;

    // solo en el editor: si la escena se abre directamente, teclas 1-5 muestran cada final
    private void Update()
    {
        if (!modoPrueba || GestorDialogo.EnDialogo) return;
        Keyboard teclado = Keyboard.current;
        if (teclado == null) return;
        if (teclado.digit1Key.wasPressedThisFrame) Mostrar(Tipo.Moral);
        else if (teclado.digit2Key.wasPressedThisFrame) Mostrar(Tipo.Happy);
        else if (teclado.digit3Key.wasPressedThisFrame) Mostrar(Tipo.Bad);
        else if (teclado.digit4Key.wasPressedThisFrame) Mostrar(Tipo.Hell);
        else if (teclado.digit5Key.wasPressedThisFrame) Mostrar(Tipo.True);
    }
#endif

    public void Mostrar(Tipo final)
    {
        tipoActual = final;
        moral.SetActive(final == Tipo.Moral);
        happy.SetActive(final == Tipo.Happy);
        bad.SetActive(final == Tipo.Bad);
        hell.SetActive(final == Tipo.Hell);
        verdadero.SetActive(final == Tipo.True);

        if (musica != null && musicas != null && (int)final < musicas.Length && musicas[(int)final] != null)
        {
            musica.clip = musicas[(int)final];
            musica.Play();
        }

        switch (final)
        {
            case Tipo.Moral:
                StartCoroutine(SecuenciaMoral());
                break;

            case Tipo.Happy:
                GestorDialogo.Mostrar(new[]
                {
                    LineaDialogo.Normal("¡Hombre, por fin! ¿Por qué has tardado tanto?", "María"),
                    LineaDialogo.Normal("Ah... Nada, estaba pensando si volver a casa o quedarme a estudiar. Al final me he quedado.", "Alumno Alúmnez"),
                    LineaDialogo.Normal("Pues menos mal. Venga, siéntate, que te hemos guardado un sitio.", "María"),
                    LineaDialogo.Normal("Espera... ¿Y vosotros dos qué hacéis aquí?", "Alumno Alúmnez"),
                    LineaDialogo.Normal("No te hemos visto en el autobús y pensábamos que ya te habías venido a la biblioteca.", "Juan"),
                    LineaDialogo.Normal("Además, María también nos ha escrito para estudiar juntos. Total, estamos todos igual de perdidos.", "Patricio"),
                    LineaDialogo.Normal("¡Cuantos más seamos, mejor! Seguro que entre todos conseguimos sacar algo en claro.", "María"),
                    LineaDialogo.Pensamiento("Ah... Así que también había invitado a estos dos. Pues yo pensaba que íbamos a estar solos María y yo..."),
                    LineaDialogo.Normal("¿Qué haces ahí de pie? ¡Siéntate, anda!", "Juan"),
                    LineaDialogo.Normal("Sí, sí... Ya voy.", "Alumno Alúmnez")
                }, MostrarTitulo);
                break;

            case Tipo.Bad:
                GestorDialogo.Mostrar(new[]
                {
                    LineaDialogo.Normal("¿Se puede saber qué estás haciendo aquí?", "BOSS"),
                    LineaDialogo.Normal("¡Ah! Yo... Bueno... Puedo explicarlo.", "Alumno Alúmnez"),
                    LineaDialogo.Normal("¿Explicarme qué? ¿Que estabas intentando infiltrar para conseguir las soluciones del examen de mañana?", "BOSS"),
                    LineaDialogo.Normal("No, es que... Estaba muy agobiado por el examen y...", "Alumno Alúmnez"),
                    LineaDialogo.Normal("Eso no justifica lo que has hecho. Deberías haber pensado en las consecuencias antes.", "BOSS"),
                    LineaDialogo.Normal("Por favor, no volverá a ocurrir. Le prometo que...", "Alumno Alúmnez"),
                    LineaDialogo.Normal("Tendrás un suspenso en la evaluación y no podrás presentarte a los siguientes exámenes hasta la convocatoria de julio.", "BOSS"),
                    LineaDialogo.Normal("Espero que aproveches estos meses para estudiar y reflexionar sobre lo que has hecho.", "BOSS")
                }, MostrarTitulo);
                break;

            case Tipo.Hell:
                // FONDO NEGRO: la noche después del robo, antes del examen.
                hell.SetActive(false);
                MostrarPantallaNegro(true);
                GestorDialogo.Pensar(() =>
                {
                    MostrarPantallaNegro(false);
                    hell.SetActive(true);
                    GestorDialogo.Pensar(MostrarTitulo,
                        "¿Pero qué coño es esto?",
                        "¿¿¿¿¿Por qué el examen ha cambiado????",
                        "No puede ser... Creía que no había dejado ningún rastro.",
                        "Toda la noche escondiéndome de los guardias, arriesgándome a que me expulsaran y memorizando las soluciones... ¿Para esto?");
                },
                    "Entonces… Hoy es el día del examen.",
                    "Después de robar las respuestas con éxito me he dedicado a estudiarlo toda una noche.",
                    "Cuando salgan las notas, les voy a flipar.",
                    "El chico que sacaba ceros ahora se va a sacar un 10 por la cara.",
                    "…",
                    "Ya puedo entrar a la sala, todo está a mis poderes.",
                    "Espero que María y los otros también tengan suerte.");
                break;

            case Tipo.True:
                StartCoroutine(SecuenciaTrue());
                break;
        }
    }

    /// <summary>
    /// Moral ending: FONDO NEGRO con el sonido del autobús, el BGM entra poco a
    /// poco y después aparece el CG con el diálogo.
    /// </summary>
    private IEnumerator SecuenciaMoral()
    {
        moral.SetActive(false);
        MostrarPantallaNegro(true);

        AudioSource bus = ObtenerSonidoBus();
        if (bus != null && !bus.isPlaying) bus.Play();
        float volumenMusica = musica != null ? musica.volume : 1f;
        if (musica != null) musica.volume = 0f;

        yield return new WaitForSeconds(duracionBus);

        float t = 0f;
        while (t < duracionFundido)
        {
            t += Time.unscaledDeltaTime;
            if (musica != null)
                musica.volume = Mathf.Lerp(0f, volumenMusica, Mathf.Clamp01(t / duracionFundido));
            yield return null;
        }
        if (musica != null) musica.volume = volumenMusica;

        MostrarPantallaNegro(false);
        moral.SetActive(true);
        if (bus != null) bus.Stop();

        GestorDialogo.Pensar(MostrarTitulo,
            "No. No merece la pena arriesgarlo todo por un examen.",
            "Volveré a casa, estudiaré lo que pueda y mañana será lo que tenga que ser.",
            "Espero no arrepentirme mañana...");
    }

    /// <summary>
    /// Crea (una vez) el bucle de sonido del autobús.
    /// </summary>
    private AudioSource ObtenerSonidoBus()
    {
        if (sonidoBus == null)
        {
            if (sonidoAutobus == null) return null;
            sonidoBus = gameObject.AddComponent<AudioSource>();
            sonidoBus.clip = sonidoAutobus;
            sonidoBus.loop = true;
            sonidoBus.playOnAwake = false;
            sonidoBus.volume = volumenBus;
            if (musica != null) sonidoBus.outputAudioMixerGroup = musica.outputAudioMixerGroup;
        }
        return sonidoBus;
    }

    /// <summary>
    /// True ending: pantalla negra durante el timbre (3x5), CG y diálogo al terminar.
    /// </summary>
    private IEnumerator SecuenciaTrue()
    {
        verdadero.SetActive(false);
        MostrarPantallaNegro(true);
        yield return new WaitForSeconds(duracionTimbre);
        MostrarPantallaNegro(false);
        verdadero.SetActive(true);
        GestorDialogo.Pensar(MostrarTitulo,
            "¿Eh...? ¿Mi habitación?",
            "Un momento... ¿Y las soluciones del examen?",
            "No puede ser... ¿¡Ha sido todo un sueño!?");
    }

    /// <summary>
    /// Crea (una vez) y activa/desactiva un overlay negro a pantalla completa.
    /// </summary>
    private void MostrarPantallaNegro(bool activa)
    {
        if (pantallaNegro == null)
        {
            Canvas canvas = GetComponentInParent<Canvas>();
            if (canvas == null) return;
            pantallaNegro = new GameObject("PantallaNegro", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            pantallaNegro.transform.SetParent(canvas.transform, false);
            RectTransform rt = (RectTransform)pantallaNegro.transform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            UnityEngine.UI.Image imagen = pantallaNegro.GetComponent<UnityEngine.UI.Image>();
            imagen.color = Color.black;
            imagen.raycastTarget = false;
            pantallaNegro.SetActive(false);
        }
        pantallaNegro.SetActive(activa);
    }

    private void MostrarTitulo()
    {
        pantallaTitulo.SetActive(true);
        foreach (GameObject titulo in titulos)
            titulo.SetActive(titulo == titulos[(int)tipoActual]);
        volver.Select();
    }

    private void VolverInicio()
    {
        SceneManager.LoadScene(Constantes.ESCENAINICIO);
    }
}
