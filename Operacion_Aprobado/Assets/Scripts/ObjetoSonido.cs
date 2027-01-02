using UnityEngine;
using UnityEngine.Audio;

public class ObjetoSonido : MonoBehaviour
{
    // Prefab de la onda sonora
    [SerializeField] private GameObject ondaSonoraPrefab;

    [Header("Sonido")]
    [SerializeField] private AudioClip sonidoRotura;
    [SerializeField] private AudioMixerGroup grupoSFX;

    private bool yaEmitido = false;
    private float tiempoVidaRestante = 2f;
    private Rigidbody2D cuerpo;
    private Vector2 velocidadGuardada;
    private float velocidadAngularGuardada;
    private bool movimientoGuardado;

    private void Awake()
    {
        cuerpo = GetComponent<Rigidbody2D>();

        GameAsserts.IsValidReference(cuerpo, $"cuerpo ({name})");
    }

    public void GuardarMovimiento()
    {
        if (cuerpo == null || yaEmitido || movimientoGuardado)
            return;

        velocidadGuardada = cuerpo.linearVelocity;
        velocidadAngularGuardada = cuerpo.angularVelocity;
        movimientoGuardado = true;

        cuerpo.linearVelocity = Vector2.zero;
        cuerpo.angularVelocity = 0f;
        cuerpo.simulated = false;
    }

    public void RestaurarMovimiento()
    {
        if (cuerpo == null || yaEmitido || !movimientoGuardado)
            return;

        cuerpo.simulated = true;
        cuerpo.linearVelocity = velocidadGuardada;
        cuerpo.angularVelocity = velocidadAngularGuardada;
        movimientoGuardado = false;
    }
    private void Start()
    {
        if (ondaSonoraPrefab == null)
        {
            Debug.LogError(
                $"No se ha asignado el prefab de la onda sonora ({name})",
                this);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isActiveAndEnabled ||
            GameManager.JuegoBloqueado)
        {
            return;
        }

        EmitirSonidoUnico();
    }

    private void Update()
    {
        if (GameManager.JuegoBloqueado || yaEmitido) return;

        tiempoVidaRestante = Mathf.Max(
            0f, tiempoVidaRestante - Time.deltaTime);

        if (tiempoVidaRestante <= 0f)
        {
            EmitirSonidoUnico();
        }
    }

    void EmitirSonidoUnico()
    {
        if (yaEmitido) return;
        yaEmitido = true;
        Vector2 origenSonido = transform.position;
        float radioSonido = Constantes.SONIDORAD * 0.5f;

        if (ondaSonoraPrefab != null)
        {
            GameObject onda = Instantiate(
                ondaSonoraPrefab,
                transform.position,
                Quaternion.identity,
                transform.parent);

            onda.transform.localScale = new Vector3(Constantes.SONIDORAD, Constantes.SONIDORAD, 1f);
            SpriteRenderer visual = onda.GetComponent<SpriteRenderer>();
            if (visual != null && visual.sprite != null)
            {
                Bounds alcance = visual.bounds;
                origenSonido = alcance.center;
                radioSonido = Mathf.Max(alcance.extents.x, alcance.extents.y);
            }
        }

        IaPatrol.AlertarPorRuido(origenSonido, radioSonido);

        if (sonidoRotura != null)
        {
            GameObject go = new GameObject("SonidoRotura");
            go.transform.position = transform.position;
            AudioSource fuente = go.AddComponent<AudioSource>();
            fuente.outputAudioMixerGroup = grupoSFX;
            fuente.spatialBlend = 0f;
            fuente.PlayOneShot(sonidoRotura);
            Destroy(go, sonidoRotura.length + 0.1f);
        }

        Destroy(gameObject);
    }
}
