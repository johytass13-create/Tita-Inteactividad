using System.Collections;
using UnityEngine;

public class ScriptPinchos : MonoBehaviour
{
    [Header("Reaparición sin perder progreso")]
    [Tooltip("Arrastra aquí un Transform vacío en la escena (por ejemplo cerca de la entrada o último punto seguro). Si lo dejas vacío, usará la posición inicial del jugador.")]
    public Transform puntoReaparicion;

    [Tooltip("Tiempo total que dura el estado de golpe/muerte repitiendo Sofia_GetHit antes de reaparecer")]
    public float retrasoReaparicion = 4f;

    [Tooltip("Segundos de protección tras reaparecer para no morir repetidamente")]
    public float tiempoInvulnerabilidad = 1.0f;

    [Header("Identificación del Jugador")]
    public string tagJugador = "Player";

    [Header("Animación y Audio al Tocar Pinchos")]
    [Tooltip("Arrastra aquí el AnimationClip (ej. Sofia_GetHit) que seguirá corriendo hasta que reaparezca")]
    public AnimationClip clipAnimacionMuerte;

    public AudioClip clipMuerte;
    [Range(0f, 5f)]
    public float volumenClipMuerte = 1f;

    [Header("Audio al Reaparecer")]
    [Tooltip("Sonido que se reproduce justo al reaparecer el personaje (puede ser el mismo de EliminationZone)")]
    public AudioClip clipReaparicion;
    [Range(0f, 5f)]
    [Tooltip("Perilla para ajustar el volumen del sonido de reaparición")]
    public float volumenClipReaparicion = 1f;

    private bool procesandoMuerte = false;
    private float finInvulnerabilidad = 0f;
    private Vector3 posicionInicialJugador;
    private bool posicionInicialGuardada = false;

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

        // Reproducir clip de audio de muerte si está asignado
        if (clipMuerte != null && transformJugador != null)
        {
            AudioSource audioJugador = transformJugador.GetComponent<AudioSource>();
            if (audioJugador != null)
            {
                audioJugador.PlayOneShot(clipMuerte, Mathf.Max(0f, volumenClipMuerte));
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

        // Mover al jugador al último checkpoint activo si existe; si no, conserva tu lógica original
        bool reaparecioEnCheckpoint = false;
        if (transformJugador != null)
        {
            Vector3 destino;
            if (GestorCheckpointsNivel2.Instancia != null &&
                GestorCheckpointsNivel2.Instancia.TryObtenerPosicionUltimoCheckpoint(out Vector3 posicionCheckpoint))
            {
                destino = posicionCheckpoint;
                reaparecioEnCheckpoint = true;
            }
            else
            {
                destino = puntoReaparicion != null ? puntoReaparicion.position : posicionInicialJugador;
            }

            transformJugador.position = destino;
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

        // Reproducir sonido de reaparición propio de pinchos (si está asignado); si no, usa el del gestor en checkpoint
        if (clipReaparicion != null && transformJugador != null)
        {
            AudioSource audioJugador = transformJugador.GetComponent<AudioSource>();
            if (audioJugador != null)
            {
                audioJugador.PlayOneShot(clipReaparicion, Mathf.Max(0f, volumenClipReaparicion));
            }
            else
            {
                AudioSource.PlayClipAtPoint(clipReaparicion, transformJugador.position, Mathf.Max(0f, volumenClipReaparicion));
            }
        }
        else if (reaparecioEnCheckpoint && GestorCheckpointsNivel2.Instancia != null)
        {
            GestorCheckpointsNivel2.Instancia.ReproducirSonidoReaparicion();
        }

        finInvulnerabilidad = Time.time + Mathf.Max(0f, tiempoInvulnerabilidad);
        procesandoMuerte = false;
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
