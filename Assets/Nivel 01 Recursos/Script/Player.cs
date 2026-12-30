using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    public float playerSpeed;
    private Rigidbody2D rb;
    public Vector2 playerDirection;
    private Animator anim;
    private AudioSource audioSource;

    [Header("Audio de Botones")]
    public AudioSource botonAudioSource; // AudioSource dedicado para botones (volumen independiente)

    [Header("Audio de Vuelo Curiquingue")]
    public AudioSource vueloAudioSource; // Canal de audio dedicado opcional para el vuelo del Curiquingue
    public AudioClip clipVueloCuriquingue;
    [Range(0f, 5f)]
    public float volumenClipVueloCuriquingue = 1f;
    [Range(0.25f, 3f)]
    public float pitchClipVueloCuriquingue = 1f;
    public float duracionPausaElectrocutar = 0.6f;

    public AudioClip clipMensaje;         // Sonido al recoger un mensaje
    [Range(0f, 5f)]
    public float volumenClipMensaje = 1f;
    public AudioClip clipElectrocutar;    // Sonido al chocar con una nube
    [Range(0f, 5f)]
    public float volumenClipElectrocutar = 1f;
    public AudioClip clipBoton;           // Sonido genérico para botones
    [Range(0f, 5f)]
    public float volumenClipBoton = 1f;
    public AudioClip clipBotonComenzar;  // Sonido específico al pulsar el botón Comenzar
    [Range(0f, 5f)]
    public float volumenClipBotonComenzar = 1f;

    [Header("Audio de Victoria y Derrota")]
    public AudioSource panelAudioSource; // Canal 2D opcional para paneles finales (si queda vacío se crea uno)
    public AudioClip clipVictoria;
    [Range(0f, 5f)]
    public float volumenClipVictoria = 1f;
    public AudioClip clipDerrota;
    [Range(0f, 5f)]
    public float volumenClipDerrota = 1f;

    [Header("Bloqueo de Botones en WinPanel / RestartPanel")]
    public Button btnPause;
    public Button botonVozEnOff;
    public Button btnMenu;
    public Button btnReiniciar;
    [Tooltip("Opcional: CanvasGroup SOLO del contenedor de botones HUD/Pausa (NO del Canvas que contiene WinPanel/RestartPanel)")]
    public CanvasGroup canvasGroupBotonesBloqueables;

    public float floatAmplitude = 2f;
    public float floatFrequency = 3f;

    public int puntosMensajes = 0;
    public int golpesNubes = 0;

    public GameObject instructionPanel;
    public GameObject winPanel;
    public GameObject restartPanel;

    [Header("Sistema de Vidas Visuales")]
    public GameObject[] arrayVidas; // Arrastra aquí Vida1, Vida2, Vida3, Vida4 y Vida5 desde la Jerarquía

    private bool juegoIniciado = false;
    private bool estaMuerto = false;
    private bool partidaTerminada = false;
    private bool estaElectrocutado = false;
    private bool botonesBloqueadosPorPanel = false;
    private bool saliendoDeEscena = false;
    private Coroutine rutinaReanudarVuelo;
    private Coroutine rutinaAnimacionMuerte;
    private AudioSource sfxElectrocutarSource;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();
        audioSource = GetComponent<AudioSource>();

        if (botonAudioSource == null)
        {
            botonAudioSource = audioSource;
        }

        if (vueloAudioSource == null)
        {
            vueloAudioSource = audioSource;
        }

        ResolverBotonesBloqueables();
        ConfigurarPanelAudioSource();

        if (winPanel != null) winPanel.SetActive(false);
        if (restartPanel != null) restartPanel.SetActive(false);
        EstablecerBloqueoBotonesFinales(false);

        if (instructionPanel != null)
        {
            instructionPanel.SetActive(true);
            Time.timeScale = 0f; // Pausa el juego al arrancar
            juegoIniciado = false;
        }
        else
        {
            Time.timeScale = 1f;
            juegoIniciado = true;
            IniciarLoopVueloCuriquingue();
        }
    }

    private static void PrepararFuenteClip(AudioSource fuente)
    {
        if (fuente == null) return;
        fuente.resource = null;
    }

    private void ResolverBotonesBloqueables()
    {
        if (btnPause == null) btnPause = BuscarBotonPorNombre("BtnPause");
        if (botonVozEnOff == null) botonVozEnOff = BuscarBotonPorNombre("BotonVozenOff");
        if (btnMenu == null) btnMenu = BuscarBotonPorNombre("BtnMenu");
        if (btnReiniciar == null) btnReiniciar = BuscarBotonPorNombre("BtnReiniciar");
    }

    private static Button BuscarBotonPorNombre(string nombreBoton)
    {
        Button[] botones = FindObjectsByType<Button>(FindObjectsInactive.Include);
        for (int i = 0; i < botones.Length; i++)
        {
            if (botones[i] != null && botones[i].gameObject.name == nombreBoton)
            {
                return botones[i];
            }
        }
        return null;
    }

    private bool CanvasGroupContienePanelFinal()
    {
        if (canvasGroupBotonesBloqueables == null) return false;

        Transform root = canvasGroupBotonesBloqueables.transform;
        bool enWin = winPanel != null && (winPanel.transform == root || winPanel.transform.IsChildOf(root));
        bool enRestart = restartPanel != null && (restartPanel.transform == root || restartPanel.transform.IsChildOf(root));
        return enWin || enRestart;
    }

    private void EstablecerBloqueoBotonesFinales(bool bloquear)
    {
        ResolverBotonesBloqueables();
        botonesBloqueadosPorPanel = bloquear;

        bool interactivos = !bloquear;
        if (btnPause != null) btnPause.interactable = interactivos;
        if (botonVozEnOff != null) botonVozEnOff.interactable = interactivos;
        if (btnMenu != null) btnMenu.interactable = interactivos;
        if (btnReiniciar != null) btnReiniciar.interactable = interactivos;

        if (canvasGroupBotonesBloqueables != null && !CanvasGroupContienePanelFinal())
        {
            canvasGroupBotonesBloqueables.interactable = interactivos;
            canvasGroupBotonesBloqueables.blocksRaycasts = interactivos;
        }
    }

    private bool HayPanelFinalActivo()
    {
        bool winActivo = winPanel != null && winPanel.activeInHierarchy;
        bool restartActivo = restartPanel != null && restartPanel.activeInHierarchy;
        return winActivo || restartActivo;
    }

    private void ConfigurarPanelAudioSource()
    {
        if (saliendoDeEscena) return;

        if (panelAudioSource == null)
        {
            GameObject canalPanel = new GameObject("CanalPanelesCuriquingue");
            canalPanel.transform.SetParent(transform);
            canalPanel.transform.localPosition = Vector3.zero;

            panelAudioSource = canalPanel.AddComponent<AudioSource>();
            panelAudioSource.playOnAwake = false;
            panelAudioSource.loop = false;
            panelAudioSource.spatialBlend = 0f;
            panelAudioSource.panStereo = 0f;
        }

        PrepararFuenteClip(panelAudioSource);
        panelAudioSource.ignoreListenerPause = true;
    }

    private void ReproducirSonidoPanel(AudioClip clip, float volumen)
    {
        if (clip == null || saliendoDeEscena) return;

        ConfigurarPanelAudioSource();
        if (panelAudioSource == null) return;

        panelAudioSource.PlayOneShot(clip, Mathf.Max(0f, volumen));
    }

    void Update()
    {
        bool panelFinalActivo = HayPanelFinalActivo();
        if (panelFinalActivo != botonesBloqueadosPorPanel)
        {
            EstablecerBloqueoBotonesFinales(panelFinalActivo);
        }

        if (restartPanel != null && restartPanel.activeInHierarchy)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                ReiniciarNivel();
            }
            return; // Detiene el resto del Update si ya estamos muertos/en pausa
        }

        if (!juegoIniciado || estaMuerto || partidaTerminada) return;

        float directionY = Input.GetAxisRaw("Vertical");
        float directionX = Input.GetAxisRaw("Horizontal");
        playerDirection = new Vector2(directionX, directionY).normalized;

        if (vueloAudioSource != null && vueloAudioSource != audioSource)
        {
            vueloAudioSource.volume = Mathf.Clamp(volumenClipVueloCuriquingue, 0f, 5f);
            vueloAudioSource.pitch = Mathf.Clamp(pitchClipVueloCuriquingue, 0.25f, 3f);
        }
    }

    void FixedUpdate()
    {
        if (!juegoIniciado || estaMuerto || partidaTerminada) return;

        float targetVelocityY = playerDirection.y * playerSpeed;

        if (playerDirection.y == 0)
        {
            targetVelocityY = Mathf.Sin(Time.time * floatFrequency) * floatAmplitude;
        }

        rb.linearVelocity = new Vector2(playerDirection.x * playerSpeed, targetVelocityY);
    }

    private void IniciarLoopVueloCuriquingue()
    {
        if (saliendoDeEscena || partidaTerminada || estaMuerto || estaElectrocutado || clipVueloCuriquingue == null) return;

        AudioSource fuenteVuelo = vueloAudioSource != null ? vueloAudioSource : audioSource;
        if (fuenteVuelo == null) return;

        // Si el mismo AudioSource también se usa para otros sonidos, creamos un canal hijo en loop para no pisarlos
        if (fuenteVuelo == audioSource)
        {
            GameObject canalHijo = new GameObject("CanalVueloCuriquingue");
            canalHijo.transform.SetParent(transform);
            canalHijo.transform.localPosition = Vector3.zero;

            vueloAudioSource = canalHijo.AddComponent<AudioSource>();
            vueloAudioSource.playOnAwake = false;
            vueloAudioSource.spatialBlend = 0f;
            vueloAudioSource.panStereo = 0f;
            fuenteVuelo = vueloAudioSource;
        }

        PrepararFuenteClip(fuenteVuelo);
        fuenteVuelo.clip = clipVueloCuriquingue;
        fuenteVuelo.loop = true;
        fuenteVuelo.volume = Mathf.Clamp(volumenClipVueloCuriquingue, 0f, 5f);
        fuenteVuelo.pitch = Mathf.Clamp(pitchClipVueloCuriquingue, 0.25f, 3f);

        if (!fuenteVuelo.isPlaying)
        {
            fuenteVuelo.Play();
        }
    }

    private void PausarVueloPorElectrocutar()
    {
        estaElectrocutado = true;

        if (rutinaReanudarVuelo != null)
        {
            StopCoroutine(rutinaReanudarVuelo);
            rutinaReanudarVuelo = null;
        }

        if (vueloAudioSource != null && vueloAudioSource != audioSource)
        {
            vueloAudioSource.Stop();
        }
    }

    private IEnumerator ReanudarVueloTrasElectrocutar()
    {
        yield return new WaitForSeconds(Mathf.Max(0.05f, duracionPausaElectrocutar));

        estaElectrocutado = false;
        rutinaReanudarVuelo = null;

        if (!saliendoDeEscena && !estaMuerto && !partidaTerminada && juegoIniciado)
        {
            IniciarLoopVueloCuriquingue();
        }
    }

    private void DetenerLoopVueloCuriquingue()
    {
        estaElectrocutado = false;

        if (rutinaReanudarVuelo != null)
        {
            StopCoroutine(rutinaReanudarVuelo);
            rutinaReanudarVuelo = null;
        }

        if (vueloAudioSource != null && vueloAudioSource != sfxElectrocutarSource)
        {
            vueloAudioSource.loop = false;
            if (vueloAudioSource.isPlaying)
            {
                vueloAudioSource.Stop();
            }
        }
    }

    private void ReproducirSonidoElectrocutar()
    {
        if (clipElectrocutar == null || saliendoDeEscena) return;

        if (sfxElectrocutarSource == null)
        {
            GameObject canalElectrocutar = new GameObject("CanalElectrocutar");
            canalElectrocutar.transform.SetParent(transform);
            canalElectrocutar.transform.localPosition = Vector3.zero;

            sfxElectrocutarSource = canalElectrocutar.AddComponent<AudioSource>();
            sfxElectrocutarSource.playOnAwake = false;
            sfxElectrocutarSource.loop = false;
            sfxElectrocutarSource.spatialBlend = 0f;
            sfxElectrocutarSource.panStereo = 0f;
        }

        PrepararFuenteClip(sfxElectrocutarSource);
        sfxElectrocutarSource.PlayOneShot(clipElectrocutar, Mathf.Max(0f, volumenClipElectrocutar));
    }

    public void ReproducirSonidoBotonComenzar()
    {
        bool usaClipComenzar = clipBotonComenzar != null;
        AudioClip clipAUsar = usaClipComenzar ? clipBotonComenzar : clipBoton;
        float volumenAUsar = Mathf.Max(0f, usaClipComenzar ? volumenClipBotonComenzar : volumenClipBoton);
        AudioSource fuenteBotones = botonAudioSource != null ? botonAudioSource : audioSource;

        if (fuenteBotones != null && clipAUsar != null)
        {
            PrepararFuenteClip(fuenteBotones);
            fuenteBotones.PlayOneShot(clipAUsar, volumenAUsar);
        }
    }

    public void ComenzarJuego()
    {
        ReproducirSonidoBotonComenzar();
        StartCoroutine(EsperarYComenzar());
    }

    IEnumerator EsperarYComenzar()
    {
        yield return new WaitForSecondsRealtime(0.15f);

        if (instructionPanel != null)
        {
            instructionPanel.SetActive(false);
        }

        Time.timeScale = 1f;
        juegoIniciado = true;
        IniciarLoopVueloCuriquingue();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!juegoIniciado || estaMuerto || partidaTerminada) return;

        // 1. Recoger iconos de mensajes para ganar
        if (collision.CompareTag("Mensaje"))
        {
            puntosMensajes++;
            if (audioSource != null && clipMensaje != null)
            {
                PrepararFuenteClip(audioSource);
                audioSource.PlayOneShot(clipMensaje, Mathf.Max(0f, volumenClipMensaje));
            }
            Destroy(collision.gameObject); // Elimina el mensaje de la escena

            if (puntosMensajes >= 11)
            {
                GanarJuego();
            }
        }

        // 2. Tocar las nubes azules para perder vidas
        if (collision.CompareTag("Nube"))
        {
            golpesNubes++;
            Destroy(collision.gameObject); // Elimina la nube tocada

            // NUEVO: Desactivar visualmente una vida de la UI por cada golpe
            int indiceVida = golpesNubes - 1;
            if (arrayVidas != null && indiceVida >= 0 && indiceVida < arrayVidas.Length)
            {
                if (arrayVidas[indiceVida] != null)
                {
                    arrayVidas[indiceVida].SetActive(false);
                }
            }

            ReproducirSonidoElectrocutar();

            // Cada vez que toca una nube, se electrocute un instante
            if (anim != null)
            {
                anim.SetTrigger("Electrocutar");
            }

            // Si llega a 5 nubes tocadas, se acaba el juego
            if (golpesNubes >= 5)
            {
                estaMuerto = true;
                if (rb != null) rb.linearVelocity = Vector2.zero;
                DetenerLoopVueloCuriquingue();
                if (rutinaAnimacionMuerte != null) StopCoroutine(rutinaAnimacionMuerte);
                rutinaAnimacionMuerte = StartCoroutine(EsperarAnimacionMuerte());
            }
            else
            {
                PausarVueloPorElectrocutar();
                rutinaReanudarVuelo = StartCoroutine(ReanudarVueloTrasElectrocutar());
            }
        }
    }

    IEnumerator EsperarAnimacionMuerte()
    {
        yield return new WaitForSeconds(1f);
        rutinaAnimacionMuerte = null;
        PerderJuego();
    }

    void GanarJuego()
    {
        if (partidaTerminada) return;
        partidaTerminada = true;
        DetenerLoopVueloCuriquingue();
        if (winPanel != null) winPanel.SetActive(true);
        EstablecerBloqueoBotonesFinales(true);
        ReproducirSonidoPanel(clipVictoria, volumenClipVictoria);
        Time.timeScale = 0f; // Pausa el juego
    }

    void PerderJuego()
    {
        if (partidaTerminada) return;
        partidaTerminada = true;
        DetenerLoopVueloCuriquingue();
        if (restartPanel != null) restartPanel.SetActive(true);
        EstablecerBloqueoBotonesFinales(true);
        ReproducirSonidoPanel(clipDerrota, volumenClipDerrota);
        Time.timeScale = 0f; // Pausa el juego
    }

    public void ReiniciarNivel()
    {
        saliendoDeEscena = true;
        if (rutinaAnimacionMuerte != null)
        {
            StopCoroutine(rutinaAnimacionMuerte);
            rutinaAnimacionMuerte = null;
        }
        DetenerLoopVueloCuriquingue();
        ReproducirSonidoBoton();
        StartCoroutine(EsperarYReiniciar());
    }

    IEnumerator EsperarYReiniciar()
    {
        yield return new WaitForSecondsRealtime(0.2f);
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void IrMenuPrincipal()
    {
        saliendoDeEscena = true;
        if (rutinaAnimacionMuerte != null)
        {
            StopCoroutine(rutinaAnimacionMuerte);
            rutinaAnimacionMuerte = null;
        }
        DetenerLoopVueloCuriquingue();
        ReproducirSonidoBoton();
        StartCoroutine(EsperarYCambiarMenu());
    }

    IEnumerator EsperarYCambiarMenu()
    {
        yield return new WaitForSecondsRealtime(0.2f);
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menuinicial");
    }

    void ReproducirSonidoBoton()
    {
        AudioSource fuenteBotones = botonAudioSource != null ? botonAudioSource : audioSource;

        if (fuenteBotones != null && clipBoton != null)
        {
            PrepararFuenteClip(fuenteBotones);
            fuenteBotones.PlayOneShot(clipBoton, Mathf.Max(0f, volumenClipBoton));
        }
    }

    public void SiguienteNivel()
    {
        saliendoDeEscena = true;
        DetenerLoopVueloCuriquingue();
        ReproducirSonidoBoton();
        StartCoroutine(EsperarYCambiarACuestionario3());
    }

    IEnumerator EsperarYCambiarACuestionario3()
    {
        yield return new WaitForSecondsRealtime(0.15f);
        Time.timeScale = 1f;
        SceneManager.LoadScene("Cuestionario3");
    }

    private void OnDisable()
    {
        DetenerLoopVueloCuriquingue();
        if (rutinaAnimacionMuerte != null)
        {
            StopCoroutine(rutinaAnimacionMuerte);
            rutinaAnimacionMuerte = null;
        }
    }

    private void OnDestroy()
    {
        saliendoDeEscena = true;
        DetenerLoopVueloCuriquingue();
    }
}
