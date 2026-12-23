using System;
using System.Collections;
using Blocks.Character;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Blocks.Extras
{
    /// <summary>
    /// Instantly eliminates any character that enters this trigger. Stretch one under the level
    /// so falling off always counts as an elimination.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    [DisallowMultipleComponent]
    public sealed class EliminationZone : MonoBehaviour
    {
        // Eventos estáticos desacoplados para evitar dependencias de Assembly Definition (.asmdef)
        public static event Action<string> OnPersonajeEliminadoEnZona;
        public static event Action<string> OnReinicioTemporizadorSolicitado;

        [Header("Reinicio de Temporizador (Solo Nivel 3)")]
        // Solo aplica en esta escena; en Nivel2Carbunclo y otras no altera el temporizador
        public string nombreEscenaTemporizador = "Nivel3Chuzalongo";

        public bool reiniciarTemporizadorEnNivel3 = true;

        // Segundos de espera tras tocar EliminationZone antes de restaurar a 5:00 y reanudar
        [Min(0f)]
        public float delayReinicioTemporizador = 4f;

        private Coroutine rutinaReinicioTemporizador;

        void OnTriggerEnter2D(Collider2D other)
        {
            BuildingBlocksCharacter character = other.GetComponentInParent<BuildingBlocksCharacter>();
            if (character == null || !character.IsDamageable) return;

            // Daño total estándar de BuildingBlocks
            Vector2 hitPoint = other.ClosestPoint(transform.position);
            character.TakeDamage(new DamageInfo(character.MaxHealth, null, hitPoint, Vector2.zero));

            string escenaActual = SceneManager.GetActiveScene().name;

            if (reiniciarTemporizadorEnNivel3 && EsEscenaObjetivo(escenaActual))
            {
                // 1) Congela el temporizador en el segundo exacto donde tocó EliminationZone
                OnPersonajeEliminadoEnZona?.Invoke(escenaActual);

                // 2) Espera 4 segundos reales y luego restaura a 5:00 y reanuda
                if (rutinaReinicioTemporizador != null)
                {
                    StopCoroutine(rutinaReinicioTemporizador);
                }
                rutinaReinicioTemporizador = StartCoroutine(RutinaReiniciarTemporizadorConDelay(escenaActual));
            }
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

        void OnDisable()
        {
            if (rutinaReinicioTemporizador != null)
            {
                StopCoroutine(rutinaReinicioTemporizador);
                rutinaReinicioTemporizador = null;
            }
        }

        void OnValidate()
        {
            delayReinicioTemporizador = Mathf.Max(0f, delayReinicioTemporizador);

            Collider2D collider = GetComponent<Collider2D>();
            if (collider != null && !collider.isTrigger)
            {
                Debug.LogWarning(
                    $"[EliminationZone] {name}: Collider2D is not set as a trigger. " +
                    "Enable 'Is Trigger' so characters pass into the zone instead of colliding with it.",
                    this);
            }
        }
    }
}