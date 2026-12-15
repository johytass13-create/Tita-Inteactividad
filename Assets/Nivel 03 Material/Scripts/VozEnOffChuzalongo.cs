using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(AudioSource))]
public class VozDelayChuzalongo : MonoBehaviour
{
    [Header("Voz en Off del Nivel")]
    [Tooltip("Arrastra aquí el clip de audio de la voz en off de Chuzalongo")]
    public AudioClip clipVozEnOff;

    [Tooltip("Tiempo de espera en segundos (de 0 a 20) antes de que empiece a reproducirse el audio")]
    [Range(0f, 20f)]
    public float delayInicioSegundos = 2f;

    [Tooltip("Volumen de la voz en off (de 0 a 10)")]
    [Range(0f, 10f)]
    public float volumen = 1f;

    [Tooltip("Actívalo si quieres que la voz en off se repita en bucle durante el nivel; déjalo desactivado si solo debe sonar una vez")]
    public bool reproducirEnLoop = false;

    [Tooltip("Si está activo, usa tiempo real (ignora Time.timeScale = 0 en pausas)")]
    public bool usarTiempoReal = false;

    [Header("Botones de Control en Escena")]
    [Tooltip("Nombre exacto del botón de pausa")]
    public string nombreBotonPausa = "BotonPausa";

    [Tooltip("Nombre exacto del botón de reanudar")]
    public string nombreBotonReanudar = "BotonReanudar";

    [Tooltip("Nombre exacto del primer botón de reinicio")]
    public string nombreBotonReiniciar = "BotonReiniciar";

    [Tooltip("Nombre exacto del segundo botón de reinicio")]
    public string nombreBotonReintentar = "BotonReintentar";

    private AudioSource audioSource;
    private Coroutine rutinaDelay;
    private bool pausadaPorBoton = false;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = reproducirEnLoop;
        audioSource.volume = Mathf.Clamp01(volumen);
        audioSource.clip = clipVozEnOff;

        SceneManager.sceneLoaded -= OnEscenaCargada;
        SceneManager.sceneLoaded += OnEscenaCargada;
        ReconectarBotonesDeEscena();
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnEscenaCargada;
    }

    private void OnEscenaCargada(Scene escena, LoadSceneMode modo)
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        pausadaPorBoton = false;
        ReconectarBotonesDeEscena();
    }

    private void ReconectarBotonesDeEscena()
    {
        Button[] botones = FindObjectsByType<Button>(FindObjectsInactive.Include);

        foreach (Button btn in botones)
        {
            if (btn == null) continue;

            string nombreObj = btn.gameObject.name;

            if (!string.IsNullOrWhiteSpace(nombreBotonPausa) && nombreObj == nombreBotonPausa)
            {
                btn.onClick.RemoveListener(BotonPausa);
                btn.onClick.AddListener(BotonPausa);
            }
            else if (!string.IsNullOrWhiteSpace(nombreBotonReanudar) && nombreObj == nombreBotonReanudar)
            {
                btn.onClick.RemoveListener(BotonReanudar);
                btn.onClick.AddListener(BotonReanudar);
            }
            else if ((!string.IsNullOrWhiteSpace(nombreBotonReiniciar) && nombreObj == nombreBotonReiniciar) ||
                     (!string.IsNullOrWhiteSpace(nombreBotonReintentar) && nombreObj == nombreBotonReintentar))
            {
                btn.onClick.RemoveListener(ReiniciarEstadoVoz);
                btn.onClick.AddListener(ReiniciarEstadoVoz);
            }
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
    }

    public void IniciarConDelay()
    {
        if (rutinaDelay != null)
        {
            StopCoroutine(rutinaDelay);
            rutinaDelay = null;
        }

        pausadaPorBoton = false;

        if (clipVozEnOff == null) return;

        audioSource.Stop();
        audioSource.time = 0f;
        audioSource.clip = clipVozEnOff;
        audioSource.loop = reproducirEnLoop;
        audioSource.volume = Mathf.Clamp01(volumen);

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

    // Se asigna a BotonReanudar: continúa el audio desde donde se pausó
    public void BotonReanudar()
    {
        pausadaPorBoton = false;

        if (audioSource != null && audioSource.clip != null)
        {
            audioSource.volume = Mathf.Clamp01(volumen);
            audioSource.UnPause();
        }
    }

    // Limpia pausa y reinicia el ciclo al pulsar BotonReiniciar o BotonReintentar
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
            if (!pausadaPorBoton)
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
            audioSource.Play();

            if (pausadaPorBoton)
            {
                audioSource.Pause();
            }
        }

        rutinaDelay = null;
    }
}