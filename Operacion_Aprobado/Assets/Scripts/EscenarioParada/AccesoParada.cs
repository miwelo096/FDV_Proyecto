using UnityEngine;

public class AccesoParada : MonoBehaviour, IInteractuable
{
    public ParadaAutobus parada;
    public bool esAutobus;
    public GameObject aviso;
    public GameObject canvasInteraccion => aviso;

    public void Interactuar()
    {
        if (GameManager.JuegoBloqueado) return;
        if (esAutobus) parada.PreguntarRegreso();
        else parada.Entrar();
    }
}
