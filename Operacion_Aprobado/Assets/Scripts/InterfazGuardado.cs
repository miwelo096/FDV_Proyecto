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

    private ConfirmacionBorrado confirmacion;
    private Action accionPendiente;
    private bool Confirmando => confirmacion != null && confirmacion.gameObject.activeSelf;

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
        accionPendiente = null;
        if (Confirmando) confirmacion.gameObject.SetActive(false);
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
        if (Confirmando) return;
        string nombre = "Guardado " + (SaveManager.Instance.allSaves.Count + 1);
        if (SaveManager.Instance.NuevoSave(nombre) != null) OnCloseGuardado?.Invoke();
    }

    public void OnClickOverwrite(ClaseSave oldSave)
    {
        if (!isActiveAndEnabled || !GuardadoMenu.IsPuntoGuardadoOpen ||
            SaveManager.Instance == null || oldSave == null || Confirmando) return;
        PedirConfirmacion("¿Estás seguro de que quieres sobrescribir esta partida?", () =>
        {
            if (SaveManager.Instance.SobreescribirSave(oldSave)) OnCloseGuardado?.Invoke();
        });
    }

    public void OnClickCloseMenu()
    {
        OnCloseGuardado?.Invoke();
    }

    public void OnClickDeleteAllSaves()
    {
        if (!isActiveAndEnabled || !GuardadoMenu.IsPuntoGuardadoOpen || SaveManager.Instance == null) return;
        PedirConfirmacion("¿Estás seguro de que quieres borrar todas las partidas guardadas?", () =>
        {
            SaveManager.Instance.DeleteAllSaves();
            RefreshSaveList();
        });
    }

    private void PedirConfirmacion(string pregunta, Action accion)
    {
        if (Confirmando) return;
        if (confirmacion == null)
        {
            var prefab = Resources.Load<ConfirmacionBorrado>("ConfirmacionBorrado");
            if (prefab == null)
            {
                Debug.LogError("No se encuentra la ventana de confirmación.", this);
                return;
            }
            confirmacion = Instantiate(prefab, newSaveButton.transform.parent, false);
            confirmacion.si.onClick.AddListener(Confirmar);
            confirmacion.no.onClick.AddListener(Cancelar);
        }
        accionPendiente = accion;
        confirmacion.pregunta.text = pregunta;
        confirmacion.gameObject.SetActive(true);
        confirmacion.no.Select();
    }

    private void Cancelar()
    {
        accionPendiente = null;
        confirmacion.gameObject.SetActive(false);
        newSaveButton.Select();
    }

    private void Confirmar()
    {
        if (!Confirmando || !isActiveAndEnabled || !GuardadoMenu.IsPuntoGuardadoOpen ||
            SaveManager.Instance == null) return;

        Action accion = accionPendiente;
        accionPendiente = null;
        confirmacion.gameObject.SetActive(false);
        accion?.Invoke();
    }
}
