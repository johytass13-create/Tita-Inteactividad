using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PausarJuego : MonoBehaviour
{
    [Header("Menú de Pausa")]
    public GameObject menuPausa;
    public bool juegoPausado = false;

    [Header("Configuración de Audio")]
    public AudioClip clipBoton;
    [Range(0f, 5f)]
    public float volumenBoton = 1f;
    private AudioSource audioSource;

    private bool cargandoEscena = false;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 0f;
        audioSource.panStereo = 0f;
    }

    private void Start()
    {
        Time.timeScale = 1f;
        juegoPausado = false;
        cargandoEscena = false;

        if (menuPausa != null)
        {
            menuPausa.SetActive(false);
        }
    }

    private void Update()
    {
        if (cargandoEscena) return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (juegoPausado)
            {
                Continuar();
            }
            else
            {
                Pausar();
            }
        }
    }

    // Botón Continuar: reanuda el nivel desde donde quedó
    public void Continuar()
    {
        if (cargandoEscena) return;

        ReproducirSonido2D(false);

        if (menuPausa != null)
        {
            menuPausa.SetActive(false);
        }

        Time.timeScale = 1f;
        juegoPausado = false;
    }

    // Alias por si ya tenías conectado "Reanudar" en algún botón
    public void Reanudar()
    {
        Continuar();
    }

    public void Pausar()
    {
        if (cargandoEscena) return;

        ReproducirSonido2D(false);

        if (menuPausa != null)
        {
            menuPausa.SetActive(true);
        }

        Time.timeScale = 0f;
        juegoPausado = true;
    }

    // Botón Reiniciar: reinicia el nivel actual desde cero
    public void ReiniciarNivel()
    {
        if (cargandoEscena) return;
        cargandoEscena = true;

        ReproducirSonido2D(true);
        StartCoroutine(EsperarYReiniciar());
    }

    private IEnumerator EsperarYReiniciar()
    {
        yield return new WaitForSecondsRealtime(0.15f);
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Botón Opciones: reproduce el audio igual que los demás, sin abrir ni hacer nada más
    public void Opciones()
    {
        if (cargandoEscena) return;
        ReproducirSonido2D(false);
    }

    // Botón Salir: lleva a la escena MenuInicial
    public void SalirAlMenu()
    {
        if (cargandoEscena) return;
        cargandoEscena = true;

        ReproducirSonido2D(true);
        StartCoroutine(EsperarYCambiarMenu());
    }

    // Alias por si ya tenías conectado "IrMenuPrincipal"
    public void IrMenuPrincipal()
    {
        SalirAlMenu();
    }

    private IEnumerator EsperarYCambiarMenu()
    {
        yield return new WaitForSecondsRealtime(0.15f);
        Time.timeScale = 1f;
        SceneManager.LoadScene("MenuInicial");
    }

    private void ReproducirSonido2D(bool persistirEntreEscenas)
    {
        if (clipBoton == null) return;

        float vol = Mathf.Max(0f, volumenBoton);

        if (persistirEntreEscenas)
        {
            GameObject tempAudio = new GameObject("AudioBotonPausa2D");
            DontDestroyOnLoad(tempAudio);

            AudioSource tempSource = tempAudio.AddComponent<AudioSource>();
            tempSource.playOnAwake = false;
            tempSource.loop = false;
            tempSource.spatialBlend = 0f;
            tempSource.panStereo = 0f;
            tempSource.volume = vol;
            tempSource.clip = clipBoton;
            tempSource.Play();

            Destroy(tempAudio, clipBoton.length + 0.25f);
            return;
        }

        if (audioSource != null)
        {
            audioSource.spatialBlend = 0f;
            audioSource.panStereo = 0f;
            audioSource.PlayOneShot(clipBoton, vol);
        }
    }

    private void OnDestroy()
    {
        if (!cargandoEscena)
        {
            Time.timeScale = 1f;
        }
    }
}