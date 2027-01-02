using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerVidas : MonoBehaviour
{
    [Header("Sonido")]
    [SerializeField] private AudioSource golpes;
    [SerializeField] private AudioClip golpe;
    [SerializeField] private AudioClip muerte;

    public int vidas { get; private set; }
    private float tiempoInvulnerable = 0f;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        vidas = Constantes.VIDASINICIALES;
    }

    // Update is called once per frame
    void Update()
    {
        if (GameManager.JuegoBloqueado) return;

        if (tiempoInvulnerable > 0f)
        {
            tiempoInvulnerable -= Time.deltaTime;
        }
    }

    /// <summary>
    /// Detecta colisiones con enemigos
    /// </summary>
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag(Constantes.ENEMYTAG))
        {
            PerderVida();
        }
    }
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag(Constantes.ENEMYTAG))
        {
            PerderVida();
        }
    }

    /// <summary>
    /// Resta una vida (mínimo 0) si no está en periodo de invulnerabilidad
    /// </summary>
    void PerderVida()
    {
        if (GameManager.JuegoBloqueado || tiempoInvulnerable > 0f || vidas <= 0) return;

        vidas = Mathf.Max(vidas - 1, 0);
        tiempoInvulnerable = Constantes.TIEMPOINVULNERABLE;

        if (vidas == 0)
        {
            StartCoroutine(Morir());
            return;
        }

        if (golpes != null && golpe != null) golpes.PlayOneShot(golpe);
    }

    private System.Collections.IEnumerator Morir()
    {
        float espera = 0.1f;
        if (golpes != null && muerte != null)
        {
            golpes.PlayOneShot(muerte);
            espera = muerte.length + 0.15f;
        }
        else if (golpes != null && golpe != null)
        {
            golpes.PlayOneShot(golpe);
        }

        yield return new WaitForSeconds(espera);

        SaveManager.objetosRecogidos.Clear();
        SaveManager.puertasAbiertas.Clear();
        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.CancelarCargaPendiente();
            // Si se llegó a esta planta por la escalera, se reaparece en ella.
            if (SaveManager.Instance.ReaparecerEnPlanta(gameObject.scene.name)) yield break;
        }
        SceneManager.LoadScene(gameObject.scene.name);
    }

    public void SetVidas(int valor)
    {
        vidas = Mathf.Clamp(valor, 0, Constantes.VIDASINICIALES);
        tiempoInvulnerable = Constantes.TIEMPOINVULNERABLE;
    }
}
