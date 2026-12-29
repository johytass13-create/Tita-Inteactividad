using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BarradeProgresoRoja : MonoBehaviour
{
    [Header("Referencia UI de la barra roja")]
    [SerializeField] private Image imagenBarraRoja;

    [Header("Sprites en orden: 0, 1, 2, 3")]
    [SerializeField] private Sprite[] spritesBarraRoja = new Sprite[4];

    [Header("Límite de objetos malos (derrota)")]
    [SerializeField] private int limiteObjetosMalos = 3;

    [Header("Banner de derrota (Repetir)")]
    [SerializeField] private GameObject bannerRepetir;

    [Header("Reinicio de nivel")]
    [SerializeField] private string nombreEscenaNivel = "Nivel2Carbunclo";

    [Header("Audio de BotonRepetir")]
    [SerializeField] private AudioClip audioBotonRepetir;

    [Range(0f, 1f)]
    [SerializeField] private float volumenAudioBotonRepetir = 1f;

    [Header("Audio de derrota con retraso configurable")]
    [SerializeField] private AudioClip audioDerrota;

    [Min(0f)]
    [SerializeField] private float delayAudioDerrota = 2f;

    [Range(0f, 1f)]
    [SerializeField] private float volumenAudioDerrota = 1f;

    private int objetosMalosRecogidos = 0;
    private bool derrotaMostrada = false;
    private Coroutine rutinaAudioDerrota;

    private void Awake()
    {
        if (imagenBarraRoja == null)
        {
            imagenBarraRoja = GetComponent<Image>();
        }
    }

    private void Start()
    {
        objetosMalosRecogidos = 0;
        derrotaMostrada = false;

        if (bannerRepetir != null)
        {
            bannerRepetir.SetActive(false);
        }

        ActualizarVisualBarra();
    }

    private void OnDisable()
    {
        if (rutinaAudioDerrota != null)
        {
            StopCoroutine(rutinaAudioDerrota);
            rutinaAudioDerrota = null;
        }
    }

    private void ReproducirAudio2DCentrado(AudioClip clip, float volumen, bool persistirEntreEscenas = false)
    {
        if (clip == null) return;

        GameObject tempAudioObj = new GameObject("AudioDerrotaRepetir2D");
        if (persistirEntreEscenas)
        {
            DontDestroyOnLoad(tempAudioObj);
        }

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

    public void RegistrarObjetoMaloRecogido()
    {
        if (objetosMalosRecogidos >= limiteObjetosMalos) return;

        objetosMalosRecogidos++;
        ActualizarVisualBarra();

        Debug.Log($"Barra roja actualizada: {objetosMalosRecogidos}/{limiteObjetosMalos}");

        if (objetosMalosRecogidos >= limiteObjetosMalos && !derrotaMostrada)
        {
            MostrarBannerRepetir();
        }
    }

    public void RepetirNivel()
    {
        if (rutinaAudioDerrota != null)
        {
            StopCoroutine(rutinaAudioDerrota);
            rutinaAudioDerrota = null;
        }

        // Resetea por completo el progreso y la última posición de checkpoints antes de recargar
        if (GestorCheckpointsNivel2.Instancia != null)
        {
            GestorCheckpointsNivel2.Instancia.ReiniciarProgresoEscena();
        }

        string escenaACargar = string.IsNullOrWhiteSpace(nombreEscenaNivel)
            ? SceneManager.GetActiveScene().name
            : nombreEscenaNivel;

        // Limpieza defensiva de PlayerPrefs para garantizar inicio desde cero en la escena
        PlayerPrefs.DeleteKey($"CP_Lista_{escenaACargar}");
        PlayerPrefs.DeleteKey($"CP_PosX_{escenaACargar}");
        PlayerPrefs.DeleteKey($"CP_PosY_{escenaACargar}");
        PlayerPrefs.DeleteKey($"CP_TienePos_{escenaACargar}");
        PlayerPrefs.Save();

        ReproducirAudio2DCentrado(audioBotonRepetir, volumenAudioBotonRepetir, persistirEntreEscenas: true);

        Time.timeScale = 1f;

        SceneManager.LoadScene(escenaACargar);
    }

    private void MostrarBannerRepetir()
    {
        derrotaMostrada = true;

        if (bannerRepetir != null)
        {
            bannerRepetir.SetActive(true);
            Debug.Log("¡3 objetos malos recogidos! Mostrando BannerRepetir.");
        }
        else
        {
            Debug.LogWarning("No se asignó BannerRepetir en BarradeProgresoRoja.");
        }

        if (audioDerrota != null)
        {
            if (rutinaAudioDerrota != null)
            {
                StopCoroutine(rutinaAudioDerrota);
            }
            rutinaAudioDerrota = StartCoroutine(ReproducirAudioDerrotaConDelay());
        }
        else
        {
            Debug.LogWarning("No se asignó AudioDerrota en BarradeProgresoRoja.");
        }
    }

    private IEnumerator ReproducirAudioDerrotaConDelay()
    {
        if (delayAudioDerrota > 0f)
        {
            yield return new WaitForSeconds(delayAudioDerrota);
        }

        ReproducirAudio2DCentrado(audioDerrota, volumenAudioDerrota, persistirEntreEscenas: false);
        rutinaAudioDerrota = null;
    }

    private void ActualizarVisualBarra()
    {
        if (imagenBarraRoja == null || spritesBarraRoja == null || spritesBarraRoja.Length == 0)
            return;

        int indice = Mathf.Clamp(objetosMalosRecogidos, 0, spritesBarraRoja.Length - 1);
        if (spritesBarraRoja[indice] != null)
        {
            imagenBarraRoja.sprite = spritesBarraRoja[indice];
        }
    }
}
