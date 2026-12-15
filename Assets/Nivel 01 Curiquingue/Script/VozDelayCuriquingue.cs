using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(AudioSource))]
public class VozDelayCuriquingue : MonoBehaviour
{
    [Header("Voz en Off Curiquingue")]
    public AudioClip clipVozEnOff;

    [Range(0f, 20f)]
    public float delaySegundos = 2f;

    [Range(0f, 10f)]
    public float volumen = 1f;

    [Header("Escena Permitida")]
    public string nombreEscenaPermitida = "Nivel1Curiquingue";

    [Header("Nombres Exactos de Botones en la Escena")]
    public string nombreBotonComenzar = "Comenzar";
    public string nombreBotonReiniciar1 = "Reiniciar";
    public string nombreBotonReiniciar2 = "BtnReiniciar";
    public string nombreBotonPausa = "BtnPause";
    public string nombreBotonContinuar = "Continuar";
    public string nombreBotonApagarVoz = "Button";

    public bool reproducirEnLoop = false;
    public bool usarTiempoReal = true;

    private static VozDelayCuriquingue instanciaActiva;

    private AudioSource audioSource;
    private Coroutine rutinaEspera;
    private bool yaDisparado = false;
    private bool pausadaManualmente = false;
    private bool canceladaDefinitivamente = false;

    private bool EsEscenaPermitida()
    {
        if (string.IsNullOrWhiteSpace(nombreEscenaPermitida)) return true;
        return SceneManager.GetActiveScene().name == nombreEscenaPermitida;
    }

    private void Awake()
    {
        if (instanciaActiva != null && instanciaActiva != this)
        {
            if (instanciaActiva.clipVozEnOff == null && clipVozEnOff != null)
            {
                instanciaActiva.clipVozEnOff = clipVozEnOff;
            }

            instanciaActiva.delaySegundos = delaySegundos;
            instanciaActiva.volumen = volumen;
            instanciaActiva.nombreEscenaPermitida = nombreEscenaPermitida;
            instanciaActiva.nombreBotonApagarVoz = nombreBotonApagarVoz;
            instanciaActiva.reproducirEnLoop = reproducirEnLoop;
            instanciaActiva.usarTiempoReal = usarTiempoReal;
            instanciaActiva.AsegurarAudioSource();
            instanciaActiva.ResetearEstadoCompleto();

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
        ResetearEstadoCompleto();
        ReconectarBotonesDeEscena();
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
        ResetearEstadoCompleto();

        if (!EsEscenaPermitida())
        {
            ApagarVozPorCambioEscena();
            return;
        }

        ReconectarBotonesDeEscena();
    }

    private void ReconectarBotonesDeEscena()
    {
        if (!EsEscenaPermitida()) return;

        Button[] todosLosBotones = FindObjectsByType<Button>(FindObjectsInactive.Include);

        foreach (Button btn in todosLosBotones)
        {
            if (btn == null) continue;

            string nombreObj = btn.gameObject.name;

            if (!string.IsNullOrWhiteSpace(nombreBotonComenzar) && nombreObj == nombreBotonComenzar)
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
        audioSource.mute = false;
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

        audioSource.clip = clipVozEnOff;
        audioSource.loop = reproducirEnLoop;
        audioSource.volume = Mathf.Clamp01(volumen);
        audioSource.time = 0f;

        if (rutinaEspera != null)
        {
            StopCoroutine(rutinaEspera);
            rutinaEspera = null;
        }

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

        if (audioSource.clip != null)
        {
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
            audioSource.Stop();
            audioSource.time = 0f;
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
            audioSource.Stop();
            audioSource.time = 0f;
        }
    }

    public void BtnReiniciar()
    {
        if (!EsEscenaPermitida()) return;

        AsegurarAudioSource();
        ResetearEstadoCompleto();
    }

    public void ReiniciarEstadoParaNuevaPartida()
    {
        if (!EsEscenaPermitida()) return;

        AsegurarAudioSource();
        ResetearEstadoCompleto();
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
            audioSource.Stop();
            audioSource.time = 0f;
            audioSource.loop = reproducirEnLoop;
            audioSource.volume = Mathf.Clamp01(volumen);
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

            if (!pausadaManualmente)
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
            audioSource.time = 0f;
            audioSource.Play();

            if (pausadaManualmente)
            {
                audioSource.Pause();
            }
        }

        rutinaEspera = null;
    }
}