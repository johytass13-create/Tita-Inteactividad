using System;
using System.Collections.Generic;
using Blocks.Extras;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Collider2D))]
public class CheckpointNivel3Item : MonoBehaviour
{
    public static CheckpointNivel3Item InstanciaActiva { get; private set; }

    public static event Action<string, Vector3> OnCheckpointTomado;

    [Header("Identificación del Checkpoint")]
    [Tooltip("ID único dentro de Nivel3Chuzalongo (ej: CP3_01, CP3_02)")]
    public string idCheckpoint = "CP3_01";

    [Header("Detección")]
    public string tagJugador = "Player";

    [Header("Audio Dedicado de Recolección")]
    public AudioSource audioSourceRecoleccion;
    public AudioClip sonidoRecoleccion;
    [Range(0f, 1f)]
    public float volumenRecoleccion = 1f;

    [Header("Audio Dedicado de Reaparición")]
    public AudioSource audioSourceReaparicion;
    public AudioClip sonidoReaparicion;
    [Range(0f, 1f)]
    public float volumenReaparicion = 1f;

    [Header("Reaparición")]
    [Tooltip("Offset para evitar que el jugador aparezca incrustado en el suelo")]
    public Vector2 offsetReaparicion = new Vector2(0f, 0.25f);

    [Tooltip("Respaldo si el jugador muere antes de tocar cualquier checkpoint")]
    public Transform puntoReaparicionInicial;

    [Header("Referencias visuales/físicas")]
    public SpriteRenderer spriteRenderer;
    public Collider2D triggerCollider;

    private static readonly HashSet<string> idsTomadosEnSesion = new HashSet<string>();
    private static bool tieneCheckpointEnSesion = false;
    private static string ultimoIdCheckpointTomado = string.Empty;
    private static Vector3 ultimaPosicionBase;
    private static Vector2 ultimoOffset = new Vector2(0f, 0.25f);
    private static AudioSource fuenteReaparicionActiva;
    private static AudioClip clipReaparicionActivo;
    private static float volumenReaparicionActiva = 1f;
    private static string escenaRegistrada = string.Empty;
    private static bool hookRegistrado = false;

    private bool yaConsumido = false;

    public static bool TieneCheckpointEnSesion => tieneCheckpointEnSesion;
    public static string UltimoIdCheckpointTomado => ultimoIdCheckpointTomado;

    private void Awake()
    {
        string escenaActual = SceneManager.GetActiveScene().name;
        if (escenaRegistrada != escenaActual)
        {
            ReiniciarProgresoNivel3();
            escenaRegistrada = escenaActual;
        }

        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        if (triggerCollider == null) triggerCollider = GetComponent<Collider2D>();
        if (triggerCollider != null) triggerCollider.isTrigger = true;

        ConfigurarAudioSources();
        RegistrarHooksEstaticos();
    }

    private void OnEnable()
    {
        RegistrarHooksEstaticos();

        if (idsTomadosEnSesion.Contains(idCheckpoint))
        {
            OcultarCheckpoint();
        }
    }

    private static void RegistrarHooksEstaticos()
    {
        if (hookRegistrado) return;
        EliminationZone.OnSolicitarReaparicionCheckpoint = ManejarSolicitudReaparicionEstatico;
        hookRegistrado = true;
    }

    private void ConfigurarAudioSources()
    {
        if (audioSourceRecoleccion == null)
        {
            audioSourceRecoleccion = GetComponent<AudioSource>();
            if (audioSourceRecoleccion == null)
            {
                audioSourceRecoleccion = gameObject.AddComponent<AudioSource>();
            }
        }

        audioSourceRecoleccion.playOnAwake = false;
        audioSourceRecoleccion.loop = false;
        audioSourceRecoleccion.spatialBlend = 0f;
        audioSourceRecoleccion.panStereo = 0f;

        if (audioSourceReaparicion != null)
        {
            audioSourceReaparicion.playOnAwake = false;
            audioSourceReaparicion.loop = false;
            audioSourceReaparicion.spatialBlend = 0f;
            audioSourceReaparicion.panStereo = 0f;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (yaConsumido) return;
        if (!other.CompareTag(tagJugador)) return;

        yaConsumido = true;

        InstanciaActiva = this;
        idsTomadosEnSesion.Add(idCheckpoint);
        tieneCheckpointEnSesion = true;
        ultimoIdCheckpointTomado = idCheckpoint;
        ultimaPosicionBase = transform.position;
        ultimoOffset = offsetReaparicion;

        bool fuenteReaparicionEsPropia = audioSourceReaparicion == null || audioSourceReaparicion.gameObject == gameObject;
        fuenteReaparicionActiva = fuenteReaparicionEsPropia ? null : audioSourceReaparicion;
        clipReaparicionActivo = sonidoReaparicion;
        volumenReaparicionActiva = Mathf.Clamp01(volumenReaparicion);

        ReproducirSonidoRecoleccion();
        OcultarCheckpoint();

        OnCheckpointTomado?.Invoke(idCheckpoint, ObtenerDestinoConOffset());
    }

    private void ReproducirSonidoRecoleccion()
    {
        if (sonidoRecoleccion == null) return;

        float vol = Mathf.Clamp01(volumenRecoleccion);

        if (audioSourceRecoleccion != null &&
            audioSourceRecoleccion.enabled &&
            audioSourceRecoleccion.gameObject.activeInHierarchy)
        {
            audioSourceRecoleccion.PlayOneShot(sonidoRecoleccion, vol);
        }

        ReproducirClip2DTemporal(sonidoRecoleccion, vol, $"AudioCheckpoint_{idCheckpoint}");
    }

    private static void ReproducirClip2DTemporal(AudioClip clip, float volumen, string nombreObjeto)
    {
        if (clip == null) return;

        GameObject tempAudio = new GameObject(nombreObjeto);
        AudioSource tempSource = tempAudio.AddComponent<AudioSource>();
        tempSource.playOnAwake = false;
        tempSource.loop = false;
        tempSource.spatialBlend = 0f;
        tempSource.panStereo = 0f;
        tempSource.volume = Mathf.Clamp01(volumen);
        tempSource.clip = clip;
        tempSource.Play();

        Destroy(tempAudio, clip.length + 0.25f);
    }

    private void OcultarCheckpoint()
    {
        if (spriteRenderer != null) spriteRenderer.enabled = false;
        if (triggerCollider != null) triggerCollider.enabled = false;
        gameObject.SetActive(false);
    }

    public static bool TryObtenerPosicionUltimoCheckpoint(out Vector3 destino)
    {
        if (tieneCheckpointEnSesion)
        {
            destino = ObtenerDestinoConOffset();
            return true;
        }

        destino = Vector3.zero;
        return false;
    }

    private static Vector3 ObtenerDestinoConOffset()
    {
        return new Vector3(
            ultimaPosicionBase.x + ultimoOffset.x,
            ultimaPosicionBase.y + ultimoOffset.y,
            ultimaPosicionBase.z
        );
    }

    public static void ReproducirSonidoReaparicionEstatico()
    {
        if (clipReaparicionActivo == null) return;

        float vol = Mathf.Clamp01(volumenReaparicionActiva);

        if (fuenteReaparicionActiva != null &&
            fuenteReaparicionActiva.enabled &&
            fuenteReaparicionActiva.gameObject.activeInHierarchy)
        {
            fuenteReaparicionActiva.PlayOneShot(clipReaparicionActivo, vol);
            return;
        }

        ReproducirClip2DTemporal(clipReaparicionActivo, vol, "AudioRespawnCheckpoint_Nivel3");
    }

    private static bool ManejarSolicitudReaparicionEstatico(Transform jugador, Rigidbody2D rb)
    {
        return ReaparecerJugadorEnUltimoCheckpoint(jugador, rb, reproducirAudio: true);
    }

    public static bool ReaparecerJugadorEnUltimoCheckpoint(Transform jugador, Rigidbody2D rb = null, bool reproducirAudio = true)
    {
        if (jugador == null || !tieneCheckpointEnSesion) return false;

        Vector3 destino = ObtenerDestinoConOffset();

        if (rb == null)
        {
            rb = jugador.GetComponent<Rigidbody2D>();
        }

        jugador.gameObject.SetActive(true);

        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.simulated = true;
            rb.position = new Vector2(destino.x, destino.y);
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        jugador.position = destino;
        Physics2D.SyncTransforms();

        SpriteRenderer[] renderers = jugador.GetComponentsInChildren<SpriteRenderer>(true);
        for (int i = 0; i < renderers.Length; i++)
        {
            renderers[i].enabled = true;
        }

        Animator anim = jugador.GetComponentInChildren<Animator>(true);
        if (anim != null)
        {
            anim.enabled = true;
            anim.Rebind();
            anim.Update(0f);
        }

        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.WakeUp();
        }

        if (reproducirAudio)
        {
            ReproducirSonidoReaparicionEstatico();
        }

        return true;
    }

    public static void ReiniciarProgresoNivel3()
    {
        idsTomadosEnSesion.Clear();
        tieneCheckpointEnSesion = false;
        ultimoIdCheckpointTomado = string.Empty;
        ultimaPosicionBase = Vector3.zero;
        InstanciaActiva = null;
        clipReaparicionActivo = null;
        fuenteReaparicionActiva = null;
    }

    private void OnValidate()
    {
        volumenRecoleccion = Mathf.Clamp01(volumenRecoleccion);
        volumenReaparicion = Mathf.Clamp01(volumenReaparicion);
    }
}
