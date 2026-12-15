using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class Menu : MonoBehaviour
{
    [Header("Referencias de Canvas")]
    [SerializeField] private GameObject canvasMenuPrincipal;
    [SerializeField] private GameObject canvasMenuNiveles;

    [Header("Botón Créditos")]
    // Nombre exacto del objeto BotonCréditos en la escena para reconexión automática
    [SerializeField] private string nombreBotonCreditos = "BotonCréditos";
    // Nombre exacto de la escena a abrir al pulsar BotonCréditos
    [SerializeField] private string nombreEscenaCreditos = "Creditos";

    [Header("Audio de botones (Pop)")]
    [SerializeField] private AudioSource audioSourceBotones;
    [SerializeField] private AudioClip sonidoPopBoton;

    [Range(0f, 1f)]
    [SerializeField] private float volumenPop = 1f;

    private bool cargandoCreditos = false;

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

        ReconectarBotonCreditos();
    }

    // Conecta automáticamente el objeto llamado BotonCréditos por si se recarga la escena
    private void ReconectarBotonCreditos()
    {
        if (string.IsNullOrWhiteSpace(nombreBotonCreditos)) return;

        Button[] botones = FindObjectsByType<Button>(FindObjectsInactive.Include);
        foreach (Button btn in botones)
        {
            if (btn != null && btn.gameObject.name == nombreBotonCreditos)
            {
                btn.onClick.RemoveListener(AbrirCreditos);
                btn.onClick.AddListener(AbrirCreditos);
            }
        }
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

    // Reemplaza la función de opciones para abrir la escena Creditos desde BotonCréditos
    public void AbrirCreditos()
    {
        if (cargandoCreditos) return;
        cargandoCreditos = true;

        ReproducirSonidoPop();
        Time.timeScale = 1f;

        if (sonidoPopBoton != null)
        {
            StartCoroutine(EsperarYCaragarCreditos(sonidoPopBoton.length));
        }
        else
        {
            SceneManager.LoadScene(nombreEscenaCreditos);
        }
    }

    private IEnumerator EsperarYCaragarCreditos(float duracionClip)
    {
        float espera = Mathf.Clamp(duracionClip, 0.05f, 1.5f);
        yield return new WaitForSecondsRealtime(espera);
        SceneManager.LoadScene(nombreEscenaCreditos);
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