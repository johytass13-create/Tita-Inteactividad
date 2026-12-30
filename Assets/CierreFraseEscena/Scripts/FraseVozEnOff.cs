using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class FraseVozEnOff : MonoBehaviour
{
    [Header("Voz en Off - FraseFinal")]
    [SerializeField] private AudioClip clipFraseFinal;

    [Min(0f)]
    [Tooltip("Segundos de espera antes de reproducir la voz en off")]
    [SerializeField] private float delaySegundos = 1.5f;

    [Range(0f, 1f)]
    [Tooltip("Perilla de volumen para la voz en off")]
    [SerializeField] private float volumen = 1f;

    [SerializeField] private bool reproducirEnLoop = false;
    [SerializeField] private bool usarTiempoReal = true;

    private AudioSource audioSource;
    private Coroutine rutinaDelay;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        ConfigurarAudioSource();
    }

    private void OnEnable()
    {
        ConfigurarAudioSource();
        IniciarConDelay();
    }

    private void OnDisable()
    {
        if (rutinaDelay != null)
        {
            StopCoroutine(rutinaDelay);
            rutinaDelay = null;
        }
    }

    private void OnValidate()
    {
        delaySegundos = Mathf.Max(0f, delaySegundos);
        volumen = Mathf.Clamp01(volumen);

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        if (audioSource != null)
        {
            audioSource.loop = reproducirEnLoop;
            audioSource.volume = volumen;
            audioSource.playOnAwake = false;
        }
    }

    private void ConfigurarAudioSource()
    {
        if (audioSource == null) return;

        audioSource.playOnAwake = false;
        audioSource.loop = reproducirEnLoop;
        audioSource.spatialBlend = 0f;
        audioSource.panStereo = 0f;
        audioSource.volume = volumen;
        audioSource.clip = clipFraseFinal;
    }

    public void IniciarConDelay()
    {
        if (rutinaDelay != null)
        {
            StopCoroutine(rutinaDelay);
            rutinaDelay = null;
        }

        if (audioSource == null || clipFraseFinal == null) return;

        audioSource.Stop();
        audioSource.time = 0f;
        audioSource.clip = clipFraseFinal;
        audioSource.loop = reproducirEnLoop;
        audioSource.volume = volumen;

        rutinaDelay = StartCoroutine(RutinaReproducirTrasDelay());
    }

    public void AjustarVolumen(float nuevoVolumen)
    {
        volumen = Mathf.Clamp01(nuevoVolumen);
        if (audioSource != null)
        {
            audioSource.volume = volumen;
        }
    }

    public void DetenerVoz()
    {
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

    private IEnumerator RutinaReproducirTrasDelay()
    {
        float espera = Mathf.Max(0f, delaySegundos);
        float transcurrido = 0f;

        while (transcurrido < espera)
        {
            transcurrido += usarTiempoReal ? Time.unscaledDeltaTime : Time.deltaTime;
            yield return null;
        }

        if (audioSource != null && clipFraseFinal != null)
        {
            audioSource.clip = clipFraseFinal;
            audioSource.loop = reproducirEnLoop;
            audioSource.volume = volumen;
            audioSource.Play();
        }

        rutinaDelay = null;
    }
}
