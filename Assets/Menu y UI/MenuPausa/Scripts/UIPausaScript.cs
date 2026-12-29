using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIPausaScript : MonoBehaviour
{
    public static event Action OnReintentarEnCheckpoint;
    public static event Action OnReintentarNivel3ConCheckpoint;

    [Header("Escena de menú")]
    [SerializeField] private string nombreEscenaMenu = "MenuInicial";

    [Header("Escena de Nivel 3 (Checkpoints sin recargar)")]
    [SerializeField] private string nombreEscenaNivel3 = "Nivel3Chuzalongo";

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

    [Header("Referencias de Reintentar / Reiniciar")]
    [SerializeField] private Transform jugador;
    [SerializeField] private string tagJugador = "Player";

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

    private Transform ObtenerJugador()
    {
        if (jugador != null) return jugador;

        GameObject objJugador = GameObject.FindGameObjectWithTag(tagJugador);
        if (objJugador != null)
        {
            jugador = objJugador.transform;
        }
        return jugador;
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
        ConfigurarVisibilidadBotonesPausa(false);
        ReproducirSonido(sonidoBotonReintentar, true);

        string escenaActual = SceneManager.GetActiveScene().name;
        Transform targetJugador = ObtenerJugador();

        // 1) Nivel 3: si cogió Checkpoint1 (CP3_01) o Checkpoint2 (CP3_02), vuelve al último y ajusta temporizador
        if (!string.IsNullOrWhiteSpace(nombreEscenaNivel3) &&
            escenaActual == nombreEscenaNivel3 &&
            CheckpointNivel3Item.TieneCheckpointEnSesion)
        {
            if (targetJugador != null)
            {
                Rigidbody2D rb = targetJugador.GetComponent<Rigidbody2D>();
                CheckpointNivel3Item.ReaparecerJugadorEnUltimoCheckpoint(targetJugador, rb, reproducirAudio: true);
            }

            OnReintentarNivel3ConCheckpoint?.Invoke();
            OnReintentarEnCheckpoint?.Invoke();
            return;
        }

        // 2) Nivel 2 (y otras escenas con GestorCheckpointsNivel2)
        GestorCheckpointsNivel2 gestor = GestorCheckpointsNivel2.Instancia;
        if (targetJugador != null && gestor != null &&
            gestor.TryObtenerPosicionUltimoCheckpoint(out Vector3 _))
        {
            Rigidbody2D rb = targetJugador.GetComponent<Rigidbody2D>();
            gestor.ReaparecerJugador(targetJugador, rb);

            // Conserva la voz en off en curso sin cortarla ni reiniciarla
            OnReintentarEnCheckpoint?.Invoke();
            return;
        }

        // Respaldo si aún no se ha tomado ningún checkpoint en la sesión: vuelve al inicio recargando escena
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

        CheckpointNivel3Item.ReiniciarProgresoNivel3();

        if (GestorCheckpointsNivel2.Instancia != null)
        {
            GestorCheckpointsNivel2.Instancia.ReiniciarProgresoEscena();
        }

        PlayerPrefs.DeleteKey($"CP_Lista_{escenaActual}");
        PlayerPrefs.DeleteKey($"CP_PosX_{escenaActual}");
        PlayerPrefs.DeleteKey($"CP_PosY_{escenaActual}");
        PlayerPrefs.DeleteKey($"CP_TienePos_{escenaActual}");
        PlayerPrefs.Save();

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
