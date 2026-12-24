using System.Collections.Generic;
using UnityEngine;

public class ObjetoDataBase : MonoBehaviour
{
    public static ObjetoDataBase Instance { get; private set; }

    [Header("Arrastra aquí todos tus Objetos (ScriptableObjects)")]
    public List<Objeto> todosLosObjetos = new List<Objeto>();

    private Dictionary<string, Objeto> cache;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ReiniciarEstado()
    {
        Instance = null;
    }

    private void Awake()
    {
        // Patrón Singleton para que sobreviva entre escenas
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Construimos el diccionario para búsquedas instantáneas
        cache = new Dictionary<string, Objeto>();
        if (todosLosObjetos == null)
        {
            Debug.LogError("ObjetoDataBase: falta la lista de objetos.", this);
            return;
        }
        foreach (Objeto obj in todosLosObjetos)
        {
            if (obj == null || string.IsNullOrWhiteSpace(obj.id))
            {
                Debug.LogWarning("ObjetoDataBase: se ignora un objeto nulo o sin identificador.", this);
                continue;
            }
            if (cache.ContainsKey(obj.id))
            {
                Debug.LogWarning($"ObjetoDataBase: identificador repetido '{obj.id}'.", this);
                continue;
            }
            cache.Add(obj.id, obj);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public Objeto GetById(string id)
    {
        if (cache == null || string.IsNullOrWhiteSpace(id)) return null;
        // Compatibilidad con partidas anteriores al cambio de nombre del móvil.
        if (id == "Móvil del jugador") id = "Móvil de Alumno";
        return cache.TryGetValue(id, out Objeto obj) ? obj : null;
    }
}
