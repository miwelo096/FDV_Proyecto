using System;
using UnityEngine;
using UnityEngine.UI;

public class InterfazGuardado : MonoBehaviour
{
    [Header("UI de Guardado")]
    [SerializeField] private Transform ListaDeGuardados;
    [SerializeField] private GameObject ButtonPrefab;
    [SerializeField] private Button newSaveButton;

    public static event Action OnCloseGuardado;

    private void Awake()
    {
        if (ListaDeGuardados == null || ButtonPrefab == null || newSaveButton == null)
        {
            Debug.LogError("InterfazGuardado: faltan la lista, el prefab o el botón de nuevo guardado.", this);
            enabled = false;
        }
    }

    private void OnEnable()
    {
        if (GuardadoMenu.IsPuntoGuardadoOpen) RefreshSaveList();
    }

    private void OnDisable()
    {
        if (GuardadoMenu.IsPuntoGuardadoOpen) OnCloseGuardado?.Invoke();
    }

    private void RefreshSaveList()
    {
        if (SaveManager.Instance == null || ListaDeGuardados == null || ButtonPrefab == null || newSaveButton == null)
        {
            Debug.LogError("InterfazGuardado: falta un SaveManager activo.", this);
            OnCloseGuardado?.Invoke();
            return;
        }
        newSaveButton.interactable = SaveManager.Instance.allSaves.Count < SaveManager.Instance.maxSaves;
        ListaGuardadosUI.Rellenar(ListaDeGuardados, ButtonPrefab,
            SaveManager.Instance.allSaves, OnClickOverwrite);
    }

    public void OnClickNewSave()
    {
        if (!isActiveAndEnabled || !GuardadoMenu.IsPuntoGuardadoOpen || SaveManager.Instance == null) return;
        string nombre = "Guardado " + (SaveManager.Instance.allSaves.Count + 1);
        if (SaveManager.Instance.NuevoSave(nombre) != null) OnCloseGuardado?.Invoke();
    }

    public void OnClickOverwrite(ClaseSave oldSave)
    {
        if (!isActiveAndEnabled || !GuardadoMenu.IsPuntoGuardadoOpen ||
            SaveManager.Instance == null || oldSave == null) return;
        if (SaveManager.Instance.SobreescribirSave(oldSave)) OnCloseGuardado?.Invoke();
    }

    public void OnClickCloseMenu()
    {
        OnCloseGuardado?.Invoke();
    }

    public void OnClickDeleteAllSaves()
    {
        if (!isActiveAndEnabled || !GuardadoMenu.IsPuntoGuardadoOpen || SaveManager.Instance == null) return;
        SaveManager.Instance.DeleteAllSaves();
        RefreshSaveList();
    }
}
