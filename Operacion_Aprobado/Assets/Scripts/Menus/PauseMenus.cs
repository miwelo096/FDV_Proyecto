using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-100)]
public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;

    public static bool IsPaused { get; private set; }

    private readonly Dictionary<Selectable, bool> controlesAntesDePausa =
        new Dictionary<Selectable, bool>();

    private readonly Dictionary<ScrollRect, bool> scrollAntesDePausa =
        new Dictionary<ScrollRect, bool>();

    private readonly Dictionary<ScrollRect, Vector2> velocidadesAntesDePausa =
        new Dictionary<ScrollRect, Vector2>();

    private bool restauracionPendiente;

    public InventarioMenu inventarioMenu;
    public LoadMenu loadMenu;
    public OptionsMenu optionsMenu;



    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ReiniciarEstado()
    {
        IsPaused = false;
    }

    private void Awake()
    {
        GameAsserts.IsValidReference(inventarioMenu, $"inventarioMenu ({name})");
        GameAsserts.IsValidReference(loadMenu, $"loadMenu ({name})");

        if (pausePanel == null)
        {
            Debug.LogError(
                "PauseMenu: falta asignar el panel de pausa.",
                this);
            enabled = false;
            return;
        }

        pausePanel.SetActive(false);
    }

    private void Update()
    {
        if (IsPaused ||
            !restauracionPendiente ||
            InputManager.PausaPulsadaEsteFrame)
        {
            return;
        }

        Mouse raton = Mouse.current;

        // Una pulsación anterior debe terminar con la UI bloqueada.
        if (raton != null &&
            (raton.leftButton.wasReleasedThisFrame ||
             (raton.leftButton.isPressed &&
              !raton.leftButton.wasPressedThisFrame)))
        {
            return;
        }

        RestaurarUI();
    }

    public void Pause()
    {
        if (IsPaused || !isActiveAndEnabled || pausePanel == null)
            return;

        IsPaused = true;
        SonidoUI.Reproducir("SFX/sfx_sounds_pause1_in");

        GameManager.AplicarEstadoGlobal();

        // Para que aparezca lo primero el inventario
        if (inventarioMenu != null && !InventarioMenu.IsInventoryOpen)
        {
            inventarioMenu.AlternarInventario();
        }

        if (loadMenu != null && LoadMenu.IsLoadMenuOpen)
        {
            loadMenu.AlternarLoad();
        }

        restauracionPendiente = false;

        BloquearUI();
        pausePanel.SetActive(true);

        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);
    }

    public void Resume()
    {
        if (!IsPaused) return;

        if (inventarioMenu != null && InventarioMenu.IsInventoryOpen)
        {
            inventarioMenu.AlternarInventario();
        }

        if (loadMenu != null && LoadMenu.IsLoadMenuOpen)
        {
            loadMenu.AlternarLoad();
        }

        IsPaused = false;
        SonidoUI.Reproducir("SFX/sfx_sounds_pause1_out");

        GameManager.AplicarEstadoGlobal();

        if (pausePanel != null)
            pausePanel.SetActive(false);

        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);

        restauracionPendiente = true;
    }


    public void OnClickInventario()
    {
        if (!IsPaused || InventarioMenu.IsInventoryOpen) return;

        if (loadMenu != null && LoadMenu.IsLoadMenuOpen)
        {
            loadMenu.AlternarLoad();
        }
        if (optionsMenu != null && OptionsMenu.IsOptionsOpen)
        {
            optionsMenu.AlternarOptions();
        }

        if (inventarioMenu != null) inventarioMenu.AlternarInventario();
    }


    public void OnClickOptions()
    {
        if (!IsPaused || OptionsMenu.IsOptionsOpen) return;
    
        if (inventarioMenu != null && InventarioMenu.IsInventoryOpen)
        {
            inventarioMenu.AlternarInventario();
        }
        if (loadMenu != null && LoadMenu.IsLoadMenuOpen)
        {
            loadMenu.AlternarLoad();
        }

        if (optionsMenu != null) optionsMenu.AlternarOptions();
    }

    public void OnClickLoadMenu()
    {
        if (!IsPaused || LoadMenu.IsLoadMenuOpen) return;

        if (inventarioMenu != null && InventarioMenu.IsInventoryOpen)
        {
            inventarioMenu.AlternarInventario();
        }
        if (optionsMenu != null && OptionsMenu.IsOptionsOpen)
        {
            optionsMenu.AlternarOptions();
        }

        if (loadMenu != null) loadMenu.AlternarLoad();
    }


    public void Quit()
    {
        if (!IsPaused) return;

        IsPaused = false;

        if (pausePanel != null)
            pausePanel.SetActive(false);

        SceneManager.LoadScene(Constantes.ESCENAINICIO);
    }

    private void BloquearUI()
    {
        MenuLibro menuLibro = MenuLibro.Instance;

        foreach (Selectable control in FindObjectsByType<Selectable>(
            FindObjectsInactive.Include))
        {
            if (control.transform.IsChildOf(pausePanel.transform))
                continue;
            
            if (menuLibro != null && menuLibro.PerteneceAlLibro(control.transform))
                continue;

            if (!controlesAntesDePausa.ContainsKey(control))
            {
                controlesAntesDePausa.Add(
                                control, control.interactable);
            }

            control.interactable = false;
        }

        foreach (ScrollRect scroll in FindObjectsByType<ScrollRect>(
            FindObjectsInactive.Include))
        {
            if (scroll.transform.IsChildOf(pausePanel.transform))
                continue;

            if (menuLibro != null && menuLibro.PerteneceAlLibro(scroll.transform))
                continue;

            if (!scrollAntesDePausa.ContainsKey(scroll))
            {
                scrollAntesDePausa.Add(scroll, scroll.enabled);
                velocidadesAntesDePausa.Add(scroll, scroll.velocity);
            }

            scroll.enabled = false;
        }
    }

    private void RestaurarUI()
    {
        foreach (var estado in controlesAntesDePausa)
        {
            if (estado.Key != null)
                estado.Key.interactable = estado.Value;
        }

        foreach (var estado in scrollAntesDePausa)
        {
            ScrollRect scroll = estado.Key;

            if (scroll == null)
                continue;

            scroll.enabled = estado.Value;

            if (estado.Value &&
                velocidadesAntesDePausa.TryGetValue(
                    scroll, out Vector2 velocidad))
            {
                scroll.velocity = velocidad;
            }
        }

        controlesAntesDePausa.Clear();
        scrollAntesDePausa.Clear();
        velocidadesAntesDePausa.Clear();
        restauracionPendiente = false;
    }

    private void OnDisable()
    {
        Resume();
        RestaurarUI();
    }
}
