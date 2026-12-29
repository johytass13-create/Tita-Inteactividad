using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    [Header("Movimiento y Salto")]
    public float velocidad = 7f;
    public float fuerzaSalto = 10f;
    private Rigidbody2D rb;
    private Animator anim;
    private AudioSource audioSource;

    public AudioClip clipMensaje; // Sonido al recoger objetos
    public AudioClip clipBoton;

    [Header("Puntuación y UI")]
    public int puntosMensajes = 0;
    public GameObject winPanel;

    [Header("Detección de Suelo")]
    public Transform controladorSuelo;
    public float radioSuelo = 0.2f;
    public LayerMask capaSuelo;
    private bool enSuelo;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();
        audioSource = GetComponent<AudioSource>();

        if (winPanel != null) winPanel.SetActive(false);
    }

    void Update()
    {
        // 1. Movimiento horizontal usando físicas
        float movimientoX = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(movimientoX * velocidad, rb.linearVelocity.y);

        // Enviar la velocidad al Animator para activar la animación de caminar
        if (anim != null)
        {
            anim.SetFloat("Velocidad", Mathf.Abs(movimientoX));
        }

        // 2. Sistema de Salto (con la barra Espaciadora o tecla W / Flecha arriba)
        if ((Input.GetKeyDown(KeyCode.Space) || Input.GetButtonDown("Jump")) && enSuelo)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, fuerzaSalto);

            if (anim != null)
            {
                anim.SetTrigger("Salto");
            }
        }
    }

    void FixedUpdate()
    {
        // Detecta si los pies del personaje están tocando el suelo
        if (controladorSuelo != null)
        {
            enSuelo = Physics2D.OverlapCircle(controladorSuelo.position, radioSuelo, capaSuelo);
        }
        else
        {
            enSuelo = true; // Valor de respaldo por si no usas el objeto de control de suelo
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Recoger objetos o tesoros del nivel
        if (collision.CompareTag("Mensaje") || collision.CompareTag("Collectible"))
        {
            puntosMensajes++;

            if (audioSource != null && clipMensaje != null)
            {
                audioSource.PlayOneShot(clipMensaje);
            }

            Destroy(collision.gameObject);

            // Condición para ganar el nivel al recolectar 5 elementos
            if (puntosMensajes >= 5)
            {
                GanarJuego();
            }
        }
    }

    void GanarJuego()
    {
        if (winPanel != null) winPanel.SetActive(true);
        Time.timeScale = 0f; // Pausa el juego al ganar
    }
}