using UnityEngine;

public class PlayerNoiseMaker : MonoBehaviour
{
    private Player playerScript;

    [SerializeField]
    private GameObject burbujaSonido;
    private CircleCollider2D circuloSonido;


    void Start()
    {
        playerScript = GetComponent<Player>();

        if (playerScript == null)
        {
            Debug.LogError($"No se ha obtenido script de Player ({name})");
        }
        if (burbujaSonido == null)
        {
            Debug.LogError($"No se ha asignado GameObject a burbujaSonido ({name})");
        }

        if (burbujaSonido != null) circuloSonido = burbujaSonido.GetComponent<CircleCollider2D>();
        if (circuloSonido == null)
            Debug.LogError("PlayerNoiseMaker: la burbuja necesita un CircleCollider2D.", this);

        if (playerScript == null || playerScript.playerRB == null || burbujaSonido == null ||
            circuloSonido == null)
        {
            enabled = false;
            return;
        }
        burbujaSonido.SetActive(false);
    }

    void Update()
    {
        if (burbujaSonido != null) burbujaSonido.SetActive(HaceRuido());
    }

    private void OnDisable()
    {
        if (burbujaSonido != null)
        {
            burbujaSonido.SetActive(false);
        }
    }

    private bool HaceRuido()
    {
        return isActiveAndEnabled && !GameManager.JuegoBloqueado && playerScript != null &&
            playerScript.playerRB != null && playerScript.EstadoPlayer == Player.Estados.Corriendo &&
            playerScript.playerRB.linearVelocity.sqrMagnitude > 0.01f;
    }

    private void FixedUpdate()
    {
        if (!HaceRuido() || circuloSonido == null || !circuloSonido.enabled) return;

        burbujaSonido.SetActive(true);
        Bounds alcance = circuloSonido.bounds;
        IaPatrol.AlertarPorRuido(alcance.center, Mathf.Max(alcance.extents.x, alcance.extents.y));
    }
}
