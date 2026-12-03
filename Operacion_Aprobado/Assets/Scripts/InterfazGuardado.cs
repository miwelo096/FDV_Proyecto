using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System;

public class InterfazGuardado : MonoBehaviour
{
    [Header("UI de Guardado")]
    [SerializeField] private Transform ListaDeGuardados;    // Contenedor donde se instancian los botones de guardados existentes
    [SerializeField] private GameObject ButtonPrefab; // Prefab de botón para cada guardado
    [SerializeField] private Button newSaveButton;    // Botón "Nuevo guardado"


    public static event Action OnCloseGuardado;

    void Awake()
    {
        GameAsserts.IsValidReference(ListaDeGuardados, $"ListaDeGuardados ({name})");
        GameAsserts.IsValidReference(ButtonPrefab, $"ButtonPrefab ({name})");
        GameAsserts.IsValidReference(newSaveButton, $"newSaveButton ({name})");
    }

    void OnEnable()
    {
        GameManager.AplicarEstadoGlobal();
        RefreshSaveList();
    }

    void OnDisable()
    {
        GameManager.AplicarEstadoGlobal();
    }


    /// <summary>
    /// Rellena la lista de guardados existentes para poder sobrescribir.
    /// </summary>
    private void RefreshSaveList()
    {
        // Limpiar botones anteriores
        foreach (Transform child in ListaDeGuardados)
            Destroy(child.gameObject);

        List<ClaseSave> saves = SaveManager.Instance.allSaves;

        if (newSaveButton != null)
            newSaveButton.interactable = saves.Count < SaveManager.Instance.maxSaves;

        foreach (ClaseSave save in saves)
        {
            GameObject btnObj = Instantiate(ButtonPrefab, ListaDeGuardados);

            TMP_Text txt = btnObj.GetComponentInChildren<TMP_Text>();
            if (txt != null)
                txt.text = $"{save.saveName}\n{save.date}";

            Button btn = btnObj.GetComponent<Button>();
            if (btn != null)
            {
                ClaseSave captured = save; // captura local para el closure
                btn.onClick.AddListener(() => OnClickOverwrite(captured));
            }
        }
    }

    // Métodos de los botones

    public void OnClickNewSave()
    {
        Debug.Log("hola");
        // Genera un nombre automático o pídelo por InputField
        string newName = "Guardado " + (SaveManager.Instance.allSaves.Count + 1);
        ClaseSave created = SaveManager.Instance.NuevoSave(newName);

        if (created != null)
        {
            Debug.Log($"Partida guardada: {created.saveName}");
            OnCloseGuardado?.Invoke();
        }
        else
        {
            Debug.LogWarning("No se pudo guardar: límite de 10 alcanzado.");
        }
    }

    public void OnClickOverwrite(ClaseSave oldSave)
    {
        SaveManager.Instance.SobreescribirSave(oldSave);
        Debug.Log($"Partida sobrescrita: {oldSave.saveName}");
        OnCloseGuardado?.Invoke();
    }
    
    public void OnClickCloseMenu()
    {
        OnCloseGuardado?.Invoke();
    }
    public void OnClickDeleteAllSaves()
    {
        if (SaveManager.Instance == null) return;
        SaveManager.Instance.DeleteAllSaves();
        RefreshSaveList();
        Debug.Log("Se han borrado todos los guardados.");
    }
}
