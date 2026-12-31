public static class Constantes
{
    // Tags
    public const string PLAYERTAG = "Player";
    public const string ENEMYTAG = "Enemy";
    public const string ITEMTAG = "Item";
    public const string INTERACTIVOTAG = "Interactivo";



    // Layer Masks
    public const string PLAYERLAYER = "Player";
    public const string ENEMYLAYER = "Enemy";
    public const string PAREDLAYER = "Pared";
    public const string ITEMLAYER = "Item";
    public const string INTERACTIVOLAYER = "Interactivo";
    public const string SONIDOLAYER = "Sonidos";
    public const string MESALAYER = "Mesa";



    // Escenas
    public const string ESCENAINICIO = "MenuInicialScene";
    public const string ESCENAPARADA = "ParadaScene";
    public const string ESCENAFINALES = "FinalesScene";
    public const string ESCENAPRINCIPAL = "LevelScene";
    public const string ESCENATEST = "testScene";
    public const string ESCENADRACO = "PuzzleDracoScene";
    public const string ESCENAEDUROAM = "EduroamScene";
    public const string ESCENAAIRE = "AireScene";
    public const string ESCENALOGICA = "LogicScene";
    public const string ESCENAVPN = "VPNScene";



    // Constantes de EduroamLogin
    public const string USUARIOCORRECTO = "alumno.alumnez@alumnos.upm.es";
    public const string CONTRASEÑACORRECTA = "SoyLaClave";



    // Constantes de TriquiLogin
    public const string USUARIOTRIQUI = "profesor.profesez@triqui.fi.upm.es";
    public const string CONTRASEÑATRIQUI = "C1AB3";



    // Constantes de Inventario
    public const int OBJETOSMAXIMOS = 10;



    // Constantes de LanzarObjeto
    public const float FUERZALANZAMIENTO = 9f;



    // Constantes de ObjetoCaido
    public const float DELAYRECOGIDA = 1.5f;



    // Constantes de ObjetoSonido
    public const float SONIDORAD = 6f; // Diámetro del círculo de ruido.



    // Constantes de OndaVisual
    public const float TIEMPODEVIDA = 0.5f;



    // Constantes de Player
    public const float VELOCIDADAGACHADO = 3f;             // Velocidad escondido = velocidad agachado
    public const float VELOCIDADANDANDO = 5f;
    public const float VELOCIDADCORRIENDO = 8f;

    public const float VELOCIDADDESLIZAMIENTO = 12f;
    public const float DURACIONDESLIZAMIENTO = 0.35f;

    public const int VIDASINICIALES = 3;
    public const float TIEMPOINVULNERABLE = 1f;            // Segundos sin poder recibir daño tras un golpe



    // Constantes de PuzzleBoardManager
    public const int FILASCOLUMNAS = 3;
    public const float SPACING = 2.1f;
    public const float VELOCIDADDESPLAZAMIENTO = 15f;



    // Constantes de VolumeSettings
    public const string MASTERPREFKEY = "MasterVolumeValue";
    public const string MUSICPREFKEY = "MusicVolumeValue";
    public const string SFXPREFKEY = "SFXVolumeValue";
    public const float DEFAULTVOLUME = 0.75f;
}
