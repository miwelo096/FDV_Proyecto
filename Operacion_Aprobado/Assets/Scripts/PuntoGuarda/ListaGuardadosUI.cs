using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public static class ListaGuardadosUI
{
    public static void Rellenar(Transform contenedor, GameObject prefabBoton,
        IEnumerable<ClaseSave> saves, Action<ClaseSave> alPulsar)
    {
        if (contenedor == null || prefabBoton == null || saves == null || alPulsar == null ||
            prefabBoton.GetComponent<Button>() == null ||
            prefabBoton.GetComponentInChildren<TMP_Text>(true) == null)
        {
            Debug.LogError("ListaGuardadosUI: faltan referencias o el prefab no tiene Button y texto TMP.");
            return;
        }

        foreach (Transform hijo in contenedor)
        {
            hijo.gameObject.SetActive(false);
            UnityEngine.Object.Destroy(hijo.gameObject);
        }

        foreach (ClaseSave save in saves)
        {
            if (save == null) continue;
            GameObject instancia = UnityEngine.Object.Instantiate(prefabBoton, contenedor, false);
            string fecha = save.date ?? string.Empty;
            if (fecha.Length > 16) fecha = fecha.Substring(0, 16);
            instancia.GetComponentInChildren<TMP_Text>(true).text = $"{save.saveName}\n{fecha}";
            ClaseSave seleccionado = save;
            instancia.GetComponent<Button>().onClick.AddListener(() => alPulsar(seleccionado));
        }
    }
}
