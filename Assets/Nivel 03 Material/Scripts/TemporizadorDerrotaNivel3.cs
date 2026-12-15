using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TemporizadorDerrotaNivel3 : MonoBehaviour
{
    [Header("UI del Temporizador")]
    public TMP_Text textoTemporizador;

    [Header("Banner de Victoria (Detiene el Temporizador)")]
    [Tooltip("Arrastra aquí BannerVictoria3 desde la jerarquía")]
    public GameObject bannerVictoria3;

    [Tooltip("Arrastra aquí BotonAvanzar desde la jerarquía")]
    public GameObject botonAvanzar;

    [Tooltip("Arrastra aquí BannerPasaste desde la jerarquía")]
    public GameObject bannerPasaste;

    [Header("Banner de Derrota")]
    [Tooltip("Arrastra aquí BannerDerrota3 desde la jerarquía")]
    public GameObject bannerDerrota3;

    [Header("Duración")]
    [Tooltip("Duración inicial en segundos (90 segundos = 1 : 30)")]
    public float duracionSegundos = 90f;

    [Header("Congelar Jugador al Terminar")]
    [Tooltip("Arrastra aquí el objeto Player de la jerarquía")]
    public GameObject jugador;

    [Tooltip("Opcional: arrastra aquí un Transform como Punto_De_Reaparicion2")]
    public Transform puntoReaparicion;

    [Tooltip("Opcional: arrastra aquí otros scripts extra del jugador que quieras desactivar al perder")]
    public MonoBehaviour[] scriptsMovimientoJugador;

    [Tooltip("Si está activo, detiene y silencia todos los AudioSource del jugador (incluyendo pasos y salto) al perder")]
    public bool detenerAudiosJugadorAlPerder = true;

    [Header("Sonido de Derrota")]
    [Tooltip("Arrastra aquí el clip de audio que sonará al aparecer BannerDerrota3")]
    public AudioClip clipSonidoDerrota;

    [Range(0f, 1f)]
    public float volumenDerrota = 1f;

    [Tooltip("Opcional: si lo dejas vacío, se usará o creará un AudioSource en este objeto")]
    public AudioSource audioSourceDerrota;

    [Header("Navegación")]
    [Tooltip("Nombre exacto de la escena del menú inicial")]
    public string nombreEscenaMenu = "Menuinicial";

    private float tiempoRestante;
    private bool corriendo = false;
    private bool derrotaActivada = false;
    private bool victoriaConseguida = false;

    private bool HayVictoriaActiva()
    {
        if (victoriaConseguida) return true;

        if (bannerVictoria3 != null && bannerVictoria3.activeInHierarchy) return true;
        if (botonAvanzar != null && botonAvanzar.activeInHierarchy) return true;
        if (bannerPasaste != null && bannerPasaste.activeInHierarchy) return true;

        return false;
    }

    // Llamable desde ScriptVictoria3 o por evento si se desea detener explícitamente al ganar
    public void DetenerTemporizadorPorVictoria()
    {
        victoriaConseguida = true;
        corriendo = false;
        ActualizarTexto();
    }

    private void Awake()
    {
        if (audioSourceDerrota == null)
        {
            audioSourceDerrota = GetComponent<AudioSource>();
            if (audioSourceDerrota == null && clipSonidoDerrota != null)
            {
                audioSourceDerrota = gameObject.AddComponent<AudioSource>();
            }
        }

        if (audioSourceDerrota != null)
        {
            audioSourceDerrota.playOnAwake = false;
        }
    }

    private void Start()
    {
        if (bannerDerrota3 != null)
        {
            bannerDerrota3.SetActive(false);
        }

        if (jugador != null && puntoReaparicion != null)
        {
            jugador.transform.position = puntoReaparicion.position;
        }

        tiempoRestante = Mathf.Max(0f, duracionSegundos);
        corriendo = true;
        derrotaActivada = false;
        victoriaConseguida = false;
        ActualizarTexto();
    }

    private void Update()
    {
        if (HayVictoriaActiva())
        {
            victoriaConseguida = true;
            corriendo = false;
            return;
        }

        if (!corriendo) return;

        tiempoRestante -= Time.deltaTime;

        if (tiempoRestante <= 0f)
        {
            tiempoRestante = 0f;
            corriendo = false;
            ActualizarTexto();
            MostrarDerrota();
            return;
        }

        ActualizarTexto();
    }

    public void RepetirNivel()
    {
        Time.timeScale = 1f;
        Scene escenaActual = SceneManager.GetActiveScene();
        SceneManager.LoadScene(escenaActual.name);
    }

    public void VolverAlMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nombreEscenaMenu);
    }

    private void MostrarDerrota()
    {
        if (derrotaActivada || HayVictoriaActiva()) return;
        derrotaActivada = true;

        CongelarJugador();
        DetenerAudiosJugador();

        if (bannerDerrota3 != null)
        {
            bannerDerrota3.SetActive(true);
        }

        ReproducirSonidoDerrota();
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
        if (!detenerAudiosJugadorAlPerder || jugador == null) return;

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

    private void ReproducirSonidoDerrota()
    {
        if (clipSonidoDerrota == null) return;

        if (audioSourceDerrota != null)
        {
            audioSourceDerrota.PlayOneShot(clipSonidoDerrota, Mathf.Clamp01(volumenDerrota));
        }
        else
        {
            AudioSource.PlayClipAtPoint(clipSonidoDerrota, transform.position, Mathf.Clamp01(volumenDerrota));
        }
    }

    private void ActualizarTexto()
    {
        if (textoTemporizador == null) return;

        int totalSegundos = Mathf.CeilToInt(tiempoRestante);
        int minutos = totalSegundos / 60;
        int segundos = totalSegundos % 60;

        textoTemporizador.text = $"{minutos} : {segundos:00}";
    }
}