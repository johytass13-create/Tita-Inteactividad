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

    [Range(0f, 1f)]
    [SerializeField] private float volumen = 1f;

    [Header("Conexión con barra de progreso verde")]
    [SerializeField] private BarradeProgresoVerde barraVerde;

    private bool playerCerca = false;
    private bool yaRecogido = false;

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

    private void ReproducirAudioObjeto()
    {
        AudioClip clip = ObtenerAudioPorNombre();
        if (clip == null) return;

        Vector3 posicionAudio = Camera.main != null ? Camera.main.transform.position : transform.position;
        AudioSource.PlayClipAtPoint(clip, posicionAudio, volumen);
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