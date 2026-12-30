using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(AudioSource))]
public class VozDelayCuriquingue : MonoBehaviour
{
    [Header("Voz en Off Curiquingue")]
    // Clip de audio de la voz en off del nivel
    public AudioClip clipVozEnOff;

    // Tiempo de espera antes de iniciar tras pulsar Comenzar
    [Range(0f, 20f)]
    public float delaySegundos = 2f;

    // Volumen base de la voz en off
    [Range(0f, 10f)]
    public float volumen = 1f;

    [Header("Escena Permitida")]
    public string nombreEscenaPermitida = "Nivel1Curiquingue";

    [Header("Botón Toggle Volumen en Canvas / MenuPausa")]
    // Nombre exacto del botón en jerarquía (en tu escena: BotonVozenOff)
    public string nombreBotonVolumenVoz = "BotonVozenOff";

    // Referencia opcional si quieres arrastrar BotonVozenOff directo desde el Inspector
    public Button botonVolumenManual;

    // Sprite cuando la voz en off está activa
    public Sprite spriteVolumenActivo;

    // Sprite cuando la voz en off está silenciada/pausada
    public Sprite spriteVolumenMute;

    // Mantiene el estado mute/activo incluso tras perder o reiniciar el nivel
    public bool persistirEstadoEntreReinicios = true;

    [Header("Sonido del Botón de Volumen")]
    // Clip que suena cada vez que se pulsa BotonVozenOff (independiente de mute y reinicios)
    public AudioClip clipSonidoBotonVolumen;

    // Fuente dedicada opcional; si queda vacía se crea una interna persistente
    public AudioSource fuenteSonidoBoton;

    // Qué tan fuerte suena el clic del botón (0 = silencio, 1 = normal, hasta 2 para refuerzo)
    [Range(0f, 2f)]
    public float volumenSonidoBoton = 1f;

    // Permite que el clic suene aunque el juego esté en pausa (Time.timeScale = 0)
    public bool sonarEnPausa = true;

    [Header("Nombres Exactos de Botones en la Escena")]
    public string nombreBotonComenzar = "Comenzar";
    public string nombreBotonReiniciar1 = "Reiniciar";
    public string nombreBotonReiniciar2 = "BtnReiniciar";
    public string nombreBotonPausa = "BtnPause";
    public string nombreBotonContinuar = "Continuar";
    public string nombreBotonApagarVoz = "Button";

    public bool reproducirEnLoop = false;
    public bool usarTiempoReal = true;

    // Estado persistente entre derrotas, reinicios y recargas de escena
    private static bool vozSilenciadaGlobal = false;
    private static VozDelayCuriquingue instanciaActiva;

    private AudioSource audioSource;
    private Coroutine rutinaEspera;
    private bool yaDisparado = false;
    private bool pausadaManualmente = false;
    private bool canceladaDefinitivamente = false;
    private bool silenciadaLocal = false;

    private bool EstaSilenciada => persistirEstadoEntreReinicios ? vozSilenciadaGlobal : silenciadaLocal;

    private bool EsEscenaPermitida()
    {
        if (string.IsNullOrWhiteSpace(nombreEscenaPermitida)) return true;
        return SceneManager.GetActiveScene().name == nombreEscenaPermitida;
    }

    private static void DetenerSinTocarTime(AudioSource fuente)
    {
        if (fuente == null) return;

        try
        {
            if (fuente.isPlaying)
            {
                fuente.Stop();
            }
        }
        catch (InvalidOperationException)
        {
            // Ignorado si el AudioSource está en transición al salir de Play Mode
        }
    }

    private void Awake()
    {
        if (instanciaActiva != null && instanciaActiva != this)
        {
            if (instanciaActiva.clipVozEnOff == null && clipVozEnOff != null)
            {
                instanciaActiva.clipVozEnOff = clipVozEnOff;
            }

            if (instanciaActiva.spriteVolumenActivo == null && spriteVolumenActivo != null)
            {
                instanciaActiva.spriteVolumenActivo = spriteVolumenActivo;
            }

            if (instanciaActiva.spriteVolumenMute == null && spriteVolumenMute != null)
            {
                instanciaActiva.spriteVolumenMute = spriteVolumenMute;
            }

            if (instanciaActiva.clipSonidoBotonVolumen == null && clipSonidoBotonVolumen != null)
            {
                instanciaActiva.clipSonidoBotonVolumen = clipSonidoBotonVolumen;
            }

            instanciaActiva.delaySegundos = delaySegundos;
            instanciaActiva.volumen = volumen;
            instanciaActiva.nombreEscenaPermitida = nombreEscenaPermitida;
            instanciaActiva.nombreBotonVolumenVoz = nombreBotonVolumenVoz;
            instanciaActiva.nombreBotonApagarVoz = nombreBotonApagarVoz;
            instanciaActiva.volumenSonidoBoton = volumenSonidoBoton;
            instanciaActiva.sonarEnPausa = sonarEnPausa;
            instanciaActiva.persistirEstadoEntreReinicios = persistirEstadoEntreReinicios;
            instanciaActiva.reproducirEnLoop = reproducirEnLoop;
            instanciaActiva.usarTiempoReal = usarTiempoReal;

            instanciaActiva.AsegurarAudioSource();
            instanciaActiva.ConfigurarFuenteSonidoBoton();
            instanciaActiva.ResetearEstadoCompleto();
            instanciaActiva.ReconectarBotonesDeEscena();
            instanciaActiva.RefrescarSpriteBoton();

            Destroy(gameObject);
            return;
        }

        instanciaActiva = this;

        if (transform.parent != null)
        {
            transform.SetParent(null);
        }

        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded -= OnEscenaCargada;
        SceneManager.sceneLoaded += OnEscenaCargada;

        AsegurarAudioSource();
        ConfigurarFuenteSonidoBoton();
        ResetearEstadoCompleto();
        ReconectarBotonesDeEscena();
        RefrescarSpriteBoton();
    }

    private void OnDestroy()
    {
        if (instanciaActiva == this)
        {
            SceneManager.sceneLoaded -= OnEscenaCargada;
        }
    }

    private void OnEscenaCargada(Scene escena, LoadSceneMode modo)
    {
        AsegurarAudioSource();
        ConfigurarFuenteSonidoBoton();
        ResetearEstadoCompleto();

        if (!EsEscenaPermitida())
        {
            ApagarVozPorCambioEscena();
            return;
        }

        ReconectarBotonesDeEscena();
        RefrescarSpriteBoton();
    }

    private void OnValidate()
    {
        delaySegundos = Mathf.Clamp(delaySegundos, 0f, 20f);
        volumen = Mathf.Clamp(volumen, 0f, 10f);
        volumenSonidoBoton = Mathf.Clamp(volumenSonidoBoton, 0f, 2f);

        if (fuenteSonidoBoton != null)
        {
            fuenteSonidoBoton.ignoreListenerPause = sonarEnPausa;
        }
    }

    private void ConfigurarFuenteSonidoBoton()
    {
        if (fuenteSonidoBoton == null)
        {
            GameObject goAudioBoton = GameObject.Find("AudioSource_BotonCuriquingue");
            if (goAudioBoton == null)
            {
                goAudioBoton = new GameObject("AudioSource_BotonCuriquingue");
                DontDestroyOnLoad(goAudioBoton);
            }

            fuenteSonidoBoton = goAudioBoton.GetComponent<AudioSource>();
            if (fuenteSonidoBoton == null)
            {
                fuenteSonidoBoton = goAudioBoton.AddComponent<AudioSource>();
            }
        }

        fuenteSonidoBoton.playOnAwake = false;
        fuenteSonidoBoton.loop = false;
        fuenteSonidoBoton.mute = false;
        fuenteSonidoBoton.spatialBlend = 0f;
        fuenteSonidoBoton.ignoreListenerPause = sonarEnPausa;
    }

    private void ReconectarBotonesDeEscena()
    {
        if (!EsEscenaPermitida()) return;

        Button[] todosLosBotones = FindObjectsByType<Button>(FindObjectsInactive.Include);

        foreach (Button btn in todosLosBotones)
        {
            if (btn == null) continue;

            string nombreObj = btn.gameObject.name;

            if (!string.IsNullOrWhiteSpace(nombreBotonVolumenVoz) && nombreObj == nombreBotonVolumenVoz)
            {
                btn.onClick.RemoveListener(AlternarVolumenVoz);
                btn.onClick.AddListener(AlternarVolumenVoz);
            }
            else if (!string.IsNullOrWhiteSpace(nombreBotonComenzar) && nombreObj == nombreBotonComenzar)
            {
                btn.onClick.RemoveListener(IniciarVozConDelay);
                btn.onClick.AddListener(IniciarVozConDelay);
            }
            else if ((!string.IsNullOrWhiteSpace(nombreBotonReiniciar1) && nombreObj == nombreBotonReiniciar1) ||
                     (!string.IsNullOrWhiteSpace(nombreBotonReiniciar2) && nombreObj == nombreBotonReiniciar2))
            {
                btn.onClick.RemoveListener(BtnReiniciar);
                btn.onClick.AddListener(BtnReiniciar);
            }
            else if (!string.IsNullOrWhiteSpace(nombreBotonPausa) && nombreObj == nombreBotonPausa)
            {
                btn.onClick.RemoveListener(PausarVoz);
                btn.onClick.AddListener(PausarVoz);
            }
            else if (!string.IsNullOrWhiteSpace(nombreBotonContinuar) && nombreObj == nombreBotonContinuar)
            {
                btn.onClick.RemoveListener(ContinuarVoz);
                btn.onClick.AddListener(ContinuarVoz);
            }
            else if (!string.IsNullOrWhiteSpace(nombreBotonApagarVoz) && nombreObj == nombreBotonApagarVoz)
            {
                btn.onClick.RemoveListener(ApagarVozAlIrMenu);
                btn.onClick.AddListener(ApagarVozAlIrMenu);
            }
        }

        if (botonVolumenManual != null)
        {
            botonVolumenManual.onClick.RemoveListener(AlternarVolumenVoz);
            botonVolumenManual.onClick.AddListener(AlternarVolumenVoz);
        }
    }

    private void AsegurarAudioSource()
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
        audioSource.volume = Mathf.Clamp01(volumen);
        audioSource.spatialBlend = 0f;
        audioSource.mute = EstaSilenciada;
    }

    // Alterna entre B.Volumen y C.Volumen, reproduce el clic y pausa/reanuda la voz desde su posición
    public void AlternarVolumenVoz()
    {
        ReproducirSonidoBotonVolumen();
        EstablecerSilencioVoz(!EstaSilenciada);
    }

    public void ReproducirSonidoBotonVolumen()
    {
        if (clipSonidoBotonVolumen == null) return;

        ConfigurarFuenteSonidoBoton();
        fuenteSonidoBoton.mute = false;
        fuenteSonidoBoton.ignoreListenerPause = sonarEnPausa;
        fuenteSonidoBoton.PlayOneShot(clipSonidoBotonVolumen, volumenSonidoBoton);
    }

    public void EstablecerSilencioVoz(bool silenciar)
    {
        if (persistirEstadoEntreReinicios)
        {
            vozSilenciadaGlobal = silenciar;
        }
        else
        {
            silenciadaLocal = silenciar;
        }

        AplicarEstadoSilencioAudio(mantenerPosicion: true);
        RefrescarSpriteBoton();
    }

    private void AplicarEstadoSilencioAudio(bool mantenerPosicion)
    {
        if (audioSource == null) return;

        audioSource.volume = Mathf.Clamp01(volumen);

        if (EstaSilenciada)
        {
            audioSource.mute = true;
            if (mantenerPosicion && audioSource.isPlaying)
            {
                audioSource.Pause();
            }
        }
        else
        {
            audioSource.mute = false;
            if (mantenerPosicion && !pausadaManualmente && !canceladaDefinitivamente && audioSource.clip != null && audioSource.time > 0f && !audioSource.isPlaying)
            {
                audioSource.UnPause();
            }
        }
    }

    private void RefrescarSpriteBoton()
    {
        Sprite objetivo = EstaSilenciada ? spriteVolumenMute : spriteVolumenActivo;
        if (objetivo == null) return;

        if (botonVolumenManual != null && botonVolumenManual.targetGraphic is Image imgManual)
        {
            imgManual.sprite = objetivo;
        }

        if (string.IsNullOrWhiteSpace(nombreBotonVolumenVoz)) return;

        Button[] botones = FindObjectsByType<Button>(FindObjectsInactive.Include);
        foreach (Button btn in botones)
        {
            if (btn != null && btn.gameObject.name == nombreBotonVolumenVoz && btn.targetGraphic is Image img)
            {
                img.sprite = objetivo;
            }
        }
    }

    public void IniciarVozConDelay()
    {
        if (!EsEscenaPermitida())
        {
            ApagarVozPorCambioEscena();
            return;
        }

        AsegurarAudioSource();

        if (canceladaDefinitivamente || yaDisparado || audioSource == null || clipVozEnOff == null) return;

        yaDisparado = true;
        pausadaManualmente = false;

        DetenerSinTocarTime(audioSource);
        audioSource.clip = clipVozEnOff;
        audioSource.loop = reproducirEnLoop;
        audioSource.volume = Mathf.Clamp01(volumen);
        audioSource.mute = EstaSilenciada;

        if (rutinaEspera != null)
        {
            StopCoroutine(rutinaEspera);
            rutinaEspera = null;
        }

        RefrescarSpriteBoton();
        rutinaEspera = StartCoroutine(EsperarYReproducir());
    }

    public void PausarVoz()
    {
        if (!EsEscenaPermitida()) return;

        AsegurarAudioSource();
        if (canceladaDefinitivamente || audioSource == null) return;

        pausadaManualmente = true;

        if (audioSource.clip == clipVozEnOff && clipVozEnOff != null)
        {
            audioSource.Pause();
        }
    }

    public void ContinuarVoz()
    {
        if (!EsEscenaPermitida()) return;

        AsegurarAudioSource();
        if (canceladaDefinitivamente || audioSource == null) return;

        pausadaManualmente = false;
        audioSource.volume = Mathf.Clamp01(volumen);

        if (audioSource.clip != null && !EstaSilenciada)
        {
            audioSource.mute = false;
            audioSource.UnPause();
        }
    }

    public void ApagarVozAlIrMenu()
    {
        AsegurarAudioSource();
        canceladaDefinitivamente = true;
        yaDisparado = true;
        pausadaManualmente = false;

        if (rutinaEspera != null)
        {
            StopCoroutine(rutinaEspera);
            rutinaEspera = null;
        }

        if (audioSource != null)
        {
            audioSource.loop = false;
            DetenerSinTocarTime(audioSource);
        }
    }

    private void ApagarVozPorCambioEscena()
    {
        AsegurarAudioSource();
        yaDisparado = false;
        pausadaManualmente = false;

        if (rutinaEspera != null)
        {
            StopCoroutine(rutinaEspera);
            rutinaEspera = null;
        }

        if (audioSource != null)
        {
            audioSource.loop = false;
            DetenerSinTocarTime(audioSource);
        }
    }

    public void BtnReiniciar()
    {
        if (!EsEscenaPermitida()) return;

        AsegurarAudioSource();
        ResetearEstadoCompleto();
        RefrescarSpriteBoton();
    }

    public void ReiniciarEstadoParaNuevaPartida()
    {
        if (!EsEscenaPermitida()) return;

        AsegurarAudioSource();
        ResetearEstadoCompleto();
        RefrescarSpriteBoton();
    }

    private void ResetearEstadoCompleto()
    {
        canceladaDefinitivamente = false;
        yaDisparado = false;
        pausadaManualmente = false;

        if (rutinaEspera != null)
        {
            StopCoroutine(rutinaEspera);
            rutinaEspera = null;
        }

        if (audioSource != null)
        {
            DetenerSinTocarTime(audioSource);
            audioSource.loop = reproducirEnLoop;
            audioSource.volume = Mathf.Clamp01(volumen);
            audioSource.mute = EstaSilenciada;
        }
    }

    private IEnumerator EsperarYReproducir()
    {
        float tiempoEspera = Mathf.Clamp(delaySegundos, 0f, 20f);
        float transcurrido = 0f;

        while (transcurrido < tiempoEspera)
        {
            if (!EsEscenaPermitida())
            {
                ApagarVozPorCambioEscena();
                rutinaEspera = null;
                yield break;
            }

            if (canceladaDefinitivamente || !yaDisparado)
            {
                rutinaEspera = null;
                yield break;
            }

            if (!pausadaManualmente && !EstaSilenciada)
            {
                transcurrido += usarTiempoReal ? Time.unscaledDeltaTime : Time.deltaTime;
            }

            yield return null;
        }

        if (!EsEscenaPermitida())
        {
            ApagarVozPorCambioEscena();
            rutinaEspera = null;
            yield break;
        }

        AsegurarAudioSource();

        if (!canceladaDefinitivamente && yaDisparado && audioSource != null && clipVozEnOff != null)
        {
            audioSource.clip = clipVozEnOff;
            audioSource.loop = reproducirEnLoop;
            audioSource.volume = Mathf.Clamp01(volumen);
            audioSource.mute = EstaSilenciada;
            audioSource.Play();

            if (pausadaManualmente || EstaSilenciada)
            {
                audioSource.Pause();
            }
        }

        rutinaEspera = null;
    }
}
