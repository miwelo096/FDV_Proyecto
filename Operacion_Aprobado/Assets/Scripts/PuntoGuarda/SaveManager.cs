using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }

    [Header("Configuración")]
    [Min(1)] public int maxSaves = 5;
    private string saveFolder;

    public List<ClaseSave> allSaves = new List<ClaseSave>();
    private ClaseSave pendingLoad;
    public static List<string> objetosRecogidos = new List<string>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ReiniciarEstado()
    {
        Instance = null;
        objetosRecogidos.Clear();
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        saveFolder = Path.Combine(Application.persistentDataPath, "Saves");
        try
        {
            Directory.CreateDirectory(saveFolder);
            LoadAllSavesFromDisk();
        }
        catch (Exception error)
        {
            Debug.LogError($"SaveManager: no se puede abrir la carpeta de guardados: {error.Message}", this);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public ClaseSave NuevoSave(string saveName)
    {
        if (allSaves.Count >= maxSaves)
        {
            Debug.LogWarning($"Límite de {maxSaves} guardados. Sobrescribe uno existente.", this);
            return null;
        }

        ClaseSave data = BuildCurrentSaveData();
        if (data == null) return null;
        data.saveId = Guid.NewGuid().ToString();
        data.saveName = string.IsNullOrWhiteSpace(saveName) ? "Guardado" : saveName;
        data.date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

        if (!WriteSaveToDisk(data)) return null;
        allSaves.Add(data);
        Debug.Log($"Partida guardada: {data.saveName}", this);
        return data;
    }

    public bool SobreescribirSave(ClaseSave oldSave)
    {
        if (oldSave == null) return false;
        int index = allSaves.FindIndex(save => save.saveId == oldSave.saveId);
        if (index < 0) return false;

        ClaseSave data = BuildCurrentSaveData();
        if (data == null) return false;
        data.saveId = oldSave.saveId;
        data.saveName = oldSave.saveName;
        data.date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

        if (!WriteSaveToDisk(data)) return false;
        allSaves[index] = data;
        Debug.Log($"Partida guardada: {data.saveName}", this);
        return true;
    }

    public void LoadSave(ClaseSave data)
    {
        if (!ValidarSave(data) || !Application.CanStreamedLevelBeLoaded(data.sceneName))
        {
            Debug.LogError("SaveManager: el guardado no es válido o su escena no está en la build.", this);
            return;
        }

        pendingLoad = data;
        try
        {
            // Recargar también la escena actual restaura los objetos destruidos tras guardar.
            SceneManager.LoadScene(data.sceneName);
        }
        catch (Exception error)
        {
            pendingLoad = null;
            Debug.LogError($"SaveManager: no se pudo cargar la escena: {error.Message}", this);
        }
    }

    public void ApplyPendingLoad()
    {
        if (pendingLoad == null || SceneManager.GetActiveScene().name != pendingLoad.sceneName)
            return;

        ClaseSave data = pendingLoad;
        pendingLoad = null;

        if (ObjetoDataBase.Instance == null)
        {
            Debug.LogError("SaveManager: falta ObjetoDataBase en la escena; no se ha aplicado el guardado.", this);
            return;
        }

        GameObject player = GameObject.FindGameObjectWithTag(Constantes.PLAYERTAG);
        Player movimiento = player != null ? player.GetComponent<Player>() : null;
        PlayerVidas vidas = player != null ? player.GetComponent<PlayerVidas>() : null;
        Inventario inventario = player != null ? player.GetComponent<Inventario>() : null;
        if (movimiento == null || vidas == null || inventario == null ||
            inventario.Interfaz == null || !inventario.Interfaz.ValidarReferencias(inventario))
        {
            Debug.LogError("SaveManager: el jugador o su inventario no están configurados; carga cancelada.", this);
            return;
        }

        objetosRecogidos.Clear();
        GameManager.sorpresaAbierta = data.sorpresaAbierta;
        SillaProfesor.Buscar()?.Restaurar(data.triquiResuelto, data.solucionesObtenidas, data.fallosTriqui);
        if (data.puertaVestibuloAbierta) Puerta.BuscarLogica(vestibulo: true)?.DesbloquearLogica();
        if (data.puertaLogicaAbierta) Puerta.BuscarLogica()?.DesbloquearLogica();
        GameManager.eduroamConectado = data.eduroamConectado;
        GameManager.vpnConectado = data.vpnConectado;
        if (data.sceneName == Constantes.ESCENAPARADA)
            FindAnyObjectByType<ParadaAutobus>()?.RestaurarConsulta(data);
        objetosRecogidos.AddRange(data.objetosRecogidos);
        EliminarObjetosRecogidos(data.objetosRecogidos);
        player.transform.position = data.playerPosicion;
        movimiento.CambiarEstado((Player.Estados)data.playerEstado);
        vidas.SetVidas(data.playerVidas);

        inventario.LimpiarInventario();
        foreach (string id in data.inventarioItems)
        {
            Objeto objeto = ObjetoDataBase.Instance.GetById(id);
            if (objeto != null)
                inventario.AddObjetoDesdeSave(objeto);
            else
                Debug.LogWarning($"SaveManager: objeto desconocido en el guardado: '{id}'.", this);
        }
        // El estado de la hoja recupera la moneda, incluso en partidas anteriores.
        if (data.aireReparado) DatosHoja.Buscar(Constantes.ESCENAAIRE)?.MarcarResuelta(inventario);
        if (data.dracoResuelto) DatosHoja.Buscar(Constantes.ESCENADRACO)?.MarcarResuelta(inventario);
        inventario.Interfaz.ActualizarInterfaz();
        Debug.Log($"Partida cargada: {data.saveName}", this);
    }

    private ClaseSave BuildCurrentSaveData()
    {
        GameObject player = GameObject.FindGameObjectWithTag(Constantes.PLAYERTAG);
        Player movimiento = player != null ? player.GetComponent<Player>() : null;
        PlayerVidas vidas = player != null ? player.GetComponent<PlayerVidas>() : null;
        Inventario inventario = player != null ? player.GetComponent<Inventario>() : null;
        if (movimiento == null || vidas == null || inventario == null || vidas.vidas <= 0 ||
            GameManager.InPuzzle)
        {
            Debug.LogError("SaveManager: no hay un jugador válido en la escena principal para guardar.", this);
            return null;
        }

        var silla = SillaProfesor.Buscar();
        ClaseSave data = new ClaseSave
        {
            fallosTriqui = silla != null ? silla.FallosTriqui : 0,
            triquiResuelto = silla != null && silla.gameObject.activeSelf,
            solucionesObtenidas = silla != null && silla.SolucionesObtenidas,
            sceneName = player.scene.name,
            playerPosicion = player.transform.position,
            playerEstado = (int)movimiento.EstadoPlayer,
            sorpresaAbierta = GameManager.sorpresaAbierta,
            aireReparado = DatosHoja.Buscar(Constantes.ESCENAAIRE)?.Resuelta == true,
            dracoResuelto = DatosHoja.Buscar(Constantes.ESCENADRACO)?.Resuelta == true,
            puertaVestibuloAbierta = Puerta.BuscarLogica(vestibulo: true)?.estaAbierta == true,
            puertaLogicaAbierta = Puerta.BuscarLogica()?.estaAbierta == true,
            eduroamConectado = GameManager.eduroamConectado,
            vpnConectado = GameManager.vpnConectado,
            playerVidas = vidas.vidas
        };
        if (data.sceneName == Constantes.ESCENAPARADA)
            FindAnyObjectByType<ParadaAutobus>()?.GuardarConsulta(data);

        foreach (Objeto objeto in inventario.listaInventario)
        {
            if (objeto == null || string.IsNullOrWhiteSpace(objeto.id))
            {
                Debug.LogError("SaveManager: el inventario contiene un objeto sin identificador.", this);
                return null;
            }
            if (!(objeto is ObjetoMoneda)) data.inventarioItems.Add(objeto.id);
        }
        data.objetosRecogidos.AddRange(objetosRecogidos);
        return data;
    }

    private bool WriteSaveToDisk(ClaseSave data)
    {
        if (!Guid.TryParse(data.saveId, out _)) return false;
        string temporal = null;
        try
        {
            Directory.CreateDirectory(saveFolder);
            string destino = Path.Combine(saveFolder, data.saveId + ".json");
            temporal = destino + ".tmp";
            File.WriteAllText(temporal, JsonUtility.ToJson(data, true));
            if (File.Exists(destino))
                File.Replace(temporal, destino, null);
            else
                File.Move(temporal, destino);
            return true;
        }
        catch (Exception error)
        {
            Debug.LogError($"SaveManager: no se ha escrito el guardado: {error.Message}", this);
            return false;
        }
        finally
        {
            if (temporal != null && File.Exists(temporal))
            {
                try { File.Delete(temporal); }
                catch (Exception error)
                {
                    Debug.LogWarning($"SaveManager: no se pudo retirar el archivo temporal: {error.Message}", this);
                }
            }
        }
    }

    private static bool ValidarSave(ClaseSave data)
    {
        if (data == null || !Guid.TryParse(data.saveId, out _) ||
            string.IsNullOrWhiteSpace(data.sceneName) ||
            data.playerVidas <= 0 || data.playerVidas > Constantes.VIDASINICIALES ||
            !Enum.IsDefined(typeof(Player.Estados), data.playerEstado))
            return false;

        Vector3 posicion = data.playerPosicion;
        if (float.IsNaN(posicion.x) || float.IsInfinity(posicion.x) ||
            float.IsNaN(posicion.y) || float.IsInfinity(posicion.y) ||
            float.IsNaN(posicion.z) || float.IsInfinity(posicion.z))
            return false;

        data.inventarioItems ??= new List<string>();
        data.objetosRecogidos ??= new List<string>();
        data.saveName ??= "Guardado";
        data.date ??= string.Empty;
        return data.inventarioItems.Count <= Constantes.OBJETOSMAXIMOS &&
            data.inventarioItems.TrueForAll(id => !string.IsNullOrWhiteSpace(id)) &&
            data.objetosRecogidos.TrueForAll(id => !string.IsNullOrWhiteSpace(id));
    }

    private void LoadAllSavesFromDisk()
    {
        allSaves.Clear();
        foreach (string file in Directory.GetFiles(saveFolder, "*.json"))
        {
            try
            {
                ClaseSave data = JsonUtility.FromJson<ClaseSave>(File.ReadAllText(file));
                if (!ValidarSave(data) ||
                    !string.Equals(Path.GetFileNameWithoutExtension(file), data.saveId, StringComparison.OrdinalIgnoreCase) ||
                    allSaves.Exists(save => save.saveId == data.saveId))
                    throw new InvalidDataException("Datos de guardado incompletos o repetidos.");
                allSaves.Add(data);
            }
            catch (Exception error)
            {
                Debug.LogWarning($"SaveManager: guardado ignorado '{Path.GetFileName(file)}': {error.Message}", this);
            }
        }
    }

    public void DeleteAllSaves()
    {
        try
        {
            if (!Directory.Exists(saveFolder)) return;
            foreach (string file in Directory.GetFiles(saveFolder, "*.json"))
            {
                try { File.Delete(file); }
                catch (Exception error)
                {
                    Debug.LogError($"SaveManager: no se pudo borrar '{Path.GetFileName(file)}': {error.Message}", this);
                }
            }
            LoadAllSavesFromDisk();
        }
        catch (Exception error)
        {
            Debug.LogError($"SaveManager: no se pudieron actualizar los guardados: {error.Message}", this);
        }
    }

    private void EliminarObjetosRecogidos(List<string> idsRecogidos)
    {
        if (idsRecogidos.Count == 0) return;
        ObjetoCaido[] objetosEnEscena = FindObjectsByType<ObjetoCaido>(
            FindObjectsInactive.Include);
        foreach (ObjetoCaido objeto in objetosEnEscena)
        {
            if (idsRecogidos.Contains(objeto.idObjetoCaido))
                Destroy(objeto.gameObject);
        }
    }

    public string EscenaPendienteDeCarga => pendingLoad != null ? pendingLoad.sceneName : string.Empty;

    public void CancelarCargaPendiente()
    {
        pendingLoad = null;
    }
}
