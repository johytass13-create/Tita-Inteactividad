using System.Collections;
using UnityEngine;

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

    private AudioSource audioSource;
    private Coroutine rutinaDelay;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = reproducirEnLoop;
        audioSource.volume = Mathf.Clamp(volumen, 0f, 10f);
        audioSource.clip = clipVozEnOff;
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
            audioSource.volume = Mathf.Clamp(volumen, 0f, 10f);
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

        if (clipVozEnOff == null) return;

        audioSource.Stop();
        audioSource.clip = clipVozEnOff;
        audioSource.loop = reproducirEnLoop;
        audioSource.volume = Mathf.Clamp(volumen, 0f, 10f);

        rutinaDelay = StartCoroutine(RutinaEsperarYReproducir());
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
        }
    }

    private IEnumerator RutinaEsperarYReproducir()
    {
        float espera = Mathf.Clamp(delayInicioSegundos, 0f, 20f);

        if (espera > 0f)
        {
            if (usarTiempoReal)
            {
                yield return new WaitForSecondsRealtime(espera);
            }
            else
            {
                yield return new WaitForSeconds(espera);
            }
        }

        if (audioSource != null && clipVozEnOff != null)
        {
            audioSource.clip = clipVozEnOff;
            audioSource.loop = reproducirEnLoop;
            audioSource.volume = Mathf.Clamp(volumen, 0f, 10f);
            audioSource.Play();
        }

        rutinaDelay = null;
    }
}