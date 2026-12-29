using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScriptPinchosNivel3 : MonoBehaviour
{
    [Header("Reaparición sin perder progreso")]
    // Respaldo si aún no se ha tomado ningún checkpoint en Nivel3Chuzalongo
    public Transform puntoReaparicion;

    // Prioriza el último checkpoint tomado en CheckpointNivel3Item
    public bool usarUltimoCheckpointSiExiste = true;

    // Tiempo total que dura el estado de golpe/muerte repitiendo Sofia_GetHit antes de reaparecer
    public float retrasoReaparicion = 4f;

    // Segundos de protección tras reaparecer para no morir repetidamente
    public float tiempoInvulnerabilidad = 1.0f;

    [Header("Temporizador del Nivel 3")]
    // Referencia opcional; si queda vacía se busca automáticamente en la escena
    public TemporizadorDerrotaNivel3 temporizadorDerrota;

    // Reinicia el temporizador a 5:00 cada vez que el jugador reaparece tras tocar los pinchos
    public bool reiniciarTemporizadorAlReaparecer = true;

    [Header("Identificación del Jugador")]
    public string tagJugador = "Player";

    [Header("Animación y Audio al Tocar Pinchos")]
    // Arrastra aquí el AnimationClip (ej. Sofia_GetHit) que seguirá corriendo hasta que reaparezca
    public AnimationClip clipAnimacionMuerte;

    public AudioClip clipMuerte;
    [Range(0f, 5f)]
    public float volumenClipMuerte = 1f;

    // Si está activo, silencia/detiene todos los AudioSource del jugador mientras dura la animación de golpe
    public bool detenerAudiosJugadorAlMorir = true;

    [Header("Audio de Respawn (Aparte de Checkpoints)")]
    [Tooltip("Sonido propio al reaparecer por pinchos, independiente del audio de los checkpoints")]
    public AudioClip clipReaparicionPinchos;

    [Range(0f, 5f)]
    public float volumenClipReaparicionPinchos = 1f;

    [Min(0f)]
    [Tooltip("Delay en segundos tras el respawn para reproducir el sonido propio de pinchos")]
    public float delaySonidoReaparicionPinchos = 3f;

    private bool procesandoMuerte = false;
    private float finInvulnerabilidad = 0f;
    private Vector3 posicionInicialJugador;
    private bool posicionInicialGuardada = false;

    private struct EstadoAudioGuardado
    {
        public AudioSource source;
        public bool muteOriginal;
        public bool loopOriginal;
    }

    private void Awake()
    {
        if (temporizadorDerrota == null)
        {
            temporizadorDerrota = FindAnyObjectByType<TemporizadorDerrotaNivel3>();
        }
    }

    private void OnValidate()
    {
        volumenClipMuerte = Mathf.Max(0f, volumenClipMuerte);
        volumenClipReaparicionPinchos = Mathf.Max(0f, volumenClipReaparicionPinchos);
        delaySonidoReaparicionPinchos = Mathf.Max(0f, delaySonidoReaparicionPinchos);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision != null && collision.collider != null)
        {
            IntentarMatarYReaparecer(collision.collider);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other != null)
        {
            IntentarMatarYReaparecer(other);
        }
    }

    private void IntentarMatarYReaparecer(Collider2D colJugador)
    {
        if (procesandoMuerte) return;
        if (!colJugador.CompareTag(tagJugador)) return;
        if (Time.time < finInvulnerabilidad) return;

        Rigidbody2D rbJugador = colJugador.attachedRigidbody != null
            ? colJugador.attachedRigidbody
            : colJugador.GetComponentInParent<Rigidbody2D>();

        Transform transformJugador = rbJugador != null ? rbJugador.transform : colJugador.transform.root;

        if (!posicionInicialGuardada && transformJugador != null)
        {
            posicionInicialJugador = transformJugador.position;
            posicionInicialGuardada = true;
        }

        StartCoroutine(RutinaMorirYReaparecer(transformJugador, rbJugador));
    }

    private IEnumerator RutinaMorirYReaparecer(Transform transformJugador, Rigidbody2D rbJugador)
    {
        procesandoMuerte = true;

        // Detiene movimiento físico inmediato sin resetear el progreso del nivel
        if (rbJugador != null)
        {
            rbJugador.linearVelocity = Vector2.zero;
            rbJugador.angularVelocity = 0f;
            rbJugador.simulated = false;
        }

        // Corta/silencia el audio de correr (y cualquier otro audio activo del jugador) antes de reproducir el golpe
        List<EstadoAudioGuardado> audiosGuardados = new List<EstadoAudioGuardado>();
        AudioSource audioPrincipalJugador = null;

        if (transformJugador != null)
        {
            audioPrincipalJugador = transformJugador.GetComponent<AudioSource>();

            if (detenerAudiosJugadorAlMorir)
            {
                AudioSource[] fuentesJugador = transformJugador.GetComponentsInChildren<AudioSource>(true);
                for (int i = 0; i < fuentesJugador.Length; i++)
                {
                    AudioSource src = fuentesJugador[i];
                    if (src == null) continue;

                    audiosGuardados.Add(new EstadoAudioGuardado
                    {
                        source = src,
                        muteOriginal = src.mute,
                        loopOriginal = src.loop
                    });

                    src.Stop();
                    src.mute = true;
                }
            }
        }

        // Reproducir clip de audio de muerte sin que el audio de correr siga sonando
        if (clipMuerte != null && transformJugador != null)
        {
            if (audioPrincipalJugador != null)
            {
                audioPrincipalJugador.mute = false;
                audioPrincipalJugador.Stop();
                audioPrincipalJugador.PlayOneShot(clipMuerte, Mathf.Max(0f, volumenClipMuerte));
            }
            else
            {
                AudioSource.PlayClipAtPoint(clipMuerte, transformJugador.position, Mathf.Max(0f, volumenClipMuerte));
            }
        }

        Animator anim = transformJugador != null ? transformJugador.GetComponentInChildren<Animator>() : null;
        bool animatorEstabaActivo = anim != null && anim.enabled;
        GameObject objetivoAnimacion = ObtenerObjetoAnimado(transformJugador, anim);

        float duracionTotalEspera = Mathf.Max(0f, retrasoReaparicion);

        if (clipAnimacionMuerte != null && objetivoAnimacion != null)
        {
            if (anim != null)
            {
                anim.enabled = false;
            }

            float duracionClip = Mathf.Max(0.0001f, clipAnimacionMuerte.length);
            float duracionEfectiva = duracionTotalEspera > 0f ? duracionTotalEspera : clipAnimacionMuerte.length;
            float tiempoTranscurrido = 0f;

            // Mantiene Sofia_GetHit corriendo en ciclo durante todo el tiempo de espera antes de reaparecer
            while (tiempoTranscurrido < duracionEfectiva)
            {
                float tiempoEnClip = tiempoTranscurrido % duracionClip;
                clipAnimacionMuerte.SampleAnimation(objetivoAnimacion, tiempoEnClip);
                tiempoTranscurrido += Time.unscaledDeltaTime;
                yield return null;
            }

            clipAnimacionMuerte.SampleAnimation(objetivoAnimacion, duracionEfectiva % duracionClip);
        }
        else if (duracionTotalEspera > 0f)
        {
            yield return new WaitForSecondsRealtime(duracionTotalEspera);
        }

        // Resolver destino: último checkpoint de Nivel 3 si existe; si no, respaldo inicial
        bool reaparecioEnCheckpoint = false;
        Vector3 destino = puntoReaparicion != null ? puntoReaparicion.position : posicionInicialJugador;

        if (usarUltimoCheckpointSiExiste &&
            CheckpointNivel3Item.TryObtenerPosicionUltimoCheckpoint(out Vector3 destinoCheckpoint))
        {
            destino = destinoCheckpoint;
            reaparecioEnCheckpoint = true;
        }

        if (transformJugador != null)
        {
            transformJugador.gameObject.SetActive(true);
            transformJugador.position = destino;

            SpriteRenderer[] renderers = transformJugador.GetComponentsInChildren<SpriteRenderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                renderers[i].enabled = true;
            }

            Physics2D.SyncTransforms();
        }

        // Reactiva el Animator justo al reaparecer para que vuelva a su estado normal (Idle)
        if (anim != null)
        {
            anim.enabled = animatorEstabaActivo;
            anim.Rebind();
            anim.Update(0f);
        }

        if (rbJugador != null)
        {
            rbJugador.linearVelocity = Vector2.zero;
            rbJugador.angularVelocity = 0f;
            rbJugador.simulated = true;
        }

        // Restaura el estado original de los AudioSource al reaparecer
        for (int i = 0; i < audiosGuardados.Count; i++)
        {
            EstadoAudioGuardado estado = audiosGuardados[i];
            if (estado.source != null)
            {
                estado.source.mute = estado.muteOriginal;
                estado.source.loop = estado.loopOriginal;
            }
        }

        // Dispara el sonido de reaparición del checkpoint justo al volver (después de restaurar audios)
        if (reaparecioEnCheckpoint)
        {
            CheckpointNivel3Item.ReproducirSonidoReaparicionEstatico();
        }

        // Sonido propio al hacer respawn por pinchos con delay de 3s (independiente de checkpoints)
        if (clipReaparicionPinchos != null)
        {
            StartCoroutine(ReproducirSonidoReaparicionPinchosConDelay(
                clipReaparicionPinchos,
                volumenClipReaparicionPinchos,
                delaySonidoReaparicionPinchos));
        }

        // Reinicia el temporizador de 5 minutos justo al reaparecer
        if (reiniciarTemporizadorAlReaparecer)
        {
            if (temporizadorDerrota == null)
            {
                temporizadorDerrota = FindAnyObjectByType<TemporizadorDerrotaNivel3>();
            }

            if (temporizadorDerrota != null)
            {
                temporizadorDerrota.ReiniciarTemporizadorPorDerrotaORespawn();
            }
        }

        finInvulnerabilidad = Time.time + Mathf.Max(0f, tiempoInvulnerabilidad);
        procesandoMuerte = false;
    }

    private static IEnumerator ReproducirSonidoReaparicionPinchosConDelay(AudioClip clip, float volumen, float delay)
    {
        if (clip == null) yield break;

        float espera = Mathf.Max(0f, delay);
        if (espera > 0f)
        {
            yield return new WaitForSecondsRealtime(espera);
        }

        GameObject tempAudio = new GameObject("AudioRespawnPinchos_Nivel3");
        DontDestroyOnLoad(tempAudio);

        AudioSource tempSource = tempAudio.AddComponent<AudioSource>();
        tempSource.playOnAwake = false;
        tempSource.loop = false;
        tempSource.spatialBlend = 0f;
        tempSource.panStereo = 0f;
        tempSource.volume = Mathf.Clamp(volumen, 0f, 5f);
        tempSource.clip = clip;
        tempSource.Play();

        Destroy(tempAudio, clip.length + 0.25f);
    }

    private GameObject ObtenerObjetoAnimado(Transform transformJugador, Animator anim)
    {
        if (anim != null)
        {
            return anim.gameObject;
        }

        if (transformJugador == null) return null;

        SpriteRenderer sr = transformJugador.GetComponentInChildren<SpriteRenderer>();
        if (sr != null)
        {
            return sr.gameObject;
        }

        return transformJugador.gameObject;
    }
}
