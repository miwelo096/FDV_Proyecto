using UnityEngine;

public class OptionsMenu : MonoBehaviour
{
    [SerializeField] private GameObject optionsPanel;
    public static bool IsOptionsOpen { get; private set; }





    void Awake()
    {
        IsOptionsOpen = false;

        GameAsserts.IsValidReference(optionsPanel, $"optionsPanel ({name})");

        if (optionsPanel == null)
        {
            Debug.LogError("OptionsMenu: falta el panel de opciones.", this);
            enabled = false;
            return;
        }
        optionsPanel.SetActive(false);
    }

    /// <summary>
    /// Si el menu de opciones está abierto, lo cierra
    /// y si está cerrado, lo abre.
    /// </summary>
    public void AlternarOptions()
    {
        if (!isActiveAndEnabled) return;
        if (!IsOptionsOpen)
        {
            AbrirOptions();
        }
        else
        {
            CerrarOptions();
        }
    }

    /// <summary>
    /// Abre el panel del opciones dentro de la pausa.
    /// </summary>
    void AbrirOptions()
    {
        if (optionsPanel == null) return;

        IsOptionsOpen = true;
        optionsPanel.SetActive(true);
    }

    /// <summary>
    /// Cierra el panel del opciones.
    /// </summary>
    void CerrarOptions()
    {
        if (optionsPanel == null) return;

        IsOptionsOpen = false;
        optionsPanel.SetActive(false);
    }

    private void OnDisable()
    {
        IsOptionsOpen = false;
        if (optionsPanel != null) optionsPanel.SetActive(false);
    }
}
