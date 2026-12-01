using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class LoadMenu : MonoBehaviour
{
    [Header("Paneles")]
    [SerializeField] private GameObject loadPanel; // El panel que contiene la lista de partidas

    [Header("Lista de Carga")]
    [SerializeField] private Transform contenedorLista;
    [SerializeField] private GameObject prefabBotonGuardado;

    public static bool IsLoadMenuOpen { get; private set; }

    private void Awake()
    {
        IsLoadMenuOpen = false;

        GameAsserts.IsValidReference(loadPanel, $"loadPanel ({name})");
        GameAsserts.IsValidReference(contenedorLista, $"contenedorLista ({name})");
        GameAsserts.IsValidReference(prefabBotonGuardado, $"prefabBotonGuardado ({name})");

        if (loadPanel != null) loadPanel.SetActive(false);
    }


    public void AlternarLoad()
    {
        if (!isActiveAndEnabled) return;
        if (!IsLoadMenuOpen)
        {
            AbrirLoadMenu();
        }
        else
        {
            CerrarLoadMenu();
        }
    }

    // Abre el panel de carga y rellena la lista con los guardados disponibles
    void AbrirLoadMenu()
    {
        if (loadPanel == null) return;

        IsLoadMenuOpen = true;
        loadPanel.SetActive(true);

        RellenarLista();
    }

    // Cierra el panel de carga
    void CerrarLoadMenu()
    {
        if (loadPanel == null) return;

        IsLoadMenuOpen = false;
        loadPanel.SetActive(false);
    }

    // Rellena la lista con los botones de las partidas guardadas
    private void RellenarLista()
    {
        if (SaveManager.Instance == null)
        {
            Debug.LogError("LoadMenu: falta un SaveManager activo.", this);
            return;
        }
        ListaGuardadosUI.Rellenar(contenedorLista, prefabBotonGuardado,
            SaveManager.Instance.allSaves, CargarPartidaSeleccionada);
    }

    private void CargarPartidaSeleccionada(ClaseSave save)
    {

        CerrarLoadMenu();

        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.LoadSave(save);
        }
    }

    private void OnDisable()
    {
        IsLoadMenuOpen = false;
        if (loadPanel != null) loadPanel.SetActive(false);
    }
}
