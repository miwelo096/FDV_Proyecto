using System.Reflection.Metadata;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeSettings : MonoBehaviour
{
    [Header("Audio Mixer")]
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private string masterParameter = "Master";
    [SerializeField] private string musicParameter = "Music";
    [SerializeField] private string sfxParameter = "SFX";  // Efectos de sonido

    [Header("UI Sliders")]
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    void Awake()
    {
        GameAsserts.IsValidReference(audioMixer, $"audioMixer ({name})");
        GameAsserts.IsValidReference(masterSlider, $"masterSlider ({name})");
        GameAsserts.IsValidReference(musicSlider, $"musicSlider ({name})");
        GameAsserts.IsValidReference(sfxSlider, $"sfxSlider ({name})");

        LoadAndApplyVolumes();
    }

    /// <summary>
    /// Aplica el valor dado por value al volumen dado por tipoVolumen y
    /// se guarda en las preferencias del jugar.
    /// </summary>
    /// 
    /// <param name="tipoVolumen">Tipo de volumen a modificar</param>
    /// <param name="value">Valor al que se modifica el volumen</param>
    public void SetVolume(InterfazVolumen.TipoVolumen tipoVolumen, float value)
    {
        float clamped = Mathf.Clamp(value, 0.0001f, 1f);

        if (tipoVolumen == InterfazVolumen.TipoVolumen.Music)
        {
            ApplyDecibels(musicParameter, clamped);
            PlayerPrefs.SetFloat(Constantes.MUSICPREFKEY, clamped);
        }
        else if (tipoVolumen == InterfazVolumen.TipoVolumen.SFX)
        {
            ApplyDecibels(sfxParameter, clamped);
            PlayerPrefs.SetFloat(Constantes.SFXPREFKEY, clamped);
        }
        else
        {
            ApplyDecibels(masterParameter, clamped);
            PlayerPrefs.SetFloat(Constantes.MASTERPREFKEY, clamped);
        }
        
        PlayerPrefs.Save();
    }

    /// <summary>
    /// Carga el volumen default y lo aplica.
    /// </summary>
    void LoadAndApplyVolumes()
    {
        float savedMaster = PlayerPrefs.GetFloat(Constantes.MASTERPREFKEY, Constantes.DEFAULTVOLUME);
        float savedMusic = PlayerPrefs.GetFloat(Constantes.MUSICPREFKEY, Constantes.DEFAULTVOLUME);
        float savedSfx = PlayerPrefs.GetFloat(Constantes.SFXPREFKEY, Constantes.DEFAULTVOLUME);

        ApplyDecibels(masterParameter, savedMaster);
        ApplyDecibels(musicParameter, savedMusic);
        ApplyDecibels(sfxParameter, savedSfx);
    }

    /// <summary>
    /// Aplica el volumen en decibelios.
    /// </summary>
    /// 
    /// <param name="typeVolumeParam">Tipo del volumen (Tiene que tener el nombre
    ///                                 que aparece en AudioMixer)</param>
    /// <param name="clamped">Valor entre 0.00001 y 1</param>
    void ApplyDecibels(string typeVolumeParam, float clamped)
    {
        float decibels = Mathf.Log10(clamped) * 20f;
        audioMixer.SetFloat(typeVolumeParam, decibels);
    }

    /// <summary>
    /// Obtiene el valor del tipo de volumen typeVolume guardado previemente o el default.
    /// </summary>
    /// 
    /// <param name="typeVolume">Tipo de volumen</param>
    /// <returns>Devuelve el valor del volumen guardado previamente o el default</returns>
    public float GetSavedVolume(InterfazVolumen.TipoVolumen typeVolume)
    {
        if (typeVolume == InterfazVolumen.TipoVolumen.Music)
        {
            return PlayerPrefs.GetFloat(Constantes.MUSICPREFKEY, Constantes.DEFAULTVOLUME);
        }
        else if (typeVolume == InterfazVolumen.TipoVolumen.SFX)
        {
            return PlayerPrefs.GetFloat(Constantes.SFXPREFKEY, Constantes.DEFAULTVOLUME);
        }
        else
        {
            return PlayerPrefs.GetFloat(Constantes.MASTERPREFKEY, Constantes.DEFAULTVOLUME);
        }
    }
}
