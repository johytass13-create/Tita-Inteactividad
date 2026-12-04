using UnityEngine;
using UnityEngine.SceneManagement;

public class UIPausaScript : MonoBehaviour
{
    [Header("Botones que se despliegan al pulsar Pausa")]
    [SerializeField] private GameObject botonReanudar;
    [SerializeField] private GameObject botonOpciones;
    [SerializeField] private GameObject botonReiniciar;
    [SerializeField] private GameObject botonSalir;

    [Header("Sonidos de botones superiores")]
    [SerializeField] private AudioClip sonidoBotonPausa;
    [SerializeField] private AudioClip sonidoBotonCasa;
    [SerializeField] private AudioClip sonidoBotonReintentar;

    [Header("Sonidos de botones desplegables (inmediatos al pulsar)")]
    [SerializeField] private AudioClip sonidoBotonReanudar;
    [SerializeField] private AudioClip sonidoBotonOpciones;
    [SerializeField] private AudioClip sonidoBotonReiniciar;
    [SerializeField] private AudioClip sonidoBotonSalir;

    [Range(0f, 1f)]
    [SerializeField] private float volumenSonidos = 1f;

    private void Start()
    {
        ConfigurarVisibilidadBotonesPausa(false);
    }

    private void ConfigurarVisibilidadBotonesPausa(bool estadoActivo)
    {
        if (botonReanudar != null) botonReanudar.SetActive(estadoActivo);
        if (botonOpciones != null) botonOpciones.SetActive(estadoActivo);
        if (botonReiniciar != null) botonReiniciar.SetActive(estadoActivo);
        if (botonSalir != null) botonSalir.SetActive(estadoActivo);
    }

    private void ReproducirSonido(AudioClip clip)
    {
        if (clip == null) return;

        Vector3 posicionAudio = Camera.main != null ? Camera.main.transform.position : transform.position;
        AudioSource.PlayClipAtPoint(clip, posicionAudio, volumenSonidos);
    }

    // Solo reproduce el sonido de BotonCasa
    public void ReproducirSonidoBotonCasa()
    {
        ReproducirSonido(sonidoBotonCasa);
    }

    public void AlPulsarBotonPausa()
    {
        ReproducirSonido(sonidoBotonPausa);
        ConfigurarVisibilidadBotonesPausa(true);
    }

    public void AlPulsarBotonReintentar()
    {
        Time.timeScale = 1f;
        ReproducirSonido(sonidoBotonReintentar);

        string escenaActual = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(escenaActual);
    }

    public void AlPulsarBotonReanudar()
    {
        ReproducirSonido(sonidoBotonReanudar);
        ConfigurarVisibilidadBotonesPausa(false);
    }

    public void AlPulsarBotonOpciones()
    {
        ReproducirSonido(sonidoBotonOpciones);
        Debug.Log("Botón Opciones pulsado.");
    }

    public void AlPulsarBotonReiniciar()
    {
        Time.timeScale = 1f;
        ReproducirSonido(sonidoBotonReiniciar);

        string escenaActual = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(escenaActual);
    }

    public void AlPulsarBotonSalir()
    {
        ReproducirSonido(sonidoBotonSalir);
        Debug.Log("Botón Salir pulsado.");
    }
}