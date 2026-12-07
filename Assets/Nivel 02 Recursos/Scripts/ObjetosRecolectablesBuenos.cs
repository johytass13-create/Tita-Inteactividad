using UnityEngine;
using UnityEngine.InputSystem;

public class ObjetosRecolectablesBuenos : MonoBehaviour
{
    [Header("Audios por objeto bueno (al recoger con R)")]
    [SerializeField] private AudioClip audioChicha;
    [SerializeField] private AudioClip audioHiebras;
    [SerializeField] private AudioClip audioLibro;
    [SerializeField] private AudioClip audioMapa;
    [SerializeField] private AudioClip audioRondador;

    [Header("Volumen individual por objeto bueno")]
    [Range(0f, 1f)]
    [SerializeField] private float volumenChicha = 1f;

    [Range(0f, 1f)]
    [SerializeField] private float volumenHiebras = 1f;

    [Range(0f, 1f)]
    [SerializeField] private float volumenLibro = 1f;

    [Range(0f, 1f)]
    [SerializeField] private float volumenMapa = 1f;

    [Range(0f, 1f)]
    [SerializeField] private float volumenRondador = 1f;

    [Header("Conexión con barra de progreso verde")]
    [SerializeField] private BarradeProgresoVerde barraVerde;

    private AudioSource audioSource2D;
    private bool playerCerca = false;
    private bool yaRecogido = false;

    private void Awake()
    {
        audioSource2D = GetComponent<AudioSource>();
        if (audioSource2D == null)
        {
            audioSource2D = gameObject.AddComponent<AudioSource>();
        }

        audioSource2D.playOnAwake = false;
        audioSource2D.loop = false;
        audioSource2D.spatialBlend = 0f; // 0 = 2D puro, centrado en ambos oídos
        audioSource2D.panStereo = 0f;    // Sin paneo lateral izquierdo/derecho
    }

    private bool EsObjetoBuenoValido()
    {
        return gameObject.name == "Chicha" ||
               gameObject.name == "Hiebras" ||
               gameObject.name == "Libro" ||
               gameObject.name == "Mapa" ||
               gameObject.name == "Rondador";
    }

    private AudioClip ObtenerAudioPorNombre()
    {
        switch (gameObject.name)
        {
            case "Chicha":
                return audioChicha;
            case "Hiebras":
                return audioHiebras;
            case "Libro":
                return audioLibro;
            case "Mapa":
                return audioMapa;
            case "Rondador":
                return audioRondador;
            default:
                return null;
        }
    }

    private float ObtenerVolumenPorNombre()
    {
        switch (gameObject.name)
        {
            case "Chicha":
                return volumenChicha;
            case "Hiebras":
                return volumenHiebras;
            case "Libro":
                return volumenLibro;
            case "Mapa":
                return volumenMapa;
            case "Rondador":
                return volumenRondador;
            default:
                return 1f;
        }
    }

    private void ReproducirAudioObjeto()
    {
        AudioClip clip = ObtenerAudioPorNombre();
        if (clip == null) return;

        float volumenActual = ObtenerVolumenPorNombre();

        // Si el objeto se va a desactivar justo después con SetActive(false),
        // reproducimos en un objeto temporal 2D para que no se corte el audio.
        GameObject tempAudioObj = new GameObject("Audio2D_" + gameObject.name);
        AudioSource tempSource = tempAudioObj.AddComponent<AudioSource>();
        tempSource.playOnAwake = false;
        tempSource.loop = false;
        tempSource.spatialBlend = 0f;
        tempSource.panStereo = 0f;
        tempSource.volume = volumenActual;
        tempSource.clip = clip;
        tempSource.Play();

        Destroy(tempAudioObj, clip.length + 0.25f);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerCerca = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerCerca = false;
        }
    }

    private void Update()
    {
        if (yaRecogido || !playerCerca || !EsObjetoBuenoValido()) return;

        bool presionoR = false;

        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            presionoR = true;
        }
        else if (Input.GetKeyDown(KeyCode.R))
        {
            presionoR = true;
        }

        if (presionoR)
        {
            yaRecogido = true;
            ReproducirAudioObjeto();

            if (barraVerde != null)
            {
                barraVerde.RegistrarObjetoBuenoRecogido();
            }

            Debug.Log("Objeto bueno recogido con R: " + gameObject.name);
            gameObject.SetActive(false);
        }
    }
}