using UnityEngine;
using UnityEngine.SceneManagement;

public class UIPausaScript : MonoBehaviour
{
    [Header("Escena de menú")]
    [SerializeField] private string nombreEscenaMenu = "MenuInicial";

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

    private bool estaPausado = false;

    private void Start()
    {
        Time.timeScale = 1f;
        estaPausado = false;
        ConfigurarVisibilidadBotonesPausa(false);
    }

    private void ConfigurarVisibilidadBotonesPausa(bool estadoActivo)
    {
        if (botonReanudar != null) botonReanudar.SetActive(estadoActivo);
        if (botonOpciones != null) botonOpciones.SetActive(estadoActivo);
        if (botonReiniciar != null) botonReiniciar.SetActive(estadoActivo);
        if (botonSalir != null) botonSalir.SetActive(estadoActivo);
    }

    private void ReproducirSonido(AudioClip clip, bool persistirEntreEscenas = false)
    {
        if (clip == null) return;

        GameObject tempAudioObj = new GameObject("AudioPausa2D");
        if (persistirEntreEscenas)
        {
            DontDestroyOnLoad(tempAudioObj);
        }

        AudioSource tempSource = tempAudioObj.AddComponent<AudioSource>();
        tempSource.playOnAwake = false;
        tempSource.loop = false;
        tempSource.spatialBlend = 0f;
        tempSource.panStereo = 0f;
        tempSource.volume = volumenSonidos;
        tempSource.clip = clip;
        tempSource.Play();

        Destroy(tempAudioObj, clip.length + 0.25f);
    }

    private void IrAlMenuConSonido(AudioClip clip)
    {
        estaPausado = false;
        Time.timeScale = 1f;
        ReproducirSonido(clip, true);

        if (!string.IsNullOrWhiteSpace(nombreEscenaMenu))
        {
            SceneManager.LoadScene(nombreEscenaMenu);
        }
    }

    // Solo reproduce el sonido de BotonCasa
    public void ReproducirSonidoBotonCasa()
    {
        ReproducirSonido(sonidoBotonCasa, false);
    }

    public void AlPulsarBotonCasa()
    {
        IrAlMenuConSonido(sonidoBotonCasa);
    }

    public void AlPulsarBotonPausa()
    {
        if (estaPausado) return;

        estaPausado = true;
        ReproducirSonido(sonidoBotonPausa, false);
        ConfigurarVisibilidadBotonesPausa(true);
        Time.timeScale = 0f;
    }

    public void AlPulsarBotonReintentar()
    {
        estaPausado = false;
        Time.timeScale = 1f;
        ReproducirSonido(sonidoBotonReintentar, true);

        string escenaActual = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(escenaActual);
    }

    public void AlPulsarBotonReanudar()
    {
        estaPausado = false;
        Time.timeScale = 1f;
        ReproducirSonido(sonidoBotonReanudar, false);
        ConfigurarVisibilidadBotonesPausa(false);
    }

    public void AlPulsarBotonOpciones()
    {
        ReproducirSonido(sonidoBotonOpciones, false);
        Debug.Log("Botón Opciones pulsado.");
    }

    public void AlPulsarBotonReiniciar()
    {
        estaPausado = false;
        Time.timeScale = 1f;
        ReproducirSonido(sonidoBotonReiniciar, true);

        string escenaActual = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(escenaActual);
    }

    public void AlPulsarBotonSalir()
    {
        IrAlMenuConSonido(sonidoBotonSalir);
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}