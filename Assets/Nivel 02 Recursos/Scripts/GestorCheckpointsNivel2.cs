using System.Collections.Generic;
using Blocks.Extras;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GestorCheckpointsNivel2 : MonoBehaviour
{
    public static GestorCheckpointsNivel2 Instancia { get; private set; }

    [Header("Audio Dedicado")]
    [Tooltip("AudioSource independiente para el sonido al activar/desaparecer un checkpoint")]
    public AudioSource audioSourceSFX; // Fuente dedicada para efectos de checkpoint
    public AudioClip sonidoCheckpoint; // Clip de audio al tocar el checkpoint
    [Range(0f, 1f)]
    [Tooltip("Volumen del sonido al recoger un checkpoint")]
    public float volumenCheckpoint = 1f; // Perilla de volumen para recolección de checkpoint

    [Tooltip("AudioSource opcional para el sonido de reaparición (si se deja vacío, usa audioSourceSFX)")]
    public AudioSource audioSourceReaparicion; // Fuente dedicada para reaparición
    public AudioClip sonidoReaparicion; // Clip de audio compartido al reaparecer en el último checkpoint
    [Range(0f, 1f)]
    [Tooltip("Volumen del sonido al reaparecer en un checkpoint")]
    public float volumenReaparicion = 1f; // Perilla de volumen para reaparición

    [Header("Reaparición")]
    [Tooltip("Punto inicial si el jugador muere antes de tocar cualquier checkpoint")]
    public Transform puntoReaparicionInicial; // Respaldo de spawn inicial
    [Tooltip("Pequeño offset vertical para evitar que el jugador aparezca incrustado en el suelo")]
    public Vector2 offsetReaparicion = new Vector2(0f, 0.25f); // Ajuste seguro de altura
    [Tooltip("Mantenido por compatibilidad con el Inspector; el nivel siempre inicia desde 0")]
    public bool guardarUltimaPosicion = true; // Compatibilidad de Inspector

    private readonly HashSet<string> checkpointsActivados = new HashSet<string>(); // IDs tomados en la partida actual
    private Vector3 ultimaPosicionCheckpoint; // Último checkpoint tocado en la partida actual
    private bool tieneCheckpointEnSesion; // Indica si ya se tomó al menos uno en esta partida

    private string ClaveLista => $"CP_Lista_{SceneManager.GetActiveScene().name}";
    private string ClavePosX => $"CP_PosX_{SceneManager.GetActiveScene().name}";
    private string ClavePosY => $"CP_PosY_{SceneManager.GetActiveScene().name}";
    private string ClaveTienePos => $"CP_TienePos_{SceneManager.GetActiveScene().name}";

    private void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }
        Instancia = this;

        if (audioSourceSFX == null)
        {
            audioSourceSFX = gameObject.AddComponent<AudioSource>();
            audioSourceSFX.playOnAwake = false;
        }

        // Siempre empieza desde 0 al entrar o recargar el nivel
        ReiniciarProgresoEscena();
    }

    private void OnEnable()
    {
        EliminationZone.OnSolicitarReaparicionCheckpoint += ManejarSolicitudReaparicion;
    }

    private void OnDisable()
    {
        EliminationZone.OnSolicitarReaparicionCheckpoint -= ManejarSolicitudReaparicion;
    }

    private bool ManejarSolicitudReaparicion(Transform jugador, Rigidbody2D rb)
    {
        if (!TryObtenerPosicionUltimoCheckpoint(out _))
            return false;

        ReaparecerJugador(jugador, rb);
        return true;
    }

    public bool EstaActivado(string idCheckpoint)
    {
        return checkpointsActivados.Contains(idCheckpoint);
    }

    public void RegistrarCheckpoint(string idCheckpoint, Vector3 posicionCheckpoint)
    {
        if (string.IsNullOrWhiteSpace(idCheckpoint)) return;

        checkpointsActivados.Add(idCheckpoint);

        // Actualiza el último checkpoint tomado en esta partida
        ultimaPosicionCheckpoint = posicionCheckpoint;
        tieneCheckpointEnSesion = true;

        if (guardarUltimaPosicion)
        {
            PlayerPrefs.SetFloat(ClavePosX, posicionCheckpoint.x);
            PlayerPrefs.SetFloat(ClavePosY, posicionCheckpoint.y);
            PlayerPrefs.SetInt(ClaveTienePos, 1);
        }

        if (audioSourceSFX != null && sonidoCheckpoint != null)
        {
            audioSourceSFX.PlayOneShot(sonidoCheckpoint, Mathf.Clamp01(volumenCheckpoint));
        }
    }

    public void ReproducirSonidoReaparicion()
    {
        if (sonidoReaparicion == null) return;

        AudioSource fuente = audioSourceReaparicion != null ? audioSourceReaparicion : audioSourceSFX;
        if (fuente != null)
        {
            fuente.PlayOneShot(sonidoReaparicion, Mathf.Clamp01(volumenReaparicion));
        }
    }

    public bool TryObtenerPosicionUltimoCheckpoint(out Vector3 posicion)
    {
        if (tieneCheckpointEnSesion)
        {
            posicion = new Vector3(
                ultimaPosicionCheckpoint.x + offsetReaparicion.x,
                ultimaPosicionCheckpoint.y + offsetReaparicion.y,
                ultimaPosicionCheckpoint.z
            );
            return true;
        }

        posicion = Vector3.zero;
        return false;
    }

    public Vector3 ObtenerPuntoReaparicion()
    {
        if (TryObtenerPosicionUltimoCheckpoint(out Vector3 destinoCheckpoint))
        {
            return destinoCheckpoint;
        }

        Vector3 basePos = puntoReaparicionInicial != null ? puntoReaparicionInicial.position : Vector3.zero;
        return new Vector3(basePos.x + offsetReaparicion.x, basePos.y + offsetReaparicion.y, basePos.z);
    }

    public void ReaparecerJugador(Transform jugador, Rigidbody2D rb = null)
    {
        if (jugador == null) return;

        bool reaparecioEnCheckpoint = tieneCheckpointEnSesion;
        Vector3 destino = ObtenerPuntoReaparicion();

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
            if (renderers[i] != null)
            {
                renderers[i].enabled = true;
            }
        }

        // Reactiva y resetea todos los Animator del jugador (incluido el rig/sprite hijo)
        Animator[] animators = jugador.GetComponentsInChildren<Animator>(true);
        for (int i = 0; i < animators.Length; i++)
        {
            Animator anim = animators[i];
            if (anim == null) continue;

            anim.enabled = true;
            anim.Rebind();
            anim.Update(0f);
        }

        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.simulated = true;
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.WakeUp();
        }

        // Reproduce el mismo audio de reaparición solo si el jugador ya había tomado un checkpoint
        if (reaparecioEnCheckpoint)
        {
            ReproducirSonidoReaparicion();
        }
    }

    public void ReiniciarProgresoEscena()
    {
        checkpointsActivados.Clear();
        tieneCheckpointEnSesion = false;
        ultimaPosicionCheckpoint = Vector3.zero;

        PlayerPrefs.DeleteKey(ClaveLista);
        PlayerPrefs.DeleteKey(ClavePosX);
        PlayerPrefs.DeleteKey(ClavePosY);
        PlayerPrefs.DeleteKey(ClaveTienePos);
    }

    private void OnValidate()
    {
        volumenCheckpoint = Mathf.Clamp01(volumenCheckpoint);
        volumenReaparicion = Mathf.Clamp01(volumenReaparicion);
    }
}
