using UnityEngine;
using UnityEngine.UI;

public class VentanaRecompensa : MonoBehaviour
{
    [SerializeField] private ObjetoMoneda moneda;
    [SerializeField] private Image icono;
    [SerializeField] private Text mensaje;
    [SerializeField] private Button salir;

    public void Mostrar()
    {
        if (gameObject.activeSelf) return;

        var hoja = DatosHoja.Buscar(gameObject.scene.name);
        if (hoja != null)
        {
            hoja.MarcarResuelta(FindAnyObjectByType<Inventario>());
            moneda = hoja.Recompensa;
        }

        icono.sprite = moneda.spriteInventario;
        icono.color = moneda.color;
        mensaje.text = $"¡Has conseguido un {moneda.id}!";
        salir.onClick.AddListener(Salir);
        gameObject.SetActive(true);
    }

    private void Salir()
    {
        if (PauseMenu.IsPaused || InputManager.PausaPulsadaEsteFrame) return;
        salir.interactable = false;
        string monedaId = moneda != null ? moneda.id : null;
        GameManager.SalirPuzzle(gameObject.scene, () => GameManager.DialogoTrasPuzzle(monedaId));
    }
}
