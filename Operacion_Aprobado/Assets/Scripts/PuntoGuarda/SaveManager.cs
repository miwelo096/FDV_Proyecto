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
    public static List<string> puertasAbiertas = new List<string>();

    // Estado que se conserva al cambiar de planta (LevelScene <-> LevelScene2).
    // ultimoEstado: último estado aplicado; se usa para los datos de la otra planta.
    // llegadaPlanta: estado al llegar por la escalera; si mueres, reapareces ahí.
    private static ClaseSave ultimoEstado;
    private static ClaseSave llegadaPlanta;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ReiniciarEstado()
    {
        Instance = null;
        objetosRecogidos.Clear();
        ReiniciarPlantas();
    }

    /// <summary>
    /// Olvida el estado entre plantas (nueva partida).
    /// </summary>
    public static void ReiniciarPlantas()
    {
        ultimoEstado = null;
        llegadaPlanta = null;
        puertasAbiertas.Clear();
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

    /// <summary>
    /// Cambia de planta conservando inventario, monedas, vidas y progreso.
    /// </summary>
    ///
    /// <param name="escena">Escena de destino</param>
    /// <param name="llegada">Posición del jugador en la escena de destino</param>
    public void CambiarDePlanta(string escena, Vector3 llegada)
    {
        if (string.IsNullOrWhiteSpace(escena) || !Application.CanStreamedLevelBeLoaded(escena))
        {
            Debug.LogError($"SaveManager: la escena '{escena}' no está en la build.", this);
            return;
        }

        ClaseSave data = BuildCurrentSaveData();
        if (data == null) return;
        data.saveId = Guid.NewGuid().ToString();
        data.saveName = "Cambio de planta";
        data.sceneName = escena;
        data.playerPosicion = llegada;
        llegadaPlanta = data;

        pendingLoad = data;
        SceneManager.LoadScene(escena);
    }

    /// <summary>
    /// Al morir: si se ha llegado a esta planta por la escalera, se reaparece
    /// en la escalera con el estado de ese momento. Devuelve false si no aplica.
    /// </summary>
    public bool ReaparecerEnPlanta(string escenaActual)
    {
        if (llegadaPlanta == null || llegadaPlanta.sceneName != escenaActual) return false;

        ClaseSave copia = JsonUtility.FromJson<ClaseSave>(JsonUtility.ToJson(llegadaPlanta));
        pendingLoad = copia;
        SceneManager.LoadScene(escenaActual);
        return true;
    }

    public void ApplyPendingLoad()
    {
        if (pendingLoad == null || SceneManager.GetActiveScene().name != pendingLoad.sceneName)
            return;

        ClaseSave data = pendingLoad;
        pendingLoad = null;
        ultimoEstado = data;
        // Cargar una partida desde el menú anula la reaparición en la escalera.
        if (data.saveName != "Cambio de planta") llegadaPlanta = null;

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
        puertasAbiertas.Clear();
        puertasAbiertas.AddRange(data.puertasAbiertas);
        Puerta.RestaurarAbiertas(puertasAbiertas);
        player.transform.position = data.playerPosicion;
        movimiento.CambiarEstado((Player.Estados)data.playerEstado);
        vidas.SetVidas(data.playerVidas);
        RestaurarEnemigos(data);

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
        // En la planta superior no están las hojas: las monedas se recuperan de la lista.
        if (data.monedas != null)
        {
            foreach (string id in data.monedas)
            {
                if (ObjetoDataBase.Instance.GetById(id) is ObjetoMoneda moneda)
                    inventario.RecibirMoneda(moneda);
                else
                    Debug.LogWarning($"SaveManager: moneda desconocida en el guardado: '{id}'.", this);
            }
        }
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

        // Lo que no está en esta planta se toma del último estado conocido.
        ClaseSave previo = ultimoEstado;
        var silla = SillaProfesor.Buscar();
        var hojaAire = DatosHoja.Buscar(Constantes.ESCENAAIRE);
        var hojaDraco = DatosHoja.Buscar(Constantes.ESCENADRACO);
        var puertaVestibulo = Puerta.BuscarLogica(vestibulo: true);
        var puertaLogica = Puerta.BuscarLogica();
        ClaseSave data = new ClaseSave
        {
            fallosTriqui = silla != null ? silla.FallosTriqui : previo?.fallosTriqui ?? 0,
            triquiResuelto = silla != null ? silla.gameObject.activeSelf : previo?.triquiResuelto == true,
            solucionesObtenidas = silla != null ? silla.SolucionesObtenidas : previo?.solucionesObtenidas == true,
            sceneName = player.scene.name,
            playerPosicion = player.transform.position,
            playerEstado = (int)movimiento.EstadoPlayer,
            sorpresaAbierta = GameManager.sorpresaAbierta,
            aireReparado = hojaAire != null ? hojaAire.Resuelta : previo?.aireReparado == true,
            dracoResuelto = hojaDraco != null ? hojaDraco.Resuelta : previo?.dracoResuelto == true,
            puertaVestibuloAbierta = puertaVestibulo != null ? puertaVestibulo.estaAbierta : previo?.puertaVestibuloAbierta == true,
            puertaLogicaAbierta = puertaLogica != null ? puertaLogica.estaAbierta : previo?.puertaLogicaAbierta == true,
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
            if (objeto is ObjetoMoneda) data.monedas.Add(objeto.id);
            else data.inventarioItems.Add(objeto.id);
        }
        data.objetosRecogidos.AddRange(objetosRecogidos);
        data.puertasAbiertas.AddRange(puertasAbiertas);

        if (previo != null && previo.enemigos != null)
        {
            foreach (EnemigoGuardado enemigo in previo.enemigos)
            {
                if (enemigo != null && enemigo.escena != data.sceneName)
                    data.enemigos.Add(enemigo);
            }
        }
        foreach (IaPatrol enemigo in FindObjectsByType<IaPatrol>(FindObjectsInactive.Include))
        {
            data.enemigos.Add(new EnemigoGuardado
            {
                escena = data.sceneName,
                nombre = enemigo.name,
                posicion = enemigo.transform.position,
                rotacion = enemigo.transform.eulerAngles.z
            });
        }
        return data;
    }

    private static void RestaurarEnemigos(ClaseSave data)
    {
        if (data.enemigos == null || data.enemigos.Count == 0) return;

        IaPatrol[] enemigos = FindObjectsByType<IaPatrol>(FindObjectsInactive.Include);
        foreach (EnemigoGuardado guardado in data.enemigos)
        {
            if (guardado == null || guardado.escena != data.sceneName) continue;
            foreach (IaPatrol enemigo in enemigos)
            {
                if (enemigo.name != guardado.nombre) continue;
                enemigo.RestaurarPosicion(guardado.posicion, guardado.rotacion);
                break;
            }
        }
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
        data.monedas ??= new List<string>();
        data.puertasAbiertas ??= new List<string>();
        data.enemigos ??= new List<EnemigoGuardado>();
        data.enemigos.RemoveAll(e => e == null || string.IsNullOrWhiteSpace(e.nombre) ||
            string.IsNullOrWhiteSpace(e.escena) ||
            float.IsNaN(e.posicion.x) || float.IsInfinity(e.posicion.x) ||
            float.IsNaN(e.posicion.y) || float.IsInfinity(e.posicion.y) ||
            float.IsNaN(e.rotacion) || float.IsInfinity(e.rotacion));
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
