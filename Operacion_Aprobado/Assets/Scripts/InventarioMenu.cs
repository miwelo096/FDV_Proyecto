using UnityEngine;

public class InventarioMenu : MonoBehaviour
{
    [SerializeField] private GameObject inventoryPanel;
    public static bool IsInventoryOpen { get; private set; }





    void Awake()
    {
        IsInventoryOpen = false;

        GameAsserts.IsValidReference(inventoryPanel, $"inventaryPanel ({name})");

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
            CerrarIventario();
        }
    }

    /// <summary>
    /// Abre el inventario activando sus paneles y deteniendo el tiempo.
    /// </summary>
    void AbrirInventario()
    {
        if (inventoryPanel == null) return;

        IsInventoryOpen = true;
        inventoryPanel.SetActive(true);
    }

    /// <summary>
    /// Cierra el inventario desactivando sus paneles y reactivando el tiempo.
    /// </summary>
    void CerrarIventario()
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
