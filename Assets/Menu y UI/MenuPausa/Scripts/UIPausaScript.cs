using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIPausaScript : MonoBehaviour
{
    public static event Action OnReintentarEnCheckpoint;
    public static event Action OnReintentarNivel3ConCheckpoint;

    [Header("Escena de menú")]
    [SerializeField] private string nombreEscenaMenu = "MenuInicial";

    [Header("Escena de Nivel 2 (Bloqueo por CanvasBanners)")]
    [SerializeField] private string nombreEscenaNivel2 = "Nivel2Carbunclo";

    [Header("Bloqueo al aparecer Banners (Nivel 2 - Carbunclo)")]
    [SerializeField] private GameObject canvasBannersNivel2;
    [SerializeField] private GameObject bannerVictoriaNivel2;
    [SerializeField] private GameObject botonContinuarNivel2;
    [SerializeField] private GameObject bannerRepetirNivel2;
    [SerializeField] private GameObject botonRepetirNivel2;
    [SerializeField] private string nombreCanvasBannersNivel2 = "CanvasBanners";
    [SerializeField] private string nombreBannerVictoriaNivel2 = "BannerVictoria";
    [SerializeField] private string nombreBotonContinuarNivel2 = "Boton Continuar";
    [SerializeField] private string nombreBannerRepetirNivel2 = "BannerRepetir";
    [SerializeField] private string nombreBotonRepetirNivel2 = "BotonRepetir";

    [Header("Escena de Nivel 3 (Checkpoints sin recargar)")]
    [SerializeField] private string nombreEscenaNivel3 = "Nivel3Chuzalongo";

    [Header("Bloqueo al aparecer Banner de Victoria (Nivel 3)")]
    [SerializeField] private GameObject bannerVictoria3;
    [SerializeField] private GameObject botonAvanzar;
    [SerializeField] private GameObject bannerPasaste;
    [SerializeField] private string nombreBannerVictoria3 = "BannerVictoria3";
    [SerializeField] private string nombreBotonAvanzar = "BotonAvanzar";
    [SerializeField] private string nombreBannerPasaste = "BannerPasaste";

    [Header("Bloqueo al aparecer Banner de Derrota (Nivel 3)")]
    [SerializeField] private GameObject bannerDerrota3;
    [SerializeField] private GameObject botonRepetir;
    [SerializeField] private GameObject botonVolverMenu;
    [SerializeField] private string nombreBannerDerrota3 = "BannerDerrota3";
    [SerializeField] private string nombreBotonRepetir = "BotonRepetir";
    [SerializeField] private string nombreBotonVolverMenu = "BotonVolverMenu";

    [Header("Contenedor de Pausa a Bloquear")]
    [Tooltip("CanvasGroup de CanvasPausa (si queda vacío, usa el CanvasGroup de este objeto)")]
    [SerializeField] private CanvasGroup canvasGroupPausa;
    [SerializeField] private Button[] botonesPausaABloquear;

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
    private bool bloqueadoPorBanner = false;

    private void Awake()
    {
        if (canvasGroupPausa == null)
        {
            canvasGroupPausa = GetComponent<CanvasGroup>();
        }

        ResolverReferenciasBanners();
    }

    private void Start()
    {
        Time.timeScale = 1f;
        estaPausado = false;
        bloqueadoPorBanner = false;
        ConfigurarVisibilidadBotonesPausa(false);
        ActualizarBloqueoPorBanners();
    }

    private void Update()
    {
        ActualizarBloqueoPorBanners();
    }

    private void ResolverReferenciasBanners()
    {
        if (canvasBannersNivel2 == null && !string.IsNullOrWhiteSpace(nombreCanvasBannersNivel2))
            canvasBannersNivel2 = BuscarObjetoPorNombre(nombreCanvasBannersNivel2);

        if (bannerVictoriaNivel2 == null && !string.IsNullOrWhiteSpace(nombreBannerVictoriaNivel2))
            bannerVictoriaNivel2 = BuscarHijoOBuscarGlobal(canvasBannersNivel2, nombreBannerVictoriaNivel2);

        if (botonContinuarNivel2 == null && !string.IsNullOrWhiteSpace(nombreBotonContinuarNivel2))
            botonContinuarNivel2 = BuscarHijoOBuscarGlobal(bannerVictoriaNivel2 != null ? bannerVictoriaNivel2 : canvasBannersNivel2, nombreBotonContinuarNivel2);

        if (bannerRepetirNivel2 == null && !string.IsNullOrWhiteSpace(nombreBannerRepetirNivel2))
            bannerRepetirNivel2 = BuscarHijoOBuscarGlobal(canvasBannersNivel2, nombreBannerRepetirNivel2);

        if (botonRepetirNivel2 == null && !string.IsNullOrWhiteSpace(nombreBotonRepetirNivel2))
            botonRepetirNivel2 = BuscarHijoOBuscarGlobal(bannerRepetirNivel2 != null ? bannerRepetirNivel2 : canvasBannersNivel2, nombreBotonRepetirNivel2);

        if (bannerVictoria3 == null && !string.IsNullOrWhiteSpace(nombreBannerVictoria3))
            bannerVictoria3 = BuscarObjetoPorNombre(nombreBannerVictoria3);

        if (botonAvanzar == null && !string.IsNullOrWhiteSpace(nombreBotonAvanzar))
            botonAvanzar = BuscarObjetoPorNombre(nombreBotonAvanzar);

        if (bannerPasaste == null && !string.IsNullOrWhiteSpace(nombreBannerPasaste))
            bannerPasaste = BuscarObjetoPorNombre(nombreBannerPasaste);

        if (bannerDerrota3 == null && !string.IsNullOrWhiteSpace(nombreBannerDerrota3))
            bannerDerrota3 = BuscarObjetoPorNombre(nombreBannerDerrota3);

        if (botonRepetir == null && !string.IsNullOrWhiteSpace(nombreBotonRepetir))
            botonRepetir = BuscarObjetoPorNombre(nombreBotonRepetir);

        if (botonVolverMenu == null && !string.IsNullOrWhiteSpace(nombreBotonVolverMenu))
            botonVolverMenu = BuscarObjetoPorNombre(nombreBotonVolverMenu);
    }

    private static GameObject BuscarHijoOBuscarGlobal(GameObject raiz, string nombre)
    {
        if (raiz != null)
        {
            Transform[] hijos = raiz.GetComponentsInChildren<Transform>(true);
            for (int i = 0; i < hijos.Length; i++)
            {
                if (hijos[i] != null && hijos[i].gameObject.name == nombre)
                {
                    return hijos[i].gameObject;
                }
            }
        }

        return BuscarObjetoPorNombre(nombre);
    }

    private static GameObject BuscarObjetoPorNombre(string nombre)
    {
        GameObject obj = GameObject.Find(nombre);
        if (obj != null) return obj;

        Transform[] todos = FindObjectsByType<Transform>(FindObjectsInactive.Include);
        for (int i = 0; i < todos.Length; i++)
        {
            if (todos[i] != null && todos[i].gameObject.name == nombre)
            {
                return todos[i].gameObject;
            }
        }
        return null;
    }

    private bool EsBannerBloqueoActivoEnEscena()
    {
        string escenaActual = SceneManager.GetActiveScene().name;
        ResolverReferenciasBanners();

        if (!string.IsNullOrWhiteSpace(nombreEscenaNivel2) && escenaActual == nombreEscenaNivel2)
        {
            if (bannerVictoriaNivel2 != null && bannerVictoriaNivel2.activeInHierarchy) return true;
            if (botonContinuarNivel2 != null && botonContinuarNivel2.activeInHierarchy) return true;
            if (bannerRepetirNivel2 != null && bannerRepetirNivel2.activeInHierarchy) return true;
            if (botonRepetirNivel2 != null && botonRepetirNivel2.activeInHierarchy) return true;
            return false;
        }

        if (!string.IsNullOrWhiteSpace(nombreEscenaNivel3) && escenaActual == nombreEscenaNivel3)
        {
            if (bannerVictoria3 != null && bannerVictoria3.activeInHierarchy) return true;
            if (botonAvanzar != null && botonAvanzar.activeInHierarchy) return true;
            if (bannerPasaste != null && bannerPasaste.activeInHierarchy) return true;

            if (bannerDerrota3 != null && bannerDerrota3.activeInHierarchy) return true;
            if (botonRepetir != null && botonRepetir.activeInHierarchy) return true;
            if (botonVolverMenu != null && botonVolverMenu.activeInHierarchy) return true;
            return false;
        }

        return false;
    }

    private void ActualizarBloqueoPorBanners()
    {
        bool bloquear = EsBannerBloqueoActivoEnEscena();

        if (bloquear == bloqueadoPorBanner) return;
        bloqueadoPorBanner = bloquear;

        if (bloquear)
        {
            estaPausado = false;
            ConfigurarVisibilidadBotonesPausa(false);
        }

        if (canvasGroupPausa != null)
        {
            canvasGroupPausa.interactable = !bloquear;
            canvasGroupPausa.blocksRaycasts = !bloquear;
        }

        ConfigurarBotonesPausaInteractivos(!bloquear);
    }

    private void ConfigurarBotonesPausaInteractivos(bool interactivos)
    {
        if (botonesPausaABloquear != null && botonesPausaABloquear.Length > 0)
        {
            for (int i = 0; i < botonesPausaABloquear.Length; i++)
            {
                Button btn = botonesPausaABloquear[i];
                if (btn == null) continue;
                if (EsHijoDeBannerBloqueo(btn.transform)) continue;
                btn.interactable = interactivos;
            }
            return;
        }

        Button[] botonesEnJerarquia = GetComponentsInChildren<Button>(true);
        for (int i = 0; i < botonesEnJerarquia.Length; i++)
        {
            Button btn = botonesEnJerarquia[i];
            if (btn == null) continue;
            if (EsHijoDeBannerBloqueo(btn.transform)) continue;
            btn.interactable = interactivos;
        }
    }

    private bool EsHijoDeBannerBloqueo(Transform candidato)
    {
        if (candidato == null) return false;

        if (bannerVictoriaNivel2 != null && candidato.IsChildOf(bannerVictoriaNivel2.transform)) return true;
        if (botonContinuarNivel2 != null && (candidato == botonContinuarNivel2.transform || candidato.IsChildOf(botonContinuarNivel2.transform))) return true;
        if (bannerRepetirNivel2 != null && candidato.IsChildOf(bannerRepetirNivel2.transform)) return true;
        if (botonRepetirNivel2 != null && (candidato == botonRepetirNivel2.transform || candidato.IsChildOf(botonRepetirNivel2.transform))) return true;

        if (bannerVictoria3 != null && candidato.IsChildOf(bannerVictoria3.transform)) return true;
        if (botonAvanzar != null && (candidato == botonAvanzar.transform || candidato.IsChildOf(botonAvanzar.transform))) return true;
        if (bannerPasaste != null && (candidato == bannerPasaste.transform || candidato.IsChildOf(bannerPasaste.transform))) return true;

        if (bannerDerrota3 != null && candidato.IsChildOf(bannerDerrota3.transform)) return true;
        if (botonRepetir != null && (candidato == botonRepetir.transform || candidato.IsChildOf(botonRepetir.transform))) return true;
        if (botonVolverMenu != null && (candidato == botonVolverMenu.transform || candidato.IsChildOf(botonVolverMenu.transform))) return true;

        return false;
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
        if (bloqueadoPorBanner || EsBannerBloqueoActivoEnEscena()) return;
        ReproducirSonido(sonidoBotonCasa, false);
    }

    public void AlPulsarBotonCasa()
    {
        if (bloqueadoPorBanner || EsBannerBloqueoActivoEnEscena()) return;
        IrAlMenuConSonido(sonidoBotonCasa);
    }

    public void AlPulsarBotonPausa()
    {
        if (bloqueadoPorBanner || EsBannerBloqueoActivoEnEscena()) return;
        if (estaPausado) return;

        estaPausado = true;
        ReproducirSonido(sonidoBotonPausa, false);
        ConfigurarVisibilidadBotonesPausa(true);
        Time.timeScale = 0f;
    }

    public void AlPulsarBotonReintentar()
    {
        if (bloqueadoPorBanner || EsBannerBloqueoActivoEnEscena()) return;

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
        if (bloqueadoPorBanner || EsBannerBloqueoActivoEnEscena()) return;

        estaPausado = false;
        Time.timeScale = 1f;
        ReproducirSonido(sonidoBotonReanudar, false);
        ConfigurarVisibilidadBotonesPausa(false);
    }

    public void AlPulsarBotonOpciones()
    {
        if (bloqueadoPorBanner || EsBannerBloqueoActivoEnEscena()) return;

        ReproducirSonido(sonidoBotonOpciones, false);
        Debug.Log("Botón Opciones pulsado.");
    }

    public void AlPulsarBotonReiniciar()
    {
        if (bloqueadoPorBanner || EsBannerBloqueoActivoEnEscena()) return;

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
        if (bloqueadoPorBanner || EsBannerBloqueoActivoEnEscena()) return;
        IrAlMenuConSonido(sonidoBotonSalir);
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}
