using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuCuestionarios : MonoBehaviour
{
    [Header("Escena de Destino")]
    // Nombre exacto de la escena del menú principal
    public string nombreEscenaInicio = "Menuinicial";

    [Header("Botones Volver a Inicio (UI, UI 2, UI 3)")]
    // Nombre exacto de los botones copiados dentro de cada Canvas
    public string nombreBotonInicio = "Inicio";

    // Referencias opcionales si quieres arrastrar los 3 botones desde el Inspector
    public Button[] botonesInicio;

    [Header("Audio al Pulsar Inicio")]
    // Arrastra aquí tu AudioSource (si queda vacío, se busca o crea automáticamente)
    public AudioSource audioSourceInicio;
    // Clip de sonido que sonará al aplastar cualquiera de los botones Inicio
    public AudioClip sonidoInicio;

    [Range(0f, 5f)]
    public float volumenInicio = 1f;

    private bool cargandoEscena = false;

    private void Awake()
    {
        AsegurarAudioSource();
        ReconectarBotonesInicio();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnEscenaCargada;
        AsegurarAudioSource();
        ReconectarBotonesInicio();
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnEscenaCargada;
    }

    private void OnEscenaCargada(Scene escena, LoadSceneMode modo)
    {
        cargandoEscena = false;
        AsegurarAudioSource();
        ReconectarBotonesInicio();
    }

    private void AsegurarAudioSource()
    {
        if (audioSourceInicio == null)
        {
            audioSourceInicio = GetComponent<AudioSource>();
        }

        if (audioSourceInicio == null && sonidoInicio != null)
        {
            audioSourceInicio = gameObject.AddComponent<AudioSource>();
        }

        if (audioSourceInicio != null)
        {
            audioSourceInicio.playOnAwake = false;
            audioSourceInicio.loop = false;
        }
    }

    private void ReconectarBotonesInicio()
    {
        List<Button> objetivos = new List<Button>();

        // Incluye los asignados manualmente en el Inspector si existen
        if (botonesInicio != null)
        {
            foreach (Button btn in botonesInicio)
            {
                if (btn != null && !objetivos.Contains(btn))
                {
                    objetivos.Add(btn);
                }
            }
        }

        // Busca todos los botones con el nombre indicado (incluyendo los de UI 2 y UI 3 inactivos)
        if (!string.IsNullOrWhiteSpace(nombreBotonInicio))
        {
            Button[] encontrados = FindObjectsByType<Button>(FindObjectsInactive.Include);
            foreach (Button btn in encontrados)
            {
                if (btn != null && btn.gameObject.name == nombreBotonInicio && !objetivos.Contains(btn))
                {
                    objetivos.Add(btn);
                }
            }
        }

        foreach (Button btn in objetivos)
        {
            btn.onClick.RemoveListener(IrAInicio);
            btn.onClick.AddListener(IrAInicio);
        }
    }

    // Método asignable al On Click () de cada botón Inicio
    public void IrAInicio()
    {
        if (cargandoEscena) return;
        cargandoEscena = true;

        Time.timeScale = 1f;
        AsegurarAudioSource();

        if (sonidoInicio != null)
        {
            float vol = Mathf.Max(0f, volumenInicio);

            if (audioSourceInicio != null)
            {
                audioSourceInicio.PlayOneShot(sonidoInicio, vol);
            }
            else
            {
                Vector3 pos = Camera.main != null ? Camera.main.transform.position : transform.position;
                AudioSource.PlayClipAtPoint(sonidoInicio, pos, Mathf.Clamp01(vol));
            }

            StartCoroutine(EsperarSonidoYCargarInicio(sonidoInicio.length));
        }
        else
        {
            SceneManager.LoadScene(nombreEscenaInicio);
        }
    }

    private IEnumerator EsperarSonidoYCargarInicio(float duracionClip)
    {
        float espera = Mathf.Clamp(duracionClip, 0.05f, 2f);
        yield return new WaitForSecondsRealtime(espera);
        SceneManager.LoadScene(nombreEscenaInicio);
    }
}