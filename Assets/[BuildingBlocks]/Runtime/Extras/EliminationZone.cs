using System;
using System.Collections;
using System.Reflection;
using Blocks.Character;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Blocks.Extras
{
    [RequireComponent(typeof(Collider2D))]
    [DisallowMultipleComponent]
    public sealed class EliminationZone : MonoBehaviour
    {
        public static event Action<string> OnPersonajeEliminadoEnZona;
        public static event Action<string> OnReinicioTemporizadorSolicitado;
        public static Func<Transform, Rigidbody2D, bool> OnSolicitarReaparicionCheckpoint;

        [Header("Audio al Tocar EliminationZone")]
        public AudioClip sonidoEliminacion;
        [Range(0f, 1f)]
        public float volumenEliminacion = 1f;

        [Header("Reinicio de Temporizador (Solo Nivel 3)")]
        public string nombreEscenaTemporizador = "Nivel3Chuzalongo";
        public bool reiniciarTemporizadorEnNivel3 = true;
        [Min(0f)]
        public float delayReinicioTemporizador = 0f;

        [Header("Respawn Sin Checkpoint (Nivel 3)")]
        [Tooltip("Si queda vacío, se busca automáticamente el Empty llamado Punto_De_Reaparición2")]
        public Transform puntoReaparicionSinCheckpointNivel3;
        public string nombrePuntoReaparicionSinCheckpoint = "Punto_De_Reaparición2";
        [Min(0f)]
        public float delayRespawnSinCheckpoint = 3f;
        public AudioClip sonidoReaparicionSinCheckpoint;
        [Range(0f, 1f)]
        public float volumenReaparicionSinCheckpoint = 1f;

        [Header("Checkpoints (Opcional)")]
        public bool reaparecerEnUltimoCheckpoint = true;
        [Min(0f)]
        public float delayRespawnCheckpoint = 1.5f;

        private AudioSource audioSourceZona;
        private Coroutine rutinaReinicioTemporizador;
        private Coroutine rutinaRespawnCheckpoint;
        private Coroutine rutinaRespawnSinCheckpoint;
        private bool procesandoRespawnCheckpoint;
        private bool procesandoRespawnSinCheckpoint;

        private void Awake()
        {
            audioSourceZona = GetComponent<AudioSource>();
            if (audioSourceZona == null)
            {
                audioSourceZona = gameObject.AddComponent<AudioSource>();
            }

            audioSourceZona.playOnAwake = false;
            audioSourceZona.loop = false;
            audioSourceZona.spatialBlend = 0f;
            audioSourceZona.panStereo = 0f;

            ResolverPuntoReaparicionSinCheckpoint();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            BuildingBlocksCharacter character = other.GetComponentInParent<BuildingBlocksCharacter>();
            if (character == null || !character.IsDamageable) return;

            Transform transformJugador = character.transform;
            Rigidbody2D rbJugador = other.attachedRigidbody != null
                ? other.attachedRigidbody
                : character.GetComponent<Rigidbody2D>();

            ReproducirSonidoEliminacion();

            string escenaActual = SceneManager.GetActiveScene().name;
            bool esNivel3 = reiniciarTemporizadorEnNivel3 && EsEscenaObjetivo(escenaActual);
            bool tieneCheckpointActivo = reaparecerEnUltimoCheckpoint && TieneCheckpointActivoEnGestor();

            if (tieneCheckpointActivo)
            {
                if (!procesandoRespawnCheckpoint)
                {
                    if (rutinaRespawnCheckpoint != null)
                    {
                        StopCoroutine(rutinaRespawnCheckpoint);
                    }
                    rutinaRespawnCheckpoint = StartCoroutine(
                        RutinaRespawnConDelay(transformJugador, rbJugador, escenaActual, esNivel3));
                }
            }
            else if (esNivel3)
            {
                if (!procesandoRespawnSinCheckpoint)
                {
                    if (rutinaRespawnSinCheckpoint != null)
                    {
                        StopCoroutine(rutinaRespawnSinCheckpoint);
                    }
                    rutinaRespawnSinCheckpoint = StartCoroutine(
                        RutinaRespawnSinCheckpointNivel3(transformJugador, rbJugador, escenaActual));
                }
            }
            else
            {
                Vector2 hitPoint = other.ClosestPoint(transform.position);
                character.TakeDamage(new DamageInfo(character.MaxHealth, null, hitPoint, Vector2.zero));
            }
        }

        private Transform ResolverPuntoReaparicionSinCheckpoint()
        {
            if (puntoReaparicionSinCheckpointNivel3 != null)
            {
                return puntoReaparicionSinCheckpointNivel3;
            }

            if (string.IsNullOrWhiteSpace(nombrePuntoReaparicionSinCheckpoint))
            {
                return null;
            }

            GameObject encontrado = GameObject.Find(nombrePuntoReaparicionSinCheckpoint);
            if (encontrado == null)
            {
                Transform[] todos = FindObjectsByType<Transform>(FindObjectsInactive.Include);
                for (int i = 0; i < todos.Length; i++)
                {
                    if (todos[i] != null && todos[i].gameObject.name == nombrePuntoReaparicionSinCheckpoint)
                    {
                        encontrado = todos[i].gameObject;
                        break;
                    }
                }
            }

            if (encontrado != null)
            {
                puntoReaparicionSinCheckpointNivel3 = encontrado.transform;
            }

            return puntoReaparicionSinCheckpointNivel3;
        }

        private IEnumerator RutinaRespawnSinCheckpointNivel3(
            Transform transformJugador,
            Rigidbody2D rbJugador,
            string escenaActual)
        {
            procesandoRespawnSinCheckpoint = true;

            if (rbJugador != null)
            {
                rbJugador.linearVelocity = Vector2.zero;
                rbJugador.angularVelocity = 0f;
                rbJugador.simulated = false;
            }

            OcultarJugador(transformJugador, out Animator animJugador, out bool animEstabaActivo);

            float espera = Mathf.Max(0f, delayRespawnSinCheckpoint);
            float transcurrido = 0f;
            while (transcurrido < espera)
            {
                transcurrido += Time.unscaledDeltaTime;
                yield return null;
            }

            Transform destinoPunto = ResolverPuntoReaparicionSinCheckpoint();
            if (transformJugador != null && destinoPunto != null)
            {
                Vector3 destino = destinoPunto.position;

                transformJugador.gameObject.SetActive(true);

                if (rbJugador != null)
                {
                    rbJugador.bodyType = RigidbodyType2D.Kinematic;
                    rbJugador.simulated = true;
                    rbJugador.position = new Vector2(destino.x, destino.y);
                    rbJugador.linearVelocity = Vector2.zero;
                    rbJugador.angularVelocity = 0f;
                }

                transformJugador.position = destino;
                Physics2D.SyncTransforms();
            }

            RestaurarVisibilidadJugador(transformJugador, animJugador, animEstabaActivo);
            AsegurarAnimatorsActivos(transformJugador);
            RestaurarControlJugador(transformJugador, rbJugador);

            ReproducirSonidoReaparicionSinCheckpoint();

            OnPersonajeEliminadoEnZona?.Invoke(escenaActual);
            DispararReinicioTemporizador(escenaActual);

            rutinaRespawnSinCheckpoint = null;
            procesandoRespawnSinCheckpoint = false;
        }

        private void ReproducirSonidoEliminacion()
        {
            if (sonidoEliminacion == null || audioSourceZona == null) return;
            audioSourceZona.PlayOneShot(sonidoEliminacion, Mathf.Clamp01(volumenEliminacion));
        }

        private void ReproducirSonidoReaparicionSinCheckpoint()
        {
            if (sonidoReaparicionSinCheckpoint == null) return;

            float vol = Mathf.Clamp01(volumenReaparicionSinCheckpoint);

            GameObject tempAudio = new GameObject("AudioRespawnSinCheckpoint_Nivel3");
            AudioSource tempSource = tempAudio.AddComponent<AudioSource>();
            tempSource.playOnAwake = false;
            tempSource.loop = false;
            tempSource.spatialBlend = 0f;
            tempSource.panStereo = 0f;
            tempSource.volume = vol;
            tempSource.clip = sonidoReaparicionSinCheckpoint;
            tempSource.Play();

            Destroy(tempAudio, sonidoReaparicionSinCheckpoint.length + 0.25f);
        }

        private IEnumerator RutinaRespawnConDelay(
            Transform transformJugador,
            Rigidbody2D rbJugador,
            string escenaActual,
            bool esNivel3)
        {
            procesandoRespawnCheckpoint = true;

            if (rbJugador != null)
            {
                rbJugador.linearVelocity = Vector2.zero;
                rbJugador.angularVelocity = 0f;
                rbJugador.simulated = false;
            }

            OcultarJugador(transformJugador, out Animator animJugador, out bool animEstabaActivo);

            float espera = Mathf.Max(0f, delayRespawnCheckpoint);
            float transcurrido = 0f;
            while (transcurrido < espera)
            {
                transcurrido += Time.unscaledDeltaTime;
                yield return null;
            }

            bool reaparecio = EjecutarRespawnEnGestor(transformJugador, rbJugador);
            if (!reaparecio)
            {
                RestaurarVisibilidadJugador(transformJugador, animJugador, animEstabaActivo);
            }
            else
            {
                AsegurarAnimatorsActivos(transformJugador);
            }

            RestaurarControlJugador(transformJugador, rbJugador);

            if (esNivel3)
            {
                OnPersonajeEliminadoEnZona?.Invoke(escenaActual);
                DispararReinicioTemporizador(escenaActual);
            }

            rutinaRespawnCheckpoint = null;
            procesandoRespawnCheckpoint = false;
        }

        private void DispararReinicioTemporizador(string escenaDisparo)
        {
            if (rutinaReinicioTemporizador != null)
            {
                StopCoroutine(rutinaReinicioTemporizador);
            }
            rutinaReinicioTemporizador = StartCoroutine(RutinaReiniciarTemporizadorConDelay(escenaDisparo));
        }

        private static void OcultarJugador(Transform jugador, out Animator anim, out bool animEstabaActivo)
        {
            anim = null;
            animEstabaActivo = false;

            if (jugador == null) return;

            anim = jugador.GetComponentInChildren<Animator>(true);
            if (anim != null)
            {
                animEstabaActivo = anim.enabled;
                anim.enabled = false;
            }

            SpriteRenderer[] renderers = jugador.GetComponentsInChildren<SpriteRenderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                renderers[i].enabled = false;
            }
        }

        private static void RestaurarVisibilidadJugador(Transform jugador, Animator anim, bool animEstabaActivo)
        {
            if (jugador == null) return;

            SpriteRenderer[] renderers = jugador.GetComponentsInChildren<SpriteRenderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                renderers[i].enabled = true;
            }

            if (anim != null)
            {
                anim.enabled = animEstabaActivo;
                anim.Rebind();
                anim.Update(0f);
            }
        }

        private static void AsegurarAnimatorsActivos(Transform jugador)
        {
            if (jugador == null) return;

            Animator[] animators = jugador.GetComponentsInChildren<Animator>(true);
            for (int i = 0; i < animators.Length; i++)
            {
                Animator anim = animators[i];
                if (anim == null) continue;

                anim.enabled = true;
                anim.Update(0f);
            }
        }

        private static void RestaurarControlJugador(Transform jugador, Rigidbody2D rb)
        {
            if (jugador == null) return;

            Behaviour[] behaviours = jugador.GetComponentsInChildren<Behaviour>(true);
            for (int i = 0; i < behaviours.Length; i++)
            {
                Behaviour b = behaviours[i];
                if (b == null) continue;

                string nombreTipo = b.GetType().Name;
                if (nombreTipo.Contains("Input") ||
                    nombreTipo.Contains("Motor") ||
                    nombreTipo.Contains("Movement") ||
                    nombreTipo.Contains("Controller"))
                {
                    b.enabled = true;
                }
            }

            if (rb != null)
            {
                rb.bodyType = RigidbodyType2D.Dynamic;
                rb.simulated = true;
                rb.linearVelocity = Vector2.zero;
                rb.angularVelocity = 0f;
                rb.WakeUp();
            }
        }

        private bool TieneCheckpointActivoEnGestor()
        {
            return TryObtenerPosicionCheckpoint(out _);
        }

        private bool TryObtenerPosicionCheckpoint(out Vector3 destino)
        {
            destino = Vector3.zero;

            if (TryObtenerPosicionCheckpointPorTipo("CheckpointNivel3Item, Assembly-CSharp", out destino))
            {
                return true;
            }

            return TryObtenerPosicionCheckpointPorTipo("GestorCheckpointsNivel2, Assembly-CSharp", out destino);
        }

        private static bool TryObtenerPosicionCheckpointPorTipo(string nombreTipoEnsamblado, out Vector3 destino)
        {
            destino = Vector3.zero;

            Type tipoCheckpoint = Type.GetType(nombreTipoEnsamblado);
            if (tipoCheckpoint == null) return false;

            MethodInfo metodoTryPosEstatico = tipoCheckpoint.GetMethod(
                "TryObtenerPosicionUltimoCheckpoint",
                BindingFlags.Public | BindingFlags.Static,
                null,
                new[] { typeof(Vector3).MakeByRefType() },
                null);

            if (metodoTryPosEstatico != null)
            {
                object[] argsEstaticos = { Vector3.zero };
                bool tieneCheckpoint = (bool)metodoTryPosEstatico.Invoke(null, argsEstaticos);
                if (!tieneCheckpoint) return false;

                destino = (Vector3)argsEstaticos[0];
                return true;
            }

            PropertyInfo propInstancia = tipoCheckpoint.GetProperty("Instancia", BindingFlags.Public | BindingFlags.Static);
            object instancia = propInstancia?.GetValue(null);
            if (instancia == null) return false;

            MethodInfo metodoTryPosInstancia = tipoCheckpoint.GetMethod(
                "TryObtenerPosicionUltimoCheckpoint",
                new[] { typeof(Vector3).MakeByRefType() });
            if (metodoTryPosInstancia == null) return false;

            object[] argsInstancia = { Vector3.zero };
            bool tieneCheckpointInstancia = (bool)metodoTryPosInstancia.Invoke(instancia, argsInstancia);
            if (!tieneCheckpointInstancia) return false;

            destino = (Vector3)argsInstancia[0];
            return true;
        }

        private bool EjecutarRespawnEnGestor(Transform transformJugador, Rigidbody2D rbJugador)
        {
            if (transformJugador == null) return false;

            if (OnSolicitarReaparicionCheckpoint != null &&
                OnSolicitarReaparicionCheckpoint.Invoke(transformJugador, rbJugador))
            {
                return true;
            }

            Type tipoGestor = Type.GetType("GestorCheckpointsNivel2, Assembly-CSharp");
            if (tipoGestor == null) return false;

            PropertyInfo propInstancia = tipoGestor.GetProperty("Instancia", BindingFlags.Public | BindingFlags.Static);
            object instancia = propInstancia?.GetValue(null);
            if (instancia == null) return false;

            MethodInfo metodoReaparecer = tipoGestor.GetMethod("ReaparecerJugador", new[] { typeof(Transform), typeof(Rigidbody2D) });
            if (metodoReaparecer == null) return false;

            metodoReaparecer.Invoke(instancia, new object[] { transformJugador, rbJugador });
            return true;
        }

        private IEnumerator RutinaReiniciarTemporizadorConDelay(string escenaDisparo)
        {
            float espera = Mathf.Max(0f, delayReinicioTemporizador);
            float transcurrido = 0f;

            while (transcurrido < espera)
            {
                transcurrido += Time.unscaledDeltaTime;
                yield return null;
            }

            string escenaActual = SceneManager.GetActiveScene().name;
            if (reiniciarTemporizadorEnNivel3 && escenaActual == escenaDisparo && EsEscenaObjetivo(escenaActual))
            {
                OnReinicioTemporizadorSolicitado?.Invoke(escenaActual);
            }

            rutinaReinicioTemporizador = null;
        }

        private bool EsEscenaObjetivo(string nombreEscena)
        {
            if (string.IsNullOrWhiteSpace(nombreEscenaTemporizador)) return false;
            return nombreEscena == nombreEscenaTemporizador;
        }

        private void OnDisable()
        {
            procesandoRespawnCheckpoint = false;
            procesandoRespawnSinCheckpoint = false;

            if (rutinaReinicioTemporizador != null)
            {
                StopCoroutine(rutinaReinicioTemporizador);
                rutinaReinicioTemporizador = null;
            }

            if (rutinaRespawnCheckpoint != null)
            {
                StopCoroutine(rutinaRespawnCheckpoint);
                rutinaRespawnCheckpoint = null;
            }

            if (rutinaRespawnSinCheckpoint != null)
            {
                StopCoroutine(rutinaRespawnSinCheckpoint);
                rutinaRespawnSinCheckpoint = null;
            }
        }

        private void OnValidate()
        {
            volumenEliminacion = Mathf.Clamp01(volumenEliminacion);
            delayReinicioTemporizador = Mathf.Max(0f, delayReinicioTemporizador);
            delayRespawnSinCheckpoint = Mathf.Max(0f, delayRespawnSinCheckpoint);
            volumenReaparicionSinCheckpoint = Mathf.Clamp01(volumenReaparicionSinCheckpoint);
            delayRespawnCheckpoint = Mathf.Max(0f, delayRespawnCheckpoint);

            Collider2D triggerCollider = GetComponent<Collider2D>();
            if (triggerCollider != null && !triggerCollider.isTrigger)
            {
                Debug.LogWarning(
                    $"[EliminationZone] {name}: Collider2D is not set as a trigger. " +
                    "Enable 'Is Trigger' so characters pass into the zone instead of colliding with it.",
                    this);
            }
        }
    }
}
