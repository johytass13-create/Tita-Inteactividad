using UnityEngine;

public class Footstepsaudio : MonoBehaviour
{
    [Header("Audio de caminata")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip clipCaminata;
    [SerializeField] private bool reproducirEnLoop = true;

    [Range(0f, 1f)]
    [SerializeField] private float volumen = 1f;

    [Header("Detección de movimiento")]
    [SerializeField] private Rigidbody2D rb2D;
    [SerializeField] private float velocidadMinima = 0.1f;
    [SerializeField] private bool requiereEstarEnSuelo = true;
    [SerializeField] private LayerMask capaSuelo = ~0;
    [SerializeField] private Transform puntoSuelo;
    [SerializeField] private float radioDeteccionSuelo = 0.2f;

    private Vector3 ultimaPosicion;

    private void Awake()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.playOnAwake = false;
        audioSource.loop = reproducirEnLoop;
        audioSource.volume = volumen;

        if (clipCaminata != null)
        {
            audioSource.clip = clipCaminata;
        }

        if (rb2D == null)
        {
            rb2D = GetComponent<Rigidbody2D>();
        }

        ultimaPosicion = transform.position;
    }

    private void OnEnable()
    {
        ultimaPosicion = transform.position;
    }

    private void Update()
    {
        if (audioSource == null || clipCaminata == null)
        {
            DetenerAudio();
            return;
        }

        audioSource.loop = reproducirEnLoop;
        audioSource.volume = volumen;

        if (audioSource.clip != clipCaminata)
        {
            audioSource.clip = clipCaminata;
        }

        bool estaMoviendose = CalcularSiSeMueve();
        bool estaEnSuelo = !requiereEstarEnSuelo || EstaTocandoSuelo();

        if (estaMoviendose && estaEnSuelo)
        {
            if (!audioSource.isPlaying)
            {
                audioSource.Play();
            }
        }
        else
        {
            DetenerAudio();
        }

        ultimaPosicion = transform.position;
    }

    private bool CalcularSiSeMueve()
    {
        if (rb2D != null)
        {
            return Mathf.Abs(rb2D.linearVelocity.x) > velocidadMinima;
        }

        float deltaTime = Time.deltaTime;
        if (deltaTime <= 0.0001f) return false;

        float velocidadCalculada = Mathf.Abs(transform.position.x - ultimaPosicion.x) / deltaTime;
        return velocidadCalculada > velocidadMinima;
    }

    private bool EstaTocandoSuelo()
    {
        Vector2 origen = puntoSuelo != null ? (Vector2)puntoSuelo.position : (Vector2)transform.position;
        return Physics2D.OverlapCircle(origen, radioDeteccionSuelo, capaSuelo) != null;
    }

    public void DetenerAudio()
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
        }
    }

    private void OnDisable()
    {
        DetenerAudio();
    }

    private void OnDrawGizmosSelected()
    {
        if (!requiereEstarEnSuelo) return;

        Gizmos.color = Color.green;
        Vector2 origen = puntoSuelo != null ? (Vector2)puntoSuelo.position : (Vector2)transform.position;
        Gizmos.DrawWireSphere(origen, radioDeteccionSuelo);
    }
}
