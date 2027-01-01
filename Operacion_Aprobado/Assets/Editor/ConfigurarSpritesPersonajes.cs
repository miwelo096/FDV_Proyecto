using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Herramienta de editor: recorta las hojas de sprites del alumno y del guardia,
/// crea sus animaciones y Animator, y los aplica al prefab Enemigo y al prefab Player
/// (que se crea a partir del Player de LevelScene y se enlaza también en LevelScene2).
/// Menú: Herramientas > Configurar sprites de personajes
/// </summary>
public static class ConfigurarSpritesPersonajes
{
    private const string CarpetaSprites = "Assets/Sprites/Personajes";
    private const string CarpetaAnimaciones = "Assets/Animaciones";
    private const string PrefabEnemigo = "Assets/Prefabs/Enemigo.prefab";
    private const string PrefabPlayer = "Assets/Prefabs/Player.prefab";
    private static readonly string[] Escenas = { "Assets/Scenes/LevelScene.unity", "Assets/Scenes/LevelScene2.unity" };

    private const int Celda = 32, Columnas = 4, Filas = 8;
    private static readonly string[] Direcciones = { "Abajo", "Izquierda", "Derecha", "Arriba" };

    [MenuItem("Herramientas/Configurar sprites de personajes")]
    public static void Configurar()
    {
        if (EditorApplication.isPlaying) { Debug.LogError("Sal del modo Play antes de configurar los sprites."); return; }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        RuntimeAnimatorController animAlumno = CrearPersonaje("Alumno");
        RuntimeAnimatorController animGuardia = CrearPersonaje("Guardia");
        if (animAlumno == null || animGuardia == null) return;

        ConfigurarPrefabEnemigo(animGuardia, Sprites("Guardia")[0]);
        ConfigurarPlayer(animAlumno, Sprites("Alumno")[0]);

        AssetDatabase.SaveAssets();
        EditorSceneManager.OpenScene(Escenas[0]);
        Debug.Log("Sprites de personajes configurados.");
    }

    // ---------- Sprites y animaciones ----------

    private static RuntimeAnimatorController CrearPersonaje(string nombre)
    {
        string ruta = $"{CarpetaSprites}/{nombre}.png";
        if (!RecortarHoja(ruta, nombre)) return null;
        Sprite[] sprites = Sprites(nombre);
        if (sprites.Length < Columnas * Filas)
        {
            Debug.LogError($"{nombre}: se esperaban {Columnas * Filas} sprites y hay {sprites.Length}.");
            return null;
        }

        string carpeta = $"{CarpetaAnimaciones}/{nombre}";
        Directory.CreateDirectory(carpeta);
        var clips = new Dictionary<string, AnimationClip>();
        for (int fila = 0; fila < Filas; fila++)
        {
            bool andar = fila >= 4;
            string clipNombre = $"{nombre}_{(andar ? "Andar" : "Parado")}_{Direcciones[fila % 4]}";
            Sprite[] fotogramas = Enumerable.Range(0, Columnas).Select(c => sprites[fila * Columnas + c]).ToArray();
            clips[clipNombre] = CrearClip($"{carpeta}/{clipNombre}.anim", fotogramas, andar ? 8f : 4f);
        }
        return CrearAnimator($"{carpeta}/{nombre}.controller", nombre, clips);
    }

    private static bool RecortarHoja(string ruta, string nombre)
    {
        var importer = AssetImporter.GetAtPath(ruta) as TextureImporter;
        if (importer == null) { Debug.LogError($"No se encuentra {ruta}."); return false; }

        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Multiple;
        importer.spritePixelsPerUnit = Celda;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.SaveAndReimport();

        var factory = new SpriteDataProviderFactories();
        factory.Init();
        ISpriteEditorDataProvider proveedor = factory.GetSpriteEditorDataProviderFromObject(importer);
        proveedor.InitSpriteEditorDataProvider();

        var existentes = proveedor.GetSpriteRects().ToDictionary(r => r.name, r => r);
        var rects = new List<SpriteRect>();
        var nombresIds = new List<SpriteNameFileIdPair>();
        int altoTextura = Celda * Filas;
        for (int i = 0; i < Columnas * Filas; i++)
        {
            int col = i % Columnas, fila = i / Columnas;
            string n = $"{nombre}_{i}";
            SpriteRect r = existentes.TryGetValue(n, out var previo) ? previo : new SpriteRect { name = n, spriteID = GUID.Generate() };
            r.rect = new Rect(col * Celda, altoTextura - (fila + 1) * Celda, Celda, Celda);
            r.alignment = SpriteAlignment.Center;
            r.pivot = new Vector2(0.5f, 0.5f);
            rects.Add(r);
            nombresIds.Add(new SpriteNameFileIdPair(r.name, r.spriteID));
        }
        proveedor.SetSpriteRects(rects.ToArray());
        var nombres = proveedor.GetDataProvider<ISpriteNameFileIdDataProvider>();
        nombres?.SetNameFileIdPairs(nombresIds);
        proveedor.Apply();
        importer.SaveAndReimport();
        return true;
    }

    private static Sprite[] Sprites(string nombre)
    {
        return AssetDatabase.LoadAllAssetsAtPath($"{CarpetaSprites}/{nombre}.png")
            .OfType<Sprite>()
            .OrderBy(s => int.Parse(s.name.Substring(s.name.LastIndexOf('_') + 1)))
            .ToArray();
    }

    private static AnimationClip CrearClip(string ruta, Sprite[] fotogramas, float fps)
    {
        var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(ruta);
        if (clip == null) { clip = new AnimationClip(); AssetDatabase.CreateAsset(clip, ruta); }
        clip.frameRate = fps;
        var binding = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
        var claves = new ObjectReferenceKeyframe[fotogramas.Length + 1];
        for (int i = 0; i < fotogramas.Length; i++)
            claves[i] = new ObjectReferenceKeyframe { time = i / fps, value = fotogramas[i] };
        // Repite el primero al final para que el último fotograma dure lo mismo que los demás.
        claves[fotogramas.Length] = new ObjectReferenceKeyframe { time = fotogramas.Length / fps, value = fotogramas[0] };
        AnimationUtility.SetObjectReferenceCurve(clip, binding, claves);
        var ajustes = AnimationUtility.GetAnimationClipSettings(clip);
        ajustes.loopTime = true;
        ajustes.stopTime = fotogramas.Length / fps;
        AnimationUtility.SetAnimationClipSettings(clip, ajustes);
        EditorUtility.SetDirty(clip);
        return clip;
    }

    private static RuntimeAnimatorController CrearAnimator(string ruta, string nombre, Dictionary<string, AnimationClip> clips)
    {
        if (AssetDatabase.LoadAssetAtPath<AnimatorController>(ruta) != null) AssetDatabase.DeleteAsset(ruta);
        var controller = AnimatorController.CreateAnimatorControllerAtPath(ruta);
        controller.AddParameter("Direccion", AnimatorControllerParameterType.Int);
        controller.AddParameter("Andando", AnimatorControllerParameterType.Bool);
        AnimatorStateMachine maquina = controller.layers[0].stateMachine;

        for (int andar = 0; andar < 2; andar++)
        {
            for (int d = 0; d < 4; d++)
            {
                string clipNombre = $"{nombre}_{(andar == 1 ? "Andar" : "Parado")}_{Direcciones[d]}";
                AnimatorState estado = maquina.AddState(clipNombre, new Vector3(300 + 250 * d, 100 + 120 * andar, 0));
                estado.motion = clips[clipNombre];
                if (andar == 0 && d == 0) maquina.defaultState = estado;

                AnimatorStateTransition t = maquina.AddAnyStateTransition(estado);
                t.hasExitTime = false;
                t.duration = 0f;
                t.canTransitionToSelf = false;
                t.AddCondition(AnimatorConditionMode.Equals, d, "Direccion");
                t.AddCondition(andar == 1 ? AnimatorConditionMode.If : AnimatorConditionMode.IfNot, 0, "Andando");
            }
        }
        EditorUtility.SetDirty(controller);
        return controller;
    }

    // ---------- Aplicar a personajes ----------

    /// <summary>Añade (o actualiza) el hijo "Sprite" con Animator y desactiva el sprite provisional del padre.</summary>
    private static void AnadirVisual(GameObject raiz, RuntimeAnimatorController controller, Sprite primero, bool mirarSegunRotacion)
    {
        SpriteRenderer provisional = raiz.GetComponent<SpriteRenderer>();
        Transform hijo = raiz.transform.Find("Sprite");
        if (hijo == null)
        {
            hijo = new GameObject("Sprite").transform;
            hijo.SetParent(raiz.transform, false);
        }
        hijo.localPosition = Vector3.zero;
        hijo.localScale = Vector3.one;
        hijo.gameObject.layer = raiz.layer;

        SpriteRenderer sr = hijo.GetComponent<SpriteRenderer>();
        if (sr == null) sr = hijo.gameObject.AddComponent<SpriteRenderer>();
        sr.sprite = primero;
        if (provisional != null)
        {
            sr.sortingLayerID = provisional.sortingLayerID;
            sr.sortingOrder = provisional.sortingOrder;
            sr.sharedMaterial = provisional.sharedMaterial;
            provisional.enabled = false;
        }

        Animator animator = hijo.GetComponent<Animator>();
        if (animator == null) animator = hijo.gameObject.AddComponent<Animator>();
        animator.runtimeAnimatorController = controller;

        AnimacionPersonaje anim = raiz.GetComponent<AnimacionPersonaje>();
        if (anim == null) anim = raiz.AddComponent<AnimacionPersonaje>();
        var so = new SerializedObject(anim);
        so.FindProperty("animator").objectReferenceValue = animator;
        so.FindProperty("sprite").objectReferenceValue = sr;
        so.FindProperty("mirarSegunRotacion").boolValue = mirarSegunRotacion;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void ConfigurarPrefabEnemigo(RuntimeAnimatorController controller, Sprite primero)
    {
        GameObject raiz = PrefabUtility.LoadPrefabContents(PrefabEnemigo);
        AnadirVisual(raiz, controller, primero, true);
        PrefabUtility.SaveAsPrefabAsset(raiz, PrefabEnemigo);
        PrefabUtility.UnloadPrefabContents(raiz);
    }

    private static void ConfigurarPlayer(RuntimeAnimatorController controller, Sprite primero)
    {
        GameObject prefab = null;
        foreach (string rutaEscena in Escenas)
        {
            Scene escena = EditorSceneManager.OpenScene(rutaEscena, OpenSceneMode.Single);
            GameObject player = escena.GetRootGameObjects()
                .SelectMany(r => r.GetComponentsInChildren<Player>(true))
                .Select(p => p.gameObject).FirstOrDefault();
            if (player == null) { Debug.LogError($"No hay Player en {rutaEscena}."); continue; }

            if (PrefabUtility.IsPartOfPrefabInstance(player))
            {
                // Ya es el prefab: solo se actualiza el prefab.
                if (prefab == null) prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPlayer);
            }
            else if (prefab == null)
            {
                // Primera escena: el Player de la escena se convierte en el prefab.
                AnadirVisual(player, controller, primero, false);
                prefab = PrefabUtility.SaveAsPrefabAssetAndConnect(player, PrefabPlayer, InteractionMode.AutomatedAction);
            }
            else
            {
                // Resto de escenas: se enlaza el Player existente al prefab, conservando
                // su posición y los valores propios de la escena.
                SpriteRenderer provisional = player.GetComponent<SpriteRenderer>();
                if (provisional != null) provisional.enabled = false;
                var ajustes = new ConvertToPrefabInstanceSettings
                {
                    componentsNotMatchedBecomesOverride = true,
                    gameObjectsNotMatchedBecomesOverride = true,
                    recordPropertyOverridesOfMatches = true,
                    changeRootNameToAssetName = false
                };
                PrefabUtility.ConvertToPrefabInstance(player, prefab, ajustes, InteractionMode.AutomatedAction);
            }
            EditorSceneManager.MarkSceneDirty(escena);
            EditorSceneManager.SaveScene(escena);
        }

        if (prefab != null)
        {
            GameObject raiz = PrefabUtility.LoadPrefabContents(PrefabPlayer);
            AnadirVisual(raiz, controller, primero, false);
            PrefabUtility.SaveAsPrefabAsset(raiz, PrefabPlayer);
            PrefabUtility.UnloadPrefabContents(raiz);
        }
    }
}
