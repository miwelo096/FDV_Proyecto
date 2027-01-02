using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.AI;

public class IaPatrol : MonoBehaviour
{
    public Transform[] waypoints;
    private int waypointactual;
    public float speed;
    public float waitTime;
    public float distanciaLlegada = 0.2f;
    [SerializeField] private float velocidadPersecucion = 3.5f;
    [SerializeField] private float distanciaMinimaPersecucion = 0f;
    [SerializeField] private AudioClip sonidoDeteccion;
    [SerializeField] private AudioMixerGroup grupoSFX;

    private bool isWaiting;
    private float tiempoEsperaRestante;
    private CampodeVision campodeVision;
    private Rigidbody2D rb;
    private NavMeshAgent agent;
    private bool veiaAlJugador;
    private Vector2 ultimaPosicionOida;
    public bool AlertadoPorSonido { get; private set; }

    private void Awake()
    {
        campodeVision = GetComponent<CampodeVision>();
        rb = GetComponent<Rigidbody2D>();
        agent = GetComponent<NavMeshAgent>();

        GameAsserts.IsValidReference(campodeVision, $"campodeVision ({name})");
        GameAsserts.IsValidReference(rb, $"rb ({name})");
        GameAsserts.IsValidReference(agent, $"agent ({name})");

        if (campodeVision == null || rb == null || agent == null)
        {
            enabled = false;
            return;
        }

        agent.updateRotation = false;
        agent.updateUpAxis = false;
    }

    void SonarDeteccion()
    {
        if (sonidoDeteccion == null) return;
        GameObject go = new GameObject("SonidoDeteccion");
        go.transform.position = transform.position;
        AudioSource fuente = go.AddComponent<AudioSource>();
        fuente.outputAudioMixerGroup = grupoSFX;
        fuente.spatialBlend = 0f;
        fuente.PlayOneShot(sonidoDeteccion);
        Destroy(go, sonidoDeteccion.length + 0.1f);
    }

    private void OnEnable()
    {
        if (agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh)
        {
            agent.speed = Mathf.Max(0f, speed);
            agent.isStopped = false;
        }
    }

    private void OnDisable()
    {
        AlertadoPorSonido = false;
        veiaAlJugador = false;
        if (agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh)
        {
            agent.ResetPath();
        }
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }
    }

    private void Update()
    {
        if (rb == null || agent == null || !agent.isActiveAndEnabled || !agent.isOnNavMesh)
            return;

        if (GameManager.JuegoBloqueado || campodeVision == null)
        {
            agent.isStopped = true;
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            return;
        }

        if (campodeVision.Viendo && campodeVision.Objetivo != null)
        {
            if (!veiaAlJugador) SonarDeteccion();
            AlertadoPorSonido = false;
            veiaAlJugador = true;
            isWaiting = false;
            tiempoEsperaRestante = 0f;
            agent.speed = Mathf.Max(0f, velocidadPersecucion);
            agent.stoppingDistance = Mathf.Max(0f, distanciaMinimaPersecucion);
            Vector2 objetivo = campodeVision.Objetivo.position;
            agent.isStopped = Vector2.Distance(rb.position, objetivo) <= agent.stoppingDistance;
            if (!agent.isStopped && !agent.SetDestination(objetivo))
                agent.isStopped = true;
            RotarHacia(objetivo);
            return;
        }

        if (AlertadoPorSonido)
        {
            veiaAlJugador = false;
            AcudirAlRuido();
            return;
        }

        if (veiaAlJugador)
        {
            veiaAlJugador = false;
            RetomarEnWaypointMasCercano();
            return;
        }

        if (waypoints == null ||
            waypoints.Length == 0 ||
            waypointactual < 0 ||
            waypointactual >= waypoints.Length ||
            waypoints[waypointactual] == null)
        {
            agent.isStopped = true;
            return;
        }

        agent.speed = Mathf.Max(0f, speed);
        agent.stoppingDistance = 0f;

        if (isWaiting)
        {
            agent.isStopped = true;
            tiempoEsperaRestante = Mathf.Max(0f, tiempoEsperaRestante - Time.deltaTime);

            if (tiempoEsperaRestante <= 0f)
            {
                waypointactual = (waypointactual + 1) % waypoints.Length;
                if (waypoints[waypointactual] == null)
                {
                    RetomarEnWaypointMasCercano();
                    return;
                }
                isWaiting = false;
                agent.isStopped = false;
                agent.SetDestination(waypoints[waypointactual].position);
            }
            return;
        }

        Transform objetivoWaypoint = waypoints[waypointactual];
        agent.isStopped = false;
        if (!agent.SetDestination(objetivoWaypoint.position))
        {
            agent.isStopped = true;
            return;
        }

        if (!agent.pathPending && Vector2.Distance(rb.position, objetivoWaypoint.position) <= distanciaLlegada)
        {
            agent.isStopped = true;
            isWaiting = true;
            tiempoEsperaRestante = Mathf.Max(0f, waitTime);
        }
        else if (agent.velocity.sqrMagnitude > 0.01f)
        {
            RotarHacia((Vector2)rb.position + (Vector2)agent.velocity);
        }
    }

    public void RestaurarPosicion(Vector3 posicion, float rotacion)
    {
        AlertadoPorSonido = false;
        veiaAlJugador = false;
        isWaiting = false;
        tiempoEsperaRestante = 0f;

        if (!isActiveAndEnabled)
        {
            transform.position = posicion;
            transform.rotation = Quaternion.Euler(0f, 0f, rotacion);
            int indiceInactivo = BuscarWaypointMasCercano();
            if (indiceInactivo >= 0) waypointactual = indiceInactivo;
            return;
        }

        if (agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh)
        {
            agent.isStopped = true;
            agent.ResetPath();
            if (!agent.Warp(posicion))
                transform.position = posicion;
        }
        else
        {
            transform.position = posicion;
        }

        if (rb != null)
        {
            rb.position = posicion;
            rb.MoveRotation(rotacion);
        }
        else
        {
            transform.rotation = Quaternion.Euler(0f, 0f, rotacion);
        }

        int indice = BuscarWaypointMasCercano();
        if (indice >= 0) waypointactual = indice;
    }

    public void RetomarEnWaypointMasCercano()
    {
        if (waypoints == null || waypoints.Length == 0 || agent == null ||
            !agent.isActiveAndEnabled || !agent.isOnNavMesh)
            return;

        int indiceMasCercano = BuscarWaypointMasCercano();
        if (indiceMasCercano == -1)
            return;

        waypointactual = indiceMasCercano;
        isWaiting = false;
        tiempoEsperaRestante = 0f;
        agent.speed = Mathf.Max(0f, speed);
        agent.stoppingDistance = 0f;
        agent.isStopped = false;
        agent.SetDestination(waypoints[waypointactual].position);
    }

    private int BuscarWaypointMasCercano()
    {
        if (waypoints == null || waypoints.Length == 0) return -1;

        int indiceMasCercano = -1;
        float menorDistanciaSqr = Mathf.Infinity;
        Vector2 posicionActual = rb != null ? rb.position : (Vector2)transform.position;

        for (int i = 0; i < waypoints.Length; i++)
        {
            if (waypoints[i] == null)
                continue;

            float distSqr = ((Vector2)waypoints[i].position - posicionActual).sqrMagnitude;
            if (distSqr < menorDistanciaSqr)
            {
                menorDistanciaSqr = distSqr;
                indiceMasCercano = i;
            }
        }
        return indiceMasCercano;
    }

    public static void AlertarPorRuido(Vector2 origen, float radio)
    {
        if (GameManager.JuegoBloqueado || radio <= 0f || float.IsNaN(radio) ||
            float.IsInfinity(radio)) return;

        Collider2D[] cercanos = Physics2D.OverlapCircleAll(
            origen, radio, LayerMask.GetMask(Constantes.ENEMYLAYER));
        foreach (Collider2D cercano in cercanos)
        {
            IaPatrol enemigo = cercano.GetComponentInParent<IaPatrol>();
            if (enemigo != null) enemigo.OirRuido(origen);
        }
    }

    private void OirRuido(Vector2 origen)
    {
        if (!isActiveAndEnabled || GameManager.JuegoBloqueado || agent == null ||
            !agent.isActiveAndEnabled || !agent.isOnNavMesh) return;

        ultimaPosicionOida = origen;
        AlertadoPorSonido = true;
        isWaiting = false;
        tiempoEsperaRestante = 0f;
    }

    private void AcudirAlRuido()
    {
        float margen = Mathf.Max(0.01f, distanciaLlegada);
        agent.speed = Mathf.Max(0f, velocidadPersecucion);
        agent.stoppingDistance = margen;
        agent.isStopped = false;

        bool destinoValido = agent.SetDestination(ultimaPosicionOida);
        bool haLlegado = Vector2.Distance(rb.position, ultimaPosicionOida) <= margen + 0.01f;
        bool rutaTerminada = !agent.pathPending &&
            (agent.pathStatus == NavMeshPathStatus.PathInvalid ||
             (agent.pathStatus == NavMeshPathStatus.PathPartial && agent.remainingDistance <= margen + 0.01f));

        if (!destinoValido || haLlegado || rutaTerminada)
        {
            AlertadoPorSonido = false;
            agent.isStopped = true;
            agent.ResetPath();
            RetomarEnWaypointMasCercano();
            return;
        }

        if (agent.velocity.sqrMagnitude > 0.01f)
            RotarHacia((Vector2)rb.position + (Vector2)agent.velocity);
        else
            RotarHacia(ultimaPosicionOida);
    }

    private void RotarHacia(Vector2 destino)
    {
        Vector2 direccion = (destino - rb.position).normalized;
        if (direccion.sqrMagnitude < 0.0001f)
            return;

        float angulo = Mathf.Atan2(direccion.y, direccion.x) * Mathf.Rad2Deg;
        rb.MoveRotation(angulo);
    }
}
