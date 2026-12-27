using UnityEngine;

public class PersonajeDialogo : MonoBehaviour, IInteractuable
{
    [SerializeField] private DatosDialogo conversacion;
    [SerializeField] private GameObject avisoInteraccion;

    public GameObject canvasInteraccion => avisoInteraccion;

    public void Interactuar()
    {
        if (GameManager.JuegoBloqueado) return;
        IniciarConversacion();
    }

    public void IniciarConversacion()
    {
        if (conversacion == null)
        {
            Debug.LogWarning("PersonajeDialogo: falta la conversación.", this);
            return;
        }

        GestorDialogo.Mostrar(conversacion);
    }
}
