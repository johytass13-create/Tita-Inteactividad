using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class Menu : MonoBehaviour
{
    [Header("Referencias de Canvas")]
    [SerializeField] private GameObject canvasMenuPrincipal;
    [SerializeField] private GameObject canvasMenuNiveles;

    [Header("Audio de botones (Pop)")]
    [SerializeField] private AudioSource audioSourceBotones;
    [SerializeField] private AudioClip sonidoPopBoton;

    [Range(0f, 1f)]
    [SerializeField] private float volumenPop = 1f;

    private void Awake()
    {
        if (audioSourceBotones == null)
        {
            audioSourceBotones = GetComponent<AudioSource>();
        }

        if (audioSourceBotones == null)
        {
            audioSourceBotones = gameObject.AddComponent<AudioSource>();
        }

        audioSourceBotones.playOnAwake = false;
        audioSourceBotones.loop = false;
    }

    public void ReproducirSonidoPop()
    {
        if (sonidoPopBoton == null) return;

        if (audioSourceBotones != null)
        {
            audioSourceBotones.PlayOneShot(sonidoPopBoton, volumenPop);
        }
        else
        {
            Vector3 posicionAudio = Camera.main != null ? Camera.main.transform.position : transform.position;
            AudioSource.PlayClipAtPoint(sonidoPopBoton, posicionAudio, volumenPop);
        }
    }

    public void Jugar()
    {
        ReproducirSonidoPop();
        Debug.Log("Botón Jugar pulsado.");
    }

    public void AbrirNiveles()
    {
        ReproducirSonidoPop();

        if (canvasMenuPrincipal != null)
        {
            canvasMenuPrincipal.SetActive(false);
        }

        if (canvasMenuNiveles != null)
        {
            canvasMenuNiveles.SetActive(true);
        }
    }

    public void AbrirOpciones()
    {
        ReproducirSonidoPop();
        Debug.Log("Botón Opciones pulsado.");
    }

    public void Salir()
    {
        ReproducirSonidoPop();
        Time.timeScale = 1f;
        Debug.Log("Saliendo del juego...");

#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}