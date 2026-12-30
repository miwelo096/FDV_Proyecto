using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InterfazVolumen : MonoBehaviour
{
    [Header("Referencias UI")]
    [SerializeField] private Slider slider;
    [SerializeField] private TMP_Text textoValor;
    [SerializeField] private Button botonDisminuir;
    [SerializeField] private Button botonAumentar;

    [Header("Conexión con Audio")]
    [SerializeField] private VolumeSettings volumeSettings;
    [SerializeField] private TipoVolumen tipoVolumen = TipoVolumen.Master;

    public enum TipoVolumen
    {
        Master,
        Music,
        SFX
    }

    void Awake()
    {
        GameAsserts.IsValidReference(slider, $"slider ({name})");
        GameAsserts.IsValidReference(textoValor, $"textoValor ({name})");
        GameAsserts.IsValidReference(botonDisminuir, $"botonDisminuir ({name})");
        GameAsserts.IsValidReference(botonAumentar, $"botonAumentar ({name})");
        GameAsserts.IsValidReference(volumeSettings, $"volumeSettings ({name})");
    }

    /// <summary>
    /// Activa los botones de aumentar y disminuir y
    /// sincroniza los valores de los volumenes guardados.
    /// </summary>
    void OnEnable()
    {
        if (slider == null) return;

        slider.wholeNumbers = true;
        slider.onValueChanged.AddListener(OnSliderCambiado);

        if (botonAumentar != null)
            botonAumentar.onClick.AddListener(AumentarValor);

        if (botonDisminuir != null)
            botonDisminuir.onClick.AddListener(DisminuirValor);

        SincronizarDesdeGuardado();
    }

    /// <summary>
    /// Desactiva los botones de aumentar y disminuir.
    /// </summary>
    void OnDisable()
    {
        if (slider != null)
            slider.onValueChanged.RemoveListener(OnSliderCambiado);

        if (botonAumentar != null)
            botonAumentar.onClick.RemoveListener(AumentarValor);

        if (botonDisminuir != null)
            botonDisminuir.onClick.RemoveListener(DisminuirValor);
    }

    /// <summary>
    /// Aumenta el valor en 1 si no se ha pasado del máximo.
    /// </summary>
    public void AumentarValor()
    {
        if (slider == null) return;
        if (Mathf.RoundToInt(slider.value) >= Mathf.RoundToInt(slider.maxValue)) return;

        CambiarValorA(Mathf.RoundToInt(slider.value) + 1);
    }

    /// <summary>
    /// Disminuye el valor en 1 si no se ha pasado del mínimo.
    /// </summary>
    public void DisminuirValor()
    {
        if (slider == null) return;
        if (Mathf.RoundToInt(slider.value) <= Mathf.RoundToInt(slider.minValue)) return;

        CambiarValorA(Mathf.RoundToInt(slider.value) - 1);
    }

    /// <summary>
    /// El valor del volumen pasa a ser nuevoValor.
    /// Se usa con AumentarValor y DisminuirValor, es decir,
    /// nuevoValor es 1 más o 1 menos que el valor anterior.
    /// </summary>
    /// 
    /// <param name="nuevoValor">Nuevo valor del volumen</param>
    void CambiarValorA(int nuevoValor)
    {
        int clamped = Mathf.Clamp(nuevoValor, Mathf.RoundToInt(slider.minValue), Mathf.RoundToInt(slider.maxValue));
        slider.SetValueWithoutNotify(clamped);
        AplicarValor(clamped);
    }

    /// <summary>
    /// El valor del volumen pasa a ser valor.
    /// Se usa en el slider.
    /// </summary>
    /// 
    /// <param name="valor">Nuevo valor del volumen</param>
    void OnSliderCambiado(float valor)
    {
        AplicarValor(Mathf.RoundToInt(valor));
    }

    /// <summary>
    /// Se aplica el nuevo valor al volumen.
    /// </summary>
    /// 
    /// <param name="valorEntero">Valor a aplicar</param>
    void AplicarValor(int valorEntero)
    {
        if (textoValor != null)
            textoValor.text = valorEntero.ToString();

        if (volumeSettings == null) return;

        float normalizado = Mathf.InverseLerp(slider.minValue, slider.maxValue, valorEntero);
        volumeSettings.SetVolume(tipoVolumen, normalizado);
    }

    /// <summary>
    /// Obtiene el valor guardado (o el default) y se aplica al volumen.
    /// </summary>
    void SincronizarDesdeGuardado()
    {
        if (volumeSettings == null || slider == null) return;

        float normalizado = volumeSettings.GetSavedVolume(tipoVolumen);

        int valorEntero = Mathf.RoundToInt(Mathf.Lerp(slider.minValue, slider.maxValue, Mathf.Clamp01(normalizado)));
        slider.SetValueWithoutNotify(valorEntero);

        if (textoValor != null)
            textoValor.text = valorEntero.ToString();
    }
}