using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;



public class MenuInicio : MonoBehaviour
{
    [Header("Paneles de UI")]
    [SerializeField] private GameObject panelPrincipal; // El panel con Start, Load, Exit
    [SerializeField] private GameObject panelLoad;      // El panel que muestra la lista de guardados
    [SerializeField] private GameObject panelOptions;   // El panel que muestra las opciones

    [Header("Botones Principales")]
    [SerializeField] private Button botonLoadGame; // Para desactivarlo si no hay partidas guardadas

    [Header("Lista de Carga (Load)")]
    [SerializeField] private Transform contenedorListaLoad;
    [SerializeField] private GameObject prefabBotonGuardado;

    private void Start()
    {
        GameAsserts.IsValidReference(panelPrincipal, $"panelPrincipal ({name})");
        GameAsserts.IsValidReference(panelLoad, $"panelLoad ({name})");
        GameAsserts.IsValidReference(botonLoadGame, $"botonLoadGame ({name})");
        GameAsserts.IsValidReference(contenedorListaLoad, $"contenedorListaLoad ({name})");
        GameAsserts.IsValidReference(prefabBotonGuardado, $"prefabBotonGuardado ({name})");

        if (panelPrincipal == null || panelLoad == null || panelOptions == null || botonLoadGame == null ||
            contenedorListaLoad == null || prefabBotonGuardado == null)
        {
            Debug.LogError("MenuInicio: faltan referencias de la interfaz.", this);
            enabled = false;
            return;
        }
        panelPrincipal.SetActive(true);
        panelLoad.SetActive(false);
        panelOptions.SetActive(false);

        // Si no hay guardados, desactivamos el botón de Load Game
        ActualizarEstadoBotonLoad();
    }

    private void ActualizarEstadoBotonLoad()
    {
        if (botonLoadGame != null)
        {
            // El botón se activa solo si hay 1 o más guardados
            botonLoadGame.interactable = SaveManager.Instance != null && SaveManager.Instance.allSaves.Count > 0;
        }
    }

    // BOTONES PRINCIPALES
    public void OnClickStartGame()
    {

        // Nos aseguramos de que no haya un guardado pendiente de cargar
        if (SaveManager.Instance != null) SaveManager.Instance.CancelarCargaPendiente();

        SaveManager.objetosRecogidos.Clear();
        SceneManager.LoadScene(Constantes.ESCENAPARADA);
    }

    public void OnClickLoadGame()
    {
        if (SaveManager.Instance == null || SaveManager.Instance.allSaves.Count == 0)
        {
            Debug.LogWarning("No hay partidas guardadas para cargar.");
            return;
        }

        // Ocultamos el menú principal y mostramos la lista de guardados
        panelPrincipal.SetActive(false);
        panelLoad.SetActive(true);

        RellenarListaDeCarga();
    }

    public void OnClickOptions()
    {
        panelPrincipal.SetActive(false);
        panelOptions.SetActive(true);
    }

    public void OnClickExitGame()
    {
        Application.Quit();

        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }

    // PANEL DE CARGA (LOAD)

    private void RellenarListaDeCarga()
    {
        if (SaveManager.Instance == null) return;
        ListaGuardadosUI.Rellenar(contenedorListaLoad, prefabBotonGuardado,
            SaveManager.Instance.allSaves, CargarPartidaSeleccionada);
    }

    private void CargarPartidaSeleccionada(ClaseSave save)
    {

        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.LoadSave(save);
        }
    }

    // Botón para volver atrás desde el panel de carga al menú principal
    public void OnClickLoadVolverAtras()
    {
        panelLoad.SetActive(false);
        panelPrincipal.SetActive(true);
        ActualizarEstadoBotonLoad();
    }

    public void OnClickOptionsVolverAtras()
    {
        panelOptions.SetActive(false);
        panelPrincipal.SetActive(true);
    }
}
