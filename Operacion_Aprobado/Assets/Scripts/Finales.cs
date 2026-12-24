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
    }
}
