using UnityEngine;

public class PlayerNoiseMaker : MonoBehaviour
{
    private Player playerScript;

    [SerializeField]
    private GameObject burbujaSonido;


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

        if (playerScript == null || playerScript.playerRB == null || burbujaSonido == null)
        {
            enabled = false;
            return;
        }
        burbujaSonido.SetActive(false);
    }

    void Update()
    {
        if (playerScript != null && playerScript.playerRB != null && burbujaSonido != null)
        {
            bool corriendo = !GameManager.JuegoBloqueado &&
                        playerScript.EstadoPlayer == Player.Estados.Corriendo &&
                        playerScript.playerRB.linearVelocity.sqrMagnitude > 0.01f;

            burbujaSonido.SetActive(corriendo);
        }


    }

    private void OnDisable()
    {
        if (burbujaSonido != null)
        {
            burbujaSonido.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(Constantes.ENEMYTAG))
        {
            // TODO: cambiar estado del enemigo que lo ha oido a SOSPECHA
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag(Constantes.ENEMYTAG))
        {
        }
    }
}
