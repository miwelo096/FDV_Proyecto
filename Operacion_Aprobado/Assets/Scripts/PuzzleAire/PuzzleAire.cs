using UnityEngine;
using UnityEngine.UI;

public class PuzzleAire : MonoBehaviour
{
    [Header("Panel de mantenimiento")]
    public GameObject[] etapas;
    public Image[] indicadores;
    public Text instruccion;
    public Button cancelar, salir;

    [Header("Cableado")]
    public Button[] izquierda, derecha;
    public GameObject[] conexiones;
    public RectTransform seleccion;

    [Header("Tuberías y engranajes")]
    public Button[] tubos, ejes;
    public RectTransform[] tramos, ruedas;
    public Text[] medidas;

    private int fase;
    private int terminal = -1;
    private bool ladoIzquierdo;
    private bool cerrando;
    private readonly int[] tamanos = { 1, 0, 0 };
    private static readonly string[] nombres = { "Pequeño", "Mediano", "Grande" };
    private static readonly string[] pasos = {
        "Une cada cable con su pareja del otro lado.",
        "Gira las tuberías para unir la entrada con la salida.",
        "Pulsa cada eje hasta que los engranajes se toquen sin solaparse.",
        "¡Aire acondicionado reparado!"
    };

    private void Start()
    {
        cancelar.onClick.AddListener(Cerrar);
        salir.onClick.AddListener(Cerrar);
        for (int i = 0; i < 3; i++)
        {
            int indice = i;
            izquierda[i].onClick.AddListener(() => Conectar(indice, true));
            derecha[i].onClick.AddListener(() => Conectar(indice, false));
            tubos[i].onClick.AddListener(() => Girar(indice));
            ejes[i].onClick.AddListener(() => CambiarRueda(indice));
            AjustarRueda(i);
        }
        Mostrar(0);
    }

    private void Mostrar(int nuevaFase)
    {
        fase = nuevaFase;
        for (int i = 0; i < etapas.Length; i++) etapas[i].SetActive(i == fase);
        for (int i = 0; i < indicadores.Length; i++)
            indicadores[i].color = i <= fase ? instruccion.color : new Color(0.7f, 0.7f, 0.7f);
        instruccion.text = pasos[fase];
        cancelar.gameObject.SetActive(fase < 3);
    }

    private bool Bloqueado => cerrando || PauseMenu.IsPaused || InputManager.PausaPulsadaEsteFrame;

    private void Conectar(int i, bool lado)
    {
        if (Bloqueado || fase != 0 || conexiones[i].activeSelf) return;
        if (terminal < 0 || ladoIzquierdo == lado)
        {
            terminal = i;
            ladoIzquierdo = lado;
            seleccion.position = (lado ? izquierda : derecha)[i].transform.position;
            seleccion.gameObject.SetActive(true);
            instruccion.text = pasos[0];
            return;
        }

        seleccion.gameObject.SetActive(false);
        bool acierto = terminal == i;
        terminal = -1;
        if (!acierto)
        {
            instruccion.text = "Esos cables no coinciden. Prueba otra vez.";
            return;
        }
        conexiones[i].SetActive(true);
        if (System.Array.TrueForAll(conexiones, cable => cable.activeSelf)) Mostrar(1);
    }

    private void Girar(int i)
    {
        if (Bloqueado || fase != 1) return;
        tramos[i].Rotate(0, 0, 90);
        foreach (var tramo in tramos)
            if (Mathf.Abs(tramo.localRotation.eulerAngles.z % 180 - 90) < 45) return;
        Mostrar(2);
    }

    private void AjustarRueda(int i)
    {
        ruedas[i].sizeDelta = Vector2.one * (84 + 40 * tamanos[i]);
        medidas[i].text = nombres[tamanos[i]];
    }

    private void CambiarRueda(int i)
    {
        if (Bloqueado || fase != 2) return;
        tamanos[i] = (tamanos[i] + 1) % 3;
        AjustarRueda(i);
        for (int j = 1; j < ruedas.Length; j++)
        {
            float distancia = ruedas[j].anchoredPosition.x - ruedas[j - 1].anchoredPosition.x;
            float radios = (ruedas[j].rect.width + ruedas[j - 1].rect.width) / 2;
            if (Mathf.Abs(distancia - radios) > 1f) return;
        }
        DatosHoja.Buscar(gameObject.scene.name)?.MarcarResuelta(FindAnyObjectByType<Inventario>());
        Mostrar(3);
    }

    private void Cerrar()
    {
        if (Bloqueado) return;
        cerrando = true;
        GameManager.SalirPuzzle(gameObject.scene);
    }
}