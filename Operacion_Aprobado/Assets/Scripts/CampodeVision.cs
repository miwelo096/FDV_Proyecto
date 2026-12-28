using UnityEngine;

public class CampodeVision : MonoBehaviour
{
    public float distancia = 8f;
    public float angulo = 90f;
    public LayerMask obstaculos;

    public static bool guardiaPresentado;
    private const float DistanciaAviso = 6f;

     // Resultados calculados aquí; otros componentes solo pueden leerlos.
    public bool Viendo { get; private set; }
    public Transform Objetivo { get; private set; }

    private Transform objetivo;
    private bool alertadoAntes = false;
    private IaPatrol patrulla;

    private LineRenderer lineaDerecha;
    private LineRenderer lineaIzquierda;
    private Player player;
    private bool avisoReferenciaAusente = false;
    private Material materialVision;


    void Start()
    {
        patrulla = GetComponent<IaPatrol>();
        GameObject p = GameObject.FindGameObjectWithTag(Constantes.PLAYERTAG);
        if (p != null)
        {
            objetivo = p.transform;
            player = p.GetComponent<Player>();
        }

        lineaDerecha = CrearLinea("VisionDer");
        lineaIzquierda = CrearLinea("VisionIzq");
        if (lineaDerecha == null || lineaIzquierda == null) enabled = false;
    }

    private void OnEnable()
    {
        if (lineaDerecha != null)
        {
            lineaDerecha.enabled = true;
        }

        if (lineaIzquierda != null)
        {
            lineaIzquierda.enabled = true;
        }
    }

    private void OnDisable()
    {
        Viendo = false;
        Objetivo = null;
        if (lineaDerecha != null)
        {
            lineaDerecha.enabled = false;
        }

        if (lineaIzquierda != null)
        {
            lineaIzquierda.enabled = false;
        }
    }

    // visualizar campo de vision
    LineRenderer CrearLinea(string nombre)
    {
        if (materialVision == null)
        {
            Shader shader = Shader.Find("Sprites/Default");
            if (shader == null)
            {
                Debug.LogError("CampodeVision: no se encuentra el shader de las líneas.", this);
                return null;
            }
            materialVision = new Material(shader);
        }
        GameObject go = new GameObject(nombre);
        go.transform.SetParent(transform);
        LineRenderer lr = go.AddComponent<LineRenderer>();
        lr.positionCount = 2;
        lr.startWidth = 0.05f;
        lr.endWidth = 0.05f;
        lr.sharedMaterial = materialVision;
        lr.startColor = Color.yellow;
        lr.endColor = Color.yellow;
        return lr;
    }

    void Update()
    {
        if (lineaDerecha == null || lineaIzquierda == null) return;
        Viendo = false;
        Objetivo = null;

        if (objetivo == null || player == null)
        {
            if (!avisoReferenciaAusente)
            {
                string motivo = objetivo == null
                    ? $"No hay objetivo con el tag '{Constantes.PLAYERTAG}' o ha desaparecido."
                    : "El objetivo no tiene un componente Player válido.";

                Debug.LogWarning($"{name}: {motivo}", this);
                avisoReferenciaAusente = true;
            }
        }
        else
        {
            avisoReferenciaAusente = false;

            Vector2 dir = objetivo.position - transform.position;

            if (!guardiaPresentado && !GameManager.JuegoBloqueado && dir.magnitude <= DistanciaAviso)
            {
                guardiaPresentado = true;
                GestorDialogo.Mostrar(new[]
                {
                    LineaDialogo.Pensamiento("¿Qué ha sido eso?"),
                    LineaDialogo.Pensamiento("Mierda... Seguridad. No había pensado en ellos."),
                    LineaDialogo.Pensamiento("Mejor que no me vea."),
                    LineaDialogo.Tutorial("Necesito recordar que cuando corres… Se produce mucho sonido."),
                    LineaDialogo.Tutorial("Te proporciono 3 vidas. Chico, que no te acerquen."),
                    LineaDialogo.Tutorial("Si ves alguna mesa, puedes esconderte por debajo de ellas usando la tecla Shift Izquierdo.")
                });
            }

            Viendo = dir.magnitude <= distancia
                && Vector2.Angle(transform.right, dir) <= angulo / 2f
                && Physics2D.Raycast(
                    transform.position,
                    dir.normalized,
                    dir.magnitude,
                    obstaculos
                ).collider == null
                && player.EstadoPlayer != Player.Estados.Escondido;

            Objetivo = Viendo ? objetivo : null;
        }

        Vector3 forward = transform.right * distancia;
        Vector3 der = transform.position + Quaternion.Euler(0, 0, -angulo / 2f) * forward;
        Vector3 izq = transform.position + Quaternion.Euler(0, 0,  angulo / 2f) * forward;

        lineaDerecha.SetPosition(0, transform.position);
        lineaDerecha.SetPosition(1, der);

        lineaIzquierda.SetPosition(0, transform.position);
        lineaIzquierda.SetPosition(1, izq);


        // actualizar el feedback cuando cambia la dirección
        bool alertado = Viendo || (patrulla != null && patrulla.AlertadoPorSonido);
        if (alertado != alertadoAntes)
        {
            alertadoAntes = alertado;

            Color colorVision = alertado ? Color.red : Color.yellow;

            lineaDerecha.startColor = colorVision;
            lineaDerecha.endColor = colorVision;
            lineaIzquierda.startColor = colorVision;
            lineaIzquierda.endColor = colorVision;

        }
    }

    private void OnDestroy()
    {
        if (materialVision != null) Destroy(materialVision);
    }
}
