using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using TMPro;

public class Finales : MonoBehaviour
{
    public enum Tipo { Moral, Happy, Bad, Hell, True }
    public GameObject moral, happy, bad, hell, verdadero;
    private static Tipo? pendiente;

    public static void Cargar(Tipo final)
    {
        pendiente = final;
        SceneManager.LoadScene(Constantes.ESCENAFINALES);
    }

    private void Awake()
    {
        if (pendiente.HasValue) Mostrar(pendiente.Value);
        pendiente = null;
    }

    public void Mostrar(Tipo final)
    {
        moral.SetActive(final == Tipo.Moral);
        happy.SetActive(final == Tipo.Happy);
        bad.SetActive(final == Tipo.Bad);
        hell.SetActive(final == Tipo.Hell);
        verdadero.SetActive(final == Tipo.True);

        switch (final)
        {
            case Tipo.Moral:
                GestorDialogo.Pensar(MostrarTitulo,
                    "No. No merece la pena arriesgarlo todo por un examen.",
                    "Volveré a casa, estudiaré lo que pueda y mañana será lo que tenga que ser.",
                    "Espero no arrepentirme mañana...");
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
                GestorDialogo.Pensar(MostrarTitulo,
                    "¿Pero qué coño es esto?",
                    "¿¿¿¿¿Por qué el examen ha cambiado????",
                    "No puede ser... Creía que no había dejado ningún rastro.",
                    "Toda la noche escondiéndome de los guardias, arriesgándome a que me expulsaran y memorizando las soluciones... ¿Para esto?");
                break;

            case Tipo.True:
                GestorDialogo.Pensar(MostrarTitulo,
                    "¿Eh...? ¿Mi habitación?",
                    "Un momento... ¿Y las soluciones del examen?",
                    "No puede ser... ¿¡Ha sido todo un sueño!?");
                break;
        }
    }

    private void MostrarTitulo()
    {
        string titulo = verdadero.activeSelf ? "TRUE ENDING - TODO UN SUEÑO"
            : moral.activeSelf ? "MORAL ENDING - OTRO DÍA NORMAL"
            : bad.activeSelf ? "BAD ENDING - TE HAS JODIDO"
            : hell.activeSelf ? "HELL ENDING - TE HAN PILLADO"
            : "HAPPY ENDING - GOOD GUYS";

        GameObject pantalla = new GameObject("Título del final", typeof(RectTransform), typeof(Image));
        pantalla.transform.SetParent(transform, false);
        RectTransform fondo = (RectTransform)pantalla.transform;
        fondo.anchorMin = Vector2.zero;
        fondo.anchorMax = Vector2.one;
        fondo.offsetMin = fondo.offsetMax = Vector2.zero;
        pantalla.GetComponent<Image>().color = new Color(0.06f, 0.06f, 0.06f, 0.92f);

        GameObject texto = new GameObject("Título", typeof(RectTransform), typeof(TextMeshProUGUI));
        texto.transform.SetParent(fondo, false);
        RectTransform tituloRect = (RectTransform)texto.transform;
        tituloRect.anchorMin = new Vector2(0.08f, 0.48f);
        tituloRect.anchorMax = new Vector2(0.92f, 0.74f);
        tituloRect.offsetMin = tituloRect.offsetMax = Vector2.zero;
        var etiqueta = texto.GetComponent<TextMeshProUGUI>();
        etiqueta.text = titulo;
        etiqueta.alignment = TextAlignmentOptions.Center;
        etiqueta.color = Color.white;
        etiqueta.fontStyle = FontStyles.Bold;
        etiqueta.enableAutoSizing = true;
        etiqueta.fontSizeMin = 18;
        etiqueta.fontSizeMax = 48;
        etiqueta.raycastTarget = false;

        GameObject boton = new GameObject("Volver al Menu de Inicio", typeof(RectTransform), typeof(Image), typeof(Button));
        boton.transform.SetParent(fondo, false);
        RectTransform botonRect = (RectTransform)boton.transform;
        botonRect.anchorMin = new Vector2(0.35f, 0.30f);
        botonRect.anchorMax = new Vector2(0.65f, 0.40f);
        botonRect.offsetMin = botonRect.offsetMax = Vector2.zero;
        boton.GetComponent<Image>().color = new Color(0.92f, 0.92f, 0.92f);
        Button accion = boton.GetComponent<Button>();
        accion.targetGraphic = boton.GetComponent<Image>();
        accion.onClick.AddListener(() => SceneManager.LoadScene(Constantes.ESCENAINICIO));

        GameObject nombre = new GameObject("Texto", typeof(RectTransform), typeof(TextMeshProUGUI));
        nombre.transform.SetParent(botonRect, false);
        RectTransform nombreRect = (RectTransform)nombre.transform;
        nombreRect.anchorMin = Vector2.zero;
        nombreRect.anchorMax = Vector2.one;
        nombreRect.offsetMin = nombreRect.offsetMax = Vector2.zero;
        var etiquetaBoton = nombre.GetComponent<TextMeshProUGUI>();
        etiquetaBoton.text = "Volver al Menu de Inicio";
        etiquetaBoton.alignment = TextAlignmentOptions.Center;
        etiquetaBoton.color = Color.black;
        etiquetaBoton.enableAutoSizing = true;
        etiquetaBoton.fontSizeMin = 12;
        etiquetaBoton.fontSizeMax = 28;
        etiquetaBoton.raycastTarget = false;

        if (FindAnyObjectByType<EventSystem>() == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        EventSystem.current?.SetSelectedGameObject(boton);
    }
}
