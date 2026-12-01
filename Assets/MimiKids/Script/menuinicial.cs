using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class menuiniciar : MonoBehaviour
{
    [Header("Configuración de Audio")]
    public AudioClip clipBoton;
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    public void Jugar()
    {
        ReproducirSonido();
        StartCoroutine(EsperarYCambiarEscena());
    }

    IEnumerator EsperarYCambiarEscena()
    {
        yield return new WaitForSecondsRealtime(0.15f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    // NUEVO: Método genérico para que cualquier botón (Opciones, Niveles, etc.) reproduzca el sonido
    public void BotonSonido()
    {
        ReproducirSonido();
    }

    public void Salir()
    {
        ReproducirSonido();
        StartCoroutine(EsperarYSalir());
    }

    IEnumerator EsperarYSalir()
    {
        yield return new WaitForSecondsRealtime(0.15f);
        Debug.Log("Salir...");
        Application.Quit();
    }

    void ReproducirSonido()
    {
        if (audioSource != null && clipBoton != null)
        {
            audioSource.PlayOneShot(clipBoton);
        }
    }
}