using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PausarJuego : MonoBehaviour
{
    public GameObject menuPausa;
    public bool juegoPausado = false;

    [Header("Configuración de Audio")]
    public AudioClip clipBoton;
    private AudioSource audioSource;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (juegoPausado)
            {
                Reanudar();
            }
            else
            {
                Pausar();
            }
        }
    }

    public void Reanudar()
    {
        ReproducirSonido();
        menuPausa.SetActive(false);
        Time.timeScale = 1f;
        juegoPausado = false;
    }

    public void Pausar()
    {
        ReproducirSonido();
        menuPausa.SetActive(true);
        Time.timeScale = 0f;
        juegoPausado = true;
    }

    // Método para el botón de Reiniciar dentro del menú de pausa
    public void ReiniciarNivel()
    {
        ReproducirSonido();
        StartCoroutine(EsperarYReiniciar());
    }

    IEnumerator EsperarYReiniciar()
    {
        yield return new WaitForSecondsRealtime(0.15f);
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Método para el botón de Ir al Menú Principal dentro de la pausa
    public void IrMenuPrincipal()
    {
        ReproducirSonido();
        StartCoroutine(EsperarYCambiarMenu());
    }

    IEnumerator EsperarYCambiarMenu()
    {
        yield return new WaitForSecondsRealtime(0.15f);
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menuinicial"); // Reemplaza por el nombre exacto de tu escena de menú
    }

    void ReproducirSonido()
    {
        if (audioSource != null && clipBoton != null)
        {
            audioSource.PlayOneShot(clipBoton);
        }
    }
}