using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(AudioSource))]
public class VozDelayCarbunco : MonoBehaviour
{
    [Header("Voz en Off del Nivel")]
    // Clip de audio de la voz en off para este nivel
    public AudioClip clipVozEnOff;

    // Tiempo de espera en segundos antes de iniciar el audio
    [Range(0f, 20f)]
    public float delayInicioSegundos = 2f;

    // Volumen base de la voz en off
    [Range(0f, 1f)]
    public float volumen = 1f;

    // Repetir en bucle durante el nivel si está activo
    public bool reproducirEnLoop = false;

    // Usar tiempo real para ignorar Time.timeScale = 0 en pausas
    public bool usarTiempoReal = false;

    [Header("Botón Toggle Volumen en CanvasPausa")]
    // Nombre exacto del botón dentro de CanvasPausa
    public string nombreBotonVolumen = "BotonVolumenVoz";

    // Referencia opcional si quieres arrastrar el botón directo desde el Inspector
    public Button botonVolumenManual;

    // Sprite cuando la voz en off está activa
    public Sprite spriteVolumenActivo;

    // Sprite cuando la voz en off está silenciada/pausada
    public Sprite spriteVolumenMute;

    // Mantiene el estado mute/activo incluso tras perder o reiniciar el nivel
    public bool persistirEstadoEntreReinicios = true;

    // Si está activo, al pulsar Reintentar con checkpoint ya tomado la voz no se corta ni reinicia
    public bool conservarVozAlReintentarEnCheckpoint = true;

    [Header("Sonido del Botón de Volumen")]
    // Clip que suena cada vez que se pulsa el botón (independiente de mute y reinicios)
    public AudioClip clipSonidoBotonVolumen;

    // Fuente dedicada opcional; si queda vacía se crea una interna persistente
    public AudioSource fuenteSonidoBoton;

    // Qué tan fuerte suena el clic del botón (0 = silencio, 1 = normal, >1 si necesitas refuerzo)
    [Range(0f, 2f)]
    public float volumenSonidoBoton = 1f;

    // Permite que el clic suene incluso si el juego está en pausa (Time.timeScale = 0)
    public bool sonarEnPausa = true;

    [Header("Botones de Control en Escena")]
    public string nombreBotonPausa = "BotonPausa";
    public string nombreBotonReanudar = "BotonReanudar";
    public string nombreBotonReintentar = "BotonReintentar";
    public string nombreBotonReiniciar = "BotonReiniciar";

    // Estado persistente entre cargas de escena y reinicios del nivel
    private static bool vozSilenciadaGlobal = false;

    private AudioSource audioSource;
    private Coroutine rutinaDelay;
    private bool pausadaPorMenuPausa = false;
    private bool silenciadaLocal = false;
    private bool ignorarSiguienteReinicioPorCheckpoint = false;

    private bool EstaSilenciada => persistirEstadoEntreReinicios ? vozSilenciadaGlobal : silenciadaLocal;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = reproducirEnLoop;
        audioSource.volume = volumen;
        audioSource.clip = clipVozEnOff;

        ConfigurarFuenteSonidoBoton();

        SceneManager.sceneLoaded -= OnEscenaCargada;
        SceneManager.sceneLoaded += OnEscenaCargada;

        UIPausaScript.OnReintentarEnCheckpoint -= OnReintentarEnCheckpoint;
        UIPausaScript.OnReintentarEnCheckpoint += OnReintentarEnCheckpoint;

        AplicarEstadoSilencioAudio(mantenerPosicion: false);
        ReconectarBotonesDeEscena();
        RefrescarSpriteBoton();
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnEscenaCargada;
        UIPausaScript.OnReintentarEnCheckpoint -= OnReintentarEnCheckpoint;
    }

    private void OnReintentarEnCheckpoint()
    {
        if (!conservarVozAlReintentarEnCheckpoint) return;

        ignorarSiguienteReinicioPorCheckpoint = true;
        pausadaPorMenuPausa = false;

        if (audioSource != null && audioSource.clip != null)
        {
            audioSource.volume = volumen;
            audioSource.mute = EstaSilenciada;

            if (!EstaSilenciada && audioSource.time > 0f && !audioSource.isPlaying)
            {
                audioSource.UnPause();
            }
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

        // Al reiniciar el nivel se limpia la pausa del menú, pero se conserva el estado de mute si está activo
        pausadaPorMenuPausa = false;
        ReconectarBotonesDeEscena();
        AplicarEstadoSilencioAudio(mantenerPosicion: false);
        RefrescarSpriteBoton();
    }

    private void ConfigurarFuenteSonidoBoton()
    {
        if (fuenteSonidoBoton == null)
        {
            GameObject goAudioBoton = GameObject.Find("AudioSource_BotonVolumenVoz");
            if (goAudioBoton == null)
            {
                goAudioBoton = new GameObject("AudioSource_BotonVolumenVoz");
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
                // Se asegura de no resetear la voz si se reconectó antes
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
        volumen = Mathf.Clamp01(volumen);
        volumenSonidoBoton = Mathf.Clamp(volumenSonidoBoton, 0f, 2f);

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        if (audioSource != null)
        {
            audioSource.loop = reproducirEnLoop;
            audioSource.volume = volumen;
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

    // Alterna entre B.Volumen (activa) y C.Volumen (silenciada/pausada) y reproduce el sonido del botón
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

        audioSource.volume = volumen;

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
            if (mantenerPosicion && !pausadaPorMenuPausa && audioSource.clip != null && audioSource.time > 0f && !audioSource.isPlaying)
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

        pausadaPorMenuPausa = false;

        if (clipVozEnOff == null)
        {
            RefrescarSpriteBoton();
            return;
        }

        audioSource.Stop();
        audioSource.time = 0f;
        audioSource.clip = clipVozEnOff;
        audioSource.loop = reproducirEnLoop;
        audioSource.volume = volumen;
        audioSource.mute = EstaSilenciada;

        RefrescarSpriteBoton();
        rutinaDelay = StartCoroutine(RutinaEsperarYReproducir());
    }

    // Se asigna a BotonPausa: frena la voz en el punto exacto donde estaba
    public void BotonPausa()
    {
        pausadaPorMenuPausa = true;

        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Pause();
        }
    }

    // Se asigna a BotonReanudar: retoma la voz solo si no está silenciada por C.Volumen
    public void BotonReanudar()
    {
        pausadaPorMenuPausa = false;

        if (audioSource != null && audioSource.clip != null && !EstaSilenciada)
        {
            audioSource.mute = false;
            audioSource.volume = volumen;
            audioSource.UnPause();
        }
    }

    // Limpia pausa del menú pero conserva el estado silenciado si el usuario activó C.Volumen
    public void ReiniciarEstadoVoz()
    {
        if (ignorarSiguienteReinicioPorCheckpoint)
        {
            ignorarSiguienteReinicioPorCheckpoint = false;
            OnReintentarEnCheckpoint();
            return;
        }

        pausadaPorMenuPausa = false;
        IniciarConDelay();
    }

    public void DetenerVoz()
    {
        pausadaPorMenuPausa = false;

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
            if (!pausadaPorMenuPausa && !EstaSilenciada)
            {
                transcurrido += usarTiempoReal ? Time.unscaledDeltaTime : Time.deltaTime;
            }

            yield return null;
        }

        if (audioSource != null && clipVozEnOff != null)
        {
            audioSource.clip = clipVozEnOff;
            audioSource.loop = reproducirEnLoop;
            audioSource.volume = volumen;
            audioSource.mute = EstaSilenciada;
            audioSource.Play();

            if (pausadaPorMenuPausa || EstaSilenciada)
            {
                audioSource.Pause();
            }
        }

        rutinaDelay = null;
    }
}
