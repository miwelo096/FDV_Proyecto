using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SonidoUI : MonoBehaviour
{
    [SerializeField] private AudioSource fuente;
    [SerializeField] private AudioClip clic;

    private static SonidoUI instancia;
    private static readonly HashSet<Button> enlazados = new();
    private float siguienteBarrido;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reiniciar()
    {
        instancia = null;
        enlazados.Clear();
        cache.Clear();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Crear()
    {
        if (instancia != null) return;
        GameObject prefab = Resources.Load<GameObject>("SonidoUI");
        if (prefab == null) return;
        GameObject go = Instantiate(prefab);
        go.name = "SonidoUI";
        DontDestroyOnLoad(go);
    }

    private void Awake()
    {
        if (instancia != null && instancia != this)
        {
            Destroy(gameObject);
            return;
        }
        instancia = this;
        SceneManager.sceneLoaded += AlCargarEscena;
    }

    private void OnDestroy()
    {
        if (instancia == this) SceneManager.sceneLoaded -= AlCargarEscena;
    }

    private void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        enlazados.Clear();
        EnlazarBotones();
    }

    private void Update()
    {
        if (Time.unscaledTime < siguienteBarrido) return;
        siguienteBarrido = Time.unscaledTime + 0.3f;
        EnlazarBotones();
    }

    private void EnlazarBotones()
    {
        foreach (Button boton in FindObjectsByType<Button>(FindObjectsInactive.Exclude))
        {
            if (boton == null || !enlazados.Add(boton)) continue;
            boton.onClick.AddListener(ReproducirClic);
        }
    }

    public void ReproducirClic()
    {
        if (fuente != null && clic != null) fuente.PlayOneShot(clic);
    }

    private static readonly Dictionary<string, AudioClip> cache = new();

    public static void Reproducir(string recurso)
    {
        if (instancia == null || instancia.fuente == null) return;
        if (!cache.TryGetValue(recurso, out AudioClip clip))
        {
            clip = Resources.Load<AudioClip>(recurso);
            cache[recurso] = clip;
        }
        if (clip != null) instancia.fuente.PlayOneShot(clip);
    }

    public static void ReproducirExito()
    {
        Reproducir("SFX/sfx_sounds_fanfare1");
    }
}
