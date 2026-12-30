using UnityEngine;

public class InventarioMenu : MonoBehaviour
{
    [SerializeField] private GameObject inventoryPanel;
    public static bool IsInventoryOpen { get; private set; }





    void Awake()
    {
        IsInventoryOpen = false;

        GameAsserts.IsValidReference(inventoryPanel, $"inventoryPanel ({name})");

        if (inventoryPanel == null)
        {
            Debug.LogError("InventarioMenu: falta el panel de inventario.", this);
            enabled = false;
            return;
        }
        inventoryPanel.SetActive(false);
    }




    /// <summary>
    /// Si el inventario está abierto, lo cierra
    /// y si está cerrado, lo abre.
    /// </summary>
    public void AlternarInventario()
    {
        if (!isActiveAndEnabled) return;
        if (!IsInventoryOpen)
        {
            AbrirInventario();
        }
        else
        {
            CerrarInventario();
        }
    }

    /// <summary>
    /// Abre el panel del inventario dentro de la pausa.
    /// </summary>
    void AbrirInventario()
    {
        if (inventoryPanel == null) return;

        IsInventoryOpen = true;
        inventoryPanel.SetActive(true);
    }

    /// <summary>
    /// Cierra el panel del inventario.
    /// </summary>
    void CerrarInventario()
    {
        if (inventoryPanel == null) return;

        IsInventoryOpen = false;
        inventoryPanel.SetActive(false);
    }

    private void OnDisable()
    {
        IsInventoryOpen = false;
        if (inventoryPanel != null) inventoryPanel.SetActive(false);
    }
}
