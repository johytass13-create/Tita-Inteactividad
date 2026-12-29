using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(AudioSource))]
public class VozDelayChuzalongo : MonoBehaviour
{
    [Header("Voz en Off del Nivel")]
    // Clip de audio de la voz en off de Chuzalongo
    public AudioClip clipVozEnOff;

    // Tiempo de espera en segundos antes de iniciar el audio
    [Range(0f, 20f)]
    public float delayInicioSegundos = 2f;

    // Volumen base de la voz en off
    [Range(0f, 10f)]
    public float volumen = 1f;

    // Repetir en bucle durante el nivel si está activo
    public bool reproducirEnLoop = false;

    // Usar tiempo real para ignorar Time.timeScale = 0 en pausas
    public bool usarTiempoReal = false;

    [Header("Botón Toggle Volumen en CanvasPausa")]
    // Nombre exacto del botón dentro de CanvasPausa
    public string nombreBotonVolumen = "BotonParaVozEnOff";

    // Referencia opcional si quieres arrastrar el botón directo desde el Inspector
    public Button botonVolumenManual;

    // Sprite cuando la voz en off está activa
    public Sprite spriteVolumenActivo;

    // Sprite cuando la voz en off está silenciada/pausada
    public Sprite spriteVolumenMute;

    // Mantiene el estado mute/activo incluso tras perder o reiniciar el nivel
    public bool persistirEstadoEntreReinicios = true;

    [Header("Sonido del Botón de Volumen")]
    // Clip que suena cada vez que se pulsa el botón (independiente de mute y reinicios)
    public AudioClip clipSonidoBotonVolumen;

    // Fuente dedicada opcional; si queda vacía se crea una interna persistente
    public AudioSource fuenteSonidoBoton;

    // Qué tan fuerte suena el clic del botón (0 = silencio, 1 = normal, hasta 2 para refuerzo)
    [Range(0f, 2f)]
    public float volumenSonidoBoton = 1f;

    // Permite que el clic suene aunque el juego esté en pausa (Time.timeScale = 0)
    public bool sonarEnPausa = true;

    [Header("Botones de Control en Escena")]
    public string nombreBotonPausa = "BotonPausa";
    public string nombreBotonReanudar = "BotonReanudar";
    public string nombreBotonReiniciar = "BotonReiniciar";
    public string nombreBotonReintentar = "BotonReintentar";

    // Estado persistente entre derrotas, reinicios y recargas de escena
    private static bool vozSilenciadaGlobal = false;

    private AudioSource audioSource;
    private Coroutine rutinaDelay;
    private bool pausadaPorBoton = false;
    private bool silenciadaLocal = false;

    private bool EstaSilenciada => persistirEstadoEntreReinicios ? vozSilenciadaGlobal : silenciadaLocal;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = reproducirEnLoop;
        audioSource.volume = Mathf.Clamp01(volumen);
        audioSource.clip = clipVozEnOff;
        audioSource.mute = EstaSilenciada;

        ConfigurarFuenteSonidoBoton();

        SceneManager.sceneLoaded -= OnEscenaCargada;
        SceneManager.sceneLoaded += OnEscenaCargada;
        UIPausaScript.OnReintentarNivel3ConCheckpoint -= ConservarVozAlReintentarEnCheckpoint;
        UIPausaScript.OnReintentarNivel3ConCheckpoint += ConservarVozAlReintentarEnCheckpoint;

        AplicarEstadoSilencioAudio(mantenerPosicion: false);
        ReconectarBotonesDeEscena();
        RefrescarSpriteBoton();
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnEscenaCargada;
        UIPausaScript.OnReintentarNivel3ConCheckpoint -= ConservarVozAlReintentarEnCheckpoint;
    }

    private void ConservarVozAlReintentarEnCheckpoint()
    {
        pausadaPorBoton = false;

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        if (audioSource == null || clipVozEnOff == null) return;

        audioSource.clip = clipVozEnOff;
        audioSource.loop = reproducirEnLoop;
        audioSource.volume = Mathf.Clamp01(volumen);
        audioSource.mute = EstaSilenciada;

        // Si ya está reproduciendo o aún está en su delay inicial, no se toca ni se reinicia
        if (audioSource.isPlaying || rutinaDelay != null)
        {
            RefrescarSpriteBoton();
            return;
        }

        // Si estaba pausada por el botón, se reanuda desde su posición actual
        if (audioSource.time > 0f)
        {
            if (!EstaSilenciada)
            {
                audioSource.UnPause();
            }
        }
        else if (!EstaSilenciada)
        {
            audioSource.Play();
        }

        RefrescarSpriteBoton();
    }

    private void OnEscenaCargada(Scene escena, LoadSceneMode modo)
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        ConfigurarFuenteSonidoBoton();

        // Limpia pausa del menú al recargar, pero conserva el estado mute/activo
        pausadaPorBoton = false;
        ReconectarBotonesDeEscena();
        AplicarEstadoSilencioAudio(mantenerPosicion: false);
        RefrescarSpriteBoton();
    }

    private void ConfigurarFuenteSonidoBoton()
    {
        if (fuenteSonidoBoton == null)
        {
            GameObject goAudioBoton = GameObject.Find("AudioSource_BotonChuzalongo");
            if (goAudioBoton == null)
            {
                goAudioBoton = new GameObject("AudioSource_BotonChuzalongo");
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
        Button[] botones = FindObjectsByType<Button>(FindObjectsInactive.Include);

        foreach (Button btn in botones)
        {
            if (btn == null) continue;

            string nombreObj = btn.gameObject.name;

            if (!string.IsNullOrWhiteSpace(nombreBotonVolumen) && nombreObj == nombreBotonVolumen)
            {
                btn.onClick.RemoveListener(AlternarVolumenVoz);
                btn.onClick.AddListener(AlternarVolumenVoz);
            }
            else if (!string.IsNullOrWhiteSpace(nombreBotonPausa) && nombreObj == nombreBotonPausa)
            {
                btn.onClick.RemoveListener(BotonPausa);
                btn.onClick.AddListener(BotonPausa);
            }
            else if (!string.IsNullOrWhiteSpace(nombreBotonReanudar) && nombreObj == nombreBotonReanudar)
            {
                btn.onClick.RemoveListener(BotonReanudar);
                btn.onClick.AddListener(BotonReanudar);
            }
            else if (!string.IsNullOrWhiteSpace(nombreBotonReiniciar) && nombreObj == nombreBotonReiniciar)
            {
                btn.onClick.RemoveListener(ReiniciarEstadoVoz);
                btn.onClick.AddListener(ReiniciarEstadoVoz);
            }
            else if (!string.IsNullOrWhiteSpace(nombreBotonReintentar) && nombreObj == nombreBotonReintentar)
            {
                // Al reintentar en checkpoint no se reinicia la voz en off
                btn.onClick.RemoveListener(ReiniciarEstadoVoz);
            }
        }

        if (botonVolumenManual != null)
        {
            botonVolumenManual.onClick.RemoveListener(AlternarVolumenVoz);
            botonVolumenManual.onClick.AddListener(AlternarVolumenVoz);
        }
    }

    private void Start()
    {
        IniciarConDelay();
    }

    private void OnValidate()
    {
        delayInicioSegundos = Mathf.Clamp(delayInicioSegundos, 0f, 20f);
        volumen = Mathf.Clamp(volumen, 0f, 10f);
        volumenSonidoBoton = Mathf.Clamp(volumenSonidoBoton, 0f, 2f);

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        if (audioSource != null)
        {
            audioSource.loop = reproducirEnLoop;
            audioSource.volume = Mathf.Clamp01(volumen);
            if (clipVozEnOff != null && !Application.isPlaying)
            {
                audioSource.clip = clipVozEnOff;
            }
        }

        if (fuenteSonidoBoton != null)
        {
            fuenteSonidoBoton.ignoreListenerPause = sonarEnPausa;
        }
    }

    // Alterna entre B.Volumen y C.Volumen, reproduce el clic y silencia/pausa o reanuda la voz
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
            if (mantenerPosicion && !pausadaPorBoton && audioSource.clip != null && audioSource.time > 0f && !audioSource.isPlaying)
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

        if (string.IsNullOrWhiteSpace(nombreBotonVolumen)) return;

        Button[] botones = FindObjectsByType<Button>(FindObjectsInactive.Include);
        foreach (Button btn in botones)
        {
            if (btn != null && btn.gameObject.name == nombreBotonVolumen && btn.targetGraphic is Image img)
            {
                img.sprite = objetivo;
            }
        }
    }

    public void IniciarConDelay()
    {
        if (rutinaDelay != null)
        {
            StopCoroutine(rutinaDelay);
            rutinaDelay = null;
        }

        pausadaPorBoton = false;

        if (clipVozEnOff == null)
        {
            RefrescarSpriteBoton();
            return;
        }

        audioSource.Stop();
        audioSource.time = 0f;
        audioSource.clip = clipVozEnOff;
        audioSource.loop = reproducirEnLoop;
        audioSource.volume = Mathf.Clamp01(volumen);
        audioSource.mute = EstaSilenciada;

        RefrescarSpriteBoton();
        rutinaDelay = StartCoroutine(RutinaEsperarYReproducir());
    }

    // Se asigna a BotonPausa: frena el audio en el punto exacto donde se pausó
    public void BotonPausa()
    {
        pausadaPorBoton = true;

        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Pause();
        }
    }

    // Se asigna a BotonReanudar: continúa el audio desde donde se pausó si no está silenciado
    public void BotonReanudar()
    {
        pausadaPorBoton = false;

        if (audioSource != null && audioSource.clip != null && !EstaSilenciada)
        {
            audioSource.mute = false;
            audioSource.volume = Mathf.Clamp01(volumen);
            audioSource.UnPause();
        }
    }

    // Limpia pausa y reinicia el ciclo al pulsar BotonReiniciar
    public void ReiniciarEstadoVoz()
    {
        pausadaPorBoton = false;
        IniciarConDelay();
    }

    public void DetenerVoz()
    {
        pausadaPorBoton = false;

        if (rutinaDelay != null)
        {
            StopCoroutine(rutinaDelay);
            rutinaDelay = null;
        }

        if (audioSource != null)
        {
            audioSource.Stop();
            audioSource.time = 0f;
        }
    }

    private IEnumerator RutinaEsperarYReproducir()
    {
        float espera = Mathf.Clamp(delayInicioSegundos, 0f, 20f);
        float transcurrido = 0f;

        while (transcurrido < espera)
        {
            if (!pausadaPorBoton && !EstaSilenciada)
            {
                transcurrido += usarTiempoReal ? Time.unscaledDeltaTime : Time.deltaTime;
            }

            yield return null;
        }

        if (audioSource != null && clipVozEnOff != null)
        {
            audioSource.clip = clipVozEnOff;
            audioSource.loop = reproducirEnLoop;
            audioSource.volume = Mathf.Clamp01(volumen);
            audioSource.mute = EstaSilenciada;
            audioSource.Play();

            if (pausadaPorBoton || EstaSilenciada)
            {
                audioSource.Pause();
            }
        }

        rutinaDelay = null;
    }
}
