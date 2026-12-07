using UnityEngine;

public class MenuNiveles : MonoBehaviour
{
    [Header("Referencias de Canvas")]
    [SerializeField] private GameObject canvasMenuPrincipal;
    [SerializeField] private GameObject canvasMenuNiveles;

    [Header("Audio de botones de nivel (Pop)")]
    [SerializeField] private AudioSource audioSourceNiveles;
    [SerializeField] private AudioClip sonidoPopNivel;

    [Range(0f, 1f)]
    [SerializeField] private float volumenPop = 1f;

    private void Awake()
    {
        if (audioSourceNiveles == null)
        {
            audioSourceNiveles = GetComponent<AudioSource>();
        }

        if (audioSourceNiveles == null)
        {
            audioSourceNiveles = gameObject.AddComponent<AudioSource>();
        }

        audioSourceNiveles.playOnAwake = false;
        audioSourceNiveles.loop = false;
    }

    public void ReproducirSonidoPopNivel()
    {
        if (sonidoPopNivel == null) return;

        if (audioSourceNiveles != null)
        {
            audioSourceNiveles.PlayOneShot(sonidoPopNivel, volumenPop);
        }
        else
        {
            Vector3 posicionAudio = Camera.main != null ? Camera.main.transform.position : transform.position;
            AudioSource.PlayClipAtPoint(sonidoPopNivel, posicionAudio, volumenPop);
        }
    }

    public void RegresarAlMenuPrincipal()
    {
        ReproducirSonidoPopNivel();

        if (canvasMenuPrincipal != null)
        {
            canvasMenuPrincipal.SetActive(true);
        }

        if (canvasMenuNiveles != null)
        {
            canvasMenuNiveles.SetActive(false);
        }
    }

    public void SeleccionarNivel1()
    {
        ReproducirSonidoPopNivel();
        Debug.Log("Nivel 1 seleccionado.");
    }

    public void SeleccionarNivel2()
    {
        ReproducirSonidoPopNivel();
        Debug.Log("Nivel 2 seleccionado.");
    }

    public void SeleccionarNivel3()
    {
        ReproducirSonidoPopNivel();
        Debug.Log("Nivel 3 seleccionado.");
    }
}