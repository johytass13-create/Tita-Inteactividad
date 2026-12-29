using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class CheckpointItemNivel2 : MonoBehaviour
{
    [Header("Identificación")]
    [Tooltip("ID único dentro de la escena, ej: CP_01, CP_01_A, CP_01_B")]
    public string idCheckpoint = "CP_01"; // Identificador persistente

    [Header("Detección")]
    public string tagJugador = "Player"; // Tag del objeto jugador

    [Header("Referencias opcionales")]
    public SpriteRenderer spriteRenderer; // Visual del checkpoint
    public Collider2D triggerCollider; // Collider en modo Trigger

    private bool yaConsumido; // Evita doble activación en el mismo frame

    private void Reset()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        triggerCollider = GetComponent<Collider2D>();
        if (triggerCollider != null)
        {
            triggerCollider.isTrigger = true;
        }
    }

    private void Start()
    {
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        if (triggerCollider == null) triggerCollider = GetComponent<Collider2D>();

        // Si ya fue tomado en una partida anterior, desaparece al cargar la escena
        if (GestorCheckpointsNivel2.Instancia != null && GestorCheckpointsNivel2.Instancia.EstaActivado(idCheckpoint))
        {
            OcultarCheckpoint();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (yaConsumido) return;
        if (!other.CompareTag(tagJugador)) return;

        yaConsumido = true;

        // Registra progreso y reproduce sonido en el gestor
        if (GestorCheckpointsNivel2.Instancia != null)
        {
            GestorCheckpointsNivel2.Instancia.RegistrarCheckpoint(idCheckpoint, transform.position);
        }

        OcultarCheckpoint();
    }

    private void OcultarCheckpoint()
    {
        if (spriteRenderer != null) spriteRenderer.enabled = false;
        if (triggerCollider != null) triggerCollider.enabled = false;
        gameObject.SetActive(false); // Desaparece de escena tras notificar al gestor
    }
}
