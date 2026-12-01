using UnityEngine;
using UnityEngine.SceneManagement;

public class ControladorMenu : MonoBehaviour
{
    [Header("Audio")]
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

    // Método para reproducir el sonido al hacer clic en cualquier botón
    public void TocarSonidoBoton()
    {
        if (audioSource != null && clipBoton != null)
        {
            audioSource.PlayOneShot(clipBoton);
        }
    }

    // Métodos de ejemplo para cambiar de escena desde el menú
    public void CargarNivel1()
    {
        TocarSonidoBoton();
        SceneManager.LoadScene("Nivel 1");
    }
    public void CargarNivel5()
    {
        TocarSonidoBoton();
        Time.timeScale = 1f;
        SceneManager.LoadScene("Nivel 5");
    }
}