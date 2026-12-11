using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class VozDelayCuriquingue : MonoBehaviour
{
    [Header("Voz en Off Curiquingue")]
    public AudioClip clipVozEnOff;

    [Range(0f, 20f)]
    public float delaySegundos = 2f;

    [Range(0f, 10f)]
    public float volumen = 1f;

    public bool reproducirEnLoop = false;
    public bool usarTiempoReal = true;

    private static VozDelayCuriquingue instanciaActiva;
    private static bool vozYaReproducidaUnaVez = false;

    private AudioSource audioSource;
    private Coroutine rutinaEspera;
    private bool yaDisparado = false;

    private void Awake()
    {
        if (instanciaActiva != null && instanciaActiva != this)
        {
            Destroy(gameObject);
            return;
        }

        instanciaActiva = this;

        if (transform.parent != null)
        {
            transform.SetParent(null);
        }

        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = reproducirEnLoop;
        audioSource.volume = Mathf.Clamp(volumen, 0f, 10f);
        audioSource.spatialBlend = 0f;
        audioSource.mute = false;

        if (!vozYaReproducidaUnaVez)
        {
            audioSource.Stop();
        }
    }

    public void IniciarVozConDelay()
    {
        if (vozYaReproducidaUnaVez || yaDisparado || audioSource == null || clipVozEnOff == null) return;

        yaDisparado = true;
        audioSource.clip = clipVozEnOff;
        audioSource.loop = reproducirEnLoop;
        audioSource.volume = Mathf.Clamp(volumen, 0f, 10f);

        if (rutinaEspera != null)
        {
            StopCoroutine(rutinaEspera);
        }

        rutinaEspera = StartCoroutine(EsperarYReproducir());
    }

    private IEnumerator EsperarYReproducir()
    {
        float tiempoEspera = Mathf.Clamp(delaySegundos, 0f, 20f);

        if (tiempoEspera > 0f)
        {
            if (usarTiempoReal)
            {
                yield return new WaitForSecondsRealtime(tiempoEspera);
            }
            else
            {
                yield return new WaitForSeconds(tiempoEspera);
            }
        }

        if (!vozYaReproducidaUnaVez && audioSource != null && clipVozEnOff != null)
        {
            vozYaReproducidaUnaVez = true;
            audioSource.clip = clipVozEnOff;
            audioSource.loop = reproducirEnLoop;
            audioSource.volume = Mathf.Clamp(volumen, 0f, 10f);
            audioSource.Play();
        }

        rutinaEspera = null;
    }

    public void ReiniciarEstadoParaNuevaPartida()
    {
        // No se reinicia el audio si ya se reprodujo o disparó una vez
        if (vozYaReproducidaUnaVez || yaDisparado) return;

        if (rutinaEspera != null)
        {
            StopCoroutine(rutinaEspera);
            rutinaEspera = null;
        }

        if (audioSource != null)
        {
            audioSource.Stop();
        }
    }
}