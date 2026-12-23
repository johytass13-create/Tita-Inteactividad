using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using Blocks.Extras;

public class TemporizadorDerrotaNivel3 : MonoBehaviour
{
    [Header("UI del Temporizador")]
    public TMP_Text textoTemporizador;

    [Header("Banner de Victoria (Detiene el Temporizador)")]
    public GameObject bannerVictoria3;
    public GameObject botonAvanzar;
    public GameObject bannerPasaste;

    [Header("Banner de Derrota")]
    public GameObject bannerDerrota3;

    [Header("Duración")]
    // 300 segundos = 5:00
    public float duracionSegundos = 300f;

    [Header("Reinicio en Derrota y Respawn Point")]
    public string tagRespawnPoint = "RespawnPoint";
    public float cooldownReinicioCheckpoint = 0.5f;

    [Header("Detección por Nombre: EliminationZone")]
    public string nombreEscenaValida = "Nivel3Chuzalongo";
    public string nombreEliminationZone = "EliminationZone";
    public string tagJugador = "Player";
    public float cooldownReinicioEliminationZone = 1.0f;

    // Déjalo desactivado si EliminationZone ya controla el congelamiento + 4s + reinicio
    public bool reiniciarAlTocarEliminationZone = false;

    [Header("Congelar Jugador al Terminar")]
    public GameObject jugador;
    public Transform puntoReaparicion;
    public MonoBehaviour[] scriptsMovimientoJugador;
    public bool detenerAudiosJugadorAlPerder = true;

    [Header("Sonido de Derrota")]
    public AudioClip clipSonidoDerrota;
    [Range(0f, 1f)]
    public float volumenDerrota = 1f;
    public AudioSource audioSourceDerrota;

    [Header("Navegación")]
    public string nombreEscenaMenu = "Menuinicial";

    private float tiempoRestante;
    private float ultimoReinicioCheckpoint = -999f;
    private float ultimoReinicioEliminationZone = -999f;
    private bool corriendo = false;
    private bool congeladoPorEliminationZone = false;
    private bool derrotaActivada = false;
    private bool victoriaConseguida = false;
    private Collider2D colliderEliminationZone;
    private Collider2D[] collidersJugador;

    private bool EsEscenaValida()
    {
        if (string.IsNullOrWhiteSpace(nombreEscenaValida)) return true;
        return SceneManager.GetActiveScene().name == nombreEscenaValida;
    }

    private bool HayVictoriaActiva()
    {
        if (victoriaConseguida) return true;

        if (bannerVictoria3 != null && bannerVictoria3.activeInHierarchy) return true;
        if (botonAvanzar != null && botonAvanzar.activeInHierarchy) return true;
        if (bannerPasaste != null && bannerPasaste.activeInHierarchy) return true;

        return false;
    }

    public void DetenerTemporizadorPorVictoria()
    {
        victoriaConseguida = true;
        corriendo = false;
        congeladoPorEliminationZone = false;
        ActualizarTexto();
    }

    // 1) Congela el temporizador en el segundo exacto donde el jugador toca EliminationZone
    private void ManejarPersonajeEliminadoEnZona(string nombreEscena)
    {
        if (!EsEscenaValida() || nombreEscena != SceneManager.GetActiveScene().name) return;
        CongelarTemporizadorPorEliminationZone();
    }

    public void CongelarTemporizadorPorEliminationZone()
    {
        if (HayVictoriaActiva()) return;
        congeladoPorEliminationZone = true;
        corriendo = false;
        ActualizarTexto();
    }

    // 2) Tras los 4 segundos de EliminationZone, vuelve a 5:00 y reanuda el conteo
    private void ManejarReinicioSolicitadoEnZona(string nombreEscena)
    {
        if (!EsEscenaValida() || nombreEscena != SceneManager.GetActiveScene().name) return;
        ReiniciarYReanudarTemporizadorTrasEspera();
    }

    public void ReiniciarYReanudarTemporizadorTrasEspera()
    {
        if (HayVictoriaActiva()) return;

        congeladoPorEliminationZone = false;
        derrotaActivada = false;
        tiempoRestante = Mathf.Max(0f, duracionSegundos);
        corriendo = true;

        if (bannerDerrota3 != null)
        {
            bannerDerrota3.SetActive(false);
        }

        RestaurarJugador();
        ActualizarTexto();
    }

    public void ReiniciarTemporizadorPorRespawnPoint()
    {
        if (HayVictoriaActiva()) return;

        if (Time.unscaledTime - ultimoReinicioCheckpoint < cooldownReinicioCheckpoint) return;
        ultimoReinicioCheckpoint = Time.unscaledTime;

        congeladoPorEliminationZone = false;
        tiempoRestante = Mathf.Max(0f, duracionSegundos);
        derrotaActivada = false;
        corriendo = true;

        if (bannerDerrota3 != null)
        {
            bannerDerrota3.SetActive(false);
        }

        ActualizarTexto();
    }

    public void ReiniciarTemporizadorPorDerrotaORespawn()
    {
        if (HayVictoriaActiva()) return;

        congeladoPorEliminationZone = false;
        tiempoRestante = Mathf.Max(0f, duracionSegundos);
        derrotaActivada = false;
        corriendo = true;

        if (bannerDerrota3 != null)
        {
            bannerDerrota3.SetActive(false);
        }

        RestaurarJugador();
        ActualizarTexto();
    }

    public void ReiniciarTemporizadorPorEliminationZone()
    {
        if (!reiniciarAlTocarEliminationZone || HayVictoriaActiva()) return;

        if (Time.unscaledTime - ultimoReinicioEliminationZone < cooldownReinicioEliminationZone) return;
        ultimoReinicioEliminationZone = Time.unscaledTime;

        congeladoPorEliminationZone = false;
        tiempoRestante = Mathf.Max(0f, duracionSegundos);
        derrotaActivada = false;
        corriendo = true;

        if (bannerDerrota3 != null)
        {
            bannerDerrota3.SetActive(false);
        }

        ActualizarTexto();
    }

    private void OnEnable()
    {
        EliminationZone.OnPersonajeEliminadoEnZona += ManejarPersonajeEliminadoEnZona;
        EliminationZone.OnReinicioTemporizadorSolicitado += ManejarReinicioSolicitadoEnZona;
        SceneManager.sceneLoaded += OnEscenaCargada;
    }

    private void OnDisable()
    {
        EliminationZone.OnPersonajeEliminadoEnZona -= ManejarPersonajeEliminadoEnZona;
        EliminationZone.OnReinicioTemporizadorSolicitado -= ManejarReinicioSolicitadoEnZona;
        SceneManager.sceneLoaded -= OnEscenaCargada;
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

        VincularEliminationZonePorNombre();
    }

    private void OnEscenaCargada(Scene escena, LoadSceneMode modo)
    {
        congeladoPorEliminationZone = false;
        VincularEliminationZonePorNombre();
    }

    private void OnValidate()
    {
        duracionSegundos = Mathf.Max(0f, duracionSegundos);
        cooldownReinicioCheckpoint = Mathf.Max(0f, cooldownReinicioCheckpoint);
        cooldownReinicioEliminationZone = Mathf.Max(0f, cooldownReinicioEliminationZone);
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

        VincularEliminationZonePorNombre();

        tiempoRestante = Mathf.Max(0f, duracionSegundos);
        congeladoPorEliminationZone = false;
        corriendo = true;
        derrotaActivada = false;
        victoriaConseguida = false;
        ActualizarTexto();
    }

    private void VincularEliminationZonePorNombre()
    {
        colliderEliminationZone = null;

        if (!string.IsNullOrWhiteSpace(nombreEliminationZone))
        {
            GameObject zona = GameObject.Find(nombreEliminationZone);
            if (zona == null)
            {
                Transform[] todos = FindObjectsByType<Transform>(FindObjectsInactive.Include);
                for (int i = 0; i < todos.Length; i++)
                {
                    if (todos[i] != null && todos[i].gameObject.name == nombreEliminationZone)
                    {
                        zona = todos[i].gameObject;
                        break;
                    }
                }
            }

            if (zona != null)
            {
                colliderEliminationZone = zona.GetComponent<Collider2D>();
                if (colliderEliminationZone == null)
                {
                    colliderEliminationZone = zona.GetComponentInChildren<Collider2D>(true);
                }
            }
        }

        if (jugador == null && !string.IsNullOrWhiteSpace(tagJugador))
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag(tagJugador);
            if (playerObj != null)
            {
                jugador = playerObj;
            }
        }

        if (jugador != null)
        {
            collidersJugador = jugador.GetComponentsInChildren<Collider2D>(true);
        }
        else
        {
            collidersJugador = null;
        }
    }

    private void Update()
    {
        if (HayVictoriaActiva())
        {
            victoriaConseguida = true;
            corriendo = false;
            return;
        }

        if (reiniciarAlTocarEliminationZone)
        {
            VerificarContactoEliminationZone();
        }

        if (congeladoPorEliminationZone || !corriendo) return;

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

    private void VerificarContactoEliminationZone()
    {
        if (colliderEliminationZone == null)
        {
            VincularEliminationZonePorNombre();
            if (colliderEliminationZone == null) return;
        }

        if (collidersJugador == null || collidersJugador.Length == 0)
        {
            if (jugador != null)
            {
                collidersJugador = jugador.GetComponentsInChildren<Collider2D>(true);
            }
            if (collidersJugador == null || collidersJugador.Length == 0) return;
        }

        for (int i = 0; i < collidersJugador.Length; i++)
        {
            Collider2D colPlayer = collidersJugador[i];
            if (colPlayer == null || !colPlayer.enabled || !colPlayer.gameObject.activeInHierarchy) continue;

            if (colliderEliminationZone.IsTouching(colPlayer))
            {
                ReiniciarTemporizadorPorEliminationZone();
                break;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other == null) return;

        if (reiniciarAlTocarEliminationZone &&
            !string.IsNullOrWhiteSpace(nombreEliminationZone) &&
            other.gameObject.name == nombreEliminationZone)
        {
            ReiniciarTemporizadorPorEliminationZone();
            return;
        }

        if (!string.IsNullOrWhiteSpace(tagRespawnPoint) && other.CompareTag(tagRespawnPoint))
        {
            ReiniciarTemporizadorPorRespawnPoint();
        }
    }

    public void RepetirNivel()
    {
        Time.timeScale = 1f;
        congeladoPorEliminationZone = false;
        tiempoRestante = Mathf.Max(0f, duracionSegundos);
        derrotaActivada = false;
        corriendo = true;
        ActualizarTexto();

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

    private void RestaurarJugador()
    {
        if (scriptsMovimientoJugador != null)
        {
            for (int i = 0; i < scriptsMovimientoJugador.Length; i++)
            {
                if (scriptsMovimientoJugador[i] != null)
                {
                    scriptsMovimientoJugador[i].enabled = true;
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
                    comp.enabled = true;
                }
            }

            Rigidbody2D rb = jugador.GetComponentInChildren<Rigidbody2D>(true);
            if (rb != null)
            {
                rb.simulated = true;
                rb.linearVelocity = Vector2.zero;
                rb.angularVelocity = 0f;
            }

            if (detenerAudiosJugadorAlPerder)
            {
                AudioSource[] fuentesJugador = jugador.GetComponentsInChildren<AudioSource>(true);
                for (int i = 0; i < fuentesJugador.Length; i++)
                {
                    AudioSource src = fuentesJugador[i];
                    if (src == null) continue;
                    src.mute = false;
                }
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