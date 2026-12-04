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

    [Range(0f, 1f)]
    [SerializeField] private float volumen = 1f;

    [Header("Conexión con barra de progreso roja")]
    [SerializeField] private BarradeProgresoRoja barraRoja;

    private bool playerCerca = false;
    private bool yaRecogido = false;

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