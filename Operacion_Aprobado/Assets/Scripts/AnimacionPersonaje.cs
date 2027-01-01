using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Elige la animación del personaje (dirección y parado/andando) según su movimiento.
/// El sprite va en un hijo que no gira aunque el padre rote (los guardias rotan para
/// orientar su campo de visión). No modifica el movimiento ni la física.
/// </summary>
public class AnimacionPersonaje : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer sprite;
    [Tooltip("Guardias: la dirección se toma de hacia dónde miran (transform.right)")]
    [SerializeField] private bool mirarSegunRotacion;
    [SerializeField] private float umbralMovimiento = 0.05f;
    [Tooltip("Velocidad de la animación al correr")]
    [SerializeField] private float multiplicadorCorrer = 1.6f;
    [Tooltip("Transparencia del sprite cuando el jugador está escondido")]
    [SerializeField, Range(0f, 1f)] private float alfaEscondido = 0.5f;
    [Tooltip("Altura del sprite cuando el jugador va agachado o escondido (1 = normal)")]
    [SerializeField, Range(0.5f, 1f)] private float escalaAgachado = 0.8f;
    [Tooltip("Oscurecimiento del sprite cuando va agachado o escondido (1 = sin cambio)")]
    [SerializeField, Range(0f, 1f)] private float tonoAgachado = 0.8f;
    [Tooltip("Altura de los pies respecto al centro del sprite, en unidades (para aplastar sin que flote)")]
    [SerializeField] private float alturaPies = -0.46875f;

    private static readonly int ParamDireccion = Animator.StringToHash("Direccion");
    private static readonly int ParamAndando = Animator.StringToHash("Andando");

    // 0 = abajo, 1 = izquierda, 2 = derecha, 3 = arriba
    private int direccion;
    private Rigidbody2D rb;
    private NavMeshAgent agent;
    private Player player;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        agent = GetComponent<NavMeshAgent>();
        player = GetComponent<Player>();
        if (animator == null) animator = GetComponentInChildren<Animator>();
        if (sprite == null && animator != null) sprite = animator.GetComponent<SpriteRenderer>();
    }

    private void LateUpdate()
    {
        if (animator == null) return;

        Vector2 velocidad = Vector2.zero;
        if (agent != null && agent.isActiveAndEnabled) velocidad = agent.velocity;
        else if (rb != null) velocidad = rb.linearVelocity;

        bool andando = velocidad.sqrMagnitude > umbralMovimiento * umbralMovimiento;
        if (mirarSegunRotacion) direccion = DireccionDe(transform.right);
        else if (andando) direccion = DireccionDe(velocidad);

        animator.SetInteger(ParamDireccion, direccion);
        animator.SetBool(ParamAndando, andando);
        animator.speed = player != null && player.EstadoPlayer == Player.Estados.Corriendo
            ? multiplicadorCorrer : 1f;

        if (sprite != null && player != null)
        {
            bool escondido = player.EstadoPlayer == Player.Estados.Escondido;
            bool agachado = escondido || player.EstadoPlayer == Player.Estados.Agachado;

            float tono = agachado ? tonoAgachado : 1f;
            sprite.color = new Color(tono, tono, tono, escondido ? alfaEscondido : 1f);

            // Agachado: el sprite se aplasta en vertical manteniendo los pies en el suelo.
            float escala = agachado ? escalaAgachado : 1f;
            Transform visual = sprite.transform;
            visual.localScale = new Vector3(1f, escala, 1f);
            visual.localPosition = new Vector3(0f, alturaPies * (1f - escala), 0f);
        }

        // El sprite siempre derecho, aunque el personaje rote.
        animator.transform.rotation = Quaternion.identity;
    }

    private static int DireccionDe(Vector2 v)
    {
        if (Mathf.Abs(v.x) > Mathf.Abs(v.y)) return v.x < 0f ? 1 : 2;
        return v.y < 0f ? 0 : 3;
    }
}
