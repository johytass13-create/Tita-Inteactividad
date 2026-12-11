using UnityEngine;
using UnityEngine.SceneManagement;

public class ScriptVictoria3 : MonoBehaviour
{
    [Header("Banner de Victoria")]
    [Tooltip("Arrastra aquí BannerVictoria3 desde la jerarquía")]
    public GameObject bannerVictoria3;

    [Header("Congelar Jugador al Ganar")]
    [Tooltip("Arrastra aquí el objeto Player de la jerarquía")]
    public GameObject jugador;

    [Tooltip("Opcional: arrastra aquí otros scripts extra del jugador que quieras desactivar al ganar")]
    public MonoBehaviour[] scriptsMovimientoJugador;

    [Tooltip("Si está activo, detiene y silencia todos los AudioSource del jugador (incluyendo pasos y salto) al ganar")]
    public bool detenerAudiosJugadorAlGanar = true;

    [Header("Temporizador Opcional")]
    [Tooltip("Opcional: arrastra aquí el componente TemporizadorDerrotaNivel3 para pausarlo al ganar")]
    public TemporizadorDerrotaNivel3 temporizadorNivel3;

    [Header("Sonido de Victoria")]
    [Tooltip("Arrastra aquí el clip de audio que sonará al aparecer BannerVictoria3")]
    public AudioClip clipSonidoVictoria;

    [Range(0f, 1f)]
    public float volumenVictoria = 1f;

    [Tooltip("Opcional: si lo dejas vacío, se usará o creará un AudioSource en este objeto")]
    public AudioSource audioSourceVictoria;

    [Header("Siguiente Escena")]
    [Tooltip("Nombre exacto de la escena de créditos")]
    public string nombreEscenaCreditos = "Créditos";

    private bool victoriaActivada = false;

    private void Awake()
    {
        if (audioSourceVictoria == null)
        {
            audioSourceVictoria = GetComponent<AudioSource>();
            if (audioSourceVictoria == null && clipSonidoVictoria != null)
            {
                audioSourceVictoria = gameObject.AddComponent<AudioSource>();
            }
        }

        if (audioSourceVictoria != null)
        {
            audioSourceVictoria.playOnAwake = false;
        }
    }

    private void Start()
    {
        if (bannerVictoria3 != null)
        {
            bannerVictoria3.SetActive(false);
        }

        victoriaActivada = false;
    }

    public void AvanzarACreditos()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nombreEscenaCreditos);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (victoriaActivada) return;

        bool esJugador = false;
        if (jugador != null)
        {
            esJugador = other.gameObject == jugador || other.transform.IsChildOf(jugador.transform);
        }
        else
        {
            esJugador = other.CompareTag("Player") || other.transform.root.CompareTag("Player");
        }

        if (!esJugador) return;

        ActivarVictoria();
    }

    private void ActivarVictoria()
    {
        victoriaActivada = true;

        if (temporizadorNivel3 != null)
        {
            temporizadorNivel3.enabled = false;
        }

        CongelarJugador();
        DetenerAudiosJugador();

        if (bannerVictoria3 != null)
        {
            bannerVictoria3.SetActive(true);
        }

        ReproducirSonidoVictoria();
    }

    private void CongelarJugador()
    {
        if (scriptsMovimientoJugador != null)
        {
            for (int i = 0; i < scriptsMovimientoJugador.Length; i++)
            {
                if (scriptsMovimientoJugador[i] != null)
                {
                    scriptsMovimientoJugador[i].enabled = false;
                }
            }
        }

        if (jugador != null)
        {
            MonoBehaviour[] componentes = jugador.GetComponentsInChildren<MonoBehaviour>(true);
            for (int i = 0; i < componentes.Length; i++)
            {
                MonoBehaviour comp = componentes[i];
                if (comp == null || comp == this) continue;

                string nombreTipo = comp.GetType().Name;
                if (nombreTipo.Contains("Movement") || nombreTipo.Contains("Ability"))
                {
                    comp.enabled = false;
                }
            }

            Rigidbody2D rb = jugador.GetComponentInChildren<Rigidbody2D>(true);
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.angularVelocity = 0f;
                rb.simulated = false;
            }
        }
    }

    private void DetenerAudiosJugador()
    {
        if (!detenerAudiosJugadorAlGanar || jugador == null) return;

        AudioSource[] fuentesJugador = jugador.GetComponentsInChildren<AudioSource>(true);
        for (int i = 0; i < fuentesJugador.Length; i++)
        {
            AudioSource src = fuentesJugador[i];
            if (src == null) continue;

            src.Stop();
            src.loop = false;
            src.mute = true;
        }
    }

    private void ReproducirSonidoVictoria()
    {
        if (clipSonidoVictoria == null) return;

        if (audioSourceVictoria != null)
        {
            audioSourceVictoria.PlayOneShot(clipSonidoVictoria, Mathf.Clamp01(volumenVictoria));
        }
        else
        {
            AudioSource.PlayClipAtPoint(clipSonidoVictoria, transform.position, Mathf.Clamp01(volumenVictoria));
        }
    }
}