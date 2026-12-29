using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CambioACreditos : MonoBehaviour
{
    [Header("Escena de Destino")]
    [SerializeField] private string nombreEscenaCreditos = "Creditos";

    [Header("Música de Fondo (Escena Actual)")]
    [SerializeField] private AudioSource audioSourceMusica;
    [SerializeField] private AudioClip musicaFondo;
    [SerializeField] private bool playOnAwakeMusica = true;
    [SerializeField] private bool loopMusica = true;
    [Range(0f, 1f)]
    [SerializeField] private float volumenMusica = 0.6f;
    [SerializeField] private bool detenerMusicaAlCambiar = true;

    [Header("Audio Opcional al Pulsar")]
    [SerializeField] private AudioClip sonidoBotonSiguienteFinal;
    [Range(0f, 1f)]
    [SerializeField] private float volumenSonido = 1f;
    [SerializeField] private float delayAntesDeCambiar = 0f;

    private bool cambiandoEscena = false;

    private void Awake()
    {
        ConfigurarMusicaFondo();
    }

    private void Start()
    {
        if (playOnAwakeMusica)
        {
            ReproducirMusicaFondo();
        }
    }

    private void OnValidate()
    {
        volumenMusica = Mathf.Clamp01(volumenMusica);
        volumenSonido = Mathf.Clamp01(volumenSonido);
        delayAntesDeCambiar = Mathf.Max(0f, delayAntesDeCambiar);

        if (audioSourceMusica != null)
        {
            audioSourceMusica.loop = loopMusica;
            audioSourceMusica.playOnAwake = playOnAwakeMusica;
            audioSourceMusica.volume = volumenMusica;
        }
    }

    private void ConfigurarMusicaFondo()
    {
        if (audioSourceMusica == null)
        {
            audioSourceMusica = GetComponent<AudioSource>();
            if (audioSourceMusica == null && musicaFondo != null)
            {
                audioSourceMusica = gameObject.AddComponent<AudioSource>();
            }
        }

        if (audioSourceMusica == null) return;

        audioSourceMusica.clip = musicaFondo;
        audioSourceMusica.playOnAwake = playOnAwakeMusica;
        audioSourceMusica.loop = loopMusica;
        audioSourceMusica.spatialBlend = 0f;
        audioSourceMusica.panStereo = 0f;
        audioSourceMusica.volume = volumenMusica;
    }

    public void ReproducirMusicaFondo()
    {
        ConfigurarMusicaFondo();
        if (audioSourceMusica == null || musicaFondo == null) return;

        audioSourceMusica.clip = musicaFondo;
        audioSourceMusica.loop = loopMusica;
        audioSourceMusica.volume = volumenMusica;

        if (!audioSourceMusica.isPlaying)
        {
            audioSourceMusica.Play();
        }
    }

    public void IrACreditos()
    {
        if (cambiandoEscena) return;
        cambiandoEscena = true;

        Time.timeScale = 1f;

        if (detenerMusicaAlCambiar && audioSourceMusica != null)
        {
            audioSourceMusica.Stop();
        }

        if (sonidoBotonSiguienteFinal != null)
        {
            ReproducirSonido2D(sonidoBotonSiguienteFinal, volumenSonido);
        }

        float espera = Mathf.Max(0f, delayAntesDeCambiar);
        if (espera > 0f)
        {
            StartCoroutine(CargarEscenaConDelay(espera));
        }
        else
        {
            CargarEscenaAhora();
        }
    }

    private IEnumerator CargarEscenaConDelay(float espera)
    {
        yield return new WaitForSecondsRealtime(espera);
        CargarEscenaAhora();
    }

    private void CargarEscenaAhora()
    {
        if (string.IsNullOrWhiteSpace(nombreEscenaCreditos))
        {
            cambiandoEscena = false;
            Debug.LogWarning("CambioACreditos: nombreEscenaCreditos está vacío.");
            return;
        }

        SceneManager.LoadScene(nombreEscenaCreditos);
    }

    private static void ReproducirSonido2D(AudioClip clip, float volumen)
    {
        GameObject tempAudio = new GameObject("AudioCambioACreditos");
        DontDestroyOnLoad(tempAudio);

        AudioSource src = tempAudio.AddComponent<AudioSource>();
        src.playOnAwake = false;
        src.loop = false;
        src.spatialBlend = 0f;
        src.panStereo = 0f;
        src.ignoreListenerPause = true;
        src.volume = Mathf.Clamp01(volumen);
        src.clip = clip;
        src.Play();

        Destroy(tempAudio, clip.length + 0.25f);
    }
}
