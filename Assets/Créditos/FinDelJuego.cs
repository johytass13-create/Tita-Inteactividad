using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FinDelJuego : MonoBehaviour
{
    [Header("Audio del Botón VolverAlMenu")]
    public AudioSource audioSource;        // Arrastra aquí tu AudioSource
    public AudioClip sonidoVolverAlMenu;   // Arrastra aquí el clip que sonará al pulsar VolverAlMenu

    [Range(0f, 5f)]
    public float volumenSonido = 1f;

    [Header("Escena de Destino")]
    public string nombreEscenaMenu = "Menuinicial";

    private bool cargandoEscena = false;

    // Se asigna al evento On Click del botón VolverAlMenu
    public void VolverAlMenu()
    {
        if (cargandoEscena) return;
        cargandoEscena = true;

        Time.timeScale = 1f;

        if (audioSource != null && sonidoVolverAlMenu != null)
        {
            float vol = Mathf.Max(0f, volumenSonido);
            audioSource.PlayOneShot(sonidoVolverAlMenu, vol);
            StartCoroutine(EsperarSonidoYCambiarEscena(sonidoVolverAlMenu.length));
        }
        else if (sonidoVolverAlMenu != null)
        {
            float vol = Mathf.Max(0f, volumenSonido);
            AudioSource.PlayClipAtPoint(sonidoVolverAlMenu, Camera.main != null ? Camera.main.transform.position : transform.position, Mathf.Clamp01(vol));
            StartCoroutine(EsperarSonidoYCambiarEscena(sonidoVolverAlMenu.length));
        }
        else
        {
            SceneManager.LoadScene(nombreEscenaMenu);
        }
    }

    private IEnumerator EsperarSonidoYCambiarEscena(float duracionClip)
    {
        float espera = Mathf.Clamp(duracionClip, 0.05f, 3f);
        yield return new WaitForSecondsRealtime(espera);
        SceneManager.LoadScene(nombreEscenaMenu);
    }
}