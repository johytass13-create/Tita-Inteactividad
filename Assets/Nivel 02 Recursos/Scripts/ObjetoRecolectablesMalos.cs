using UnityEngine;
using UnityEngine.InputSystem;

public class ObjetosRecolectablesMalos : MonoBehaviour
{
    [Header("Audios por objeto malo (al recoger con R)")]
    [SerializeField] private AudioClip audioCondongos;
    [SerializeField] private AudioClip audioPrendedores;
    [SerializeField] private AudioClip audioSoldeoro;
    [SerializeField] private AudioClip audioMonedas;
    [SerializeField] private AudioClip audioRetablas;

    [Header("Volumen individual por objeto malo")]
    [Range(0f, 1f)]
    [SerializeField] private float volumenCondongos = 1f;

    [Range(0f, 1f)]
    [SerializeField] private float volumenPrendedores = 1f;

    [Range(0f, 1f)]
    [SerializeField] private float volumenSoldeoro = 1f;

    [Range(0f, 1f)]
    [SerializeField] private float volumenMonedas = 1f;

    [Range(0f, 1f)]
    [SerializeField] private float volumenRetablas = 1f;

    [Header("Conexión con barra de progreso roja")]
    [SerializeField] private BarradeProgresoRoja barraRoja;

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

    private bool EsObjetoMaloValido()
    {
        return gameObject.name == "Condongos" ||
               gameObject.name == "Prendedores" ||
               gameObject.name == "Soldeoro" ||
               gameObject.name == "Monedas" ||
               gameObject.name == "Retablas";
    }

    private AudioClip ObtenerAudioPorNombre()
    {
        switch (gameObject.name)
        {
            case "Condongos":
                return audioCondongos;
            case "Prendedores":
                return audioPrendedores;
            case "Soldeoro":
                return audioSoldeoro;
            case "Monedas":
                return audioMonedas;
            case "Retablas":
                return audioRetablas;
            default:
                return null;
        }
    }

    private float ObtenerVolumenPorNombre()
    {
        switch (gameObject.name)
        {
            case "Condongos":
                return volumenCondongos;
            case "Prendedores":
                return volumenPrendedores;
            case "Soldeoro":
                return volumenSoldeoro;
            case "Monedas":
                return volumenMonedas;
            case "Retablas":
                return volumenRetablas;
            default:
                return 1f;
        }
    }

    private void ReproducirAudioObjeto()
    {
        AudioClip clip = ObtenerAudioPorNombre();
        if (clip == null) return;

        float volumenActual = ObtenerVolumenPorNombre();

        // Reproducimos en un objeto temporal 2D para que suene centrado en ambos oídos
        // y no se corte cuando el objeto malo se desactive con SetActive(false).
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
        if (yaRecogido || !playerCerca || !EsObjetoMaloValido()) return;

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

            if (barraRoja != null)
            {
                barraRoja.RegistrarObjetoMaloRecogido();
            }

            Debug.Log("Objeto malo recogido con R: " + gameObject.name);
            gameObject.SetActive(false);
        }
    }
}
