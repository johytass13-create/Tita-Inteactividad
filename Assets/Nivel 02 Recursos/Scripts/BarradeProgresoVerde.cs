using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BarradeProgresoVerde : MonoBehaviour
{
    [Header("Referencia UI de la barra verde")]
    [SerializeField] private Image imagenBarraVerde;

    [Header("Sprites en orden: 0, 1, 2, 3, 4, 5")]
    [SerializeField] private Sprite[] spritesBarraVerde = new Sprite[6];

    [Header("Meta de objetos buenos")]
    [SerializeField] private int metaObjetosBuenos = 5;

    [Header("Banner de victoria (dentro de CanvasBanners)")]
    [SerializeField] private GameObject bannerVictoria;

    [Header("Siguiente escena al pulsar BotonContinuar")]
    [SerializeField] private string nombreEscenaSiguiente = "Cuestionario4";

    [Header("Audio de victoria con retraso configurable")]
    [SerializeField] private AudioClip audioVictoria;

    [Min(0f)]
    [SerializeField] private float delayAudioVictoria = 2f;

    [Range(0f, 1f)]
    [SerializeField] private float volumenAudioVictoria = 1f;

    private int objetosBuenosRecogidos = 0;
    private bool victoriaMostrada = false;
    private Coroutine rutinaAudioVictoria;

    private void Awake()
    {
        if (imagenBarraVerde == null)
        {
            imagenBarraVerde = GetComponent<Image>();
        }
    }

    private void Start()
    {
        objetosBuenosRecogidos = 0;
        victoriaMostrada = false;

        if (bannerVictoria != null)
        {
            bannerVictoria.SetActive(false);
        }

        ActualizarVisualBarra();
    }

    private void OnDisable()
    {
        if (rutinaAudioVictoria != null)
        {
            StopCoroutine(rutinaAudioVictoria);
            rutinaAudioVictoria = null;
        }
    }

    private void ReproducirAudio2DCentrado(AudioClip clip, float volumen)
    {
        if (clip == null) return;

        GameObject tempAudioObj = new GameObject("AudioVictoria2D");
        AudioSource tempSource = tempAudioObj.AddComponent<AudioSource>();
        tempSource.playOnAwake = false;
        tempSource.loop = false;
        tempSource.spatialBlend = 0f; // 2D puro, centrado en ambos oídos
        tempSource.panStereo = 0f;    // Sin paneo lateral izquierdo/derecho
        tempSource.volume = Mathf.Clamp01(volumen);
        tempSource.clip = clip;
        tempSource.Play();

        Destroy(tempAudioObj, clip.length + 0.25f);
    }

    public void RegistrarObjetoBuenoRecogido()
    {
        if (objetosBuenosRecogidos >= metaObjetosBuenos) return;

        objetosBuenosRecogidos++;
        ActualizarVisualBarra();

        Debug.Log($"Barra verde actualizada: {objetosBuenosRecogidos}/{metaObjetosBuenos}");

        if (objetosBuenosRecogidos >= metaObjetosBuenos && !victoriaMostrada)
        {
            MostrarBannerVictoria();
        }
    }

    public void ContinuarACuestionario4()
    {
        if (rutinaAudioVictoria != null)
        {
            StopCoroutine(rutinaAudioVictoria);
            rutinaAudioVictoria = null;
        }

        Time.timeScale = 1f;

        string escenaDestino = string.IsNullOrWhiteSpace(nombreEscenaSiguiente)
            ? "Cuestionario4"
            : nombreEscenaSiguiente;

        SceneManager.LoadScene(escenaDestino);
    }

    private void MostrarBannerVictoria()
    {
        victoriaMostrada = true;

        if (bannerVictoria != null)
        {
            bannerVictoria.SetActive(true);
            Debug.Log("¡5 de 5 objetos buenos recogidos! Mostrando BannerVictoria.");
        }
        else
        {
            Debug.LogWarning("No se asignó BannerVictoria en BarradeProgresoVerde.");
        }

        if (audioVictoria != null)
        {
            if (rutinaAudioVictoria != null)
            {
                StopCoroutine(rutinaAudioVictoria);
            }
            rutinaAudioVictoria = StartCoroutine(ReproducirAudioVictoriaConDelay());
        }
        else
        {
            Debug.LogWarning("No se asignó AudioVictoria en BarradeProgresoVerde.");
        }
    }

    private IEnumerator ReproducirAudioVictoriaConDelay()
    {
        if (delayAudioVictoria > 0f)
        {
            yield return new WaitForSeconds(delayAudioVictoria);
        }

        ReproducirAudio2DCentrado(audioVictoria, volumenAudioVictoria);
        rutinaAudioVictoria = null;
    }

    private void ActualizarVisualBarra()
    {
        if (imagenBarraVerde == null || spritesBarraVerde == null || spritesBarraVerde.Length == 0)
            return;

        int indice = Mathf.Clamp(objetosBuenosRecogidos, 0, spritesBarraVerde.Length - 1);
        if (spritesBarraVerde[indice] != null)
        {
            imagenBarraVerde.sprite = spritesBarraVerde[indice];
        }
    }
}