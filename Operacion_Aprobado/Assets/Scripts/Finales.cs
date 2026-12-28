using UnityEngine;
using UnityEngine.SceneManagement;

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
                GestorDialogo.Pensar(null,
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
                });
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
                });
                break;

            case Tipo.Hell:
                GestorDialogo.Pensar(null,
                    "¿Pero qué coño es esto?",
                    "¿¿¿¿¿Por qué el examen ha cambiado????",
                    "No puede ser... Creía que no había dejado ningún rastro.",
                    "Toda la noche escondiéndome de los guardias, arriesgándome a que me expulsaran y memorizando las soluciones... ¿Para esto?");
                break;

            case Tipo.True:
                GestorDialogo.Pensar(null,
                    "¿Eh...? ¿Mi habitación?",
                    "Un momento... ¿Y las soluciones del examen?",
                    "No puede ser... ¿¡Ha sido todo un sueño!?");
                break;
        }
    }
}
