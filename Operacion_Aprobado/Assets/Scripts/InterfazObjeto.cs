using UnityEngine;
using System;
using UnityEngine.UI;
using UnityEngine.Events;

[RequireComponent(typeof(Button))]
public class InterfazObjeto : MonoBehaviour
{
    public Button boton;
    public Image imagenObjeto;
    public Outline bordeSeleccion;
    public TMPro.TMP_Text nombreObjeto;
    private UnityAction alPulsar;


    /// <summary>
    /// Inicializa el objeto
    /// </summary>
    ///
    /// <param name="objeto">Objeto a inicializar</param>
    /// <param name="action">Acción a realizar al hacer click en el objeto en la interfaz del inventario</param>
    public void Initialize(Objeto objeto, Action<Objeto> action)
    {
        if (boton == null) boton = GetComponent<Button>();
        if (imagenObjeto == null)
        {
            imagenObjeto = GetComponent<Image>();
            GameAsserts.IsValidReference(imagenObjeto, $"imagenObjeto ({name})");
        }

        if (boton == null || imagenObjeto == null || objeto == null || action == null)
        {
            Debug.LogError("InterfazObjeto: faltan el objeto, su imagen, el botón o la acción.", this);
            enabled = false;
            return;
        }

        imagenObjeto.sprite = objeto.spriteInventario;
        if (objeto is ObjetoMoneda moneda) imagenObjeto.color = moneda.color;
        if (nombreObjeto != null) nombreObjeto.text = objeto.id;
        transform.localScale = Vector3.one;
        if (alPulsar != null) boton.onClick.RemoveListener(alPulsar);
        alPulsar = () => action.Invoke(objeto);
        boton.onClick.AddListener(alPulsar);

        if (bordeSeleccion != null)
        {
            bordeSeleccion.enabled = false;
        }
    }

    /// <summary>
    /// Activa o desactiva el borde del objeto.
    /// </summary>
    ///
    /// <param name="seleccionado">True activa el borde. False lo desactiva</param>
    public void MarcarComoSeleccionado(bool seleccionado)
    {
        if (bordeSeleccion != null)
        {
            bordeSeleccion.enabled = seleccionado;
        }
    }

    void OnDestroy()
    {
        if (boton != null && alPulsar != null) boton.onClick.RemoveListener(alPulsar);
    }
}
